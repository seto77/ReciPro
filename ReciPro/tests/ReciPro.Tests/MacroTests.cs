using System.Diagnostics;
using Xunit;

namespace ReciPro.Tests;

// 261212Ch 追加。実際の IronPython ホストで実行し、終了時は利用者の設定・既定リストに保存しない。
[CollectionDefinition("Macro CLI", DisableParallelization = true)]
public class MacroCollection { }

[Collection("Macro CLI")]
public class MacroTests
{
    // 261212Ch 追加
    static void Run(string script, Action<string> check = null)
    {
        var dir = Directory.CreateTempSubdirectory("recipro_macro_");
        try
        {
            var input = Path.Combine(dir.FullName, "test.mcr");
            var output = Path.Combine(dir.FullName, "result.txt");
            File.WriteAllText(input, script.Replace("@DIR@", dir.FullName));
            var start = new ProcessStartInfo(McpServerProcess.ExePath)
            {
                UseShellExecute = false, WindowStyle = ProcessWindowStyle.Hidden,
                ArgumentList = { "/m", input, "/o", output, "/x" },
                // Environment = { ["RECIPRO_MACRO_TEST_NO_SAVE"] = "1" } // 261212Cl 変更前
                // 261212Cl 変更: GPU の無い CI では OpenGL の判定がエラーの窓を出し、答えを待って止まった (release.yml の Smoke 3 と同じ)
                Environment = { ["RECIPRO_MACRO_TEST_NO_SAVE"] = "1", ["CRYSTALLOGRAPHY_DISABLE_OPENGL"] = "1" }
            };
            using var p = Process.Start(start);
            if (!p.WaitForExit(300000)) // 261212Cl 90 秒から延長 (CI の初回の起動は遅い)
            {
                p.Kill();
                p.WaitForExit();
                throw new TimeoutException("Macro took longer than 300 seconds.");
            }
            var text = File.Exists(output) ? File.ReadAllText(output) : "No macro output";
            Assert.True(p.ExitCode == 0 && File.Exists(output) && string.IsNullOrWhiteSpace(text), text);
            check?.Invoke(dir.FullName);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    // 261220Ch 追加
    public void DetectorKikuchi() => Run("""
        assert ReciPro.ApiVersion >= 2
        c = ReciPro.Crystal
        c.BeginCreate("test")
        c.SetSpaceGroupByNumber(225)
        c.SetCellInAng(5.43)
        c.AddAtom("Si1", "Si", 0, 0, 0, 1, 0.4)
        c.Commit()
        d = ReciPro.DifSim
        d.Source_Electron()
        d.Energy = 200
        d.Open()
        import clr
        clr.AddReference("System.Windows.Forms")
        from System.Windows.Forms import Application
        from System import Object
        from System.Reflection import BindingFlags
        win = next(f for f in Application.OpenForms if f.GetType().Name == "FormDiffractionSimulator")
        flags = BindingFlags.Instance | BindingFlags.NonPublic
        t = win.GetType()
        t.GetMethod("PrepareCaptureKikuchiDynamical", flags).Invoke(win, None)
        win.SetVector()
        lines = t.GetField("kikuchiLines", flags)
        original = lines.GetValue(win)
        assert original.Count > 0
        win.SetVector()
        assert Object.ReferenceEquals(original, lines.GetValue(win)), "same reflections invalidated the Kikuchi calculation"
        from System import Array, Func
        from System.Threading import Thread
        def saveDetector():
            g = win.FormDiffractionSimulatorGeometry
            g.ShowDetectorArea = True
            g.DetectorWidth, g.DetectorHeight = 256, 192
            g.FootX, g.FootY = 128, 96
            g.DetectorPixelSize = 0.1
            args = Array[Object]([True, True, False, False, r"@DIR@\detector.png"])
            return t.GetMethod("SaveOrCopyDetector", flags).Invoke(win, args)
        before = win.Resolution
        task = win.Invoke(Func[Object](saveDetector))
        while not task.IsCompleted:
            Application.DoEvents()
            Thread.CurrentThread.Join(5)
        task.GetAwaiter().GetResult()
        assert win.Resolution == before
        d.Close()
        """, dir =>
    {
        var png = File.ReadAllBytes(Path.Combine(dir, "detector.png"));
        Assert.Equal(new byte[] { 137, 80, 78, 71 }, png[..4]);
        Assert.Equal(256, System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(16)));
        Assert.Equal(192, System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(20)));
    });

    // 261231Cl 追加: 終了の途中で落ちない。隠したウィンドウは破棄され、閉じた後に終わった計算の続き (await) の投稿は例外にならない (Program.Main の最後)
    [Fact]
    public void NothingIsLeftWhenTheApplicationEnds() => Run("""
        import clr
        clr.AddReference("System.Windows.Forms")
        from System import AppDomain
        from System.IO import File
        from System.Threading import SynchronizationContext
        from System.Windows.Forms import Application
        ui = SynchronizationContext.Current
        d = ReciPro.DifSim
        d.Open()
        Application.DoEvents()
        d.Close()
        window = next(f for f in Application.OpenForms if f.GetType().Name == "FormDiffractionSimulator")
        assert window.IsHandleCreated and not window.Visible
        def exiting(sender, e):
            try: ui.Post(lambda state: None, None); posted = "ok"
            except Exception as ex: posted = str(ex)
            File.WriteAllText(r"@DIR@\end.txt", "%s %s %s" % (Application.OpenForms.Count, window.IsDisposed, posted))
        AppDomain.CurrentDomain.ProcessExit += exiting
        """, dir => Assert.Equal("0 True ok", File.ReadAllText(Path.Combine(dir, "end.txt"))));

