using System.Diagnostics.CodeAnalysis;
using ReciPro.Atomistics.Forces;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Neighbors;
using ReciPro.Atomistics.Numerics;

namespace ReciPro.Atomistics.Dynamics;

/// <summary>261216Cl 追加 (M2c): 完成状態 n から完成状態 n + 1 までの 1 歩を全部持つ積分器 (codex2 I1-D §3.6・X2-D §1.2 の 13 段)。固定セルの velocity Verlet (NVE) に、
/// M3 で熱浴 (CSVR、段 2・10。<see cref="ThermostatConditions"/> を渡したときだけ) を足した。M4 で圧力浴 (等方の SCR、段 4〜6。<see cref="BarostatConditions"/> を渡したときだけ) を、
/// 同じ順序の中に足した (NVE・NVT・NPT で別の積分ループを作らない)。
///
/// 圧力浴 (M4、codex2 I20-D・I20-P): 段 3 の後の Kʰ と古いセル・古い W から Pʰ (段 4)、系列 <see cref="RandomStreams.Barostat"/> の正規乱数 1 つで体積を提案し (段 5、<see cref="ScrBarostat"/>)、
/// セルを s 倍・位置を s·r + A·Δt·vʰ・速度を vʰ/s にして新しいセルで折り返す (段 6)。近接リストは、作ったときのセルとの差が skin に収まる間は再使用する (M4c。<see cref="VerletList"/> の「セルの変化」。
/// 261216Cl 変更 (I23-D D93)。変更前: 「近接リストはセルが変われば作り直す (伸縮での再使用は M4c)」)。
/// 圧力浴は熱浴の目標温度を使うので、熱浴なしの圧力浴 (NPH) は拒む。力場は CellChangeSupport が Isotropic か General で W が体積の微分と整合するもの、自由度は 3N − 3 (N ≥ 2) に限る。
/// 圧力浴の仕事の累計 <see cref="BarostatWorkEv"/> も段 1 で写して段 12 で確定する。有効エネルギーは E + P₀V − Q_T − Q_P (<see cref="EffectiveEnergyEv"/>)、
/// 条件の変更をまたぐ比較には 1 歩ごとの変化の累計 <see cref="EffectiveEnergyDriftEv"/> を使う。
///
/// 熱浴 (M3): 前後の半歩で速度を α = √(K′/K) 倍する (<see cref="CsvrThermostat"/>)。乱数は系列 <see cref="RandomStreams.Thermostat"/> で、完成状態の側に持つ
/// (試行の開始で写し、段 12 で一緒に確定する。失敗した歩では乱数も巻き戻る)。条件の変更 (<see cref="SetThermostat"/>) も段 1 で試行に写し、段 12 で確定する。
/// 熱浴が加えた K の累計 <see cref="ThermostatWorkEv"/> を引いた有効エネルギー <see cref="EffectiveEnergyEv"/> は、積分の誤差だけで漂う (Bussi 2007)。
///
/// 状態: 完成状態と試行の 2 組 (<see cref="StepState"/>: 配列・セル・歩・U・W・K・T・P) を持つ。セルは段 1 で必ず試行の側へ写す (圧力浴が無効な歩でも。写さないと 2 歩前のセルが確定する。I20-D D60)。試行 (段 1〜11) は完成状態を読むだけで、試行の側に書く。
/// 段 12 は近接リストの Commit と 2 組の参照の入れ替えだけ (配列の確保・通知・検査を含まない。I13-D D17)。数値の異常では試行の側を捨て (近接リストは Discard)、完成状態は n のまま。
/// 位置は折り返した直交座標 r (Å) と整数の像 I を分けて持つ (連続の位置 = r + H·I)。力場には折り返した r だけを渡す (遠い座標で像の誤差を育てない。IForceProvider の契約)。
/// 時刻は足し込まず Step × Δt。
///
/// 契約 (I13-D D16・D19):
/// ・スレッド安全ではなく、再入もしない (1 つの計算スレッドから順に呼ぶ)。力場の評価の中などから TryAdvance・NegateVelocities を呼べば InvalidOperationException (I14-D D30)。
/// ・渡した近接リストは、まだ使っていないもので (<see cref="VerletList.Generation"/> = 0)、この積分器だけが使う (同時に 2 つの積分器へ渡さない。作った後は呼び出し側が Prepare・Commit・Discard・Invalidate を呼ばない)。
/// ・完成状態の配列 (X・Y・Z・ImageX〜Z・Vx〜Vz・Fx〜Fz) の ReadOnlySpan は、**次の TryAdvance・NegateVelocities の呼び出しの始まりまで**有効
///   (段 12 で配列が入れ替わり、失敗する歩でも試行の側として上書きされる)。計算スレッドの中ですぐ読む観測だけに使い、UI・保存・別スレッドへは写して渡す (I14-D D31)。
/// ・自由度 f の既定 3N − 3 は、重心の運動を除いた初速度を前提とする (除いていなければコンストラクタが拒む)。重心を拘束しない系 (Einstein 模型など) は f = 3N を渡す。
///   K は保持する速度の全運動エネルギー、E = K + U。NVE の各歩では重心の運動を除かない。
/// ・圧力 P = (2K + W)/(3V) は、力場の W が体積の微分と整合する (<see cref="VirialKind.ExtensiveEnergyConsistent"/>) ときだけ。参考の W (DiagnosticOnly) は W だけを持ち、P は null。
///   力場は Unavailable のときだけ W = null を返す (ほかの宣言で null、Unavailable で値は力場の誤りで InvalidOperationException。I14-D D32)</summary>
public sealed class EnsembleStepper
{
    /// <summary>261216Cl 追加 (M2c): 重心の運動を除いたとみなす全運動量の無次元残差 ‖Σmᵢvᵢ‖/√(Σmᵢ²‖vᵢ‖²) の上限 (丸めだけなら √N·u ほど)</summary>
    internal const double MomentumResidualLimit = 1e-10;

    /// <summary>261216Cl 追加 (I16-P P47): 熱浴で倍率を掛けた後、速度から求め直した K と式の K′ の相対差の上限。
    /// K が正規数でも速度の二乗が先に非正規数になると K の精度が失われ、倍率が狂う (質量 10¹⁶ u・速度 2×10⁻¹⁶² Å/fs で K の誤差 19 %)。通常は数 u の差</summary>
    internal const double ThermostatRescaleTolerance = 1e-10;

    /// <summary>261216Cl 追加 (M4、codex2 I20-P P71): 伸縮したセルの体積 (行列式) と提案の体積 V′ = (y + Δy)² の相対差の上限。
    /// 悪条件のセルでは H′ = s·H の行列式が s³V から 10⁻⁵ ほどずれ、膨張を求めたのに体積が減る例がある (P71 の反例)。通常のセルでは数 u</summary>
    internal const double CellVolumeTolerance = 1e-12;

    /// <summary>261216Cl 追加 (I21-D D73): 伸縮で 1/s 倍した速度から求めた Kʰ′ と Kʰ/s² の相対差の上限 (熱浴の <see cref="ThermostatRescaleTolerance"/> と同じ値)</summary>
    internal const double RescaleTolerance = 1e-10;

    /// <summary>261217Cl 追加 (I51-D D297・I51-P P249): 算法の版。積分 (速度 Verlet の分割と順)・CSVR・SCR・折り返しの帯・初速度の作り方のどれかを変えたら上げる
    /// (付属 JSON の model.algorithmVersion。乱数の版は <see cref="Numerics.RandomStream.AlgorithmVersion"/>)</summary>
    internal const int AlgorithmVersion = 1;

    /// <summary>261216Cl 追加 (M2c): 1 回の折り返しで格子ベクトルを引き直す回数の上限 (悪条件のセルで遠い座標は 1 回では収まらない。無条件に繰り返すと面の上で往復して終わらない。I13-P P29)</summary>
    internal const int MaxWrapPasses = 4;

    readonly IForceProvider forces; // 261216Cl 追加 (M2c)
    readonly VirialKind virialKind; // 261216Cl 追加 (M2c): 力場の宣言 (W の null と P の有無の検査)
    readonly CellChangeSupport cellChange; // 261216Cl 追加 (M4): 力場がセルの変形を受けるか (圧力浴を後から有効にするときも検査する。I20-D D66)
    readonly double? interactionRange; // 261216Cl 追加 (M4): 力場の届く距離 (Å。縮んだセルの幅の判定)
    readonly VerletList? neighbors; // 261216Cl 追加 (M2c): null なら毎歩すべての対
    readonly double[] massesU, halfKick; // 261216Cl 追加 (M2c): 質量 (u) と半キックの係数 kᵢ = Δt/(2C·mᵢ) (Å/fs per eV/Å)
    readonly double kineticPerTemperature; // 261216Cl 追加 (M2c): f·k_B/2 (T = K / これ)
    StepState current, trial; // 261216Cl 追加 (M2c): 完成状態と試行 (段 12 で入れ替える)
    ThermostatConditions? requestedThermostat; // 261216Cl 追加 (M3): 次の歩から使う熱浴の条件 (段 1 で試行に写し、段 12 で確定)
    BarostatConditions? requestedBarostat; // 261216Cl 追加 (M4): 次の歩から使う圧力浴の条件 (熱浴と同じく段 1 で写し、段 12 で確定)
    bool advancing; // 261216Cl 追加 (I14-D D30): TryAdvance の実行中 (再入すると内側の確定で完成状態と試行が同じ組になる)

    /// <summary>261216Cl 追加 (M2c): 原子数 N</summary>
    public int AtomCount { get; }

    /// <summary>261216Cl 追加 (M2c): 時間刻み Δt (fs)</summary>
    public double TimeStepFs { get; }

    /// <summary>261216Cl 追加 (M2c): 温度の自由度 f (T = 2K/(f·k_B))。既定は 3N − 3 (重心の運動を除いた系)</summary>
    public int DegreesOfFreedom { get; }

    /// <summary>261216Cl 追加 (M5a-1、codex2 I13-P P31・I25-D D104・I25-P P109): 1 歩の原子の移動 A·Δt·‖vʰ‖ (Å。A = ½(s + 1/s)、vʰ は 1/s 倍する前の半歩の速度) の上限。
    /// 超えれば段 6 の <see cref="StepFailureKind.ExcessiveDrift"/> で、試行を確定しない (有限のまま破綻する接近やすれ違いを、折り返しの前の移動で止める)。
    /// 既定の +∞ は検査しない (積分の数値は変わらない)。模型の尺度からの換算 (LJ なら 0.15σ) は実行条件の層が決める。セルの一様な伸縮 (s·r) は含めない。
    /// 261217Cl 追加 (I26-D D113・P115): 守るのは各歩の移動の大きさだけ。力場の停止距離 (LJ の <see cref="Forces.LennardJonesTS.StopDistanceInSigma"/>) は力を評価する配置で判定するので、
    /// 二つを合わせても歩の途中の連続の軌道の最短距離や、時間刻み・初期条件の妥当性は保証しない</summary>
    public double MaxDriftA { get; }

    /// <summary>261216Cl 追加 (M2c): 完成状態の歩の番号 (初期状態が 0)</summary>
    public long Step => current.Step;

    /// <summary>261216Cl 追加 (M2c): 完成状態の物理時刻 (fs) = Step × Δt (足し込まないので丸めが溜まらない)</summary>
    public double TimeFs => current.Step * TimeStepFs;

    /// <summary>261216Cl 追加 (M2c): 完成状態のセル (NVE・NVT では初期のまま。261216Cl 追加 (M4): 圧力浴が有効な歩で伸縮する)</summary>
    public Cell Cell => current.Cell;

    /// <summary>261216Cl 追加 (M2c): 完成状態のポテンシャルエネルギー U (eV)</summary>
    public double PotentialEv => current.PotentialEv;

    /// <summary>261216Cl 追加 (M2c): 完成状態の運動エネルギー K = (C/2)Σmᵢ‖vᵢ‖² (eV)</summary>
    public double KineticEv => current.KineticEv;

