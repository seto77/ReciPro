using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ReciPro.Mcp;

/// <summary>261211Cl 追加 (機能 6 使い勝手): show_result。終わった仕事を ReciPro の画面で開く。
/// 仕事のフォルダーの manifest.json (ローカル) から結晶・向き・条件を読み、それを設定するマクロを書いて、ReciPro を別の窓として /m で起こす。
/// 画面の設定はマクロの関数だけで変える (画面の側に新しい入口を作らない)。応答は起こしたかどうかだけ (結晶の中身・パスは返さない)</summary>
internal static class ShowResult
{
    /// <summary>試験用: 1 なら ReciPro を起こさず、マクロを書くところまで (RECIPRO_MCP_HOME と同じく試験が使う)</summary>
    internal const string NoLaunchEnv = "RECIPRO_MCP_NO_LAUNCH";

    static readonly Regex rxJob = new(@"^job_[0-9a-f]{12}$", RegexOptions.CultureInvariant);

    public static readonly McpToolEntry Tool = new(
        McpTools.MakeTool("show_result", "Show a result in ReciPro",
            // "Open a finished job (simulate_saed, simulate_hrtem, simulate_haadf, simulate_cbed) in ReciPro's own windows on this computer, so the user can look at it, " + // 261218Cl 変更前
            "Open a finished job (simulate_saed, simulate_hrtem, simulate_stem, simulate_cbed) in ReciPro's own windows on this computer, so the user can look at it, " + // 261218Cl 変更 (simulate_haadf を改名)
            "change the conditions and go on there. ReciPro starts as a separate window with the job's crystal, orientation and conditions: " +
            // "simulate_saed in the diffraction simulator (at the last thickness); simulate_hrtem in the image simulator, computed at once; simulate_haadf in the image simulator, " + // 261218Cl 変更前
            "simulate_saed in the diffraction simulator (a dynamical pattern at the last thickness); simulate_hrtem in the image simulator, computed at once; simulate_stem in the image simulator, " +
            "waiting for the user to press Simulate (it takes long); simulate_cbed shows the crystal and orientation in the diffraction simulator, in parallel-beam mode (the user has to switch to the convergent beam and enter the CBED settings again). " +
            "Settings of the windows that the job does not fix keep the user's last values, so the window's numbers can differ slightly from the job's; if a box of the window cannot take a value exactly (limited digits or range), the window says so. " +
            "Works for jobs of earlier sessions too, as long as their crystal is still known (built-in, or kept by import_input).",
            """
            {
              "type": "object",
              "properties": {
                "job_id": { "type": "string", "minLength": 16, "maxLength": 16, "description": "A finished job's id (job_...)." }
              },
              "required": ["job_id"],
              "additionalProperties": false
            }
            """, readOnly: false, idempotent: false),
        // (args, ct) => ValueTask.FromResult(Show(args.String("job_id", 16, 16, required: true))), 変更前
        (args, ct) => ValueTask.FromResult(Show(args.String("job_id", 16, 16, required: true), ct)), // 261220Ch
        ["job_id"]);

    static McpToolException Fail(string code, string message, string suggestion = null) =>
        new(new McpError(code, message, "/job_id", Suggestion: suggestion, Retryable: false));

