using ModelContextProtocol.Protocol;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ReciPro.Mcp;

/// <summary>261211Cl 追加: powder_pattern (粉末回折のピークの一覧: 面間隔・2θ・相対強度・多重度・寄与する反射)。X 線・中性子・電子。計算は <see cref="PowderPattern"/> (マクロと共有)。
/// その場で返す。私有の結晶では、by_origin なら位置・指数・多重度だけ (強度は原子の位置から決まるので all のときだけ)。strict では何も返さない</summary>
internal static class PowderPatternTool
{
    const double DefaultTwoThetaMaxDeg = 120;
    const double DefaultElectronDMinAngstrom = 0.8;
    const double DefaultVoltageKv = 200;

    public static readonly McpToolEntry Tool = new(
        McpToolCatalog.MakeTool("powder_pattern", "Powder diffraction peaks",
            "Powder (polycrystal) diffraction peaks of a crystal_id for X-rays, neutrons or electrons: d-spacing, 2θ, relative intensity (strongest = 100), multiplicity, and the reflections (hkl) that make each peak. " +
            "Reflections forbidden by the space group are left out; reflections with the same d-spacing form one peak. Kinematical intensities with the Lorentz-polarization factor for X-rays " +
            "(unpolarized, no monochromator) and 1/(sin 2θ sin θ) for neutrons and electrons, including displacement parameters; no absorption, preferred orientation, extinction or peak profile. " +
            "For electrons the ring pattern of a polycrystalline specimen (2θ also in mrad). Hexagonal axes give four-index (h k i l). Answers at once (no job). " +
            "For crystals from user files, intensities are returned only if the user's setting allows everything (positions, indices and multiplicities otherwise).",
            """
            {
              "type": "object",
              "properties": {
                "crystal_id": { "type": "string", "minLength": 1, "maxLength": 160 },
                "radiation": { "type": "string", "enum": ["xray", "neutron", "electron"], "default": "xray" },
                "xray_line": { "type": "string", "minLength": 3, "maxLength": 8, "description": "X-rays: characteristic line such as 'CuKa1' (default), 'CuKa' (weighted Ka1/Ka2), 'MoKa1', 'CoKa1', 'CrKb1'. Give one of xray_line, energy_kev and wavelength_angstrom." },
                "energy_kev": { "type": "number", "minimum": 1, "maximum": 300, "description": "X-rays: photon energy in keV (e.g. synchrotron)." },
                "wavelength_angstrom": { "type": "number", "minimum": 0.001, "maximum": 20, "description": "Wavelength in angstroms; required for neutrons. For electrons, instead of voltage_kv." },
                "voltage_kv": { "type": "number", "minimum": 1, "maximum": 3000, "default": 200, "description": "Electrons: accelerating voltage." },
                "two_theta_max_deg": { "type": "number", "exclusiveMinimum": 0, "maximum": 180, "description": "Upper end of the 2θ range (default 120 for X-rays and neutrons). Give the range either by 2θ or by d-spacing." },
                "two_theta_min_deg": { "type": "number", "minimum": 0, "maximum": 180, "default": 0 },
                "d_min_angstrom": { "type": "number", "minimum": 0.001, "maximum": 1000, "description": "Smallest d-spacing (default 0.8 for electrons). With X-ray or electron intensities, at least 1/12 (the range of the scattering-factor fits)." },
                "d_max_angstrom": { "type": "number", "exclusiveMinimum": 0, "maximum": 10000 },
                "anomalous_dispersion": { "type": "boolean", "default": true, "description": "X-rays: include the anomalous dispersion f' and f'' at the photon energy." },
                "min_relative_intensity": { "type": "number", "minimum": 0, "maximum": 100, "default": 0, "description": "Leave out peaks weaker than this (strongest = 100)." },
                "sort_by": { "type": "string", "enum": ["d", "intensity"], "default": "d", "description": "Order of the peaks: by d-spacing (largest first, i.e. increasing 2θ) or by intensity (strongest first)." },
                "max_peaks": { "type": "integer", "minimum": 1, "maximum": 500, "default": 50 }
              },
              "required": ["crystal_id"],
              "additionalProperties": false
            }
            """, readOnly: true, idempotent: true),
        (args, ct) => ValueTask.FromResult(Run(args)),
        ["crystal_id", "radiation", "xray_line", "energy_kev", "wavelength_angstrom", "voltage_kv", "two_theta_max_deg", "two_theta_min_deg", "d_min_angstrom", "d_max_angstrom",
         "anomalous_dispersion", "min_relative_intensity", "sort_by", "max_peaks"]);