    // 261212Ch 追加。恒等方位から X 方向への 30° 傾斜、2 厚さの計算、保存時の古い結果の拒否。 (261230Cl 訂正)
    [Fact] // 261220Ch
    public void Diffraction() => Run("""
        assert ReciPro.ApiVersion >= 2
        c = ReciPro.Crystal
        c.BeginCreate("test")
        c.SetSpaceGroupByNumber(225)
        c.SetCellInAng(5.43)
        c.AddAtom("Si1", "Si", 0, 0, 0, 1, 0.4)
        c.Commit()
        d = ReciPro.DifSim
        r = ReciPro.Dir
        r.SetRotationMatrix(1,0,0,0,1,0,0,0,1)
        d.SetHolderTiltsInDeg(0, 0, 0, True, True)
        assert abs(d.SetHolderTiltsInDeg(30, 0, 0)[0] - 30) < 1e-8
        R = r.GetRotationMatrix()
        assert abs(R[0] - math.sqrt(3)/2) < 1e-8 and abs(R[2] + 0.5) < 1e-8, list(R)
        d.SetHolderTilts(0, 0, 0)
        assert abs(r.GetRotationMatrix()[0] - 1) < 1e-8
        d.Source_Electron()
        d.Energy = 200
        d.SetCBED(2, 0.5, 10, 20, 20, 10)
        assert d.SimulateCBED() == 2
        assert d.SelectCBEDThickness(0) == 10
        d.SaveAsTif(r"@DIR@\a.tif")
        assert d.SelectCBEDThickness(1) == 20
        d.SaveAsEmf(r"@DIR@\b")
        def reject(action):
            try:
                action()
            except Exception as ex:
                return str(ex)
            raise Exception("Expected rejection")
        reject(lambda: d.SelectCBEDThickness(2))
        reject(lambda: d.SetCBED(1, 5, 10))
        reject(lambda: d.SetHolderTiltsInDeg(181, 0))
        d.SetCBED(2, 0.5, 30, 20)
        reject(lambda: d.SaveAsTif(r"@DIR@\stale.tif"))
        reject(lambda: d.SaveAsEmf(r"@DIR@\stale.emf"))
        # 261220Ch: GUI の保存 (failOnDynamicalFailure が既定の false) でも古い円盤を残さない
        import clr
        clr.AddReference("System.Windows.Forms")
        from System.Windows.Forms import Application
        win = next(f for f in Application.OpenForms if f.GetType().Name == "FormDiffractionSimulator")
        for ext in [".svg", ".pdf"]:
            assert "other conditions" in reject(lambda: win.SaveOrCopy(True, False, True, r"@DIR@\stale" + ext))
        # 261220Ch: 円盤別の書き出しも、表と同じ計算結果を検査する
        assert "other conditions" in win.FormDiffractionSimulatorCBED.CurrentTableBeams.Item2
        assert d.SimulateCBED() == 1
        assert d.SelectCBEDThickness(0) == 30
        assert win.FormDiffractionSimulatorCBED.CurrentTableBeams.Item2 is None
        # 261212Ch 追加。浮動小数の繰り返し加算で最後の 4.3 nm を落とさない。
        reject(lambda: d.SetCBED(2, 0.5, 1, 20, 4.2, 1.1))
        d.SetCBED(2, 0.5, 1, 20, 4.3, 1.1)
        assert d.SimulateCBED() == 4
        for index, expected in enumerate([1, 2.1, 3.2, 4.3]):
            assert abs(d.SelectCBEDThickness(index) - expected) < 1e-12
        d.Close()
        """, dir =>
        {
            var tif = File.ReadAllBytes(Path.Combine(dir, "a.tif"));
            Assert.Equal(new byte[] { 73, 73, 42, 0 }, tif[..4]);
            var emf = File.ReadAllBytes(Path.Combine(dir, "b.emf"));
            Assert.Equal(" EMF"u8.ToArray(), emf[40..44]);
            Assert.Equal(emf.Length, BitConverter.ToInt32(emf, 48));
            Assert.Empty(Directory.GetFiles(dir, "stale.*"));
        });