    /// <summary>261216Cl 追加 (M2c): 完成状態の全エネルギー E = K + U (eV)</summary>
    public double TotalEnergyEv => current.KineticEv + current.PotentialEv;

    /// <summary>261216Cl 追加 (M2c): 完成状態の温度 T = 2K/(f·k_B) (K)</summary>
    public double TemperatureK => current.TemperatureK;

    /// <summary>261216Cl 追加 (M2c): 完成状態のビリアル W (eV)。力場が返さなければ (<see cref="VirialKind.Unavailable"/>) null</summary>
    public double? VirialEv => current.VirialEv;

    /// <summary>261216Cl 追加 (M2c): 完成状態の圧力 P = (2K + W)/(3V) (eV/Å³)。W が体積の微分と整合する力場のときだけ (ほかは null)</summary>
    public double? PressureEvPerA3 => current.PressureEvPerA3;

    /// <summary>261216Cl 追加 (M3): 完成状態の熱浴の条件 (null は NVE)。直前の歩に使った条件 (歩 0 ではコンストラクタに渡した条件)</summary>
    public ThermostatConditions? Thermostat => current.Thermostat;

    /// <summary>261216Cl 追加 (M3): 次の歩から使う熱浴の条件 (<see cref="SetThermostat"/>)。確定すると <see cref="Thermostat"/> と同じになる</summary>
    public ThermostatConditions? RequestedThermostat => requestedThermostat;

    /// <summary>261216Cl 追加 (M3): 完成状態の熱浴の乱数 (系列 1) の状態 (読み取り専用の値。保存・再現の確認用。I16-D D35)</summary>
    public RandomStreamState ThermostatRandomState => current.ThermostatRandom.State;

    /// <summary>261216Cl 追加 (M3): 熱浴が歩 0 から粒子に加えた運動エネルギーの累計 Q = Σ(Kₐ − Kₙ) + (Kⁿ⁺¹ − K_b) (eV、補償和。K は実際の速度から求めた値)。
    /// 熱浴が無効な歩では増えず、目標温度を変えても 0 に戻さない (区間の差は観測側で。I16-D D39)</summary>
    public double ThermostatWorkEv => current.ThermostatWork.Value;

    // /// <summary>261216Cl 追加 (M3): 有効エネルギー E − <see cref="ThermostatWorkEv"/> (eV)。CSVR の下で保存し、漂いは積分の誤差 (Bussi 2007)。
    // /// 1 歩の変化は熱浴の前後を除いた力学の変化 (K_b + Uⁿ⁺¹) − (Kₐ + Uⁿ) に等しい。M4 の圧力浴の寄与は含まない (NPT の保存の指標に流用しない)</summary>
    //public double EffectiveEnergyEv => TotalEnergyEv - ThermostatWorkEv; // 261216Cl 変更前 (M4)
    /// <summary>261216Cl 追加 (M3): 有効エネルギー H_eff = E + P₀V − <see cref="ThermostatWorkEv"/> − <see cref="BarostatWorkEv"/> (eV)。CSVR と SCR の下で保存し、漂いは積分の誤差 (Bussi 2007・Bernetti &amp; Bussi 2020)。
    /// 261216Cl 変更 (M4): P₀ は完成状態の圧力浴の目標圧力 (圧力浴が無効なら 0)。1 歩の変化は (K_b + Uⁿ⁺¹) − (Kₐ + Uⁿ) + P₀(Vⁿ⁺¹ − Vⁿ) − ΔQ_P に等しい (codex2 I20-P P70)。
    /// 圧力浴を有効・無効にした歩や P₀ を変えた歩では P₀V の分だけ跳ぶ (積分の誤差ではない)。条件をまたぐ比較には <see cref="EffectiveEnergyDriftEv"/> を使う</summary>
    public double EffectiveEnergyEv => TotalEnergyEv + (current.Barostat?.TargetPressureEvPerA3 ?? 0) * current.Cell.VolumeA3 - ThermostatWorkEv - BarostatWorkEv;

    /// <summary>261216Cl 追加 (M4): 完成状態の圧力浴の条件 (null は圧力浴なし)。直前の歩に使った条件 (歩 0 ではコンストラクタに渡した条件)</summary>
    public BarostatConditions? Barostat => current.Barostat;

    /// <summary>261216Cl 追加 (M4): 次の歩から使う圧力浴の条件 (<see cref="SetBarostat"/>・<see cref="SetBaths"/>)</summary>
    public BarostatConditions? RequestedBarostat => requestedBarostat;

    /// <summary>261216Cl 追加 (M4): 完成状態の圧力浴の乱数 (系列 2) の状態 (読み取り専用の値)。圧力浴が無効な歩では進まない</summary>
    public RandomStreamState BarostatRandomState => current.BarostatRandom.State;

    /// <summary>261216Cl 追加 (M4): 圧力浴が歩 0 から系に加えた仕事の累計 Q_P (eV、補償和。<see cref="ScrBarostat.Work"/> の和)。
    /// 熱浴の仕事と同じ符号の約束。圧力浴が無効な歩では増えず、条件を変えても 0 に戻さない</summary>
    public double BarostatWorkEv => current.BarostatWork.Value;

    /// <summary>261216Cl 追加 (M4): 歩 0 から各歩の有効エネルギーの変化 ΔH_eff = (K_b + Uⁿ⁺¹) − (Kₐ + Uⁿ) + P₀(Vⁿ⁺¹ − Vⁿ) − ΔQ_P を足した累計 (eV、補償和)。
    /// P₀ はその歩の条件で両端を測る (条件の変更による P₀V の跳びは数えない。codex2 I20-D D65・I20-P P70)。漂いは積分の誤差だけ。
    /// 条件を変えない区間では <see cref="EffectiveEnergyEv"/> の変化と丸めの範囲で一致する</summary>
    public double EffectiveEnergyDriftEv => current.EffectiveDrift.Value;

    /// <summary>261216Cl 追加 (M4): 完成状態に至った歩の圧力浴の中間量。歩 0 と、圧力浴が無効だった歩では null</summary>
    public BarostatStepInfo? LastBarostatStep => current.LastBarostatStep;

    /// <summary>261216Cl 追加 (M3): 完成状態に至った歩の熱浴の中間量。歩 0 と、熱浴が無効だった歩では null</summary>
    public ThermostatStepInfo? LastThermostatStep => current.LastThermostatStep;

    /// <summary>261216Cl 追加 (M2c): 完成状態で力を計算した対の数 (r &lt; r_c)。診断用 (同じ数でも別の対のことがある。カットオフを横切った回数ではない。I13-D §6.4)</summary>
    public long PairsWithinCutoff => current.PairsWithinCutoff;

    // 261216Cl 追加 (M2c): 完成状態の配列の読み取り専用の参照。**次の TryAdvance・NegateVelocities の呼び出しの始まりまで**有効
    // (段 12 で配列が入れ替わり、試行の側として上書きされる)。計算スレッドの中ですぐ読む観測だけに使い、UI・保存へは写して渡す (codex2 I1-D §3.4)
    /// <summary>261216Cl 追加 (M2c): 折り返した直交座標 x (Å)。連続の位置は r + H·I。
    /// 完成状態の配列の参照で、次の TryAdvance・NegateVelocities の呼び出しの始まりまで有効 (下の配列もすべて同じ。持ち越すなら写す)</summary>
    public ReadOnlySpan<double> X => current.X;
    /// <summary>261216Cl 追加 (M2c): 折り返した直交座標 y (Å)</summary>
    public ReadOnlySpan<double> Y => current.Y;
    /// <summary>261216Cl 追加 (M2c): 折り返した直交座標 z (Å)</summary>
    public ReadOnlySpan<double> Z => current.Z;
    /// <summary>261216Cl 追加 (M2c): 整数の像 (a 軸の番号)</summary>
    public ReadOnlySpan<int> ImageX => current.Ix;
    /// <summary>261216Cl 追加 (M2c): 整数の像 (b 軸の番号)</summary>
    public ReadOnlySpan<int> ImageY => current.Iy;
    /// <summary>261216Cl 追加 (M2c): 整数の像 (c 軸の番号)</summary>
    public ReadOnlySpan<int> ImageZ => current.Iz;
    /// <summary>261216Cl 追加 (M2c): 速度 (Å/fs)</summary>
    public ReadOnlySpan<double> Vx => current.Vx;
    /// <summary>261216Cl 追加 (M2c): 速度 (Å/fs)</summary>
    public ReadOnlySpan<double> Vy => current.Vy;
    /// <summary>261216Cl 追加 (M2c): 速度 (Å/fs)</summary>
    public ReadOnlySpan<double> Vz => current.Vz;
    /// <summary>261216Cl 追加 (M2c): 完成状態の配置で評価した力 (eV/Å)</summary>
    public ReadOnlySpan<double> Fx => current.Fx;
    /// <summary>261216Cl 追加 (M2c): 力 (eV/Å)</summary>
    public ReadOnlySpan<double> Fy => current.Fy;
    /// <summary>261216Cl 追加 (M2c): 力 (eV/Å)</summary>
    public ReadOnlySpan<double> Fz => current.Fz;
    /// <summary>261216Cl 追加 (M2c): 質量 (u)</summary>
    public ReadOnlySpan<double> MassesU => massesU;

