using ReciPro.Atomistics.Forces;
using ReciPro.Atomistics.Model;

namespace ReciPro.Atomistics.Tests.Fixtures;

/// <summary>261216Cl 追加 (M2c): 試験用の Einstein 模型。各原子を自分の基準点 rᵢ⁰ へばね定数 k (eV/Å²) でつなぐ: U = ½k Σ‖dᵢ‖²、Fᵢ = −k·dᵢ、
/// dᵢ = rᵢ − rᵢ⁰ − H·round(B·(rᵢ − rᵢ⁰)) (基準点からの最小像の変位。変位がセルの半分より十分小さい範囲で使う)。
/// 各原子は独立の調和振動子 (ω = √(k/(C·m))) なので、積分の精度を解析解・velocity Verlet の離散の厳密解と直接比べられる。
/// 外からつなぐので運動量は保存しない。W は体積の微分と整合しない (外場) ので返さない。近接情報は要らない (渡された近接情報は見ない)</summary>
internal sealed class EinsteinTether(double springEvPerA2, Vec3d[] anchorsA) : IForceProvider
{
    public ForceCapabilities Capabilities { get; } = new(NeighborRequirement.None, CellChangeSupport.FixedOnly, VirialKind.Unavailable, null);

    public ForceResult Evaluate(in ForceInput input, in NeighborView neighbors, ForceOutput output)
    {
        var (h, inverse) = (input.Cell.H, input.Cell.InverseH);
        var energy = 0.0;
        for (var i = 0; i < input.X.Length; i++)
        {
            var d = new Vec3d(input.X[i], input.Y[i], input.Z[i]) - anchorsA[i];
            var s = inverse * d;
            d -= h * new Vec3d(Math.Round(s.X), Math.Round(s.Y), Math.Round(s.Z));
            (output.Fx[i], output.Fy[i], output.Fz[i]) = (-springEvPerA2 * d.X, -springEvPerA2 * d.Y, -springEvPerA2 * d.Z);
            energy += 0.5 * springEvPerA2 * d.LengthSquared;
        }
        return new ForceResult(energy, null, 0);
    }
}

/// <summary>261216Cl 追加 (M2c): 力の無い粒子 (U = 0、W = 0、F = 0)。折り返しと整数の像の試験用 (等速で面を何度も横切る)</summary>
internal sealed class FreeParticles : IForceProvider
{
    public ForceCapabilities Capabilities { get; } = new(NeighborRequirement.None, CellChangeSupport.General, VirialKind.ExtensiveEnergyConsistent, null);

    public ForceResult Evaluate(in ForceInput input, in NeighborView neighbors, ForceOutput output)
    {
        output.Fx.Clear(); output.Fy.Clear(); output.Fz.Clear();
        return new ForceResult(0, 0, 0);
    }
}

/// <summary>261216Cl 追加 (M2c): 指定した回 (初期の評価を 0 回目と数える) の評価で例外を投げる包み。投げる回を過ぎたら元の力場のまま (やり直しの試験)</summary>
internal sealed class FailingProvider(IForceProvider inner) : IForceProvider
{
    /// <summary>次に投げる評価の回 (−1 なら投げない)。投げたら −1 に戻す</summary>
    public long FailAt { get; set; } = -1;

    /// <summary>投げる例外を作る (既定は重なりの <see cref="ForceEvaluationException"/>)</summary>
    public Func<Exception> Exception { get; set; } = () => new ForceEvaluationException(ForceFailureKind.Overlap, 3, 7, 0.25, "Injected overlap.");

    /// <summary>評価した回数</summary>
    public long Calls { get; private set; }

    public ForceCapabilities Capabilities => inner.Capabilities;

    public ForceResult Evaluate(in ForceInput input, in NeighborView neighbors, ForceOutput output)
    {
        var call = Calls++;
        if (call == FailAt)
        {
            FailAt = -1;
            output.Fx.Fill(double.NaN); // 例外のときの出力は未定義 (積分器が使わないことを確かめる)
            throw Exception();
        }
        return inner.Evaluate(input, neighbors, output);
    }
}