    // 261212Ch 追加
    [Fact]
    public void CrystalSelection() => Run("""
        assert ReciPro.ApiVersion >= 1
        L = ReciPro.CrystalList
        c = ReciPro.Crystal
        L.ClearAll()
        assert not L.SelectByName("Si")
        for name in ["Si", "Si", "SiC"]:
            c.BeginCreate(name)
            c.SetSpaceGroupByNumber(225)
            c.SetCellInAng(5.43)
            c.AddAtom("Si1", "Si", 0, 0, 0)
            c.Commit()
            L.Add()
        L.SelectedIndex = 2
        assert not L.SelectByName("si")
        assert not L.SelectByName("S")
        assert not L.SelectByName("")
        assert L.SelectedIndex == 2 and c.Name == "SiC"
        assert L.SelectByName("Si")
        assert L.SelectedIndex == 0 and c.Name == "Si"
        """);
    // 261218Cl 追加: Dir.StereonetPosition (MCP の stereonet と同じ計算)。立方の [001] 中心で (100) は右の外周、(111) は 54.74°・方位 45°、(00-1) は向こう側
    [Fact]
    public void StereonetPosition() => Run("""
        import math
        assert ReciPro.ApiVersion >= 3
        c = ReciPro.Crystal
        c.BeginCreate("test")
        c.SetSpaceGroupByNumber(225)
        c.SetCellInAng(5.43)
        c.AddAtom("Si1", "Si", 0, 0, 0)
        c.Commit()
        d = ReciPro.Dir
        p = d.StereonetPosition(1, 0, 0)
        assert abs(p[0] - 1) < 1e-9 and abs(p[1]) < 1e-9 and abs(p[2] - 90) < 1e-9 and p[4] == 1
        p = d.StereonetPosition(1, 1, 1)
        th = math.acos(1 / math.sqrt(3))
        assert abs(p[2] - math.degrees(th)) < 1e-9 and abs(p[3] - 45) < 1e-9
        assert abs(math.hypot(p[0], p[1]) - math.tan(th / 2)) < 1e-9
        p = d.StereonetPosition(1, 1, 1, True, 0, 0, 1, True)
        assert abs(math.hypot(p[0], p[1]) - math.sqrt(2) * math.sin(th / 2)) < 1e-9
        p = d.StereonetPosition(0, 0, -1)
        assert p[4] == 0 and abs(p[2] - 180) < 1e-9 and math.isnan(p[3])
        p = d.StereonetPosition(-1, 1, 0, False, 1, 1, 1)
        assert abs(p[3]) < 1e-9 and abs(p[2] - 90) < 1e-9
        """);
    // 261218Cl 追加: Crystal.ElectronTrajectoryStatistics (MCP の electron_trajectory と同じ計算)。Si 20 kV の η・分位の順・Kanaya–Okayama、範囲外の拒否
    [Fact]
    public void ElectronTrajectoryStatistics() => Run("""
        c = ReciPro.Crystal
        c.BeginCreate("test")
        c.SetSpaceGroupByNumber(227, "1")
        c.SetCellInAng(5.431)
        c.AddAtom("Si1", "Si", 0, 0, 0)
        c.Commit()
        r = c.ElectronTrajectoryStatistics(20, 0, 1000)
        assert len(r) == 14
        assert 0 < r[0] <= r[1] <= r[2] and 0 < r[3] <= r[4] <= r[5] and 0 < r[6] <= r[7] <= r[8]
        assert 0.1 < r[9] < 0.23 and r[10] < r[9] < r[11]
        assert 4600 < r[13] < 4850
        assert 2500 < r[1] < 3800
        def reject(f):
            try:
                f()
            except Exception:
                return
            raise AssertionError("accepted")
        reject(lambda: c.ElectronTrajectoryStatistics(4, 0, 1000))
        reject(lambda: c.ElectronTrajectoryStatistics(20, 85, 1000))
        reject(lambda: c.ElectronTrajectoryStatistics(20, 0, 50))
        """);

