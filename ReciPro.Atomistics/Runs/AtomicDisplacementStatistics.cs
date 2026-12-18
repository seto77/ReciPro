using System.Collections;
using System.Numerics;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Numerics;

namespace ReciPro.Atomistics.Runs;

/// <summary>261217Cl 追加 (A1a): 対称な 3×3 のテンソルの独立 6 成分</summary>
internal readonly record struct SymmetricTensor3(double XX, double YY, double ZZ, double XY, double XZ, double YZ)
{
    /// <summary>261217Cl 追加</summary>
    public double Trace => XX + YY + ZZ;

    /// <summary>261217Cl 追加 (I42-D D229・I42-P D228): 6 成分がどれも有限</summary>
    public bool IsFinite => double.IsFinite(XX) && double.IsFinite(YY) && double.IsFinite(ZZ) && double.IsFinite(XY) && double.IsFinite(XZ) && double.IsFinite(YZ);

    public static SymmetricTensor3 operator *(double s, SymmetricTensor3 t) => new(s * t.XX, s * t.YY, s * t.ZZ, s * t.XY, s * t.XZ, s * t.YZ); // 261217Cl 追加
}

/// <summary>261217Cl 追加 (A1a、codex2 I40-D D217・D219・I40-P P195): 1 つの原子の区間の結果。AtomId は初期配置の番号 (FCC の列挙の順)。
/// ReferenceFractional は歩 0 の格子点 sᵢ⁰ (超格子の分率、整数像込み)、MeanDisplacementFractional は μᵢ = ⟨d′ᵢ⟩、平均位置は sᵢ⁰ + μᵢ (折り返さない。表示・出力で折り返す)。
/// CovarianceFractional は Cᵢ = ⟨(d′ − μ)(d′ − μ)ᵀ⟩ (分母は標本数 n)、UA2 は Uᵢ = H̄CᵢH̄ᵀ (Å²、H̄ = nc·ā·I)</summary>
internal readonly record struct AtomDisplacement(int AtomId, Vec3d ReferenceFractional, Vec3d MeanDisplacementFractional, SymmetricTensor3 CovarianceFractional, SymmetricTensor3 UA2)
{
    /// <summary>261217Cl 追加: 平均の分率位置 sᵢ⁰ + μᵢ</summary>
    public Vec3d MeanFractional => ReferenceFractional + MeanDisplacementFractional;
}

/// <summary>261217Cl 追加 (A1a、I40-D D217): 原子ごとの表 (不変。中身で比べる: 別々に集計した同じ内容は等しい)</summary>
internal sealed class AtomDisplacementTable : IReadOnlyList<AtomDisplacement>, IEquatable<AtomDisplacementTable>
{
    readonly AtomDisplacement[] atoms;

    /// <summary>261217Cl 追加: 配列は受け取ったものを持つ (呼び手は以後書き換えない)</summary>
    internal AtomDisplacementTable(AtomDisplacement[] atoms) => this.atoms = atoms;

    /// <summary>261217Cl 追加</summary>
    public AtomDisplacement this[int index] => atoms[index];

    /// <summary>261217Cl 追加</summary>
    public int Count => atoms.Length;

    /// <summary>261217Cl 追加</summary>
    public IEnumerator<AtomDisplacement> GetEnumerator() => ((IEnumerable<AtomDisplacement>)atoms).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>261217Cl 追加</summary>
    public bool Equals(AtomDisplacementTable? other) => other is not null && atoms.AsSpan().SequenceEqual(other.atoms);

    /// <summary>261217Cl 追加</summary>
    public override bool Equals(object? obj) => Equals(obj as AtomDisplacementTable);

    /// <summary>261217Cl 追加</summary>
    public override int GetHashCode() => HashCode.Combine(atoms.Length, atoms.Length > 0 ? atoms[0] : default);
}

