using System.Numerics;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Numerics;

namespace ReciPro.Atomistics.Runs;

/// <summary>261217Cl 追加 (M5a-2、設計書 §8.12、codex2 I27-D D133・I27-P P129): 観測の条件。熱力学量は区間内の番号 k が thermodynamicStride の倍数の歩、
/// 構造 (格子点 RMS・選んだ距離・反射) は structuralStride の倍数の歩で採る (k &gt; 0。区間の最後が倍数でなくても足さない)。
/// 選んだ距離は固定の 2 原子の ID (既定は FCC の列挙で原子 0 とその最近接の一つ nc。I27-D D132・P132)。反射は単位胞の 111・222・200 を超格子の指数 nc·h で。
/// 261217Cl 追加 (A1b、設計書 §8.12、codex2 I45-D D237〜D241・I45-P D237・D240): 完全な配置は区間内の番号 k が configurationStride の倍数の歩で保持する (0 なら保持しない。平衡化の区間も)。
/// 予算 configurationBudgetBytes は保持する配置の原本だけの上限で、区間の数の見込み 4 で等分した 1 区間の上限 K = ⌊予算 / (4·(36N + 80))⌋ を偶数に切り下げる
/// (上限を超えたら 1 つおきに間引く。<see cref="ConfigurationLog"/>)。K が 64 未満なら切り上げずに ArgumentOutOfRangeException (予算を上げるか、保持しない)。
/// 原子ごとの変位のモーメント (<see cref="MomentsPeakBytes"/>)・熱力学と構造の標本・時系列の写し・延長ごとの原子の表・読み手が持ち続ける古い窓は予算の外
/// (261217Cl 追加 (I47-D D256): 古い窓には、背景実行が次の発行まで持つ直前の Snapshot の窓も入る。間引きの直後はその分だけ K 件を超えて生きる)
/// (実行全体のメモリの上限ではない。I45-D D241・I45-P D237)。
/// 261217Cl 追加 (I46-D D250・I46-P P220): 予算は 4 区間の配置の表に当て、歩 0 の配置 (<see cref="HeatingObserver.InitialConfiguration"/>) の 1 フレームは別枠。
/// 64 は 1 区間の上限 K に求める最低で、保持する件数の下限ではない (間引くと K/2 件から数え直す。例: 19³ の標準の統計は 50 件で終わる)。
/// 区間の生きているフレームは、確定の前の窓が持つ間引きの前の表を含めて K 件以内 (<see cref="ConfigurationLog"/>)</summary>
internal sealed record ObservationPlan
{
    /// <summary>261217Cl 追加 (A1b): 既定の配置の保持の予算 (256 MiB)</summary>
    public const long DefaultConfigurationBudgetBytes = 256L << 20;

    /// <summary>261217Cl 追加 (A1b): 予算を等分する区間の数 (標準の加熱実験の 4 区間)</summary>
    public const int ConfigurationSegments = 4;

    /// <summary>261217Cl 追加 (A1b、I45-D D240・I45-P D237): 1 区間に保持する最低のフレーム数</summary>
    public const int MinimumConfigurationFrames = 64;

    const int MaximumConfigurationFrames = 1 << 30; // 261217Cl 追加 (A1b): 表の長さの上限 (巨大な予算でも配列を作れる長さに)

    /// <summary>261217Cl 追加: 各方向の単位胞の数 (格子定数 = ∛V / nc、反射の超格子の指数 nc·h)</summary>
    public int CellsPerEdge { get; }

    /// <summary>261218Cl 追加 (多元素化 E2、codex2 I75-D D519・I75-P P430): 単位胞の原子数 (FCC 系 4、B2 2)。原子数は AtomsPerCell·nc³</summary>
    public int AtomsPerCell { get; }

    /// <summary>261218Cl 追加 (E2)</summary>
    public Int128 AtomCount => AtomsPerCell * (Int128)CellsPerEdge * CellsPerEdge * CellsPerEdge;

    /// <summary>261217Cl 追加</summary>
    public int ThermodynamicStride { get; }

    /// <summary>261217Cl 追加</summary>
    public int StructuralStride { get; }

    /// <summary>261217Cl 追加: 距離を測る 2 原子の ID</summary>
    public int PairA { get; }

    /// <summary>261217Cl 追加</summary>
    public int PairB { get; }

    /// <summary>261217Cl 追加 (A1b): 完全な配置を保持する間隔 (0 なら保持しない)</summary>
    public int ConfigurationStride { get; }

