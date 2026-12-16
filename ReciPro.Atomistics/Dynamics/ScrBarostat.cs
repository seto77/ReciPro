using ReciPro.Atomistics.Numerics;

namespace ReciPro.Atomistics.Dynamics;

/// <summary>261216Cl 追加 (M4): 圧力浴の条件 (目標圧力 P₀ (eV/Å³)、時定数 τ_p (fs)、入力の圧縮率 κ (Å³/eV))。目標温度は熱浴 (<see cref="ThermostatConditions"/>) のものを使う (重ねて持たない。codex2 I20-P P76)。
/// P₀ は有限なら 0・負も表せる (真空への膨張や負圧の不安定は利用側で警告する)。τ_p と κ は正で有限。積分には κ/τ_p の比だけが入る (κ と τ_p を同時に 2 倍しても軌跡は同じ)。
/// κ は平衡の圧縮率 κ_T とは別の、圧力浴の応答を決める入力。GPa との換算は <see cref="Model.PhysicalConstants.EvPerA3ToGPa"/> (P₀ [eV/Å³] = P₀ [GPa] / 160.2…、κ [Å³/eV] = κ [GPa⁻¹] × 160.2…)</summary>
public sealed record BarostatConditions
{
    /// <summary>261216Cl 追加 (M4): 目標圧力 P₀ (eV/Å³、圧縮を正)</summary>
    public double TargetPressureEvPerA3 { get; }

    /// <summary>261216Cl 追加 (M4): 時定数 τ_p (fs)</summary>
    public double TimeConstantFs { get; }

    /// <summary>261216Cl 追加 (M4): 入力の圧縮率 κ (Å³/eV)</summary>
    public double CompressibilityA3PerEv { get; }

    /// <summary>261216Cl 追加 (M4): 検査して作る (位置引数の record にしないのは、with で検査を素通りさせないため。I16-D D36)</summary>
    public BarostatConditions(double targetPressureEvPerA3, double timeConstantFs, double compressibilityA3PerEv)
    {
        if (!double.IsFinite(targetPressureEvPerA3)) throw new ArgumentOutOfRangeException(nameof(targetPressureEvPerA3), targetPressureEvPerA3, "Target pressure must be finite.");
        if (!(double.IsFinite(timeConstantFs) && timeConstantFs > 0)) throw new ArgumentOutOfRangeException(nameof(timeConstantFs), timeConstantFs, "Barostat time constant must be positive and finite.");
        if (!(double.IsFinite(compressibilityA3PerEv) && compressibilityA3PerEv > 0)) throw new ArgumentOutOfRangeException(nameof(compressibilityA3PerEv), compressibilityA3PerEv, "Barostat compressibility must be positive and finite.");
        (TargetPressureEvPerA3, TimeConstantFs, CompressibilityA3PerEv) = (targetPressureEvPerA3, timeConstantFs, compressibilityA3PerEv);
    }
}

/// <summary>261216Cl 追加 (M4): 圧力浴の 1 歩の中間量 (最後に成功した歩。codex2 I20-D D64・D65)。体積は Å³、圧力は eV/Å³、エネルギーは eV、y = √V は Å^(3/2)</summary>
/// <param name="KineticHalfEv">段 3 の後の運動エネルギー Kʰ (段 2 の熱浴と半キックの後の速度から)</param>
/// <param name="PressureBeforeEvPerA3">段 4 の圧力 Pʰ = (2Kʰ + Wⁿ)/(3Vⁿ) (古いセル・古い W)</param>
/// <param name="Drive">段 5 の g = 2y[Pʰ − P₀ + θ/(2V)] (eV/Å^(3/2))</param>
/// <param name="Noise">段 5 の正規乱数 R_p (系列 <see cref="RandomStreams.Barostat"/>)</param>
/// <param name="SqrtVolumeChange">Δy = a·g + b·R_p (Å^(3/2))</param>
/// <param name="LogVolumeChange">Δℓ = ln(V′/V) = 2·ln(1 + Δy/y)</param>
/// <param name="Scale">セルの倍率 s = exp(Δℓ/3) (H′ = s·H)</param>
/// <param name="DriftFactor">位置の進みの係数 A = ½(s + 1/s) (r′ = s·r + A·Δt·vʰ)</param>
/// <param name="VolumeBeforeA3">Vⁿ (完成状態 n のセル)</param>
/// <param name="VolumeAfterA3">V′ (新しいセルの <see cref="Model.Cell.VolumeA3"/>)</param>
/// <param name="KineticHalfAfterEv">段 6 の後の Kʰ′ (速度を 1/s 倍した後の速度から。数学的には Kʰ/s²)</param>
/// <param name="PressureAfterEvPerA3">段 8 の Pʰ′ = (2Kʰ′ + W′)/(3V′)</param>
/// <param name="DriveAfter">段 8 の g′ = 2√V′[Pʰ′ − P₀ + θ/(2V′)]</param>
/// <param name="WorkEv">この歩で圧力浴が系に加えた仕事 ΔQ_P (<see cref="ScrBarostat.Work"/>)</param>
public readonly record struct BarostatStepInfo(double KineticHalfEv, double PressureBeforeEvPerA3, double Drive, double Noise, double SqrtVolumeChange, double LogVolumeChange,
    double Scale, double DriftFactor, double VolumeBeforeA3, double VolumeAfterA3, double KineticHalfAfterEv, double PressureAfterEvPerA3, double DriveAfter, double WorkEv);