/// <summary>261217Cl 追加 (A1a、codex2 I40-P P200・P201): 反射のガウス近似 R_h^G = |(1/N)Σᵢ exp[−2πi G·(sᵢ⁰ + μᵢ) − 2π²GᵀCᵢG]|² (G = nc·h) と、
/// (261217Cl 追加 I41-D P203・I41-P P203: G·μᵢ と GᵀCᵢG は 6 成分の二次形式でなく、G に沿った射影の平均と分散から。111・222 は p = d′ₓ + d′ᵧ + d′_z、200 は d′ₓ)
/// 261217Cl 追加 (I44、D232・P211 の既知の精度の限界): d′ は double なので、原子 0 との相対の整数像が |J| の原子の分率の位置は Measure の時点で ≈ |J|·2⁻⁵³ に丸まる。
/// ガウス近似の位相の誤差は ≈ 2π·6nc·|J|·2⁻⁵³ rad、強度の差への影響はその 2 倍程度 (nc = 5 で |J| = 10² なら ≈ 4×10⁻¹²、10⁴ なら ≈ 4×10⁻¹⁰)。
/// 標準の加熱実験 (FCC 固体、像はほぼ 0〜±1) での目安は |J| ≲ 10² で、差の SE (5×10⁻⁶〜2×10⁻⁴) より十分小さい。
/// 大きな相対の像を伴う長時間の拡散や外部の配置では微小な変位の精度に限界がある (固定の原点で整数を先に引く案は A1b で再評価)
/// 観測の R_h = |⟨S_h⟩|² との差 (観測 − 近似) の推定。差は非調和だけでなく、有限の標本・高次のキュムラント・席の移動も含む (表示名は「ガウス近似との差」)。
/// 差の SE は同じブロックを除いた観測と近似の両方から</summary>
internal readonly record struct GaussianReflection(double? GaussianIntensity, Estimate Difference);