    /// <summary>261217Cl 追加 (A1b): 保持する配置の原本の予算 (バイト。保持しなければ使わない)</summary>
    public long ConfigurationBudgetBytes { get; }

    /// <summary>261217Cl 追加 (A1b): 1 区間の上限 K (偶数。保持しなければ 0)</summary>
    public int ConfigurationFramesPerSegment { get; }

    /// <summary>261217Cl 追加 (A1b、I45-D D241・I45-P D237): 予算の外の、原子ごとの変位のモーメントの最大の作業領域 (統計の区間 1 つ分。合わせる直前の 161 ブロック × 11 成分 × 8 バイト × N)。
    /// 加熱実験は低温の集計を高温の最初の観測の後に解放するので、同時に生きるのは 1 区間分 (観測者を直接使う計算は呼び手が決める)。
    /// 261217Cl 追加 (I46-D D250): ただし低温の最後の版の発行が失敗した実行は低温の集計を解放しないので、高温の分と 2 区間分が生きる</summary>
    //public Int128 MomentsPeakBytes => (AtomDisplacementMoments.CompactionBlocks + 1) * (4 * (Int128)CellsPerEdge * CellsPerEdge * CellsPerEdge) * AtomDisplacementMoments.Components * sizeof(double); // 261218Cl 変更前 (E2)
    public Int128 MomentsPeakBytes => (AtomDisplacementMoments.CompactionBlocks + 1) * AtomCount * AtomDisplacementMoments.Components * sizeof(double);

    /// <summary>261217Cl 追加: pairB の既定 (−1) は nc (予約値は −1 だけ。I28-D D144)。
    /// 261217Cl 追加 (A1b): configurationStride (既定 50、0 なら保持しない) と configurationBudgetBytes (既定 256 MiB)。
    /// 261218Cl 追加 (E2): atomsPerCell (4 か 2)。pairB の既定は原子 0 の最近接 (4 なら nc、2 なら B2 の nc²。<see cref="CubicLattice.DefaultPairB"/>)</summary>
    //public ObservationPlan(int cellsPerEdge, int thermodynamicStride = 5, int structuralStride = 10, int pairA = 0, int pairB = -1) // 261217Cl 変更前
    public ObservationPlan(int cellsPerEdge, int thermodynamicStride = 5, int structuralStride = 10, int pairA = 0, int pairB = -1, int configurationStride = 50,
        long configurationBudgetBytes = DefaultConfigurationBudgetBytes, int atomsPerCell = 4)
    {
        if (cellsPerEdge < 1) throw new ArgumentOutOfRangeException(nameof(cellsPerEdge), cellsPerEdge, "At least one unit cell per edge is needed.");
        if (atomsPerCell is not (4 or 2)) throw new ArgumentOutOfRangeException(nameof(atomsPerCell), atomsPerCell, "Atoms per cell must be 4 (FCC lattices) or 2 (B2)."); // 261218Cl 追加 (E2)
        if (thermodynamicStride < 1) throw new ArgumentOutOfRangeException(nameof(thermodynamicStride), thermodynamicStride, "Stride must be at least one step.");
        if (structuralStride < 1) throw new ArgumentOutOfRangeException(nameof(structuralStride), structuralStride, "Stride must be at least one step.");
        if (pairB < -1) throw new ArgumentOutOfRangeException(nameof(pairB), pairB, "Only -1 selects the default atom.");
        //if (pairB == -1) pairB = cellsPerEdge; // 261218Cl 変更前 (E2)
        if (pairB == -1) pairB = CubicLattice.DefaultPairB(atomsPerCell == 2 ? LatticeKind.B2 : LatticeKind.Fcc, cellsPerEdge);
        if (pairA < 0 || pairA == pairB) throw new ArgumentOutOfRangeException(nameof(pairA), pairA, "The selected pair needs two different atoms.");
        // 261217Cl 追加 (A1b、I45-D D240・I45-P D237): 上限 K は予算から求めて偶数に切り下げ、64 に満たなければ切り上げずに拒む (積は Int128 で)
        if (configurationStride < 0) throw new ArgumentOutOfRangeException(nameof(configurationStride), configurationStride, "Stride must be at least one step, or zero to keep no configurations.");
        var frames = 0;
        if (configurationStride > 0)
        {
            if (configurationBudgetBytes <= 0) throw new ArgumentOutOfRangeException(nameof(configurationBudgetBytes), configurationBudgetBytes, "The configuration budget must be positive.");
            //var atoms = 4 * (Int128)cellsPerEdge * cellsPerEdge * cellsPerEdge; // 261218Cl 変更前 (E2)
            var atoms = atomsPerCell * (Int128)cellsPerEdge * cellsPerEdge * cellsPerEdge;
            frames = (int)Int128.Min(configurationBudgetBytes / (ConfigurationSegments * ConfigurationFrame.Bytes(atoms)), MaximumConfigurationFrames) & ~1;
            if (frames < MinimumConfigurationFrames)
                throw new ArgumentOutOfRangeException(nameof(configurationBudgetBytes), configurationBudgetBytes,
                    $"The budget keeps {frames} frames of {atoms} atoms per segment; at least {MinimumConfigurationFrames} are needed (raise the budget, or pass stride zero to keep no configurations).");
        }
        (CellsPerEdge, ThermodynamicStride, StructuralStride, PairA, PairB) = (cellsPerEdge, thermodynamicStride, structuralStride, pairA, pairB);
        AtomsPerCell = atomsPerCell; // 261218Cl 追加 (E2)
        (ConfigurationStride, ConfigurationBudgetBytes, ConfigurationFramesPerSegment) = (configurationStride, configurationBudgetBytes, frames); // 261217Cl 追加 (A1b)
    }
}