/// <summary>261216Cl 追加 (M4): 段 5 の提案 (<see cref="ScrBarostat.Propose"/>)。体積の提案 V′ = (y + Δy)² は、作ったセルの体積と照合する (codex2 I20-P P71)</summary>
internal readonly record struct CellScaleProposal(double SqrtVolumeChange, double LogVolumeChange, double Scale, double InverseScale, double DriftFactor, double VolumeA3);

/// <summary>261216Cl 追加 (M4): 提案の結果</summary>
internal enum ProposalStatus
{
    /// <summary>261216Cl 追加 (M4): 提案できた</summary>
    Valid,
    /// <summary>261216Cl 追加 (M4): Δy・Δℓ・s・V′ のどれかが非有限 (積分器では NonFiniteState)</summary>
    NonFinite,
    /// <summary>261216Cl 追加 (M4): 係数が 0 か y が正でない、y′ ≤ 0 (体積が負の側へ跳んだ)、s・1/s・V′ が 0 に落ちた (積分器では BarostatUndefined)</summary>
    Undefined,
}

/// <summary>261216Cl 追加 (M4): 等方の確率的セル再スケール (SCR、Bernetti &amp; Bussi 2020, J. Chem. Phys. 153, 114107、著者の SimpleMD の T 方式) の式。
/// 粒子・セル・乱数を持たない純関数だけ (CsvrThermostat と同じく、乱数を与えて試せるよう生成と式を分ける。codex2 I20-D D64)。
/// y = √V を Euler–Maruyama で進める: Δy = a·g + b·R_p、g = 2y[Pʰ − P₀ + θ/(2V)]、a = κΔt/(4τ_p)、b = √(2θa) (θ = k_B·T₀)。
/// θ/(2V) の項は y への変数変換の伊藤の補正 (R_p = 0 かつ Pʰ = P₀ − θ/(2V) なら Δy = 0。I20-P P77)。
/// 体積の変化は V′/V = (1 + Δy/y)²、Δℓ = 2·ln(1 + Δy/y)、セルの倍率 s = exp(Δℓ/3)。速度は 1/s 倍し、位置の進みの係数は A = ½(s + 1/s) (codex2 I20-P P69)</summary>
internal static class ScrBarostat
{
    /// <summary>261216Cl 追加 (M4): 係数 a = κΔt/(4τ_p) (Å³/eV) と b = √(2θa) (Å^(3/2))</summary>
    public static (double A, double B) Coefficients(double theta, double timeStepFs, double timeConstantFs, double compressibility)
    {
        var a = compressibility * timeStepFs / (4 * timeConstantFs);
        return (a, Math.Sqrt(2 * theta * a));
    }

    /// <summary>261216Cl 追加 (M4): 圧力の駆動 g = 2y[P − P₀ + θ/(2V)] (eV/Å^(3/2)、y = √V)</summary>
    public static double Drive(double sqrtVolume, double volume, double pressure, double targetPressure, double theta)
        => 2 * sqrtVolume * (pressure - targetPressure + theta / (2 * volume));

