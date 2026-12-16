using ReciPro.Atomistics.Model;

namespace ReciPro.Atomistics.Neighbors;

/// <summary>261216Cl 追加 (M2b): 近接リストの対の候補の作り方</summary>
public enum NeighborBuildMethod
{
    /// <summary>261216Cl 追加 (M2b): 隣のビンの重みが全体の 0.35 以下 (20·Π cₖ ≤ 7·Π nₖ、cₖ = 1 (nₖ = 1)・3 (nₖ ≥ 2)) なら cell list、ならなければ全対 (<see cref="CellListBuilder.Worthwhile"/>)。
    /// 261216Cl 変更 (I11 のワークフロー P1・I12-D D13・I12-P P27): 以前は「半分以下」(完全な格子の立方体だけの測定で決めていた)</summary>
    Auto,

    /// <summary>261216Cl 追加 (M2b): 全対 O(N²) の判定で Verlet リストの対を集める (<see cref="ReciPro.Atomistics.Forces.NeighborMode.AllPairs"/> とは別。どの作り方でも力場に渡すのは対の一覧)</summary>
    AllPairs,

    /// <summary>261216Cl 追加 (M2b): cell list (ビンが少なければ候補は全対と同じ。試験と性能の比較用にも使う)</summary>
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
/// 261216Cl 追加 (I11 のワークフロー DOC1): 内積の丸めが ρ に入る理由: |fl(B̂x)ₖ − (B̂x)ₖ| ≤ γ₃Σⱼ|B̂ₖⱼ||xⱼ| で、x = Hs から |xⱼ| ≤ Σₗ|Hⱼₗ|·‖s‖∞ なので ≤ γ₃·spread·‖s‖∞
/// (spread = ‖|B̂||H|‖∞)。ρ の余裕 16u(1 + spread) は、これと ρ を作るときの fl(B̂H − I) の丸めの両方を覆う。正確な照合 (試験 BinWidthLemmasHoldExactly) では
/// 誤差は ρ‖s‖∞ のほぼ 1 倍まで届くので、実際の余裕は 2 倍にした ε の側にある (誤差は ε の 0.5 倍まで)。
/// 261216Cl 追加 (I12-D D11・I12-P P24): これは通常の相対誤差の模型での導出。積が非正規数へ落ちると絶対誤差が加わる (例: 一辺 12 Å の立方に x = 2⁻¹⁰⁷⁴ Å で計算した分率は 0) が、
/// ε の max(1, a) による余裕が覆う (絶対誤差は 10⁻³⁰⁰ 級)。
/// 計算した分率座標を [0, 1) へ折り返した値 w (w = ŝ − floor(ŝ) は ŝ ≥ 0 か ŝ ≤ −½ なら正確 (Sterbenz)。−½ &lt; ŝ &lt; 0 だけ丸め ≤ u/2 が入り、1.0 になれば最後のビンにする) どうしの周期の距離は
/// D = (R + E)·(1/hₖ の上限) + 2ε 未満。
/// 261216Cl 変更 (I11-D D09・I11-P P20): 丸めは分率の単位でどれも余裕 <see cref="BinMargin"/> = 10⁻¹² よりずっと小さい: 折り返し ≤ u/2、ビンの番号の掛け算 w·nₖ の誤差は
/// 番号の単位で ≤ nₖ·u なので分率に戻して ≤ u、1/q の割り算は相対 ≤ u (floor(fl(1/q)) なので計算した q ≤ 1/nₖ は厳密には (1 + u) 倍まで破れうるが、余裕の中)。
/// よって q = D + 10⁻¹² ≤ 1/nₖ なら、数える対の 2 原子は割り当ての丸めを含めても幅 1/nₖ より近く、ビンは同じか周期で隣。
/// nₖ ≤ 3 の軸は隣のビンが全体を覆うので、この幅の議論は要らない (q ≥ 1 で 1 にした軸も)。ビンを減らすのは常に安全 (幅が広がるだけ)。
///
/// 隣のビンは軸ごとに重複を除く: nₖ ≥ 3 は −1・0・+1、nₖ = 2 は 0・+1 (−1 と +1 が同じビン)、nₖ = 1 は 0 だけ。各原子はちょうど 1 つのビンにあるので、候補に重複は無い。
/// ビンの数は軸ごとに <see cref="MaxBinsPerAxis"/>、合計を min(<see cref="MaxBins"/>, max(27, 2N)) までに抑える (binStart はさらに 1 要素。疎な系でも配列の容量は原子数の 2 倍ほど。
/// 261216Cl 変更 (I11 のワークフロー・I12-P P28): 以前は「原子数より大きくならない」、次に「原子数の 2 倍ほど (最小 28) まで」)。
/// 作業の配列は使い回す (作り直しのたびに確保しない)。スレッド安全ではない (<see cref="VerletList"/> の中だけで使う)</summary>
internal sealed class CellListBuilder
{
    /// <summary>261216Cl 追加 (M2b): ビンの幅に足す分率の余裕 (折り返しの丸め ≤ u/2、ビンの番号 w·n の丸め ≤ u、1/q の丸めを十分に覆う)。
    /// 261216Cl 追加 (I11 のワークフロー DOC2): 到達の項の (1 + 16u) は reach = fl(R + E_b)・行の長さ・spill・積の丸めを、この余裕は折り返し・w·n・1/q・幅の和の丸めを覆う。
    /// どちらも、ε を 2 倍にした余り 2ε − 2ρ·max(1, a)/(1 − ρ) = 2ρ·max(1, a)/((1 − 2ρ)(1 − ρ)) ≥ 2ρ·max(1, a) ≥ 32u (ρ ≥ 16u) が、それらの演算の実際の丸め (u の数倍) を重ねて覆い、
    /// spill の不足 ((R + E_b)·spill &lt; ρ/2) もこの余りに入る (10⁻¹² という値そのものを覆うのではない)。
    /// 変異試験で (1 + 16u)・spill・この余裕を外しても一覧が変わらないのはこのため (一覧について等価な変異。ビンの数と Auto の選択は変わりうる)。
    /// E_b·‖B̂ₖ‖ は平たい直方のセルで ρ を大きく上回りうる (一辺 10⁵ × 12 × 12 Å で E_b/12 Å ≈ 1.2×10⁻¹⁰、ρ ≈ 3.6×10⁻¹⁵) ので、証明の上では外せない。
    /// 261216Cl 変更 (I12-D D12・I12-P P25): 以前は「≥ 64u (ρ ≥ 16u(1 + spread) ≥ 32u)」「E_b は ρ を上回りうる」と書いていた (spread は計算値で 1 をわずかに下回りうる。E_b は長さ)</summary>
    internal const double BinMargin = 1e-12;

