using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Numerics;

namespace ReciPro.Atomistics.Dynamics;

/// <summary>261216Cl 追加 (M3): Maxwell–Boltzmann の初期速度 (codex2 I1-P §6)</summary>
public static class InitialVelocities
{
    /// <summary>261216Cl 追加 (M3): 原子の順に x・y・z の成分を vᵢ = √(k_B·T₀/(C·mᵢ))·Z で引く (random は系列 <see cref="RandomStreams.InitialVelocity"/> を想定し、呼び出し側の値を進める)。
    /// removeCenterOfMass (既定 true) なら質量で重みを付けた平均速度を引く (周期境界なので角運動量は除かない)。
    /// exactTemperature (既定 false) なら最後に一様な倍率で 2K/(f·k_B) = T₀ にする (f の既定 −1 は、重心を引くなら 3N − 3、引かないなら 3N)。
    /// T₀ = 0 なら全 0 (乱数を消費しない)。N = 1 で重心を引くと速度が必ず 0 なので、T₀ &gt; 0 なら ArgumentException。
    /// 引数はすべて乱数を引く前に検査する。乱数は内部の写しで引き、成功したときだけ呼び出し側へ戻す (例外のときは random は進まず、速度の出力は未定義。I16-D D42)。
    /// exactTemperature は乱数の消費数を変えない (3N 個の正規乱数)</summary>
    public static void Generate(Span<Vec3d> velocitiesAPerFs, ReadOnlySpan<double> massesU, double temperatureK, ref RandomStream random,
        bool removeCenterOfMass = true, bool exactTemperature = false, int degreesOfFreedom = -1)
    {
        var n = velocitiesAPerFs.Length;
        if (massesU.Length != n) throw new ArgumentException($"Masses have {massesU.Length} atoms, velocities {n}.", nameof(massesU));
        if (!(double.IsFinite(temperatureK) && temperatureK >= 0)) throw new ArgumentOutOfRangeException(nameof(temperatureK), temperatureK, "Temperature must be non-negative and finite.");
        for (var i = 0; i < n; i++)
            if (!(double.IsFinite(massesU[i]) && massesU[i] > 0)) throw new ArgumentOutOfRangeException(nameof(massesU), massesU[i], $"Mass of atom {i} must be positive and finite.");
        var maxDegrees = (int)Math.Min(int.MaxValue, 3L * n);
        if (degreesOfFreedom == -1) degreesOfFreedom = removeCenterOfMass ? maxDegrees - 3 : maxDegrees;
        if (degreesOfFreedom < 1 || degreesOfFreedom > maxDegrees)
            throw new ArgumentOutOfRangeException(nameof(degreesOfFreedom), degreesOfFreedom, $"Degrees of freedom must be between 1 and 3N = {maxDegrees}.");
        if (removeCenterOfMass && n == 1 && temperatureK > 0)
            throw new ArgumentException("A single atom has no velocity left after removing the center-of-mass motion (pass removeCenterOfMass: false).", nameof(velocitiesAPerFs));
        if (temperatureK == 0)
        {
            velocitiesAPerFs.Clear();
            return;
        }

        var theta = PhysicalConstants.BoltzmannEvPerK * temperatureK / PhysicalConstants.MassVelocityToEv; // k_B·T₀/C (Å²/fs² · u)
        var local = random;
        for (var i = 0; i < n; i++)
        {
            var sigma = Math.Sqrt(theta / massesU[i]);
            var x = local.NextNormal();
            var y = local.NextNormal();
            var z = local.NextNormal();
            velocitiesAPerFs[i] = new Vec3d(sigma * x, sigma * y, sigma * z);
        }

        if (removeCenterOfMass)
        {
            CompensatedSum px = new(), py = new(), pz = new(), mass = new();
            for (var i = 0; i < n; i++)
            {
                var (m, v) = (massesU[i], velocitiesAPerFs[i]);
                px.Add(m * v.X);
                py.Add(m * v.Y);
                pz.Add(m * v.Z);
                mass.Add(m);
            }
            var center = new Vec3d(px.Value / mass.Value, py.Value / mass.Value, pz.Value / mass.Value);
            for (var i = 0; i < n; i++) velocitiesAPerFs[i] -= center;
        }

        if (exactTemperature)
        {
            var twice = new CompensatedSum();
            for (var i = 0; i < n; i++) twice.Add(massesU[i] * velocitiesAPerFs[i].LengthSquared);
            var kinetic = 0.5 * PhysicalConstants.MassVelocityToEv * twice.Value;
            var target = 0.5 * degreesOfFreedom * PhysicalConstants.BoltzmannEvPerK * temperatureK;
            if (!(kinetic > 0)) throw new InvalidOperationException("Velocities are all zero after removing the center-of-mass motion, so the temperature cannot be set.");
            var scale = Math.Sqrt(target) / Math.Sqrt(kinetic);
            for (var i = 0; i < n; i++) velocitiesAPerFs[i] *= scale;
        }
        random = local;
    }
}