/// <summary>261217Cl 追加 (A1a、設計書 §1.5・§8.12、codex2 I40-D D213〜D219・I40-P P195〜P202): 1 つの統計の区間の、原子ごとの平均位置と変位の共分散 (MD の ADP)。
/// 変位は重心を除いた超格子の分率 d′ (<see cref="StructureProbe"/>。セルの一様な伸縮を除く。回折の R_h と同じ定義)、Å² へは区間の平均セル H̄ = nc·ā·I
/// (ā は熱力学の標本の格子定数の平均 = <see cref="SegmentStatistics.LatticeConstantA"/> の値。標準の計画の立方の超格子と等方の圧力浴を前提)。
/// 重心の拘束の 1/N の補正はしない (原子間の相関があるので一律の倍率では戻らない。I40-P P196・P198)。
/// U_iso = (nc·ā)²/(3N)·Σᵢ tr Cᵢ の SE は、同じ時間のブロックの熱力学の標本 (ā) と構造の標本を両方除いたジャックナイフ (I40-P P198・P199)。段の選び方と状態は
/// <see cref="BlockStatistics.FromLeaveOneOut"/> (スカラーの量と同じ)。MeanPositionRmsA = √[(1/N)Σ|H̄μᵢ|²] (平均位置の原子間のばらつき。拡散・席の分裂の兆し、U と混ぜない)、
/// TraceStandardDeviationA2 は tr Uᵢ の原子間の標準偏差 (分母 N。261217Cl 変更 I41-D P204: 分率の tr Cᵢ の散らばりを尺度に依らずに求めてから (nc·ā)² を掛ける。
/// Å² で二乗すると σ = 10⁻⁷⁹ Å で 0、10⁸⁰ Å で null になった)。平均セルでは (1/N)Σ⟨|H̄d′ᵢ|²⟩ = 3U_iso + MeanPositionRmsA² (格子点 RMS は瞬間の H(t) なので少し違う。I40-P P197)。
/// Atoms は区間を終えた結果だけ (途中の結果は要約だけ。I40-D D217)。標本が 2 つ未満なら量は出さない。
/// 261217Cl 追加 (I41-D D221・I41-P P205): 平均セルの尺度か原子の値が非有限なら Atoms も出さない (取得不能の扱いを要約とそろえる)</summary>
internal sealed record AtomicDisplacementStatistics(long SampleCount, double? LatticeConstantA, Estimate UIsoA2, SymmetricTensor3? MeanUA2, double? MeanPositionRmsA,
    double? TraceStandardDeviationA2, GaussianReflection G111, GaussianReflection G222, GaussianReflection G200, AtomDisplacementTable? Atoms)
{
    const int Slot = 1 + AtomDisplacementMoments.Components; // 1 原子の 1 ブロック: n・μ (3)・M (6)・μp・Mpp

    /// <summary>261217Cl 追加: 区間の標本と集計 (<see cref="SegmentSamples.Moments"/>)・観測の条件・歩 0 の格子点から。includeAtoms なら原子ごとの表も作る</summary>
    /// 261218Cl 追加 (多元素化、I76-D D541): gaussianReflections = false (反射を質量で重みづけした多元素) なら G111・G222・G200 は取得不能 (等重みのガウス近似との差は意味を持たない)
    public static AtomicDisplacementStatistics From(SegmentSamples samples, ObservationPlan plan, ReadOnlySpan<Vec3d> reference, bool includeAtoms, bool gaussianReflections = true)
    {
        if (samples.MomentsReleased) throw new InvalidOperationException($"The displacement moments of {samples.Segment} from step {samples.BaseStep} were released."); // 261217Cl 追加 (A1b、I45-D D246)
        var moments = samples.Moments ?? throw new ArgumentException("The segment has no displacement moments.", nameof(samples));
        var n = moments.AtomCount;
        if (reference.Length != n) throw new ArgumentException($"The reference has {reference.Length} sites for {n} atoms.", nameof(reference));
        var (b, last) = (samples.BaseStep, samples.LastStep);
        var l0 = BlockStatistics.BaseBlockLength(plan.ThermodynamicStride, plan.StructuralStride);
        if (moments.BaseStep != b || moments.BaseBlockSteps != l0) throw new ArgumentException("The moments do not belong to this segment.", nameof(samples));
        var structural = samples.Structural;
        var thermodynamic = samples.Thermodynamic;
        var ns = structural.Count;
        if (moments.SampleCount != ns) throw new InvalidOperationException($"{moments.SampleCount} displacement samples for {ns} structural samples.");
        var m0 = (last - b) / l0;
        var unavailable = new Estimate(null, null, EstimateStatus.Unavailable, ns, l0, m0, b);
        var none = new GaussianReflection(null, unavailable);
        if (ns < 2 || thermodynamic.Count == 0) return new AtomicDisplacementStatistics(ns, null, unavailable, null, null, null, none, none, none, null);

        // 全標本のモーメント (閉じたブロック + いまのブロック) と ā
        var total = new double[n * AtomDisplacementMoments.Components];
        long totalCount = 0;
        for (var j = 0; j < moments.ClosedBlocks; j++)
        {
            AtomDisplacementMoments.Merge(total, totalCount, moments.Block(j), moments.BlockCount(j));
            totalCount += moments.BlockCount(j);
        }
        AtomDisplacementMoments.Merge(total, totalCount, moments.Current, moments.CurrentCount);
        totalCount += moments.CurrentCount;
        var lattice = new CompensatedSum();
        foreach (var x in thermodynamic) lattice.Add(x.LatticeConstantA);
        var a = lattice.Value / thermodynamic.Count;
        var nc = plan.CellsPerEdge;
        var scale = nc * a * (nc * a);
        var finite = double.IsFinite(scale) && scale > 0 && a > 0; // 261217Cl 変更 (I42-D D229): 正の ā でも尺度が 0 へアンダーフローしたら取得不能
        Vec3d[] g = [new(nc, nc, nc), new(2 * nc, 2 * nc, 2 * nc), new(2 * nc, 0, 0)];
        var phase0 = new double[3 * n]; // G·sᵢ⁰ の小数部分 (G は整数)
        for (var i = 0; i < n; i++)
            for (var r = 0; r < 3; r++)
            {
                var w = Vec3d.Dot(g[r], reference[i]);
                phase0[3 * i + r] = w - Math.Round(w);
            }

        CompensatedSum trace = new(), position = new(), xx = new(), yy = new(), zz = new(), xy = new(), xz = new(), yz = new();
        var amplitude = new CompensatedSum[6];
        var traces = new double[n];
        var table = includeAtoms && finite ? new AtomDisplacement[n] : null;
        for (var i = 0; i < n; i++)
        {
            var o = i * AtomDisplacementMoments.Components;
            var mu = new Vec3d(total[o], total[o + 1], total[o + 2]);
            var c = new SymmetricTensor3(total[o + 3] / totalCount, total[o + 4] / totalCount, total[o + 5] / totalCount, total[o + 6] / totalCount, total[o + 7] / totalCount, total[o + 8] / totalCount);
            traces[i] = c.Trace;
            trace.Add(c.Trace);
            position.Add(mu.LengthSquared);
            xx.Add(c.XX);
            yy.Add(c.YY);
            zz.Add(c.ZZ);
            xy.Add(c.XY);
            xz.Add(c.XZ);
            yz.Add(c.YZ);
            AddAmplitudes(amplitude, phase0.AsSpan(3 * i, 3), nc, mu.X, c.XX, total[o + 9], total[o + 10] / totalCount);
            if (table is not null)
            {
                var u = scale * c;
                if (!(mu.IsFinite && u.IsFinite))
                    table = null;
                else table[i] = new AtomDisplacement(i, reference[i], mu, c, u);
            }
        }
        var uIso = scale * (trace.Value / n) / 3;
        var meanU = scale * new SymmetricTensor3(xx.Value / n, yy.Value / n, zz.Value / n, xy.Value / n, xz.Value / n, yz.Value / n);
        var traceSd = scale * (BlockStatistics.Spread(traces, 0, n) / Math.Sqrt(n));
        var observed = new CompensatedSum[6];
        foreach (var s in structural) AddObserved(observed, s);
        double Observed(int r) => Square(observed[2 * r].Value / ns, observed[2 * r + 1].Value / ns);
        double Gaussian(int r) => Square(amplitude[2 * r].Value / n, amplitude[2 * r + 1].Value / n);

        // ブロックの標本数の検査 (最小の長さの完成ブロックで、熱力学・構造とも正でそろう。I29-D D157)
        var missing = !Uniform(thermodynamic.Select(x => x.Step), b, l0, m0) || !Uniform(structural.Select(x => x.Step), b, l0, m0);
        var cache = new Dictionary<(int, int), double[][]>();
        double[] Resample(int which, int k, int m)
        {
            if (!cache.TryGetValue((k, m), out var f)) cache[(k, m)] = f = LeaveOneOut(samples, moments, nc, phase0, l0, k, m);
            return f[which];
        }
        Estimate Make(int which, double value) => !double.IsFinite(value) ? unavailable with { Issue = EstimateIssue.NonFiniteValue }
            : missing ? new Estimate(value, null, EstimateStatus.MeanOnly, ns, l0, m0, b, Issue: EstimateIssue.MissingSamples)
            : BlockStatistics.FromLeaveOneOut(value, ns, l0, m0, b, (k, m) => Resample(which, k, m));
        //GaussianReflection Reflection(int r) => new(Finite(Gaussian(r)), Make(1 + r, Observed(r) - Gaussian(r))); // 261218Cl 変更前 (I76-D D541)
        GaussianReflection Reflection(int r) => gaussianReflections ? new(Finite(Gaussian(r)), Make(1 + r, Observed(r) - Gaussian(r))) : none;
        return new AtomicDisplacementStatistics(ns, finite ? a : null, finite ? Make(0, uIso) : unavailable with { Issue = EstimateIssue.NonFiniteValue },
            finite && meanU.IsFinite ? meanU : null, finite ? Finite(nc * a * Math.Sqrt(position.Value / n)) : null, finite ? Finite(traceSd) : null,
            Reflection(0), Reflection(1), Reflection(2), table is null ? null : new AtomDisplacementTable(table));
    }

    static double? Finite(double x) => double.IsFinite(x) ? x : null;

    static double Square(double re, double im) => re * re + im * im;

    /// <summary>261217Cl 追加: (b, b + m0·l0] の各ブロックの標本数が正でそろうか</summary>
    static bool Uniform(IEnumerable<long> steps, long b, long l0, long m0)
    {
        if (m0 == 0) return true;
        var counts = new long[checked((int)m0)];
        foreach (var s in steps)
            if (s <= b + m0 * l0) counts[(s - b - 1) / l0]++;
        return counts[0] > 0 && Array.TrueForAll(counts, x => x == counts[0]);
    }

    /// <summary>261217Cl 追加: 原子 1 つの (n, μ, M, μp, Mpp) の a に b を合わせる (a を書き換える)</summary>
    static void Combine(Span<double> a, ReadOnlySpan<double> b)
    {
        double na = a[0], nb = b[0];
        if (nb == 0) return;
        if (na == 0)
        {
            b[..Slot].CopyTo(a);
            return;
        }
        var total = na + nb;
        double wb = nb / total, f = na / total * nb;
        double ex = b[1] - a[1], ey = b[2] - a[2], ez = b[3] - a[3];
        a[0] = total;
        a[1] += wb * ex;
        a[2] += wb * ey;
        a[3] += wb * ez;
        a[4] += b[4] + f * ex * ex;
        a[5] += b[5] + f * ey * ey;
        a[6] += b[6] + f * ez * ez;
        a[7] += b[7] + f * ex * ey;
        a[8] += b[8] + f * ex * ez;
        a[9] += b[9] + f * ey * ez;
        var ep = b[10] - a[10];
        a[10] += wb * ep;
        a[11] += b[11] + f * ep * ep;
    }

    /// <summary>261217Cl 追加 (I40-P P198): 段 k (長さ l0·2ᵏ) の最初の m 個のブロックを 1 つずつ除いた [U_iso, 差 111, 差 222, 差 200] の列。
    /// 原子ごとに段のブロックのモーメントを作り、前からと後ろからの累積を合わせて除外後のモーメントを中心化したまま O(N·m) で求める。
    /// ā と観測の S̄ も同じブロックを除く。持っているブロック (長さ B) より短い段は求められない (160 個で合わせる規則で起きない)</summary>
    static double[][] LeaveOneOut(SegmentSamples samples, AtomDisplacementMoments moments, int nc, double[] phase0, long l0, int k, int m)
    {
        var b = samples.BaseStep;
        var shift = 0;
        while (l0 << shift < moments.BlockSteps) shift++;
        if (k < shift) throw new InvalidOperationException($"Level {k} is shorter than the kept blocks of {moments.BlockSteps} steps.");
        var group = 1 << (k - shift);
        var length = l0 << k;
        var end = b + m * length;
        var closed = moments.ClosedBlocks;
        var available = closed + (moments.CurrentCount > 0 && samples.LastStep >= b + (closed + 1) * moments.BlockSteps ? 1 : 0);
        if ((long)m * group > available) throw new InvalidOperationException($"{m} blocks of level {k} need {(long)m * group} kept blocks, {available} are complete.");

        // ā と観測の S のブロックの和
        var (aBlock, aCount) = (new CompensatedSum[m], new long[m]);
        foreach (var x in samples.Thermodynamic)
        {
            if (x.Step > end) break;
            var j = (int)((x.Step - b - 1) / length);
            aBlock[j].Add(x.LatticeConstantA);
            aCount[j]++;
        }
        var (sBlock, sCount) = (new CompensatedSum[6 * m], new long[m]);
        foreach (var x in samples.Structural)
        {
            if (x.Step > end) break;
            var j = (int)((x.Step - b - 1) / length);
            AddObserved(sBlock.AsSpan(6 * j, 6), x);
            sCount[j]++;
        }

        // 原子ごとの除外後のモーメントから tr C と振幅
        var traces = new CompensatedSum[m];
        var amplitudes = new CompensatedSum[6 * m];
        var level = new double[m * Slot];
        var prefix = new double[(m + 1) * Slot];
        var suffix = new double[(m + 1) * Slot];
        Span<double> one = stackalloc double[Slot], left = stackalloc double[Slot];
        var n = moments.AtomCount;
        for (var i = 0; i < n; i++)
        {
            var o = i * AtomDisplacementMoments.Components;
            level.AsSpan().Clear();
            for (var j = 0; j < m; j++)
            {
                var target = level.AsSpan(j * Slot, Slot);
                for (var q = j * group; q < (j + 1) * group; q++)
                {
                    var block = q < closed ? moments.Block(q) : moments.Current;
                    one[0] = q < closed ? moments.BlockCount(q) : moments.CurrentCount;
                    block.Slice(o, AtomDisplacementMoments.Components).CopyTo(one[1..]);
                    Combine(target, one);
                }
            }
            prefix.AsSpan(0, Slot).Clear();
            for (var j = 0; j < m; j++)
            {
                prefix.AsSpan(j * Slot, Slot).CopyTo(prefix.AsSpan((j + 1) * Slot, Slot));
                Combine(prefix.AsSpan((j + 1) * Slot, Slot), level.AsSpan(j * Slot, Slot));
            }
            suffix.AsSpan(m * Slot, Slot).Clear();
            for (var j = m - 1; j >= 0; j--)
            {
                level.AsSpan(j * Slot, Slot).CopyTo(suffix.AsSpan(j * Slot, Slot));
                Combine(suffix.AsSpan(j * Slot, Slot), suffix.AsSpan((j + 1) * Slot, Slot));
            }
            for (var j = 0; j < m; j++)
            {
                prefix.AsSpan(j * Slot, Slot).CopyTo(left);
                Combine(left, suffix.AsSpan((j + 1) * Slot, Slot));
                var count = left[0];
                var c = new SymmetricTensor3(left[4] / count, left[5] / count, left[6] / count, left[7] / count, left[8] / count, left[9] / count);
                traces[j].Add(c.Trace);
                AddAmplitudes(amplitudes.AsSpan(6 * j, 6), phase0.AsSpan(3 * i, 3), nc, left[1], c.XX, left[10], left[11] / count);
            }
        }

        double aTotal = Sum(aBlock), aN = aCount.Sum();
        var sTotal = new double[6];
        for (var c = 0; c < 6; c++)
        {
            var sum = new CompensatedSum();
            for (var j = 0; j < m; j++) sum.Add(sBlock[6 * j + c].Value);
            sTotal[c] = sum.Value;
        }
        double sN = sCount.Sum();
        var f = new double[4][];
        for (var w = 0; w < 4; w++) f[w] = new double[m];
        for (var j = 0; j < m; j++)
        {
            var a = (aTotal - aBlock[j].Value) / (aN - aCount[j]);
            f[0][j] = nc * a * (nc * a) * (traces[j].Value / n) / 3;
            var sn = sN - sCount[j];
            for (var r = 0; r < 3; r++)
            {
                var observed = Square((sTotal[2 * r] - sBlock[6 * j + 2 * r].Value) / sn, (sTotal[2 * r + 1] - sBlock[6 * j + 2 * r + 1].Value) / sn);
                f[1 + r][j] = observed - Square(amplitudes[6 * j + 2 * r].Value / n, amplitudes[6 * j + 2 * r + 1].Value / n);
            }
        }
        return f;
    }

    static double Sum(CompensatedSum[] blocks)
    {
        var sum = new CompensatedSum();
        foreach (var x in blocks) sum.Add(x.Value);
        return sum.Value;
    }

    /// <summary>261217Cl 追加: 原子 1 つのガウス近似の振幅 exp[−2πi(G·sᵢ⁰ + G·μ) − 2π²GᵀCG] を 3 反射の実部・虚部へ足す (G·sᵢ⁰ は小数部分 phase0)。
    /// 261217Cl 変更 (I41-D P203・I41-P P203): G に沿った射影で G·μ = f·m、GᵀCG = f²·v (111: f = nc・222: f = 2nc で p = d′ₓ + d′ᵧ + d′_z の平均 meanP と分散 varianceP、
    /// 200: f = 2nc で d′ₓ の平均 meanX と分散 cxx)。6 成分の二次形式は大きな成分の打ち消しで負や過大になった。
    /// 261217Cl 変更 (I42-P P207・I42-D P210): f·m は m の整数部分を先に除いてから掛ける (m − round(m) は正確。f は整数なので位相は同じ。積の丸めは ≲ f·2⁻⁵⁴、I44 D233)。
    /// 積 f·m を先に丸めると、大きな整数像 (2³⁰ 程度) で小数部分が失われ、静止配置でも観測との差が 10⁻⁶ 出た</summary>
    static void AddAmplitudes(Span<CompensatedSum> amplitude, ReadOnlySpan<double> phase0, int nc, double meanX, double cxx, double meanP, double varianceP)
    {
        for (var r = 0; r < 3; r++)
        {
            var (factor, mean, variance) = r switch { 0 => (nc, meanP, varianceP), 1 => (2 * nc, meanP, varianceP), _ => (2 * nc, meanX, cxx) };
            var shift = factor * (mean - Math.Round(mean));
            var damping = Math.Exp(-2 * Math.PI * Math.PI * factor * (double)factor * variance);
            var (sin, cos) = Math.SinCos(-2 * Math.PI * (phase0[r] + (shift - Math.Round(shift))));
            amplitude[2 * r].Add(damping * cos);
            amplitude[2 * r + 1].Add(damping * sin);
        }
    }

    /// <summary>261217Cl 追加: 観測の S_h の実部・虚部 (111・222・200 の順) を足す</summary>
    static void AddObserved(Span<CompensatedSum> sums, StructuralSample s)
    {
        sums[0].Add(s.S111.Real);
        sums[1].Add(s.S111.Imaginary);
        sums[2].Add(s.S222.Real);
        sums[3].Add(s.S222.Imaginary);
        sums[4].Add(s.S200.Real);
        sums[5].Add(s.S200.Imaginary);
    }
}
