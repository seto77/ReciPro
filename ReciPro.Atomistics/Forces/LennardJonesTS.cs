using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Numerics;

namespace ReciPro.Atomistics.Forces;

/// <summary>261216Cl 追加: 単一元素の Lennard-Jones (truncated-shifted)。r &lt; r_c で U(r) = 4ε[(σ/r)¹² − (σ/r)⁶] − U_LJ(r_c)、r ≥ r_c で 0。
/// ⚠ エネルギーだけをずらすので、U は r_c で連続、力は不連続 (r_c の直前で F_r = −0.0389994774528 ε/σ、r_c で 0)。末尾補正は無い。
/// 対 i &lt; j は rᵢⱼ = rᵢ − rⱼ の最小像で、q = (σ²/r²)³、q_c = (σ/r_c)⁶ として
/// Uᵢⱼ = 4ε(q − q_c)(q + q_c − 1) (= 4ε[q² − q − q_c² + q_c]。r_c の近くで桁落ちの少ない形)、Wᵢⱼ = 24εq(2q − 1)、Fᵢⱼ = (Wᵢⱼ/r²)rᵢⱼ を i に足し j から引く。
/// 異常の検査の順は、座標の有限性 → 最小像と r² → r² がゼロ・非有限なら異常 → r² ≥ r_c² なら寄与ゼロ → 計算 → 結果の有限性 (codex2 X2-D §3.3)</summary>
public sealed class LennardJonesTS : IForceProvider
{
    /// <summary>LJ の尺度 (σ・ε・m)</summary>
    public LennardJonesScale Scale { get; }

    /// <summary>カットオフ r_c (σ 単位)</summary>
    public double CutoffInSigma { get; }

    /// <summary>カットオフ r_c (Å)</summary>
    public double CutoffA { get; }

    public ForceCapabilities Capabilities { get; }

    readonly double sigma2, cutoff2, qc, fourEpsilon, twentyFourEpsilon;

    /// <summary>261216Cl 追加: 既定は r_c = 2.5σ (MD Sandbox の LJ 結晶)</summary>
    public LennardJonesTS(LennardJonesScale scale, double cutoffInSigma = 2.5)
    {
        ArgumentNullException.ThrowIfNull(scale);
        if (!(double.IsFinite(cutoffInSigma) && cutoffInSigma > 1)) throw new ArgumentOutOfRangeException(nameof(cutoffInSigma), cutoffInSigma, "Cutoff must be finite and larger than σ.");
        (Scale, CutoffInSigma, CutoffA) = (scale, cutoffInSigma, cutoffInSigma * scale.SigmaA);
        sigma2 = scale.SigmaA * scale.SigmaA;
        cutoff2 = CutoffA * CutoffA;
        var s2c = sigma2 / cutoff2;
        qc = s2c * s2c * s2c;
        fourEpsilon = 4 * scale.EpsilonEv;
        twentyFourEpsilon = 24 * scale.EpsilonEv;
        Capabilities = new ForceCapabilities(NeighborRequirement.DynamicPairs, CellChangeSupport.General, VirialKind.ExtensiveEnergyConsistent, CutoffA);
    }

    /// <summary>261216Cl 追加: 全対の評価。セルは 2·r_c &lt; min h (どの対も r_c の内側に入る周期像は高々 1 つ) を満たさねばならない</summary>
    public ForceResult Evaluate(in ForceInput input, in NeighborView neighbors, ForceOutput output)
    {
        var cell = input.Cell ?? throw new ArgumentNullException(nameof(input), "Cell is null.");
        ReadOnlySpan<double> x = input.X, y = input.Y, z = input.Z;
        Span<double> fx = output.Fx, fy = output.Fy, fz = output.Fz;
        var n = x.Length;
        if (y.Length != n || z.Length != n || fx.Length != n || fy.Length != n || fz.Length != n) throw new ArgumentException("Position and force arrays must have the same length.", nameof(output));
        if (neighbors.Mode != NeighborMode.AllPairs) throw new NotSupportedException($"Neighbor mode {neighbors.Mode} is not supported yet.");
        if (!(2 * CutoffA < cell.MinHeightA)) throw new ArgumentException($"Cell is too small for the cutoff: 2 r_c = {2 * CutoffA} Å must be less than the smallest plane spacing {cell.MinHeightA} Å.", nameof(input));

        fx.Clear(); fy.Clear(); fz.Clear();
        for (var i = 0; i < n; i++)
            if (!(double.IsFinite(x[i]) && double.IsFinite(y[i]) && double.IsFinite(z[i])))
                throw new ForceEvaluationException(ForceFailureKind.NonFiniteInput, i, -1, double.NaN, $"Atom {i} has a non-finite position.");

        var energy = new CompensatedSum();
        var virial = new CompensatedSum();
        long pairs = 0;
        var aligned = cell.IsAxisAligned;
        double lx = cell.H.M00, ly = cell.H.M11, lz = cell.H.M22;
        double ilx = 1 / lx, ily = 1 / ly, ilz = 1 / lz;

        for (var i = 0; i < n; i++)
        {
            double xi = x[i], yi = y[i], zi = z[i], fxi = 0, fyi = 0, fzi = 0;
            for (var j = i + 1; j < n; j++)
            {
                double dx = xi - x[j], dy = yi - y[j], dz = zi - z[j];
                if (aligned)
                {
                    dx -= lx * Math.Round(dx * ilx);
                    dy -= ly * Math.Round(dy * ily);
                    dz -= lz * Math.Round(dz * ilz);
                }
                else
                    (dx, dy, dz) = cell.NearestImage(cell.InverseH * new Vec3d(dx, dy, dz)).DisplacementA;

                var r2 = dx * dx + dy * dy + dz * dz;
                if (!(r2 > 0 && double.IsFinite(r2)))
                    throw new ForceEvaluationException(r2 == 0 ? ForceFailureKind.Overlap : ForceFailureKind.NonFiniteResult, i, j, r2,
                        r2 == 0 ? $"Atoms {i} and {j} overlap." : $"Distance between atoms {i} and {j} is not finite.");
                if (r2 >= cutoff2)
                    continue;

                var invR2 = 1 / r2;
                var s2 = sigma2 * invR2;
                var q = s2 * s2 * s2;
                energy.Add(fourEpsilon * ((q - qc) * (q + qc - 1)));
                var w = twentyFourEpsilon * q * (2 * q - 1);
                virial.Add(w);
                var f = w * invR2;
                fxi += f * dx; fyi += f * dy; fzi += f * dz;
                fx[j] -= f * dx; fy[j] -= f * dy; fz[j] -= f * dz;
                pairs++;
            }
            fx[i] += fxi; fy[i] += fyi; fz[i] += fzi;
        }

        var u = energy.Value;
        var wTotal = virial.Value;
        if (!(double.IsFinite(u) && double.IsFinite(wTotal)))
            throw new ForceEvaluationException(ForceFailureKind.NonFiniteResult, -1, -1, double.IsFinite(u) ? wTotal : u, "Potential energy or virial is not finite.");
        for (var i = 0; i < n; i++)
            if (!(double.IsFinite(fx[i]) && double.IsFinite(fy[i]) && double.IsFinite(fz[i])))
                throw new ForceEvaluationException(ForceFailureKind.NonFiniteResult, i, -1, double.NaN, $"Force on atom {i} is not finite.");
        return new ForceResult(u, wTotal, pairs);
    }
}
