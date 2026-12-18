using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Execution;

/// <summary>261217Cl 追加 (V1b、codex2 d2 §4.3・I56-D D339・D340): 周期像の表示。NearLatticePoint = 倍率の前に、重心を除いた変位 d′ をいまのセルの計量で最も近い像へ戻す
/// (eᵢ = d′ᵢ − nᵢ、nᵢ = <see cref="Cell.NearestImage"/>(d′ᵢ) の番号。三斜では成分ごとの round と違い得る。固体では d′ は半格子より十分小さく、連続と同じ)。
/// InCell = 連続の表示の分率 sᵢ⁰ + β + m·d′ᵢ を最後に [0, 1) へ折り返す (境界で表示の球が飛ぶ。整数の倍率なら近い像を先に選んでも同じ)。
/// Continuous = 整数像込みの連続の変位のまま (V1a の表示。拡散・融解で原子が格子点から離れたことを残す)</summary>
internal enum PeriodicDisplay
{
    NearLatticePoint,
    InCell,
    Continuous,
}

/// <summary>261217Cl 追加 (V1a、設計書 §1.7「表示の位置」、codex2 I54-D D313・I54-P P256・P257・P259): 3D の表示の位置 (Å) を 1 つの配置から求める (UI のスレッドで呼ぶ。作業の配列を持つ)。
/// 表示の位置は r_display,i = H(t)·[sᵢ⁰ + b(t) + m·dᵢ′] (sᵢ⁰ = 歩 0 の格子点の分率 (整数像込み)、b = 質量で重みを付けた分率の重心の変位、dᵢ′ = 重心を除いた分率の変位、m = 表示の倍率)。
/// 同じ値を rᵢ + H·Iᵢ + (m − 1)·H·dᵢ′ で求める (rᵢ = 折り返した位置、Iᵢ = 整数像。m = 1 では連続の実の位置そのもの)。重心の漂いとセルの一様な伸縮は倍率で増幅しない。
/// dᵢ′・瞬間の格子点 RMS・選んだ 2 原子の距離は観測と同じ <see cref="StructureProbe"/> で求める (共通の大きな像を long で先に除く工夫も同じ)。
/// 倍率は表示だけで、返す標本 (RMS・距離・反射の振幅) は倍率に依らない。基準は必ず歩 0 (UI が最初に受け取ったフレームを基準にしない。I54-P P256)。
/// 超格子の中心 H·(½, ½, ½) を引くのは描く側 (原子の重心とは別。I54-P P259)</summary>
internal sealed class DisplayCoordinates
{
    readonly StructureProbe probe;
    readonly double[] dx, dy, dz;
    readonly Vec3d[] reference; // 261217Cl 追加 (V1b): 歩 0 の格子点 sᵢ⁰ (重心の追従の表示 H·(sᵢ⁰ + m·eᵢ) に使う)

    /// <summary>261217Cl 追加: 歩 0 の格子点 (超格子の分率、整数像込み)・質量・単位胞の数・距離を測る 2 原子</summary>
    public DisplayCoordinates(ReadOnlySpan<Vec3d> referenceFractional, ReadOnlySpan<double> massesU, int cellsPerEdge, int pairA, int pairB)
    {
        probe = new StructureProbe(referenceFractional, massesU, cellsPerEdge, pairA, pairB);
        var n = probe.AtomCount;
        (dx, dy, dz) = (new double[n], new double[n], new double[n]);
        reference = referenceFractional.ToArray(); // 261217Cl 追加 (V1b)
    }

    /// <summary>261217Cl 追加: 標準の加熱実験の歩 0 (計画の FCC。整数像は 0) を基準にする。選んだ 2 原子は観測の条件から (既定は計画の nc と既定の間隔)。
    /// 観測の nc が計画と違えば ArgumentException (MdSession と同じ。I55-P P280・D329)</summary>
    public static DisplayCoordinates ForPlan(StandardHeatingPlan plan, ObservationPlan? observation = null)
    {
        ArgumentNullException.ThrowIfNull(plan);
        //observation ??= new ObservationPlan(plan.CellsPerEdge); // 261218Cl 変更前 (E2: ここから 8 行)
        //if (observation.CellsPerEdge != plan.CellsPerEdge)
        //    throw new ArgumentException($"The observation has {observation.CellsPerEdge} cells per edge, the plan {plan.CellsPerEdge}.", nameof(observation));
        //var lattice = FccLattice.Build(plan.LatticeConstantA, plan.CellsPerEdge, plan.CellsPerEdge, plan.CellsPerEdge);
        //var reference = new Vec3d[lattice.PositionsA.Length];
        //for (var i = 0; i < reference.Length; i++) reference[i] = lattice.Cell.ToFractional(lattice.PositionsA[i]);
        //var masses = new double[reference.Length];
        //Array.Fill(masses, plan.Scale.MassU);
        // 261218Cl 変更 (多元素化 E2): 計画の格子 (FCC・固溶体・L1₂・B2) と原子ごとの質量
        observation ??= new ObservationPlan(plan.CellsPerEdge, atomsPerCell: plan.AtomsPerCell);
        if (observation.CellsPerEdge != plan.CellsPerEdge || observation.AtomsPerCell != plan.AtomsPerCell)
            throw new ArgumentException($"The observation has {observation.CellsPerEdge} cells per edge ({observation.AtomsPerCell} atoms per cell), the plan {plan.CellsPerEdge} ({plan.AtomsPerCell}).", nameof(observation));
        var (lattice, species) = plan.Build();
        var reference = new Vec3d[lattice.PositionsA.Length];
        for (var i = 0; i < reference.Length; i++) reference[i] = lattice.Cell.ToFractional(lattice.PositionsA[i]);
        var masses = plan.MassesU(species);
        return new DisplayCoordinates(reference, masses, plan.CellsPerEdge, observation.PairA, observation.PairB);
    }