    /// <summary>261216Cl 追加 (M2b): 軸ごとのビンの数の上限</summary>
    internal const int MaxBinsPerAxis = 1 << 10;

    /// <summary>261216Cl 追加 (M2b): ビンの合計の上限</summary>
    internal const int MaxBins = 1 << 21;

    /// <summary>261216Cl 追加 (I11 のワークフロー P2): 通った j の数がこれ以下なら挿入整列 (それより多いと Span.Sort。密な塊で挿入整列だけだと数十倍遅い)</summary>
    internal const int InsertionSortLimit = 64;

    int[] binOfAtom = [], binStart = [], binFill = [], binAtoms = [], accepted = []; // 261216Cl 追加 (M2b): 作業の配列 (使い回す)。binFill は詰めた後、ビンごとの「番号が i より大きい最初の原子」の位置に使う
    double[] binX = [], binY = [], binZ = []; // 261216Cl 追加 (I11 のワークフロー P2): binAtoms の順に写した座標 (値をそのまま写すので、差は全対と同じビット)

    /// <summary>261216Cl 追加 (M2b): 軸ごとのビンの数。reachA は R + E (数える対の真の距離の上限)、fractionalMax は原子の分率座標の計算値の最大 a。
    /// 261216Cl 追加 (I12-D D15): ε と到達の項の式は、試験 BinWidthLemmasHoldExactly と ZeroBinFormulaFallsBackToOneBin が書き写して照合している。式を変えたら試験の写しも直す</summary>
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

        int Count(double reachFraction) // 261216Cl 追加 (M2b)
        {
            var width = reachFraction + 2 * error + BinMargin;
            // NaN・+∞ も 1。q ≥ 1 は RoundingImage の 2 つの条件 (η·S < ½・2·reach < 幅の下限) がともに限界の 10⁻¹² 以内のときだけ起きる (2ε = η·S。試験 ZeroBinFormulaFallsBackToOneBin) 261216Cl 追加
            return !(width < 1) ? 1 : (int)Math.Min(MaxBinsPerAxis, Math.Floor(1 / width));
        }
    }

