using System.Drawing;
using System.Linq;
using System.Threading;

namespace ReciPro;

/// <summary>261211Cl 追加: HRTEM の像と対物レンズの光学の量。MCP の道具 simulate_hrtem、画面 (FormImageSimulator の Scherzer・焦点ぶれ) とマクロ (HRTEM の関数) が共に使う
/// (計算は 1 か所。作者 12-11「マクロにも、MCPにも」)。像は核の <see cref="BetheMethod.GetHRTEMImage"/> (Bloch 波法の出射波 + 対物レンズの伝達関数、部分コヒーレンスは
/// 準コヒーレント (線形像) か TCC)。位相 χ(q) = πλq²(Cs λ² q²/2 + Δf) の符号の取り決めは核と同じで、Δf < 0 が不足焦点 (Scherzer は Δf = −√(4/3 Cs λ))</summary>
internal static class HrtemImaging
{
    /// <summary>Scherzer デフォーカス (nm)。Cs > 0 なら −√(4/3 Cs λ) (不足焦点)、Cs < 0 なら +√(4/3 |Cs| λ)。画面の Scherzer と同じ式</summary>
    public static double ScherzerNm(double csNm, double lambdaNm) => csNm > 0 ? -Math.Sqrt(4.0 / 3.0 * csNm * lambdaNm) : Math.Sqrt(4.0 / 3.0 * -csNm * lambdaNm);

    /// <summary>焦点ぶれ Δ = Cc σ_V / V (nm)。σ_V は加速電圧の揺らぎの標準偏差 (FWHM / 2√(2 ln 2))。画面の Delta と同じ式</summary>
    public static double FocusSpreadNm(double ccNm, double energySpreadFwhmKv, double kv) => ccNm * (energySpreadFwhmKv / 2 / Math.Sqrt(2 * Math.Log(2))) / kv;

    /// <summary>Scherzer の点分解能 (nm) = 0.66 Cs^¼ λ^¾ (Cs = 0 なら NaN)</summary>
    public static double PointResolutionNm(double csNm, double lambdaNm) => csNm != 0 ? 0.66 * Math.Pow(Math.Abs(csNm), 0.25) * Math.Pow(lambdaNm, 0.75) : double.NaN;

    /// <summary>情報限界 (nm): 時間的コヒーレンスの包絡 exp(−π²λ²Δ²q⁴/2) (核と同じ式) が e⁻² に落ちる q の逆数 = √(πλΔ/2) (Δ = 0 なら NaN)</summary>
    public static double InformationLimitNm(double focusSpreadNm, double lambdaNm) => focusSpreadNm > 0 ? Math.Sqrt(Math.PI * lambdaNm * focusSpreadNm / 2) : double.NaN;

    /// <summary>HRTEM の条件。長さは nm、角度は rad (絞りの半角 = ∞ で開放)、Cs と Cc は nm、ΔV は FWHM (kV)</summary>
    public sealed record Settings(int Beams, double VoltageKv, double CsNm, double CcNm, double EnergySpreadFwhmKv, double BetaRad, double ApertureRad,
        double[] ThicknessesNm, double[] DefocusesNm, int Pixels, double PixelNm, bool QuasiCoherent);

    // /// <summary>像。Images[厚さ][デフォーカス][行 × 幅 + 列] は入射を 1 とした強度 (行 0 が上 = +Y)。BeamsInAperture は絞りを通るビームの数</summary>
    // public sealed record Result(double[][][] Images, int BeamsInAperture, int BeamsUsed);
    // 
    // /// <summary>結晶の向き rotation (結晶 → 画面) で HRTEM の像を計算する。結晶は書き換える (RotationMatrix)。画面の SimulateHRTEM と同じ手順 (絞りを通るビームが 2 本未満なら誤り)</summary>
    // public static Result Simulate(Crystal crystal, Matrix3D rotation, Settings s)
    // {
    //     if (s.ThicknessesNm is not { Length: > 0 } || s.DefocusesNm is not { Length: > 0 }) throw new ArgumentException("Give at least one thickness and one defocus.");
    //     crystal.RotationMatrix = new Matrix3D(rotation); // 像の原点 (投影した単位胞の中心) は結晶の向きで決まる (画面と同じ)
    //     var bethe = new BetheMethod(crystal);
    //     var beams = bethe.GetDifractedBeamAmpriltudes(s.Beams, s.VoltageKv, crystal.RotationMatrix, s.ThicknessesNm[0]);
    //     var inside = BetheMethod.ExtractInsideBeams(beams, s.VoltageKv, s.ApertureRad, 0, 0).Length;
    //     if (inside < 2)
    //         throw new ArgumentException($"Only {inside} beam(s) pass the objective aperture; at least two are needed for lattice fringes. Open the aperture.");
    //     bethe.GetHRTEMImage(s.Beams, s.VoltageKv, crystal.RotationMatrix, (s.ApertureRad, 0, 0), new Size(s.Pixels, s.Pixels), s.PixelNm, s.CsNm, s.BetaRad,
    //         FocusSpreadNm(s.CcNm, s.EnergySpreadFwhmKv, s.VoltageKv), s.ThicknessesNm, s.DefocusesNm, s.QuasiCoherent, native: true);
    //     var images = bethe.ResultHRTEM.Image;
    //     if (images.Any(t => t.Any(d => d.Any(v => !double.IsFinite(v)))))
    //         throw new InvalidOperationException("HRTEM: some image values are not finite.");
    //     return new Result(images, inside, beams.Length);
    // }

