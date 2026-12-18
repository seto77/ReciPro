using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Numerics;

namespace ReciPro.Atomistics.Forces;

/// <summary>261216Cl 追加: 単一元素の Lennard-Jones (truncated-shifted)。r &lt; r_c で U(r) = 4ε[(σ/r)¹² − (σ/r)⁶] − U_LJ(r_c)、r ≥ r_c で 0。
/// ⚠ エネルギーだけをずらすので、U は r_c で連続、力は不連続 (r_c の直前で F_r = −0.0389994774528 ε/σ、r_c で 0)。末尾補正は無い。
/// 対 i &lt; j は rᵢⱼ = rᵢ − rⱼ の最小像で、q = (σ²/r²)³、q_c = (σ/r_c)⁶ として
/// Uᵢⱼ = 4ε(q − q_c)(q + q_c − 1) (= 4ε[q² − q − q_c² + q_c]。r_c の近くで桁落ちの少ない形)、Wᵢⱼ = 24εq(2q − 1)、Fᵢⱼ = (Wᵢⱼ/r²)rᵢⱼ を i に足し j から引く。
/// 異常の検査の順は、座標の有限性 → 最小像と r² → r² がゼロ・非有限なら異常 → r² ≥ r_c² なら寄与ゼロ → 計算 → 結果の有限性 (codex2 X2-D §3.3)。
/// 261216Cl 追加 (M1d): 「r² がゼロ」は r &lt; <see cref="OverlapDistanceInSigma"/>·σ (重なり) に改めた。
/// 最小像は分率の差の成分ごとの丸めで像の番号 n を決め、変位は元の直交座標の差から格子並進 H·n を引いて作る (一般の最小像の探索 <see cref="Cell.NearestImage"/> は使わない。理由は Evaluate の中の注記)。
/// 261216Cl 追加 (M1e): 像の求め方は近接リスト (M2) と共有の <see cref="RoundingImage"/> に移した。幅の条件は真の幅の下限と丸めの余裕で判定し、
/// 丸めで像を取り違えうるセル・座標は ½ の近くの成分の隣も比べるか、保証できなければ計算の前に ArgumentException (codex2 I4-P P08・P09、I5-D・I5-P)。
/// 261216Cl 追加 (I6): M1e の後の検査の順は、引数 (出力の長さと重なり・近接情報) → 座標の有限性 (NonFiniteInput) と分率座標の最大 → 幅と像の精度 (ArgumentException) →
/// 出力の Clear → 対ごとの像と r² → 重なり・非有限 → 切断 → 計算 → 結果の有限性。幅の検査が座標の有限性の後ろへ移ったので、小さすぎるセルに非有限の座標を渡すと NonFiniteInput が先に出る。
/// 261216Cl 追加 (M2a): 対の一覧 (<see cref="NeighborMode.Pairs"/>) も受ける。一覧の検査 (保証の半径 ≥ r_c・原子数・範囲・辞書順) は引数の検査の中。
/// 対ごとの本体と足す順は全対と同じで、一覧が r_c の内側の対をすべて含めば U・W・F は全対と丸めまで同じ (r_c の外の対は全対でも何も足さない)。
/// 261218Cl 追加 (多元素化 E1、codex2 I75-D D520・I75-P P420・P421): 1〜2 種の <see cref="LjModel"/>。対ごとに σᵢⱼ・εᵢⱼ・r_c,ij = (CutoffInSigma)·σᵢⱼ・ずらし・重なりと停止の距離 (σᵢⱼ 単位) を前計算し、
/// 原子 ID ごとの種の番号 (構築のときに写して固定) で引く。<see cref="CutoffA"/> (近接リストの保証・セルの幅の検査) は、実際に現れる種の対の r_c の最大
/// (対の無い 1 原子・空の配列は現れる種の同種の r_c)。
/// 単元素は従来と同じ値・同じ演算の順 (標準の Ar の軌跡を変えない。I75-D D518・P417)</summary>
public sealed class LennardJonesTS : IForceProvider
{
    // /// <summary>261216Cl 追加 (M1d): これより近い二原子は重なり (<see cref="ForceFailureKind.Overlap"/>) として評価を止める距離 (σ 単位)。模型は変えない (LJ の反発で熱的に届くのは 0.7σ ほどより遠い)。
    // /// r² == 0 だけでは、回したセルで同じ原子の周期像が丸めで r ≈ 10⁻¹⁵ になり、巨大な有限の力を返していた (同じセルを軸に沿って書けば止まるのに)。
    // /// 物理的にありえない接近で止める安全の距離 (0.5σ ほど) は別物で、積分器の側の設定として M2 で実測の後に決める (codex2 I1-P §2.2「近接異常」)</summary> // 261217Cl 変更前 (I26-D D115)
    /// <summary>261216Cl 追加 (M1d): これより近い二原子は重なり (<see cref="ForceFailureKind.Overlap"/>) として評価を止める距離 (σ 単位)。模型は変えない (LJ の反発で熱的に届くのは 0.7σ ほどより遠い)。
    /// r² == 0 だけでは、回したセルで同じ原子の周期像が丸めで r ≈ 10⁻¹⁵ になり、巨大な有限の力を返していた (同じセルを軸に沿って書けば止まるのに)。
    /// 261217Cl 変更 (I26-D D115): 物理的にありえない接近で止める安全の距離は別物で、<see cref="StopDistanceInSigma"/> (実行条件の既定 0.70σ。codex2 I26 で決めた)</summary>
    public const double OverlapDistanceInSigma = 1e-6;