    /// <summary>261216Cl 追加 (M2c): 初期状態 (歩 0) を写して持ち (入力の配列は後で変えてよい)、その配置の力 F⁰・U・W を評価する。
    /// positionsA は折り返していなくてよい (<see cref="Wrap"/> で折り返し、その番号を初期の整数の像にする。ただし像を確かに決められる範囲。遠すぎれば力場・近接リストが拒む)。
    /// velocitiesAPerFs はそのまま使う。massesU は原子ごと (正で有限)。timeStepFs は正で有限。neighbors が null なら毎歩すべての対 (<see cref="NeighborView.AllPairs"/>) を渡す。
    /// 渡す近接リストは未使用のもの (型の説明の契約)。degreesOfFreedom の既定 (−1) は 3N − 3 で、1 ≤ f ≤ 3N。f = 3N − 3 なら重心の速度を除いた初速度でなければならない
    /// (全運動量の無次元残差 &gt; <see cref="MomentumResidualLimit"/> は ArgumentException。速度がすべて 0 は受ける)。
    /// 力場が固定結合 (FixedBonds) を要すれば NotSupportedException (M3 以降)。F⁰ の評価の失敗 (重なりなど) は力場・近接リストの例外のまま投げ、近接リストは確定しない。
    /// 力場が非有限の F⁰ を返せば <see cref="ForceEvaluationException"/> (NonFiniteResult。I14-D D27)。使用済みの近接リスト (Generation ≠ 0) は ArgumentException (I14-D D32)。
    /// 261216Cl 追加 (M3): thermostat を渡せば最初の歩から熱浴 (CSVR) を使う (null は NVE。後から <see cref="SetThermostat"/> で変えられる)。
    /// 熱浴の乱数は randomSeed の系列 <see cref="RandomStreams.Thermostat"/> (熱浴を使わない間は消費しない)。
    /// 261216Cl 追加 (M4): barostat を渡せば最初の歩から圧力浴 (等方の SCR) を使う。熱浴が要る (無ければ ArgumentException)、力場がセルの変形を受けない・W が体積の微分と整合しないなら NotSupportedException、
    /// 自由度が 3N − 3 でない (N = 1 を含む) なら ArgumentException。圧力浴の乱数は randomSeed の系列 <see cref="RandomStreams.Barostat"/>。
    /// 261216Cl 追加 (M5a-1): maxDriftA は <see cref="MaxDriftA"/> (正。既定の +∞ は検査しない、NaN・0 以下は ArgumentOutOfRangeException)</summary>
    //public EnsembleStepper(IForceProvider forces, Cell cell, ReadOnlySpan<Vec3d> positionsA, ReadOnlySpan<Vec3d> velocitiesAPerFs, ReadOnlySpan<double> massesU,
    //    double timeStepFs, VerletList? neighbors = null, int degreesOfFreedom = -1) // 261216Cl 変更前 (M3)
    //public EnsembleStepper(IForceProvider forces, Cell cell, ReadOnlySpan<Vec3d> positionsA, ReadOnlySpan<Vec3d> velocitiesAPerFs, ReadOnlySpan<double> massesU,
    //    double timeStepFs, VerletList? neighbors = null, int degreesOfFreedom = -1, ThermostatConditions? thermostat = null, ulong randomSeed = RandomStream.DefaultSeed) // 261216Cl 変更前 (M4)
    //public EnsembleStepper(IForceProvider forces, Cell cell, ReadOnlySpan<Vec3d> positionsA, ReadOnlySpan<Vec3d> velocitiesAPerFs, ReadOnlySpan<double> massesU,
    //    double timeStepFs, VerletList? neighbors = null, int degreesOfFreedom = -1, ThermostatConditions? thermostat = null, ulong randomSeed = RandomStream.DefaultSeed,
    //    BarostatConditions? barostat = null) // 261216Cl 変更前 (M5a-1)
    public EnsembleStepper(IForceProvider forces, Cell cell, ReadOnlySpan<Vec3d> positionsA, ReadOnlySpan<Vec3d> velocitiesAPerFs, ReadOnlySpan<double> massesU,
        double timeStepFs, VerletList? neighbors = null, int degreesOfFreedom = -1, ThermostatConditions? thermostat = null, ulong randomSeed = RandomStream.DefaultSeed,
        BarostatConditions? barostat = null, double maxDriftA = double.PositiveInfinity) // 261216Cl 変更 (M5a-1): maxDriftA を追加
    {
        // 1. 引数・力場の能力
        ArgumentNullException.ThrowIfNull(forces);
        ArgumentNullException.ThrowIfNull(cell);
        var n = positionsA.Length;
        if (n == 0) throw new ArgumentException("At least one atom is required.", nameof(positionsA));
        if (velocitiesAPerFs.Length != n) throw new ArgumentException($"Velocities have {velocitiesAPerFs.Length} atoms, positions {n}.", nameof(velocitiesAPerFs));
        if (massesU.Length != n) throw new ArgumentException($"Masses have {massesU.Length} atoms, positions {n}.", nameof(massesU));
        //if (!(double.IsFinite(timeStepFs) && timeStepFs > 0)) throw new ArgumentOutOfRangeException(nameof(timeStepFs), timeStepFs, "Time step must be positive and finite."); // 261216Cl 変更前 (I17-D D49・P P62)
        // 261216Cl 変更 (I17-D D49・P P62): 熱浴は半歩 Δt/2 を使う (後から有効にもできる) ので、半歩が 0 に丸まる Δt も拒む
        if (!(double.IsFinite(timeStepFs) && 0.5 * timeStepFs > 0)) throw new ArgumentOutOfRangeException(nameof(timeStepFs), timeStepFs, "Time step must be positive and finite, and half of it must be representable.");
        if (!(maxDriftA > 0)) throw new ArgumentOutOfRangeException(nameof(maxDriftA), maxDriftA, "Maximum drift per step must be positive (+infinity disables the check)."); // 261216Cl 追加 (M5a-1)
        var maxDegrees = (int)Math.Min(int.MaxValue, 3L * n);
        if (degreesOfFreedom == -1) degreesOfFreedom = maxDegrees - 3;
        if (degreesOfFreedom < 1 || degreesOfFreedom > maxDegrees)
            throw new ArgumentOutOfRangeException(nameof(degreesOfFreedom), degreesOfFreedom, $"Degrees of freedom must be between 1 and 3N = {maxDegrees} (the default 3N − 3 needs two or more atoms).");
        var capabilities = forces.Capabilities ?? throw new ArgumentException("Force provider has no capabilities.", nameof(forces));
        if (capabilities.Neighbors == NeighborRequirement.FixedBonds) throw new NotSupportedException("Force providers with fixed bonds are not supported yet.");
        // 3V が桁あふれするセルでは P の式が有限の 0 を返しうる (I13-D D22)
        if (!double.IsFinite(3 * cell.VolumeA3)) throw new ArgumentException($"Cell volume {cell.VolumeA3} A^3 is too large.", nameof(cell));
        // 261216Cl 追加 (I14-D D32): 使用済みの近接リストは前の計算の基準 (BuiltAtStep など) を持ち越す
        if (neighbors is { Generation: not 0 }) throw new ArgumentException($"Neighbor list has already been used (generation {neighbors.Generation}); pass a new one.", nameof(neighbors));

        // 2. 配列を確保して写し、位置を折り返す
        (this.forces, this.neighbors, virialKind, AtomCount, TimeStepFs, DegreesOfFreedom) = (forces, neighbors, capabilities.Virial, n, timeStepFs, degreesOfFreedom);
        (cellChange, interactionRange) = (capabilities.CellChange, capabilities.InteractionRangeA); // 261216Cl 追加 (M4)
        ValidateBaths(thermostat, barostat, nameof(barostat)); // 261216Cl 追加 (M4)
        kineticPerTemperature = 0.5 * degreesOfFreedom * PhysicalConstants.BoltzmannEvPerK;
        MaxDriftA = maxDriftA; // 261216Cl 追加 (M5a-1)
        this.massesU = new double[n];
        halfKick = new double[n];
        current = new StepState(n, cell);
        trial = new StepState(n, cell);
        // 261216Cl 追加 (M3): 熱浴の条件と乱数は完成状態の側に持つ (試行は段 1 で写す)
        (current.Thermostat, current.ThermostatRandom, requestedThermostat) = (thermostat, RandomStream.Create(randomSeed, RandomStreams.Thermostat), thermostat);
        (current.Barostat, current.BarostatRandom, requestedBarostat) = (barostat, RandomStream.Create(randomSeed, RandomStreams.Barostat), barostat); // 261216Cl 追加 (M4)
        var (h, inverse, band) = (cell.H, cell.InverseH, WrapBand(cell));
        //double px = 0, py = 0, pz = 0, momentumNorm = 0; // 261216Cl 変更前 (I14-D D29: m² が先に 0・∞ になって重心の検査を誤る)
        var twice = new CompensatedSum();
        for (var i = 0; i < n; i++)
        {
            var m = massesU[i];
            if (!(double.IsFinite(m) && m > 0)) throw new ArgumentOutOfRangeException(nameof(massesU), m, $"Mass of atom {i} must be positive and finite.");
            var k = timeStepFs / (2 * PhysicalConstants.MassVelocityToEv * m);
            if (!(double.IsFinite(k) && k > 0)) throw new ArgumentOutOfRangeException(nameof(massesU), m, $"Mass of atom {i} is too large or too small for the time step {timeStepFs} fs.");
            (this.massesU[i], halfKick[i]) = (m, k);
            var (v, r) = (velocitiesAPerFs[i], positionsA[i]);
            if (!v.IsFinite) throw new ArgumentException($"Velocity of atom {i} is not finite.", nameof(velocitiesAPerFs));
            if (!r.IsFinite) throw new ArgumentException($"Position of atom {i} is not finite.", nameof(positionsA));
            (current.Vx[i], current.Vy[i], current.Vz[i]) = (v.X, v.Y, v.Z);
            //(px, py, pz, momentumNorm) = (px + m * v.X, py + m * v.Y, pz + m * v.Z, momentumNorm + m * m * v.LengthSquared); // 261216Cl 変更前 (I14-D D29)
            twice.Add(m * v.LengthSquared);
            double x = r.X, y = r.Y, z = r.Z;
            int ix = 0, iy = 0, iz = 0;
            //if (!Wrap(h, inverse, band, ref x, ref y, ref z, ref ix, ref iy, ref iz))
            //    throw new ArgumentException($"Position of atom {i} is too far from the cell to be wrapped.", nameof(positionsA)); // 261216Cl 変更前 (I14-D D28: 理由と値を添える)
            if (!Wrap(h, inverse, band, ref x, ref y, ref z, ref ix, ref iy, ref iz, out var wrapValue, out var wrapReason))
                throw new ArgumentException($"Position of atom {i} cannot be wrapped into the cell: {wrapReason} ({wrapValue}).", nameof(positionsA));
            (current.X[i], current.Y[i], current.Z[i], current.Ix[i], current.Iy[i], current.Iz[i]) = (x, y, z, ix, iy, iz);
        }

        // 3. 初期の K・T と、f = 3N − 3 の前提 (重心の運動を除いた初速度)
        var kinetic = 0.5 * PhysicalConstants.MassVelocityToEv * twice.Value; // K = (C/2)Σmᵢ‖vᵢ‖² (段 9 と同じ式・同じ順)
        //if (!(double.IsFinite(kinetic) && double.IsFinite(momentumNorm))) throw new ArgumentException("Initial kinetic energy is not finite.", nameof(velocitiesAPerFs));
        //if (degreesOfFreedom == maxDegrees - 3 && momentumNorm > 0 && Math.Sqrt(px * px + py * py + pz * pz) > MomentumResidualLimit * Math.Sqrt(momentumNorm))
        //    throw new ArgumentException("Initial velocities carry center-of-mass motion, but the degrees of freedom 3N − 3 assume it has been removed (pass 3N to keep it).", nameof(velocitiesAPerFs)); // 261216Cl 変更前 (I14-D D29)
        if (!double.IsFinite(kinetic)) throw new ArgumentException("Initial kinetic energy is not finite.", nameof(velocitiesAPerFs));
        // 261216Cl 変更 (I14-D D29): 重心の検査は f = 3N − 3 のときだけ。運動量の成分 pᵢ = mᵢvᵢ を最大の |p| で割ってから二乗する
        // (m² を先に作ると極端な質量で 0・∞ になって誤判定する)。K が有限なら |mᵢvᵢ| ≤ max(mᵢ, mᵢ‖vᵢ‖²) も有限
        if (degreesOfFreedom == maxDegrees - 3)
        {
            double scale = 0;
            for (var i = 0; i < n; i++)
                scale = Math.Max(scale, this.massesU[i] * Math.Max(Math.Abs(current.Vx[i]), Math.Max(Math.Abs(current.Vy[i]), Math.Abs(current.Vz[i]))));
            // 261216Cl 変更 (I15-D D34): 運動量を先に作ってから割る ((m/scale)·v は m/scale が先に ∞ になり、∞·0 = NaN で検査を素通りした)。
            // 運動量がすべて 0 に落ちて速度が 0 でない原子があれば、検査に要る精度が無いので拒む
            if (scale == 0)
            {
                for (var i = 0; i < n; i++)
                    if (current.Vx[i] != 0 || current.Vy[i] != 0 || current.Vz[i] != 0)
                        throw new ArgumentException($"Momentum of atom {i} underflows to zero, so the center-of-mass motion cannot be checked (pass 3N degrees of freedom to skip the check).", nameof(velocitiesAPerFs));
            }
            else
            {
                double px = 0, py = 0, pz = 0, norm = 0;
                for (var i = 0; i < n; i++)
                {
                    var m = this.massesU[i];
                    double qx = m * current.Vx[i] / scale, qy = m * current.Vy[i] / scale, qz = m * current.Vz[i] / scale;
                    (px, py, pz, norm) = (px + qx, py + qy, pz + qz, norm + qx * qx + qy * qy + qz * qz);
                }
                if (!(Math.Sqrt(px * px + py * py + pz * pz) <= MomentumResidualLimit * Math.Sqrt(norm))) // 確かめられなければ (NaN も) 拒む (I15-P P44)
                    throw new ArgumentException("Initial velocities carry center-of-mass motion, but the degrees of freedom 3N − 3 assume it has been removed (pass 3N to keep it).", nameof(velocitiesAPerFs));
            }
        }

        // 4〜7. 歩 0 の力 (完成状態はまだ無いので、出力は完成状態の配列に直接書く)。派生量の検査を通ってから近接リストを確定する (I13-D D17)
        var owns = false;
        try
        {
            var input = new ForceInput(cell, current.X, current.Y, current.Z);
            var view = neighbors is null ? NeighborView.AllPairs : neighbors.Prepare(input, 0);
            owns = neighbors is not null; // Prepare が例外で終わればここに来ない (自分が始めた試行だけを捨てる)
            var result = forces.Evaluate(input, view, new ForceOutput(current.Fx, current.Fy, current.Fz));
            // 261216Cl 追加 (I14-D D27): 非有限の F⁰ を確定すると、最初の半キックで毎回落ちてやり直せない (毎歩は段 9 の速度の検査が受ける)
            for (var i = 0; i < n; i++)
                if (!(double.IsFinite(current.Fx[i]) && double.IsFinite(current.Fy[i]) && double.IsFinite(current.Fz[i])))
                    throw new ForceEvaluationException(ForceFailureKind.NonFiniteResult, i, -1, FirstNonFinite(current.Fx[i], current.Fy[i], current.Fz[i]), $"Initial force on atom {i} (eV/A) is not finite.");
            //if (!SetScalars(current, result, kinetic, 0, out var problem)) throw new ArgumentException($"Initial state is not valid: {problem}", nameof(positionsA)); // 261216Cl 変更前 (I14-D D28)
            if (!SetScalars(current, result, kinetic, 0, out var problem, out var invalid)) throw new ArgumentException($"Initial state is not valid: {problem} ({invalid}).", nameof(positionsA));
            // 261216Cl 追加 (I21-D D72): 公開する有効エネルギー E + P₀V − Q_T − Q_P そのものの有限性 (E と P₀V が別々に有限でも和はあふれうる)。近接リストを確定する前に
            if (!double.IsFinite(EffectiveEnergyEv)) throw new ArgumentException($"Initial effective energy (E + P0 V) is not finite ({EffectiveEnergyEv} eV).", nameof(barostat));
            if (owns)
            {
                neighbors!.Commit();
                owns = false;
            }
        }
        finally
        {
            if (owns) neighbors!.Discard();
        }
    }

