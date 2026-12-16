using ReciPro.Atomistics.Numerics;

namespace ReciPro.Atomistics.Runs;

/// <summary>261217Cl 追加 (A1a、設計書 §8.12、codex2 I40-D D214〜D216・I40-P P195〜P197): 1 つの統計の区間の、原子ごとの分率の変位 d′ (重心を除いた超格子の分率) のブロックごとのモーメント。
/// 各ブロックは標本数 n (全原子で共通) と、原子ごとに平均 μ (3) と中心化した二次モーメントの和 M = Σ(d′ − μ)(d′ − μ)ᵀ (独立 6 成分 xx・yy・zz・xy・xz・yz) を持つ
/// (素の Σd′d′ᵀ − nμμᵀ は、大きな平均の周りの小さな揺らぎで打ち消しを起こす。I40-P P196・P197)。ブロックの合わせは
/// n = n_A + n_B、δ = μ_B − μ_A、μ = μ_A + (n_B/n)δ、M = M_A + M_B + (n_A/n·n_B)δδᵀ、標本の Welford の更新はその n_B = 1 の場合 (M += ((k−1)/k)·eeᵀ、e = d′ − μ_旧。
/// 6 成分を同じ差から作る。更新後の平均との差を使うと、軸ごとの平均の丸めで Cxx·Cyy &lt; Cxy² になり得た。I41-P P204・I41-D P205)。
/// 261217Cl 追加 (I41-D P203・I41-P P203): 原子ごとに投影 p = d′ₓ + d′ᵧ + d′_z の平均と中心化した二次モーメントも持つ (111・222 の GᵀCG = (nc·h)²·Var(p) を
/// 6 成分の二次形式の打ち消しなしに求める。大きな整数像で ±10⁸ の成分が打ち消すと、二次形式は −1 や +2 になりガウス近似の強度が 10⁶⁷ になった)。
/// ブロックは区間の b から長さ B (最初は最小のブロック長 L₀)、ブロック j = (b + jB, b + (j+1)B]。完成したブロックが <see cref="CompactionBlocks"/> 個になったら
/// 隣どうしを合わせて半分にし B を倍にする (160 個の時点で SE の 3 段は 2B・4B・8B なので、B の内容は以後要らない。I40-D D215)。合わせる時期は標本の歩だけで決まる。
/// 足す (<see cref="Add"/>) のは観測者 (計算スレッド) だけ。検査と確保を先に済ませ、その後は例外の出ない更新だけ (失敗した標本は何も変えない。I40-D D214)</summary>
internal sealed class AtomDisplacementMoments
{
    /// <summary>261217Cl 追加: 原子 1 つの成分の数 (μx μy μz Mxx Myy Mzz Mxy Mxz Myz μp Mpp。p = d′ₓ + d′ᵧ + d′_z)</summary>
    public const int Components = 11;

    /// <summary>261217Cl 追加: 隣どうしを合わせる完成ブロックの数</summary>
    public const int CompactionBlocks = 160;

    readonly int n, compactAt, blockLength;
    readonly double[][] blocks;
    readonly long[] counts;
    double[]? current;
    long currentCount, lastStep;

    /// <summary>261217Cl 追加: 原子数・区間の b・最小のブロック長 L₀。compactAt は試験用 (合わせない参照の計算)</summary>
    public AtomDisplacementMoments(int atomCount, long baseStep, long baseBlockSteps, int compactAt = CompactionBlocks)
    {
        if (atomCount < 1) throw new ArgumentOutOfRangeException(nameof(atomCount), atomCount, "At least one atom is needed.");
        if (baseStep < 0) throw new ArgumentOutOfRangeException(nameof(baseStep), baseStep, "Steps are not negative.");
        if (baseBlockSteps < 1) throw new ArgumentOutOfRangeException(nameof(baseBlockSteps), baseBlockSteps, "Blocks must be at least one step long.");
        if (compactAt < 2 || compactAt % 2 != 0) throw new ArgumentOutOfRangeException(nameof(compactAt), compactAt, "Compaction needs an even number of blocks.");
        blockLength = checked(atomCount * Components); // 1 ブロックの大きさ (I40-D D216。I41-D D222: 確保に使う int の積を検査する)
        (n, this.compactAt, BaseStep, BaseBlockSteps, BlockSteps, lastStep) = (atomCount, compactAt, baseStep, baseBlockSteps, baseBlockSteps, baseStep);
        (blocks, counts) = (new double[compactAt][], new long[compactAt]);
    }

    /// <summary>261217Cl 追加</summary>
    public int AtomCount => n;

    /// <summary>261217Cl 追加: 区間の b</summary>
    public long BaseStep { get; }

    /// <summary>261217Cl 追加: 最小のブロック長 L₀ (統計の段の基準。合わせても変わらない)</summary>
    public long BaseBlockSteps { get; }

    /// <summary>261217Cl 追加: いま持っているブロックの長さ B = L₀·2ʳ</summary>
    public long BlockSteps { get; private set; }

    /// <summary>261217Cl 追加: 次の標本が来て閉じたブロックの数 (最後のブロックは歩の上で完成していても、次の標本までは <see cref="Current"/>)</summary>
    public int ClosedBlocks { get; private set; }

    /// <summary>261217Cl 追加: 足した標本の数</summary>
    public long SampleCount { get; private set; }

    /// <summary>261217Cl 追加: 最後に足した標本の歩 (無ければ b)</summary>
    public long LastSampleStep => lastStep;

    /// <summary>261217Cl 追加: 閉じたブロック j の成分 (原子 i の成分は [i·9, i·9 + 9))</summary>
    public ReadOnlySpan<double> Block(int j) => (uint)j < (uint)ClosedBlocks ? blocks[j] : throw new ArgumentOutOfRangeException(nameof(j));

