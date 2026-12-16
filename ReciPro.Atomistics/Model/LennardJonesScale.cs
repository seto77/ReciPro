namespace ReciPro.Atomistics.Model;

/// <summary>261216Cl 追加: Lennard-Jones の換算単位 (長さ σ・エネルギー ε・質量 m) と、そこから決まる時間・圧力・力・温度・速度の単位。
/// 核は物理単位で計算し、これは換算値との変換 (換算値 = 物理値 / 単位) と検証に使う。
/// ε は ε/k_B から作る (丸めた ε を原本にしない)。</summary>
public sealed record LennardJonesScale
{
    /// <summary>261216Cl 追加: 長さの単位 σ [Å]</summary>
    public double SigmaA { get; }

    /// <summary>261216Cl 追加: エネルギーの単位 ε [eV]</summary>
    public double EpsilonEv { get; }

    /// <summary>261216Cl 追加: 質量の単位 m [u]</summary>
    public double MassU { get; }

    /// <summary>261216Cl 追加</summary>
    public LennardJonesScale(double sigmaA, double epsilonEv, double massU)
    {
        if (!(double.IsFinite(sigmaA) && sigmaA > 0)) throw new ArgumentOutOfRangeException(nameof(sigmaA), sigmaA, "σ must be positive and finite.");
        if (!(double.IsFinite(epsilonEv) && epsilonEv > 0)) throw new ArgumentOutOfRangeException(nameof(epsilonEv), epsilonEv, "ε must be positive and finite.");
        if (!(double.IsFinite(massU) && massU > 0)) throw new ArgumentOutOfRangeException(nameof(massU), massU, "m must be positive and finite.");
        (SigmaA, EpsilonEv, MassU) = (sigmaA, epsilonEv, massU);
    }

    /// <summary>261216Cl 追加: ε を ε/k_B [K] で与える (文献の LJ 係数はこの形が多い)</summary>
    public static LennardJonesScale FromEpsilonOverBoltzmann(double sigmaA, double epsilonOverBoltzmannK, double massU)
        => new(sigmaA, epsilonOverBoltzmannK * PhysicalConstants.BoltzmannEvPerK, massU);

    /// <summary>261216Cl 追加: Ar の LJ (σ = 3.405 Å、ε/k_B = 119.8 K、m = 39.948 u)。MD Sandbox の「LJ 結晶 (Ar 換算)」の尺度。
    /// τ ≈ 2156.349 fs、ε/σ³ ≈ 41.898 MPa</summary>
    public static LennardJonesScale Argon { get; } = FromEpsilonOverBoltzmann(3.405, 119.8, 39.948);

    /// <summary>261216Cl 追加: 時間の単位 τ = σ√(C·m/ε) [fs] (C は <see cref="PhysicalConstants.MassVelocityToEv"/>)</summary>
    public double TimeFs => SigmaA * Math.Sqrt(PhysicalConstants.MassVelocityToEv * MassU / EpsilonEv);

    /// <summary>261216Cl 追加: 圧力の単位 ε/σ³ [eV/Å³]。圧縮率の単位はこの逆数 σ³/ε [Å³/eV]</summary>
    public double PressureEvPerA3 => EpsilonEv / (SigmaA * SigmaA * SigmaA);

    /// <summary>261216Cl 追加: 力の単位 ε/σ [eV/Å]</summary>
    public double ForceEvPerA => EpsilonEv / SigmaA;

    /// <summary>261216Cl 追加: 温度の単位 ε/k_B [K]</summary>
    public double TemperatureK => EpsilonEv / PhysicalConstants.BoltzmannEvPerK;

    /// <summary>261216Cl 追加: 速度の単位 σ/τ [Å/fs]</summary>
    public double VelocityAPerFs => SigmaA / TimeFs;
}