    // 270101Cl 追加: 実測の EBSD 像への方位の当てはめ。合成の像 (計算したパターン + 背景 + 雑音) から、元の方位・パターン中心・距離が戻ること、左右を反転した像でも同じ方位になり、
    //  マスターパターンを使い回すこと、模様の無い像では候補を返さないこと、入力の誤りを断ること。計算の条件は小さくする
    [NativeExeFact]
    public void EbsdFitOrientation() => Run(EbsdSetup + """
        truth = EbsdDetectorGeometry(math.pi / 2, 2, -31, 9, pixel, W, H, -1, math.radians(-70)) # 鉛直の検出器: パターン中心は (0.5 + 2/40, 0.5 - 9/30)、距離 31 mm
        sim = EbsdSimulation.Run(Crystal(main.Crystal), EbsdSimulationConditions(Beams=16, GridSize=128, IncidentElectrons=300000, Detector=truth), 0, None, "", CancellationToken())
        pattern = list(sim.Pattern(main.Crystal.RotationMatrix))
        image = [6000 + 30000 * p / max(pattern) + gauss(150) for p in pattern]
        a = tiff("a.tif", image)
        mirror = tiff("mirror.tif", [image[y * W + W - 1 - x] for y in range(H) for x in range(W)])
        noise = tiff("noise.tif", [20000 + gauss(500) for p in pattern])
        ReciPro.Dir.SetRotationMatrix(1, 0, 0, 0, 1, 0, 0, 0, 1)

        fit = ReciPro.EBSD.FitOrientation
        r = fit(a, pixel, 0.525, 0.2333, 30)
        c = r.Candidates[0]
        assert (r.Status, r.Warning) == ("found", ""), r
        assert max(abs(x - y) for x, y in zip(c.Rotation, R)) < 0.01, r
        assert abs(c.PatternCenterX - 0.55) < 0.01 and abs(c.PatternCenterY - 0.2) < 0.01 and abs(c.DistanceInMM - 31) < 0.3, r
        assert abs(c.DetectorX - 2) < 0.4 and abs(c.DetectorY + 31) < 0.3 and abs(c.DetectorZ - 9) < 0.3, r
        assert all(x.Rmse >= c.Rmse for x in r.Candidates) and "found" in str(r)
        assert list(ReciPro.Dir.GetRotationMatrix()) == [1, 0, 0, 0, 1, 0, 0, 0, 1], "the orientation of the crystal was changed"
        ReciPro.Dir.SetRotationMatrix(*c.Rotation)
        assert max(abs(x - y) for x, y in zip(ReciPro.Dir.GetRotationMatrix(), c.Rotation)) < 1e-9

        kept = field("simulation").GetValue(ReciPro.EBSD)
        r = fit(mirror, pixel, 0.45, 0.2, 31, flipLeftRight=True, refineDetector=False, maskRadius=70)
        c = r.Candidates[0]
        assert r.Status == "found" and max(abs(x - y) for x, y in zip(c.Rotation, R)) < 0.01, r
        assert (round(c.PatternCenterX, 9), round(c.PatternCenterY, 9), round(c.DistanceInMM, 9)) == (0.45, 0.2, 31), r
        r = fit(noise, pixel, 0.55, 0.2, 31, refineDetector=False)
        assert r.Status == "not_found" and len(r.Candidates) == 0, r
        assert Object.ReferenceEquals(kept, field("simulation").GetValue(ReciPro.EBSD)), "the master pattern was not reused"
        fit(noise, pixel, 0.55, 0.2, 31, voltageKv=15, refineDetector=False)
        assert field("simulation").GetValue(ReciPro.EBSD).Conditions.VoltageKeV == 15
        assert main.listBox.Enabled and main.crystalControl.Enabled

        nan = float("nan")
        def reject(text, *args, **more):
            try: fit(*args, **more)
            except ValueError as e: assert text in str(e), e
            else: assert False, "accepted: " + text
        reject("text.tif", tiff("text.tif", image, 3), pixel, 0.5, 0.2, 31) # 途中で切れた画像
        reject("uniform", tiff("flat.tif", [100] * (W * H)), pixel, 0.5, 0.2, 31, refineDetector=False)
        reject("pixelSizeInMM", a, 0, 0.5, 0.2, 31)
        reject("fractions", a, pixel, 80, 24, 31)
        reject("fractions", a, pixel, nan, 0.2, 31)
        reject("distanceInMM", a, pixel, 0.5, 0.2, nan)
        reject("-70", a, pixel, 0.5, 0.2, 31, sampleTiltDeg=70)
        reject("circle", a, pixel, 0.5, 0.2, 31, maskRadius=5)
        reject("maskRadius", a, pixel, 0.5, 0.2, 31, maskColumn=80)
        reject("distanceInMM", a, pixel, 0.5, 0.2, 1e-13)
        with open(r"@DIR@" + "/large.tif", "wb") as f: f.truncate((32 << 20) + 1)
        reject("32 MB", r"@DIR@" + "/large.tif", pixel, 0.5, 0.2, 31)
        try: ReciPro.Dir.SetRotationMatrix(nan, 0, 0, 0, 1, 0, 0, 0, 1)
        except ValueError: pass
        else: assert False, "NaN was accepted as an orientation"
        """);

    // 270101Cl 追加: 計算の間は結晶を変えられず、途中で ReciPro を閉じると計算をやめる
    [NativeExeFact]
    public void EbsdFitOrientation_StopsWhenReciProIsClosed() => Run(EbsdSetup + """
        from System import OperationCanceledException
        from System.Windows.Forms import Timer
        field("conditions").SetValue(ReciPro.EBSD, EbsdSimulationConditions(IncidentElectrons=50000000)) # 閉じる前に終わらない量
        state = []
        timer = Timer(Interval=1000)
        def close(sender, e):
            timer.Stop()
            state.append((main.listBox.Enabled, main.crystalControl.Enabled))
            main.Close()
        timer.Tick += close
        timer.Start()
        try: ReciPro.EBSD.FitOrientation(tiff("a.tif", [20000 + gauss(500) for i in range(W * H)]), pixel, 0.5, 0.2, 31)
        except OperationCanceledException: state.append("cancelled")
        assert state == [(False, False), "cancelled"], state
        """);

    // 270101Cl 追加: 計算の途中で結晶が替わると (データベースの画面やファイルのドロップで起きる)、元の結晶の方位を返さずに止まる。計算中にもう 1 つの計算は始められない
    [NativeExeFact]
    public void EbsdFitOrientation_StopsWhenTheCrystalChanges() => Run(EbsdSetup + """
        from System import InvalidOperationException
        from System.Windows.Forms import Timer
        field("conditions").SetValue(ReciPro.EBSD, EbsdSimulationConditions(IncidentElectrons=50000000)) # 結晶を替える前に終わらない量
        image = tiff("a.tif", [20000 + gauss(500) for i in range(W * H)])
        state = []
        def fit():
            try: ReciPro.EBSD.FitOrientation(image, pixel, 0.5, 0.2, 31)
            except InvalidOperationException as e: state.append(e.Message)
        timer = Timer(Interval=1000)
        def change(sender, e):
            timer.Stop()
            fit()
            c.BeginCreate("other")
            c.SetSpaceGroupByNumber(227, "1")
            c.SetCellInAng(5.66)
            c.AddAtom("Ge1", "Ge", 0, 0, 0, 1, 0.4)
            c.Commit()
        timer.Tick += change
        timer.Start()
        fit()
        assert len(state) == 2 and "in progress" in state[0] and "was changed" in state[1], state
        assert main.Crystal.Name == "other" and main.listBox.Enabled and main.crystalControl.Enabled
        assert field("simulation").GetValue(ReciPro.EBSD) is None
        """);

