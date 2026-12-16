using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Numerics;
using System.Runtime.InteropServices;

namespace ReciPro.Atomistics.Dynamics;

/// <summary>261216Cl 追加 (M3): Maxwell–Boltzmann の初期速度 (codex2 I1-P §6)</summary>
public static class InitialVelocities
{
    /// <summary>261216Cl 追加 (M3): 原子の順に x・y・z の成分を vᵢ = √(k_B·T₀/(C·mᵢ))·Z で引く (random は系列 <see cref="RandomStreams.InitialVelocity"/> を想定し、呼び出し側の値を進める)。
    /// removeCenterOfMass (既定 true) なら質量で重みを付けた平均速度を引く (周期境界なので角運動量は除かない)。
    /// exactTemperature (既定 false) なら最後に一様な倍率で 2K/(f·k_B) = T₀ にする (f の既定 −1 は、重心を引くなら 3N − 3、引かないなら 3N)。
    /// T₀ = 0 なら全 0 (乱数を消費しない)。N = 1 で重心を引くと速度が必ず 0 なので、T₀ &gt; 0 なら ArgumentException。
    /// 引数はすべて乱数を引く前に検査する。乱数は内部の写しで引き、成功したときだけ呼び出し側へ戻す (例外のときは random は進まず、速度の出力は未定義。I16-D D42)。
    /// exactTemperature は乱数の消費数を変えない (3N 個の正規乱数)。
    /// 261216Cl 追加 (I17-D D46・P P56・D D48): f は 1 以上 (既定の 3N − 3 は 2 原子以上が要る。N = 1 で重心を引く既定の f は T₀ = 0 でも拒む)。
    /// 速度と質量の記憶領域が重なれば ArgumentException。生成した速度は確定の前に検査する (全成分が有限、K が正の正規数、重心を引いたなら全運動量の無次元残差が
    /// <see cref="EnsembleStepper.MomentumResidualLimit"/> 以下、exactTemperature なら速度から求め直した K が目標と相対 <see cref="EnsembleStepper.ThermostatRescaleTolerance"/> 以内)。
    /// 極端な質量・温度でこれを満たせなければ InvalidOperationException (乱数は進まない)</summary>
    public static void Generate(Span<Vec3d> velocitiesAPerFs, ReadOnlySpan<double> massesU, double temperatureK, ref RandomStream random,
        bool removeCenterOfMass = true, bool exactTemperature = false, int degreesOfFreedom = -1)
    {
        var n = velocitiesAPerFs.Length;
        if (massesU.Length != n) throw new ArgumentException($"Masses have {massesU.Length} atoms, velocities {n}.", nameof(massesU));
        // 261216Cl 追加 (I17-D D46・P P56): 重なると速度を書くたびに後の原子の質量が変わる
        if (MemoryMarshal.AsBytes(velocitiesAPerFs).Overlaps(MemoryMarshal.AsBytes(massesU)))
            throw new ArgumentException("Velocities and masses must not share memory.", nameof(velocitiesAPerFs));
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
            //var sigma = Math.Sqrt(theta / massesU[i]); // 261216Cl 変更前 (I18-P P64)
            // 261216Cl 変更 (I18-D D55・P P64): 分散 θ/mᵢ (平方根の前) が正の正規数であることを原子ごとに求める。一部の原子だけ 0 に落ちる・非正規数になると、
            // ほかの原子が K を持つので最後の K の検査を通り、相対運動が消える・速度の二乗が温度合わせの前後で同じように丸まって 24 % ずれても見えない
            var variance = theta / massesU[i];
            if (!(double.IsNormal(variance) && variance > 0))
                throw new InvalidOperationException($"Velocity variance {variance} (A/fs)^2 of atom {i} is not a positive normal number at {temperatureK} K and mass {massesU[i]} u.");
            var sigma = Math.Sqrt(variance);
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

        double target = 0; // 261216Cl 追加 (I17-D D46): exactTemperature の目標 K (最後の検査でも使う)
        if (exactTemperature)
        {
            var twice = new CompensatedSum();
            for (var i = 0; i < n; i++) twice.Add(massesU[i] * velocitiesAPerFs[i].LengthSquared);
            var kinetic = 0.5 * PhysicalConstants.MassVelocityToEv * twice.Value;
            target = 0.5 * degreesOfFreedom * PhysicalConstants.BoltzmannEvPerK * temperatureK;
            //if (!(kinetic > 0)) throw new InvalidOperationException("Velocities are all zero after removing the center-of-mass motion, so the temperature cannot be set."); // 261216Cl 変更前 (I18-P P67: NaN も、重心を引かない場合もこの文だった)
            if (!(kinetic > 0)) throw new InvalidOperationException($"Kinetic energy {kinetic} eV before setting the temperature is not positive and finite, so the temperature cannot be set.");
            var scale = Math.Sqrt(target) / Math.Sqrt(kinetic);
            for (var i = 0; i < n; i++) velocitiesAPerFs[i] *= scale;
        }

        // 261216Cl 追加 (I17-D D46・P P56): 確定の前に、生成した速度そのものを検査する。総質量・重心のあふれ、速度の二乗のあふれ (分散は正規数でも m が非正規数なら)、非有限の速度は
        // どれも K = (C/2)Σmᵢ‖vᵢ‖² (項はすべて非負) を 0・非有限にするので、K が正の正規数かの 1 つで捕まえる。加えて exactTemperature の一致と、極端な質量比で残る重心
        // (原子ごとの分散のアンダーフローは上の分散の検査が受ける。I18-P P64)
        var final = new CompensatedSum();
        double peak = 0;
        for (var i = 0; i < n; i++)
        {
            var (m, v) = (massesU[i], velocitiesAPerFs[i]);
            final.Add(m * v.LengthSquared);
            peak = Math.Max(peak, m * Math.Max(Math.Abs(v.X), Math.Max(Math.Abs(v.Y), Math.Abs(v.Z))));
        }
        var kineticFinal = 0.5 * PhysicalConstants.MassVelocityToEv * final.Value;
        if (!(double.IsNormal(kineticFinal) && kineticFinal > 0))
            throw new InvalidOperationException($"Kinetic energy {kineticFinal} eV of the generated velocities is zero, subnormal or not finite.");
        if (exactTemperature && !(Math.Abs(kineticFinal - target) <= EnsembleStepper.ThermostatRescaleTolerance * Math.Max(kineticFinal, target)))
            throw new InvalidOperationException($"Kinetic energy {kineticFinal} eV of the generated velocities does not match the target {target} eV (precision lost).");
        if (removeCenterOfMass)
        {
            // EnsembleStepper のコンストラクタと同じ検査 (運動量を最大の |mᵢvᵢ| で割ってから二乗する)
            double qx = 0, qy = 0, qz = 0, norm = 0;
            for (var i = 0; i < n && peak > 0; i++)
            {
                var (m, v) = (massesU[i], velocitiesAPerFs[i]);
                double ax = m * v.X / peak, ay = m * v.Y / peak, az = m * v.Z / peak;
                (qx, qy, qz, norm) = (qx + ax, qy + ay, qz + az, norm + ax * ax + ay * ay + az * az);
            }
            if (!(peak > 0 && Math.Sqrt(qx * qx + qy * qy + qz * qz) <= EnsembleStepper.MomentumResidualLimit * Math.Sqrt(norm)))
                throw new InvalidOperationException("Center-of-mass motion could not be removed to the precision the stepper checks (masses too different in scale).");
        }
        random = local;
    }
}