    // /// <summary>261216Cl 追加 (M4): 段 5 の提案。検査の順 (codex2 I20-P P69): (1) θ・a・b・y が正で有限、(2) g・Δy が有限、(3) y′ &gt; 0 かつ Δy/y &gt; −1、(4) Δℓ・s・1/s・V′ が正で有限。 // 261216Cl 変更前 (I21-D D76・I21-P P83)
    /// <summary>261216Cl 追加 (M4): 段 5 の提案。検査の順 (codex2 I20-P P69): (1) θ・a・b・y が有限 (非有限は NonFinite) で正 (0 以下は Undefined。261216Cl 変更 (I21-D D76・I21-P P83))、
    /// (2) g・Δy が有限、(3) y′ &gt; 0 かつ Δy/y &gt; −1、(4) Δℓ・s・V′ が有限、s・V′ が正で 1/s が有限 (Δℓ は縮めば負、体積が変わらなければ 0)。
    /// 失敗しても乱数を引き直さない (遷移の分布を変え、原因を隠すため。I20-D D66)。invalid は異常な値そのもの</summary>
    public static ProposalStatus Propose(double sqrtVolume, double theta, double a, double b, double drive, double noise, out CellScaleProposal proposal, out double invalid)
    {
        proposal = default;
        //bool undefined; // 261216Cl 変更前 (I21-D D76・I21-P P83: 非有限の係数も Undefined にしていた)
        //(invalid, undefined) =!(double.IsFinite(theta) && theta > 0) ? (theta, true)
        //    : !(double.IsFinite(a) && a > 0) ? (a, true)
        //    : !(double.IsFinite(b) && b > 0) ? (b, true)
        //    : !(double.IsFinite(sqrtVolume) && sqrtVolume > 0) ? (sqrtVolume, true)
        //    : (0.0, false);
        //if (undefined) return ProposalStatus.Undefined;
        // 261216Cl 変更 (I21-D D76・I21-P P83): 最初に非有限・0 以下になった係数で分ける (κΔt や 4τ_p の積があふれた a = ∞ は NonFinite、0 に落ちた a は Undefined)
        foreach (var value in (ReadOnlySpan<double>)[theta, a, b, sqrtVolume])
        {
            if (!double.IsFinite(value) || value <= 0)
            {
                invalid = value;
                return double.IsFinite(value) ? ProposalStatus.Undefined : ProposalStatus.NonFinite;
            }
        }
        var change = a * drive + b * noise;
        if (!double.IsFinite(drive) || !double.IsFinite(change))
        {
            invalid = double.IsFinite(drive) ? change : drive;
            return ProposalStatus.NonFinite;
        }
        var next = sqrtVolume + change;
        var ratio = change / sqrtVolume;
        if (!(next > 0 && ratio > -1))
        {
            invalid = next;
            return ProposalStatus.Undefined;
        }
        var log = 2 * StableMath.LogP1(ratio);
        var scale = Math.Exp(log / 3);
        var inverse = 1 / scale;
        var volume = next * next;
        // 大きすぎる (∞) は非有限、小さすぎる (s・V′ が 0 に落ちて 1/s が ∞) は定まらない
        (invalid, var status) = !double.IsFinite(log) ? (log, ProposalStatus.NonFinite)
            : !double.IsFinite(scale) ? (scale, ProposalStatus.NonFinite)
            : !double.IsFinite(volume) ? (volume, ProposalStatus.NonFinite)
            : !(scale > 0 && double.IsFinite(inverse)) ? (scale, ProposalStatus.Undefined)
            : !(volume > 0) ? (volume, ProposalStatus.Undefined)
            : (0.0, ProposalStatus.Valid);
        if (status != ProposalStatus.Valid) return status;
        proposal = new CellScaleProposal(change, log, scale, inverse, 0.5 * scale + 0.5 * inverse, volume);
        return ProposalStatus.Valid;
    }

    /// <summary>261216Cl 追加 (M4): 圧力浴がこの歩で系に加えた仕事 ΔQ_P = −½Δy(g + g′) − (a/4)(g′ − g)(g′ + g) + (θ/2)Δℓ (eV)。
    /// 熱浴の仕事 Q_T と同じ符号の約束 (浴が系に加えた分。SimpleMD の engint に足す量 ΔI_p の符号を反転したもの。codex2 I20-P P70・I20-D D65)。
    /// 有効エネルギー H_eff = K + U + P₀V − Q_T − Q_P が積分の誤差だけで漂う。逆向きの遷移の正規乱数 R_back = (−Δy − a·g′)/b を使えば ΔQ_P = (θ/2)(R_p² − R_back² + Δℓ) (試験で照合する)</summary>
    public static double Work(double sqrtVolumeChange, double drive, double driveAfter, double a, double theta, double logVolumeChange)
        => -0.5 * sqrtVolumeChange * (drive + driveAfter) - 0.25 * a * (driveAfter - drive) * (driveAfter + drive) + 0.5 * theta * logVolumeChange;
}
