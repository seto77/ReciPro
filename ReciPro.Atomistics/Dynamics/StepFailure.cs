namespace ReciPro.Atomistics.Dynamics;

// /// <summary>261216Cl 追加 (M2c): 1 歩の段 (codex2 X2-D §1.2 の 13 段の番号をそのまま値にする)。NVE で動くのは 1・3・6・7・8・9・11・12。
// /// 2・10 (CSVR) は M3 で足した (熱浴が有効なときだけ動く)、4・5 (SCR の圧力と体積) は M4、13 (観測・保存) は M5 で足す</summary> // 261216Cl 変更前 (M4)
/// <summary>261216Cl 追加 (M2c): 1 歩の段 (codex2 X2-D §1.2 の 13 段の番号をそのまま値にする)。NVE で動くのは 1・3・6・7・8・9・11・12。
/// 2・10 (CSVR) は M3 で足した (熱浴が有効なときだけ動く)。4・5 (SCR の圧力と体積) は M4 で足した (圧力浴が有効なときだけ動く)。13 (観測・保存) は M5 で足す</summary>
public enum StepStage
{
    /// <summary>261216Cl 追加 (M2c): 1. 試行を始める (試行用の条件と乱数の準備。確定は段 12。NVE には無い。261216Cl 変更 (I14-D §7): 以前は「条件と乱数の確定」)</summary>
    Begin = 1,
    /// <summary>261216Cl 追加 (M3): 2. 熱浴の前半の半歩 (CSVR。完成状態の速度 vⁿ を α₁ 倍する)</summary>
    FirstThermostat = 2,
    /// <summary>261216Cl 追加 (M2c): 3. 古い力 Fⁿ で半キック</summary>
    FirstHalfKick = 3,
    /// <summary>261216Cl 追加 (M4): 4. 圧力浴の圧力 Pʰ = (2Kʰ + Wⁿ)/(3Vⁿ) (古いセル・古い W)</summary>
    BarostatPressure = 4,
    /// <summary>261216Cl 追加 (M4): 5. 圧力浴の体積の提案 (SCR。系列 2 の正規乱数 1 つ)</summary>
    BarostatVolume = 5,
    /// <summary>261216Cl 追加 (M2c): 6. 位置を進めて折り返し、整数の像を足す。261216Cl 追加 (M4): 圧力浴が有効ならセルを s 倍し、位置を s·r + A·Δt·vʰ、速度を vʰ/s にしてから新しいセルで折り返す</summary>
    Drift = 6,
    /// <summary>261216Cl 追加 (M2c): 7. 近接情報の準備 (要れば作り直し)</summary>
    Neighbors = 7,
    /// <summary>261216Cl 追加 (M2c): 8. 新しい配置の力・U・W</summary>
    Forces = 8,
    /// <summary>261216Cl 追加 (M2c): 9. 新しい力 Fⁿ⁺¹ で半キック</summary>
    SecondHalfKick = 9,
    /// <summary>261216Cl 追加 (M3): 10. 熱浴の後半の半歩 (CSVR。段 9 の速度を α₂ 倍し、K を求め直す)</summary>
    SecondThermostat = 10,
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
    /// <summary>261216Cl 追加 (M3): 熱浴の倍率 α = √(K′/K) が定まらない (K が 0 か非正規数。Value にその K)。
    /// 261216Cl 追加 (I17-D D47): 倍率は計算できても、倍率を掛けた速度から求め直した K が式の K′ と合わない (精度の喪失) ときもこれ (Value に速度からの K)。
    /// K が非有限なら <see cref="NonFiniteState"/></summary>
    ThermostatUndefined,
    /// <summary>261216Cl 追加 (M4): 圧力浴の体積の提案が定まらない (段 5): 係数が 0 (目標温度・τ_p・κ・Δt の組で a・b が 0 に落ちた)、y′ = √V + Δy ≤ 0、倍率 s・体積が 0 に落ちた。
    /// Value にその値。非有限なら <see cref="NonFiniteState"/>。乱数は引き直さない (同じ n からやり直せば同じ失敗になる)</summary>
    BarostatUndefined,
    // /// <summary>261216Cl 追加 (M4): 伸縮したセルを作れない、または作ったセルの体積が提案 V′ = (y + Δy)² と相対 10⁻¹² より大きく違う (悪条件のセルの行列式。codex2 I20-P P71)、3V′ が非有限 (段 6)。Value にセルの体積 (作れなければ倍率)</summary> // 261216Cl 変更前 (I21-D D73)
    /// <summary>261216Cl 追加 (M4): 伸縮したセルを作れない、または作ったセルの体積が提案 V′ = (y + Δy)² と相対 10⁻¹² より大きく違う (悪条件のセルの行列式、Δy/y が −1 に近い。codex2 I20-P P71・I21-P P81)、3V′ が非有限 (段 6)。
    /// Value にセルの体積 (作れなければ倍率)。261216Cl 追加 (I21-D D73): 1/s 倍した速度から求めた Kʰ′ が Kʰ/s² と相対 10⁻¹⁰ より大きく違う (速度の二乗が非正規数に入った) ときも。Value に Kʰ′</summary>
    CellUpdateFailed,
    /// <summary>261216Cl 追加 (M4): 縮んだセルの幅が力場の届く距離に足りない (段 7。Value にその距離 Å)。最小像の条件 (<see cref="Model.RoundingImage"/>) で判定する。
    /// 261216Cl 追加 (I23-D D90・D93): 固定セルでも、折り返しで原子の分率の最大が増えると像の誤差が育って起きうる</summary>
    CellTooSmallForForces,
    /// <summary>261216Cl 追加 (M4): 縮んだセルの幅が、力場の距離には足りるが近接リストの半径 (カットオフ + skin) には足りない (段 7。Value にリストの半径 Å)。
    /// 全対の評価へ退避する道は後の段で (codex2 I20-D D63)。261216Cl 追加 (M4c、I23-D D87・D93): 確定したリストを再使用できる歩では起きない。
    /// リストの保証の半径 (力場の半径以上) の像が作れないときも、作り直しを試みてこれになる。固定セルでも折り返しで起きうる</summary>
    CellTooSmallForNeighborList,
    /// <summary>261216Cl 追加 (M4c、codex2 I22-D D84・I22-P P90): 近接リストを作り直す必要があるが、作った直後の再使用の条件 (丸めの余裕 E_b + E_t + <see cref="Neighbors.VerletList.RebuildMargin"/>·r_list &lt; skin。I23-D D93) が成り立たない (段 7。Value に skin Å)。
    /// skin が極端に小さいときだけ起きる (NVE でも折り返しで分率の最大が増えると起きる)。確定したリストを再使用できる歩では起きない</summary>
    NeighborSkinTooSmall,
    /// <summary>261216Cl 追加 (M5a-1、codex2 I13-P P31・I25-D D104・I25-P P109): 1 歩の原子の移動 A·Δt·‖vʰ‖ が <see cref="EnsembleStepper.MaxDriftA"/> を超えた (段 6。Value に移動 Å、Atom にその原子)。
    /// 力が有限のまま破綻する接近 (原子がすれ違う・反発で弾き飛ばされる) を、折り返しの前に止める。上限を渡さなければ起きない。
    /// 261217Cl 追加 (I26-P P115): Atom は添字の順で最初に上限を超えた原子で、移動が最大の原子とは限らない</summary>
    ExcessiveDrift,
}

/// <summary>261216Cl 追加 (M2c): 確定できなかった 1 歩の記録。完成状態は試行の前 (n) のまま。
/// AttemptedStep は試みた歩の番号 n + 1。原子の添字が無いときは -1。Value は異常を起こした値そのもの (非有限の成分・スカラー・あふれる像の候補・収まらない分率・力場の値。I14-D D28)</summary>
public sealed record StepFailure(long AttemptedStep, StepStage Stage, StepFailureKind Kind, int Atom, int OtherAtom, double Value, string Message,
    Forces.ForceFailureKind? ForceKind = null);
