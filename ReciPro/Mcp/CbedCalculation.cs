using MathNet.Numerics; // Complex.MagnitudeSquared
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace ReciPro.Mcp;

/// <summary>261211Cl 追加: simulate_cbed (収束電子回折、Bloch 波法)。画面 (FormDiffractionSimulatorCBED) と同じ入射の方向の格子 (一辺 ceil(2α/刻み) の正方格子の円の中) と
/// 従来のビームの選び方で <see cref="BetheMethod.RunCBED"/> を呼び、終わりを仕事の糸で待つ。晶帯軸の対称は使う (結果は丸めの範囲で同じ、画面も使う) (261230Cl 訂正)</summary>
internal static class CbedCalculation
{
    const double DefaultVoltageKv = 200, DefaultThicknessNm = 50, DefaultConvergenceMrad = 6, DefaultStepMrad = 0.1;
    const int DefaultBeams = 64, MaxThicknessPoints = 41, MaxDivision = CbedGrid.MaxDivision; // 261212Ch 旧値 600
    /// <summary>振幅の配列 (方向ごとの振幅・円盤の生の振幅・重なりを足した振幅の 3 組と disks.npy) の見積もりの上限</summary>
    const long MaxAmplitudeBytes = CbedGrid.MaxAmplitudeBytes; // 261212Ch 旧値 2L << 30

    public static readonly McpToolEntry SimulateCbedTool = new(
        McpTools.MakeTool("simulate_cbed", "Simulate CBED",
            "Start a dynamical convergent-beam electron diffraction calculation (Bloch-wave method; the same incident-direction grid and beam selection as the ReciPro CBED window) for a crystal_id from resolve_crystal. " +
            "The probe is a cone of half-angle convergence_mrad sampled every angular_step_mrad; each disk pixel is one incident direction. " +
            "zone is a zone axis [u,v,w] or, for hexagonal axes, [U,V,T,W] with U+V+T=0. thickness_nm is one value or a series {start, stop, step} (end points included, up to 41 points). " +
            "Intensity is |psi_g|^2 for a unit incident amplitude in each incident direction. Returns a job_id at once: call job_status, which waits for the end, then job_result. " +
            "Results: the pattern at the last thickness, the 000 (bright-field) disk at every thickness, a table of disk-averaged intensities, and every disk as a NumPy array (disks.npy). " +
            "Defaults the server fills in are reported in notes[]; pass them on to the user.",
            """
            {
              "type": "object",
              "properties": {
                "crystal_id": { "type": "string", "minLength": 1, "maxLength": 160 },
                "zone": { "type": "array", "items": { "type": "integer", "minimum": -999, "maximum": 999 }, "minItems": 3, "maxItems": 4, "default": [0, 0, 1],
                          "description": "Zone axis [u,v,w], or [U,V,T,W] (hexagonal axes, U+V+T=0). Points to the viewer; electrons travel along -Z." },
                "up_hkl": { "type": "array", "items": { "type": "integer", "minimum": -999, "maximum": 999 }, "minItems": 3, "maxItems": 3,
                            "description": "Plane (hkl) whose normal points up (+Y) in the pattern; must satisfy hu+kv+lw=0. Omitted: the same rule as the ReciPro window ([001] -> (100))." },
                "voltage_kv": { "type": "number", "minimum": 1, "maximum": 1000, "default": 200 },
                "convergence_mrad": { "type": "number", "exclusiveMinimum": 0, "maximum": 100, "default": 6, "description": "Probe semi-angle (mrad). Disks overlap when it exceeds the Bragg angle." },
                "angular_step_mrad": { "type": "number", "exclusiveMinimum": 0, "maximum": 10, "default": 0.1,
                                       "description": "Angular size of one disk pixel (mrad). A disk is ceil(2 x convergence / step) pixels across (at most 600)." },
                "beams": { "type": "integer", "minimum": 8, "maximum": 1000, "default": 64, "description": "Number of Bloch waves (beams) in the basis; each beam is one disk." },
                "thickness_nm": {
                  "oneOf": [
                    { "type": "number", "exclusiveMinimum": 0, "maximum": 10000 },
                    { "type": "object",
                      "properties": { "start": { "type": "number", "exclusiveMinimum": 0, "maximum": 10000 }, "stop": { "type": "number", "exclusiveMinimum": 0, "maximum": 10000 }, "step": { "type": "number", "minimum": 0.000001, "maximum": 10000 } },
                      "required": ["start", "stop", "step"], "additionalProperties": false }
                  ],
                  "default": 50
                }
              },
              "required": ["crystal_id"],
              "additionalProperties": false
            }
            """, readOnly: false, idempotent: false),
        // (args, ct) => ValueTask.FromResult(Start(args)), 変更前
        (args, ct) => ValueTask.FromResult(Start(args, ct)), // 261220Ch
        ["crystal_id", "zone", "up_hkl", "voltage_kv", "convergence_mrad", "angular_step_mrad", "beams", "thickness_nm"]);

    sealed record Request(ResolvedCrystal Crystal, int[] ZoneInput, (int U, int V, int W) Axis, (int H, int K, int L) Up, double VoltageKv,
        double ConvergenceMrad, double StepMrad, int Division, int Beams, double[] Thicknesses, JsonNode RawArguments);

    /// <summary>方向の正方格子 (一辺 div) の i 番目が円の中か (<see cref="BetheMethod"/> の CbedInside と同じ式)</summary>
    static bool Inside(int i, int div)
    {
        double r = div / 2.0, x = i % div - r + 0.5, y = i / div - r + 0.5;
        return x * x + y * y <= r * r;
    }