    // static ModelContextProtocol.Protocol.CallToolResult Show(string jobId) 変更前
    static ModelContextProtocol.Protocol.CallToolResult Show(string jobId, System.Threading.CancellationToken ct = default) // 261220Ch
    {
        if (!rxJob.IsMatch(jobId)) throw Fail("INVALID_ARGUMENT", "job_id is job_ followed by 12 hexadecimal digits.");
        var dir = ResultStore.JobDirectory(jobId);
        // 261220Cl 変更前 (6 行): manifest.json をじかに読み、job_result がする記録の検査を通していなかった
        // JsonNode m;
        // try { m = JsonNode.Parse(File.ReadAllText(Path.Combine(dir, "manifest.json"))); }
        // catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Text.Json.JsonException)
        // {
        //     throw Fail("UNKNOWN_JOB_ID", $"No finished job '{jobId}' is kept on this computer.", "Only jobs that ended successfully can be shown; check job_status.");
        // }
        var m = McpJob.Read(jobId).Manifest // 261220Cl 変更
            ?? throw Fail("UNKNOWN_JOB_ID", $"No finished job '{jobId}' is kept on this computer.", "Only jobs that ended successfully can be shown; check job_status.");
        var tool = (string)m?["tool"];
        if (tool is SavedMacroTools.RunName) // 261220Cl 追加: 結晶も向きも無い
            throw Fail("UNSUPPORTED_JOB", "A macro's job cannot be shown in ReciPro's windows.", "show_result takes simulate_saed, simulate_hrtem, simulate_stem and simulate_cbed jobs.");
        if ((string)m?["state"] != "succeeded" || m["effective"] is not JsonObject eff || m["inputs"]?["crystal_id"] is not { } cid)
            throw Fail("UNKNOWN_JOB_ID", $"The job '{jobId}' has no usable record.");
        // if (tool is not ("simulate_saed" or "simulate_hrtem" or "simulate_haadf" or "simulate_cbed")) // 261218Cl 変更前
        //     throw Fail("UNSUPPORTED_JOB", $"Jobs of {tool} cannot be shown in ReciPro's windows.", "show_result takes simulate_saed, simulate_hrtem, simulate_haadf and simulate_cbed jobs.");
        if (tool is not ("simulate_saed" or "simulate_hrtem" or "simulate_stem" or "simulate_haadf" or "simulate_cbed")) // 261218Cl 変更: simulate_stem (旧名 simulate_haadf の仕事も)
            throw Fail("UNSUPPORTED_JOB", $"Jobs of {tool} cannot be shown in ReciPro's windows.", "show_result takes simulate_saed, simulate_hrtem, simulate_stem and simulate_cbed jobs.");
        var r = CrystalCatalog.Get((string)cid, "/job_id");

        var inv = CultureInfo.InvariantCulture;
        string f(double x) => x.ToString("R", inv);
        // string lit(string s) => "'" + s.Replace("\\", "\\\\").Replace("'", "\\'") + "'"; // マクロ (Python) の文字列 // 261230Cl 変更前: 呼び出しが 1 か所なので下へ展開した
        double[] arr(string k) => eff[k] is JsonArray a ? [.. a.Select(x => (double)x)] : [];
        var rot = arr("rotation_row_major");
        if (rot.Length != 9) throw Fail("UNKNOWN_JOB_ID", $"The job '{jobId}' has no orientation in its record.");
        var notes = new List<McpNote>();
        if (m["inputs"]?["content_sha256"] is JsonValue cv && cv.TryGetValue<string>(out var csha) && csha != r.ContentSha256)
            notes.Add(new McpNote("CRYSTAL_REREAD", "This version of ReciPro reads the crystal slightly differently from the one that ran the job; the window uses the current reading.",
                "計算時の ReciPro と現在の ReciPro では、バージョンの違いにより、読み込んだ結晶構造がわずかに異なります。シミュレータでは、現在のバージョンで読み込んだ結晶構造を使用します。"));

        // 画面の数値の枠は桁と範囲が限られる。設定した値を読み返し、受け付けられなかった値は窓の上で知らせる (codex 査読 r_usability)
        var sb = new StringBuilder();
        sb.Append("# ReciPro MCP show_result: ").Append(jobId).Append(" (").Append(tool).Append(")\n");
        sb.Append("_bad = []\n");
        sb.Append("def _set(o, name, value):\n    setattr(o, name, value)\n    got = getattr(o, name)\n");
        sb.Append("    if not (got == got) or abs(got - value) > 1e-9 * max(1.0, abs(value)):\n        _bad.append('%s: %s -> %s' % (name, repr(value), repr(got)))\n");
        var stem = $"show_{DateTime.UtcNow:yyyyMMdd'T'HHmmss}_{Convert.ToHexStringLower(System.Security.Cryptography.RandomNumberGenerator.GetBytes(3))}"; // 呼ぶたびに別の名 (同じ仕事を続けて開いても上書きしない)
        var cifPath = Path.Combine(dir, stem + ".cif");
        // sb.Append("ReciPro.File.ReadCrystal(").Append(lit(cifPath)).Append(")\n"); // 261230Cl 変更前
        sb.Append("ReciPro.File.ReadCrystal('").Append(cifPath.Replace("\\", "\\\\").Replace("'", "\\'")).Append("')\n"); // 261230Cl 変更: パスをマクロ (Python) の文字列に
        sb.Append("ReciPro.Dir.SetRotationMatrix(").AppendJoin(", ", rot.Select(f)).Append(")\n");

        // 厚さ・焦点外れの系列 (start, step, count)。MCP の系列は等間隔
        void series(string v, string kind, double[] xs)
        {
            sb.Append($"_set({v}, '{kind}', {f(xs[0])})\n");
            if (xs.Length > 1)
                // sb.Append($"_set({v}, 'SerialImage{kind}Start', {f(xs[0])})\n_set({v}, 'SerialImage{kind}Step', {f(xs[1] - xs[0])})\n_set({v}, 'SerialImage{kind}Num', {xs.Length})\n"); // 261218Cl 変更前
                // 261218Cl 変更 (codex2 a3 §D-4): 窓の系列の一覧は数の欄が変わったときだけ作り直される (同じ値の代入では作り直さず、前回の手で直した一覧が残りうる)。
                //  個数をいったん別の値にしてから開始・刻み・個数を入れ、最後の個数の変化で一覧を作り直させる
                sb.Append($"{v}.SerialImage{kind}Num = 1\n_set({v}, 'SerialImage{kind}Start', {f(xs[0])})\n_set({v}, 'SerialImage{kind}Step', {f(xs[1] - xs[0])})\n_set({v}, 'SerialImage{kind}Num', {xs.Length})\n");
        }
        void size(string v)
        {
            var px = eff["image_pixels"]!.AsArray();
            sb.Append($"{v}.ImageSize({(int)px[0]}, {(int)px[1]})\n");
            sb.Append($"if {v}.ImageWidth != {(int)px[0]} or {v}.ImageHeight != {(int)px[1]}: _bad.append('ImageSize: {(int)px[0]} x {(int)px[1]} -> %d x %d' % ({v}.ImageWidth, {v}.ImageHeight))\n");
            sb.Append($"_set({v}, 'ImageResolution', {f((double)eff["pixel_nm"])})\n");
        }
        // string window, last; // 261230Cl 変更前
        string window, last, compute = ""; // 261230Cl 変更: 窓を開く行 (last) と HRTEM の計算の行 (compute) を分けた (旧: 1 つの文字列にして、後で行に割っていた)
        switch (tool)
        {
            case "simulate_saed":
            case "simulate_cbed":
                sb.Append("d = ReciPro.DifSim\nd.Source_Electron()\n");
                sb.Append($"_set(d, 'Energy', {f((double)eff["voltage_kv"])})\n");
                sb.Append("d.Beam_Parallel()\n");
                if (tool == "simulate_saed" && (string)eff["model"] == "kinematical") sb.Append("d.Calc_Kinematical()\n");
                else if (tool == "simulate_saed")
                {
                    sb.Append("d.Calc_Dynamical()\n");
                    sb.Append($"_set(d, 'NumberOfDiffractedWaves', {(int)eff["beams_requested"]})\n");
                    sb.Append($"_set(d, 'Thickness', {f(arr("thickness_nm")[^1])})\n"); // pattern.png と同じ、系列の最後の厚さ
                }
                (last, window) = ("d.Open()\n", tool == "simulate_saed" ? (string)eff["model"] == "kinematical" ? "the diffraction simulator" : "the diffraction simulator (at the last thickness of the series, as in pattern.png)"
                    : "the diffraction simulator (crystal, orientation and voltage only, in parallel-beam mode; switch to the convergent beam and enter the CBED settings again)");
                break;
            case "simulate_hrtem":
            {
                var (ts, ds) = (arr("thickness_nm"), arr("defocus_nm"));
                sb.Append("h = ReciPro.HRTEM\n");
                sb.Append($"_set(h, 'AccVol', {f((double)eff["voltage_kv"])})\n_set(h, 'NumberOfDiffractedWaves', {(int)eff["beams_requested"]})\n");
                sb.Append($"_set(h, 'Cs', {f((double)eff["cs_mm"])})\n_set(h, 'Cc', {f((double)eff["cc_mm"])})\n_set(h, 'DeltaV', {f((double)eff["energy_spread_ev_fwhm"])})\n_set(h, 'Beta', {f((double)eff["beta_mrad"] / 1000)})\n");
                if (eff["aperture_mrad"] is null) sb.Append("h.OpenAperture = True\n");
                else sb.Append($"h.OpenAperture = False\n_set(h, 'ApertureSemiangle', {f((double)eff["aperture_mrad"] / 1000)})\n_set(h, 'ApertureShiftX', 0)\n_set(h, 'ApertureShiftY', 0)\n");
                sb.Append((string)eff["coherence_model"] == "tcc" ? "h.Mode_TCC()\n" : "h.Mode_LinearImage()\n");
                size("h");
                sb.Append(ts.Length == 1 && ds.Length == 1 ? "h.SingleImageMode()\n" : $"h.SerialImageMode({(ts.Length > 1 ? "True" : "False")}, {(ds.Length > 1 ? "True" : "False")})\n");
                series("h", "Thickness", ts);
                series("h", "Defocus", ds);
                // (last, window) = ("h.Open()\nh.Simulate()\n", "the image simulator (HRTEM), computed with the job's conditions"); // 261230Cl 変更前
                (last, compute, window) = ("h.Open()\n", "h.Simulate()\n", "the image simulator (HRTEM), computed with the job's conditions"); // 261230Cl 変更
                break;
            }
            default: // simulate_stem (261218Cl。旧名 simulate_haadf の仕事は defocus_nm が 1 つの数、Cc・エネルギーの幅が無い = 焦点ぶれ 0)
            {
                var ts = arr("thickness_nm");
                double[] ds = eff["defocus_nm"] is JsonArray ? arr("defocus_nm") : [(double)eff["defocus_nm"]]; // 261218Cl 追加
                var det = arr("detector_mrad");
                sb.Append("s = ReciPro.STEM\n");
                sb.Append($"_set(s, 'AccVol', {f((double)eff["voltage_kv"])})\n");
                sb.Append($"_set(s, 'ConvergenceAngle', {f((double)eff["convergence_mrad"])})\n_set(s, 'DetectorInnerAngle', {f(det[0])})\n_set(s, 'DetectorOuterAngle', {f(det[1])})\n");
                // sb.Append($"_set(s, 'AngularResolution', {f((double)eff["angular_step_mrad"])})\n_set(s, 'Defocus', {f((double)eff["defocus_nm"])})\n_set(s, 'Cs', {f((double)eff["cs_mm"])})\n_set(s, 'DeltaV', 0)\n"); // 261218Cl 変更前
                sb.Append($"_set(s, 'AngularResolution', {f(eff["angular_step_mrad"] is JsonValue av && av.TryGetValue<double>(out var given) ? given : 0)})\n_set(s, 'Cs', {f((double)eff["cs_mm"])})\n"); // 261225Cl 変更: "automatic" は 0
                if (eff["cc_mm"] is JsonValue ccv && ccv.TryGetValue<double>(out var cc)) // 261218Cl 追加: 色収差 (Cc と幅で画面の焦点ぶれ Δ が同じになる)
                    sb.Append($"_set(s, 'Cc', {f(cc)})\n_set(s, 'DeltaV', {f((double)eff["energy_spread_ev_fwhm"])})\n");
                else sb.Append("_set(s, 'DeltaV', 0)\n");
                sb.Append($"_set(s, 'EffectiveSourceSize', {f((double)eff["source_fwhm_nm"] * 1000)})\n");
                sb.Append("s.EdxEnabled = False\ns.DisplayBoth()\n"); // 261218Cl 追加 (codex2 a3 §D-5): 仕事は EDX を計算しない (前回の窓の EDX の設定を引き継がない)。表示は全体
                // 261219Cl 追加: 計算の方法。無い仕事 (261219 より前) は入射方向別の方法。先に auto・自動に戻す (前の窓で使った方法の設定を引き継がない。codex2 a18 §C-1) ので、既定と違う値だけを書けばよい
                sb.Append("s.Method = 'auto'\ns.TdsKernel = 'default'\n");
                var isCoset = (string)(eff["method"] ?? eff["stem_method"]) == "shared_matrix"; // 261219Cl 変更: 鍵の名前 (stem_method は 261219 の途中までの仕事)
                // if (isCoset) sb.Append($"s.Method = 'shared_matrix'\n_set(s, 'HolzLayers', {(int)eff["holz_layers"]})\n_set(s, 'ElasticLimit', {f((double)eff["elastic_limit_mrad"])})\n"); // 261220Cl 変更前
                // 261225Cl 変更: 行列共有の設定は方法だけ (HOLZ の層と弾性散乱角の上限は無くなった。前の版の仕事も、新しい計算で開く)
                if (isCoset) sb.Append("s.Method = 'shared_matrix'\n");
                else sb.Append($"s.Method = 'per_direction'\n_set(s, 'NumberOfDiffractedWaves', {(int)eff["beams_requested"]})\n_set(s, 'SliceThickness', {f((double)eff["tds_slice_nm"])})\n");
                if (!isCoset && eff["calculation"]?["holz_both_sides"] is JsonValue hv && hv.TryGetValue<bool>(out var holz)) sb.Append($"s.HolzBothSides = {(holz ? "True" : "False")}\n");
                if (eff["calculation"]?["tds_kernel"] is JsonValue kv && kv.TryGetValue<string>(out var kernel) && !isCoset && kernel == "midpoint") sb.Append($"s.TdsKernel = '{kernel}'\n");
                size("s");
                // sb.Append(ts.Length == 1 ? "s.SingleImageMode()\n" : "s.SerialImageMode(True, False)\n"); // 261218Cl 変更前
                sb.Append(ts.Length == 1 && ds.Length == 1 ? "s.SingleImageMode()\n" : $"s.SerialImageMode({(ts.Length > 1 ? "True" : "False")}, {(ds.Length > 1 ? "True" : "False")})\n");
                series("s", "Thickness", ts);
                series("s", "Defocus", ds); // 261218Cl 追加
                (last, window) = ("s.Open()\n", "the image simulator (STEM), set to the job's conditions; press Simulate there to compute (it takes long)");
                break;
            }
        }
        // sb.Append(last.Split('\n')[0]).Append('\n'); // 窓を開いてから知らせる // 261230Cl 変更前 (2 行)
        // var compute = last.Split('\n').Skip(1).Where(x => x.Length > 0).ToArray(); // HRTEM の計算。合わない値があれば計算せず、直してから押してもらう
        sb.Append(last); // 窓を開いてから知らせる // 261230Cl 変更
        sb.Append("if _bad:\n    import clr\n    clr.AddReference('System.Windows.Forms')\n    from System.Windows.Forms import MessageBox\n");
        sb.Append($"    MessageBox.Show('The window could not take these conditions of the job {jobId} exactly:\\n\\n' + '\\n'.join(_bad) + '\\n\\n" +
            (compute.Length > 0 ? "Nothing was computed. Check the values and press Simulate." : "Results computed in the window can differ from the job.") + "', 'ReciPro - show_result')\n");
        // if (compute.Length > 0) sb.Append("else:\n").Append(string.Join("", compute.Select(x => "    " + x + "\n"))); // 261230Cl 変更前
        if (compute.Length > 0) sb.Append("else:\n    ").Append(compute); // 261230Cl 変更: HRTEM の計算。合わない値があれば計算せず、直してから押してもらう

        // 結晶 (CIF。画面で CIF を開いたのと同じ経路で今の結晶が置き換わり、結晶の一覧は変えない) とマクロを書いてから起こす。書けなければパスを含めずに返す
        var macroPath = Path.Combine(dir, stem + ".mcr");
        try
        {
            ct.ThrowIfCancellationRequested(); // 261220Ch
            File.WriteAllText(cifPath, ConvertCrystalData.ConvertToCIF(r.CreateCrystal()), new UTF8Encoding(false));
            File.WriteAllText(macroPath, sb.ToString(), new UTF8Encoding(false));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            foreach (var x in new[] { cifPath, macroPath }) try { File.Delete(x); } catch (Exception) { } // この呼び出しで書いたもの (名は呼ぶたびに別)
            Console.Error.WriteLine($"[recipro-mcp] show_result: {e.GetType().Name}");
            throw new McpToolException(new McpError("RESULT_WRITE_FAILED", "The files for ReciPro's window could not be written in the job's folder.", Retryable: true));
        }

        var launch = Environment.GetEnvironmentVariable(NoLaunchEnv) != "1";
        if (launch)
        {
            // dotnet ReciPro.dll --mcp で動いているときの ProcessPath は dotnet.exe。そのときは隣の ReciPro.exe を起こす
            var exe = Environment.ProcessPath;
            if (exe == null || Path.GetFileNameWithoutExtension(exe).Equals("dotnet", StringComparison.OrdinalIgnoreCase))
                exe = Path.Combine(AppContext.BaseDirectory, "ReciPro.exe");
            if (!File.Exists(exe))
                throw new McpToolException(new McpError("LAUNCH_FAILED", "ReciPro.exe was not found next to this server, so its window cannot be started.", Retryable: false));
            try
            {
                // シェル経由で起こす: 標準入出力 (MCP の通信路) を子に渡さない。この窓は MCP の接続とは別に動き続ける
                var psi = new ProcessStartInfo(exe) { UseShellExecute = true, WorkingDirectory = dir };
                psi.ArgumentList.Add("/m");
                psi.ArgumentList.Add(macroPath);
                psi.ArgumentList.Add(Program.McpShowArg); // 261220Cl 追加 (codex2 a32 §1-4): 閉じるときに、利用者の結晶リストと設定を上書きしない
                ct.ThrowIfCancellationRequested(); // 261220Ch
                using var p = Process.Start(psi) ?? throw new InvalidOperationException("no process");
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) // 261220Ch
            {
                foreach (var x in new[] { cifPath, macroPath }) try { File.Delete(x); } catch (Exception) { }
                throw;
            }
            catch (Exception e)
            {
                Console.Error.WriteLine($"[recipro-mcp] show_result: {e.GetType().Name}");
                throw new McpToolException(new McpError("LAUNCH_FAILED", "ReciPro's window could not be started on this computer.", Retryable: true));
            }
        }
        return McpTools.Ok(new JsonObject { ["job_id"] = jobId, ["tool"] = tool, ["launched"] = launch, ["window"] = window },
            launch ? $"Started ReciPro with the job {jobId} in {window}. If the window cannot take a condition exactly, it says so there. The window works on its own; closing it does not affect this session. It does not save ReciPro's settings and crystal list when it closes; macros that the user adds or edits there are saved."
                : $"Prepared the job {jobId} for {window}, but did not start ReciPro ({NoLaunchEnv} is set).",
            Disclosure.PrivateNotes(notes, r.Origin, ResultStore.ReturnPolicy)); // 261220Cl 変更: 旧 notes。ほかのツールと同じ開示の規則を通す
    }
}
