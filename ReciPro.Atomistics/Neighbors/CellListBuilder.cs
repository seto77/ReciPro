using ReciPro.Atomistics.Model;

namespace ReciPro.Atomistics.Neighbors;

/// <summary>261216Cl 追加 (M2b): 近接リストの対の候補の作り方</summary>
public enum NeighborBuildMethod
{
    /// <summary>隣のビンだけで全体のビンの半分以下になるなら cell list、ならなければ全対 (ビンが各軸 3 以下なら候補は全対と同じなので全対)</summary>
    Auto,

    /// <summary>全対 O(N²)</summary>
    AllPairs,

    /// <summary>cell list (ビンが少なければ候補は全対と同じ。試験と性能の比較用にも使う)</summary>
    CellList,
}

/// <summary>261216Cl 追加 (M2b): cell list で候補の対を作り、全対の作り方 (<see cref="VerletList"/>) と同じ判定 (同じ <see cref="RoundingImage"/> の Reduce と r² &lt; R²) で対を選ぶ。
/// 候補が「全対で数える対」をすべて含めば、一覧は全対の作り方と同じ: 判定は対ごとに同じ式 (i &lt; j の向きの差から) で順によらないので、原子 i ごとに候補 j &gt; i を判定し、
/// 通った j だけを並べ替えて辞書順に足す (候補は通る対の数倍以上あり、候補をすべて並べ替えると全対より遅くなった)。
///
/// 漏れない理由: 全対で数える対は、選んだ像の真の距離が R + E (E = <see cref="RoundingImage.DistanceErrorBoundA"/>) 未満なので、真の最小像の距離 d も R + E 未満。
/// 真の分率の差の軸 k の成分は、最小像で |sₖ − mₖ| ≤ d/hₖ (H⁻¹ の第 k 行の長さが 1/hₖ)。1/hₖ の上限は ‖Bₖ‖ + ρ/(1 − ρ)·maxᵢ‖Bᵢ‖ (Bᵢ は計算した B の行。
/// <see cref="Cell.NearestImage"/> と同じ導出) を丸めの分 16u だけ広げたもの。原子 1 つの計算した分率座標の誤差は ρ·‖s‖∞ ≤ ρ·a/(1 − ρ) (B·x − s = (B·H − I)s。
/// 内積の丸めは ρ の余裕に含まれる。<see cref="RoundingImage"/> と同じく 2 倍の余裕で ε = 2ρ·max(1, a)/(1 − 2ρ))。
/// 計算した分率座標を [0, 1) へ折り返した値 w (w = ŝ − floor(ŝ) は ŝ ≥ 0 か ŝ ≤ −½ なら正確 (Sterbenz)。−½ &lt; ŝ &lt; 0 だけ丸め ≤ u/2 が入り、1.0 になれば最後のビンにする) どうしの周期の距離は
/// D = (R + E)·(1/hₖ の上限) + 2ε 未満。
/// 261216Cl 変更 (I11-D D09・I11-P P20): 丸めは分率の単位でどれも余裕 <see cref="BinMargin"/> = 10⁻¹² よりずっと小さい: 折り返し ≤ u/2、ビンの番号の掛け算 w·nₖ の誤差は
/// 番号の単位で ≤ nₖ·u なので分率に戻して ≤ u、1/q の割り算は相対 ≤ u (floor(fl(1/q)) なので計算した q ≤ 1/nₖ は厳密には (1 + u) 倍まで破れうるが、余裕の中)。
/// よって q = D + 10⁻¹² ≤ 1/nₖ なら、数える対の 2 原子は割り当ての丸めを含めても幅 1/nₖ より近く、ビンは同じか周期で隣。
/// nₖ ≤ 3 の軸は隣のビンが全体を覆うので、この幅の議論は要らない (q ≥ 1 で 1 にした軸も)。ビンを減らすのは常に安全 (幅が広がるだけ)。
///
/// 隣のビンは軸ごとに重複を除く: nₖ ≥ 3 は −1・0・+1、nₖ = 2 は 0・+1 (−1 と +1 が同じビン)、nₖ = 1 は 0 だけ。各原子はちょうど 1 つのビンにあるので、候補に重複は無い。
/// ビンの数は軸ごとに <see cref="MaxBinsPerAxis"/>、合計を max(27, 2N) (と <see cref="MaxBins"/>) までに抑える (疎な系で配列が原子数より大きくならない)。
/// 作業の配列は使い回す (作り直しのたびに確保しない)。スレッド安全ではない (<see cref="VerletList"/> の中だけで使う)</summary>
internal sealed class CellListBuilder
{
    /// <summary>261216Cl 追加 (M2b): ビンの幅に足す分率の余裕 (折り返しの丸め ≤ u/2、ビンの番号 w·n の丸め ≤ u、1/q の丸めを十分に覆う)</summary>
    internal const double BinMargin = 1e-12;

