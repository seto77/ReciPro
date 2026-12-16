using System.Numerics;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Numerics;

namespace ReciPro.Atomistics.Runs;

/// <summary>261217Cl 追加 (M5a-2、設計書 §8.12、codex2 I27-D D133・I27-P P129): 観測の条件。熱力学量は区間内の番号 k が thermodynamicStride の倍数の歩、
/// 構造 (格子点 RMS・選んだ距離・反射) は structuralStride の倍数の歩で採る (k &gt; 0。区間の最後が倍数でなくても足さない)。
/// 選んだ距離は固定の 2 原子の ID (既定は FCC の列挙で原子 0 とその最近接の一つ nc。I27-D D132・P132)。反射は単位胞の 111・222・200 を超格子の指数 nc·h で</summary>
internal sealed record ObservationPlan
{
    /// <summary>261217Cl 追加: 各方向の単位胞の数 (格子定数 = ∛V / nc、反射の超格子の指数 nc·h)</summary>
    public int CellsPerEdge { get; }

    /// <summary>261217Cl 追加</summary>
    public int ThermodynamicStride { get; }

    /// <summary>261217Cl 追加</summary>
    public int StructuralStride { get; }

    /// <summary>261217Cl 追加: 距離を測る 2 原子の ID</summary>
    public int PairA { get; }

    /// <summary>261217Cl 追加</summary>
    public int PairB { get; }

    /// <summary>261217Cl 追加: pairB の既定 (−1) は nc (予約値は −1 だけ。I28-D D144)</summary>
    public ObservationPlan(int cellsPerEdge, int thermodynamicStride = 5, int structuralStride = 10, int pairA = 0, int pairB = -1)
    {
        if (cellsPerEdge < 1) throw new ArgumentOutOfRangeException(nameof(cellsPerEdge), cellsPerEdge, "At least one unit cell per edge is needed.");
        if (thermodynamicStride < 1) throw new ArgumentOutOfRangeException(nameof(thermodynamicStride), thermodynamicStride, "Stride must be at least one step.");
        if (structuralStride < 1) throw new ArgumentOutOfRangeException(nameof(structuralStride), structuralStride, "Stride must be at least one step.");
        if (pairB < -1) throw new ArgumentOutOfRangeException(nameof(pairB), pairB, "Only -1 selects the default atom.");
        if (pairB == -1) pairB = cellsPerEdge;
        if (pairA < 0 || pairA == pairB) throw new ArgumentOutOfRangeException(nameof(pairA), pairA, "The selected pair needs two different atoms.");
        (CellsPerEdge, ThermodynamicStride, StructuralStride, PairA, PairB) = (cellsPerEdge, thermodynamicStride, structuralStride, pairA, pairB);
    }
}

/// <summary>261217Cl 追加 (M5a-2、I27-D D136): 熱力学量の 1 標本。K・U は原子あたり (eV)、P は eV/Å³ (取得できなければ null。I28-D D146: 数値の異常の NaN と区別する)、
/// 格子定数は ∛V / nc (Å)、EffectiveDriftEv は H_eff の 1 歩ごとの変化の累計 (区間の漂いは区間の基準 <see cref="SegmentSamples.BaseDriftEv"/> との差)</summary>
internal readonly record struct ThermodynamicSample(long Step, double TemperatureK, double KineticPerAtomEv, double PotentialPerAtomEv, double? PressureEvPerA3,
    double VolumeA3, double LatticeConstantA, double EffectiveDriftEv);

/// <summary>261217Cl 追加 (M5a-2、I27-D D130・D131・P130・P131): 構造の 1 標本。MeanSquaredDisplacementA2 は格子点からの変位の二乗平均 M = Σ‖H(dᵢ − c)‖²/N (Å²、瞬間のセル)、
/// SelectedDistanceA は選んだ 2 原子の最小像の距離、S111・S222・S200 は規格化した複素振幅 S_h = (1/N)Σexp[−2πi G·(sᵢ − c)] (G = nc·h)。
/// 区間の反射の強度は |⟨S_h⟩|² (平均してから二乗する。瞬間の |S_h|² の平均とは違う)、区間の RMS は √⟨M⟩</summary>
internal readonly record struct StructuralSample(long Step, double MeanSquaredDisplacementA2, double SelectedDistanceA, Complex S111, Complex S222, Complex S200);