    /// <summary>261216Cl 追加 (M2c): 1 歩進める。成功すれば true で、完成状態が n + 1 になる。
    /// 数値の異常 (力場の <see cref="ForceEvaluationException"/>・非有限・像のあふれ・熱浴の倍率が定まらない) は false と failure を返し、完成状態・近接リスト・Step は n のまま (もう一度呼べば同じ n からやり直す)。
    /// 261216Cl 追加 (M3): 熱浴の乱数・仕事も n のまま (試行の側で引いた分は捨てる)。<see cref="SetThermostat"/> で要求した条件は確定せず要求のまま残る。
    /// それ以外の例外 (近接リストの幅の ArgumentException・対の数の上限の InvalidOperationException・力場の能力と結果の食い違い・手順の誤りなど) は、
    /// この試行で準備した近接リストを Discard してから投げ直す (完成状態は n のまま。I13-D D20: 実装の誤りを数値の異常に見せない)。
    /// 261216Cl 追加 (M4、I21-D D78): 圧力浴が有効なら、失敗した歩はセル・圧力浴の乱数 (系列 2、予備の正規乱数も)・圧力浴の仕事 Q_P・有効エネルギーの漂いの累計・確定した圧力浴の条件も n のまま
    /// (<see cref="SetBarostat"/>・<see cref="SetBaths"/> で要求した条件は要求のまま残る)。縮んだセルが力場・近接リストの幅に足りないことは段 7 の数値の失敗
    /// (<see cref="StepFailureKind.CellTooSmallForForces"/>・<see cref="StepFailureKind.CellTooSmallForNeighborList"/>) で、近接リストの引数・容量の例外とは分ける。
    /// 261216Cl 変更 (M4c、I23-D D93): 作り直した直後の skin の余裕の不足も段 7 の数値の失敗 (<see cref="StepFailureKind.NeighborSkinTooSmall"/>。I21-D D74・I21-P P82)。
    /// 幅の不足は圧力浴が無くても起きうる (折り返しで原子の分率の最大が増えると像の誤差が育つ。I23-D D90)。
    /// (変更前: 「作り直した直後の skin の余裕の不足は、まだ近接リストの ArgumentException のまま投げ直す。M4c で数値の失敗にする」)</summary>
    public bool TryAdvance([NotNullWhen(false)] out StepFailure? failure)
    {
        // 261216Cl 追加 (I14-D D30): 再入を拒む (力場の評価の中から呼ぶと、内側の確定で完成状態と試行が同じ組になり、次の失敗で完成状態が壊れる)
        if (advancing) throw new InvalidOperationException("TryAdvance was called while a step is in progress (re-entry is not supported).");
        advancing = true;
        try
        {
            return Advance(out failure);
        }
        finally
        {
            advancing = false;
        }
    }