    /// <summary>261216Cl 追加 (M2b): 軸ごとのビンの数の上限</summary>
    internal const int MaxBinsPerAxis = 1 << 10;

    /// <summary>261216Cl 追加 (M2b): ビンの合計の上限</summary>
    internal const int MaxBins = 1 << 21;

    int[] binOfAtom = [], binStart = [], binFill = [], binAtoms = [], accepted = []; // 261216Cl 追加 (M2b): 作業の配列 (使い回す)。binFill は詰めた後、ビンごとの「番号が i より大きい最初の原子」の位置に使う

    /// <summary>261216Cl 追加 (M2b): 軸ごとのビンの数。reachA は R + E (数える対の真の距離の上限)、fractionalMax は原子の分率座標の計算値の最大 a</summary>
    internal static (int N0, int N1, int N2) BinCounts(Cell cell, double reachA, double fractionalMax, int atomCount)
    {
        var inverse = cell.InverseH;
        double b0 = new Vec3d(inverse.M00, inverse.M01, inverse.M02).Length, b1 = new Vec3d(inverse.M10, inverse.M11, inverse.M12).Length, b2 = new Vec3d(inverse.M20, inverse.M21, inverse.M22).Length;
        var rho = cell.InverseResidual;
        var spill = rho / (1 - rho) * Math.Max(b0, Math.Max(b1, b2));
        var eta = 2 * rho;
        var error = eta * Math.Max(1, fractionalMax) / (1 - eta) * (1 + 4 * Cell.RoundingUnit); // ε
        var widen = reachA * (1 + 16 * Cell.RoundingUnit);
        int n0 = Count(widen * (b0 + spill)), n1 = Count(widen * (b1 + spill)), n2 = Count(widen * (b2 + spill));
        var limit = Math.Min(MaxBins, Math.Max(27L, 2L * atomCount));
        while ((long)n0 * n1 * n2 > limit)
        {
            // 最も多い軸を半分にする (減らすのは安全)
            if (n0 >= n1 && n0 >= n2) n0 = Math.Max(1, n0 / 2);
            else if (n1 >= n2) n1 = Math.Max(1, n1 / 2);
            else n2 = Math.Max(1, n2 / 2);
        }
        return (n0, n1, n2);

        int Count(double reachFraction)
        {
            var width = reachFraction + 2 * error + BinMargin;
            // NaN・+∞ も 1。q ≥ 1 は RoundingImage の 2 つの条件 (η·S < ½・2·reach < 幅の下限) がともに限界の 10⁻¹² 以内のときだけ起きる (2ε = η·S。試験 ZeroBinFormulaFallsBackToOneBin) 261216Cl 追加
            return !(width < 1) ? 1 : (int)Math.Min(MaxBinsPerAxis, Math.Floor(1 / width));
        }
    }

    /// <summary>261216Cl 追加 (M2b): 隣のビンだけで全体の半分以下か (<see cref="NeighborBuildMethod.Auto"/> の判定)</summary>
    internal static bool Worthwhile((int N0, int N1, int N2) bins) => 2L * Math.Min(bins.N0, 3) * Math.Min(bins.N1, 3) * Math.Min(bins.N2, 3) <= (long)bins.N0 * bins.N1 * bins.N2;