    /// <summary>261216Cl 追加: LJ の尺度 (σ・ε・m)。261218Cl 追記: 多元素では種 A (番号 0) の尺度</summary>
    public LennardJonesScale Scale { get; }

    /// <summary>261218Cl 追加 (E1): 模型 (種と異種間の値)</summary>
    public LjModel Model { get; }

    /// <summary>261218Cl 追加 (E1): 原子 ID ごとの種の番号 (null なら全原子が種 0 で、原子数を問わない)</summary>
    public IReadOnlyList<int>? SpeciesByAtom => species is null ? null : Array.AsReadOnly((int[])species.Clone()); // 261218Cl 変更 (I76-D D543): 写しを返す

    /// <summary>261216Cl 追加: カットオフ r_c (σ 単位)</summary>
    public double CutoffInSigma { get; }

    /// <summary>261216Cl 追加: カットオフ r_c (Å)。261218Cl 追記 (E1): 現れる種の対の r_c の最大</summary>
    public double CutoffA { get; }

    /// <summary>261216Cl 追加 (M5a-1、codex2 I13-P P31・I25-D D104・I25-P P109): これより近い二原子で評価を止める距離 (σ 単位、<see cref="ForceFailureKind.CloseApproach"/>)。
    /// 既定は <see cref="OverlapDistanceInSigma"/> (重なりの検査だけ。以前と同じ)。実行の守りとして大きく (例 0.7σ) すれば、熱的に届かない接近で、有限の力のまま破綻する前に止める。
    /// 模型 (U・W・F) は変えない。判定は既にある r² との比較 1 回で、費用は増えない。
    /// 261217Cl 追加 (I26-D D113・P115): 判定するのは力を評価する配置だけ。歩の途中の連続の軌道の最短距離は見ない (各歩の移動の上限 <see cref="Dynamics.EnsembleStepper.MaxDriftA"/> と合わせても、
    /// 時間刻みや初期条件の妥当性までは保証しない)</summary>
    public double StopDistanceInSigma { get; }

    public ForceCapabilities Capabilities { get; } // 261216Cl 追加

    //readonly double sigma2, cutoff2, qc, fourEpsilon, twentyFourEpsilon, overlap2; // 261216Cl 変更 (M1d): overlap2 を追加 // 261216Cl 変更前 (M5a-1)
    //readonly double sigma2, cutoff2, qc, fourEpsilon, twentyFourEpsilon, overlap2, stop2; // 261216Cl 変更 (M5a-1): stop2 を追加 // 261218Cl 変更前 (E1)
    // 261218Cl 変更 (E1): 種の対 (a·種の数 + b) ごとの値。式と演算の順は従来の単元素と同じ
    readonly double[] sigma2, cutoff2, qc, fourEpsilon, twentyFourEpsilon, overlap2, stop2;
    readonly int[]? species; // 261218Cl 追加 (E1)
    readonly int speciesCount; // 261218Cl 追加 (E1)