    /// <summary>261216Cl 追加 (M2b): cell list が全対より速いと見込めるか (<see cref="NeighborBuildMethod.Auto"/> の判定)。隣のビンの重み f = Π cₖ/Π nₖ が 0.35 以下 (cₖ は下の 261216Cl 変更 (I12)。I11 の時点では cₖ = min(nₖ, 3) で、f は隣のビンの割合)。
    /// 261216Cl 変更 (I11 のワークフロー P1): 以前は f ≤ ½。BDN (ReciPro.Benchmarks の VerletListBuildBenchmark、Ar の FCC、乱れ 3 通り: 完全な格子・0.1 Å のゆらぎ・ゆらぎと番号の混ぜ) で、
    /// cell list の候補 1 つの手間は全対の 1 対の約 2.5 倍 (2 ビンの軸があると約 3.4 倍) で、損得の分かれ目は f ≈ 0.4。
    /// f = 0.375〜0.5 の (4, 4, 4)・(5, 4, 3)・(3, 3, 6)・(2, 2, 8) はゆらいだ配置で全対の 0.75〜0.94 倍に遅く、f ≤ 0.27 の (5, 5, 4)・(5, 5, 5)・(6, 6, 6) は 1.45〜3.4 倍速い。
    /// 一覧はどちらでも同じなので、この判定は速さだけに効く。
    /// 261216Cl 変更 (I12-D D13・I12-P P27): 2 ビンの軸は 3 ビンの軸と同じ重さに数える (cₖ = 3)。2 ビンの軸は候補が軸の全体に及び、候補 1 つの手間も重い:
    /// 追加の BDN で (2, 2, 9) (f = 0.333) はゆらいだ配置で全対の 0.86 倍に遅く、(5, 4, 4) (f = 0.3375) は 1.16 倍速かった。
    /// 測った 10 形のうち、ゆらぎの列で速い方を選ばないのは 9³ (4, 4, 4) だけ (全対を選ぶが、cell list は 1.06 倍)</summary>
    //internal static bool Worthwhile((int N0, int N1, int N2) bins) => 2L * Math.Min(bins.N0, 3) * Math.Min(bins.N1, 3) * Math.Min(bins.N2, 3) <= (long)bins.N0 * bins.N1 * bins.N2; // 261216Cl 変更前
    //internal static bool Worthwhile((int N0, int N1, int N2) bins) => 20L * Math.Min(bins.N0, 3) * Math.Min(bins.N1, 3) * Math.Min(bins.N2, 3) <= 7L * bins.N0 * bins.N1 * bins.N2; // 261216Cl 変更 (P1)、変更前 (I12)
    internal static bool Worthwhile((int N0, int N1, int N2) bins) => 20L * (bins.N0 == 1 ? 1 : 3) * (bins.N1 == 1 ? 1 : 3) * (bins.N2 == 1 ? 1 : 3) <= 7L * bins.N0 * bins.N1 * bins.N2; // 261216Cl 変更 (I12)