    /// <summary>261216Cl 追加 (I14-D D30): <see cref="TryAdvance"/> の本体 (以前は TryAdvance に直接書いていた。再入の検査を外側に置くため分けた)</summary>
    bool Advance([NotNullWhen(false)] out StepFailure? failure)
    {
        // 1. 試行を始める: 条件と乱数・熱浴の累計を試行の側へ写す (確定は段 12。失敗すれば写しごと捨てるので、要求の条件は残り、乱数は n の時点に戻る)
        var attempted = checked(current.Step + 1);
        var n = AtomCount;
        var cell = current.Cell; // 261216Cl 変更 (M4): 完成状態 n のセル (段 3〜5 が使う。段 6 以降は next.Cell)
        //var (h, inverse, band) = (cell.H, cell.InverseH, WrapBand(cell)); // 261216Cl 変更前 (M4: 段 6 で新しいセルから取る)
        var dt = TimeStepFs;
        var next = trial;
        ReadOnlySpan<double> k = halfKick;
        ReadOnlySpan<double> cx = current.X, cy = current.Y, cz = current.Z, cvx = current.Vx, cvy = current.Vy, cvz = current.Vz, cfx = current.Fx, cfy = current.Fy, cfz = current.Fz;
        ReadOnlySpan<int> cix = current.Ix, ciy = current.Iy, ciz = current.Iz;
        Span<double> tx = next.X, ty = next.Y, tz = next.Z, tvx = next.Vx, tvy = next.Vy, tvz = next.Vz;
        Span<int> tix = next.Ix, tiy = next.Iy, tiz = next.Iz;
        var thermostat = requestedThermostat; // 261216Cl 追加 (M3)
        // NVE の歩でも乱数と累計を写す (写さないと試行の側に残る 2 歩前の値が確定する)。補償和は内部の補償項ごと値で写す (I16-D D37)
        (next.Thermostat, next.ThermostatRandom, next.ThermostatWork) = (thermostat, current.ThermostatRandom, current.ThermostatWork);
        // 261216Cl 追加 (M4): セル・圧力浴の条件と乱数・仕事・有効エネルギーの累計も写す。セルは圧力浴が無効な歩でも必ず写す
        // (試行の側には 2 歩前のセルが残っている。写さないと NPT → NVT や失敗した NPT の歩の後で古いセルが確定する。I20-D D60)
        var barostat = requestedBarostat;
        (next.Cell, next.Barostat, next.BarostatRandom, next.BarostatWork, next.EffectiveDrift) = (cell, barostat, current.BarostatRandom, current.BarostatWork, current.EffectiveDrift);

        // 2. 熱浴の前半 (261216Cl 追加、M3): Kₙ (前の完成状態の K) から K′ を引き、α₁ = √K′/√Kₙ (K′/Kₙ のあふれを避けて平方根どうしで割る)。熱浴が無効なら α₁ = 1 (1 との積は正確なので NVE の結果は変わらない)
        var kineticN = current.KineticEv;
        double alpha1 = 1, alpha2 = 1, decay = 0, oneMinusDecay = 0, targetKinetic = 0, scaledFirst = 0;
        if (thermostat is not null)
        {
            (decay, oneMinusDecay) = CsvrThermostat.Decay(0.5 * dt, thermostat.TimeConstantFs);
            targetKinetic = kineticPerTemperature * thermostat.TargetTemperatureK; // K̄ = f·k_B·T₀/2
            if (!(double.IsNormal(kineticN) && kineticN > 0))
                return Fail(out failure, attempted, StepStage.FirstThermostat, StepFailureKind.ThermostatUndefined, -1, kineticN, $"Kinetic energy {kineticN} eV is zero or subnormal, so the thermostat cannot rescale the velocities.");
            var (r, s) = CsvrThermostat.Draw(ref next.ThermostatRandom, DegreesOfFreedom);
            scaledFirst = CsvrThermostat.ScaledKinetic(kineticN, targetKinetic, DegreesOfFreedom, decay, oneMinusDecay, r, s);
            alpha1 = Math.Sqrt(scaledFirst) / Math.Sqrt(kineticN);
            if (!double.IsFinite(alpha1))
                return Fail(out failure, attempted, StepStage.FirstThermostat, StepFailureKind.NonFiniteState, -1, alpha1, "Thermostat scaling factor became non-finite.");
        }
        var twiceAfterFirst = new CompensatedSum(); // 261216Cl 追加 (M3): Kₐ (α₁ 倍した速度の K)
        ReadOnlySpan<double> mass = massesU;

        // 261216Cl 変更前 (M4: 段 3 と段 6 の融合を解いた。段 6 の倍率 s は段 3 の後の Kʰ で決まるため。I17-D D54・I20-D D64。NVE・NVT の数値は同じ: s = A = 1 との積は正確)
        //// 3. 古い力で半キック vʰ = vⁿ + kᵢ·Fⁿ、6. 位置を進めて r = rⁿ + Δt·vʰ、折り返して像を足す (完成状態は読むだけ。像は全原子に書く: 試行の側には 2 歩前の値が残っている。I13-D D18)
        //for (var i = 0; i < n; i++)
        //{
        //    //double vx = cvx[i] + k[i] * cfx[i], vy = cvy[i] + k[i] * cfy[i], vz = cvz[i] + k[i] * cfz[i]; // 261216Cl 変更前 (M3)
        //    double ax = alpha1 * cvx[i], ay = alpha1 * cvy[i], az = alpha1 * cvz[i]; // 261216Cl 追加 (M3): 段 2 の後の速度
        //    if (thermostat is not null) twiceAfterFirst.Add(mass[i] * (ax * ax + ay * ay + az * az));
        //    double vx = ax + k[i] * cfx[i], vy = ay + k[i] * cfy[i], vz = az + k[i] * cfz[i];
        //    if (!(double.IsFinite(vx) && double.IsFinite(vy) && double.IsFinite(vz)))
        //        return Fail(out failure, attempted, StepStage.FirstHalfKick, StepFailureKind.NonFiniteState, i, FirstNonFinite(vx, vy, vz), $"Velocity of atom {i} (A/fs) became non-finite in the first half kick.");
        //    (tvx[i], tvy[i], tvz[i]) = (vx, vy, vz);
        //    double x = cx[i] + dt * vx, y = cy[i] + dt * vy, z = cz[i] + dt * vz;
        //    int ix = cix[i], iy = ciy[i], iz = ciz[i];
        //    if (!(double.IsFinite(x) && double.IsFinite(y) && double.IsFinite(z)))
        //        return Fail(out failure, attempted, StepStage.Drift, StepFailureKind.NonFiniteState, i, FirstNonFinite(x, y, z), $"Position of atom {i} (A) became non-finite.");
        //    //if (!Wrap(h, inverse, band, ref x, ref y, ref z, ref ix, ref iy, ref iz))
        //    //    return Fail(out failure, attempted, StepStage.Drift, StepFailureKind.WrapFailed, i, x, $"Position of atom {i} could not be wrapped into the cell (image overflow or no convergence)."); // 261216Cl 変更前 (I14-D D28: Value が x だった)
        //    if (!Wrap(h, inverse, band, ref x, ref y, ref z, ref ix, ref iy, ref iz, out var wrapValue, out var wrapReason))
        //        return Fail(out failure, attempted, StepStage.Drift, StepFailureKind.WrapFailed, i, wrapValue, $"Position of atom {i} could not be wrapped into the cell: {wrapReason}.");
        //    (tx[i], ty[i], tz[i], tix[i], tiy[i], tiz[i]) = (x, y, z, ix, iy, iz);
        //}
        // 3. 古い力で半キック vʰ = α₁vⁿ + kᵢ·Fⁿ (試行の側に書く。完成状態は読むだけ)。261216Cl 追加 (M4): 圧力浴が有効なら Kʰ も (0 も受ける。I20-P P69)
        var twiceHalf = new CompensatedSum(); // 261216Cl 追加 (M4): Kʰ
        for (var i = 0; i < n; i++)
        {
            double ax = alpha1 * cvx[i], ay = alpha1 * cvy[i], az = alpha1 * cvz[i]; // 段 2 の後の速度
            if (thermostat is not null) twiceAfterFirst.Add(mass[i] * (ax * ax + ay * ay + az * az));
            double vx = ax + k[i] * cfx[i], vy = ay + k[i] * cfy[i], vz = az + k[i] * cfz[i];
            if (!(double.IsFinite(vx) && double.IsFinite(vy) && double.IsFinite(vz)))
                return Fail(out failure, attempted, StepStage.FirstHalfKick, StepFailureKind.NonFiniteState, i, FirstNonFinite(vx, vy, vz), $"Velocity of atom {i} (A/fs) became non-finite in the first half kick.");
            (tvx[i], tvy[i], tvz[i]) = (vx, vy, vz);
            if (barostat is not null) twiceHalf.Add(mass[i] * (vx * vx + vy * vy + vz * vz));
        }
        // 261216Cl 追加 (M3): 熱浴の前半が加えた K (Kₐ − Kₙ) を累計へ
        var kineticA = thermostat is null ? kineticN : 0.5 * PhysicalConstants.MassVelocityToEv * twiceAfterFirst.Value;
        if (thermostat is not null)
        {
            if (!double.IsFinite(kineticA)) // 261216Cl 追加 (I17-D D47・P P57): 速度が有限でも二乗の和はあふれうる。非有限は「定まらない」と分ける
                return Fail(out failure, attempted, StepStage.FirstThermostat, StepFailureKind.NonFiniteState, -1, kineticA, "Kinetic energy (eV) after the thermostat became non-finite.");
            if (!Rescaled(scaledFirst, kineticA)) // 261216Cl 追加 (I16-P P47・P49)
                return Fail(out failure, attempted, StepStage.FirstThermostat, StepFailureKind.ThermostatUndefined, -1, kineticA, $"Kinetic energy after the thermostat is {kineticA} eV from the velocities, but {scaledFirst} eV was intended.");
            next.ThermostatWork.Add(kineticA - kineticN);
        }

        // 4・5. 圧力浴 (261216Cl 追加、M4、codex2 I20-P P69・I20-D D64): 古いセル・古い W と Kʰ から Pʰ、系列 2 の正規乱数 1 つで体積を提案する (失敗しても引き直さない)。
        // 圧力浴が無効なら s = A = 1 で、段 6 は M3 と同じ数値になる
        var newCell = cell;
        double scale = 1, driftFactor = 1, theta = 0, coefficientA = 0, kineticHalf = 0, pressureHalf = 0, drive = 0, noise = 0;
        var proposal = default(CellScaleProposal);
        if (barostat is not null)
        {
            kineticHalf = 0.5 * PhysicalConstants.MassVelocityToEv * twiceHalf.Value;
            if (!double.IsFinite(kineticHalf))
                return Fail(out failure, attempted, StepStage.FirstHalfKick, StepFailureKind.NonFiniteState, -1, kineticHalf, "Kinetic energy (eV) after the first half kick became non-finite.");
            var volume = cell.VolumeA3;
            pressureHalf = (2 * kineticHalf + current.VirialEv!.Value) / (3 * volume); // W は圧力浴の能力の検査で必ずある
            if (!double.IsFinite(pressureHalf))
                return Fail(out failure, attempted, StepStage.BarostatPressure, StepFailureKind.NonFiniteState, -1, pressureHalf, "Barostat pressure (eV/A^3) is not finite.");
            theta = PhysicalConstants.BoltzmannEvPerK * thermostat!.TargetTemperatureK; // 圧力浴は熱浴の目標温度を使う (熱浴なしは ValidateBaths が拒む)
            (coefficientA, var coefficientB) = ScrBarostat.Coefficients(theta, dt, barostat.TimeConstantFs, barostat.CompressibilityA3PerEv);
            var sqrtVolume = Math.Sqrt(volume);
            drive = ScrBarostat.Drive(sqrtVolume, volume, pressureHalf, barostat.TargetPressureEvPerA3, theta);
            noise = next.BarostatRandom.NextNormal();
            var status = ScrBarostat.Propose(sqrtVolume, theta, coefficientA, coefficientB, drive, noise, out proposal, out var invalid);
            if (status != ProposalStatus.Valid)
                return Fail(out failure, attempted, StepStage.BarostatVolume, status == ProposalStatus.NonFinite ? StepFailureKind.NonFiniteState : StepFailureKind.BarostatUndefined, -1, invalid,
                    $"Barostat could not propose a volume (value {invalid}; sqrt(V) {sqrtVolume} A^1.5, drive {drive}, noise {noise}).");

            // 6 (前半). 伸縮したセル。作ったセルの体積 (行列式) と提案 V′ が合わなければ、行列式が SCR の体積の更新に使える精度でない (I20-P P71)
            try
            {
                newCell = cell.ScaleIsotropically(proposal.Scale);
            }
            catch (ArgumentException e) // Cell.Create の拒否だけ (倍率は Propose で正の有限と確かめた)
            {
                return Fail(out failure, attempted, StepStage.Drift, StepFailureKind.CellUpdateFailed, -1, proposal.Scale, $"Cell scaled by {proposal.Scale} is not valid: {e.Message}");
            }
            var volumeAfter = newCell.VolumeA3;
            if (!(Math.Abs(volumeAfter - proposal.VolumeA3) <= CellVolumeTolerance * Math.Max(volumeAfter, proposal.VolumeA3) && double.IsFinite(3 * volumeAfter)))
                return Fail(out failure, attempted, StepStage.Drift, StepFailureKind.CellUpdateFailed, -1, volumeAfter,
                    $"Scaled cell has volume {volumeAfter} A^3 but {proposal.VolumeA3} A^3 was proposed (the determinant is not accurate enough for this cell), or three times it is not finite.");
            (scale, driftFactor) = (proposal.Scale, proposal.DriftFactor);
            next.Cell = newCell;
        }

        // 6. 位置を進めて r = s·rⁿ + A·Δt·vʰ、新しいセルで折り返して像を足す (像は全原子に書く: 試行の側には 2 歩前の値が残っている。I13-D D18)。
        // 261216Cl 変更 (M4): 圧力浴が有効なら、位置は 1/s 倍する前の vʰ で進め、その後で速度を vʰ/s にし、Kʰ′ を速度から求め直す (I20-P P69)。
        // H′ = s·H なので整数の像はそのまま引き継げる (連続の位置 R′ = s·R + A·Δt·vʰ)
        var (h, inverse, band) = (newCell.H, newCell.InverseH, WrapBand(newCell));
        var driftStep = driftFactor * dt; // A = 1 なら Δt そのもの
        var twiceHalfAfter = new CompensatedSum(); // 261216Cl 追加 (M4): Kʰ′
        var maxDrift = MaxDriftA; // 261216Cl 追加 (M5a-1)
        for (var i = 0; i < n; i++)
        {
            double vx = tvx[i], vy = tvy[i], vz = tvz[i];
            // 261216Cl 追加 (M5a-1、P31): 折り返しの前の移動 A·Δt·vʰ の長さで止める (+∞ なら計算もしない)。成分の積が桁あふれした +∞ は上限を超える側、NaN は下の非有限の検査へ
            if (maxDrift < double.PositiveInfinity)
            {
                double mx = driftStep * vx, my = driftStep * vy, mz = driftStep * vz;
                // 261217Cl 変更 (I26 D111・P113): 二乗和がアンダーフロー・オーバーフローする尺度では Hypot で長さを求める
                // (10⁻¹⁷⁰ Å の移動の二乗が 0 になり、上限 5×10⁻¹⁷¹ Å を超えた歩が確定していた)。普通の尺度は従来の式のまま
                double d2 = mx * mx + my * my + mz * mz;
                var move = d2 >= 1e-280 && d2 < double.PositiveInfinity ? Math.Sqrt(d2) : double.Hypot(double.Hypot(mx, my), mz);
                if (move > maxDrift)
                    return Fail(out failure, attempted, StepStage.Drift, StepFailureKind.ExcessiveDrift, i, move,
                        $"Atom {i} would move {move} A in one step (limit {maxDrift} A); the time step is too large for this state or atoms are approaching too fast.");
            }
            double x = scale * cx[i] + driftStep * vx, y = scale * cy[i] + driftStep * vy, z = scale * cz[i] + driftStep * vz;
            int ix = cix[i], iy = ciy[i], iz = ciz[i];
            if (!(double.IsFinite(x) && double.IsFinite(y) && double.IsFinite(z)))
                return Fail(out failure, attempted, StepStage.Drift, StepFailureKind.NonFiniteState, i, FirstNonFinite(x, y, z), $"Position of atom {i} (A) became non-finite.");
            if (!Wrap(h, inverse, band, ref x, ref y, ref z, ref ix, ref iy, ref iz, out var wrapValue, out var wrapReason))
                return Fail(out failure, attempted, StepStage.Drift, StepFailureKind.WrapFailed, i, wrapValue, $"Position of atom {i} could not be wrapped into the cell: {wrapReason}.");
            (tx[i], ty[i], tz[i], tix[i], tiy[i], tiz[i]) = (x, y, z, ix, iy, iz);
            if (barostat is not null)
            {
                (vx, vy, vz) = (vx / scale, vy / scale, vz / scale);
                if (!(double.IsFinite(vx) && double.IsFinite(vy) && double.IsFinite(vz)))
                    return Fail(out failure, attempted, StepStage.Drift, StepFailureKind.NonFiniteState, i, FirstNonFinite(vx, vy, vz), $"Velocity of atom {i} (A/fs) became non-finite when the cell was scaled.");
                (tvx[i], tvy[i], tvz[i]) = (vx, vy, vz);
                twiceHalfAfter.Add(mass[i] * (vx * vx + vy * vy + vz * vz));
            }
        }
        var kineticHalfAfter = 0.5 * PhysicalConstants.MassVelocityToEv * twiceHalfAfter.Value;
        if (barostat is not null)
        {
            if (!double.IsFinite(kineticHalfAfter))
                return Fail(out failure, attempted, StepStage.Drift, StepFailureKind.NonFiniteState, -1, kineticHalfAfter, "Kinetic energy (eV) after the cell scaling became non-finite.");
            // 261216Cl 追加 (I21-D D73): 1/s 倍した速度から求めた Kʰ′ が Kʰ/s² と合うか (速度の二乗が非正規数に入ると K が正規数でも精度を失う。M3 の Rescaled と同じ理由)。
            // Kʰ = Kʰ′ = 0 は許す (半キックで速度が 0 になりうる)
            var kineticHalfExpected = kineticHalf / scale / scale;
            if (!double.IsFinite(kineticHalfExpected)) // 261216Cl 追加 (I22-P P86): +∞ の期待値は下の相対差の比較を通ってしまう
                return Fail(out failure, attempted, StepStage.Drift, StepFailureKind.NonFiniteState, -1, kineticHalfExpected, $"Kinetic energy K/s^2 (eV) after the cell scaling with s = {scale} is not finite.");
            //if (!(Math.Abs(kineticHalfAfter - kineticHalfExpected) <= RescaleTolerance * Math.Max(kineticHalfAfter, kineticHalfExpected))) // 261216Cl 変更前 (I22-D D80)
            // 261216Cl 変更 (I22-D D80): Kʰ が正なら期待値も正 (両方 0 に落ちて比較を通る端を閉じる)
            if (!(Math.Abs(kineticHalfAfter - kineticHalfExpected) <= RescaleTolerance * Math.Max(kineticHalfAfter, kineticHalfExpected)) || kineticHalf > 0 && !(kineticHalfExpected > 0))
                return Fail(out failure, attempted, StepStage.Drift, StepFailureKind.CellUpdateFailed, -1, kineticHalfAfter,
                    $"Kinetic energy after the cell scaling is {kineticHalfAfter} eV from the velocities, but {kineticHalfExpected} eV (K/s^2 with s = {scale}) was intended.");
            //// 7 (前半). 縮んだセルの幅: 力場・近接リストの ArgumentException (ほかの誤りと区別できない) になる前に数値の失敗として報告する (I20-D D63)。 // 261216Cl 変更前 (M4c: 圧力浴の外へ移し、近接リストは TryPrepare へ)
            //// 折り返した原子の分率の計算値は [−band, 1 + band] にある (Wrap と力場は同じ B·r の式) ので、上限 1 + band で判定してよい (Fits は単調)。
            //// 261216Cl 追加 (I21-D D75): 上限で通らなければ、実際の分率の最大 (力場と同じ式・同じ順) で判定し直す (上限は十分条件で、元のセルで通っていた計算を倍率 1 で止めうる)
            //var atomFractionalMax = 1 + band;
            //if (!((interactionRange is not { } r0 || RoundingImage.Fits(newCell, r0, atomFractionalMax)) && (neighbors is null || RoundingImage.Fits(newCell, neighbors.ListRadiusA, atomFractionalMax))))
            //{
            //    atomFractionalMax = 0;
            //    for (var i = 0; i < n; i++)
            //    {
            //        var f = inverse * new Vec3d(tx[i], ty[i], tz[i]);
            //        atomFractionalMax = Math.Max(atomFractionalMax, Math.Max(Math.Abs(f.X), Math.Max(Math.Abs(f.Y), Math.Abs(f.Z))));
            //    }
            //}
            //if (interactionRange is { } range && !RoundingImage.Fits(newCell, range, atomFractionalMax))
            //    return Fail(out failure, attempted, StepStage.Neighbors, StepFailureKind.CellTooSmallForForces, -1, range,
            //        $"Scaled cell (smallest plane spacing at least {newCell.SafeMinHeightA} A) is too small for the force range {range} A.");
            //if (neighbors is not null && !RoundingImage.Fits(newCell, neighbors.ListRadiusA, atomFractionalMax))
            //    return Fail(out failure, attempted, StepStage.Neighbors, StepFailureKind.CellTooSmallForNeighborList, -1, neighbors.ListRadiusA,
            //        $"Scaled cell (smallest plane spacing at least {newCell.SafeMinHeightA} A) is too small for the neighbor list radius {neighbors.ListRadiusA} A (cutoff plus skin).");
        }

        // 7 (前半). 261216Cl 変更 (M4c、codex2 I22-D D84・I22-P P90): 力場の幅を、力場の ArgumentException (ほかの誤りと区別できない) になる前に数値の失敗として報告する (I20-D D63)。
        // 圧力浴の有無によらない (折り返しで分率の最大は NVE でも増える)。折り返した原子の分率の計算値は [−band, 1 + band] にある (Wrap と力場は同じ B·r の式) ので
        // 上限 1 + band で判定し (Fits は単調)、通らなければ実際の分率の最大 (力場と同じ式・同じ順) で判定し直す (I21-D D75)。
        // 近接リストは、再使用できるか → 作り直しの幅 → 作った直後の skin の余裕の順に TryPrepare が判定する (再使用できれば作り直せなくてよい)
        if (interactionRange is { } range && !RoundingImage.Fits(newCell, range, 1 + band))
        {
            var atomFractionalMax = 0.0;
            for (var i = 0; i < n; i++)
            {
                var f = inverse * new Vec3d(tx[i], ty[i], tz[i]);
                atomFractionalMax = Math.Max(atomFractionalMax, Math.Max(Math.Abs(f.X), Math.Max(Math.Abs(f.Y), Math.Abs(f.Z))));
            }
            if (!RoundingImage.Fits(newCell, range, atomFractionalMax))
                return Fail(out failure, attempted, StepStage.Neighbors, StepFailureKind.CellTooSmallForForces, -1, range,
                    $"Cell (smallest plane spacing at least {newCell.SafeMinHeightA} A) is too small for the force range {range} A at these positions.");
        }

        var stage = StepStage.Neighbors;
        var owns = false; // この試行で近接リストの Prepare に成功したか (I13-D D16: 自分が始めた試行だけを Discard する)
        try
        {
            // 7. 近接情報 (要れば候補の側に作り直す)、8. 新しい配置の力・U・W (試行の側に書く。完成状態の Fⁿ は出力先にしない)
            //var input = new ForceInput(cell, next.X, next.Y, next.Z); // 261216Cl 変更前 (M4)
            var input = new ForceInput(next.Cell, next.X, next.Y, next.Z); // 261216Cl 変更 (M4): 新しいセル (I20-D D60)
            //var view = neighbors is null ? NeighborView.AllPairs : neighbors.Prepare(input, attempted); // 261216Cl 変更前 (M4c)
            //owns = neighbors is not null; // Prepare が例外で終わればここに来ない
            // 261216Cl 変更 (M4c、I22-D D84・I22-P P90): 作り直せない数値の理由は段 7 の失敗 (試行は始まっていないので Discard しない)
            var listProblem = ListBuildProblem.None;
            var view = neighbors is null ? NeighborView.AllPairs : neighbors.TryPrepare(input, attempted, out listProblem);
            if (neighbors is not null)
            {
                if (listProblem == ListBuildProblem.CellTooSmall)
                    return Fail(out failure, attempted, stage, StepFailureKind.CellTooSmallForNeighborList, -1, neighbors.ListRadiusA,
                        $"Cell (smallest plane spacing at least {newCell.SafeMinHeightA} A) is too small for the neighbor list radius {neighbors.ListRadiusA} A (cutoff plus skin) at these positions.");
                if (listProblem == ListBuildProblem.SkinTooSmall)
                    return Fail(out failure, attempted, stage, StepFailureKind.NeighborSkinTooSmall, -1, neighbors.SkinA,
                        $"Neighbor list skin {neighbors.SkinA} A is too small for the rounding margins of this cell and these positions, and the list must be rebuilt.");
                owns = true; // TryPrepare が例外で終わればここに来ない
            }
            stage = StepStage.Forces;
            var result = forces.Evaluate(input, view, new ForceOutput(next.Fx, next.Fy, next.Fz));

            // 8 (後半). 圧力浴 (261216Cl 追加、M4): 新しいセル・新しい W′ と Kʰ′ から Pʰ′・g′ と、この歩の仕事 ΔQ_P (I20-P P70)。
            // W′ は段 11 より前に使うので、宣言との食い違いをここで確かめる (I20-D D64)
            double pressureHalfAfter = 0, driveAfter = 0, barostatWork = 0;
            if (barostat is not null)
            {
                if (result.VirialEv is not { } virialAfter) throw new InvalidOperationException($"Force provider declares virial {virialKind} but returned none.");
                var volumeAfter = newCell.VolumeA3;
                pressureHalfAfter = (2 * kineticHalfAfter + virialAfter) / (3 * volumeAfter);
                driveAfter = ScrBarostat.Drive(Math.Sqrt(volumeAfter), volumeAfter, pressureHalfAfter, barostat.TargetPressureEvPerA3, theta);
                barostatWork = ScrBarostat.Work(proposal.SqrtVolumeChange, drive, driveAfter, coefficientA, theta, proposal.LogVolumeChange);
                var (bad, what) = !double.IsFinite(virialAfter) ? (virialAfter, "virial (eV)") : !double.IsFinite(pressureHalfAfter) ? (pressureHalfAfter, "barostat pressure (eV/A^3)")
                    : !double.IsFinite(driveAfter) ? (driveAfter, "barostat drive") : !double.IsFinite(barostatWork) ? (barostatWork, "barostat work (eV)") : (0.0, "");
                if (what.Length != 0) return Fail(out failure, attempted, stage, StepFailureKind.NonFiniteState, -1, bad, $"The {what} after the cell scaling is not finite.");
                next.BarostatWork.Add(barostatWork);
            }

            // 9. 新しい力で半キック vⁿ⁺¹ = vʰ + kᵢ·Fⁿ⁺¹。運動エネルギーも同じループで
            stage = StepStage.SecondHalfKick;
            //ReadOnlySpan<double> tfx = next.Fx, tfy = next.Fy, tfz = next.Fz, m = massesU; // 261216Cl 変更前 (M3: 質量は段 3 の前に mass として取った)
            ReadOnlySpan<double> tfx = next.Fx, tfy = next.Fy, tfz = next.Fz;
            var twice = new CompensatedSum();
            for (var i = 0; i < n; i++)
            {
                double vx = tvx[i] + k[i] * tfx[i], vy = tvy[i] + k[i] * tfy[i], vz = tvz[i] + k[i] * tfz[i];
                if (!(double.IsFinite(vx) && double.IsFinite(vy) && double.IsFinite(vz)))
                    return Fail(out failure, attempted, stage, StepFailureKind.NonFiniteState, i, FirstNonFinite(vx, vy, vz), $"Velocity of atom {i} (A/fs) became non-finite in the second half kick.");
                (tvx[i], tvy[i], tvz[i]) = (vx, vy, vz);
                twice.Add(mass[i] * (vx * vx + vy * vy + vz * vz));
            }
            var kinetic = 0.5 * PhysicalConstants.MassVelocityToEv * twice.Value; // 261216Cl 追加 (M3): K_b (熱浴が無効なら Kⁿ⁺¹)
            var kineticB = kinetic;

            // 10. 熱浴の後半 (261216Cl 追加、M3): K_b から K′ を引き、速度を α₂ 倍して Kⁿ⁺¹ を速度から求め直す (K と速度を一致させる)。加えた K を累計へ
            if (thermostat is not null)
            {
                if (!double.IsFinite(kineticB)) // 261216Cl 追加 (I17-D D47・P P57): 段 9 の速度が有限でも K_b はあふれうる (段 9 の異常として報告する)
                    return Fail(out failure, attempted, stage, StepFailureKind.NonFiniteState, -1, kineticB, "Kinetic energy (eV) became non-finite in the second half kick.");
                stage = StepStage.SecondThermostat;
                if (!(double.IsNormal(kineticB) && kineticB > 0))
                    return Fail(out failure, attempted, stage, StepFailureKind.ThermostatUndefined, -1, kineticB, $"Kinetic energy {kineticB} eV is zero or subnormal, so the thermostat cannot rescale the velocities.");
                var (r, s) = CsvrThermostat.Draw(ref next.ThermostatRandom, DegreesOfFreedom);
                var scaledSecond = CsvrThermostat.ScaledKinetic(kineticB, targetKinetic, DegreesOfFreedom, decay, oneMinusDecay, r, s);
                alpha2 = Math.Sqrt(scaledSecond) / Math.Sqrt(kineticB);
                if (!double.IsFinite(alpha2))
                    return Fail(out failure, attempted, stage, StepFailureKind.NonFiniteState, -1, alpha2, "Thermostat scaling factor became non-finite.");
                var scaled = new CompensatedSum();
                for (var i = 0; i < n; i++)
                {
                    double vx = alpha2 * tvx[i], vy = alpha2 * tvy[i], vz = alpha2 * tvz[i];
                    if (!(double.IsFinite(vx) && double.IsFinite(vy) && double.IsFinite(vz)))
                        return Fail(out failure, attempted, stage, StepFailureKind.NonFiniteState, i, FirstNonFinite(vx, vy, vz), $"Velocity of atom {i} (A/fs) became non-finite in the thermostat.");
                    (tvx[i], tvy[i], tvz[i]) = (vx, vy, vz);
                    scaled.Add(mass[i] * (vx * vx + vy * vy + vz * vz));
                }
                kinetic = 0.5 * PhysicalConstants.MassVelocityToEv * scaled.Value;
                // 熱浴の歩で K が 0・非正規数になった状態を確定すると、次の歩の段 2 で必ず止まる (I16-D D41)。速度から求め直した K が式の K′ と合わなければ倍率が狂っている (I16-P P47)
                if (!double.IsFinite(kinetic)) // 261216Cl 追加 (I17-D D47・P P57)
                    return Fail(out failure, attempted, stage, StepFailureKind.NonFiniteState, -1, kinetic, "Kinetic energy (eV) after the thermostat became non-finite.");
                if (!Rescaled(scaledSecond, kinetic))
                    return Fail(out failure, attempted, stage, StepFailureKind.ThermostatUndefined, -1, kinetic, $"Kinetic energy after the thermostat is {kinetic} eV from the velocities, but {scaledSecond} eV was intended.");
                next.ThermostatWork.Add(kinetic - kineticB);
            }

            // 11. K・T・P・E と時刻を求めて検査
            stage = StepStage.Check;
            //if (!SetScalars(next, result, 0.5 * PhysicalConstants.MassVelocityToEv * twice.Value, attempted, out var problem))
            //    return Fail(out failure, attempted, stage, StepFailureKind.NonFiniteState, -1, next.KineticEv, problem); // 261216Cl 変更前 (I14-D D28: Value が K だった)
            //if (!SetScalars(next, result, 0.5 * PhysicalConstants.MassVelocityToEv * twice.Value, attempted, out var problem, out var invalid))
            //    return Fail(out failure, attempted, stage, StepFailureKind.NonFiniteState, -1, invalid, problem); // 261216Cl 変更前 (M3: K は段 10 の後の値)
            if (!SetScalars(next, result, kinetic, attempted, out var problem, out var invalid))
                return Fail(out failure, attempted, stage, StepFailureKind.NonFiniteState, -1, invalid, problem);
            // 261216Cl 追加 (M3): 熱浴の累計と有効エネルギー、熱浴の前後の K
            var work = next.ThermostatWork.Value;
            //if (!double.IsFinite(work) || !double.IsFinite(next.KineticEv + next.PotentialEv - work))
            //    return Fail(out failure, attempted, stage, StepFailureKind.NonFiniteState, -1, double.IsFinite(work) ? next.KineticEv + next.PotentialEv - work : work, "thermostat energy or effective energy (eV) is not finite"); // 261216Cl 変更前 (M4)
            // 261216Cl 変更 (M4): 圧力浴の累計と P₀V を含む有効エネルギー、この歩の ΔH_eff (その歩の P₀ で両端を測る。I20-D D65・I20-P P70)
            var pressureWork = next.BarostatWork.Value;
            var targetPressure = barostat?.TargetPressureEvPerA3 ?? 0;
            var effective = next.KineticEv + next.PotentialEv + targetPressure * next.Cell.VolumeA3 - work - pressureWork;
            var change = (kineticB - kineticA) + (next.PotentialEv - current.PotentialEv) + targetPressure * (next.Cell.VolumeA3 - current.Cell.VolumeA3) - barostatWork;
            next.EffectiveDrift.Add(change);
            var (badValue, badName) = !double.IsFinite(work) ? (work, "thermostat energy (eV)") : !double.IsFinite(pressureWork) ? (pressureWork, "barostat energy (eV)")
                : !double.IsFinite(effective) ? (effective, "effective energy (eV)") : !double.IsFinite(change) ? (change, "change of the effective energy (eV)")
                : !double.IsFinite(next.EffectiveDrift.Value) ? (next.EffectiveDrift.Value, "accumulated change of the effective energy (eV)") : (0.0, "");
            if (badName.Length != 0) return Fail(out failure, attempted, stage, StepFailureKind.NonFiniteState, -1, badValue, $"{badName} is not finite");
            next.LastThermostatStep = thermostat is null ? null : new ThermostatStepInfo(kineticN, kineticA, kineticB, next.KineticEv, alpha1, alpha2);
            next.LastBarostatStep = barostat is null ? null : new BarostatStepInfo(kineticHalf, pressureHalf, drive, noise, proposal.SqrtVolumeChange, proposal.LogVolumeChange,
                scale, driftFactor, cell.VolumeA3, newCell.VolumeA3, kineticHalfAfter, pressureHalfAfter, driveAfter, barostatWork); // 261216Cl 追加 (M4)

            // 12. 確定 (失敗しない: 近接リストの入れ替えと、完成状態・試行の参照の入れ替えだけ)
            if (owns)
            {
                neighbors!.Commit();
                owns = false;
            }
            (current, trial) = (next, current);
            failure = null;
            return true;
        }
        catch (ForceEvaluationException e)
        {
            failure = new StepFailure(attempted, stage, StepFailureKind.ForceEvaluation, e.Atom, e.OtherAtom, e.Value, e.Message, e.Kind);
            return false;
        }
        finally
        {
            if (owns) neighbors!.Discard();
        }
    }