    /// <summary>入力を確かめ、既定を補って、仕事を始める</summary>
    // static ModelContextProtocol.Protocol.CallToolResult Start(McpArgs args) 変更前
    static ModelContextProtocol.Protocol.CallToolResult Start(McpArgs args, CancellationToken requestToken = default) // 261220Ch
    {
        var crystal = CrystalCatalog.Get(args.String("crystal_id", 1, 160, required: true));
        var notes = new List<McpNote>(crystal.Notes);
        var defaults = new List<(string En, string Ja)>();
        void addDefault(string en, string ja) => defaults.Add((en, ja));
        var (zoneIn, axis, upIn) = SaedCalculation.ReadOrientation(args, crystal, notes, addDefault);

        var voltage = args.Number("voltage_kv", 1, 1000, double.NaN);
        if (double.IsNaN(voltage)) { voltage = DefaultVoltageKv; addDefault($"accelerating voltage {DefaultVoltageKv} kV", $"加速電圧 {DefaultVoltageKv} kV"); }
        var conv = args.Number("convergence_mrad", 0, 100, double.NaN, minExclusive: true);
        if (double.IsNaN(conv)) { conv = DefaultConvergenceMrad; addDefault($"convergence semi-angle {DefaultConvergenceMrad} mrad", $"収束半角 {DefaultConvergenceMrad} mrad"); }
        var step = args.Number("angular_step_mrad", 0, 10, double.NaN, minExclusive: true);
        if (double.IsNaN(step)) { step = DefaultStepMrad; addDefault($"angular step {DefaultStepMrad} mrad", $"ディスクの解像度 {DefaultStepMrad} mrad/px"); }
        var division = (int)Math.Ceiling(conv * 2 / step); // 画面 (FormDiffractionSimulatorCBED.Division) と同じ式
        if (division < 2)
            throw new McpToolException(new McpError("INVALID_ARGUMENT", $"angular_step_mrad {step} is too coarse for convergence {conv} mrad (fewer than 2 pixels across a disk).", "/angular_step_mrad",
                Suggestion: $"Use a step of at most {conv:0.###} mrad."));
        if (division > MaxDivision)
            throw new McpToolException(new McpError("TOO_MANY_POINTS", $"{division} pixels across a disk; at most {MaxDivision}.", "/angular_step_mrad",
                Suggestion: $"Use angular_step_mrad of at least {Math.Ceiling(conv * 2 / MaxDivision * 1000) / 1000:0.###} mrad, or a smaller convergence."));
        var beams = args.Int("beams", 8, 1000, -1);
        if (beams < 0) { beams = DefaultBeams; addDefault($"{DefaultBeams} beams (Bloch waves)", $"回折波の数 {DefaultBeams}"); }

        double[] thicknesses;
        if (!args.Has("thickness_nm")) { thicknesses = [DefaultThicknessNm]; addDefault($"thickness {DefaultThicknessNm} nm", $"試料厚さ {DefaultThicknessNm} nm"); }
        else
        {
            var t = args.Raw("thickness_nm");
            // thicknesses = t.ValueKind == JsonValueKind.Object ? SaedCalculation.ThicknessSeries(t, MaxThicknessPoints) : [McpArgs.NumberOf(t, "thickness_nm", 0, 10000)]; // 261211Cl 変更前 (codex2 査読 #3)
            // 261211Cl 変更: 厚さは正 (当時の核は先頭の厚さの振幅が 0 の画素を円盤の外と見て重なりを足さなかった。厚さ 0 では回折の円盤が全部 0) (261230Cl 訂正)
            thicknesses = t.ValueKind == JsonValueKind.Object ? SaedCalculation.ThicknessSeries(t, MaxThicknessPoints, 10000, positive: true) : [McpArgs.NumberOf(t, "thickness_nm", 0, 10000, minExclusive: true, expected: SaedCalculation.NumberOrSeries)];
        }

        var directions = Enumerable.Range(0, division * division).Count(i => Inside(i, division));
        // var bytes = 3L * 16 * beams * directions * thicknesses.Length; // 261211Cl 変更前 (codex2 査読 #6: 円盤の 2 組は正方形の全画素で持つ)
        // 261211Cl 変更: 方向ごとの振幅 (円の中) + 円盤の生の振幅と重なりを足した振幅 (正方形の全画素) + disks.npy の float32
        // var bytes = 16L * beams * thicknesses.Length * (directions + 2L * division * division) + 4L * beams * thicknesses.Length * division * division; // 261212Ch 変更前
        var bytes = CbedGrid.AmplitudeBytes(beams, thicknesses.Length, directions, division);
        if (bytes > MaxAmplitudeBytes)
            throw new McpToolException(new McpError("TOO_LARGE", $"About {bytes / (1 << 20):#,0} MiB of amplitudes ({beams} beams x {division} x {division} pixels x {thicknesses.Length} thicknesses); at most {MaxAmplitudeBytes / (1 << 20):#,0} MiB.",
                "/thickness_nm", Suggestion: "Use fewer thicknesses, fewer beams, or a larger angular_step_mrad."));

        if (defaults.Count > 0)
            notes.Add(new McpNote("DEFAULT_APPLIED", "Defaults used: " + string.Join(", ", defaults.Select(d => d.En)) + ".",
                "次の項目には既定値を使用しました: " + string.Join("、", defaults.Select(d => d.Ja)) + "。"));

        var request = new Request(crystal, zoneIn, axis, upIn == null ? default : (upIn[0], upIn[1], upIn[2]), voltage, conv, step, division, beams, thicknesses, args.ToJson());
        // var job = McpJobs.Start("simulate_cbed", crystal.Origin, (job, ct) => Run(request, notes, job, ct)); // 261212Ch 変更前
        // var job = McpJobs.Start("simulate_cbed", crystal, (job, ct) => Run(request, notes, job, ct), request.RawArguments); // 261212Ch 変更前
        var job = McpJobs.Start("simulate_cbed", crystal, (job, ct) => Run(request, notes, job, ct), request.RawArguments, requestToken: requestToken); // 261220Ch
        var o = new JsonObject { ["job_id"] = job.Id, ["state"] = job.State, ["directions"] = directions, ["disk_pixels_across"] = division, ["thickness_points"] = thicknesses.Length };
        // return McpTools.Ok(o, $"Started job {job.Id} (CBED, ...)"); // 261211Cl 変更前
        return McpJobs.Started(job, o, $"Started job {job.Id} (CBED, {directions:#,0} incident directions, {thicknesses.Length} thickness point(s)). Call job_status, which waits for the end, then job_result.");
    }

