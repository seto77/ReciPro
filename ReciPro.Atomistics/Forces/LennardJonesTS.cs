using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Numerics;

namespace ReciPro.Atomistics.Forces;

/// <summary>261216Cl 追加: 単一元素の Lennard-Jones (truncated-shifted)。r &lt; r_c で U(r) = 4ε[(σ/r)¹² − (σ/r)⁶] − U_LJ(r_c)、r ≥ r_c で 0。
/// ⚠ エネルギーだけをずらすので、U は r_c で連続、力は不連続 (r_c の直前で F_r = −0.0389994774528 ε/σ、r_c で 0)。末尾補正は無い。
/// 対 i &lt; j は rᵢⱼ = rᵢ − rⱼ の最小像で、q = (σ²/r²)³、q_c = (σ/r_c)⁶ として
/// Uᵢⱼ = 4ε(q − q_c)(q + q_c − 1) (= 4ε[q² − q − q_c² + q_c]。r_c の近くで桁落ちの少ない形)、Wᵢⱼ = 24εq(2q − 1)、Fᵢⱼ = (Wᵢⱼ/r²)rᵢⱼ を i に足し j から引く。
/// 異常の検査の順は、座標の有限性 → 最小像と r² → r² がゼロ・非有限なら異常 → r² ≥ r_c² なら寄与ゼロ → 計算 → 結果の有限性 (codex2 X2-D §3.3)。
/// 261216Cl 追加 (M1d): 「r² がゼロ」は r &lt; <see cref="OverlapDistanceInSigma"/>·σ (重なり) に改めた。
/// 最小像は分率の差の成分ごとの丸めで像の番号 n を決め、変位は元の直交座標の差から格子並進 H·n を引いて作る (一般の最小像の探索 <see cref="Cell.NearestImage"/> は使わない。理由は Evaluate の中の注記)</summary>
public sealed class LennardJonesTS : IForceProvider
{
    /// <summary>261216Cl 追加 (M1d): これより近い二原子は重なり (<see cref="ForceFailureKind.Overlap"/>) として評価を止める距離 (σ 単位)。模型は変えない (LJ の反発で熱的に届くのは 0.7σ ほどより遠い)。
    /// r² == 0 だけでは、回したセルで同じ原子の周期像が丸めで r ≈ 10⁻¹⁵ になり、巨大な有限の力を返していた (同じセルを軸に沿って書けば止まるのに)。
    /// 物理的にありえない接近で止める安全の距離 (0.5σ ほど) は別物で、積分器の側の設定として M2 で実測の後に決める (codex2 I1-P §2.2「近接異常」)</summary>
    public const double OverlapDistanceInSigma = 1e-6;

    /// <summary>261216Cl 追加: LJ の尺度 (σ・ε・m)</summary>
    public LennardJonesScale Scale { get; }

    /// <summary>261216Cl 追加: カットオフ r_c (σ 単位)</summary>
    public double CutoffInSigma { get; }

    /// <summary>261216Cl 追加: カットオフ r_c (Å)</summary>
    public double CutoffA { get; }

    public ForceCapabilities Capabilities { get; } // 261216Cl 追加

    readonly double sigma2, cutoff2, qc, fourEpsilon, twentyFourEpsilon, overlap2; // 261216Cl 変更 (M1d): overlap2 を追加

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
        overlap2 = OverlapDistanceInSigma * OverlapDistanceInSigma * sigma2; // 261216Cl 追加 (M1d)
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
        // 261216Cl 追加 (M1d): 出力の 3 成分どうし、出力と座標の領域の重なりを計算の前に拒む (Clear で座標を消す・3 成分を 1 つの配列へ足す事故。
        // 一部だけ重なるスライスも拾うよう Overlaps で調べる。座標どうしの共有は読むだけなので許す。codex2 I3-D R04・I3-P P05)
        if (fx.Overlaps(fy) || fx.Overlaps(fz) || fy.Overlaps(fz) || Aliases(fx, x, y, z) || Aliases(fy, x, y, z) || Aliases(fz, x, y, z))
            throw new ArgumentException("Force arrays must not overlap each other or the position arrays.", nameof(output));
        if (neighbors.Mode == NeighborMode.Uninitialized) throw new ArgumentException("Neighbor view is not initialized (pass NeighborView.AllPairs).", nameof(neighbors)); // 261216Cl 追加 (M1d): default(NeighborView) で黙って全対に戻らない (codex2 I3-D §4.1)
        if (neighbors.Mode != NeighborMode.AllPairs) throw new NotSupportedException($"Neighbor mode {neighbors.Mode} is not supported yet.");
        if (!(2 * CutoffA < cell.MinHeightA)) throw new ArgumentException($"Cell is too small for the cutoff: 2 r_c = {2 * CutoffA} Å must be less than the smallest plane spacing {cell.MinHeightA} Å.", nameof(input));

