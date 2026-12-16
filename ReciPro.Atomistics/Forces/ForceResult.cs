namespace ReciPro.Atomistics.Forces;

/// <summary>261216Cl 追加: 力の評価の結果 (力そのものは ForceOutput に書かれる)。
/// VirialEv が null なのは「返さない」で、0 (理想気体など) とは区別する。null を 0 に置き換えて使わない</summary>
/// <param name="PotentialEv">全系のポテンシャルエネルギー U (eV)</param>
/// <param name="VirialEv">全系のビリアル W = Σ rᵢⱼ·Fᵢⱼ (eV)</param>
/// <param name="PairsWithinCutoff">力を計算した対の数 (診断と試験用)</param>
public readonly record struct ForceResult(double PotentialEv, double? VirialEv, long PairsWithinCutoff);

/// <summary>261216Cl 追加: 力が評価できない異常の種類</summary>
public enum ForceFailureKind
{
    /// <summary>座標が非有限</summary>
    NonFiniteInput,
    /// <summary>二原子の距離がゼロ (周期像の上で重なる)</summary>
    Overlap,
    /// <summary>距離・U・W・力が非有限になった</summary>
    NonFiniteResult,
}

/// <summary>261216Cl 追加: 力が評価できない異常。積分器はこの一歩を確定せず、直前の完成状態を保つ。
/// 原子の添字が分からないときは -1</summary>
public sealed class ForceEvaluationException(ForceFailureKind kind, int atom, int otherAtom, double value, string message) : Exception(message)
{
    public ForceFailureKind Kind { get; } = kind;
    public int Atom { get; } = atom;
    public int OtherAtom { get; } = otherAtom;
    public double Value { get; } = value;
}