/// <summary>261217Cl 追加 (M5a-2、I27-D D136): 熱力学量の 1 標本。K・U は原子あたり (eV)、P は eV/Å³ (取得できなければ null。I28-D D146: 数値の異常の NaN と区別する)、
/// 格子定数は ∛V / nc (Å)、EffectiveDriftEv は H_eff の 1 歩ごとの変化の累計 (区間の漂いは区間の基準 <see cref="SegmentSamples.BaseDriftEv"/> との差)</summary>
internal readonly record struct ThermodynamicSample(long Step, double TemperatureK, double KineticPerAtomEv, double PotentialPerAtomEv, double? PressureEvPerA3,
    double VolumeA3, double LatticeConstantA, double EffectiveDriftEv);

/// <summary>261217Cl 追加 (M5a-2、I27-D D130・D131・P130・P131): 構造の 1 標本。MeanSquaredDisplacementA2 は格子点からの変位の二乗平均 M = Σ‖H(dᵢ − c)‖²/N (Å²、瞬間のセル)、
/// SelectedDistanceA は選んだ 2 原子の最小像の距離、S111・S222・S200 は規格化した複素振幅 S_h = (1/N)Σexp[−2πi G·(sᵢ − c)] (G = nc·h。
/// 261218Cl 追記 (I76-D D541): 質量が原子で違う多元素では質量の重み Σmᵢexp[…]/Σmᵢ。散乱能の粗い代わりで、既存の回折の定量的な強度とは比べない)。
/// 区間の反射の強度は |⟨S_h⟩|² (平均してから二乗する。瞬間の |S_h|² の平均とは違う)、区間の RMS は √⟨M⟩</summary>
internal readonly record struct StructuralSample(long Step, double MeanSquaredDisplacementA2, double SelectedDistanceA, Complex S111, Complex S222, Complex S200);

/// <summary>261217Cl 追加 (M5a-2、I27-D D131・P130・P131): 格子点からの変位・選んだ距離・反射の複素振幅を、1 つの配置から求める (状態を持たない計算。作業の配列だけ持つ)。
/// 格子点は基準の分率座標 sᵢ⁰ (セルとともに伸縮する)。変位は分率で dᵢ = H⁻¹rᵢ + Iᵢ − sᵢ⁰ (整数像を使い、最小像で切り戻さない: 格子点から離れたことを残す)、
/// 全体の並進 c = Σmᵢdᵢ/Σmᵢ を引く。反射の位相は折り返した分率 sᵢ = H⁻¹rᵢ から c を引いて −2π G·(sᵢ − c) (負号。G は整数なので像に依らない)。
/// I28-D D143: 全原子に共通の整数像 (原子 0 の像) を long の差で先に除き、位相には c − round(c) を使う (大きな像でも小数部分と位相の精度を保つ。整数の並進なので結果は同じ)。
/// 261218Cl 追加 (多元素化 E3、codex2 I75-D D528・I75-P P427): 質量が原子で違う (多元素) なら、反射の振幅は質量で重みをつける S_h = Σmᵢexp[…]/Σmᵢ
/// (散乱能の粗い代わり。全原子が同じ重みだと B2 の 111 が消える)。質量がそろう単元素は従来の (1/N)Σexp[…] のまま (同じ演算)</summary>
internal sealed class StructureProbe
{
    readonly double[] s0x, s0y, s0z, mass, sx, sy, sz, dx, dy, dz;
    readonly double totalMass;
    readonly bool weighted; // 261218Cl 追加 (E3): 質量が原子で違う
    readonly int n, cellsPerEdge, pairA, pairB;