    /// <summary>261216Cl 追加 (M3): 次の歩から使う熱浴の条件を変える (null で熱浴を止めて NVE)。次の <see cref="TryAdvance"/> の段 1 で試行に写し、段 12 で確定する
    /// (その歩が失敗すれば要求のまま残り、次の試行で使う)。加熱の実験では目標温度だけを変える。歩の途中 (力場の評価の中など) から呼べば InvalidOperationException。
    /// 261216Cl 追加 (M4): 圧力浴を要求したまま熱浴を止める (null) と ArgumentException (要求は変えない。両方止めるのは <see cref="SetBaths"/>(null, null))</summary>
    public void SetThermostat(ThermostatConditions? conditions)
    {
        //if (advancing) throw new InvalidOperationException("SetThermostat was called while a step is in progress.");
        //requestedThermostat = conditions; // 261216Cl 変更前 (M4)
        SetBaths(conditions, requestedBarostat);
    }

    /// <summary>261216Cl 追加 (M4): 次の歩から使う圧力浴の条件を変える (null で圧力浴を止める。セルは最後に確定したまま)。熱浴の要求はそのまま。
    /// 熱浴を要求していなければ ArgumentException、力場がセルの変形を受けない・W が体積の微分と整合しないなら NotSupportedException、自由度が 3N − 3 でなければ ArgumentException
    /// (どれも要求を変えない)。確定は熱浴と同じく段 12</summary>
    public void SetBarostat(BarostatConditions? conditions) => SetBaths(requestedThermostat, conditions);