    /// <summary>計算の本体 (仕事の糸で動く)</summary>
    static McpJobs.Output Run(Request q, List<McpNote> notes, McpJob job, CancellationToken ct)
    {
        var started = DateTime.UtcNow;
        var crystal = q.Crystal.CreateCrystal();
        var (rotation, up) = CrystalOrientation.FromZoneAxis(crystal, q.Axis, q.Up);
        crystal.RotationMatrix = new Matrix3D(rotation); // 画面と同じく、結晶の向き = 計算の基準の向き
        // 261221Ch 変更前
        // var bethe = new BetheMethod(crystal) { CbedLegacyUseSymmetry = true };
        var bethe = new BetheMethod(crystal); // 261221Ch 変更: GUI と同じく RunCBED の既定で検査する。

        // 入射の方向 (画面の buttonSimulate_Click と同じ格子)
        int div = q.Division;
        /* 261212Ch 変更前。共通の CbedGrid に移動
        double sin = Math.Sin(q.ConvergenceMrad / 1000), radius = div / 2.0;
        var dirs = new Vector3DBase[div * div];
        for (int h = 0; h < div; h++)
            for (int w = 0; w < div; w++)
            {
                var x = (w - radius + 0.5) / (radius - 0.5) * sin;
                var y = -(h - radius + 0.5) / (radius - 0.5) * sin; // 結晶の座標系は X 右・Y 上・Z 手前なので Y を反転
                dirs[h * div + w] = new Vector3DBase(x, y, -Math.Sqrt(1 - x * x - y * y));
            }
        */
        var dirs = CbedGrid.Directions(div, q.ConvergenceMrad / 1000);
        var threads = McpJobs.ThreadCap;
        // var solver = BetheMethod.EigenEnabled ? BetheMethod.Solver.Eigen_Eigen : BetheMethod.Solver.Auto; // Auto は native が無いとき managed で解く (本数は全 CPU) // 261211Cl 変更前 (codex2 査読 #8)
        var solver = BetheMethod.EigenEnabled ? BetheMethod.Solver.Eigen_Eigen : BetheMethod.Solver.Eigen_MKL; // 261211Cl 変更: native が無いときは managed (MathNet、名は旧い) を名指す。Auto は本数を全 CPU に上書きする
        BetheMethod.CbedRunInfo info = null;
        void progress(object s, ProgressChangedEventArgs e)
        {
            if ((e.UserState as string ?? "").StartsWith("Compiling disks", StringComparison.Ordinal)) job.Progress("compiling disks", e.ProgressPercentage, 1000);
            else job.Progress("eigen solutions (incident directions)", e.ProgressPercentage, info?.ValidDirectionCount);
        }
        bethe.CBED_ProgressChanged += progress;
        var sw = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            McpJobs.RunWorker(h => bethe.CBED_Completed += h, h => bethe.CBED_Completed -= h,
                () => info = bethe.RunCBED(q.Beams, q.VoltageKv, rotation, q.Thicknesses, dirs, false, solver, threads, BetheMethod.CbedBeamSelectionMethod.Legacy),
                bethe.CancelCBED, ct);
        }
        finally { bethe.CBED_ProgressChanged -= progress; }
        var seconds = sw.Elapsed.TotalSeconds;
        var r = bethe.ResultCbed ?? throw new InvalidOperationException("The CBED calculation finished without a result.");
        job.Progress("writing results", 1, 1);

        var nT = q.Thicknesses.Length;
        var nB = r.Beams.Length;
        int nPix = div * div;
        var inside = Enumerable.Range(0, nPix).Select(i => Inside(i, div)).ToArray();
        var nIn = inside.Count(x => x);
        var hkl = r.Beams.Select(b => b.Index).ToArray();
        var gxy = r.Beams.Select(b => new[] { b.Vec.X, b.Vec.Y }).ToArray();
        var dNm = r.Beams.Select(b => b.Vec.Length > 0 ? 1 / b.Vec.Length : (double?)null).ToArray();

        // 強度: 円盤ごとの平均と最大、全画素 (npy: [厚さ][円盤][行][列]、円の外は NaN)
        var mean = new double[nB][];
        var peak = new double[nB][];
        var cube = new float[(long)nT * nB * nPix];
        for (int g = 0; g < nB; g++) { mean[g] = new double[nT]; peak[g] = new double[nT]; }
        Parallel.For(0, nT * nB, new ParallelOptions { MaxDegreeOfParallelism = threads }, tg =>
        {
            int t = tg / nB, g = tg % nB;
            var raw = r.Disks[t][g].RawAmplitudes;
            double sum = 0, max = 0;
            long o = ((long)t * nB + g) * nPix;
            for (int i = 0; i < nPix; i++)
            {
                if (!inside[i]) { cube[o + i] = float.NaN; continue; }
                var v = raw[i].MagnitudeSquared();
                cube[o + i] = (float)v;
                sum += v; if (v > max) max = v;
            }
            mean[g][t] = sum / nIn; peak[g][t] = max;
        });
        if (cube.Any(v => float.IsInfinity(v)) || mean.Any(m => m.Any(v => !double.IsFinite(v))))
            throw new McpToolException(new McpError("NUMERIC_FAILURE", "CBED: some disk intensities are not finite."));