/// <summary>261217Cl 追加 (M5a-2、I27-D D131・P130・P131): 格子点からの変位・選んだ距離・反射の複素振幅を、1 つの配置から求める (状態を持たない計算。作業の配列だけ持つ)。
/// 格子点は基準の分率座標 sᵢ⁰ (セルとともに伸縮する)。変位は分率で dᵢ = H⁻¹rᵢ + Iᵢ − sᵢ⁰ (整数像を使い、最小像で切り戻さない: 格子点から離れたことを残す)、
/// 全体の並進 c = Σmᵢdᵢ/Σmᵢ を引く。反射の位相は折り返した分率 sᵢ = H⁻¹rᵢ から c を引いて −2π G·(sᵢ − c) (負号。G は整数なので像に依らない)。
/// I28-D D143: 全原子に共通の整数像 (原子 0 の像) を long の差で先に除き、位相には c − round(c) を使う (大きな像でも小数部分と位相の精度を保つ。整数の並進なので結果は同じ)</summary>
internal sealed class StructureProbe
{
    readonly double[] s0x, s0y, s0z, mass, sx, sy, sz, dx, dy, dz;
    readonly double totalMass;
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
    }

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
            var (sin, cos) = Math.SinCos(-twoPi * g * (ux + uy + uz));
            re111.Add(cos);
            im111.Add(sin);
            (sin, cos) = Math.SinCos(-twoPi * 2 * g * (ux + uy + uz));
            re222.Add(cos);
            im222.Add(sin);
            (sin, cos) = Math.SinCos(-twoPi * 2 * g * ux);
            re200.Add(cos);
            im200.Add(sin);
        }
        var distance = cell.NearestImage(inverse * new Vec3d(x[pairA] - x[pairB], y[pairA] - y[pairB], z[pairA] - z[pairB])).DisplacementA.Length;
        if (centered)
            for (var i = 0; i < n; i++) (centeredX[i], centeredY[i], centeredZ[i]) = (dx[i] - c.X, dy[i] - c.Y, dz[i] - c.Z);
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

    /// <summary>261217Cl 追加 (A1a): 原子ごとの変位のモーメント (統計の区間だけ。構造の標本と同じ歩で足す)</summary>
    public AtomDisplacementMoments? Moments { get; init; }
}

/// <summary>261217Cl 追加 (M5a-2、設計書 §8.12、codex2 I27-D D130〜D133・D136・P129〜P132・P136): 標準の加熱実験の観測者 (計算スレッドの中で同期的に、数値の標本を全部持つ)。
/// 開始 (<see cref="OnStarted"/>) で歩 0 の位置を格子点の基準 (分率、整数像込み) にし、各区間で区間内の番号 k = Step − b が間隔の倍数の歩だけ標本を採る。
/// 平衡化の区間も採る (統計とは別の区間として持つ)。区間の切り替えは各歩の (区間の種類, b) で判断し、新しい区間の最初の歩は k = 1 でなければならない (観測の取りこぼし)。
/// 配置の保存 (50 歩ごと) は別の持ち主で後の段。
/// 261217Cl 追加 (A1a、codex2 I40-D D214・I40-P P195): 統計の区間では構造の標本の歩に原子ごとの変位 d′ を <see cref="SegmentSamples.Moments"/> へ足す</summary>
internal sealed class HeatingObserver(ObservationPlan plan) : IStepObserver
{
    readonly List<SegmentSamples> segments = [];
    readonly long baseBlockSteps = BlockStatistics.BaseBlockLength(plan.ThermodynamicStride, plan.StructuralStride); // 261217Cl 追加 (A1a)
    StructureProbe? probe;
    Vec3d[] reference = []; // 261217Cl 追加 (A1a): 歩 0 の格子点 (分率、整数像込み)
    double[] wx = [], wy = [], wz = []; // 261217Cl 追加 (A1a): d′ の作業の配列
    double lastDriftEv;
    long lastStep = -1;