    /// <summary>261216Cl 追加 (M4、codex2 I20-D D61): 熱浴と圧力浴の条件を一度に変える (NPT → NVE のように、途中の不正な組 (圧力浴だけ) を経ずに変えるため)。
    /// 両方を検査してから両方を一度に要求する (不正なら例外で、前の要求は残る)。次の歩の段 1 で両方を試行に写し、段 12 で確定する。歩の途中から呼べば InvalidOperationException</summary>
    public void SetBaths(ThermostatConditions? thermostat, BarostatConditions? barostat)
    {
        if (advancing) throw new InvalidOperationException("Bath conditions were changed while a step is in progress.");
        ValidateBaths(thermostat, barostat, nameof(barostat));
        (requestedThermostat, requestedBarostat) = (thermostat, barostat);
    }

    /// <summary>261216Cl 追加 (M4): 熱浴と圧力浴の組が使えるか (codex2 I20-D D61・D66・I20-P P76)。圧力浴だけ (NPH) は拒む (SCR の雑音は熱浴の目標温度 θ = k_B·T₀ を要する)。
    /// 圧力浴には、セルの変形を受ける (Isotropic・General) 力場で W が体積の微分と整合するもの、自由度 3N − 3 (N ≥ 2。体積の分布の導出の前提) を要する</summary>
    void ValidateBaths(ThermostatConditions? thermostat, BarostatConditions? barostat, string paramName)
    {
        if (barostat is null) return;
        if (thermostat is null) throw new ArgumentException("A barostat needs a thermostat (NPH is not supported: the stochastic cell rescaling uses the thermostat's target temperature).", paramName);
        if (cellChange is not (CellChangeSupport.Isotropic or CellChangeSupport.General) || virialKind != VirialKind.ExtensiveEnergyConsistent)
            throw new NotSupportedException($"A barostat needs a force provider that supports isotropic cell changes and returns a virial consistent with the volume derivative (this one declares {cellChange} and {virialKind}).");
        if (AtomCount < 2 || DegreesOfFreedom != 3L * AtomCount - 3)
            throw new ArgumentException($"A barostat needs two or more atoms and 3N − 3 degrees of freedom (N = {AtomCount}, f = {DegreesOfFreedom}).", paramName);
    }

    /// <summary>261216Cl 追加 (M2c): 完成状態の速度の向きをすべて反転する (時間反転の試験用)。位置・力・K・T・P は変わらない。完成状態の速度の参照を失効させる</summary>
    internal void NegateVelocities()
    {
        if (advancing) throw new InvalidOperationException("NegateVelocities was called while a step is in progress."); // 261216Cl 追加 (I14-D D30)
        for (var i = 0; i < AtomCount; i++) (current.Vx[i], current.Vy[i], current.Vz[i]) = (-current.Vx[i], -current.Vy[i], -current.Vz[i]);
    }

    /// <summary>261216Cl 追加 (M2c): 力場の結果と K から、状態のスカラー (歩・U・W・K・T・P・対の数) を書く。非有限・力場の宣言との食い違いは false と理由。
    /// 力場の宣言と W の有無の食い違い (W を返すと宣言して null など) は力場の誤りなので InvalidOperationException (I13-D D21)。
    /// 261216Cl 変更 (I14-D D28・D32): 異常な値そのものを invalid に返す (以前は呼び出し側が K を入れていた)。DiagnosticOnly も W を必須にする (以前は null も受けた)</summary>
    //bool SetScalars(StepState state, in ForceResult result, double kinetic, long step, out string problem) // 261216Cl 変更前
    bool SetScalars(StepState state, in ForceResult result, double kinetic, long step, out string problem, out double invalid)
    {
        var w = result.VirialEv;
        //if ((virialKind == VirialKind.Unavailable) != (w is null) && virialKind != VirialKind.DiagnosticOnly) // 261216Cl 変更前 (I14-D D32)
        if ((virialKind == VirialKind.Unavailable) != (w is null))
            throw new InvalidOperationException($"Force provider declares virial {virialKind} but returned {(w is null ? "none" : "a value")}.");
        if (result.PairsWithinCutoff < 0) throw new InvalidOperationException($"Force provider returned a negative pair count {result.PairsWithinCutoff}.");
        double? pressure = virialKind == VirialKind.ExtensiveEnergyConsistent ? (2 * kinetic + w!.Value) / (3 * state.Cell.VolumeA3) : null;
        var temperature = kinetic / kineticPerTemperature;
        (state.Step, state.PotentialEv, state.KineticEv, state.TemperatureK, state.VirialEv, state.PressureEvPerA3, state.PairsWithinCutoff)
            = (step, result.PotentialEv, kinetic, temperature, w, pressure, result.PairsWithinCutoff);
        //problem = !double.IsFinite(kinetic) ? "kinetic energy (eV) is not finite"
        //    : !double.IsFinite(temperature) ? "temperature (K) is not finite"
        //    : !double.IsFinite(result.PotentialEv) || !double.IsFinite(kinetic + result.PotentialEv) ? "potential or total energy (eV) is not finite"
        //    : w is { } wv && !double.IsFinite(wv) ? "virial (eV) is not finite"
        //    : pressure is { } p && !double.IsFinite(p) ? "pressure (eV/A^3) is not finite"
        //    : !double.IsFinite(step * TimeStepFs) ? "time (fs) is not finite"
        //    : ""; // 261216Cl 変更前 (I14-D D28)
        (problem, invalid) = !double.IsFinite(kinetic) ? ("kinetic energy (eV) is not finite", kinetic)
            : !double.IsFinite(temperature) ? ("temperature (K) is not finite", temperature)
            : !double.IsFinite(result.PotentialEv) ? ("potential energy (eV) is not finite", result.PotentialEv)
            : !double.IsFinite(kinetic + result.PotentialEv) ? ("total energy (eV) is not finite", kinetic + result.PotentialEv)
            : w is { } wv && !double.IsFinite(wv) ? ("virial (eV) is not finite", wv)
            : pressure is { } p && !double.IsFinite(p) ? ("pressure (eV/A^3) is not finite", p)
            : !double.IsFinite(step * TimeStepFs) ? ("time (fs) is not finite", step * TimeStepFs)
            : ("", 0.0);
        return problem.Length == 0;
    }