        // 並び: 000 を先頭に、系列の中の最大の平均強度の大きい順。上位 5 組は全厚さで同じ平均強度 (等価な円盤) をまとめる。許容は回折の円盤の最大の 1 %
        //   (方向の正方格子は 3 回・6 回の回転で移らないので、等価な円盤の平均が標本化で 0.3 % ほどずれる。石英 [0001] の {11-20}、60 画素)
        var maxOf = mean.Select(x => x.Max()).ToArray();
        var order = Enumerable.Range(0, nB).OrderBy(j => hkl[j] == (0, 0, 0) ? 0 : 1).ThenByDescending(j => maxOf[j]).ThenBy(j => hkl[j]).ToArray();
        const double groupTolerance = 1e-2;
        var tol = groupTolerance * Math.Max(1e-300, Enumerable.Range(0, nB).Where(j => hkl[j] != (0, 0, 0)).Select(j => maxOf[j]).DefaultIfEmpty(0).Max());
        var groups = new List<List<int>>();
        foreach (var j in Enumerable.Range(0, nB).Where(j => hkl[j] != (0, 0, 0)).OrderByDescending(j => maxOf[j]).ThenBy(j => hkl[j]))
        {
            var gr = groups.FirstOrDefault(gr => Enumerable.Range(0, nT).All(i => Math.Abs(mean[gr[0]][i] - mean[j][i]) <= tol));
            if (gr != null) gr.Add(j);
            else if (groups.Count < 5) groups.Add([j]);
            else if (maxOf[j] < maxOf[groups[^1][0]] - tol) break;
        }

        var table = new McpTable(
            [("disk_index", "integer", "index of the disk in disks.npy"), ("h", "integer", ""), ("k", "integer", ""), ("l", "integer", ""), ("d", "number", "nm"),
             ("g_x", "number", "1/nm"), ("g_y", "number", "1/nm"), ("thickness", "number", "nm"),
             // ("mean_intensity", "number", "|psi_g|^2 averaged over the incident directions in the probe cone"), ("max_intensity", "number", "|psi_g|^2, brightest pixel of the disk")], // 261211Cl 変更前 (codex2 査読: 単位の欄のコンマ・平均の意味)
             ("mean_intensity", "number", "|psi_g|^2 averaged with equal weights over the computed incident directions (grid points inside the circle)"), ("max_intensity", "number", "|psi_g|^2 at the brightest pixel of the disk")],
            [.. order.SelectMany(j => Enumerable.Range(0, nT).Select(i => new object[]
                { j, hkl[j].H, hkl[j].K, hkl[j].L, dNm[j], gxy[j][0], gxy[j][1], q.Thicknesses[i], mean[j][i], peak[j][i] }))]);

        var kvac = UniversalConstants.Convert.EnergyToElectronWaveNumber(q.VoltageKv); // 1/nm (= 1/λ)
        // var diskRadius = kvac * sin; // 261212Ch 変更前
        var diskRadius = kvac * Math.Sin(q.ConvergenceMrad / 1000);
        var zolz = new Func<(int H, int K, int L), bool>(x => x.H * q.Axis.U + x.K * q.Axis.V + x.L * q.Axis.W == 0);
        var hexLabels = q.ZoneInput.Length == 4;
        string label((int H, int K, int L) x) => hexLabels ? $"{x.H} {x.K} {-(x.H + x.K)} {x.L}" : $"{x.H} {x.K} {x.L}";
        // 261211Cl 変更 (codex2 査読 #1・#2): 円盤の中心と半径は画面 (FormDiffractionSimulatorCBED.setDisks) と同じ投影。カメラ長 1 の平面で中心 = (gX, gY) / (k − gZ)、
        //   半径 = tan α。図はそれを k 倍して 1/nm の目盛りにする (0 次ラウエ帯では g と同じ、高次ラウエ帯の円盤は k/(k − gZ) だけ外へ)。
        //   重なりは表示する全円盤の組で判定する (以前は 000 と最も近い 0 次ラウエ帯の 1 組だけ)
        var proj = r.Beams.Select(b => new[] { b.Vec.X * kvac / (kvac - b.Vec.Z), b.Vec.Y * kvac / (kvac - b.Vec.Z) }).ToArray();
        var projRadius = kvac * Math.Tan(q.ConvergenceMrad / 1000);
        (int A, int B, double D) closest = (-1, -1, double.PositiveInfinity);
        for (int a = 0; a < nB; a++)
            for (int c = a + 1; c < nB; c++)
            {
                double dx = proj[a][0] - proj[c][0], dy = proj[a][1] - proj[c][1], d = Math.Sqrt(dx * dx + dy * dy);
                if (d < closest.D) closest = (a, c, d);
            }
        if (closest.A >= 0 && closest.D < 2 * projRadius)
        {
            var sepMrad = Math.Atan(closest.D / kvac) * 1000;
            notes.Add(new McpNote("DISKS_OVERLAP",
                $"The disks overlap: ({label(hkl[closest.A])}) and ({label(hkl[closest.B])}) are {sepMrad:0.###} mrad apart, less than twice the convergence semi-angle {q.ConvergenceMrad:0.###} mrad. Where disks overlap, pattern.png shows the sum of their intensities (as the ReciPro window does); disks.csv and disks.npy keep each disk's own intensity.",
                $"({label(hkl[closest.A])}) と ({label(hkl[closest.B])}) のディスクの中心間隔は {sepMrad:0.###} mrad で、収束半角 {q.ConvergenceMrad:0.###} mrad の 2 倍より小さいため、ディスクが重なっています。pattern.png では、重なった部分に各ディスクの強度の和を表示します (ReciPro の CBED シミュレーションと同じ)。disks.csv と disks.npy には、ディスクごとの強度を保存しています。"));
        }