        fx.Clear(); fy.Clear(); fz.Clear();
        for (var i = 0; i < n; i++)
            if (!(double.IsFinite(x[i]) && double.IsFinite(y[i]) && double.IsFinite(z[i])))
                throw new ForceEvaluationException(ForceFailureKind.NonFiniteInput, i, -1, !double.IsFinite(x[i]) ? x[i] : !double.IsFinite(y[i]) ? y[i] : z[i], $"Atom {i} has a non-finite position."); // 261216Cl 変更 (M1d): 値は非有限の成分そのもの (±∞ と NaN を区別できる)

        var energy = new CompensatedSum();
        var virial = new CompensatedSum();
        long pairs = 0;
        var aligned = cell.IsAxisAligned;
        double lx = cell.H.M00, ly = cell.H.M11, lz = cell.H.M22;
        double ilx = 1 / lx, ily = 1 / ly, ilz = 1 / lz;
        var h = cell.H; // 261216Cl 追加 (M1d)
        var inverse = cell.InverseH; // 261216Cl 追加 (M1d)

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
                {
                    // 261216Cl 変更 (M1d): 以前は Cell.NearestImage で変位を作り直していたが、直交 → 分率 → 直交の往復の丸めで、周期像でちょうど重なる対が
                    // r ≈ 10⁻¹⁶ の巨大な有限の力になり、r_c ちょうどの対が内側に入った (codex2 I3-D R03・I3-P P01)。一般の探索の例外 (歪みすぎ・大きすぎ) も力の契約の外だった (R06)。
                    // 像の番号は分率の差の成分ごとの丸め n = round(H⁻¹Δr) で足り、変位は元の直交座標の差から格子並進 H·n を引いて作る。
                    // 丸めで足りる理由: 2·r_c < min h なので、r_c の内側に入る像 m があれば各成分 |(H⁻¹Δr)ₖ − mₖ| ≤ r/hₖ < 1/2 (H⁻¹ の第 k 行の長さが 1/hₖ)、つまり m は丸めの像 n。
                    // 丸めの像が r_c の外なら、r_c の内側に像は無い (成分が ½ に近い同点の丸めは、距離が h/2 > r_c の対でしか起きない)。
                    // n = 0 なら差がそのまま残り、格子ベクトル 1 つ分ずれた重なりは厳密に 0 になる。全対・近接リストの作成・力の評価で同じ求め方を使う
                    var ds = inverse * new Vec3d(dx, dy, dz);
                    double n0 = Math.Round(ds.X), n1 = Math.Round(ds.Y), n2 = Math.Round(ds.Z);
                    dx -= h.M00 * n0 + h.M01 * n1 + h.M02 * n2;
                    dy -= h.M10 * n0 + h.M11 * n1 + h.M12 * n2;
                    dz -= h.M20 * n0 + h.M21 * n1 + h.M22 * n2;
                }

                var r2 = dx * dx + dy * dy + dz * dz;
                // 261216Cl 変更 (M1d): 重なりは r² == 0 でなく r < OverlapDistanceInSigma·σ (NaN は比較が偽なので非有限の側へ)
                if (!(r2 >= overlap2 && double.IsFinite(r2)))
                    throw new ForceEvaluationException(double.IsFinite(r2) ? ForceFailureKind.Overlap : ForceFailureKind.NonFiniteResult, i, j, r2,
                        double.IsFinite(r2) ? $"Atoms {i} and {j} overlap (r = {Math.Sqrt(r2)} A)." : $"Distance between atoms {i} and {j} is not finite.");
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
                throw new ForceEvaluationException(ForceFailureKind.NonFiniteResult, i, -1, !double.IsFinite(fx[i]) ? fx[i] : !double.IsFinite(fy[i]) ? fy[i] : fz[i], $"Force on atom {i} is not finite."); // 261216Cl 変更 (M1d)
        return new ForceResult(u, wTotal, pairs);

        // 261216Cl 追加 (M1d): 出力の 1 成分が座標のどれかと領域を共有するか
        static bool Aliases(ReadOnlySpan<double> f, ReadOnlySpan<double> x, ReadOnlySpan<double> y, ReadOnlySpan<double> z) => f.Overlaps(x) || f.Overlaps(y) || f.Overlaps(z);
    }
}
