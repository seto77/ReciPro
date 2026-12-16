using ReciPro.Atomistics.Numerics;

namespace ReciPro.Atomistics.Dynamics;

/// <summary>261216Cl 追加 (M3): 熱浴の 1 歩の中間量 (最後に成功した歩。I16-D D40)。運動エネルギーは eV、倍率は速度に掛けた α</summary>
/// <param name="KineticBeforeFirstEv">前半の前 Kₙ (前の完成状態の K)</param>
/// <param name="KineticAfterFirstEv">前半の後 Kₐ (α₁ 倍した速度から求めた値)</param>
/// <param name="KineticBeforeSecondEv">後半の前 K_b (段 9 の速度から)</param>
/// <param name="KineticAfterSecondEv">後半の後 Kⁿ⁺¹ (α₂ 倍した速度から求め直した値 = 完成状態の K)</param>
/// <param name="FirstScale">α₁</param>
/// <param name="SecondScale">α₂</param>
public readonly record struct ThermostatStepInfo(double KineticBeforeFirstEv, double KineticAfterFirstEv, double KineticBeforeSecondEv, double KineticAfterSecondEv,
    double FirstScale, double SecondScale);

/// <summary>261216Cl 追加 (M3): 熱浴の条件 (目標温度 T₀ (K) と時定数 τ_T (fs))。どちらも正で有限 (T₀ = 0 は NVE と静的な試験だけ。codex2 I1-P §6)</summary>
public sealed record ThermostatConditions
{
    /// <summary>261216Cl 追加 (M3): 目標温度 T₀ (K)</summary>
    public double TargetTemperatureK { get; }

    /// <summary>261216Cl 追加 (M3): 時定数 τ_T (fs)。半歩 h = Δt/2 の減衰 c = exp(−h/τ_T)</summary>
    public double TimeConstantFs { get; }

    /// <summary>261216Cl 追加 (M3): 検査して作る</summary>
    public ThermostatConditions(double targetTemperatureK, double timeConstantFs)
    {
        if (!(double.IsFinite(targetTemperatureK) && targetTemperatureK > 0)) throw new ArgumentOutOfRangeException(nameof(targetTemperatureK), targetTemperatureK, "Target temperature must be positive and finite.");
        if (!(double.IsFinite(timeConstantFs) && timeConstantFs > 0)) throw new ArgumentOutOfRangeException(nameof(timeConstantFs), timeConstantFs, "Thermostat time constant must be positive and finite.");
        (TargetTemperatureK, TimeConstantFs) = (targetTemperatureK, timeConstantFs);
    }
}

/// <summary>261216Cl 追加 (M3): 確率的な速度の再スケール (CSVR、Bussi, Donadio, Parrinello 2007, J. Chem. Phys. 126, 014101、付録の式 (A7)) の式。
/// 乱数 R・S を与えて試せるよう、乱数の生成 (<see cref="Draw"/>) と式 (<see cref="ScaledKinetic"/>) を分ける (codex2 X2-P §1.6)。
/// 半歩 h の間に、運動エネルギー K を K′ = [√(cK) + R√b]² + b·S へ移す (c = exp(−h/τ_T)、b = (1 − c)·K̄/f、K̄ = f·k_B·T₀/2、R ~ N(0,1)、S ~ χ²_{f−1})。
/// 速度の倍率は α = +√(K′/K) (常に正。X2-D・X2-P の合意)。
/// c と 1 − c を別々に受けるので矛盾する組を渡せる: 公開せず、積分器と試験だけが使う (I16-D D41)</summary>
internal static class CsvrThermostat
{
    /// <summary>261216Cl 追加 (M3): 半歩 h の減衰 c = exp(−h/τ) と 1 − c = −expm1(−h/τ) (1 − c を exp から引くと h/τ が小さいとき桁落ちする)</summary>
    public static (double C, double OneMinusC) Decay(double halfStepFs, double timeConstantFs)
    {
        if (!(double.IsFinite(halfStepFs) && halfStepFs > 0)) throw new ArgumentOutOfRangeException(nameof(halfStepFs), halfStepFs, "Half step must be positive and finite.");
        if (!(double.IsFinite(timeConstantFs) && timeConstantFs > 0)) throw new ArgumentOutOfRangeException(nameof(timeConstantFs), timeConstantFs, "Time constant must be positive and finite.");
        var x = halfStepFs / timeConstantFs;
        return (Math.Exp(-x), -StableMath.ExpM1(-x));
    }

    /// <summary>261216Cl 追加 (M3): (A7) の括弧の形 K′ = [√(cK) + R√b]² + b·S、b = (1 − c)·K̄/f。K ≥ 0、K̄ &gt; 0、f ≥ 1、S ≥ 0 なら K′ ≥ 0 (引き算の桁落ちが無い)。
    /// 単位は K と K̄ で同じなら何でもよい (eV でも換算単位でも)</summary>
    public static double ScaledKinetic(double kinetic, double targetKinetic, int degrees, double c, double oneMinusC, double r, double s)
    {
        var b = oneMinusC * targetKinetic / degrees;
        var bracket = Math.Sqrt(c * kinetic) + r * Math.Sqrt(b);
        return bracket * bracket + b * s;
    }

    /// <summary>261216Cl 追加 (M3): 1 回の半歩の乱数。R = NextNormal()、続けて S = NextChiSquared(f − 1) (この順で引く。f = 1 なら S = 0 で R だけを消費)</summary>
    public static (double R, double S) Draw(ref RandomStream random, int degrees)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(degrees, 1);
        var r = random.NextNormal();
        return (r, random.NextChiSquared(degrees - 1));
    }
}