    /// <summary>261217Cl 追加: 基準の分率座標・質量・単位胞の数・選んだ 2 原子</summary>
    public StructureProbe(ReadOnlySpan<Vec3d> referenceFractional, ReadOnlySpan<double> massesU, int cellsPerEdge, int pairA, int pairB)
    {
        n = referenceFractional.Length;
        if (n < 2 || massesU.Length != n) throw new ArgumentException($"Need two or more atoms with masses ({n} sites, {massesU.Length} masses).", nameof(massesU));
        if (pairA < 0 || pairA >= n) throw new ArgumentOutOfRangeException(nameof(pairA), pairA, $"Selected atom is not one of {n}.");
        if (pairB < 0 || pairB >= n || pairA == pairB) throw new ArgumentOutOfRangeException(nameof(pairB), pairB, $"Selected pair ({pairA}, {pairB}) is not two atoms of {n}.");
        if (cellsPerEdge < 1) throw new ArgumentOutOfRangeException(nameof(cellsPerEdge), cellsPerEdge, "At least one unit cell per edge is needed.");
        (this.cellsPerEdge, this.pairA, this.pairB) = (cellsPerEdge, pairA, pairB);
        (s0x, s0y, s0z, mass, sx, sy, sz, dx, dy, dz) = (new double[n], new double[n], new double[n], massesU.ToArray(), new double[n], new double[n], new double[n], new double[n], new double[n], new double[n]);
        var total = new CompensatedSum();
        for (var i = 0; i < n; i++)
        {
            (s0x[i], s0y[i], s0z[i]) = (referenceFractional[i].X, referenceFractional[i].Y, referenceFractional[i].Z);
            if (!(double.IsFinite(s0x[i]) && double.IsFinite(s0y[i]) && double.IsFinite(s0z[i])))
                throw new ArgumentException($"Reference site {i} is not finite.", nameof(referenceFractional)); // 261217Cl 追加 (I28-D D144)
            if (!(double.IsFinite(mass[i]) && mass[i] > 0)) throw new ArgumentOutOfRangeException(nameof(massesU), mass[i], "Masses must be positive and finite.");
            total.Add(mass[i]);
        }
        totalMass = total.Value;
        if (!double.IsFinite(totalMass)) throw new ArgumentOutOfRangeException(nameof(massesU), totalMass, "The total mass must be finite."); // 261217Cl 追加 (I28-D D144)
        weighted = Array.Exists(mass, m => m != mass[0]); // 261218Cl 追加 (E3)
    }

    /// <summary>261218Cl 追加 (E3): 反射の振幅を質量で重みづけするか (原子で質量が違う)</summary>
    public bool WeightedReflections => weighted;

    /// <summary>261217Cl 追加: 原子数</summary>
    public int AtomCount => n;

