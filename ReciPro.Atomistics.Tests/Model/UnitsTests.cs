using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Tests.Fixtures;

namespace ReciPro.Atomistics.Tests.Model;

/// <summary>261216Cl 追加: 物理定数と LJ の換算単位 (M1a)。
/// 期待値は CODATA 2022 の原値から 50 桁の十進演算で求め、double に丸めたもの (Python decimal、核と独立。codex2 の I1-P §1.3 の表とも一致)。
/// 許容の相対 5×10⁻¹⁴ は演算順・平方根の丸めを許し、古い CODATA (C が相対 1.4×10⁻⁹ 違う) や表示値からの逆算は通さない</summary>
public class UnitsTests
{
    const double Tol = 5e-14; // 261216Cl 追加

    [Fact] // 261216Cl 追加
    public void Codata2022Units()
    {
        Assert.Equal("CODATA 2022", PhysicalConstants.CodataEdition);
        Near.Relative(103.64269667160805, PhysicalConstants.MassVelocityToEv, Tol, "C = 1 u (A/fs)^2 in eV");
        Near.Relative(0.009648533202185009, 1 / PhysicalConstants.MassVelocityToEv, Tol, "1/C");
        Near.Relative(8.617333262145177e-05, PhysicalConstants.BoltzmannEvPerK, Tol, "k_B [eV/K]");
        Near.Relative(160.2176634, PhysicalConstants.EvPerA3ToGPa, Tol, "1 eV/A^3 in GPa");

        // CODATA 2018 の mᵤ で作った C (103.64269652680504) を誤って使えば落ちる
        Assert.True(Math.Abs(PhysicalConstants.MassVelocityToEv / 103.64269652680504 - 1) > 1e-9);
    }

    [Fact] // 261216Cl 追加
    public void ArgonPresetFromDefinitions()
    {
        var ar = LennardJonesScale.Argon;
        Assert.Equal(3.405, ar.SigmaA);
        Assert.Equal(39.948, ar.MassU);
        Near.Relative(0.010323565248049922, ar.EpsilonEv, Tol, "epsilon [eV]");
        Near.Relative(119.8, ar.TemperatureK, Tol, "epsilon/k_B [K]");
        Near.Relative(2156.3494159822117, ar.TimeFs, Tol, "tau [fs]");
        Near.Relative(0.0002615040132287979, ar.PressureEvPerA3, Tol, "epsilon/sigma^3 [eV/A^3]");
        Near.Relative(41.8975619692407, ar.PressureEvPerA3 * PhysicalConstants.EvPerA3ToGPa * 1000, Tol, "epsilon/sigma^3 [MPa]");
        Near.Relative(0.003031884066975014, ar.ForceEvPerA, Tol, "epsilon/sigma [eV/A]");
        Near.Relative(0.0015790576308102788, ar.VelocityAPerFs, Tol, "sigma/tau [A/fs]"); // 261216Cl 追加 (M1d): 速度の単位も値で (codex2 I3-P P07)

        // 標準の加熱実験の入力済みの値 (正本 §2.2) を換算値から作る
        Near.Relative(4.312698831964424, 0.002 * ar.TimeFs, Tol, "dt = 0.002 tau [fs]");
        Near.Relative(1078.1747079911058, 0.5 * ar.TimeFs, Tol, "tau_T = 0.5 tau [fs]");
        Near.Relative(4312.698831964423, 2 * ar.TimeFs, Tol, "tau_p = 2 tau [fs]");
        Near.Relative(35.94, 0.30 * ar.TemperatureK, Tol, "T* = 0.30 [K]");
        Near.Relative(59.9, 0.50 * ar.TemperatureK, Tol, "T* = 0.50 [K]");
        Near.Relative(4.189756196924069, 0.1 * ar.PressureEvPerA3 * PhysicalConstants.EvPerA3ToGPa * 1000, Tol, "P* = 0.10 [MPa]");
        Near.Relative(8.5125, 2.5 * ar.SigmaA, Tol, "r_c = 2.5 sigma [A]");
        Near.Relative(9.534, 2.8 * ar.SigmaA, Tol, "r_list = 2.8 sigma [A]");

        // 初期速度の成分の標準偏差 √[k_B T/(C m)] (35.94 K、重心を除く前)
        Near.Relative(0.0008648854839954543, Math.Sqrt(PhysicalConstants.BoltzmannEvPerK * 35.94 / (PhysicalConstants.MassVelocityToEv * ar.MassU)), Tol, "velocity sd [A/fs]");
    }

    [Fact] // 261216Cl 追加
    public void CompressibilityConvertsOppositeToPressure()
    {
        // κ_in* = 0.02 → 0.02 σ³/ε [Å³/eV] → GPa⁻¹ は 160.2176634 で「割る」(圧力の換算と逆向き。掛けると 12253.55 GPa⁻¹ になる)
        var ar = LennardJonesScale.Argon;
        var kappaA3PerEv = 0.02 / ar.PressureEvPerA3;
        Near.Relative(76.4806618187591, kappaA3PerEv, Tol, "kappa_in [A^3/eV]");
        Near.Relative(0.4773547447625497, kappaA3PerEv / PhysicalConstants.EvPerA3ToGPa, Tol, "kappa_in [GPa^-1]");
    }

    [Fact] // 261216Cl 追加
    public void ScaleFollowsSimilarityLaws()
    {
        // 質量だけ 4 倍 → τ は 2 倍、圧力・力・温度の単位は不変。σ だけ 2 倍 → 圧力の単位は 1/8、τ は 2 倍
        var ar = LennardJonesScale.Argon;
        var heavy = new LennardJonesScale(ar.SigmaA, ar.EpsilonEv, 4 * ar.MassU);
        Near.Relative(2 * ar.TimeFs, heavy.TimeFs, 1e-15, "tau with 4m");
        Assert.Equal(ar.PressureEvPerA3, heavy.PressureEvPerA3);
        Near.Relative(0.5 * ar.VelocityAPerFs, heavy.VelocityAPerFs, 1e-15, "velocity unit with 4m");

        var wide = new LennardJonesScale(2 * ar.SigmaA, ar.EpsilonEv, ar.MassU);
        Near.Relative(ar.PressureEvPerA3 / 8, wide.PressureEvPerA3, 1e-15, "pressure unit with 2 sigma");
        Near.Relative(2 * ar.TimeFs, wide.TimeFs, 1e-15, "tau with 2 sigma");
        Near.Relative(ar.VelocityAPerFs, wide.VelocityAPerFs, 1e-15, "velocity unit with 2 sigma"); // 261216Cl 追加 (M1d): σ/τ は σ によらない
    }

    [Theory] // 261216Cl 追加
    [InlineData(0, 1, 1)]
    [InlineData(1, -1, 1)]
    [InlineData(1, 1, double.NaN)]
    [InlineData(double.PositiveInfinity, 1, 1)]
    public void ScaleRejectsNonPositiveOrNonFinite(double sigma, double epsilon, double mass)
        => Assert.Throws<ArgumentOutOfRangeException>(() => new LennardJonesScale(sigma, epsilon, mass));
}