    /// <summary>261211Cl 変更 (codex 査読): 像と、像の画素で折り返さずに表せる最大の空間周波数 (絞りを通るビームの差の X・Y の幅、nm⁻¹)。
    /// Images[厚さ][デフォーカス][行 × 幅 + 列] は入射を 1 とした強度 (行 0 が上 = +Y)。BeamsInAperture は絞りを通るビームの数、Terms は画素ごとに足す項の数</summary>
    public sealed record Result(double[][][] Images, int BeamsInAperture, int BeamsUsed, double MaxFrequencyXNmInv, double MaxFrequencyYNmInv, int Terms);

    /// <summary>261211Cl 追加: 仕事量 (画素 × 像 × 項) の上限を超えるとき (Kind = "work")、絞りを通るビームが 2 本未満のとき (Kind = "ApertureRad"、
    /// 開放で基底そのものが 1 本以下なら "Beams") に投げる</summary>
    public sealed class LimitException(string kind, string message) : Exception(message) { public string Kind => kind; }

    /// <summary>結晶の向き rotation (結晶 → 画面) で HRTEM の像を計算する。結晶は書き換える (RotationMatrix)。画面の SimulateHRTEM と同じ手順 (絞りを通るビームが 2 本未満なら誤り)。
    /// 261211Cl 変更 (codex 査読): 画素の並列の本数の上限 maxThreads (0 = 制限なし) と取消 ct を核へ渡す。厚さごとに核を呼び、progress(終えた厚さの数, 厚さの数) を知らせる
    /// (固有値は同じ BetheMethod の中で使い回される)。maxWork は画素 × 像 × 項の上限</summary>
    public static Result Simulate(Crystal crystal, Matrix3D rotation, Settings s, int maxThreads = 0, CancellationToken ct = default, Action<int, int> progress = null, double maxWork = double.PositiveInfinity)
    {
        if (s.ThicknessesNm is not { Length: > 0 } || s.DefocusesNm is not { Length: > 0 }) throw new ArgumentException("Give at least one thickness and one defocus.");
        crystal.RotationMatrix = new Matrix3D(rotation); // 像の原点 (投影した単位胞の中心) は結晶の向きで決まる (画面と同じ)
        var bethe = new BetheMethod(crystal);
        var beams = bethe.GetDifractedBeamAmpriltudes(s.Beams, s.VoltageKv, crystal.RotationMatrix, s.ThicknessesNm[0]); // 出射波 (固有値・異方性の吸収) は核の並列のまま (simulate_saed と同じ)。上限は像の段に掛かる
        ct.ThrowIfCancellationRequested();
        var inside = BetheMethod.ExtractInsideBeams(beams, s.VoltageKv, s.ApertureRad, 0, 0);
        if (inside.Length < 2)
            throw double.IsInfinity(s.ApertureRad)
                ? new LimitException("Beams", $"The beam basis has only {beams.Length} beam(s); at least two are needed for lattice fringes.")
                : new LimitException("ApertureRad", $"Only {inside.Length} beam(s) pass the objective aperture; at least two are needed for lattice fringes. Open the aperture.");
        // 画素ごとに足す項: 線形像は通るビームごと、TCC は通るビームの対の差 g − h ごと (核と同じ数え方)
        var terms = s.QuasiCoherent ? inside.Length
            : inside.SelectMany((g, i) => inside.Skip(i).Select(h => (g.H - h.H, g.K - h.K, g.L - h.L))).Distinct().Count();
        var work = (double)s.Pixels * s.Pixels * s.ThicknessesNm.Length * s.DefocusesNm.Length * terms;
        if (work > maxWork)
            throw new LimitException("work", $"{s.Pixels} x {s.Pixels} pixels x {s.ThicknessesNm.Length * s.DefocusesNm.Length} image(s) x {terms} term(s) per pixel = {work:0.###e0}; at most {maxWork:0.###e0}.");
        var xs = inside.Select(b => b.Vec.X).ToArray();
        var ys = inside.Select(b => b.Vec.Y).ToArray();
        var delta = FocusSpreadNm(s.CcNm, s.EnergySpreadFwhmKv, s.VoltageKv);
        var images = new double[s.ThicknessesNm.Length][][];
        for (int t = 0; t < images.Length; t++)
        {
            ct.ThrowIfCancellationRequested();
            bethe.GetHRTEMImage(s.Beams, s.VoltageKv, crystal.RotationMatrix, (s.ApertureRad, 0, 0), new Size(s.Pixels, s.Pixels), s.PixelNm, s.CsNm, s.BetaRad,
                delta, [s.ThicknessesNm[t]], s.DefocusesNm, s.QuasiCoherent, native: true, maxThreads: maxThreads, cancel: ct);
            images[t] = bethe.ResultHRTEM.Image[0];
            progress?.Invoke(t + 1, images.Length);
        }
        if (images.Any(t => t.Any(d => d.Any(v => !double.IsFinite(v)))))
            throw new ArithmeticException("HRTEM: some image values are not finite."); // 呼ぶ側が数値の失敗として扱う
        return new Result(images, inside.Length, beams.Length, xs.Max() - xs.Min(), ys.Max() - ys.Min(), terms);
    }
}