    /// <summary>270101Cl 追加: EBSD の試験の共通の準備 (シリコン、小さい計算の条件、16 ビットの TIFF の書き出し)</summary>
    const string EbsdSetup = """
        import clr
        clr.AddReference("System.Windows.Forms")
        clr.AddReference("Crystallography")
        from System import Object, Random, UInt16
        from System.IO import File as IOFile, BinaryWriter
        from System.Reflection import BindingFlags
        from System.Threading import CancellationToken
        from System.Windows.Forms import Application
        from Crystallography import EbsdSimulation, EbsdSimulationConditions, EbsdDetectorGeometry, Crystal
        random = Random(4)
        def gauss(sigma): return sigma * math.sqrt(-2 * math.log(1 - random.NextDouble())) * math.cos(2 * math.pi * random.NextDouble())
        main = next(f for f in Application.OpenForms if f.GetType().Name == "FormMain")
        c = ReciPro.Crystal
        c.BeginCreate("test")
        c.SetSpaceGroupByNumber(227, "1")
        c.SetCellInAng(5.43)
        c.AddAtom("Si1", "Si", 0, 0, 0, 1, 0.4)
        c.Commit()
        R = [0.94400029, -0.26561084, 0.19574047, 0.28284152, 0.95692330, -0.06556271, -0.16989445, 0.11725475, 0.97846165]
        ReciPro.Dir.SetRotationMatrix(*R)
        def field(name): return ReciPro.EBSD.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)
        field("conditions").SetValue(ReciPro.EBSD, EbsdSimulationConditions(Beams=16, GridSize=128, IncidentElectrons=300000))
        W, H, pixel = 160, 120, 0.25 # 40 x 30 mm
        def tiff(name, values, cut=1):
            path = r"@DIR@" + "/" + name
            w = BinaryWriter(IOFile.Create(path))
            tags = [(256, W), (257, H), (258, 16), (259, 1), (262, 1), (273, 8 + 2 + 9 * 12 + 4), (277, 1), (278, H), (279, 2 * W * H)]
            for v in (0x4949, 42, 8, 0, len(tags)): w.Write(UInt16(v))
            for tag, v in tags:
                w.Write(UInt16(tag)); w.Write(UInt16(4)); w.Write(1); w.Write(v)
            w.Write(0)
            for v in values[:len(values) // cut]: w.Write(UInt16(int(min(max(v, 0), 65535))))
            w.Close()
            return path

        """;