        // 成果物
        var dir = job.Directory;
        var zoneText = "[" + string.Join(" ", q.ZoneInput) + "]";
        var name = q.Crystal.Record.name?.Trim();
        var artifacts = new List<McpArtifact>();
        var last = nT - 1;
        // var (patternPng, window, hidden) = DrawPattern(r.Disks[last], div, sin, kvac, hkl, gxy, mean.Select(m => m[last]).ToArray(), label, zolz, // 261211Cl 変更前
        var (patternPng, window, hidden) = DrawPattern(r.Disks[last], div, projRadius, hkl, proj, mean.Select(m => m[last]).ToArray(), label, zolz, // 261211Cl 変更: 画面と同じ投影
            $"{name}  {zoneText}  {q.VoltageKv:0.###} kV  α = {q.ConvergenceMrad:0.###} mrad  t = {q.Thicknesses[last]:0.###} nm");
        artifacts.Add(ResultStore.Write(dir, "pattern", "figure", "image/png", "pattern.png", patternPng,
            // new JsonObject { ["thickness_nm"] = q.Thicknesses[last], ["description"] = $"CBED pattern, gray level ∝ intensity^0.5 (common to all disks); |g| ≤ {window:0.##} nm⁻¹ shown; labels on the strongest disks." })); // 261211Cl 変更前
            new JsonObject { ["thickness_nm"] = q.Thicknesses[last], ["description"] = $"CBED pattern, gray level ∝ intensity^0.5 (common to all disks); disk centers k·(g_x, g_y)/(k − g_z) and radius k·tan(alpha) as in the ReciPro window; |g| ≤ {window:0.##} nm⁻¹ shown; overlaps show the sum of intensities; labels on the strongest disks." })); // 261211Cl 変更
        var zero = Array.FindIndex(hkl, x => x == (0, 0, 0));
        if (zero >= 0)
            artifacts.Add(ResultStore.Write(dir, "bright_field", "figure", "image/png", "bright_field.png",
                DrawBrightField(r.Disks, zero, div, q.Thicknesses, $"{name}  {zoneText}  000 disk"),
                new JsonObject { ["description"] = "The 000 (bright-field) disk at each thickness, linear gray scale with one maximum for all thicknesses." }));
        // artifacts.Add(ResultStore.Write(dir, "disks", "data", "application/x-npy", "disks.npy", ResultStore.Npy(cube, [nT, nB, div, div]), // 261211Cl 変更前 (codex2 査読 #6: 配列全体の写しを作っていた)
        artifacts.Add(ResultStore.WriteNpy(dir, "disks", "data", "disks.npy", cube, [nT, nB, div, div],
            new JsonObject
            {
                ["shape"] = new JsonArray(nT, nB, div, div), ["dtype"] = "float32",
                ["description"] = "|psi_g|^2 [thickness][disk][row][column]; disk = disk_index of the table; row 0 is the top (+Y), column 0 the left (-X) of the probe cone; NaN outside the cone.",
            }));
        artifacts.Add(ResultStore.WriteCsv(dir, "table", table, "disks.csv"));

        // 要約
        var inv = CultureInfo.InvariantCulture;
        var rot = new[] { rotation.E11, rotation.E12, rotation.E13, rotation.E21, rotation.E22, rotation.E23, rotation.E31, rotation.E32, rotation.E33 };
        var summary = new JsonObject
        {
            ["crystal_id"] = q.Crystal.CrystalId,
            ["crystal_name"] = name,
            ["zone_input"] = new JsonArray([.. q.ZoneInput.Select(x => (JsonNode)x)]),
            ["zone_used"] = new JsonArray(q.Axis.U, q.Axis.V, q.Axis.W),
            ["up_hkl_used"] = new JsonArray(up.H, up.K, up.L),
            ["rotation_row_major"] = new JsonArray([.. rot.Select(x => (JsonNode)x)]),
            ["voltage_kv"] = q.VoltageKv,
            ["convergence_mrad"] = q.ConvergenceMrad,
            ["angular_step_mrad"] = q.StepMrad,
            ["direction_spacing_mrad"] = 2000 * Math.Sin(q.ConvergenceMrad / 1000) / (div - 1), // 261220Cl 追加 (codex2 a32 §3-5): 実際の格子の間隔 (CbedGrid.Directions)
            ["disk_pixels_across"] = div,
            ["incident_directions"] = nIn,
            ["disk_radius_nm_inv"] = diskRadius,
            ["beams_requested"] = q.Beams,
            ["beams_used"] = nB,
            ["thickness_points"] = nT,
            ["thickness_nm_first"] = q.Thicknesses[0],
            ["thickness_nm_last"] = q.Thicknesses[^1],
            // ["intensity_definition"] = "|psi_g|^2 for a unit incident amplitude in each incident direction; mean_intensity averages it over the probe cone.", // 261211Cl 変更前
            ["intensity_definition"] = "|psi_g|^2 for a unit incident amplitude in each incident direction; mean_intensity averages it with equal weights over the computed directions (the points of the square grid inside the circle; on a coarse grid they need not lie within the convergence semi-angle).",
            ["index_note"] = hexLabels ? "Table indices are (h k l); the four-index form is (h k i l) with i = -(h+k)." : null,
            ["symmetry_used"] = string.IsNullOrEmpty(r.SymmetryDetail) ? null : r.SymmetryDetail,
            ["disk_grouping"] = $"Disks whose mean intensities agree at every thickness within {groupTolerance:P0} of the strongest diffracted disk share one entry (same_intensity_hkl); the square grid of directions breaks 3- and 6-fold symmetry slightly. The table keeps every disk.",
            ["strongest_disks"] = new JsonArray([.. groups.Select(gr => (JsonNode)new JsonObject
            {
                ["hkl"] = new JsonArray(hkl[gr[0]].H, hkl[gr[0]].K, hkl[gr[0]].L), ["label"] = label(hkl[gr[0]]), ["d_nm"] = dNm[gr[0]],
                ["same_intensity_hkl"] = new JsonArray([.. gr.Skip(1).Select(x => (JsonNode)new JsonArray(hkl[x].H, hkl[x].K, hkl[x].L))]),
                ["max_mean_intensity"] = maxOf[gr[0]], ["thickness_nm_at_max"] = q.Thicknesses[Array.IndexOf(mean[gr[0]], maxOf[gr[0]])],
                ["mean_intensity_last"] = mean[gr[0]][^1],
            })]),
            ["bright_field_mean_last"] = zero >= 0 ? mean[zero][^1] : null,
            ["elapsed_s"] = Math.Round(seconds, 2),
        };
        summary["text"] = $"CBED of {name} ({q.Crystal.RecordKey}) along {zoneText}" + (hexLabels ? $" (= [{q.Axis.U} {q.Axis.V} {q.Axis.W}])" : "")
            + $", {q.VoltageKv.ToString(inv)} kV, convergence {q.ConvergenceMrad.ToString(inv)} mrad ({nIn:#,0} directions), {nB} beams, "
            + (nT == 1 ? $"thickness {q.Thicknesses[0].ToString(inv)} nm." : $"{nT} thicknesses {q.Thicknesses[0].ToString(inv)}–{q.Thicknesses[^1].ToString(inv)} nm.")
            // + (zero >= 0 ? $" Bright-field disk mean {mean[zero][^1].ToString("0.####", inv)} at the last thickness." : "") // 261212Cl 変更前 (小さい値が 0 と出た)
            + (zero >= 0 ? $" Bright-field disk mean {mean[zero][^1].ToString("G4", inv)} at the last thickness." : "") // 261212Cl 変更
            // + " Strongest diffracted disks (mean over the cone): " + string.Join(", ", groups.Select(gr => $"({label(hkl[gr[0]])})" + (gr.Count > 1 ? $" and {gr.Count - 1} equivalent" : "") // 261211Cl 変更前 (codex2 査読: 等価とは確かめていない)
            + " Strongest diffracted disks (mean over the cone): " + string.Join(", ", groups.Select(gr => $"({label(hkl[gr[0]])})" + (gr.Count > 1 ? $" and {gr.Count - 1} more of the same mean intensity" : "")
                // + $" max {maxOf[gr[0]].ToString("0.####", inv)} at {q.Thicknesses[Array.IndexOf(mean[gr[0]], maxOf[gr[0]])].ToString(inv)} nm")) + "."; // 261212Cl 変更前 (小さい値が 0 と出た)
                + $" max {maxOf[gr[0]].ToString("G4", inv)} at {q.Thicknesses[Array.IndexOf(mean[gr[0]], maxOf[gr[0]])].ToString(inv)} nm")) + "."; // 261212Cl 変更