    /// <summary>261217Cl 追加</summary>
    public ObservationPlan Plan { get; } = plan;

    /// <summary>261217Cl 追加: 観測した区間 (順に)</summary>
    public IReadOnlyList<SegmentSamples> Segments => segments;

    /// <summary>261217Cl 追加 (A1a): 歩 0 の格子点 sᵢ⁰ (超格子の分率、整数像込み。開始の前は空)</summary>
    public ReadOnlySpan<Vec3d> ReferenceFractional => reference;

    /// <summary>261217Cl 追加: 歩 0 の配置を格子点の基準にする (2 回目・歩 0 でない開始は InvalidOperationException。I28-D D141)。
    /// 観測の単位胞の数が原子数 4·nc³ と合わなければ ArgumentException (I28-D D140: 4³ の実行を 5³ で観測すると例外なしに反射がほぼ消えた値を記録した)</summary>
    public void OnStarted(in CompletedStepView initial)
    {
        if (probe is not null) throw new InvalidOperationException("The observer was already started.");
        if (!initial.IsInitialState) throw new InvalidOperationException($"Observation must start from step zero, not step {initial.Step}.");
        var n = initial.AtomCount;
        var nc = Plan.CellsPerEdge;
        if ((Int128)4 * nc * nc * nc != n) throw new ArgumentException($"Observation cells ({nc}) do not match the initial atom count ({n}).", nameof(initial));
        var reference = new Vec3d[n];
        var inverse = initial.Cell.InverseH;
        for (var i = 0; i < n; i++)
        {
            var s = inverse * new Vec3d(initial.X[i], initial.Y[i], initial.Z[i]);
            reference[i] = new Vec3d(s.X + initial.ImageX[i], s.Y + initial.ImageY[i], s.Z + initial.ImageZ[i]);
        }
        probe = new StructureProbe(reference, initial.MassesU, Plan.CellsPerEdge, Plan.PairA, Plan.PairB);
        (this.reference, wx, wy, wz) = (reference, new double[n], new double[n], new double[n]);
        (lastDriftEv, lastStep) = (initial.EffectiveEnergyDriftEv, initial.Step);
    }

    /// <summary>261217Cl 追加: 確定した歩ごとに 1 回。歩が続いていない・開始していないなら InvalidOperationException。
    /// 標本は先に作り、測定が全部済んでから区間・標本・最後の歩を更新する (I28-D D142: 失敗した歩は何も足さない。積分の完成状態は巻き戻さない)。
    /// 261217Cl 追加 (A1a、codex2 I40-D D214・D215): 新しい区間・一覧の容量を先に確保し、原子ごとのモーメントを最後の例外の出うる操作として足す
    /// (足す前に検査と確保を済ませ、失敗すれば何も変えない)。その後は例外の出ない更新だけ</summary>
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
        } : current!;
        if (opens) segments.EnsureCapacity(segments.Count + 1);
        if (thermodynamic is not null) target.Thermodynamic.EnsureCapacity(target.Thermodynamic.Count + 1);
        if (structural is not null) target.Structural.EnsureCapacity(target.Structural.Count + 1);
        if (collect) target.Moments!.Add(step.Step, wx, wy, wz);

        // ここから例外の出ない更新だけ
        if (opens) segments.Add(target);
        current = target;
        current.EndStep = step.SegmentEndStep;
        if (thermodynamic is { } t) current.Thermodynamic.Add(t);
        if (structural is { } s) current.Structural.Add(s);
        (lastDriftEv, lastStep) = (step.EffectiveEnergyDriftEv, step.Step);
        (current.LastStep, current.LastDriftEv) = (lastStep, lastDriftEv);
    }
}