    /// <summary>261216Cl 追加: 既定は r_c = 2.5σ (MD Sandbox の LJ 結晶)。261216Cl 追加 (M5a-1): stopDistanceInSigma は <see cref="StopDistanceInSigma"/> (10⁻⁶ 以上 r_c 未満)</summary>
    //public LennardJonesTS(LennardJonesScale scale, double cutoffInSigma = 2.5) // 261216Cl 変更前 (M5a-1)
    public LennardJonesTS(LennardJonesScale scale, double cutoffInSigma = 2.5, double stopDistanceInSigma = OverlapDistanceInSigma)
        : this(LjModel.Single(scale ?? throw new ArgumentNullException(nameof(scale))), null, cutoffInSigma, stopDistanceInSigma) { } // 261218Cl 変更 (E1): 単元素の模型へ

    /// <summary>261218Cl 追加 (E1): 多元素の LJ。speciesByAtom は原子 ID ごとの種の番号 (写して持つ。null なら全原子が種 0)。
    /// 切断・停止・重なりは種の対の σᵢⱼ 単位。現れない種の値は <see cref="CutoffA"/> に効かない (I75-P P421)</summary>
    public LennardJonesTS(LjModel model, int[]? speciesByAtom = null, double cutoffInSigma = 2.5, double stopDistanceInSigma = OverlapDistanceInSigma)
    {
        ArgumentNullException.ThrowIfNull(model);
        if (!(double.IsFinite(cutoffInSigma) && cutoffInSigma > 1)) throw new ArgumentOutOfRangeException(nameof(cutoffInSigma), cutoffInSigma, "Cutoff must be finite and larger than σ.");
        if (!(stopDistanceInSigma >= OverlapDistanceInSigma && stopDistanceInSigma < cutoffInSigma))
            throw new ArgumentOutOfRangeException(nameof(stopDistanceInSigma), stopDistanceInSigma, $"Stop distance must be at least {OverlapDistanceInSigma} sigma and less than the cutoff.");
        var count = model.Count;
        // 種ごとの原子数 (null は原子数を問わないので、同種の対はあるものとする)。同種の対は 2 原子から (最小像だけで自分の像とは対を作らない)
        var atoms = new long[count];
        species = speciesByAtom is null ? null : (int[])speciesByAtom.Clone(); // 261218Cl 変更 (I76-D D543): 先に写し、写しを検査して数える
        if (species is null) atoms[0] = 2;
        else
            foreach (var s in species)
            {
                if ((uint)s >= (uint)count) throw new ArgumentOutOfRangeException(nameof(speciesByAtom), s, $"Species index must be 0 to {count - 1}.");
                atoms[s]++;
            }
        (Model, Scale, CutoffInSigma, StopDistanceInSigma, speciesCount) = (model, model.SpeciesAt(0).Scale, cutoffInSigma, stopDistanceInSigma, count);
        (sigma2, cutoff2, qc, fourEpsilon, twentyFourEpsilon, overlap2, stop2) = (new double[count * count], new double[count * count], new double[count * count],
            new double[count * count], new double[count * count], new double[count * count], new double[count * count]);
        double cutoffMax = 0, single = 0;
        for (var a = 0; a < count; a++)
            for (var b = 0; b < count; b++)
            {
                var (sigmaA, epsilonEv) = model.Pair(a, b);
                var p = a * count + b;
                // 従来の単元素と同じ式と順 (下のコメントアウトした本体を参照)
                sigma2[p] = sigmaA * sigmaA;
                var cutoffA = cutoffInSigma * sigmaA;
                cutoff2[p] = cutoffA * cutoffA;
                var s2c = sigma2[p] / cutoff2[p];
                qc[p] = s2c * s2c * s2c;
                fourEpsilon[p] = 4 * epsilonEv;
                twentyFourEpsilon[p] = 24 * epsilonEv;
                var overlapA = OverlapDistanceInSigma * sigmaA;
                overlap2[p] = overlapA * overlapA;
                if (!(overlap2[p] >= 2.2250738585072014E-308 && double.IsFinite(cutoff2[p]))) throw new ArgumentOutOfRangeException(nameof(model), sigmaA, "Length scale σ is too small or too large for double precision.");
                var stopA = stopDistanceInSigma * sigmaA;
                stop2[p] = stopA * stopA;
                if (!(double.IsFinite(fourEpsilon[p]) && fourEpsilon[p] > 0 && double.IsFinite(twentyFourEpsilon[p]))) // 261218Cl 追加 (I76-D D545)
                    throw new ArgumentOutOfRangeException(nameof(model), epsilonEv, "Energy scale ε is too small or too large for double precision.");
                if (a == b ? atoms[a] >= 2 : atoms[a] >= 1 && atoms[b] >= 1) cutoffMax = Math.Max(cutoffMax, cutoffA);
                if (a == b && atoms[a] >= 1) single = Math.Max(single, cutoffA);
            }
        CutoffA = cutoffMax > 0 ? cutoffMax : single; // 対の無い 1 原子 (と空) は現れる種の同種の r_c
        Capabilities = new ForceCapabilities(NeighborRequirement.DynamicPairs, CellChangeSupport.General, VirialKind.ExtensiveEnergyConsistent, CutoffA);
    }