    /// <summary>261216Cl 追加 (M2c): 折り返さずに受ける分率のはみ出しの幅 4ρ + 64u (ρ はセルの逆行列の残差。通常のセルで 10⁻¹⁴ ほど、悪条件のセルで 10⁻⁵ ほど。I13-P P29)。
    /// 261217Cl 変更 (A2a-1、codex2 I48-P P226・I48-D D262): 自己形式の読み手が同じ帯で折り返しを検査するので internal に (変更前は private)</summary>
    //static double WrapBand(Cell cell) => 4 * cell.InverseResidual + 64 * Cell.RoundingUnit; // 261217Cl 変更前
    internal static double WrapBand(Cell cell) => 4 * cell.InverseResidual + 64 * Cell.RoundingUnit;

    /// <summary>261216Cl 追加 (M2c): 位置を折り返す。分率 s = B·r の各成分が [−band, 1 + band] にあれば何もしない (面の上で丸めにより毎歩行き来しない)。
    /// 外れた成分は n = floor(s) (s − n が丸めで 1 になれば n + 1。<see cref="Cell.WrapFractional"/> と同じ端の規則) とし、直交座標から格子ベクトル H·n を引いて像に n を足す。
    /// 直交座標を H·(s − n) で作り直さないのは、動かない原子の座標に毎歩丸めを入れないため ((q − Hn) + H(I + n) = q + HI は n の選び方によらない。I13-P §3.1)。
    /// 帯が無いと、−10⁻¹⁷ のような負の微小な座標が L − 10⁻¹⁷ → L に丸められて、静止した対の採否が変わる (I13-D D18・I13-P §3.5 の反例。TS の力の不連続と丸めの帯)。
    /// 悪条件のセルでは 1 回で収まらないことがある (遠い座標は B の残差が座標の大きさに比例して効く) ので、引き直しを <see cref="MaxWrapPasses"/> 回まで繰り返す。
    /// 収まらない・像が int を超える・座標が非有限になれば false と、異常の値 (value) と理由 (reason) (位置と像は途中のまま。呼び出し側は捨てる)。
    /// 261216Cl 変更 (I14-D D26): 引く回数の上限 (<see cref="MaxWrapPasses"/>) と、引いた後に収まったかの確認を分ける (以前は 4 回目に引いた後を確かめずに false で、実質 3 回まで)。
    /// 像の範囲は int の全体 [int.MinValue, int.MaxValue] (以前は |像| ≤ int.MaxValue で、負の端を 1 つ拒んでいた)。
    /// 端の規則 (s − n が 1 に丸まれば n + 1) が効くのは −2⁻⁵⁴ ≤ s &lt; 0 だけで、そこは帯 (≥ 64u) の中なので今は届かない (I14 の変異試験で等価。帯を変えるときのために残す)。
    /// 261216Cl 変更 (I14-P P36): 引く経路では、入力の座標 q と、この折り返しで引いた整数の並進の累計 N から q − H·N を正確に近く作り直す
    /// (積 Hᵢₖ·Nₖ の丸めの残差を FMA で取り出し、q と 3 つの積と 3 つの残差を補償和で足す)。以前は fl(q − fl(H·n)) で、遠い座標 (|n| が大きい) では
    /// 積の丸めが折り返した後の座標に対して無視できず、例えば x = 2000000200000000 Å を L = 1000000.1 Å で N = 2000000000 回引いた残り 390625/8388608 = 0.04656612873077392578125 Å が 0 になって LJ の対が消えた (分率の帯の検査では捕まらない。I15-P P45: 入力の端数が本質で、丸めた値では再現しない)。
    /// 引かない原子 (n = 0) は座標に触れない。保証するのは、渡された double を正確な実数とみなしたときの折り返し</summary>
    //static bool Wrap(in Matrix3d h, in Matrix3d inverse, double band, ref double x, ref double y, ref double z, ref int ix, ref int iy, ref int iz) // 261216Cl 変更前
    static bool Wrap(in Matrix3d h, in Matrix3d inverse, double band, ref double x, ref double y, ref double z, ref int ix, ref int iy, ref int iz, out double value, out string reason)
    {
        var (qx, qy, qz) = (x, y, z); // 261216Cl 追加 (I14-P P36): 入力の座標と、この折り返しで引いた並進の累計 (整数。double で正確)
        double tx = 0, ty = 0, tz = 0;
        //for (var pass = 0; pass < MaxWrapPasses; pass++) // 261216Cl 変更前 (I14-D D26)
        for (var pass = 0; pass <= MaxWrapPasses; pass++)
        {
            var s = inverse * new Vec3d(x, y, z);
            double nx = Shift(s.X), ny = Shift(s.Y), nz = Shift(s.Z);
            //if (nx == 0 && ny == 0 && nz == 0) return true; // 非有限の s は Shift が NaN を返し、下の範囲の検査で false になる // 261216Cl 変更前
            if (nx == 0 && ny == 0 && nz == 0)
            {
                (value, reason) = (0, "");
                return true;
            }
            if (pass == MaxWrapPasses)
            {
                var axis = nx != 0 ? 0 : ny != 0 ? 1 : 2;
                (value, reason) = (axis == 0 ? s.X : axis == 1 ? s.Y : s.Z, $"fractional coordinate {"abc"[axis]} did not settle within {MaxWrapPasses} lattice-vector subtractions");
                return false;
            }
            double jx = ix + nx, jy = iy + ny, jz = iz + nz; // 和は double で正確 (|n| が 2⁵² 未満なら)。範囲外・NaN (非有限の s から) は false
            //if (!(Math.Abs(jx) <= int.MaxValue && Math.Abs(jy) <= int.MaxValue && Math.Abs(jz) <= int.MaxValue)) return false; // 261216Cl 変更前 (I14-D D26)
            if (!(Fits(jx) && Fits(jy) && Fits(jz)))
            {
                var (axis, j, f) = !Fits(jx) ? (0, jx, s.X) : !Fits(jy) ? (1, jy, s.Y) : (2, jz, s.Z);
                (value, reason) = double.IsNaN(j) ? (f, $"fractional coordinate {"abc"[axis]} is not finite") : (j, $"image along {"abc"[axis]} would be {j}, outside the int range");
                return false;
            }
            //x -= h.M00 * nx + h.M01 * ny + h.M02 * nz;
            //y -= h.M10 * nx + h.M11 * ny + h.M12 * nz;
            //z -= h.M20 * nx + h.M21 * ny + h.M22 * nz; // 261216Cl 変更前 (I14-P P36)
            (tx, ty, tz) = (tx + nx, ty + ny, tz + nz);
            x = Translate(qx, h.M00, h.M01, h.M02, tx, ty, tz);
            y = Translate(qy, h.M10, h.M11, h.M12, tx, ty, tz);
            z = Translate(qz, h.M20, h.M21, h.M22, tx, ty, tz);
            (ix, iy, iz) = ((int)jx, (int)jy, (int)jz);
            //if (!(double.IsFinite(x) && double.IsFinite(y) && double.IsFinite(z))) return false; // 261216Cl 変更前 (I14-D D28)
            if (!(double.IsFinite(x) && double.IsFinite(y) && double.IsFinite(z)))
            {
                (value, reason) = (FirstNonFinite(x, y, z), "a Cartesian coordinate became non-finite");
                return false;
            }
        }
        //return false; // 261216Cl 変更前 (I14-D D26: ループの中の pass == MaxWrapPasses で必ず返る)
        throw new InvalidOperationException("Unreachable.");

        static bool Fits(double j) => j >= int.MinValue && j <= int.MaxValue; // NaN は false

        // q − (a·nx + b·ny + c·nz) を、積の丸めの残差 (FMA) まで補償和で足して求める (261216Cl 追加、I14-P P36)
        static double Translate(double q, double a, double b, double c, double nx, double ny, double nz)
        {
            double pa = -a * nx, pb = -b * ny, pc = -c * nz;
            var sum = new CompensatedSum();
            sum.Add(q);
            sum.Add(pa);
            sum.Add(pb);
            sum.Add(pc);
            sum.Add(Math.FusedMultiplyAdd(-a, nx, -pa));
            sum.Add(Math.FusedMultiplyAdd(-b, ny, -pb));
            sum.Add(Math.FusedMultiplyAdd(-c, nz, -pc));
            return sum.Value;
        }

        double Shift(double s)
        {
            if (s >= -band && s <= 1 + band) return 0;
            var n = Math.Floor(s);
            return s - n >= 1 ? n + 1 : n;
        }
    }

    /// <summary>261216Cl 追加 (I16-P P47・P49): 熱浴の後の K (速度から求め直した値) が正の正規数で、式の K′ と相対 <see cref="ThermostatRescaleTolerance"/> 以内で合うか</summary>
    static bool Rescaled(double intended, double actual)
        => double.IsNormal(actual) && actual > 0 && Math.Abs(actual - intended) <= ThermostatRescaleTolerance * Math.Max(actual, intended);

    static double FirstNonFinite(double a, double b, double c) => !double.IsFinite(a) ? a : !double.IsFinite(b) ? b : c; // 261216Cl 追加 (M2c)

    static bool Fail(out StepFailure? failure, long attempted, StepStage stage, StepFailureKind kind, int atom, double value, string message) // 261216Cl 追加 (M2c)
    {
        failure = new StepFailure(attempted, stage, kind, atom, -1, value, message);
        return false;
    }

    /// <summary>261216Cl 追加 (M2c): 状態の 1 組 (SoA の配列とスカラー)。位置 (折り返した直交座標 Å)・整数の像・速度 (Å/fs)・力 (eV/Å)、セル・歩・U・W・K・T・P・対の数。
    /// 完成状態と試行の 2 組を段 12 で入れ替える (I13-D D23: スカラーも一緒に入れ替えて、代入の忘れや新旧の混在を防ぐ)。セルも試行の側に書く (段 1 で必ず写し、圧力浴の歩は段 6 で差し替える)</summary>
    sealed class StepState(int n, Cell cell)
    {
        public readonly double[] X = new double[n], Y = new double[n], Z = new double[n]; // 261216Cl 追加
        public readonly int[] Ix = new int[n], Iy = new int[n], Iz = new int[n]; // 261216Cl 追加
        public readonly double[] Vx = new double[n], Vy = new double[n], Vz = new double[n]; // 261216Cl 追加
        public readonly double[] Fx = new double[n], Fy = new double[n], Fz = new double[n]; // 261216Cl 追加
        public Cell Cell = cell; // 261216Cl 追加
        public long Step, PairsWithinCutoff; // 261216Cl 追加
        public double PotentialEv, KineticEv, TemperatureK; // 261216Cl 追加
        public double? VirialEv, PressureEvPerA3; // 261216Cl 追加
        public ThermostatConditions? Thermostat; // 261216Cl 追加 (M3): この状態に至った歩の熱浴の条件
        public RandomStream ThermostatRandom; // 261216Cl 追加 (M3): 熱浴の乱数 (可変の値型: このフィールドの実体を ref で進める。写しを進めない)
        public CompensatedSum ThermostatWork; // 261216Cl 追加 (M3): 熱浴が加えた K の累計
        public ThermostatStepInfo? LastThermostatStep; // 261216Cl 追加 (M3): この状態に至った歩の熱浴の中間量 (熱浴が無効なら null)
        public BarostatConditions? Barostat; // 261216Cl 追加 (M4): この状態に至った歩の圧力浴の条件
        public RandomStream BarostatRandom; // 261216Cl 追加 (M4): 圧力浴の乱数 (系列 2。熱浴の乱数と同じく実体を ref で進める)
        public CompensatedSum BarostatWork; // 261216Cl 追加 (M4): 圧力浴が加えた仕事の累計 Q_P
        public CompensatedSum EffectiveDrift; // 261216Cl 追加 (M4): 各歩の ΔH_eff の累計
        public BarostatStepInfo? LastBarostatStep; // 261216Cl 追加 (M4): この状態に至った歩の圧力浴の中間量 (圧力浴が無効なら null)
    }
}