    static McpToolException Invalid(string message, string field) => new(new McpError("INVALID_ARGUMENT", message, field));

    static CallToolResult Run(McpArgs args)
    {
        var r = CrystalCatalog.Get(args.String("crystal_id", 1, 160, required: true));
        var policy = ResultStore.ReturnPolicy;
        if (r.Origin == "user" && policy == "strict")
            throw new McpToolException(new McpError("WITHHELD_BY_SETTING", "By the user's setting (return_policy strict), values derived from a crystal in a user file stay on this computer.", "/crystal_id",
                Suggestion: "Tell the user; the same peaks are in the ReciPro macro (Crystal.GetPowderPeaks)."));
        var withI = r.Origin == "public" || policy == "all";
        var c = r.CreateCrystal();
        var hex = CrystalGeometry.IsHexagonalAxes(c);
        var inv = CultureInfo.InvariantCulture;
        string F(double x, string f = "0.####") => x.ToString(f, inv);
        var defaults = new List<(string En, string Ja)>();
        var notes = new List<McpNote>();
        var text = new StringBuilder();

        // 線源と波長
        var radiation = args.String("radiation", 1, 10, "xray");
        if (!args.Has("radiation")) defaults.Add(("radiation X-ray", "線源 X 線"));
        var source = radiation switch
        {
            "xray" => WaveSource.Xray,
            "neutron" => WaveSource.Neutron,
            "electron" => WaveSource.Electron,
            _ => throw Invalid("radiation is \"xray\", \"neutron\" or \"electron\".", "/radiation"),
        };
        foreach (var (name, ok) in new[] { ("xray_line", source == WaveSource.Xray), ("energy_kev", source == WaveSource.Xray), ("voltage_kv", source == WaveSource.Electron) })
            if (!ok && args.Has(name)) throw Invalid($"{name} is not for radiation \"{radiation}\".", "/" + name);
        if (args.Has("anomalous_dispersion") && args.Raw("anomalous_dispersion").ValueKind is not (JsonValueKind.True or JsonValueKind.False))
            throw Invalid("anomalous_dispersion is true or false.", "/anomalous_dispersion");
        var anomalous = !args.Has("anomalous_dispersion") || args.Raw("anomalous_dispersion").ValueKind == JsonValueKind.True;
        if (source != WaveSource.Xray && args.Has("anomalous_dispersion")) throw Invalid("anomalous_dispersion is for X-rays.", "/anomalous_dispersion");

        double lambdaNm;
        string waveLabel;
        var given = new[] { "xray_line", "energy_kev", "wavelength_angstrom", "voltage_kv" }.Where(args.Has).ToArray();
        if (given.Length > 1) throw Invalid("Give the wavelength in one way: " + string.Join(" or ", given) + ".", "/" + given[1]);
        if (args.Has("wavelength_angstrom"))
        {
            lambdaNm = args.Number("wavelength_angstrom", 0.001, 20, 0) / 10;
            waveLabel = $"λ = {F(lambdaNm * 10, "0.######")} Å";
        }
        else if (source == WaveSource.Xray && args.Has("energy_kev"))
        {
            var e = args.Number("energy_kev", 1, 300, 0);
            lambdaNm = UniversalConstants.Convert.EnergyToXrayWaveLength(e * 1000);
            waveLabel = $"{F(e, "0.###")} keV (λ = {F(lambdaNm * 10, "0.######")} Å)";
        }
        else if (source == WaveSource.Xray)
        {
            var line = args.String("xray_line", 3, 8, "CuKa1");
            if (!args.Has("xray_line")) defaults.Add(("Cu Kα1", "Cu Kα1"));
            var m = Regex.Match(line.Replace(" ", "").Replace("α", "a").Replace("β", "b"), @"^([a-z][a-z]?)(ka1|ka2|ka|kb1|kb3|la1|la2|lb1|lb2)$", RegexOptions.IgnoreCase); // 大文字小文字によらない (CUKA1 も)
            var z = m.Success ? AtomStatic.AtomicNumber(m.Groups[1].Value, caseSensitive: false) : 0;
            var xl = m.Success ? Enum.Parse<XrayLine>(m.Groups[2].Value, ignoreCase: true) : XrayLine.Ka1; // 正規表現が線の名前を限るので必ず読める
            lambdaNm = z > 0 ? AtomStatic.CharacteristicXrayWavelength(z, xl) / 10 : double.NaN;
            if (!(lambdaNm > 0))
                throw Invalid($"Unknown characteristic line '{line}'. Write the element and the line, e.g. CuKa1, CuKa, MoKa1, CoKb1.", "/xray_line");
            waveLabel = $"{AtomStatic.AtomicName(z)} {xl.ToString().Replace("Ka", "Kα").Replace("Kb", "Kβ").Replace("La", "Lα").Replace("Lb", "Lβ")} (λ = {F(lambdaNm * 10, "0.######")} Å" + (xl == XrayLine.Ka ? ", weighted mean of Kα1 and Kα2; one line per peak, not a doublet)" : ")");
        }
        else if (source == WaveSource.Electron)
        {
            var kv = args.Number("voltage_kv", 1, 3000, DefaultVoltageKv);
            if (!args.Has("voltage_kv")) defaults.Add(($"{DefaultVoltageKv} kV", $"{DefaultVoltageKv} kV"));
            lambdaNm = UniversalConstants.Convert.EnergyToElectronWaveLength(kv);
            waveLabel = $"{F(kv, "0.###")} kV (λ = {F(lambdaNm * 1000, "0.####")} pm)";
        }
        else throw new McpToolException(new McpError("MISSING_ARGUMENT", "For neutrons, give wavelength_angstrom.", "/wavelength_angstrom"));

        // 範囲 (2θ か d のどちらかで)
        var byTheta = args.Has("two_theta_max_deg") || args.Has("two_theta_min_deg");
        var byD = args.Has("d_min_angstrom") || args.Has("d_max_angstrom");
        if (byTheta && byD) throw Invalid("Give the range either by 2θ or by d-spacing, not both.", "/d_min_angstrom");
        double dMinNm, dMaxNm;
        double dOf(double twoThetaDeg) => lambdaNm / (2 * Math.Sin(twoThetaDeg * Math.PI / 360));
        if (byD)
        {
            dMinNm = args.Number("d_min_angstrom", 0.001, 1000, 0) / 10;
            dMaxNm = args.Number("d_max_angstrom", 0, 10000, double.PositiveInfinity, minExclusive: true) / 10;
            if (!args.Has("d_min_angstrom"))
            {
                dMinNm = source == WaveSource.Electron ? DefaultElectronDMinAngstrom / 10 : dOf(DefaultTwoThetaMaxDeg);
                defaults.Add(source == WaveSource.Electron ? ($"d ≥ {DefaultElectronDMinAngstrom} Å", $"d ≥ {DefaultElectronDMinAngstrom} Å") : ($"2θ ≤ {DefaultTwoThetaMaxDeg}°", $"2θ ≤ {DefaultTwoThetaMaxDeg}°"));
            }
        }
        else
        {
            var tMax = args.Number("two_theta_max_deg", 0, 180, DefaultTwoThetaMaxDeg, minExclusive: true);
            var tMin = args.Number("two_theta_min_deg", 0, 180, 0);
            if (tMin >= tMax) throw Invalid("two_theta_min_deg must be below two_theta_max_deg.", "/two_theta_min_deg");
            dMaxNm = tMin > 0 ? dOf(tMin) : double.PositiveInfinity;
            if (args.Has("two_theta_max_deg")) dMinNm = dOf(tMax);
            else if (source == WaveSource.Electron)
            {
                dMinNm = DefaultElectronDMinAngstrom / 10;
                defaults.Add(($"d ≥ {DefaultElectronDMinAngstrom} Å", $"d ≥ {DefaultElectronDMinAngstrom} Å"));
            }
            else
            {
                dMinNm = dOf(DefaultTwoThetaMaxDeg);
                defaults.Add(($"2θ ≤ {DefaultTwoThetaMaxDeg}°", $"2θ ≤ {DefaultTwoThetaMaxDeg}°"));
            }
        }
        // 既定の下限が散乱因子の範囲 (d ≥ 1/12 Å) を超える (高いエネルギーの X 線など) なら、誤りにせずその範囲の端で止める (直前に足した既定の 2θ の注記を置き換える)
        if (!args.Has("d_min_angstrom") && !args.Has("two_theta_max_deg") && withI && source != WaveSource.Neutron && dMinNm < PowderPattern.MinDNm)
        {
            dMinNm = PowderPattern.MinDNm;
            defaults[^1] = (($"d ≥ {F(PowderPattern.MinDNm * 10)} Å (the range of the scattering-factor fits; 2θ ≤ {DefaultTwoThetaMaxDeg}° would go beyond it)", $"d ≥ {F(PowderPattern.MinDNm * 10)} Å (散乱因子の当てはめの範囲。2θ ≤ {DefaultTwoThetaMaxDeg}° ではその外に出る)"));
        }
        var minI = args.Number("min_relative_intensity", 0, 100, 0);
        var sortBy = args.String("sort_by", 1, 10, "d");
        if (sortBy is not ("d" or "intensity")) throw Invalid("sort_by is \"d\" or \"intensity\".", "/sort_by");
        var maxPeaks = args.Int("max_peaks", 1, 500, 50);

        PowderPattern.Result res;
        try { res = PowderPattern.Compute(c, source, lambdaNm, dMinNm, dMaxNm, anomalous, withI); }
        catch (ArgumentException e)
        {
            // 誤りの元の引数を指す: 下限 (小さい d) の誤りは 2θ の上限か d の下限、範囲が空・上限が小さすぎるときは 2θ の下限か d の上限、なければ波長
            var low = e.Message.Contains("smallest");
            string[] order = low ? ["two_theta_max_deg", "d_min_angstrom", "two_theta_min_deg", "d_max_angstrom"] : ["two_theta_min_deg", "d_max_angstrom", "two_theta_max_deg", "d_min_angstrom"];
            throw Invalid(e.Message, "/" + (order.FirstOrDefault(args.Has) ?? given.FirstOrDefault() ?? "wavelength_angstrom"));
        }
        dMinNm = res.DMinNm; // 2θ < 180° に上げた実際の下限
        var hasI = res.Peaks.Count > 0 && double.IsFinite(res.Peaks[0].Intensity);
        if (withI && !hasI && res.Peaks.Count > 0)
            notes.Add(new McpNote("NO_INTENSITIES", "The crystal has no atoms (or no scattering), so only positions are given.", "結晶に原子が無い (散乱が無い) ので、位置だけを返します。"));
        if (!withI && (args.Has("min_relative_intensity") || sortBy == "intensity"))
            notes.Add(new McpNote("INTENSITY_OPTIONS_IGNORED", "Intensities are withheld for this crystal (user's setting), so min_relative_intensity and sort_by intensity were not applied.",
                "この結晶では強度を返さない設定なので、min_relative_intensity と強度の順は使っていません。"));
        if (source == WaveSource.Xray && anomalous && hasI && !res.AnomalousApplied)
            notes.Add(new McpNote("ANOMALOUS_DISPERSION_UNAVAILABLE", "The anomalous-dispersion library is not available here, so f' and f'' were not included.", "異常分散のライブラリが使えないので、f' と f'' を入れていません。"));
        if (res.Truncated)
            notes.Add(new McpNote("RANGE_TRUNCATED", $"Too many reflections; the list stops at d = {F(res.DMinReachedNm * 10)} Å (the peak at the cut, possibly incomplete, is left out; relative intensities refer to the listed peaks). Narrow the range for smaller d-spacings.",
                $"反射が多すぎるので、d = {F(res.DMinReachedNm * 10)} Å で打ち切りました。小さい面間隔は範囲を狭めて求めてください。", byTheta ? "/two_theta_max_deg" : "/d_min_angstrom"));

        IEnumerable<PowderPattern.Peak> sel = res.Peaks;
        if (hasI && minI > 0) sel = sel.Where(p => p.Intensity >= minI);
        if (hasI && sortBy == "intensity") sel = sel.OrderByDescending(p => p.Intensity);
        var list = sel.ToList();
        var shown = list.Take(maxPeaks).ToList();

        int[] planeOut((int H, int K, int L) p) { if (!hex) return [p.H, p.K, p.L]; var a = CrystalGeometry.PlaneTo4(p); return [a.H, a.K, a.I, a.L]; }
        string label((int H, int K, int L) p) => $"({string.Join(" ", planeOut(p))})";
        var electron = source == WaveSource.Electron;
        var peaks = new JsonArray();
        foreach (var p in shown)
        {
            var o = new JsonObject { ["d_angstrom"] = p.DNm * 10, ["two_theta_deg"] = p.TwoThetaRad * 180 / Math.PI };
            if (electron) { o["two_theta_mrad"] = p.TwoThetaRad * 1000; o["g_nm_inv"] = 1 / p.DNm; }
            if (hasI) o["relative_intensity"] = p.Intensity;
            o["multiplicity"] = p.Multiplicity;
            o["reflections"] = new JsonArray([.. p.Reflections.Select(x =>
            {
                var q = new JsonObject { ["hkl"] = new JsonArray([.. planeOut(x.Hkl).Select(v => (JsonNode)v)]), ["multiplicity"] = x.Multiplicity };
                if (hasI) q["relative_intensity"] = x.Intensity;
                return (JsonNode)q;
            })]);
            peaks.Add(o);
        }

        var rangeText = $"d from {F(dMinNm * 10)} Å" + (double.IsFinite(dMaxNm) ? $" to {F(dMaxNm * 10)} Å" : "");
        text.Append($"{r.CrystalId}, {radiation switch { "xray" => "X-rays", "neutron" => "neutrons", _ => "electrons" }}, {waveLabel}; {rangeText}: {res.Peaks.Count} peaks" +
            (list.Count != res.Peaks.Count ? $", {list.Count} with intensity ≥ {F(minI, "0.##")}" : "") + (shown.Count < list.Count ? $", the first {shown.Count} listed" : "") + ".\n");
        text.Append(electron ? "  d (Å)    2θ (mrad)" : "  d (Å)    2θ (°)   ").Append(hasI ? "   I    " : "").Append("  mult  reflections\n");
        foreach (var p in shown.Take(40))
        {
            text.Append($"  {F(p.DNm * 10, "0.0000"),-8} {F(electron ? p.TwoThetaRad * 1000 : p.TwoThetaRad * 180 / Math.PI, electron ? "0.000" : "0.000"),-9}");
            if (hasI) text.Append($" {F(p.Intensity, "0.0"),6}");
            text.Append($"  {p.Multiplicity,4}  {string.Join(" + ", p.Reflections.Select(x => label(x.Hkl)))}\n");
        }
        if (shown.Count > 40) text.Append($"  … {shown.Count - 40} more in peaks[].\n");
        if (hasI && sortBy == "d" && res.Peaks.Count > 0)
            text.Append("Strongest: " + string.Join(", ", list.OrderByDescending(p => p.Intensity).Take(5).Select(p => $"{label(p.Reflections[0].Hkl)} d = {F(p.DNm * 10, "0.###")} Å ({F(p.Intensity, "0")})")) + ".\n");
        if (!hasI && !withI) text.Append("Intensities are not returned for crystals from user files (user's setting); no reflection is left out for its structure factor, so reflections whose intensity is zero for these atom positions may be listed.\n");

        var result = new JsonObject
        {
            ["crystal_id"] = r.CrystalId, ["radiation"] = radiation, ["wavelength_angstrom"] = lambdaNm * 10,
            ["d_min_angstrom"] = dMinNm * 10, ["d_max_angstrom"] = double.IsFinite(dMaxNm) ? dMaxNm * 10 : null,
            ["total_peaks"] = res.Peaks.Count, ["returned_peaks"] = shown.Count, ["intensities_returned"] = hasI,
            ["peaks"] = peaks,
        };
        if (source == WaveSource.Xray)
        {
            result["energy_kev"] = UniversalConstants.Convert.WavelengthToXrayEnergy(lambdaNm) / 1000;
            result["anomalous_dispersion_applied"] = res.AnomalousApplied;
        }
        if (electron) result["voltage_kv"] = args.Has("wavelength_angstrom") ? null : args.Number("voltage_kv", 1, 3000, DefaultVoltageKv);
        result["conventions"] = "d from the cell; 2θ = 2 asin(λ / 2d). Reflections forbidden by the space group (lattice centring, screw axes, glide planes) are left out; " +
            "reflections whose d-spacings agree within 1e-9 form one peak, and reflections equivalent under the Laue class (point group plus inversion, so Friedel pairs) are listed once with their total multiplicity. " +
            "Relative intensity (strongest peak in the range = 100) = |F|² × multiplicity × angular factor, kinematical, with displacement parameters: X-rays (1 + cos² 2θ)/(sin 2θ sin θ) (unpolarized beam, no monochromator), " +
            "neutrons and electrons 1/(sin 2θ sin θ) (for electrons, the intensity per unit length of the ring). The range includes its ends; 2θ = 180° is left out. No absorption, preferred orientation, extinction, dynamical effects or peak profile. Peaks below 1e-6 of the strongest are left out (when intensities are not computed, no reflection is left out for its structure factor). " +
            "X-ray f: Waasmaier-Kirfel" + (res.AnomalousApplied ? " plus f' and f'' at the photon energy (xraylib)" : "") + "; electron f: Kirkland for neutral atoms, Peng for ions; neutron: coherent scattering lengths.";

        if (defaults.Count > 0)
            notes.Add(new McpNote("DEFAULT_APPLIED", "Defaults used: " + string.Join(", ", defaults.Select(d => d.En)) + ".", "既定で補いました: " + string.Join("、", defaults.Select(d => d.Ja)) + "。"));
        notes.AddRange(InputImport.PrivateNotes(r.Notes, r.Origin, policy));
        return McpToolCatalog.Ok(result, text.ToString().TrimEnd(), [.. notes.Distinct()]);
    }
}