    /// <summary>261217Cl 追加: 配置 (折り返した直交座標 Å と整数像) の標本。
    /// 261217Cl 追加 (A1a、codex2 I40-D D214): centeredX・Y・Z を渡せば、重心を除いた分率の変位 d′ᵢ = dᵢ − c を書き出す (長さは原子数。測定が全部済んでから書く)</summary>
    //public StructuralSample Measure(long step, Cell cell, ReadOnlySpan<double> x, ReadOnlySpan<double> y, ReadOnlySpan<double> z, ReadOnlySpan<int> ix, ReadOnlySpan<int> iy, ReadOnlySpan<int> iz) // 261217Cl 変更前
    public StructuralSample Measure(long step, Cell cell, ReadOnlySpan<double> x, ReadOnlySpan<double> y, ReadOnlySpan<double> z, ReadOnlySpan<int> ix, ReadOnlySpan<int> iy, ReadOnlySpan<int> iz,
        Span<double> centeredX = default, Span<double> centeredY = default, Span<double> centeredZ = default)
    {
        if (x.Length != n || y.Length != n || z.Length != n || ix.Length != n || iy.Length != n || iz.Length != n) throw new ArgumentException($"The configuration does not have {n} atoms.");
        // 261217Cl 変更 (I41-D D223・I41-P D221): 3 つとも渡すか、どれも渡さないか。長さは原子数、互いに重ならないこと (重なると後の書き込みが前を上書きする)
        //var centered = !centeredX.IsEmpty; // 261217Cl 変更前
        var centered = !centeredX.IsEmpty || !centeredY.IsEmpty || !centeredZ.IsEmpty;
        if (centered && (centeredX.Length != n || centeredY.Length != n || centeredZ.Length != n)) throw new ArgumentException($"The displacement outputs do not have {n} atoms.");
        if (centered && (centeredX.Overlaps(centeredY) || centeredX.Overlaps(centeredZ) || centeredY.Overlaps(centeredZ))) throw new ArgumentException("The displacement outputs overlap.");
        var inverse = cell.InverseH;
        CompensatedSum cx = new(), cy = new(), cz = new();
        long jx = ix[0], jy = iy[0], jz = iz[0];
        for (var i = 0; i < n; i++)
        {
            var s = inverse * new Vec3d(x[i], y[i], z[i]);
            (sx[i], sy[i], sz[i]) = (s.X, s.Y, s.Z);
            (dx[i], dy[i], dz[i]) = (s.X - s0x[i] + (ix[i] - jx), s.Y - s0y[i] + (iy[i] - jy), s.Z - s0z[i] + (iz[i] - jz));
            cx.Add(mass[i] * dx[i]);
            cy.Add(mass[i] * dy[i]);
            cz.Add(mass[i] * dz[i]);
        }
        var c = new Vec3d(cx.Value / totalMass, cy.Value / totalMass, cz.Value / totalMass);
        var h = cell.H;
        CompensatedSum squared = new(), re111 = new(), im111 = new(), re222 = new(), im222 = new(), re200 = new(), im200 = new();
        double g = cellsPerEdge, twoPi = 2 * Math.PI;
        double px = c.X - Math.Round(c.X), py = c.Y - Math.Round(c.Y), pz = c.Z - Math.Round(c.Z);
        for (var i = 0; i < n; i++)
        {
            squared.Add((h * new Vec3d(dx[i] - c.X, dy[i] - c.Y, dz[i] - c.Z)).LengthSquared);
            double ux = sx[i] - px, uy = sy[i] - py, uz = sz[i] - pz;
            var w = weighted ? mass[i] : 1; // 261218Cl 追加 (E3): 単元素は 1 (従来と同じ値を足す)
            var (sin, cos) = Math.SinCos(-twoPi * g * (ux + uy + uz));
            //re111.Add(cos); // 261218Cl 変更前 (E3: 下の 6 つの Add も w を掛けない形だった)
            re111.Add(w * cos);
            im111.Add(w * sin);
            (sin, cos) = Math.SinCos(-twoPi * 2 * g * (ux + uy + uz));
            re222.Add(w * cos);
            im222.Add(w * sin);
            (sin, cos) = Math.SinCos(-twoPi * 2 * g * ux);
            re200.Add(w * cos);
            im200.Add(w * sin);
        }
        var distance = cell.NearestImage(inverse * new Vec3d(x[pairA] - x[pairB], y[pairA] - y[pairB], z[pairA] - z[pairB])).DisplacementA.Length;
        if (centered)
            for (var i = 0; i < n; i++) (centeredX[i], centeredY[i], centeredZ[i]) = (dx[i] - c.X, dy[i] - c.Y, dz[i] - c.Z);
        //return new StructuralSample(step, squared.Value / n, distance, new Complex(re111.Value / n, im111.Value / n), new Complex(re222.Value / n, im222.Value / n),
        //    new Complex(re200.Value / n, im200.Value / n)); // 261218Cl 変更前 (E3)
        if (weighted) // 261218Cl 追加 (E3): 重みの和で割る
            return new StructuralSample(step, squared.Value / n, distance, new Complex(re111.Value / totalMass, im111.Value / totalMass),
                new Complex(re222.Value / totalMass, im222.Value / totalMass), new Complex(re200.Value / totalMass, im200.Value / totalMass));
        return new StructuralSample(step, squared.Value / n, distance, new Complex(re111.Value / n, im111.Value / n), new Complex(re222.Value / n, im222.Value / n),
            new Complex(re200.Value / n, im200.Value / n));
    }
}

