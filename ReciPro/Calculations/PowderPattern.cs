using System.Collections.Generic;
using System.Linq;

namespace ReciPro;

/// <summary>261211Cl 追加: 粉末回折のピークの一覧 (面間隔・2θ・相対強度・多重度・寄与する反射)。MCP の道具 powder_pattern とマクロの Crystal.GetPowderPeaks が共に使う
/// (計算は 1 か所。作者 12-11「マクロにも、MCPにも」)。核の SetPlanes (空間群の消滅則で禁制の反射を除く) と SetPeakIntensity (回折の画面の Debye 環と同じ強度の式) を、
/// 結晶の複製で呼ぶ (元の結晶の Plane の一覧を変えない)。
/// 強度は運動学: |F|² × 多重度 × 角度の因子 (X 線は Lorentz–偏光 (1 + cos²2θ)/(sin2θ sinθ)、電子と中性子は 1/(sin2θ sinθ)。電子は環の単位長さ当たりの強度。単色の入射・偏光していない X 線・モノクロメーター無し)、原子変位パラメータを含み、
/// 吸収・優先方位・消衰は含まない。面間隔が等しい (相対 1e-9 以内) 反射は 1 つのピークにまとめ、Laue 群で等価な反射 (Friedel の対を含む) は 1 つの反射にまとめる</summary>
internal static class PowderPattern
{
    /// <summary>1 つのピークに寄与する反射。Hkl は Laue 群 (点群 + 反転) で等価な組の代表、Intensity は最強のピークを 100 とした値 (強度を計算しないときは NaN)</summary>
    public readonly record struct Reflection((int H, int K, int L) Hkl, int Multiplicity, double Intensity);

    /// <summary>1 つのピーク。DNm は面間隔 (nm)、TwoThetaRad は回折角 2θ (rad)、Intensity は最強のピークを 100 とした値 (強度を計算しないときは NaN)</summary>
    public readonly record struct Peak(double DNm, double TwoThetaRad, double Intensity, Reflection[] Reflections)
    {
        public int Multiplicity => Reflections.Sum(r => r.Multiplicity);
    }

    /// <summary>計算の結果。Truncated は反射の数が上限 <see cref="MaxPlanes"/> に届いて面間隔の小さい側を打ち切ったか (そのとき DMinReachedNm まで)。
    /// DMinNm は実際に使った d の下限 (λ/2 より上)。AnomalousApplied は X 線の異常分散を入れたか。ZeroIntensityDropped は強度が最強のピークの 1e-6 倍未満で除いたピークの数</summary>
    public readonly record struct Result(List<Peak> Peaks, bool Truncated, double DMinReachedNm, double DMinNm, bool AnomalousApplied, int ZeroIntensityDropped);

    /// <summary>数える反射 (Laue 群でなく点群で等価な組の代表) の上限</summary>
    public const int MaxPlanes = 20000;

    /// <summary>強度を 0 とみなす閾値 (最強のピークに対する比)。回折の画面の Debye 環と同じ</summary>
    public const double ZeroIntensity = 1e-6;

    /// <summary>面間隔の下限 (nm)。散乱因子の当てはめの範囲 s = sinθ/λ ≤ 6 Å⁻¹ (<see cref="CrystalGeometry.MaxS"/>) に対応する d = 1/12 Å</summary>
    public const double MinDNm = 0.1 / (2 * CrystalGeometry.MaxS);

    /// <summary>波長の下限 (nm) = 0.001 Å (角度の因子の桁あふれを避ける。3 MV の電子でも 0.0036 Å)</summary>
    public const double MinLambdaNm = 1e-4;

    /// <summary>X 線の既定の波長 (nm): Cu Kα1 (核の特性 X 線の表)</summary>
    public static double CuKa1Nm => AtomStatic.CharacteristicXrayWavelength(29, XrayLine.Ka1) / 10;

    /// <summary>範囲の内側 (|g| < 1/dMax) の格子点の数の上限。核の SetPlanes は範囲の内側も列挙するので、大きな単位胞で d の上限を小さくすると重い (codex 査読)</summary>
    public const double MaxPointsInside = 2e6;

