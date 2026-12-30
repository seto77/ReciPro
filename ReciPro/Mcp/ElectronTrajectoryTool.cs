using ModelContextProtocol.Protocol;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Stats = Crystallography.ElectronTrajectoryStatistics;

namespace ReciPro.Mcp;

/// <summary>261218Cl 追加: electron_trajectory (SEM の電子の軌跡のモンテカルロ)。物質の crystal_id・加速電圧・傾斜から、電子の侵入深さ・エネルギー損失の広がり (相互作用の領域)・後方散乱を答える。
/// 計算は <see cref="ElectronTrajectoryStatistics"/> (核、マクロ Crystal.ElectronTrajectoryStatistics と共有。モデルは電子の軌跡の窓と同じ既定)。その場で返す (5,000 本で 1 秒前後)。
/// 開示: 結果は組成と密度だけで決まる (import_input が by_origin でも化学式と格子を返している) ので、私有の結晶でも by_origin なら数値は返す。図は all のときだけ。strict は断る (stereonet と同じ)。
/// 設計の査読: .project-guidance/reports/codex2_261218_mcp_stereo_traj/a1.md §2〜4</summary>
internal static class ElectronTrajectoryTool
{
    const double DefaultKv = 20;
    const int DefaultElectrons = 5000;

    public static readonly McpToolEntry Tool = new(
        McpTools.MakeTool("electron_trajectory", "Electron trajectories in a bulk sample (SEM)",
            "Monte Carlo simulation of electron trajectories in a flat, thick sample of a crystal_id's material (as in an SEM), the same model as ReciPro's electron trajectory window. " +
            "Answers how deep the electrons go (penetration depth), where they lose their energy (depth and lateral radius of the interaction volume, weighted by energy loss), " +
            "and the backscattered electrons (coefficient, energies, how deep they reached), each as the 50/90/95% points of the distribution, with a picture of the trajectories and the Kanaya-Okayama range for comparison. " +
            "voltage_kv 5 to 30 (default 20), tilt_deg 0 to 80 (the angle between the beam and the surface normal; EBSD uses about 70), electrons 100 to 20000 (default 5000). " +
            "Answers at once (about a second). Random sampling: the values change slightly from run to run; the backscatter coefficient comes with a 95% interval. " +
            "Not for X-ray generation depths (EDS) or the EBSD information depth.",
            """
            {
              "type": "object",
              "properties": {
                "crystal_id": { "type": "string", "minLength": 1, "maxLength": 160 },
                "voltage_kv": { "type": "number", "minimum": 5, "maximum": 30, "default": 20, "description": "Accelerating voltage (kV)." },
                "tilt_deg": { "type": "number", "minimum": 0, "maximum": 80, "default": 0, "description": "Sample tilt: the angle between the beam and the surface normal (degrees, always positive here; simulate_ebsd gives the same usual tilt as -70). 0 = normal incidence." },
                "electrons": { "type": "integer", "minimum": 100, "maximum": 20000, "default": 5000, "description": "Number of electrons to follow. More electrons give smaller statistical errors." }
              },
              "required": ["crystal_id"],
              "additionalProperties": false
            }
            """, readOnly: true, idempotent: false),
        (args, ct) => ValueTask.FromResult(Run(args, ct)),
        ["crystal_id", "voltage_kv", "tilt_deg", "electrons"]);