/// <summary>261217Cl 追加 (M5a-2、I27-D D133・D136・P129・P136): 1 つの区間 (種類と b で決まる) の標本。延長しても同じ区間に足し続ける (b・間隔の位相を保つ)。
/// BaseDriftEv は区間の b の歩の H_eff の累計 (区間の漂い = 終わりの累計 − これ。I27-D D133)。EndStep は最後に観測した歩が知る区間の終わり (延長で伸びる)。
/// 一覧は観測者 (計算スレッド) だけが足す。集計は読むだけで、不変の結果から一覧を参照せず、UI スレッドへ渡さない (I28-D D145)</summary>
internal sealed class SegmentSamples(RunSegment segment, long baseStep, double baseDriftEv)
{
    /// <summary>261217Cl 追加</summary>
    public RunSegment Segment { get; } = segment;

    /// <summary>261217Cl 追加</summary>
    public long BaseStep { get; } = baseStep;

    /// <summary>261217Cl 追加</summary>
    public double BaseDriftEv { get; } = baseDriftEv;

    /// <summary>261217Cl 追加</summary>
    public long EndStep { get; internal set; }

    /// <summary>261217Cl 追加: 最後に観測した歩と、その歩の H_eff の累計</summary>
    public long LastStep { get; internal set; }

    /// <summary>261217Cl 追加</summary>
    public double LastDriftEv { get; internal set; }

    /// <summary>261217Cl 追加: 統計の区間か (平衡化の区間の標本は傾向を見るためだけ)</summary>
    public bool IsStatistics => Segment is RunSegment.LowStatistics or RunSegment.HighStatistics;

    /// <summary>261217Cl 追加</summary>
    public List<ThermodynamicSample> Thermodynamic { get; } = [];

    /// <summary>261217Cl 追加</summary>
    public List<StructuralSample> Structural { get; } = [];

    /// <summary>261217Cl 追加 (A1a): 原子ごとの変位のモーメント (統計の区間だけ。構造の標本と同じ歩で足す)。
    /// 261217Cl 追加 (A1b、codex2 I45-D D246・I45-P D239): 加熱実験が低温の版を発行して高温の最初の観測を終えた後に解放する (以後は null で <see cref="MomentsReleased"/>)</summary>
    //public AtomDisplacementMoments? Moments { get; init; } // 261217Cl 変更前
    public AtomDisplacementMoments? Moments { get => moments; init => moments = value; }

    AtomDisplacementMoments? moments; // 261217Cl 追加 (A1b)

    /// <summary>261217Cl 追加 (A1b): 集計を解放したか (解放した区間の変位の結果は作り直せない)</summary>
    public bool MomentsReleased { get; private set; }

    /// <summary>261217Cl 追加 (A1b、I45-P D239): 集計を解放する (何度呼んでもよい。集計の無い区間では何もしない)。配置・熱力学・構造の標本は残す</summary>
    internal void ReleaseMoments()
    {
        if (moments is null) return;
        (moments, MomentsReleased) = (null, true);
    }

    /// <summary>261217Cl 追加 (A1b、codex2 I45-D D237・I45-P D241): 完全な配置の保持 (平衡化の区間も。保持しない観測の条件なら null)</summary>
    public ConfigurationLog? Configurations { get; init; }
}

/// <summary>261217Cl 追加 (M5a-2、設計書 §8.12、codex2 I27-D D130〜D133・D136・P129〜P132・P136): 標準の加熱実験の観測者 (計算スレッドの中で同期的に、数値の標本を全部持つ)。
/// 開始 (<see cref="OnStarted"/>) で歩 0 の位置を格子点の基準 (分率、整数像込み) にし、各区間で区間内の番号 k = Step − b が間隔の倍数の歩だけ標本を採る。
/// 平衡化の区間も採る (統計とは別の区間として持つ)。区間の切り替えは各歩の (区間の種類, b) で判断し、新しい区間の最初の歩は k = 1 でなければならない (観測の取りこぼし)。
/// 261217Cl 変更 (A1b): 完全な配置も区間ごとに <see cref="SegmentSamples.Configurations"/> へ保持する (歩 0 は <see cref="InitialConfiguration"/>。変更前は「配置の保存は後の段」)。
/// 261217Cl 追加 (A1a、codex2 I40-D D214・I40-P P195): 統計の区間では構造の標本の歩に原子ごとの変位 d′ を <see cref="SegmentSamples.Moments"/> へ足す</summary>
internal sealed class HeatingObserver(ObservationPlan plan) : IStepObserver
{
    readonly List<SegmentSamples> segments = [];
    readonly long baseBlockSteps = BlockStatistics.BaseBlockLength(plan.ThermodynamicStride, plan.StructuralStride); // 261217Cl 追加 (A1a)
    StructureProbe? probe;
    Vec3d[] reference = []; // 261217Cl 追加 (A1a): 歩 0 の格子点 (分率、整数像込み)
    double[] wx = [], wy = [], wz = []; // 261217Cl 追加 (A1a): d′ の作業の配列
    ConfigurationFrame? initialConfiguration; // 261217Cl 追加 (A1b)
    double timeStepFs; // 261217Cl 追加 (A1b)
    double lastDriftEv;
    long lastStep = -1;