    /// <summary>261216Cl 追加 (M2b): r² &lt; radius2 の対 i &lt; j を辞書順に pairs へ足す (pairs は呼ぶ側が Clear する)。座標は有限 (呼ぶ側が確かめる)。
    /// image は全対の作り方と同じもの、bins は <see cref="BinCounts"/> の値 (それより少なくてもよい)</summary>
    internal void Build(Cell cell, ReadOnlySpan<double> x, ReadOnlySpan<double> y, ReadOnlySpan<double> z, in RoundingImage image, double radius2, (int N0, int N1, int N2) bins, PairListBuffer pairs)
    {
        var n = x.Length;
        var (n0, n1, n2) = bins;
        var binCount = n0 * n1 * n2;
        //if (binOfAtom.Length < n) (binOfAtom, binAtoms, accepted) = (new int[n], new int[n], new int[n]); // 261216Cl 変更前
        if (binOfAtom.Length < n) (binOfAtom, binAtoms, accepted, binX, binY, binZ) = (new int[n], new int[n], new int[n], new double[n], new double[n], new double[n]); // 261216Cl 変更 (P2)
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

        // 261216Cl 変更 (I11 のワークフロー P2): 一覧は同じまま速くした (BDN の FCC 8³・各軸 4 ビン・ゆらぎあり で 1 回の作り直しが約 3.5 ms → 2.9 ms。
        // 前はワークフローの測定でゆらぎ 0.05 Å、後は本測定で 0.1 Å。同じ系の全対は 2.7 ms)。
        // 以前 (下のコメント) は、x[j] を番号越しに読み、採否で分岐し (熱でゆらいだ配置では予測を外す)、隣のビンの番号を剰余で毎回求め、毎回 Span.Sort で並べた
        //// 軸ごとの隣 (重複を除く)
        //int[] offsets0 = Offsets(n0), offsets1 = Offsets(n1), offsets2 = Offsets(n2);
        //for (var i = 0; i < n; i++)
        //{
        //    var c = binOfAtom[i];
        //    int c0 = c % n0, c1 = c / n0 % n1, c2 = c / (n0 * n1);
        //    double xi = x[i], yi = y[i], zi = z[i];
        //    var count = 0;
        //    foreach (var o2 in offsets2)
        //        foreach (var o1 in offsets1)
        //            foreach (var o0 in offsets0)
        //            {
        //                var neighbor = (c0 + o0 + n0) % n0 + n0 * ((c1 + o1 + n1) % n1 + n1 * ((c2 + o2 + n2) % n2));
        //                int p = binFill[neighbor], end = binStart[neighbor + 1];
        //                while (p < end && binAtoms[p] <= i) p++;
        //                binFill[neighbor] = p;
        //                foreach (var j in binAtoms.AsSpan(p, end - p)) // 番号が i より大きい原子
        //                {
        //                    // 全対の作り方 (VerletList.Build) と同じ式
        //                    double dx = xi - x[j], dy = yi - y[j], dz = zi - z[j];
        //                    image.Reduce(ref dx, ref dy, ref dz);
        //                    if (dx * dx + dy * dy + dz * dz < radius2) accepted[count++] = j;
        //                }
        //            }
        //    var js = accepted.AsSpan(0, count);
        //    js.Sort(); // 通った j だけを並べ替えて辞書順に
        //    foreach (var j in js) pairs.Add(i, j);
        //}

        // 座標を binAtoms の順に写す (候補を連続して読む)
        for (var q = 0; q < n; q++)
        {
            var a = binAtoms[q];
            (binX[q], binY[q], binZ[q]) = (x[a], y[a], z[a]);
        }

        // 軸ごとの隣 (重複を除く)。表は原子のビンが前の原子と変わったときだけ作り直す
        int[] offsets0 = Offsets(n0), offsets1 = Offsets(n1), offsets2 = Offsets(n2);
        int[] atoms = binAtoms, start = binStart, fill = binFill, chosen = accepted; // フィールドを局所へ (ループの中で読み直させない)
        double[] bx = binX, by = binY, bz = binZ;
        Span<int> neighbors = stackalloc int[27];
        int neighborCount = 0, lastBin = -1;
        for (var i = 0; i < n; i++)
        {
            var c = binOfAtom[i];
            if (c != lastBin)
            {
                (lastBin, neighborCount) = (c, 0);
                int c0 = c % n0, c1 = c / n0 % n1, c2 = c / (n0 * n1);
                foreach (var o0 in offsets0)
                {
                    var a0 = Wrap(c0 + o0, n0);
                    foreach (var o1 in offsets1)
                    {
                        var a1 = Wrap(c1 + o1, n1);
                        foreach (var o2 in offsets2) neighbors[neighborCount++] = a0 + n0 * (a1 + n1 * Wrap(c2 + o2, n2));
                    }
                }
            }
            double xi = x[i], yi = y[i], zi = z[i];
            var count = 0;
            foreach (var neighbor in neighbors[..neighborCount])
            {
                int p = fill[neighbor], end = start[neighbor + 1];
                while (p < end && atoms[p] <= i) p++;
                fill[neighbor] = p;
                for (; p < end; p++) // 番号が i より大きい原子
                {
                    // 全対の作り方 (VerletList.Build) と同じ式 (bx[p] は x[atoms[p]] と同じ値)
                    double dx = xi - bx[p], dy = yi - by[p], dz = zi - bz[p];
                    image.Reduce(ref dx, ref dy, ref dz);
                    chosen[count] = atoms[p]; // 分岐なし: いつも書き、通ったときだけ進める (count は候補の数 n − 1 − i 未満なので範囲の中)
                    count += dx * dx + dy * dy + dz * dz < radius2 ? 1 : 0;
                }
            }
            // 通った j だけを並べ替えて辞書順に (j は互いに違うので、どの整列でも同じ並び)。少なければ挿入整列 (密な塊で多いときは Span.Sort)
            var js = chosen.AsSpan(0, count);
            if (count <= InsertionSortLimit)
                for (var u = 1; u < count; u++)
                {
                    var v = js[u];
                    var w = u - 1;
                    for (; w >= 0 && js[w] > v; w--) js[w + 1] = js[w];
                    js[w + 1] = v;
                }
            else js.Sort();
            foreach (var j in js) pairs.Add(i, j);
        }

        static int Index(double s, int bins) // 261216Cl 追加 (M2b)
        {
            var w = s - Math.Floor(s);
            var k = (int)(w * bins);
            return k < bins ? k : bins - 1; // 負の微小値で w = 1.0 になったとき
        }

        static int[] Offsets(int bins) => bins >= 3 ? Three : bins == 2 ? Two : One; // 261216Cl 追加 (M2b)

        static int Wrap(int a, int bins) => a < 0 ? a + bins : a >= bins ? a - bins : a; // 261216Cl 追加 (P2): ずれは −1・0・+1 なので剰余は要らない
    }

    static readonly int[] Three = [-1, 0, 1], Two = [0, 1], One = [0]; // 261216Cl 追加 (M2b): 軸ごとの隣のずれ (重複を除いたもの)
}