    static CallToolResult Run(McpArgs args, CancellationToken ct)
    {
        var r = CrystalCatalog.Get(args.String("crystal_id", 1, 160, required: true));
        var policy = ResultStore.ReturnPolicy;
        if (r.Origin == "user" && policy == "strict")
            throw new McpToolException(new McpError("WITHHELD_BY_SETTING", "By the user's setting (return_policy strict), values derived from a crystal in a user file stay on this computer.", "/crystal_id",
                Suggestion: "Tell the user; the same simulation is in ReciPro's electron trajectory window (or the macro Crystal.ElectronTrajectoryStatistics)."));
        var withImage = r.Origin == "public" || policy == "all";
        var defaults = new List<(string En, string Ja)>();
        var kv = args.Number("voltage_kv", Stats.MinKev, Stats.MaxKev, DefaultKv);
        if (!args.Has("voltage_kv")) defaults.Add(($"{DefaultKv} kV", $"{DefaultKv} kV"));
        var tilt = args.Number("tilt_deg", 0, Stats.MaxTiltDeg, 0);
        if (!args.Has("tilt_deg")) defaults.Add(("normal incidence (tilt 0°)", "垂直入射 (傾斜 0°)"));
        var n = args.Int("electrons", Stats.MinElectrons, Stats.MaxElectrons, DefaultElectrons);
        if (!args.Has("electrons")) defaults.Add(($"{DefaultElectrons} electrons", $"入射電子数 {DefaultElectrons}"));

        var c = r.CreateCrystal();
        Stats.Result s;
        try { s = Stats.Run(c, kv, tilt, n, paths: 100, threads: McpJobs.ThreadCap, ct: ct); }
        catch (ArgumentException e) { throw new McpToolException(new McpError("INVALID_CRYSTAL", e.Message, "/crystal_id")); }

        var inv = CultureInfo.InvariantCulture;
        string F(double x, string f = "0.###") => x.ToString(f, inv);
        static JsonNode R(double x, int d = 1) => double.IsFinite(x) ? JsonValue.Create(Math.Round(x, d)) : null; // NaN は JSON に書けない
        static JsonObject Q(Stats.Quantiles q) => new() { ["p50"] = R(q.P50), ["p90"] = R(q.P90), ["p95"] = R(q.P95) };
        // 長さの文: 1 µm 未満は nm、それ以上は µm (有効 3 桁)
        string L(double nm) => !double.IsFinite(nm) ? "–" : nm < 1000 ? $"{nm.ToString(nm < 10 ? "0.##" : nm < 100 ? "0.#" : "0", inv)} nm" : $"{(nm / 1000).ToString(nm < 10000 ? "0.##" : "0.#", inv)} µm";

        var notes = new List<McpNote>();
        var result = new JsonObject
        {
            ["voltage_kv"] = kv,
            ["tilt_deg"] = tilt,
            ["electrons"] = n,
            ["random_seed"] = null,
            ["reproducible"] = false,
            ["material"] = new JsonObject
            {
                ["formula"] = string.IsNullOrWhiteSpace(c.ChemicalFormulaSum) ? null : c.ChemicalFormulaSum,
                ["mean_atomic_number"] = R(s.MeanZ, 3), ["mean_atomic_weight"] = R(s.MeanA, 3),
                ["density_g_cm3"] = R(s.DensityGPerCm3, 4), ["mean_ionization_energy_ev"] = R(s.MeanIonizationEv, 1),
            },
            ["penetration_depth_nm"] = Q(s.PenetrationDepthNm),
            ["energy_loss_depth_nm"] = Q(s.EnergyLossDepthNm),
            ["energy_loss_radius_nm"] = Q(s.EnergyLossRadiusNm),
            ["energy_loss_mean_depth_nm"] = R(s.LossWeightedMeanDepthNm),
            ["energy_loss_mean_shift_nm"] = R(s.LossWeightedMeanShiftNm),
            ["backscatter"] = new JsonObject
            {
                ["count"] = s.Backscattered,
                ["coefficient"] = R(s.BackscatterCoefficient, 4),
                ["coefficient_95_interval"] = new JsonArray(R(s.BackscatterLow95, 4), R(s.BackscatterHigh95, 4)),
                ["mean_energy_kev"] = s.BseMeanEnergyKev is { } m ? R(m, 3) : null,
                ["energy_sd_kev"] = s.BseEnergySdKev is { } sd ? R(sd, 3) : null,
                ["mean_energy_se_kev"] = s.BseEnergySeKev is { } se ? R(se, 3) : null,
                ["max_depth_nm"] = s.BseMaxDepthNm is { } bq ? Q(bq) : null,
            },
            ["energy_balance"] = new JsonObject
            {
                ["deposited_fraction"] = R(s.TrackedLossFraction, 4),
                ["backscattered_fraction"] = R(s.EscapedEnergyFraction, 4),
                ["cutoff_residual_fraction"] = R(s.CutoffResidualFraction, 4),
            },
            ["reference_ranges_nm"] = new JsonObject { ["kanaya_okayama"] = R(s.KanayaOkayamaRangeNm), ["csda_path_length"] = R(s.CsdaRangeNm) },
            ["histogram_bin_nm"] = R(s.HistogramBinNm, 3),
            ["model"] = new JsonObject
            {
                ["stopping_power"] = "relativistic Bethe with the Joy-Luo low-energy correction",
                ["elastic"] = "Mott cross sections (NIST electron elastic-scattering database)",
                ["inelastic"] = "discrete energy losses (bulk DIIMFP approximation)",
                ["threshold_kev"] = Stats.ThresholdKev,
                ["sample"] = "flat, semi-infinite, homogeneous sample of the crystal's composition at its theoretical density; amorphous for the electrons (no channelling)",
            },
            ["conventions"] = "Depth is measured along the surface normal from the surface. penetration_depth_nm: the deepest point of each electron, over all electrons. " +
                "energy_loss_depth_nm and energy_loss_radius_nm: the distributions of the energy lost in the sample (each loss placed at its event), in depth and in distance from the beam entry point along the surface; " +
                "p90 = 90% of the deposited energy lies within that depth (or radius). The depth and radius points are separate: a cylinder of both does not hold 90% of the energy. " +
                "energy_loss_mean_shift_nm: the loss-weighted mean position along the surface in the plane of incidence, positive in the direction in which the beam travels along a tilted surface. " +
                "Backscattered electrons are those that cross the surface again; max_depth_nm is how deep they reached. Electrons are followed down to 2 keV: the energy they still hold is cutoff_residual_fraction of the incident energy and is not in the depth distributions. " +
                "Kanaya-Okayama: R = 0.0276 A E^1.67 / (Z^0.89 ρ) µm (normal incidence). csda_path_length is the path length (not a depth) for slowing down from E0 to 0.2 keV.",
        };

        // var name = c.Name?.Trim(); // 261220Cl 変更前: 利用者のファイルの結晶の名前が、図を返さない設定でも文に出ていた
        var name = withImage ? c.Name?.Trim() : "the crystal"; // 261220Cl 変更 (codex2 a32 §1-1)
        var formula = (string)result["material"]!["formula"];
        var text = new StringBuilder();
        text.Append($"Electron trajectories in {name}{(formula != null && formula != name ? $" ({formula})" : "")}, density {F(s.DensityGPerCm3, "0.###")} g/cm³, {F(kv, "0.##")} kV, " +
            (tilt > 0 ? $"tilted {F(tilt, "0.#")}°" : "normal incidence") + $", {n} electrons (Monte Carlo: values vary slightly from run to run).\n");
        text.Append($"Penetration depth (deepest point of each electron): 90% of the electrons stay within {L(s.PenetrationDepthNm.P90)} (median {L(s.PenetrationDepthNm.P50)}, 95%: {L(s.PenetrationDepthNm.P95)}).\n");
        text.Append($"Interaction volume (where the energy is lost): 90% of the deposited energy lies within a depth of {L(s.EnergyLossDepthNm.P90)}; counted separately, 90% lies within {L(s.EnergyLossRadiusNm.P90)} of the beam entry point along the surface " +
            $"(median depth {L(s.EnergyLossDepthNm.P50)}, median radius {L(s.EnergyLossRadiusNm.P50)})" + (tilt > 0 ? $"; its center is shifted {L(Math.Abs(s.LossWeightedMeanShiftNm))} {(s.LossWeightedMeanShiftNm >= 0 ? "forward (downhill)" : "backward")} along the surface" : "") + ".\n");
        text.Append($"Backscattered electrons: coefficient η = {F(s.BackscatterCoefficient, "0.000")} (95% interval {F(s.BackscatterLow95, "0.000")}–{F(s.BackscatterHigh95, "0.000")})" +
            (s.BseMeanEnergyKev is { } me ? $", mean energy {F(me, "0.0")} keV" : "") + (s.BseMaxDepthNm is { } bd ? $"; 90% of them reached no deeper than {L(bd.P90)}" : "") + ".\n");
        text.Append($"For comparison: Kanaya–Okayama range {L(s.KanayaOkayamaRangeNm)}; slowing-down path length (CSDA) {L(s.CsdaRangeNm)}.\n");
        text.Append($"Energy balance: {F(100 * s.TrackedLossFraction, "0")}% deposited in the sample, {F(100 * s.EscapedEnergyFraction, "0")}% carried out by backscattered electrons, {F(100 * s.CutoffResidualFraction, "0")}% left in electrons stopped at 2 keV.");

        if (s.CutoffResidualFraction > 0.15)
            notes.Add(new McpNote("CUTOFF_RESIDUAL_LARGE", $"At this voltage {F(100 * s.CutoffResidualFraction, "0")}% of the incident energy is still held by the electrons stopped at 2 keV; it is not in the energy-loss distributions, which are therefore somewhat too shallow and small.",
                $"電子の追跡は 2 keV で終了します。この加速電圧では、その時点で入射エネルギーの {F(100 * s.CutoffResidualFraction, "0")}% が電子に残っています。この分はエネルギー損失の分布に含まれないため、損失の深さと広がりをいくらか過小評価します。"));
        if (s.LossModelMeanRatio < 0.97)
            notes.Add(new McpNote("LOSS_MODEL_SATURATED", $"For this heavy material the energy-loss model reaches only {F(100 * s.LossModelMeanRatio, "0")}% of the target mean loss per event at {F(kv, "0.##")} keV (a known limit of the model); depths may be somewhat overestimated. More electrons do not fix this.",
                $"原子番号の大きい元素を多く含む試料のため、{F(kv, "0.##")} keV では、エネルギー損失モデルの 1 回の非弾性散乱当たりの平均損失が、目標値の {F(100 * s.LossModelMeanRatio, "0")}% にとどまります (モデルの既知の限界)。電子の侵入深さをいくらか過大評価している可能性があります。入射電子数を増やしても、この誤差は小さくなりません。"));
        if (s.Backscattered is > 0 and < 50)
            notes.Add(new McpNote("FEW_BACKSCATTERED", $"Only {s.Backscattered} electrons were backscattered; their energies and depths are rough. Use more electrons for them.",
                $"後方散乱電子が {s.Backscattered} 個しか得られなかったため、そのエネルギーと到達深さの統計精度は十分ではありません。入射電子数を増やして再計算してください。"));

        IEnumerable<ContentBlock> extra = null;
        if (withImage)
            extra = [ImageContentBlock.FromBytes(Draw(s, $"{name}  {F(kv, "0.##")} kV" + (tilt > 0 ? $"  tilt {F(tilt, "0.#")}°" : "") + $"  ({s.Paths.Length} of {n} trajectories)"), "image/png")];
        else
            notes.Add(new McpNote("IMAGE_WITHHELD", "The picture is not returned for a crystal from a user file under the user's setting (return_policy by_origin); the numbers are returned. ReciPro's electron trajectory window draws it on this computer.",
                "自分の CIF ファイルから読み込んだ結晶なので、return_policy (by_origin) の設定により、図は AI アシスタントに渡していません (数値は渡しています)。図は ReciPro の電子飛程シミュレータで表示できます。"));
        if (defaults.Count > 0)
            notes.Add(new McpNote("DEFAULT_APPLIED", "Defaults used: " + string.Join(", ", defaults.Select(d => d.En)) + ".", "次の項目には既定値を使用しました: " + string.Join("、", defaults.Select(d => d.Ja)) + "。"));
        notes.AddRange(Disclosure.PrivateNotes(r.Notes.Where(x => !x.Code.StartsWith("ADP_")), r.Origin, policy)); // 変位パラメータ (温度因子) の注記は、この結果に関わらないので渡さない
        return McpTools.Ok(result, text.ToString(), [.. notes.Distinct()], extra);
    }

    #region 図
    static readonly Color[] Ramp = [.. new[] { "#2c1e74", "#7a2a8c", "#d6456a", "#f8933e", "#f3dd5a" }.Select(ColorTranslator.FromHtml)];

    static Color EnergyColor(double f)
    {
        f = Math.Clamp(f, 0, 1) * (Ramp.Length - 1);
        var i = Math.Min((int)f, Ramp.Length - 2); var t = f - i;
        Color a = Ramp[i], b = Ramp[i + 1];
        return Color.FromArgb(150, (int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));
    }

    /// <summary>入射面への軌跡の投影 (論理 幅 420・高さ 360 まで、縦横同じ縮尺) (261230Cl 訂正)。色は電子のエネルギー、破線は損失の 90% の深さ、点線は侵入深さの 90%</summary>
    static byte[] Draw(Stats.Result s, string title)
    {
        const float W = 420, left = 46, right = 14, top = 58, bottom = 40, maxPh = 262;
        // 範囲: 深さは描く軌跡の最深と侵入深さの p95 の大きい方、横は描く軌跡の広がり (入射点を含む)。縦横は同じ縮尺で、図の高さは使う分だけ
        var dMax = Math.Max(s.PenetrationDepthNm.P95, s.Paths.SelectMany(p => p.D).DefaultIfEmpty(0).Max());
        double sLo = Math.Min(0, s.Paths.SelectMany(p => p.S).DefaultIfEmpty(0).Min());
        double sHi = Math.Max(0, s.Paths.SelectMany(p => p.S).DefaultIfEmpty(0).Max());
        if (!(dMax > 0)) dMax = 1;
        var pad = 0.04 * Math.Max(sHi - sLo, dMax);
        (sLo, sHi) = (sLo - pad, sHi + pad);
        var micron = dMax >= 1000;
        var unit = micron ? 1000.0 : 1;
        float pw = W - left - right;
        var k = (float)Math.Min(maxPh / (dMax * 1.02), pw / (sHi - sLo)); // px/nm
        if (!(k > 0) || float.IsInfinity(k)) k = 1;
        var ph = Math.Max(120f, (float)(dMax * 1.02 * k));
        var H = top + ph + bottom;
        float cx = left + pw / 2 - (float)((sLo + sHi) / 2 * k), sy = top;
        const float S = 2; // 細い線が多く PNG が大きくなるので、ほかの図 (3 倍) より粗く描く
        using var bmp = new Bitmap((int)(W * S), (int)Math.Ceiling(H * S), System.Drawing.Imaging.PixelFormat.Format24bppRgb); // 透明度の層は要らない (PNG を小さく)
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        g.Clear(Color.White);
        g.ScaleTransform(S, S);
        using var font = new Font("Segoe UI", 7.5f, GraphicsUnit.Point);
        using var fontSmall = new Font("Segoe UI", 6f, GraphicsUnit.Point);
        using var ink = new SolidBrush(SaedCalculation.Ink);
        using var ink2 = new SolidBrush(SaedCalculation.Ink2);
        var inv = CultureInfo.InvariantCulture;
        g.DrawString(title, font, ink, 6, 4);
        PointF P(double sv, double dv) => new(cx + (float)(sv * k), sy + (float)(dv * k));

        // 試料 (表面の下を薄く) と表面
        using (var bg = new SolidBrush(Color.FromArgb(255, 248, 248, 246))) g.FillRectangle(bg, left, sy, pw, ph);
        using (var surf = new Pen(SaedCalculation.Ink, 0.9f)) g.DrawLine(surf, left, sy, W - right, sy);
        // 入射のビーム (表面の法線から tilt だけ傾いて、+s の向きへ進む)
        var tr = s.TiltDeg * Math.PI / 180;
        using (var beam = new Pen(SaedCalculation.Ink, 1.2f) { CustomEndCap = new AdjustableArrowCap(3, 3) })
            g.DrawLine(beam, cx - (float)(Math.Sin(tr) * 30), sy - (float)(Math.Cos(tr) * 30), cx - (float)(Math.Sin(tr) * 2), sy - (float)(Math.Cos(tr) * 2));

        // 軌跡 (エネルギーで 32 段の色)
        var pens = Enumerable.Range(0, 32).Select(i => new Pen(EnergyColor(i / 31.0), 0.45f)).ToArray();
        try
        {
            var g0 = g.Save();
            g.SetClip(new RectangleF(left, sy, pw, ph));
            double e0 = s.Kev, e1 = Stats.ThresholdKev;
            foreach (var p in s.Paths)
                for (int i = 1; i < p.S.Length; i++)
                {
                    var c = (int)Math.Round(Math.Clamp((p.E[i - 1] - e1) / (e0 - e1), 0, 1) * 31);
                    g.DrawLine(pens[c], P(p.S[i - 1], p.D[i - 1]), P(p.S[i], p.D[i]));
                }
            g.Restore(g0);
        }
        finally { foreach (var p in pens) p.Dispose(); }

        // 深さの線
        string Len(double nm) => micron ? (nm / 1000).ToString("0.##", inv) + " µm" : nm.ToString("0", inv) + " nm";
        void Level(double d, DashStyle style, string label)
        {
            if (!double.IsFinite(d)) return;
            var y = sy + (float)(d * k);
            using var pen = new Pen(SaedCalculation.Ink, 0.8f) { DashStyle = style };
            g.DrawLine(pen, left, y, W - right, y);
            var sz = g.MeasureString(label, fontSmall);
            using var halo = new SolidBrush(Color.FromArgb(210, 255, 255, 255));
            g.FillRectangle(halo, W - right - sz.Width - 2, y - sz.Height - 1, sz.Width, sz.Height);
            g.DrawString(label, fontSmall, ink, W - right - sz.Width - 2, y - sz.Height - 1);
        }
        Level(s.EnergyLossDepthNm.P90, DashStyle.Dash, $"90% of energy loss above {Len(s.EnergyLossDepthNm.P90)}");
        Level(s.PenetrationDepthNm.P90, DashStyle.Dot, $"90% of electrons go no deeper than {Len(s.PenetrationDepthNm.P90)}");

        // 目盛り (深さは左、横は表面の上)
        using var axisPen = new Pen(SaedCalculation.Axis, 0.75f);
        foreach (var v in SaedCalculation.NiceTicks(0, dMax / unit))
        {
            var y = sy + (float)(v * unit * k); if (y > H - bottom + 0.5f) continue;
            g.DrawLine(axisPen, left - 3, y, left, y);
            var t = (v + 0.0).ToString("0.###", inv); // -0 を 0 に
            g.DrawString(t, fontSmall, ink2, left - 4 - g.MeasureString(t, fontSmall).Width, y - 5);
        }
        foreach (var v in SaedCalculation.NiceTicks((left - cx) / k / unit, (W - right - cx) / k / unit))
        {
            var x = cx + (float)(v * unit * k);
            g.DrawLine(axisPen, x, sy - 3, x, sy);
            var t = (v + 0.0).ToString("0.###", inv); // -0 を 0 に
            if (Math.Abs(x - cx) > 12) g.DrawString(t, fontSmall, ink2, x - g.MeasureString(t, fontSmall).Width / 2, sy - 13);
        }
        g.DrawString(micron ? "µm" : "nm", fontSmall, ink2, left - 18, sy - 13);
        g.DrawString("depth", fontSmall, ink2, 4, top + ph / 2 - 5);

        // エネルギーの色の帯
        float bx = left, by = H - 22, bw = 120, bh = 5;
        for (int i = 0; i < 60; i++)
            using (var b = new SolidBrush(Color.FromArgb(255, EnergyColor(i / 59.0)))) g.FillRectangle(b, bx + bw * i / 60, by, bw / 60 + 0.3f, bh);
        g.DrawString(Stats.ThresholdKev.ToString("0", inv), fontSmall, ink2, bx - 2, by + 6);
        g.DrawString(s.Kev.ToString("0.##", inv) + " keV", fontSmall, ink2, bx + bw - 10, by + 6);
        g.DrawString("electron energy", fontSmall, ink2, bx + bw + 30, by - 2);
        return SaedCalculation.Png(bmp);
    }
    #endregion
}