    /// <summary>261217Cl 追加</summary>
    public ObservationPlan Plan { get; } = plan;

    /// <summary>261217Cl 追加: 観測した区間 (順に)</summary>
    public IReadOnlyList<SegmentSamples> Segments => segments;

    /// <summary>261217Cl 追加 (A1a): 歩 0 の格子点 sᵢ⁰ (超格子の分率、整数像込み。開始の前は空)</summary>
    public ReadOnlySpan<Vec3d> ReferenceFractional => reference;

    /// <summary>261218Cl 追加 (多元素化、I76-D D541): 反射を質量で重みづけしているか (多元素。開始の前は false)</summary>
    public bool WeightedReflections => probe?.WeightedReflections == true;

    /// <summary>261217Cl 追加 (A1b、codex2 I45-D D238・I45-P D241): 歩 0 の配置 (H・折り返した位置・整数像。区間の配置の件数・間引きには数えない。保持しない条件 (間隔 0) と開始の前は null)</summary>
    public ConfigurationFrame? InitialConfiguration => initialConfiguration;

    /// <summary>261217Cl 追加: 歩 0 の配置を格子点の基準にする (2 回目・歩 0 でない開始は InvalidOperationException。I28-D D141)。
    /// 観測の単位胞の数が原子数 4·nc³ と合わなければ ArgumentException (I28-D D140: 4³ の実行を 5³ で観測すると例外なしに反射がほぼ消えた値を記録した)</summary>
    public void OnStarted(in CompletedStepView initial)
    {
        if (probe is not null) throw new InvalidOperationException("The observer was already started.");
        if (!initial.IsInitialState) throw new InvalidOperationException($"Observation must start from step zero, not step {initial.Step}.");
        var n = initial.AtomCount;
        var nc = Plan.CellsPerEdge;
        //if ((Int128)4 * nc * nc * nc != n) throw new ArgumentException($"Observation cells ({nc}) do not match the initial atom count ({n}).", nameof(initial)); // 261218Cl 変更前 (E2)
        if (Plan.AtomCount != n) throw new ArgumentException($"Observation cells ({nc}, {Plan.AtomsPerCell} atoms per cell) do not match the initial atom count ({n}).", nameof(initial));
        var reference = new Vec3d[n];
        var inverse = initial.Cell.InverseH;
        for (var i = 0; i < n; i++)
        {
            var s = inverse * new Vec3d(initial.X[i], initial.Y[i], initial.Z[i]);
            reference[i] = new Vec3d(s.X + initial.ImageX[i], s.Y + initial.ImageY[i], s.Z + initial.ImageZ[i]);
        }
        var initialFrame = Plan.ConfigurationStride > 0 ? ConfigurationFrame.Capture(initial) : null; // 261217Cl 追加 (A1b): 保持する条件のときだけ
        probe = new StructureProbe(reference, initial.MassesU, Plan.CellsPerEdge, Plan.PairA, Plan.PairB);
        (this.reference, wx, wy, wz) = (reference, new double[n], new double[n], new double[n]);
        (initialConfiguration, timeStepFs) = (initialFrame, initial.TimeStepFs); // 261217Cl 追加 (A1b)
        (lastDriftEv, lastStep) = (initial.EffectiveEnergyDriftEv, initial.Step);
    }