    /// <summary>261217Cl 追加</summary>
    public int AtomCount => probe.AtomCount;

    /// <summary>261217Cl 追加 (V1b、codex2 I56-P P297): 最後の <see cref="Compute"/> の原子 i の、重心を除いた分率の変位 d′ᵢ (楕円体の中心 = 表示の位置 + m·H·(μᵢ − d′ᵢ) に使う。
    /// 表示の周期像の移動は含まない)。Compute の前は 0</summary>
    public Vec3d CenteredDisplacement(int i) => new(dx[i], dy[i], dz[i]);

    /// <summary>261217Cl 追加: 配置 (折り返した直交座標 Å と整数像) から表示の位置を outX・Y・Z (長さは原子数) に書き、同じ配置の構造の標本を返す。
    /// magnification は正の有限 (外れたら ArgumentOutOfRangeException。何も書かない)。出力の 3 つは互いに重ならないこと (I55-P P280・D329。重なれば ArgumentException)。
    /// 261217Cl 追加 (V1b、d2 §4.3): periodic は周期像の表示 (既定は V1a と同じ連続)、followCenterOfMass なら重心の並進 H·b を除く (表示 = H·(sᵢ⁰ + m·eᵢ))。
    /// 重心を除かない表示は rᵢ + H·(Iᵢ − nᵢ) + (m − 1)·H·eᵢ (連続なら nᵢ = 0)。InCell は分率 H⁻¹rᵢ + (m − 1)·d′ᵢ (重心を除けば sᵢ⁰ + m·d′ᵢ) を [0, 1) へ折り返す
    /// (整数像は折り返しで消えるので、大きな像でも精度を失わない)。標本 (RMS・距離・反射) はどの表示でも同じ</summary>
    //public StructuralSample Compute(long step, Cell cell, ReadOnlySpan<double> x, ReadOnlySpan<double> y, ReadOnlySpan<double> z, ReadOnlySpan<int> ix, ReadOnlySpan<int> iy, ReadOnlySpan<int> iz,
    //    double magnification, Span<double> outX, Span<double> outY, Span<double> outZ) // 261217Cl 変更前 (V1b)
    public StructuralSample Compute(long step, Cell cell, ReadOnlySpan<double> x, ReadOnlySpan<double> y, ReadOnlySpan<double> z, ReadOnlySpan<int> ix, ReadOnlySpan<int> iy, ReadOnlySpan<int> iz,
        double magnification, Span<double> outX, Span<double> outY, Span<double> outZ, PeriodicDisplay periodic = PeriodicDisplay.Continuous, bool followCenterOfMass = false)
    {
        ArgumentNullException.ThrowIfNull(cell);
        if (!(double.IsFinite(magnification) && magnification > 0)) throw new ArgumentOutOfRangeException(nameof(magnification), magnification, "The magnification must be positive and finite.");
        var n = probe.AtomCount;
        if (outX.Length != n || outY.Length != n || outZ.Length != n) throw new ArgumentException($"The outputs do not have {n} atoms.");
        if (outX.Overlaps(outY) || outX.Overlaps(outZ) || outY.Overlaps(outZ)) throw new ArgumentException("The outputs overlap.");
        if (!Enum.IsDefined(periodic)) throw new ArgumentOutOfRangeException(nameof(periodic), periodic, "Unknown periodic display."); // 261217Cl 追加 (V1b)
        var sample = probe.Measure(step, cell, x, y, z, ix, iy, iz, dx, dy, dz);
        var h = cell.H;
        //var k = magnification - 1; // 261217Cl 変更前 (V1b)
        var m = magnification;
        static double Wrap(double f) => f - Math.Floor(f) is var w && w < 1 ? w : 0; // [0, 1) (−10⁻¹⁷ の floor の後の 1 は 0 へ)
        for (var i = 0; i < n; i++)
        {
            //var r = new Vec3d(x[i], y[i], z[i]) + h * new Vec3d(ix[i] + k * dx[i], iy[i] + k * dy[i], iz[i] + k * dz[i]); // 261217Cl 変更前 (V1b)
            var d = new Vec3d(dx[i], dy[i], dz[i]);
            Vec3d r;
            if (periodic == PeriodicDisplay.InCell)
            {
                // 連続の表示の分率を最後に [0, 1) へ (I56-D D340)。重心を除かないときは折り返した分率 H⁻¹rᵢ から (整数像は折り返しで消え、大きな像でも精度を失わない)
                var f = followCenterOfMass ? reference[i] + m * d : cell.InverseH * new Vec3d(x[i], y[i], z[i]) + (m - 1) * d;
                r = h * new Vec3d(Wrap(f.X), Wrap(f.Y), Wrap(f.Z));
            }
            else
            {
                var shift = periodic == PeriodicDisplay.NearLatticePoint ? cell.NearestImage(d).ImageShift.AsVec3d : Vec3d.Zero; // 倍率の前に近い像へ (固体では 0。I56-D D339)
                var e = d - shift;
                r = followCenterOfMass ? h * (reference[i] + m * e) : new Vec3d(x[i], y[i], z[i]) + h * (new Vec3d(ix[i], iy[i], iz[i]) - shift + (m - 1) * e);
            }
            (outX[i], outY[i], outZ[i]) = (r.X, r.Y, r.Z);
        }
        return sample;
    }
}
