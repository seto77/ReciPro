namespace ReciPro.Atomistics.Dynamics;

/// <summary>261216Cl 追加 (M2c): 1 歩の段 (codex2 X2-D §1.2 の 13 段の番号をそのまま値にする)。NVE で動くのは 1・3・6・7・8・9・11・12。
/// 2・10 (CSVR) は M3、4・5 (SCR の圧力と体積) は M4、13 (観測・保存) は M5 で足す</summary>
public enum StepStage
{
    /// <summary>261216Cl 追加 (M2c): 1. 試行を始める (試行用の条件と乱数の準備。確定は段 12。NVE には無い。261216Cl 変更 (I14-D §7): 以前は「条件と乱数の確定」)</summary>
    Begin = 1,
    /// <summary>261216Cl 追加 (M2c): 3. 古い力 Fⁿ で半キック</summary>
    FirstHalfKick = 3,
    /// <summary>261216Cl 追加 (M2c): 6. 位置を進めて折り返し、整数の像を足す</summary>
    Drift = 6,
    /// <summary>261216Cl 追加 (M2c): 7. 近接情報の準備 (要れば作り直し)</summary>
    Neighbors = 7,
    /// <summary>261216Cl 追加 (M2c): 8. 新しい配置の力・U・W</summary>
    Forces = 8,
    /// <summary>261216Cl 追加 (M2c): 9. 新しい力 Fⁿ⁺¹ で半キック</summary>
    SecondHalfKick = 9,
    /// <summary>261216Cl 追加 (M2c): 11. K・T・P を求めて全体を検査</summary>
    Check = 11,
}

/// <summary>261216Cl 追加 (M2c): 1 歩を確定できなかった数値の異常の種類</summary>
public enum StepFailureKind
{
    /// <summary>261216Cl 追加 (M2c): 速度・位置・K・T・P・E が非有限になった</summary>
    NonFiniteState,
    /// <summary>261216Cl 追加 (M2c): 力場が <see cref="Forces.ForceEvaluationException"/> を投げた (重なり・非有限)。詳しい種類は <see cref="StepFailure.ForceKind"/></summary>
    ForceEvaluation,
    /// <summary>261216Cl 追加 (M2c): 位置を折り返せない (整数の像が int を超える、決まった回数の折り返しで分率が [0, 1] の近くに収まらない、折り返した座標が非有限)</summary>
    WrapFailed,
}

/// <summary>261216Cl 追加 (M2c): 確定できなかった 1 歩の記録。完成状態は試行の前 (n) のまま。
/// AttemptedStep は試みた歩の番号 n + 1。原子の添字が無いときは -1。Value は異常を起こした値そのもの (非有限の成分・スカラー・あふれる像の候補・収まらない分率・力場の値。I14-D D28)</summary>
public sealed record StepFailure(long AttemptedStep, StepStage Stage, StepFailureKind Kind, int Atom, int OtherAtom, double Value, string Message,
    Forces.ForceFailureKind? ForceKind = null);
