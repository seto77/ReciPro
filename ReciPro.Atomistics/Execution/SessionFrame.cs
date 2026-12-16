using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Execution;

/// <summary>261217Cl 追加 (M6a、codex2 I30-D D182・I30-P P171): 表示用の 1 つの完成歩の配置と瞬間量 (三重バッファの入れ物。配列は最初に 1 回だけ確保)。
/// どの量も同じ完成歩 (<see cref="Step"/>) のもの。a = ∛V/nc は瞬間の格子定数 (区間の平均 ā とは別)。構造の表示量 (選んだ距離・瞬間の S) は V1 で、その歩で計算して足す。
/// 書くのは計算スレッドだけ (<see cref="Fill"/>)。<see cref="Number"/> = 0 は未発行</summary>
internal sealed class SessionFrame
{
    readonly double[] x, y, z;
    readonly int[] imageX, imageY, imageZ;

    /// <summary>261217Cl 追加</summary>
    public SessionFrame(int atomCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(atomCount);
        (x, y, z) = (new double[atomCount], new double[atomCount], new double[atomCount]);
        (imageX, imageY, imageZ) = (new int[atomCount], new int[atomCount], new int[atomCount]);
    }

    /// <summary>261217Cl 追加: 実行の識別</summary>
    public Guid RunId { get; private set; }

    /// <summary>261217Cl 追加: 発行の連番 (1, 2, …。0 は未発行)</summary>
    public long Number { get; private set; }

    /// <summary>261217Cl 追加: 完成歩と時間 (fs)</summary>
    public long Step { get; private set; }

    /// <summary>261217Cl 追加</summary>
    public double TimeFs { get; private set; }

    /// <summary>261217Cl 追加: この歩が属する区間と b</summary>
    public RunSegment Segment { get; private set; }

    /// <summary>261217Cl 追加</summary>
    public long SegmentBaseStep { get; private set; }

    /// <summary>261217Cl 追加: セル (不変)</summary>
    public Cell? Cell { get; private set; }

    /// <summary>261217Cl 追加: 位置 (Å、折り返した直交座標) と整数の像</summary>
    public ReadOnlySpan<double> X => x;

    /// <summary>261217Cl 追加</summary>
    public ReadOnlySpan<double> Y => y;

    /// <summary>261217Cl 追加</summary>
    public ReadOnlySpan<double> Z => z;

    /// <summary>261217Cl 追加</summary>
    public ReadOnlySpan<int> ImageX => imageX;

    /// <summary>261217Cl 追加</summary>
    public ReadOnlySpan<int> ImageY => imageY;

    /// <summary>261217Cl 追加</summary>
    public ReadOnlySpan<int> ImageZ => imageZ;

    /// <summary>261217Cl 追加: 瞬間の温度 (K)・1 原子あたりの K・U (eV)・圧力 (eV/Å³、無ければ null)・格子定数 ∛V/nc (Å)</summary>
    public double TemperatureK { get; private set; }

    /// <summary>261217Cl 追加</summary>
    public double KineticPerAtomEv { get; private set; }

    /// <summary>261217Cl 追加</summary>
    public double PotentialPerAtomEv { get; private set; }

    /// <summary>261217Cl 追加</summary>
    public double? PressureEvPerA3 { get; private set; }

    /// <summary>261217Cl 追加</summary>
    public double LatticeConstantA { get; private set; }

    /// <summary>261217Cl 追加: この歩で使った熱浴・圧力浴の目標 (無ければ null)</summary>
    public double? TargetTemperatureK { get; private set; }

    /// <summary>261217Cl 追加</summary>
    public double? TargetPressureEvPerA3 { get; private set; }

    /// <summary>261217Cl 追加: 完成状態から書く (計算スレッド)</summary>
    internal void Fill(Guid runId, long number, in CompletedStepView view, int cellsPerEdge)
    {
        if (view.AtomCount != x.Length) throw new ArgumentException($"The frame holds {x.Length} atoms, the run has {view.AtomCount}.", nameof(view));
        view.X.CopyTo(x);
        view.Y.CopyTo(y);
        view.Z.CopyTo(z);
        view.ImageX.CopyTo(imageX);
        view.ImageY.CopyTo(imageY);
        view.ImageZ.CopyTo(imageZ);
        (RunId, Number, Step, TimeFs, Segment, SegmentBaseStep, Cell) = (runId, number, view.Step, view.TimeFs, view.Segment, view.SegmentBaseStep, view.Cell);
        (TemperatureK, KineticPerAtomEv, PotentialPerAtomEv, PressureEvPerA3) = (view.TemperatureK, view.KineticEv / x.Length, view.PotentialEv / x.Length, view.PressureEvPerA3);
        LatticeConstantA = Math.Cbrt(view.Cell.VolumeA3) / cellsPerEdge;
        (TargetTemperatureK, TargetPressureEvPerA3) = (view.Thermostat?.TargetTemperatureK, view.Barostat?.TargetPressureEvPerA3);
    }
}