    /// <summary>粉末回折のピークを面間隔の大きい順に返す。範囲 dMinNm ≤ d ≤ dMaxNm は両端を含む (相対 1e-9)。d の下限は 2θ < 180° になるよう λ/2 より上に上げる (返す <see cref="Result.DMinNm"/>)。
    /// 強度を計算する X 線と電子では、d が <see cref="MinDNm"/> (散乱因子の当てはめの範囲) より小さければ誤り。中性子 (散乱長は s によらない) と位置だけの計算には掛けない。
    /// 反射の数が上限に届いたら、末尾のピーク (等価な反射が欠けているかもしれない) を除き、そこまでで打ち切る (Truncated)。
    /// intensities が false なら位置・指数・多重度だけ (強度は NaN、強度 0 のピークも除かない)。原子が無い結晶・散乱の全く無い結晶でも位置だけ</summary>
    public static Result Compute(Crystal crystal, WaveSource source, double lambdaNm, double dMinNm, double dMaxNm = double.PositiveInfinity, bool anomalousDispersion = true, bool intensities = true)
    {
        if (!(lambdaNm >= MinLambdaNm) || !double.IsFinite(lambdaNm)) throw new ArgumentException($"The wavelength must be at least {MinLambdaNm * 10} angstroms.");
        if (double.IsNaN(dMinNm) || double.IsNaN(dMaxNm)) throw new ArgumentException("The d-spacing range must be numbers.");
        dMinNm = Math.Max(dMinNm, lambdaNm / 2 * (1 + 1e-9)); // 2θ = 180° (sin 2θ = 0) は除く
        if (intensities && source != WaveSource.Neutron && dMinNm < MinDNm * (1 - 1e-12))
            throw new ArgumentException($"The smallest d-spacing must be at least {MinDNm * 10:0.####} angstroms for X-ray and electron intensities (sin(theta)/lambda up to {CrystalGeometry.MaxS} 1/angstrom, the range of the scattering-factor fits).");
        if (!(dMaxNm >= dMinNm)) throw new ArgumentException("The range is empty: the largest d-spacing is below the smallest (or below lambda/2).");
        var inside = 4.0 / 3 * Math.PI * Math.Pow(1 / dMaxNm, 3) * crystal.Volume;
        if (inside > MaxPointsInside)
            throw new ArgumentException($"The largest d-spacing is too small for this cell (about {inside:0.#e0} lattice points would be counted inside it). Raise it.");

        var c = (Crystal)crystal.Clone();
        c.Plane = null; // 複製は元の一覧を共有している。SetPlanes が元の設定を引き継がないように切る
        c.SetPlanes(dMaxNm * (1 + 1e-9), Math.Max(dMinNm * (1 - 1e-9), lambdaNm / 2 * (1 + 1e-10)), excludeEquivalentPlane: true, excludeForbiddenPlane: true, excludeSameDistance: false, combineAdjacentPeak: false,
            HorizontalAxis.d, 0, lambdaNm, MaxPlanes); // 核は両端を開区間で扱うので、相対 1e-9 だけ広げて両端を含める
        var sorted = (c.Plane ?? []).OrderByDescending(p => p.d).ToList();
        var truncated = sorted.Count >= MaxPlanes;
        if (truncated)
        {
            var cut = sorted[^1].d; // 打ち切りの位置の組は欠けているかもしれないので、組ごと除く
            sorted.RemoveAll(p => p.d <= cut * (1 + 1e-9));
        }
        c.Plane = sorted;
        intensities &= c.Atoms is { Length: > 0 } && sorted.Count > 0;
        var energyKeV = source == WaveSource.Xray ? UniversalConstants.Convert.WavelengthToXrayEnergy(lambdaNm) / 1000 : double.NaN;
        if (intensities)
            c.SetPeakIntensity(source, WaveColor.Monochrome, lambdaNm, null, energyKeV, anomalousDispersion);
        var anomalous = intensities && anomalousDispersion && source == WaveSource.Xray && Xraylib.Enabled;

        // 面間隔の等しい反射を 1 つのピークに、その中で Laue 群で等価な反射 (SetPlanes は点群で数えるので、極性の結晶では Friedel の対が別の代表になる) を 1 つに
        var raw = new List<(double D, List<(Reflection R, double Raw)> Refl)>();
        foreach (var p in sorted)
        {
            if (raw.Count == 0 || Math.Abs(raw[^1].D - p.d) > 1e-9 * p.d) raw.Add((p.d, []));
            var key = SymmetryStatic.GenerateEquivalentPlanes((p.h, p.k, p.l), c.Symmetry, addInversionCenter: true, sort: true)[0];
            var list = raw[^1].Refl;
            var i = list.FindIndex(x => x.R.Hkl == key);
            var multi = p.Multi[0];
            var rawI = intensities ? p.RawIntensity : double.NaN;
            if (i < 0) list.Add((new Reflection(key, multi, double.NaN), rawI));
            else list[i] = (list[i].R with { Multiplicity = list[i].R.Multiplicity + multi }, list[i].Raw + rawI);
        }

        var max = intensities && raw.Count > 0 ? raw.Max(x => x.Refl.Sum(r => r.Raw)) : double.NaN;
        if (!(max > 0) || !double.IsFinite(max)) intensities = false; // 全部 0 (原子の占有が 0 など)
        var peaks = new List<Peak>(raw.Count);
        var dropped = 0;
        foreach (var (d, refl) in raw)
        {
            var sum = intensities ? refl.Sum(r => r.Raw) / max * 100 : double.NaN;
            if (intensities && sum < ZeroIntensity * 100) { dropped++; continue; }
            var rs = refl.Select(r => r.R with { Intensity = intensities ? r.Raw / max * 100 : double.NaN })
                .OrderByDescending(r => intensities ? r.Intensity : 0).ThenByDescending(r => r.Multiplicity).ToArray();
            peaks.Add(new Peak(d, 2 * Math.Asin(Math.Min(1, lambdaNm / 2 / d)), sum, rs));
        }
        return new Result(peaks, truncated, truncated && sorted.Count > 0 ? sorted[^1].d : dMinNm, dMinNm, anomalous && intensities, dropped);
    }
}