    // 261221Ch 追加: 表示中の像があっても、EDX の検査で止まった後は今回の結果として読めず保存もできない。
    // 261231Cl 追加: 歳差 (電子) の方位の数の「自動」と、方位の数を比べる画面
    [Fact]
    public void PrecessionSteps() => Run("""
        import clr
        for name in ("System.Windows.Forms", "Crystallography"): clr.AddReference(name)
        from System import Array, Object
        from System.Reflection import BindingFlags
        from System.Diagnostics import Stopwatch
        from System.Threading import Thread
        from System.Windows.Forms import Application
        from Crystallography import Vector3DBase
        flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public
        def field(o, name): return o.GetType().GetField(name, flags).GetValue(o)
        def wait(done):
            sw = Stopwatch.StartNew()
            while not done() and sw.ElapsedMilliseconds < 60000: Application.DoEvents(); Thread.CurrentThread.Join(5)
            assert done()
        main = next(w for w in Application.OpenForms if w.GetType().Name == "FormMain")
        c = ReciPro.Crystal
        c.BeginCreate("Si"); c.SetSpaceGroupByNumber(227, "1"); c.SetCellInAng(5.431); c.AddAtom("Si1", "Si", 0, 0, 0, 1, 0.5); c.Commit()
        ReciPro.Dir.RotateInDeg(1, 0, 0, 0.5)
        d = ReciPro.DifSim
        d.Source_Electron(); d.Energy = 200; d.NumberOfDiffractedWaves = 24; d.Thickness = 50; d.PrecessionAngle = 25
        d.Open(); d.Beam_PrecessionElectron()
        win = main.FormDiffractionSimulator
        box, auto = field(win, "numericBoxPED_Step"), field(win, "checkBoxPED_AutoStep")
        solved = lambda: main.Crystal.Bethe.BeamsPED.Length

        # 既定は自動: 歳差角 × 厚さで決まり、欄の表示・マクロ・計算が同じ数
        assert auto.Checked and box.ReadOnly and (d.PrecessionSteps, box.Value, solved()) == (216, 216, 216), (d.PrecessionSteps, box.Value, solved())
        d.Thickness = 20
        assert (d.PrecessionSteps, box.Value, solved()) == (108, 108, 108), (d.PrecessionSteps, box.Value, solved())
        d.PrecessionSteps = 40
        assert not auto.Checked and not box.ReadOnly and (d.PrecessionSteps, box.Value, solved()) == (40, 40, 40)
        d.Thickness = 50
        assert solved() == 40
        auto.Checked = True
        assert solved() == 216
        auto.Checked = False # 前に手で決めた数に戻る
        assert (box.Value, solved()) == (40, 40)
        d.PrecessionSteps = 0
        assert auto.Checked and solved() == 216

        # 自動で回している間は 36 方位、止めると自動の数で描き直す。表に出す反射は、いつも描いた図のもの
        main.timer.Interval = 1000
        main.GetType().GetMethod("StartAnimation", flags).Invoke(main, Array[Object]([Vector3DBase(1, 0, 0)]))
        wait(lambda: solved() == 36)
        assert win.CurrentMainCrystalDynamicalBeams is not None
        # 回している間でも、マクロが取り出す強度は自動の数で解いたもの
        text = d.SpotInfo()
        assert solved() == 216, solved()
        rows = [r.split(",") for r in text.split("\n")[1:] if r]
        assert len(rows) == len(win.CurrentMainCrystalDynamicalBeams), len(rows)
        wait(lambda: solved() == 36)
        main.timer.Stop()
        wait(lambda: solved() == 216)
        assert win.CurrentMainCrystalDynamicalBeams is not None

        # 比較の画面: 主画面の結果を書き換えず、最大の数の列は主画面の強度、間引いた列はその数で計算した強度と同じ
        before = main.Crystal.Bethe.BeamsPED
        field(win, "buttonPED_CompareSteps").PerformClick()
        w = field(win, "formPrecessionStepComparison")
        assert w.Visible and field(w, "numericBoxMaxSteps").Value == 216
        field(w, "buttonCompute").PerformClick()
        wait(lambda: field(w, "buttonCompute").Enabled)
        assert Object.ReferenceEquals(before, main.Crystal.Bethe.BeamsPED)
        grid = field(w, "dataGridView")
        assert grid.RowCount > 20, grid.RowCount
        for steps, column in ((216, 6), (108, 5), (54, 4)):
            d.PrecessionSteps = steps
            shown = dict(((b.Index.Item1, b.Index.Item2, b.Index.Item3), b.Psi.Real ** 2) for b in win.CurrentMainCrystalDynamicalBeams)
            for row in grid.Rows:
                h, k, l = (row.Cells[i].Value for i in (0, 1, 3))
                assert abs(shown.get((h, k, l), 0) - row.Cells[column].Value) < 1e-12, (steps, h, k, l)
        assert "# precession_steps: 54 108 216" in grid.ToCsv(["precession_steps: 54 108 216"]) and field(w, "conditions").Length > 6
        # 開き直したとき、条件が同じなら前の表が残り、方位が違えば消える
        d.PrecessionSteps = 0
        w.Close()
        field(win, "buttonPED_CompareSteps").PerformClick()
        assert w.Visible and grid.RowCount > 20
        w.Close()
        ReciPro.Dir.RotateInDeg(1, 0, 0, 0.5)
        field(win, "buttonPED_CompareSteps").PerformClick()
        assert w.Visible and grid.RowCount == 0 and not field(w, "buttonSaveCsv").Enabled

        # 画面の描画を省いていても、保存した画像には動力学の斑点がある
        from System.IO import File, Path
        path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName() + ".png")
        try:
            sizes = []
            for skip in (False, True):
                d.SkipRendering = skip
                d.SaveAsPng(path)
                sizes.append(File.ReadAllBytes(path))
            assert len(sizes[0]) == len(sizes[1]) and all(a == b for a, b in zip(*sizes)), [len(s) for s in sizes]
        finally:
            d.SkipRendering = False
            File.Delete(path)
        d.Beam_Parallel()
        assert not w.Visible
        """);

    [NativeExeFact]
    public void StemEdxResidualReportsFailureAndRejectsPreviousImage() => Run("""
        c = ReciPro.Crystal
        c.BeginCreate("Au")
        c.SetSpaceGroupByNumber(225)
        c.SetCellInAng(4.07825)
        c.AddAtom("Au1", "Au", 0, 0, 0, 1, 0)
        c.Commit()
        # ReciPro.Dir.SetRotationMatrix(1,0,0,0,1,0,0,0,1) # 261222Cl 変更前
        ReciPro.Dir.SetRotationMatrix(1,0,0,0,0.9999875000260416,-0.004999979166692708,0,0.004999979166692708,0.9999875000260416) # 261222Cl 変更: 晶帯軸ちょうどでは入射方向別もそろえた格子 (③) になり、±q が丸めの範囲でそろって検査に通る。正方格子の補間で止まる場合を確かめるため x のまわりに 5 mrad 傾ける
        s = ReciPro.STEM
        s.SingleImageMode()
        s.Method = "per_direction"
        s.AccVol = 200; s.ConvergenceAngle = 25; s.DetectorInnerAngle = 0; s.DetectorOuterAngle = 20
        s.AngularResolution = 1; s.Thickness = 20; s.Defocus = -57.8; s.Cs = 1; s.Cc = 1.4; s.DeltaV = 0.8
        s.NumberOfDiffractedWaves = 24; s.SliceThickness = 1; s.EffectiveSourceSize = 20
        s.ImageSize(6, 6); s.ImageResolution = 2; s.Threads = 2
        s.EdxEnabled = False; s.DisplayBoth()
        s.Simulate()
        assert len(list(s.GetImageValues())) > 0
        s.EdxEnabled = True
        for action in (s.Simulate, s.GetImageValues, lambda: s.SaveImageAsPng(r"@DIR@\stale.png")):
            try:
                action()
            except Exception as e:
                msg = str(e)
                assert "Au-L" in msg and "1.0095 mrad" in msg and "0.01" in msg, msg
            else:
                raise AssertionError("The failed STEM-EDX run was treated as a success")
        """, dir => Assert.False(File.Exists(Path.Combine(dir, "stale.png"))));