    /// <summary>261217Cl 追加: 確定した歩ごとに 1 回。歩が続いていない・開始していないなら InvalidOperationException。
    /// 標本は先に作り、測定が全部済んでから区間・標本・最後の歩を更新する (I28-D D142: 失敗した歩は何も足さない。積分の完成状態は巻き戻さない)。
    /// 261217Cl 追加 (A1a、codex2 I40-D D214・D215): 新しい区間・一覧の容量を先に確保し、原子ごとのモーメントを最後の例外の出うる操作として足す
    /// (足す前に検査と確保を済ませ、失敗すれば何も変えない)。その後は例外の出ない更新だけ。
    /// 261217Cl 追加 (A1b、codex2 I45-D D245・I45-P D243): 配置のフレームの写しと表の確保・間引きの新しい表も、モーメントを足す前に済ませる (確定は例外の出ない更新の中)</summary>
    public void OnCompleted(in CompletedStepView step)
    {
        if (probe is null) throw new InvalidOperationException("The observer was not started.");
        if (step.Step != lastStep + 1) throw new InvalidOperationException($"Step {step.Step} was observed after step {lastStep}.");
        var k = step.StepInSegment;
        var current = segments.Count == 0 ? null : segments[^1];
        var opens = current is null || current.Segment != step.Segment || current.BaseStep != step.SegmentBaseStep;
        if (opens && k != 1) throw new InvalidOperationException($"Segment {step.Segment} from step {step.SegmentBaseStep} was first observed at its step {k}.");
        ThermodynamicSample? thermodynamic = null;
        StructuralSample? structural = null;
        if (k % Plan.ThermodynamicStride == 0)
        {
            var volume = step.Cell.VolumeA3;
            var n = step.AtomCount;
            thermodynamic = new ThermodynamicSample(step.Step, step.TemperatureK, step.KineticEv / n, step.PotentialEv / n, step.PressureEvPerA3,
                volume, Math.Cbrt(volume) / Plan.CellsPerEdge, step.EffectiveEnergyDriftEv);
        }
        var statistics = step.Segment is RunSegment.LowStatistics or RunSegment.HighStatistics; // 261217Cl 追加 (A1a)
        var collect = statistics && k % Plan.StructuralStride == 0;
        if (k % Plan.StructuralStride == 0)
            //structural = probe.Measure(step.Step, step.Cell, step.X, step.Y, step.Z, step.ImageX, step.ImageY, step.ImageZ); // 261217Cl 変更前
            structural = probe.Measure(step.Step, step.Cell, step.X, step.Y, step.Z, step.ImageX, step.ImageY, step.ImageZ,
                collect ? wx : default, collect ? wy : default, collect ? wz : default);
        //if (opens) // 261217Cl 変更前 (A1a: 確保を先に済ませる)
        //{
        //    current = new SegmentSamples(step.Segment, step.SegmentBaseStep, lastDriftEv);
        //    segments.Add(current);
        //}
        var target = opens ? new SegmentSamples(step.Segment, step.SegmentBaseStep, lastDriftEv)
        {
            Moments = statistics ? new AtomDisplacementMoments(probe.AtomCount, step.SegmentBaseStep, baseBlockSteps) : null,
            Configurations = Plan.ConfigurationStride > 0 // 261217Cl 追加 (A1b)
                ? new ConfigurationLog(step.Segment, step.SegmentBaseStep, Plan.ConfigurationStride, Plan.ConfigurationFramesPerSegment, probe.AtomCount, timeStepFs) : null,
        } : current!;
        if (opens) segments.EnsureCapacity(segments.Count + 1);
        if (thermodynamic is not null) target.Thermodynamic.EnsureCapacity(target.Thermodynamic.Count + 1);
        if (structural is not null) target.Structural.EnsureCapacity(target.Structural.Count + 1);
        var log = target.Configurations; // 261217Cl 追加 (A1b): 写しと表の確保 (公開しない)
        var append = log?.Prepare(step.Step, log.Keeps(step.Step) ? ConfigurationFrame.Capture(step) : null);
        if (collect) target.Moments!.Add(step.Step, wx, wy, wz);

        // ここから例外の出ない更新だけ
        if (opens) segments.Add(target);
        current = target;
        current.EndStep = step.SegmentEndStep;
        if (thermodynamic is { } t) current.Thermodynamic.Add(t);
        if (structural is { } s) current.Structural.Add(s);
        (lastDriftEv, lastStep) = (step.EffectiveEnergyDriftEv, step.Step);
        (current.LastStep, current.LastDriftEv) = (lastStep, lastDriftEv);
        if (append is { } a) log!.Commit(a); // 261217Cl 追加 (A1b)
    }
}