    /* 261218Cl 変更前 (E1、単元素の本体。上の多元素の構築に移した)
    {
        ArgumentNullException.ThrowIfNull(scale);
        if (!(double.IsFinite(cutoffInSigma) && cutoffInSigma > 1)) throw new ArgumentOutOfRangeException(nameof(cutoffInSigma), cutoffInSigma, "Cutoff must be finite and larger than σ.");
        (Scale, CutoffInSigma, CutoffA) = (scale, cutoffInSigma, cutoffInSigma * scale.SigmaA);
        sigma2 = scale.SigmaA * scale.SigmaA;
        cutoff2 = CutoffA * CutoffA;
        var s2c = sigma2 / cutoff2;
        qc = s2c * s2c * s2c;
        fourEpsilon = 4 * scale.EpsilonEv;
        twentyFourEpsilon = 24 * scale.EpsilonEv;
        // 261216Cl 追加 (M1d、I4 で変更): 閾値の長さ 10⁻⁶σ を先に作ってから二乗する。10⁻⁶·10⁻⁶·σ² の順では σ = 2.5 Å などで、ちょうど r = 10⁻⁶σ の対が
        // 丸めで重なりの側に入った (境界の規約は「r ≥ 閾値の長さなら計算する」。codex2 I4-D・I4-P)
        var overlapA = OverlapDistanceInSigma * scale.SigmaA;
        overlap2 = overlapA * overlapA;
        // 261216Cl 追加 (I6): 極端な尺度は拒む。σ が小さすぎて (10⁻⁶σ)² がアンダーフローすると重なりを見逃し、r_c² が桁あふれすると幅の検査が例外になる (codex2 I6-D・I6-P、ワークフロー)
        if (!(overlap2 >= 2.2250738585072014E-308 && double.IsFinite(cutoff2))) throw new ArgumentOutOfRangeException(nameof(scale), scale.SigmaA, "Length scale σ is too small or too large for double precision.");
        // 261216Cl 追加 (M5a-1): 停止の距離も長さを先に作ってから二乗する (重なりと同じ境界の規約: r ≥ 閾値の長さなら計算する)
        if (!(stopDistanceInSigma >= OverlapDistanceInSigma && stopDistanceInSigma < cutoffInSigma))
            throw new ArgumentOutOfRangeException(nameof(stopDistanceInSigma), stopDistanceInSigma, $"Stop distance must be at least {OverlapDistanceInSigma} sigma and less than the cutoff.");
        StopDistanceInSigma = stopDistanceInSigma;
        var stopA = stopDistanceInSigma * scale.SigmaA;
        stop2 = stopA * stopA;
        Capabilities = new ForceCapabilities(NeighborRequirement.DynamicPairs, CellChangeSupport.General, VirialKind.ExtensiveEnergyConsistent, CutoffA);
    }
    */