    // 261219Cl 追加 (codex2 a18 §D-1): 同じ窓で STEM の計算の方法・核・HOLZ の片側と両側・EDX・角度の刻みを替えても、前の隠れた設定が次の計算に残らない (HOLZ の層の数と弾性の上限は 261225Cl に無くなった) (261230Cl 訂正)
    // [Fact] // 261220Cl 変更前: native の無い CI で落ちた
    [NativeExeFact] // 261220Cl
    public void StemMethodSwitching() => Run("""
        c = ReciPro.Crystal
        def crystal(name, sg, sub, a, atoms):
            c.BeginCreate(name)
            if sub: c.SetSpaceGroupByNumber(sg, sub)
            else: c.SetSpaceGroupByNumber(sg)
            c.SetCellInAng(a)
            for x in atoms: c.AddAtom(*x)
            c.Commit()
            ReciPro.Dir.SetRotationMatrix(1,0,0,0,1,0,0,0,1)
        crystal("Si", 227, "1", 5.431, [("Si1", "Si", 0, 0, 0, 1, 0.5)])
        s = ReciPro.STEM
        s.AccVol = 200; s.ConvergenceAngle = 12; s.DetectorInnerAngle = 14; s.DetectorOuterAngle = 40
        s.AngularResolution = 2; s.Thickness = 10; s.Defocus = 0; s.Cs = 0; s.DeltaV = 0; s.EffectiveSourceSize = 0
        s.SingleImageMode(); s.ImageSize(6, 6); s.ImageResolution = 50; s.Threads = 4
        s.EdxEnabled = False; s.DisplayBoth()
        def run():
            s.Simulate()
            return list(s.GetImageValues())
        def same(a, b): return len(a) == len(b) and max(abs(x - y) for x, y in zip(a, b)) < 1e-6 * max(abs(x) for x in a) # 261225Cl 変更: 旧 1e-9。行列共有の新しい計算は単精度の波を使い、足し算の順番で 1e-9 ほど変わる
        def shared(): return "Shared-matrix method" in s.BasisSummary()
        # 既定と、行列共有の基準 (261225Cl 変更: 行列共有の新しい計算。HolzLayers・ElasticLimit は無くなった)
        s.Method = "auto"; s.TdsKernel = "default"
        a0 = run()
        assert shared() and s.HolzBothSides and s.TdsKernel == "default", s.BasisSummary()
        assert "layers of atoms" in s.BasisSummary() and "entrance surface" in s.BasisSummary(), s.BasisSummary()
        # 入射方向別: 片側の HOLZ と局所の核
        s.Method = "per_direction"; s.NumberOfDiffractedWaves = 40; s.SliceThickness = 2
        b0 = run()
        assert not shared() and not same(a0, b0), s.RunInfo()
        # 261221Ch 追加
        assert "P row scaling" in s.RunInfo() and "P row scaling" in s.BasisSummary()
        s.HolzBothSides = False; s.TdsKernel = "midpoint"
        b1 = run()
        assert not same(b0, b1)
        # 行列共有へ戻すと、片側と中点の核は消え、最初の像と同じ
        s.Method = "shared_matrix"
        assert s.HolzBothSides and s.TdsKernel == "default"
        assert same(a0, run()) and shared()
        # 核の選択は入射方向別だけ (261225Cl 変更)
        s.Method = "per_direction"
        assert same(b0, run()) and not shared()
        # 入射方向別 + EDX は、分割 48 未満だと確認のウィンドウを出すので、刻みを細かくする
        s.AngularResolution = 0.5
        b2 = run()
        s.EdxEnabled = True
        assert same(b2, run()) and not shared()
        # 自動 + EDX は行列共有 (確認のウィンドウは出ない)。STEM 像は EDX の有無でほとんど変わらない (散漫散乱の源を表す関数の選び方だけが変わる)
        s.Method = "auto"; s.AngularResolution = 2
        e = run()
        assert shared() and max(abs(x - y) for x, y in zip(a0, e)) < 1e-3 * max(a0) and "EDX" in s.RunInfo(), s.RunInfo()
        s.EdxEnabled = False
        assert same(a0, run()) and shared()
        # 角度分解能の自動 (0) は、解く方向を減らして補間する。値を入れると元の刻みに戻る (261225Cl 追加)
        s.AngularResolution = 0
        a2 = run()
        assert s.AngularResolution == 0 and shared()
        assert max(abs(x - y) for x, y in zip(a0, a2)) < 0.05 * max(a0), (a0, a2)
        s.AngularResolution = 2 # 欄の上限は 1 mrad
        assert abs(s.AngularResolution - 1) < 1e-9 and same(a0, run())
        try:
            s.AngularResolution = -1
        except Exception: pass
        else: raise AssertionError("accepted")
        # 晶帯軸から外れた入射でも行列共有で計算する (261225Cl 追加)
        ReciPro.Dir.SetRotationMatrix(1,0,0,0,0.9998,-0.02,0,0.02,0.9998)
        tilted = run()
        assert shared() and not same(a0, tilted), s.BasisSummary()
        """);

