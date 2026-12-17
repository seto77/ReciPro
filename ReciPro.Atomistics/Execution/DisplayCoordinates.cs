using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Execution;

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

    /// <summary>261217Cl 追加: 歩 0 の格子点 (超格子の分率、整数像込み)・質量・単位胞の数・距離を測る 2 原子</summary>
    public DisplayCoordinates(ReadOnlySpan<Vec3d> referenceFractional, ReadOnlySpan<double> massesU, int cellsPerEdge, int pairA, int pairB)
    {
        probe = new StructureProbe(referenceFractional, massesU, cellsPerEdge, pairA, pairB);
        var n = probe.AtomCount;
        (dx, dy, dz) = (new double[n], new double[n], new double[n]);
    }

    /// <summary>261217Cl 追加: 標準の加熱実験の歩 0 (計画の FCC。整数像は 0) を基準にする。選んだ 2 原子は観測の条件から (既定は計画の nc と既定の間隔)。
    /// 観測の nc が計画と違えば ArgumentException (MdSession と同じ。I55-P P280・D329)</summary>
    public static DisplayCoordinates ForPlan(StandardHeatingPlan plan, ObservationPlan? observation = null)
    {
        ArgumentNullException.ThrowIfNull(plan);
        observation ??= new ObservationPlan(plan.CellsPerEdge);
        if (observation.CellsPerEdge != plan.CellsPerEdge)
            throw new ArgumentException($"The observation has {observation.CellsPerEdge} cells per edge, the plan {plan.CellsPerEdge}.", nameof(observation));
        var lattice = FccLattice.Build(plan.LatticeConstantA, plan.CellsPerEdge, plan.CellsPerEdge, plan.CellsPerEdge);
        var reference = new Vec3d[lattice.PositionsA.Length];
        for (var i = 0; i < reference.Length; i++) reference[i] = lattice.Cell.ToFractional(lattice.PositionsA[i]);
        var masses = new double[reference.Length];
        Array.Fill(masses, plan.Scale.MassU);
        return new DisplayCoordinates(reference, masses, plan.CellsPerEdge, observation.PairA, observation.PairB);
    }

    /// <summary>261217Cl 追加</summary>
    public int AtomCount => probe.AtomCount;

    /// <summary>261217Cl 追加: 配置 (折り返した直交座標 Å と整数像) から表示の位置を outX・Y・Z (長さは原子数) に書き、同じ配置の構造の標本を返す。
    /// magnification は正の有限 (外れたら ArgumentOutOfRangeException。何も書かない)。出力の 3 つは互いに重ならないこと (I55-P P280・D329。重なれば ArgumentException)</summary>
    public StructuralSample Compute(long step, Cell cell, ReadOnlySpan<double> x, ReadOnlySpan<double> y, ReadOnlySpan<double> z, ReadOnlySpan<int> ix, ReadOnlySpan<int> iy, ReadOnlySpan<int> iz,
        double magnification, Span<double> outX, Span<double> outY, Span<double> outZ)
    {
        ArgumentNullException.ThrowIfNull(cell);
        if (!(double.IsFinite(magnification) && magnification > 0)) throw new ArgumentOutOfRangeException(nameof(magnification), magnification, "The magnification must be positive and finite.");
        var n = probe.AtomCount;
        if (outX.Length != n || outY.Length != n || outZ.Length != n) throw new ArgumentException($"The outputs do not have {n} atoms.");
        if (outX.Overlaps(outY) || outX.Overlaps(outZ) || outY.Overlaps(outZ)) throw new ArgumentException("The outputs overlap.");
        var sample = probe.Measure(step, cell, x, y, z, ix, iy, iz, dx, dy, dz);
        var h = cell.H;
        var k = magnification - 1;
        for (var i = 0; i < n; i++)
        {
            var r = new Vec3d(x[i], y[i], z[i]) + h * new Vec3d(ix[i] + k * dx[i], iy[i] + k * dy[i], iz[i] + k * dz[i]);
            (outX[i], outY[i], outZ[i]) = (r.X, r.Y, r.Z);
        }
        return sample;
    }
}
