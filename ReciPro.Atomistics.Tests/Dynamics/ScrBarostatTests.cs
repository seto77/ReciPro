using ReciPro.Atomistics.Dynamics;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Tests.Fixtures;

namespace ReciPro.Atomistics.Tests.Dynamics;

/// <summary>261216Cl 追加 (M4): SCR の純関数 (<see cref="ScrBarostat"/>) と圧力浴の条件 (<see cref="BarostatConditions"/>)</summary>
public class ScrBarostatTests
{
    /// <summary>codex2 I20-P P77 の 3 点: V = 8、Kʰ = 10.5、W = 0、θ = P₀ = κ = τ_p = 1、Δt = 0.005 (Pʰ = 0.875)。期待値は P の独立計算 (Claude が mpmath 50 桁で再計算して一致)。
    /// 倍率が大きい (|s − 1| ≈ 0.012) ので、A = 1 にする変異 (二原子の 1 歩では位置に 6×10⁻¹⁴ σ しか効かない) も捕まえる</summary>
    [Theory]
    [InlineData(0.0, -0.00015625, 0.99989583062047132, 1.0000000054261951, 7.9975001953125, -0.00031252441660592957)]
    [InlineData(1.0, 0.017521419529663688, 1.0116470981760022, 1.0000670465502081, 8.2827987136132949, 0.034739378495691161)]
    [InlineData(-1.0, -0.017833919529663688, 0.98807509852020083, 1.0000719597505877, 7.7172016770117051, -0.035989720424866843)]
    public void ProposalHasKnownValues(double noise, double ratio, double scale, double drift, double volume, double log)
    {
        const double v = 8;
        var pressure = 2 * 10.5 / (3 * v);
        Assert.Equal(0.875, pressure);
        var (a, b) = ScrBarostat.Coefficients(1, 0.005, 1, 1);
        Near.Relative(0.00125, a, 1e-15, "a");
        Near.Relative(0.05, b, 1e-15, "b");
        var y = Math.Sqrt(v);
        var g = ScrBarostat.Drive(y, v, pressure, 1, 1);
        Assert.Equal(ProposalStatus.Valid, ScrBarostat.Propose(y, 1, a, b, g, noise, out var p, out _));
        Near.Relative(ratio, p.SqrtVolumeChange / y, 1e-14, "Δy/y");
        Near.Relative(log, p.LogVolumeChange, 1e-14, "Δℓ");
        Near.Absolute(scale, p.Scale, 1e-15, "s");
        Near.Absolute(1 / scale, p.InverseScale, 1e-15, "1/s");
        Near.Absolute(drift, p.DriftFactor, 1e-15, "A");
        Near.Relative(volume, p.VolumeA3, 1e-15, "V′");
    }

    /// <summary>I20-P P77: R_p = 0 かつ Pʰ = P₀ − θ/(2V) なら Δy = 0、s = A = 1 (伊藤の補正 θ/(2V) の符号)。値は 2 進で正確に表せるものを選ぶ</summary>
    [Fact]
    public void ItoCorrectionBalancesAtTheShiftedPressure()
    {
        const double v = 8, theta = 1, target = 1;
        var pressure = target - theta / (2 * v);
        var (a, b) = ScrBarostat.Coefficients(theta, 0.005, 1, 1);
        var g = ScrBarostat.Drive(Math.Sqrt(v), v, pressure, target, theta);
        Assert.Equal(0.0, g);
        Assert.Equal(ProposalStatus.Valid, ScrBarostat.Propose(Math.Sqrt(v), theta, a, b, g, 0, out var p, out _));
        Assert.Equal((0.0, 0.0, 1.0, 1.0, 1.0), (p.SqrtVolumeChange, p.LogVolumeChange, p.Scale, p.DriftFactor, p.InverseScale));
        Assert.Equal(v, p.VolumeA3, 14);
    }

    /// <summary>I20-P P70: 仕事 ΔQ_P = −½Δy(g + g′) − (a/4)(g′² − g²) + (θ/2)Δℓ と、逆向きの遷移の正規乱数 R_back = (−Δy − a·g′)/b からの形 (θ/2)(R_p² − R_back² + Δℓ) が一致する</summary>
    [Theory]
    [InlineData(0.3, 512.0, -0.0014, -0.0013, 5e-6, 0.23)]
    [InlineData(1.0, 8.0, 0.875, 1.4, 0.00125, -1.7)]
    [InlineData(0.02, 3e4, 1e-3, -2e-3, 0.4, 2.5)]
    public void WorkMatchesTheReverseTransition(double theta, double volume, double pressure, double pressureAfter, double a, double noise)
    {
        const double target = 0.1;
        var b = Math.Sqrt(2 * theta * a);
        var y = Math.Sqrt(volume);
        var g = ScrBarostat.Drive(y, volume, pressure, target, theta);
        Assert.Equal(ProposalStatus.Valid, ScrBarostat.Propose(y, theta, a, b, g, noise, out var p, out _));
        var gAfter = ScrBarostat.Drive(Math.Sqrt(p.VolumeA3), p.VolumeA3, pressureAfter, target, theta);
        var work = ScrBarostat.Work(p.SqrtVolumeChange, g, gAfter, a, theta, p.LogVolumeChange);
        var back = (-p.SqrtVolumeChange - a * gAfter) / b;
        var reverse = 0.5 * theta * (noise * noise - back * back + p.LogVolumeChange);
        Near.Absolute(reverse, work, 1e-12 * Math.Max(1, Math.Abs(work)), "ΔQ_P");
    }