    // [Theory] // 261220Ch 追加 // 261220Cl 変更前: native の無い CI で落ちた
    [NativeExeTheory] // 261220Cl
    [InlineData(true)]
    [InlineData(false)]
    public void SharedMatrixAndLegacyImageNames(bool save) => Run("""
        c = ReciPro.Crystal
        def crystal(name, sg, sub, a, atoms):
            c.BeginCreate(name)
            if sub: c.SetSpaceGroupByNumber(sg, sub)
            else: c.SetSpaceGroupByNumber(sg)
            c.SetCellInAng(a)
            for x in atoms: c.AddAtom(*x)
            c.Commit()
            ReciPro.Dir.SetRotationMatrix(1,0,0,0,1,0,0,0,1)
        crystal("Si", 227, "1", 5.431, [("Si1", "Si", 0, 0, 0, 1, 0.5)])
        s = ReciPro.STEM
        s.AccVol = 200; s.ConvergenceAngle = 12; s.DetectorInnerAngle = 14; s.DetectorOuterAngle = 40
        s.AngularResolution = 2; s.Thickness = 10; s.Defocus = 0; s.Cs = 0; s.DeltaV = 0; s.EffectiveSourceSize = 0
        s.SingleImageMode(); s.ImageSize(6, 6); s.ImageResolution = 50; s.Threads = 4
        s.EdxEnabled = False; s.DisplayBoth()
        s.Open()
        s.Method = "auto"; s.TdsKernel = "default"
        s.Simulate()
        assert "Shared-matrix method" in s.BasisSummary()
        """ + "\n" + (save ? """
        from System.IO import File
        for ext in [".pdf", ".svg"]:
            path = r"@DIR@\untouched" + ext
            File.WriteAllText(path, "keep")
            s.SaveImageAsEmf(path)
            assert File.ReadAllText(path) == "keep", ext
            assert File.Exists(path + ".emf")
        """ : """
        import clr
        clr.AddReference("System.Windows.Forms")
        from System.Windows.Forms import Application
        win = next(f for f in Application.OpenForms if f.GetType().Name == "FormImageSimulator")
        waves = win.Controls.Find("groupBoxDiffractedWaves", True)[0]
        assert not waves.Visible
        ReciPro.HRTEM.Open()
        assert waves.Visible, "HRTEM wave count still hidden"
        """));

    /// <summary>261222Cl 追加: 入射方向別でも、晶帯軸では逆格子にそろえた格子を使う。角度分解能の下の行は、実際に使う入射方向の数を出し (正方の格子の分割数は出さない)、
    /// EDX の推奨の分割数 (48) を下回っても、橙色の警告と確認を出さずに計算できる。傾けると正方の格子の分割数と橙色に戻る</summary>
    [NativeExeFact]
    public void PerDirectionLabel_ShowsTheGridThatIsUsed() => Run("""
        import clr
        clr.AddReference("System.Windows.Forms"); clr.AddReference("System.Drawing")
        from System.Windows.Forms import Application
        from System.Drawing import Color
        c = ReciPro.Crystal
        c.BeginCreate("Si"); c.SetSpaceGroupByNumber(227, "1"); c.SetCellInAng(5.431); c.AddAtom("Si1", "Si", 0, 0, 0, 1, 0.5); c.Commit()
        ReciPro.Dir.SetRotationMatrix(1,0,0,0,1,0,0,0,1)
        s = ReciPro.STEM
        s.AccVol = 200; s.ConvergenceAngle = 12; s.DetectorInnerAngle = 14; s.DetectorOuterAngle = 40
        s.AngularResolution = 2; s.Thickness = 5; s.Defocus = 0; s.Cs = 0; s.DeltaV = 0; s.EffectiveSourceSize = 0
        s.SingleImageMode(); s.ImageSize(6, 6); s.ImageResolution = 50; s.Threads = 4; s.NumberOfDiffractedWaves = 24
        s.Open()
        s.Method = "per_direction"; s.TdsKernel = "default"; s.EdxEnabled = True
        win = next(f for f in Application.OpenForms if f.GetType().Name == "FormImageSimulator")
        label = win.Controls.Find("labelEdxProbeGrid", True)[0]
        aligned = label.Text
        assert u"\u00b2" not in aligned, aligned.encode("unicode_escape")
        assert label.ForeColor != Color.DarkOrange
        s.Simulate()
        info = s.RunInfo()
        assert "directions on the projected reciprocal lattice" in info, info
        assert "requested direction grid" in info, info
        count = info.split(" directions on the projected reciprocal lattice")[0].split(" ")[-1]
        assert count in aligned, count + " / " + str(aligned.encode("unicode_escape"))
        ReciPro.Dir.RotateInDeg(1, 0, 0, 1)
        assert u"\u00b2" in label.Text, label.Text.encode("unicode_escape")
        assert label.ForeColor == Color.DarkOrange
        s.EdxEnabled = False
        assert label.ForeColor != Color.DarkOrange
        """);
}