    /// <summary>261216Cl 追加: 全対の評価 (261216Cl 追加 (M2a): 対の一覧なら、その対だけを同じ本体・同じ足す順で評価する。一覧が r_c の内側の対をすべて含むことは渡す側の責任)。セルは 2·r_c &lt; min h (どの対も r_c の内側に入る周期像は高々 1 つ) を満たさねばならない。
    /// 261216Cl 追加 (M1e): 幅は真の幅の下限 <see cref="Cell.SafeMinHeightA"/> と比べ、r_c に相対 10⁻¹² と距離の丸めの余裕を足す (<see cref="RoundingImage"/>)。
    /// 座標は折り返していなくてもよいが、セルから遠すぎて像を確かに決められない座標は ArgumentException。引数の検査はすべて出力を書く前に済ませる</summary>
    public ForceResult Evaluate(in ForceInput input, in NeighborView neighbors, ForceOutput output)
    {
        var cell = input.Cell ?? throw new ArgumentNullException(nameof(input), "Cell is null.");
        ReadOnlySpan<double> x = input.X, y = input.Y, z = input.Z;
        Span<double> fx = output.Fx, fy = output.Fy, fz = output.Fz;
        var n = x.Length;
        if (y.Length != n || z.Length != n || fx.Length != n || fy.Length != n || fz.Length != n) throw new ArgumentException("Position and force arrays must have the same length.", nameof(output));
        if (species is not null && species.Length != n) throw new ArgumentException($"The species were given for {species.Length} atoms, not {n}.", nameof(input)); // 261218Cl 追加 (E1)
        // 261216Cl 追加 (M1d): 出力の 3 成分どうし、出力と座標の領域の重なりを計算の前に拒む (Clear で座標を消す・3 成分を 1 つの配列へ足す事故。
        // 一部だけ重なるスライスも拾うよう Overlaps で調べる。座標どうしの共有は読むだけなので許す。codex2 I3-D R04・I3-P P05)
        if (fx.Overlaps(fy) || fx.Overlaps(fz) || fy.Overlaps(fz) || Aliases(fx, x, y, z) || Aliases(fy, x, y, z) || Aliases(fz, x, y, z))
            throw new ArgumentException("Force arrays must not overlap each other or the position arrays.", nameof(output));
        if (neighbors.Mode == NeighborMode.Uninitialized) throw new ArgumentException("Neighbor view is not initialized (pass NeighborView.AllPairs).", nameof(neighbors)); // 261216Cl 追加 (M1d): default(NeighborView) で黙って全対に戻らない (codex2 I3-D §4.1)
        //if (neighbors.Mode != NeighborMode.AllPairs) throw new NotSupportedException($"Neighbor mode {neighbors.Mode} is not supported yet."); // 261216Cl 変更前 (M2a)
        var pairMode = neighbors.Mode == NeighborMode.Pairs; // 261216Cl 追加 (M2a)
        if (!pairMode && neighbors.Mode != NeighborMode.AllPairs) throw new NotSupportedException($"Neighbor mode {neighbors.Mode} is not supported."); // 261216Cl 変更 (M2a)
        ReadOnlySpan<int> first = neighbors.First, second = neighbors.Second; // 261216Cl 追加 (M2a)
        if (pairMode)
        {
            // 261216Cl 追加 (M2a): 一覧の検査 (出力を書く前)。r_c より狭い保証の一覧は対を落としうる。順の検査で重複も拒む
            if (!(neighbors.GuaranteedRadiusA >= CutoffA))
                throw new ArgumentException($"Neighbor list guarantees pairs only within {neighbors.GuaranteedRadiusA} A, less than the cutoff {CutoffA} A.", nameof(neighbors));
            if (neighbors.AtomCount != n) throw new ArgumentException($"Neighbor list was prepared for {neighbors.AtomCount} atoms, not {n}.", nameof(neighbors));
            for (var k = 0; k < first.Length; k++)
            {
                int i = first[k], j = second[k];
                if (!(i >= 0 && i < j && j < n)) throw new ArgumentException($"Pair {k} ({i}, {j}) is out of range: pairs must satisfy 0 <= i < j < {n}.", nameof(neighbors));
                if (k > 0 && !(i > first[k - 1] || (i == first[k - 1] && j > second[k - 1])))
                    throw new ArgumentException($"Pair {k} ({i}, {j}) does not follow pair {k - 1} ({first[k - 1]}, {second[k - 1]}): pairs must be sorted by (i, j) without duplicates.", nameof(neighbors));
            }
        }
        //if (!(2 * CutoffA < cell.MinHeightA)) throw new ArgumentException($"Cell is too small for the cutoff: 2 r_c = {2 * CutoffA} Å must be less than the smallest plane spacing {cell.MinHeightA} Å.", nameof(input)); // 261216Cl 変更前 (M1e で RoundingImage へ移した)

        //fx.Clear(); fy.Clear(); fz.Clear(); // 261216Cl 変更前 (M1e で検査の後へ移した)
        var inverse = cell.InverseH; // 261216Cl 追加 (M1d)
        double fractionalMax = 0; // 261216Cl 追加 (M1e): 原子の分率座標の計算値の最大 (像の誤差の見積もり。NaN は Math.Max が伝える)
        for (var i = 0; i < n; i++)
        {
            if (!(double.IsFinite(x[i]) && double.IsFinite(y[i]) && double.IsFinite(z[i])))
                throw new ForceEvaluationException(ForceFailureKind.NonFiniteInput, i, -1, !double.IsFinite(x[i]) ? x[i] : !double.IsFinite(y[i]) ? y[i] : z[i], $"Atom {i} has a non-finite position."); // 261216Cl 変更 (M1d): 値は非有限の成分そのもの (±∞ と NaN を区別できる)
            var s = inverse * new Vec3d(x[i], y[i], z[i]); // 261216Cl 追加 (M1e)
            fractionalMax = Math.Max(fractionalMax, Math.Max(Math.Abs(s.X), Math.Max(Math.Abs(s.Y), Math.Abs(s.Z)))); // 261216Cl 追加 (M1e)
        }
        var image = new RoundingImage(cell, CutoffA, fractionalMax, nameof(input)); // 261216Cl 追加 (M1e): 幅と像の精度を確かめる (保証できなければ ArgumentException)
        fx.Clear(); fy.Clear(); fz.Clear(); // 261216Cl 変更 (M1e): 検査をすべて済ませてから出力を書く

        var energy = new CompensatedSum();
        var virial = new CompensatedSum();
        long pairs = 0;
        var next = 0; // 261216Cl 追加 (M2a): Pairs のときに次に読む対
        //var aligned = cell.IsAxisAligned; // 261216Cl 変更前 (M1e で RoundingImage へ移した: ここから 4 行)
        //double lx = cell.H.M00, ly = cell.H.M11, lz = cell.H.M22;
        //double ilx = 1 / lx, ily = 1 / ly, ilz = 1 / lz;
        //var h = cell.H; // 261216Cl 追加 (M1d)

        for (var i = 0; i < n; i++)
        {
            double xi = x[i], yi = y[i], zi = z[i], fxi = 0, fyi = 0, fzi = 0;
            var row = species is null ? 0 : species[i] * speciesCount; // 261218Cl 追加 (E1): 種の対の表の行
            //for (var j = i + 1; j < n; j++) // 261216Cl 変更前 (M2a)
            // 261216Cl 変更 (M2a): 全対は j = i+1..N−1、Pairs は First = i の続く対の Second。本体は 1 つで、足す順は全対と同じ
            for (var j = i; ;)
            {
                if (pairMode)
                {
                    if (next == first.Length || first[next] != i) break;
                    j = second[next++];
                }
                else if (++j >= n) break;
                double dx = xi - x[j], dy = yi - y[j], dz = zi - z[j];
                // 261216Cl 変更 (M1e): 像の求め方を RoundingImage へ移した (式は M1d と同じ丸め。½ の近くで取り違えうるときだけ隣の整数も比べる)。
                // M1d の注記: 以前は Cell.NearestImage で変位を作り直していたが、直交 → 分率 → 直交の往復の丸めで、周期像でちょうど重なる対が
                // r ≈ 10⁻¹⁶ の巨大な有限の力になり、r_c ちょうどの対が内側に入った (codex2 I3-D R03・I3-P P01)。一般の探索の例外 (歪みすぎ・大きすぎ) も力の契約の外だった (R06)
                image.Reduce(ref dx, ref dy, ref dz);
                //if (aligned) // 261216Cl 変更前 (M1e: ここから)
                //{
                //    dx -= lx * Math.Round(dx * ilx);
                //    dy -= ly * Math.Round(dy * ily);
                //    dz -= lz * Math.Round(dz * ilz);
                //}
                //else
                //{
                //    var ds = inverse * new Vec3d(dx, dy, dz);
                //    double n0 = Math.Round(ds.X), n1 = Math.Round(ds.Y), n2 = Math.Round(ds.Z);
                //    dx -= h.M00 * n0 + h.M01 * n1 + h.M02 * n2;
                //    dy -= h.M10 * n0 + h.M11 * n1 + h.M12 * n2;
                //    dz -= h.M20 * n0 + h.M21 * n1 + h.M22 * n2;
                //} // 261216Cl 変更前 (M1e: ここまで)

                var r2 = dx * dx + dy * dy + dz * dz;
                var p = species is null ? 0 : row + species[j]; // 261218Cl 追加 (E1)
                // 261216Cl 変更 (M1d): 重なりは r² == 0 でなく r < OverlapDistanceInSigma·σ (NaN は比較が偽なので非有限の側へ)
                //if (!(r2 >= overlap2 && double.IsFinite(r2)))
                //    throw new ForceEvaluationException(double.IsFinite(r2) ? ForceFailureKind.Overlap : ForceFailureKind.NonFiniteResult, i, j, r2,
                //        double.IsFinite(r2) ? $"Atoms {i} and {j} overlap (r = {Math.Sqrt(r2)} A)." : $"Distance between atoms {i} and {j} is not finite."); // 261216Cl 変更前 (M5a-1)
                // 261216Cl 変更 (M5a-1): 停止の距離 (≥ 重なりの距離) との比較 1 回にし、外れたときだけ非有限・重なり・接近を分ける
                // 261218Cl 変更 (E1): 値は種の対の表から (単元素は従来と同じ値)。知らせに種の組を添える
                if (!(r2 >= stop2[p] && double.IsFinite(r2)))
                    throw !double.IsFinite(r2) ? new ForceEvaluationException(ForceFailureKind.NonFiniteResult, i, j, r2, $"Distance between atoms {i} and {j} is not finite.") // 261218Cl 注記: 停止・重なりは対の σᵢⱼ 単位
                        : r2 < overlap2[p] ? new ForceEvaluationException(ForceFailureKind.Overlap, i, j, r2, $"Atoms {i} and {j}{PairName(i, j)} overlap (r = {Math.Sqrt(r2)} A).")
                        : new ForceEvaluationException(ForceFailureKind.CloseApproach, i, j, r2, $"Atoms {i} and {j}{PairName(i, j)} are closer than the stop distance (r = {Math.Sqrt(r2)} A, stop {StopDistanceInSigma} sigma).");
                if (r2 >= cutoff2[p])
                    continue;

                var invR2 = 1 / r2;
                var s2 = sigma2[p] * invR2;
                var q = s2 * s2 * s2;
                energy.Add(fourEpsilon[p] * ((q - qc[p]) * (q + qc[p] - 1)));
                var w = twentyFourEpsilon[p] * q * (2 * q - 1);
                virial.Add(w);
                var f = w * invR2;
                fxi += f * dx; fyi += f * dy; fzi += f * dz;
                fx[j] -= f * dx; fy[j] -= f * dy; fz[j] -= f * dz;
                pairs++;
            }
            fx[i] += fxi; fy[i] += fyi; fz[i] += fzi;
        }

        var u = energy.Value;
        var wTotal = virial.Value;
        if (!(double.IsFinite(u) && double.IsFinite(wTotal)))
            throw new ForceEvaluationException(ForceFailureKind.NonFiniteResult, -1, -1, double.IsFinite(u) ? wTotal : u, "Potential energy or virial is not finite.");
        for (var i = 0; i < n; i++)
            if (!(double.IsFinite(fx[i]) && double.IsFinite(fy[i]) && double.IsFinite(fz[i])))
                throw new ForceEvaluationException(ForceFailureKind.NonFiniteResult, i, -1, !double.IsFinite(fx[i]) ? fx[i] : !double.IsFinite(fy[i]) ? fy[i] : fz[i], $"Force on atom {i} is not finite."); // 261216Cl 変更 (M1d)
        return new ForceResult(u, wTotal, pairs);

        // 261218Cl 追加 (E1): 多元素なら知らせに元素の組 (単元素は従来の文のまま)
        string PairName(int i, int j) => species is null || speciesCount == 1 ? "" : $" ({Model.SpeciesAt(species[i]).Symbol}-{Model.SpeciesAt(species[j]).Symbol})";

        // 261216Cl 追加 (M1d): 出力の 1 成分が座標のどれかと領域を共有するか
        static bool Aliases(ReadOnlySpan<double> f, ReadOnlySpan<double> x, ReadOnlySpan<double> y, ReadOnlySpan<double> z) => f.Overlaps(x) || f.Overlaps(y) || f.Overlaps(z);
    }
}