    /// <summary>提案の失敗の分類 (I20-P P69 の検査の順): 係数・y の不正と y′ ≤ 0 は Undefined、駆動・Δy・V′ の非有限は NonFinite。失敗の値を返す</summary>
    [Fact]
    public void ProposalReportsFailures()
    {
        Assert.Equal(ProposalStatus.Undefined, ScrBarostat.Propose(2, 0, 1, 1, 0, 0, out _, out var invalid));
        Assert.Equal(0.0, invalid);
        Assert.Equal(ProposalStatus.Undefined, ScrBarostat.Propose(2, 1, 1, 0, 0, 0, out _, out _));
        //Assert.Equal(ProposalStatus.Undefined, ScrBarostat.Propose(double.NaN, 1, 1, 1, 0, 0, out _, out _)); // 261216Cl 変更前 (I21-D D76・I21-P P83)
        Assert.Equal(ProposalStatus.NonFinite, ScrBarostat.Propose(double.NaN, 1, 1, 1, 0, 0, out _, out invalid)); // 261216Cl 変更 (I21): 非有限の係数は NonFinite
        Assert.True(double.IsNaN(invalid));
        Assert.Equal(ProposalStatus.NonFinite, ScrBarostat.Propose(2, 1, double.PositiveInfinity, 1, 0, 0, out _, out invalid)); // κΔt があふれた a
        Assert.Equal(double.PositiveInfinity, invalid);
        Assert.Equal(ProposalStatus.Undefined, ScrBarostat.Propose(2, 1, 0, 1, 0, 0, out _, out invalid)); // 4τ_p があふれて 0 に落ちた a
        Assert.Equal(0.0, invalid);
        Assert.Equal(ProposalStatus.NonFinite, ScrBarostat.Propose(2, 1, 1, 1, double.PositiveInfinity, 0, out _, out invalid));
        Assert.Equal(double.PositiveInfinity, invalid);
        Assert.Equal(ProposalStatus.NonFinite, ScrBarostat.Propose(2, 1, 1e300, 1, 1e300, 0, out _, out invalid)); // Δy = ∞
        Assert.Equal(double.PositiveInfinity, invalid);
        Assert.Equal(ProposalStatus.Undefined, ScrBarostat.Propose(2, 1, 1, 1, 0, -2.5, out _, out invalid)); // y′ = −0.5
        Assert.Equal(-0.5, invalid);
        Assert.Equal(ProposalStatus.Undefined, ScrBarostat.Propose(2, 1, 1, 1, 0, -2, out _, out invalid)); // y′ = 0
        Assert.Equal(0.0, invalid);
        Assert.Equal(ProposalStatus.NonFinite, ScrBarostat.Propose(2, 1, 1, 1, 0, 1e300, out _, out invalid)); // V′ = (1e300)² = ∞
        Assert.Equal(double.PositiveInfinity, invalid);
    }

    /// <summary>261216Cl 追加 (I21-D D77・I21-P P81): 提案の体積は y′ = y + Δy の二乗 (y²s³ ではない)。y = 3、Δy = −3 + 2⁻⁵¹ では y′ = 2⁻⁵¹ が正確で V′ = 2⁻¹⁰²、
    /// 1 + Δy/y を経る y²s³ は 44 % ずれる (変異 volume_from_scale)</summary>
    [Fact]
    public void ProposalVolumeUsesTheUpdatedSquareRoot()
    {
        Assert.Equal(ProposalStatus.Valid, ScrBarostat.Propose(3, 1, 0.5, 1, 0, Math.BitIncrement(-3.0), out var proposal, out _));
        Assert.Equal(Math.ScaleB(1.0, -102), proposal.VolumeA3);
    }

    /// <summary>条件の検査 (P₀ は有限なら 0・負も可、τ_p と κ は正で有限) と GPa との往復 (κ の換算の向きを取り違えない。I20-D D61)</summary>
    [Fact]
    public void ConditionsAreValidated()
    {
        Assert.Equal(-1.0, new BarostatConditions(-1, 1, 1).TargetPressureEvPerA3);
        Assert.Equal(0.0, new BarostatConditions(0, 1, 1).TargetPressureEvPerA3);
        Assert.Throws<ArgumentOutOfRangeException>(() => new BarostatConditions(double.NaN, 1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new BarostatConditions(double.PositiveInfinity, 1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new BarostatConditions(0, 0, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new BarostatConditions(0, double.PositiveInfinity, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new BarostatConditions(0, 1, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new BarostatConditions(0, 1, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new BarostatConditions(0, 1, double.NaN));
        // 1 bar = 10⁻⁴ GPa、Ar の入力圧縮率 0.477 GPa⁻¹ (設計書 §2.2)
        var c = new BarostatConditions(1e-4 / PhysicalConstants.EvPerA3ToGPa, 1000, 0.477 * PhysicalConstants.EvPerA3ToGPa);
        Near.Relative(6.241509074460763e-7, c.TargetPressureEvPerA3, 1e-14, "P₀ (eV/Å³)");
        Near.Relative(76.42382544, c.CompressibilityA3PerEv, 1e-9, "κ (Å³/eV)");
        Near.Relative(1e-4, c.TargetPressureEvPerA3 * PhysicalConstants.EvPerA3ToGPa, 1e-15, "P₀ (GPa)");
        Near.Relative(0.477, c.CompressibilityA3PerEv / PhysicalConstants.EvPerA3ToGPa, 1e-15, "κ (1/GPa)");
    }
}