    /// <summary>261217Cl 追加</summary>
    public long BlockCount(int j) => (uint)j < (uint)ClosedBlocks ? counts[j] : throw new ArgumentOutOfRangeException(nameof(j));

    /// <summary>261217Cl 追加: いまのブロック (番号 = <see cref="ClosedBlocks"/>。標本が無ければ空)</summary>
    public ReadOnlySpan<double> Current => current;

    /// <summary>261217Cl 追加</summary>
    public long CurrentCount => currentCount;

    /// <summary>261217Cl 追加: 歩 step の標本 (原子ごとの d′) を足す。歩は前の標本より後で、いまのブロックか次のブロックに入ること (飛んだら InvalidOperationException)。
    /// 長さが違う・非有限の成分は例外 (どれも何も変えない)</summary>
    public void Add(long step, ReadOnlySpan<double> dx, ReadOnlySpan<double> dy, ReadOnlySpan<double> dz)
    {
        if (dx.Length != n || dy.Length != n || dz.Length != n) throw new ArgumentException($"The sample does not have {n} atoms.");
        if (step <= lastStep) throw new ArgumentOutOfRangeException(nameof(step), step, $"Samples must follow step {lastStep}.");
        var index = (step - BaseStep - 1) / BlockSteps;
        var advance = current is not null && index == ClosedBlocks + 1;
        if (index != ClosedBlocks && !advance) throw new InvalidOperationException($"Step {step} skips from block {ClosedBlocks} to block {index}.");
        for (var i = 0; i < n; i++)
            if (!(double.IsFinite(dx[i]) && double.IsFinite(dy[i]) && double.IsFinite(dz[i])))
                throw new ArgumentException($"The displacement of atom {i} at step {step} is not finite.");
        var fresh = current is null || advance ? new double[blockLength] : null;

        // ここから例外の出ない更新だけ
        if (advance)
        {
            (blocks[ClosedBlocks], counts[ClosedBlocks]) = (current!, currentCount);
            ClosedBlocks++;
            if (ClosedBlocks == compactAt) Compact();
            currentCount = 0;
        }
        if (fresh is not null) current = fresh;
        var k = currentCount + 1;
        var f = (double)currentCount / k;
        var c = current!;
        for (var i = 0; i < n; i++)
        {
            var o = i * Components;
            var p = new CompensatedSum(); // 261217Cl 変更 (I42-D P210): (J, 0.0125, −J) で J + 0.0125 を先に丸めると小数部分が消えた
            p.Add(dx[i]);
            p.Add(dy[i]);
            p.Add(dz[i]);
            double ex = dx[i] - c[o], ey = dy[i] - c[o + 1], ez = dz[i] - c[o + 2], ep = p.Value - c[o + 9];
            c[o] += ex / k;
            c[o + 1] += ey / k;
            c[o + 2] += ez / k;
            c[o + 3] += f * ex * ex;
            c[o + 4] += f * ey * ey;
            c[o + 5] += f * ez * ez;
            c[o + 6] += f * ex * ey;
            c[o + 7] += f * ex * ez;
            c[o + 8] += f * ey * ez;
            c[o + 9] += ep / k;
            c[o + 10] += f * ep * ep;
        }
        (currentCount, lastStep) = (k, step);
        SampleCount++;
    }

    /// <summary>261217Cl 追加: 閉じたブロックの隣どうしを合わせて半分にし、長さを倍にする (ブロック 2p と 2p + 1 を 2p の配列に合わせて p へ。p ≤ 2p なので上書きしない)</summary>
    void Compact()
    {
        var half = ClosedBlocks / 2;
        for (var p = 0; p < half; p++)
        {
            var (a, na) = (blocks[2 * p], counts[2 * p]);
            Merge(a, na, blocks[2 * p + 1], counts[2 * p + 1]);
            (blocks[p], counts[p]) = (a, na + counts[2 * p + 1]);
        }
        Array.Clear(blocks, half, ClosedBlocks - half);
        Array.Clear(counts, half, ClosedBlocks - half);
        (ClosedBlocks, BlockSteps) = (half, BlockSteps * 2);
    }

    /// <summary>261217Cl 追加: 全原子のモーメント b (標本数 nb) を a (標本数 na) に合わせる (a を書き換える。nb = 0 なら何もしない、na = 0 なら写す)</summary>
    public static void Merge(Span<double> a, long na, ReadOnlySpan<double> b, long nb)
    {
        if (nb == 0) return;
        if (na == 0)
        {
            b.CopyTo(a);
            return;
        }
        var total = na + nb;
        double wb = (double)nb / total, f = (double)na / total * nb;
        for (var o = 0; o < a.Length; o += Components)
        {
            double ex = b[o] - a[o], ey = b[o + 1] - a[o + 1], ez = b[o + 2] - a[o + 2];
            a[o] += wb * ex;
            a[o + 1] += wb * ey;
            a[o + 2] += wb * ez;
            a[o + 3] += b[o + 3] + f * ex * ex;
            a[o + 4] += b[o + 4] + f * ey * ey;
            a[o + 5] += b[o + 5] + f * ez * ez;
            a[o + 6] += b[o + 6] + f * ex * ey;
            a[o + 7] += b[o + 7] + f * ex * ez;
            a[o + 8] += b[o + 8] + f * ey * ez;
            var ep = b[o + 9] - a[o + 9];
            a[o + 9] += wb * ep;
            a[o + 10] += b[o + 10] + f * ep * ep;
        }
    }
}