    /// <summary>261216Cl 追加 (M2b): r² &lt; radius2 の対 i &lt; j を辞書順に pairs へ足す (pairs は呼ぶ側が Clear する)。座標は有限 (呼ぶ側が確かめる)。
    /// image は全対の作り方と同じもの、bins は <see cref="BinCounts"/> の値 (それより少なくてもよい)</summary>
    internal void Build(Cell cell, ReadOnlySpan<double> x, ReadOnlySpan<double> y, ReadOnlySpan<double> z, in RoundingImage image, double radius2, (int N0, int N1, int N2) bins, PairListBuffer pairs)
    {
        var n = x.Length;
        var (n0, n1, n2) = bins;
        var binCount = n0 * n1 * n2;
        if (binOfAtom.Length < n) (binOfAtom, binAtoms, accepted) = (new int[n], new int[n], new int[n]);
        if (binStart.Length < binCount + 1) (binStart, binFill) = (new int[binCount + 1], new int[binCount]);
        Array.Clear(binStart, 0, binCount + 1);

        // 原子をビンへ (数え上げの整列。原子の番号の順に入れるので、各ビンの中は番号の昇順)
        var inverse = cell.InverseH;
        for (var i = 0; i < n; i++)
        {
            var s = inverse * new Vec3d(x[i], y[i], z[i]);
            var c = Index(s.X, n0) + n0 * (Index(s.Y, n1) + n1 * Index(s.Z, n2));
            binOfAtom[i] = c;
            binStart[c + 1]++;
        }
        for (var c = 0; c < binCount; c++)
        {
            binStart[c + 1] += binStart[c];
            binFill[c] = binStart[c];
        }
        for (var i = 0; i < n; i++) binAtoms[binFill[binOfAtom[i]]++] = i;
        for (var c = 0; c < binCount; c++) binFill[c] = binStart[c]; // ビンごとの位置 (i は昇順に回るので、各ビンの「i 以下の原子」は増える一方で、位置は前へ進めるだけでよい)

        // 軸ごとの隣 (重複を除く)
        int[] offsets0 = Offsets(n0), offsets1 = Offsets(n1), offsets2 = Offsets(n2);
        for (var i = 0; i < n; i++)
        {
            var c = binOfAtom[i];
            int c0 = c % n0, c1 = c / n0 % n1, c2 = c / (n0 * n1);
            double xi = x[i], yi = y[i], zi = z[i];
            var count = 0;
            foreach (var o2 in offsets2)
                foreach (var o1 in offsets1)
                    foreach (var o0 in offsets0)
                    {
                        var neighbor = (c0 + o0 + n0) % n0 + n0 * ((c1 + o1 + n1) % n1 + n1 * ((c2 + o2 + n2) % n2));
                        int p = binFill[neighbor], end = binStart[neighbor + 1];
                        while (p < end && binAtoms[p] <= i) p++;
                        binFill[neighbor] = p;
                        foreach (var j in binAtoms.AsSpan(p, end - p)) // 番号が i より大きい原子
                        {
                            // 全対の作り方 (VerletList.Build) と同じ式
                            double dx = xi - x[j], dy = yi - y[j], dz = zi - z[j];
                            image.Reduce(ref dx, ref dy, ref dz);
                            if (dx * dx + dy * dy + dz * dz < radius2) accepted[count++] = j;
                        }
                    }
            var js = accepted.AsSpan(0, count);
            js.Sort(); // 通った j だけを並べ替えて辞書順に
            foreach (var j in js) pairs.Add(i, j);
        }

        static int Index(double s, int bins)
        {
            var w = s - Math.Floor(s);
            var k = (int)(w * bins);
            return k < bins ? k : bins - 1; // 負の微小値で w = 1.0 になったとき
        }

        static int[] Offsets(int bins) => bins >= 3 ? Three : bins == 2 ? Two : One;
    }

    static readonly int[] Three = [-1, 0, 1], Two = [0, 1], One = [0]; // 261216Cl 追加 (M2b): 軸ごとの隣のずれ (重複を除いたもの)
}