        // manifest (最後に確定)
        var manifest = new JsonObject
        {
            ["schema_version"] = 1,
            ["job_id"] = job.Id,
            ["tool"] = "simulate_cbed",
            ["state"] = "succeeded",
            ["started_utc"] = started.ToString("O"),
            ["finished_utc"] = DateTime.UtcNow.ToString("O"),
            ["software"] = ResultStore.Software(),
            ["inputs"] = new JsonObject
            {
                ["crystal_id"] = q.Crystal.CrystalId, ["record_key"] = q.Crystal.RecordKey, ["content_sha256"] = q.Crystal.ContentSha256,
                // ["source"] = "AMCSD.cdb4 (bundled)", ["citation"] = q.Crystal.Citation, // 261211Cl 変更前 (利用者の CIF)
                ["source"] = q.Crystal.SourceText, ["source_sha256"] = q.Crystal.SourceSha256, ["citation"] = q.Crystal.Citation, // 261211Cl 変更
                ["temperature_k"] = q.Crystal.TemperatureK, ["pressure_gpa"] = q.Crystal.PressureGpa,
                // ["handedness"] = q.Crystal.Material?.Handedness, // 261218Cl 変更前
                ["handedness"] = q.Crystal.Handedness, // 261218Cl 変更 (codex2 repo_structure a4 §3.2: Material を直接読まない)
            },
            ["provenance"] = new JsonObject { ["origin"] = q.Crystal.Origin },
            ["requested"] = q.RawArguments,
            ["effective"] = new JsonObject
            {
                ["zone_input"] = summary["zone_input"]!.DeepClone(), ["zone_used"] = summary["zone_used"]!.DeepClone(),
                ["up_hkl_used"] = summary["up_hkl_used"]!.DeepClone(), ["rotation_row_major"] = summary["rotation_row_major"]!.DeepClone(),
                ["axes"] = "+Z = zone axis toward the viewer (electrons travel along -Z), +Y = normal of up_hkl, +X = Y x Z",
                ["voltage_kv"] = q.VoltageKv, ["convergence_mrad"] = q.ConvergenceMrad, ["angular_step_mrad"] = q.StepMrad,
                ["incident_direction_grid"] = $"{div} x {div} square grid of tilts (x, y) = ((w - {div}/2 + 0.5), -(h - {div}/2 + 0.5)) / ({div}/2 - 0.5) x sin(alpha); the {nIn} points inside the circle are computed",
                ["beams_requested"] = q.Beams, ["beams_used"] = nB,
                ["thickness_nm"] = new JsonArray([.. q.Thicknesses.Select(x => (JsonNode)x)]),
                ["calculation"] = new JsonObject
                {
                    ["method"] = "Bloch wave (BetheMethod.RunCBED), one eigen solution per incident direction",
                    ["beam_selection_requested"] = r.Requested.ToString(), ["beam_selection_used"] = r.Used.ToString(),
                    // ["solver"] = r.Solver, ["threads"] = BetheMethod.EigenEnabled ? threads : Environment.ProcessorCount, // 261211Cl 変更前
                    ["solver"] = r.Solver, ["threads"] = threads, // 261211Cl 変更 (円盤の組み立ての並列は核が全 CPU で行う)
                    ["zone_axis_symmetry"] = string.IsNullOrEmpty(r.SymmetryDetail) ? "not used" : r.SymmetryDetail,
                    ["elastic_ion_model"] = BetheMethod.ElasticIonModel.ToString(),
                    ["elastic_factor_table"] = BetheMethod.ElasticFactorTable.ToString(),
                    ["absorption_model"] = BetheMethod.AbsorptionElasticModel.ToString(),
                    ["anisotropic_absorption"] = BetheMethod.AnisotropicAbsorption.ToString(),
                    ["absorption_detail"] = string.IsNullOrEmpty(r.AbsorptionDetail) ? null : r.AbsorptionDetail,
                    ["beam_candidate_multiplier"] = BetheMethod.BeamCandidateMultiplier,
                    ["surface_normal"] = new JsonArray(bethe.Surface.X, bethe.Surface.Y, bethe.Surface.Z),
                },
            },
            ["quantity"] = new JsonObject { ["intensity"] = summary["intensity_definition"]!.DeepClone(), ["g"] = "reciprocal vector of the disk center in the screen frame (1/nm)" },
            ["notes"] = new JsonArray([.. notes.Select(n => (JsonNode)n.ToJson())]),
            ["artifacts"] = new JsonArray([.. artifacts.Select(a => (JsonNode)a.ToJson())]),
        };
        // ResultStore.CommitManifest(dir, manifest); // 261211Cl 変更前 (codex2 査読 #5: manifest は取消の受付と同じ鍵の中で McpJobs が確定する)
        // artifacts.Add(new McpArtifact("manifest", "manifest", "application/json", "manifest.json", new FileInfo(Path.Combine(dir, "manifest.json")).Length, null));
        // return new McpJobs.Output(summary, artifacts, table, notes); // 261211Cl 変更前
        return new McpJobs.Output(summary, artifacts, table, notes, manifest); // 261211Cl 変更
    }

    #region 図
    /// <summary>CBED の図 (論理 320×340、黒地に灰色)。灰色の濃さ ∝ 強度^0.5 (全円盤で共通の最大)。重なる所は核の重なりの処理 (Amplitudes) に従い 1 つの円盤だけ。
    /// 縮尺は 0 次ラウエ帯の強い 24 枚の円盤が入る範囲。強い円盤に指数</summary>
    // static (byte[] Png, double Window, int Hidden) DrawPattern(BetheMethod.CBED_Disk[] disks, int div, double sinAlpha, double kvac, (int H, int K, int L)[] hkl, double[][] gxy, double[] meanI, // 261211Cl 変更前
    /// <param name="gxy">261211Cl 変更: 円盤の中心 (画面と同じ投影 k·(gX, gY)/(k − gZ)、1/nm)</param>
    /// <param name="rDisk">261211Cl 変更: 円盤の半径 k·tan α (1/nm)</param>
    static (byte[] Png, double Window, int Hidden) DrawPattern(BetheMethod.CBED_Disk[] disks, int div, double rDisk, (int H, int K, int L)[] hkl, double[][] gxy, double[] meanI,
        Func<(int H, int K, int L), string> label, Func<(int H, int K, int L), bool> zolz, string title)
    {
        const float W = 320, H = 340, top = 24, size = 300;
        var S = SaedCalculation.Scale;
        int bw = (int)(W * S), bh = (int)(H * S), side = (int)(size * S), x0 = (int)((W - size) / 2 * S), y0 = (int)(top * S);
        // double rDisk = kvac * sinAlpha; // 261211Cl 変更前 (引数へ)
        double gLen(int j) => Math.Sqrt(gxy[j][0] * gxy[j][0] + gxy[j][1] * gxy[j][1]);
        var maxDiff = Enumerable.Range(0, hkl.Length).Where(j => hkl[j] != (0, 0, 0)).Select(j => meanI[j]).DefaultIfEmpty(0).Max();
        var window = Enumerable.Range(0, hkl.Length).Where(j => hkl[j] != (0, 0, 0) && zolz(hkl[j]) && meanI[j] >= 1e-3 * maxDiff)
            .OrderByDescending(j => meanI[j]).Take(24).Select(j => gLen(j) + rDisk).DefaultIfEmpty(0).Max();
        window = 1.05 * Math.Max(window, 3 * rDisk);
        double k = side / 2.0 / window; // 物理の画素 / (1/nm)
        double cx = x0 + side / 2.0, cy = y0 + side / 2.0, R = rDisk * k, rr = div / 2.0;

        // 円盤の強度を画素へ (最近傍)。重なりは Amplitudes が 0 の所を飛ばす (画面と同じ)
        var canvas = new double[side * side];
        var drawn = new bool[hkl.Length];
        for (int j = 0; j < hkl.Length; j++)
        {
            var amp = disks[j].Amplitudes ?? disks[j].RawAmplitudes;
            double ux = cx + gxy[j][0] * k, uy = cy - gxy[j][1] * k;
            if (ux + R < x0 || ux - R > x0 + side || uy + R < y0 || uy - R > y0 + side) continue;
            drawn[j] = true;
            for (int py = Math.Max(y0, (int)(uy - R)); py < Math.Min(y0 + side, (int)(uy + R) + 1); py++)
                for (int px = Math.Max(x0, (int)(ux - R)); px < Math.Min(x0 + side, (int)(ux + R) + 1); px++)
                {
                    double dx = px + 0.5 - ux, dy = py + 0.5 - uy;
                    if (dx * dx + dy * dy > R * R) continue;
                    int w = (int)Math.Round(dx / R * (rr - 0.5) + rr - 0.5), h = (int)Math.Round(dy / R * (rr - 0.5) + rr - 0.5);
                    if (w < 0 || w >= div || h < 0 || h >= div || !Inside(h * div + w, div)) continue;
                    var a = amp[h * div + w];
                    if (a == System.Numerics.Complex.Zero) continue;
                    canvas[(py - y0) * side + (px - x0)] = a.MagnitudeSquared();
                }
        }
        var max = canvas.Max();
        using var bmp = new Bitmap(bw, bh, PixelFormat.Format32bppArgb);
        var data = bmp.LockBits(new Rectangle(0, 0, bw, bh), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
        var px32 = new int[bw * bh];
        Array.Fill(px32, unchecked((int)0xFFFFFFFF));
        for (int y = 0; y < side; y++)
            for (int x = 0; x < side; x++)
            {
                var v = max > 0 ? Math.Sqrt(Math.Clamp(canvas[y * side + x] / max, 0, 1)) : 0;
                var c = (int)Math.Round(255 * v);
                px32[(y0 + y) * bw + x0 + x] = unchecked((int)0xFF000000) | (c << 16) | (c << 8) | c;
            }
        Marshal.Copy(px32, 0, data.Scan0, px32.Length);
        bmp.UnlockBits(data);

        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        g.ScaleTransform(S, S);
        using var font = new Font("Segoe UI", 7.5f, GraphicsUnit.Point);
        using var fontSmall = new Font("Segoe UI", 6f, GraphicsUnit.Point);
        using var ink = new SolidBrush(SaedCalculation.Ink);
        using var ink2 = new SolidBrush(SaedCalculation.Ink2);
        using var light = new SolidBrush(Color.FromArgb(0xd0, 0xd0, 0xd0));
        using var shade = new SolidBrush(Color.FromArgb(0xa0, 0, 0, 0));
        g.DrawString(title, font, ink, 8, 6);
        float lcx = (float)(cx / S), lcy = (float)(cy / S), lk = (float)(k / S), lR = (float)(R / S);
        // 指数は強い順に、ほかの指数と重ならず枠の中に収まる所にだけ (円盤の内側の下端に半透明の黒の帯つき。円盤は接しているので外には書く所が無い。最大 10)
        var used = new List<RectangleF>();
        int labeled = 0;
        foreach (var j in Enumerable.Range(0, hkl.Length).Where(j => drawn[j] && hkl[j] != (0, 0, 0)).OrderByDescending(j => meanI[j]))
        {
            if (labeled >= 10) break;
            var text = label(hkl[j]);
            var sz = g.MeasureString(text, fontSmall);
            float ux = lcx + (float)gxy[j][0] * lk, uy = lcy - (float)gxy[j][1] * lk;
            var rect = new RectangleF(ux - sz.Width / 2, uy + lR - sz.Height - 1, sz.Width, sz.Height);
            if (rect.Left < (W - size) / 2 || rect.Right > (W + size) / 2 || rect.Top < top || rect.Bottom > top + size || used.Any(u => u.IntersectsWith(rect))) continue;
            used.Add(rect);
            g.FillRectangle(shade, rect);
            g.DrawString(text, fontSmall, light, rect.X, rect.Y);
            labeled++;
        }
        // 目盛り
        var bar = new[] { 0.5, 1, 2, 5, 10, 20, 50 }.LastOrDefault(v => v * lk < size / 3, 0.5);
        using (var barPen = new Pen(Color.FromArgb(0xd0, 0xd0, 0xd0), 1)) g.DrawLine(barPen, (W - size) / 2 + 8, top + size - 8, (W - size) / 2 + 8 + (float)(bar * lk), top + size - 8);
        g.DrawString($"{bar} nm⁻¹", fontSmall, light, (W - size) / 2 + 8, top + size - 20);
        var hidden = drawn.Count(x => !x);
        g.DrawString($"gray ∝ √I; |g| ≤ {window:0.#} nm⁻¹ shown" + (hidden > 0 ? $"; {hidden} outer disks in the table" : ""), fontSmall, ink2, 8, H - 14);
        return (SaedCalculation.Png(bmp), window, hidden);
    }

    /// <summary>000 の円盤を厚さごとに並べる (論理 幅 400、正方の升目)。灰色は線形で、全厚さで共通の最大</summary>
    static byte[] DrawBrightField(BetheMethod.CBED_Disk[][] disks, int zero, int div, double[] thicknesses, string title)
    {
        int n = thicknesses.Length, cols = (int)Math.Ceiling(Math.Sqrt(n)), rows = (n + cols - 1) / cols;
        const float W = 400, top = 24, pad = 6, caption = 11;
        var tile = Math.Min(n == 1 ? 240f : 120f, (W - pad * (cols + 1)) / cols);
        var H = top + rows * (tile + caption + pad) + 14;
        var S = SaedCalculation.Scale;
        int bw = (int)(W * S), bh = (int)(H * S);
        var I = disks.Select(t => t[zero].RawAmplitudes.Select((a, i) => Inside(i, div) ? a.MagnitudeSquared() : double.NaN).ToArray()).ToArray();
        var max = I.SelectMany(x => x).Where(double.IsFinite).DefaultIfEmpty(0).Max();
        using var bmp = new Bitmap(bw, bh, PixelFormat.Format32bppArgb);
        var px32 = new int[bw * bh];
        Array.Fill(px32, unchecked((int)0xFFFFFFFF));
        int ts = (int)(tile * S);
        for (int t = 0; t < n; t++)
        {
            int c = t % cols, rw = t / cols;
            int ox = (int)((pad + c * (tile + pad)) * S), oy = (int)((top + rw * (tile + caption + pad)) * S);
            for (int y = 0; y < ts; y++)
                for (int x = 0; x < ts; x++)
                {
                    int w = Math.Min(div - 1, x * div / ts), h = Math.Min(div - 1, y * div / ts);
                    var v = I[t][h * div + w];
                    if (double.IsNaN(v)) continue;
                    var gray = max > 0 ? (int)Math.Round(255 * Math.Clamp(v / max, 0, 1)) : 0;
                    px32[(oy + y) * bw + ox + x] = unchecked((int)0xFF000000) | (gray << 16) | (gray << 8) | gray;
                }
        }
        var data = bmp.LockBits(new Rectangle(0, 0, bw, bh), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
        Marshal.Copy(px32, 0, data.Scan0, px32.Length);
        bmp.UnlockBits(data);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        g.ScaleTransform(S, S);
        using var font = new Font("Segoe UI", 7.5f, GraphicsUnit.Point);
        using var fontSmall = new Font("Segoe UI", 6f, GraphicsUnit.Point);
        using var ink = new SolidBrush(SaedCalculation.Ink);
        using var ink2 = new SolidBrush(SaedCalculation.Ink2);
        g.DrawString(title, font, ink, 8, 6);
        var inv = CultureInfo.InvariantCulture;
        for (int t = 0; t < n; t++)
        {
            int c = t % cols, rw = t / cols;
            var text = $"t = {thicknesses[t].ToString("0.###", inv)} nm";
            var sz = g.MeasureString(text, fontSmall);
            g.DrawString(text, fontSmall, ink2, pad + c * (tile + pad) + (tile - sz.Width) / 2, top + rw * (tile + caption + pad) + tile);
        }
        // g.DrawString($"linear gray scale, white = {max.ToString("0.####", inv)} (common to all thicknesses)", fontSmall, ink2, 8, H - 13); // 261212Cl 変更前 (小さい値が 0 と出た)
        g.DrawString($"linear gray scale, white = {max.ToString("G4", inv)} (common to all thicknesses)", fontSmall, ink2, 8, H - 13); // 261212Cl 変更
        return SaedCalculation.Png(bmp);
    }
    #endregion
}
