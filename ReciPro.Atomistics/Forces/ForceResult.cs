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
    /// <summary>261216Cl 追加: 座標が非有限</summary>
    NonFiniteInput,
    /// <summary>261216Cl 変更 (M1d): 二原子が重なる (周期像の上も含む)。LJ では r &lt; <see cref="LennardJonesTS.OverlapDistanceInSigma"/>·σ。Value は r² (Å²)</summary>
    Overlap,
    /// <summary>261216Cl 追加: 距離・U・W・力が非有限になった</summary>
    NonFiniteResult,
    /// <summary>261216Cl 追加 (M5a-1、codex2 I13-P P31・I25-D D104・I25-P P109): 二原子が、重なりではないが力場に渡した停止の距離より近い (LJ では <see cref="LennardJonesTS.StopDistanceInSigma"/>·σ)。
    /// 有限の力のまま破綻する前に止める実行の守りで、模型そのものは変えない。Value は r² (Å²)。261217Cl 追加 (I26-D D115): 画面には √Value を距離 (Å) として示す (<see cref="Overlap"/> も同じ)</summary>
    CloseApproach,
}

/// <summary>261216Cl 追加: 力が評価できない異常。積分器はこの一歩を確定せず、直前の完成状態を保つ。
/// 原子の添字が分からないときは -1</summary>
public sealed class ForceEvaluationException(ForceFailureKind kind, int atom, int otherAtom, double value, string message) : Exception(message)
{
    public ForceFailureKind Kind { get; } = kind; // 261216Cl 追加
    public int Atom { get; } = atom; // 261216Cl 追加
    public int OtherAtom { get; } = otherAtom; // 261216Cl 追加
    public double Value { get; } = value; // 261216Cl 追加
}
