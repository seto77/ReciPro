using Xunit;

namespace ReciPro.Tests;

// 270102Cl 追加: 条件を変えた後の画面・表・保存が、今の条件と合うことの試験
[Collection("Macro CLI")]
public class CurrentConditionsTests
{
    const string Common = """
        import clr, math
        for name in ("System.Windows.Forms", "System.Drawing", "Crystallography", "Crystallography.Controls"): clr.AddReference(name)
        from System import Array, EventArgs, Object, Single
        from System.Reflection import BindingFlags
        from System.Windows.Forms import Application, DataGridViewCellEventArgs
        from Crystallography import MasterPattern, PointD, Vector3DBase
        main = next(w for w in Application.OpenForms if w.GetType().Name == "FormMain")
        flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public
        def field(o, name): return o.GetType().GetField(name, flags).GetValue(o)
        def prop(o, name): return o.GetType().GetProperty(name, flags).GetValue(o)
        def call(o, name, *args): return o.GetType().GetMethod(name, flags).Invoke(o, Array[Object](args))
        def standard():
            # 保存された画面の設定に依らないように
            d = ReciPro.DifSim; win = main.FormDiffractionSimulator
            d.TauInDeg = d.PhiInDeg = 0; win.FormDiffractionSimulatorGeometry.ShowDetectorArea = win.IsCenterFixed = False
            field(win, "checkBoxFlipHorizontally").Checked = field(win, "checkBoxFlipVertically").Checked = False
            win.Resolution = 0.05; d.ImageSize(800, 700); d.Foot(0, 0)
        c = ReciPro.Crystal
        def crystal(name, a, group=225):
            c.BeginCreate(name); c.SetSpaceGroupByNumber(group)
            if group == 225: c.SetCellInAng(a)
            else: c.SetCellInAng(a, a, 1.6 * a, 90, 90, 120)
            c.AddAtom("Si1", "Si", 0, 0, 0, 1, 0.4); c.Commit()

        """;

    /// <summary>CBED の円盤はカメラ長・電圧・検出器の傾きに付いてくる。画像の中心、反射の表、ほかの画面との独立</summary>
    [Fact]
    public void Diffraction() => MacroTests.Run(Common + """
        crystal("test", 5.43)
        ReciPro.Dir.SetRotationMatrix(1, 0, 0, 0, 1, 0, 0, 0, 1)
        d = ReciPro.DifSim; d.Source_Electron(); d.Energy = 200; d.CameraLength2 = 1000
        win = main.FormDiffractionSimulator; standard()
        d.SetCBED(4, 1, 10, 20); d.SimulateCBED()
        cbed = win.FormDiffractionSimulatorCBED
        g = [Vector3DBase(*[float(v) for v in r.split(",")[5:8]]) for r in d.CBEDDiskInfo().strip().split("\n")[1:]]
        def disks(): return [(x.Item4.X, x.Item4.Y, x.Item5.Width) for x in cbed.Disks]
        def placed(name):
            # 円盤の中心は、菊池線・ガイド円と同じ変換の位置
            assert len(g) == len(cbed.Disks) > 4
            for v, x in zip(g, disks()):
                p = win.ConvertReciprocalToDetector(v)
                assert abs(x[0] - p.X) + abs(x[1] - p.Y) < 1e-9 and abs(x[2] - 2 * math.tan(0.004) * d.CameraLength2) < 1e-9, (name, x, p)
        placed("start"); before = disks()
        d.CameraLength2 = 2000; placed("camera length")
        assert all(abs(q[i] - 2 * p[i]) < 1e-9 for p, q in zip(before, disks()) for i in range(3))
        d.TauInDeg = 0.5; d.PhiInDeg = 30; placed("tilt")
        assert max(abs(disks()[0][0]), abs(disks()[0][1])) > 1, disks()[0]
        d.TauInDeg = d.PhiInDeg = 0; d.CameraLength2 = 1000
        assert all(abs(q[i] - p[i]) < 1e-9 for p, q in zip(before, disks()) for i in range(3))

        # 「中心を固定」: 傾き・カメラ長・検出器の表示を変えても、開き直しても、固定した点が中心にある
        d.Beam_Parallel(); d.Calc_Kinematical(); d.ExcitationError = 0.5
        combo = field(win, "comboBoxCenter"); win.IsCenterFixed = True
        def fixed(name): assert abs(win.Foot.X - win.FixedCenter.X) + abs(win.Foot.Y - win.FixedCenter.Y) < 1e-9, (name, win.Foot, win.FixedCenter)
        combo.SelectedIndex = 1 # 直接スポット
        d.TauInDeg = 0.5; fixed("tilt"); d.CameraLength2 = 2000; fixed("camera length")
        assert abs(win.Foot.X) + abs(win.Foot.Y) > 1, win.Foot
        d.Close(); d.Open(); fixed("open")
        combo.SelectedIndex = 2 # 検出器の中心
        geo = win.FormDiffractionSimulatorGeometry
        geo.ShowDetectorArea = True; geo.DetectorWidth = geo.DetectorHeight = 100; geo.DetectorPixelSize = 0.5; geo.FootX = 20; fixed("detector")
        geo.ShowDetectorArea = False; fixed("detector off")
        d.Foot(5, 0); d.CameraLength2 = 1000
        assert not win.IsCenterFixed and abs(win.Foot.X - 5) < 1e-9, win.Foot # マクロで決めた中心は残る
        combo.SelectedIndex = 0; d.TauInDeg = 0

        # 画面の外へ動かした中心を戻すと、反射も全部戻る
        def spots(): return set(tuple(r.split(",")[1:4]) for r in d.SpotInfo().strip().split("\n")[1:])
        d.Foot(0, 0); whole = spots()
        assert len(whole) > 8, whole
        d.Foot(-2 * win.Resolution * field(win, "graphicsBox").ClientSize.Width, 0); assert not whole <= spots(), win.Foot
        call(win, "ButtonResetCenter_Click", None, EventArgs.Empty)
        assert whole <= spots(), len(spots())

        # 斑点を描いていないときは、前の反射を表に残さない
        table = win.FormDiffractionBeamTable; table.Visible = True; win.Draw()
        button = field(win, "toolStripButtonDiffractionSpots")
        assert table.Beams.Length > 0
        button.Checked = False; assert table.Beams.Length == 0
        table.Visible = False; call(win, "ButtonDetailsOfSpots_Click", None, EventArgs.Empty) # 消してから表を開いても同じ
        assert table.Beams.Length == 0, table.Beams.Length
        button.Checked = True; assert table.Beams.Length > 0
        # 中心を動かすと、表も今の範囲の反射になる
        def rows(): return set((b.H, b.K, b.L) for b in table.Beams)
        before = rows(); table.Visible = False; d.SpotInfo(); call(win, "ButtonDetailsOfSpots_Click", None, EventArgs.Empty); assert rows() == before # 反射の一覧を取った後に開いた表も同じ
        near = rows(); d.Foot(-2 * win.Resolution * field(win, "graphicsBox").ClientSize.Width, 0); assert not near <= rows()
        d.Foot(0, 0); assert near <= rows()
        table.Visible = False

        # EBSD とステレオ投影は、回折の画面の反射を書き換えない
        d.Source_Xray(); d.Wavelength = 0.07; d.CameraLength2 = 40; d.ExcitationError = 1; before = d.SpotInfo()
        assert before.count("\n") > 5, before
        main.FormEBSD.SetVector()
        assert d.SpotInfo() == before
        s = main.FormStereonet
        field(s, "radioButtonPlanes").Checked = field(s, "radioButtonHighStructureFactor").Checked = True
        call(s, "setVector")
        assert d.SpotInfo() == before
        assert field(s, "listBoxSpecifiedIndices").Items.Count > 0 and len(main.Crystal.VectorOfG_KikuchiLine) > 0
        d.Close()
        """);

    const string Files = """
        from System.IO import Directory, File
        from System.Drawing import Image
        from System.Text import Encoding
        clr.AddReference("BitMiracle.LibTiff.NET")
        from BitMiracle.LibTiff.Classic import Tiff as LibTiff, TiffTag
        from System import BitConverter, Byte
        folder = r"@DIR@" + "\\"
        def png(path): # PNG の説明
            image = Image.FromFile(path)
            try: return Encoding.ASCII.GetString(image.GetPropertyItem(270).Value).rstrip("\0")
            finally: image.Dispose()
        def tif(path): # TIFF の説明と、浮動小数の画素
            image = LibTiff.Open(path, "r")
            try:
                width, height, bits = [image.GetField(t)[0].ToInt() for t in (TiffTag.IMAGEWIDTH, TiffTag.IMAGELENGTH, TiffTag.BITSPERSAMPLE)]
                values, line = [], Array.CreateInstance(Byte, image.ScanlineSize())
                if bits == 32:
                    for y in range(height): image.ReadScanline(line, y); values += [BitConverter.ToSingle(line, 4 * x) for x in range(width)]
                return image.GetField(TiffTag.IMAGEDESCRIPTION)[0].ToString(), values
            finally: image.Dispose()
        def has(text, *parts):
            for p in parts: assert p in text, (p, text)

        """;

    /// <summary>回折の画面の保存: 条件がファイルの説明に入る。CBED の TIFF は画面の γ に依らない計算した強度で、条件は表示中の円盤を計算したもの。反射の表の条件は、表を作ったときのもの</summary>
    [Fact]
    public void SavedDiffraction() => MacroTests.Run(Common + Files + """
        crystal("test", 5.43)
        ReciPro.Dir.SetRotationMatrix(1, 0, 0, 0, 1, 0, 0, 0, 1)
        d = ReciPro.DifSim; d.Source_Electron(); d.Energy = 200; d.CameraLength2 = 1000; d.NumberOfDiffractedWaves = 30; d.Thickness = 30
        win = main.FormDiffractionSimulator; table = win.FormDiffractionBeamTable
        d.Open(); d.Beam_Parallel(); d.Calc_Kinematical()
        def picture(*parts):
            info = d.RunInfo(); has(info, "display colors", "test (Si), Fm-3m, a 0.543", "crystal rotation (row-major) 1 0 0 0 1 0 0 0 1", "camera length 1000 mm", *parts)
            d.SaveAsPng(folder + "a.png"); d.SaveAsTif(folder + "a.tif")
            for text in (png(folder + "a.png"), tif(folder + "a.tif")[0]): assert text.startswith("ReciPro: " + "; ".join(info.split("\r\n")) + "; ReciPro "), (text, info)
        picture("Kinematical diffraction spots", "Electron 200 kV")
        d.Calc_Dynamical(); picture("Parallel-beam electron diffraction", "(30 requested)", "thickness 30 nm")

        # 表の条件は、表を作ったときのまま (描画を止めている間に方位・厚さを変えても混ざらない)
        table.Visible = True; win.Draw()
        def head(): return [l for l in call(table, "BuildTableText", False).split("\r\n") if l.startswith("#")]
        first = head(); has("\n".join(first), "rotation_matrix (E11 E12 E13 E21 ... E33): 1 0 0 0 1 0 0 0 1", "number_of_diffracted_waves: 30", "thickness_nm: 30", "Parallel beam")
        win.SkipDrawing = True
        ReciPro.Dir.SetRotationMatrix(0, 1, 0, 0, 0, 1, 1, 0, 0); d.Thickness = 50
        assert head() == first, head()
        win.SkipDrawing = False
        has("\n".join(head()), "E33): 0 1 0 0 0 1 1 0 0", "thickness_nm: 50")
        ReciPro.Dir.SetRotationMatrix(1, 0, 0, 0, 1, 0, 0, 0, 1)

        # CBED (表を出したまま切り替える)
        d.SetCBED(4, 1, 10, 20, 30, 20); assert d.SimulateCBED() == 2
        cbed = win.FormDiffractionSimulatorCBED
        has("\n".join(head()), "Convergent beam (CBED)", "max_semiangle_mrad: 4", "number_of_diffracted_waves: 20")
        def disks(gamma):
            field(cbed, "trackBarGamma").Value = gamma
            for old in Directory.GetFiles(folder): File.Delete(old)
            call(win, "SaveCbedDisks", folder + "d", False); call(win, "SaveCbedDisks", folder + "d", True); call(win, "SaveCbedPattern", folder + "p")
            files = sorted(Directory.GetFiles(folder))
            return dict((f[len(folder):], tif(f) if f.endswith("tif") else (png(f), None)) for f in files)
        plain, curved = disks(0), disks(3)
        assert len(plain) == 4 * len(cbed.Disks) + 2 and plain == curved, sorted(plain)
        for t, thickness in enumerate((10, 30)):
            for h, k in ((0, 0), (2, 0), (0, -2)):
                text, values = curved["d ({0}nm_{1}_{2}_0).tif".format(thickness, h, k)]
                has(text, "intensity of the {0} {1} 0 disk".format(h, k), "; thickness {0} nm; CBED of test (Si)".format(thickness), "convergence semi-angle 4 mrad; 8 x 8 beam directions", "(20 requested)")
                expected = [0 if math.isnan(v) else v for v in d.GetCBEDDiskValues(h, k, 0, t)]
                assert max(expected) > 0 and max(abs(a - b) for a, b in zip(values, expected)) < 1e-6, (h, k, t)
                has(curved["d ({0}nm_{1}_{2}_0).png".format(thickness, h, k)][0], "picture of the {0} {1} 0 disk".format(h, k), "display colors")
            text, values = curved["p ({0}nm).tif".format(thickness)]
            has(text, "intensity of the pattern", "camera length 1000 mm", "; thickness {0} nm; CBED of test (Si)".format(thickness))
            assert abs(max(values) - max(max(v[1]) for n, v in curved.items() if n.startswith("d ({0}nm".format(thickness)) and v[1])) < 1e-3, max(values)
        field(cbed, "numericBoxAlphaMax").Value = 6 # 計算し直していない入力は、表示中の円盤の条件に混ざらない
        has(call(cbed, "DescribeDisks", "pattern", False, ""), "convergence semi-angle 4 mrad"); assert call(table, "BuildTableText", False) is None # 表は空になる
        table.Visible = False; d.Close()
        """);

    /// <summary>試験の途中で止めず、合わない所を全部集めて最後に出す</summary>
    const string Checks = """
        bad = []
        def check(name, ok, *info):
            if not ok: bad.append((name,) + info)
        def want(name, text, yes=(), no=()):
            for p in yes: check(name, p in text, "missing: " + p, text)
            for p in no: check(name, p not in text, "should not be there: " + p, text)

        """;

    /// <summary>回折の画面: 円盤の γ と位置、中心の固定、描き直し、今の線源の反射、菊池線とデバイ環の範囲</summary>
    [Fact]
    public void DiffractionView() => MacroTests.Run(Common + Files + Checks + """
        from System.Windows.Forms import MouseEventArgs, MouseButtons
        from System.Drawing import Bitmap, Graphics
        crystal("test", 5.43)
        ReciPro.Dir.SetRotationMatrix(1, 0, 0, 0, 1, 0, 0, 0, 1)
        d = ReciPro.DifSim; d.Source_Electron(); d.Energy = 200; d.CameraLength2 = 1000
        win = main.FormDiffractionSimulator; geo = win.FormDiffractionSimulatorGeometry; cbed = win.FormDiffractionSimulatorCBED
        combo = field(win, "comboBoxCenter"); standard()
        spots, kikuchi = field(win, "toolStripButtonDiffractionSpots"), field(win, "toolStripButtonKikuchiLines")

        # 円盤の γ は、出射の向きが入射の中心となす角で決まる (円盤の中心でなく。円盤は 3 x 3 画素)
        d.SetCBED(3, 2, 10, 20); d.SimulateCBED()
        bar = field(cbed, "trackBarGamma")
        def disk(h, k): return next(x for x in cbed.Disks if (x.Item1, x.Item2, x.Item3) == (h, k, 0))
        def gain(h, k, value=100):
            bar.Value = 0; bar.Value = value
            p = disk(h, k).Item7
            return [p.SrcValuesGray[i] / p.SrcValuesGrayOriginal[i] for i in (1, 3, 4, 5, 7)]
        near = lambda a, b: all(abs(x - y) < 1e-6 * abs(y) for x, y in zip(a, b))
        r = gain(0, 0); check("gamma center", abs(r[2] - 1) < 1e-9 and max(r) - min(r[0:2] + r[3:]) < 1e-6 and max(r) > 1, r)
        q = gain(2, 0); check("gamma order", q[3] > q[2] > q[1] > 1 and abs(q[0] - q[4]) < 1e-9 * q[0], q)
        d.CameraLength2 = 2000; check("gamma camera", near(gain(2, 0), q), q, gain(2, 0)); d.CameraLength2 = 1000
        d.TauInDeg = 30; check("gamma tilt", near(gain(2, 0), q), q, gain(2, 0))
        bar.Value = 0; d.TauInDeg = 100; t = field(cbed, "trackBarIntensityBrightnessMax"); t.Value -= 1; t.Value += 1
        # 直接スポットを投影できない傾きでは、中心は垂線の足 (デバイ環の探索が終わる)
        ring = field(win, "toolStripButtonDebyeRing"); ring.Checked = True; combo.SelectedIndex = 1; win.IsCenterFixed = True
        d.TauInDeg = 95; check("no direct spot", win.Foot.X == 0 and win.Foot.Y == 0, win.Foot); win.IsCenterFixed = False; combo.SelectedIndex = 0; ring.Checked = False; d.TauInDeg = 100
        check("gamma NaN", not any(math.isnan(v) for v in disk(2, 0).Item7.SrcValuesGray))

        # 円盤の位置 (画面の変換とは別の式で): φ = 0 の直接波は (0, L tan τ)、200 の円盤は L λ |G|
        d.TauInDeg = 5; p = disk(0, 0).Item4; check("direct", abs(p.X) + abs(p.Y - 1000 * math.tan(math.radians(5))) < 1e-6, p)
        d.TauInDeg = 0
        for kv, wave in ((300, 0.00196875), (200, 0.00250793)):
            d.Energy = kv; p = disk(2, 0).Item4
            check("disk200", abs(math.hypot(p.X, p.Y) - 1000 * wave * 2 / 0.543) < 1e-3, kv, p)

        # 中心を動かすと描き直す。カメラ長の変更は 1 回だけ描く
        d.Beam_Parallel(); d.Calc_Kinematical(); d.ExcitationError = 0.5
        d.Foot(5, 0); check("foot draws", any(g.Flag2 for g in main.Crystal.VectorOfG)); d.Foot(0, 0)
        count = [0]
        def painted(s, e): count[0] += 1
        field(win, "graphicsBox").Paint += painted
        d.CameraLength2 = 1234; check("one draw", count[0] == 1, count[0]); d.CameraLength2 = 1000

        # 固定した中心: 検出器の画面の中ボタン・検出器の表示・光学系の切り替え
        def fixed(name): check("fixed " + name, abs(win.Foot.X - win.FixedCenter.X) + abs(win.Foot.Y - win.FixedCenter.Y) < 1e-9, win.Foot, win.FixedCenter)
        combo.SelectedIndex = 2; win.IsCenterFixed = True; geo.ShowDetectorArea = True; geo.DetectorWidth = geo.DetectorHeight = 100; geo.DetectorPixelSize = 0.5; geo.FootX = 20
        win.SkipEvent = True; geo.FootX += 10; win.SkipEvent = False
        call(win, "graphicsBox_MouseUp", None, MouseEventArgs(MouseButtons.Middle, 1, 100, 100, 0)); fixed("ctrl+middle")
        geo.ShowDetectorArea = False; fixed("detector off")
        combo.SelectedIndex = 1; d.Source_Xray(); d.Wavelength = 0.07; d.TauInDeg = 5; d.Beam_PrecessionXray(); fixed("precession")
        d.Beam_Parallel(); d.TauInDeg = 0; d.Foot(0, 0); combo.SelectedIndex = 0

        # 斑点を描いていないとき・画面を閉じているときも、今の線源の値
        d.Source_Electron(); d.Energy = 200; d.Calc_Kinematical()
        kikuchi.Checked = False; spots.Checked = False; d.Source_Xray(); d.Wavelength = 0.07; d.CameraLength2 = 40; d.ExcitationError = 1
        a = d.SpotInfo(); spots.Checked = True; b = d.SpotInfo(); check("spots off", a == b and a.count("\n") > 5, a[:400], b[:400])
        d.Close(); d.Source_Neutron(); d.Wavelength = 0.07
        d.RunInfo(); a = [(g.Index, g.RawIntensity) for g in main.Crystal.VectorOfG][:50]; win.SetVector(); b = [(g.Index, g.RawIntensity) for g in main.Crystal.VectorOfG][:50]
        check("closed window", a == b, a[:3], b[:3])
        d.ImageSize(500, 500); d.RunInfo(); d.ImageSize(1500, 1400); d.RunInfo(); a = len(main.Crystal.VectorOfG); win.SetVector(); b = len(main.Crystal.VectorOfG); check("closed size", a == b, a, b)
        d.Open()

        # 画面を大きくすると、反射も増える
        d.Source_Electron(); d.Energy = 200; d.CameraLength2 = 1000; d.Calc_Kinematical(); d.ExcitationError = 0.5
        d.ImageSize(400, 400); d.ImageSize(800, 700); a = len(main.Crystal.VectorOfG); win.SetVector(); b = len(main.Crystal.VectorOfG); check("size", a == b, a, b)

        spots.Checked = False; d.ImageSize(1000, 900); a = len(main.Crystal.VectorOfG); win.SetVector(); b = len(main.Crystal.VectorOfG); check("size, nothing drawn", a == b, a, b); spots.Checked = True; d.ImageSize(800, 700)
        win.SkipDrawing = True; d.ImageSize(1200, 950); win.SkipDrawing = False; d.RunInfo(); a = len(main.Crystal.VectorOfG); win.SetVector(); b = len(main.Crystal.VectorOfG); check("size while the drawing is suspended", a == b, a, b)
        d.ImageSize(800, 700)

        # 菊池線は、中心から離れた所・拡大した所でも画面の端から端まで
        spots.Checked = False; kikuchi.Checked = True
        for n in ("toolStripButtonScale", "toolStripButtonIndexLabels", "toolStripButtonDebyeRing"): field(win, n).Checked = False
        box = field(win, "graphicsBox")
        def lines(foot, resolution, y):
            win.Resolution = resolution; d.Foot(-foot, y)
            b = Bitmap(box.ClientSize.Width, box.ClientSize.Height); g = Graphics.FromImage(b)
            win.Draw(g, False, False); g.Dispose()
            col = lambda x: set(y for y in range(b.Height) if b.GetPixel(x, y).ToArgb() != field(win, "colorControlBackGround").Color.ToArgb())
            left, right = col(3), col(b.Width - 4)
            b.Dispose()
            return [y for y in left if any(abs(y - z) < 3 for z in right)]
        for foot, res, y in ((0, 0.025, 0), (15, 0.025, 0), (50, 0.025, 0), (12, 0.005, 4.62)): # 0 2 0 の線は中心から 4.62 mm
            check("kikuchi range", len(lines(foot, res, y)) > 0, foot, res)
        # 候補は、拡大・大きさ・中心に依らない
        found = field(win, "kikuchiLines"); assert found.Count >= 100
        for change in (lambda: setattr(win, "Resolution", 0.2), lambda: setattr(win, "Resolution", 0.004), lambda: d.ImageSize(700, 700), lambda: d.Foot(30, 0)):
            change(); check("kikuchi candidates", Object.ReferenceEquals(found, field(win, "kikuchiLines")), win.Resolution)
        # 禁制反射だけが残る範囲でも、強度は 0
        field(win, "radioButtonKikuchiThresholdOfLength").Checked = True; field(win, "numericBoxKikuchiThresholdOfLength").Value = 2
        found = field(win, "kikuchiLines"); check("forbidden Kikuchi lines", found.Count == 6 and max(g.RelativeIntensity for g in found) == 0, found.Count); field(win, "radioButtonKikuchiThresholdOfStructureFactor").Checked = True
        win.Resolution = 7 / math.hypot(box.Width / 2.0, box.Height / 2.0); d.Foot(0, 0); found = list(main.Crystal.VectorOfG); check("forbidden spots", len(found) > 0 and max(g.RelativeIntensity for g in found) == 0, len(found))
        win.Resolution = 0.05; kikuchi.Checked = False; spots.Checked = True; d.Foot(0, 0)

        # CBED の像に重ねたデバイ環は、像の隅まで。画面の範囲が円盤の 1 画素より小さくても保存できる
        field(win, "checkBoxDebyeRingIgnoreIntensity").Checked = True
        field(cbed, "checkBoxDrawGuideCircles").Checked = False; spots.Checked = False
        def copy(on):
            ring.Checked = on; path = folder + ("on.png" if on else "off.png")
            call(win, "SaveOrCopyDetector", True, True, False, True, path)
            return Bitmap(path)
        d.SetCBED(4, 1, 10, 20); d.SimulateCBED(); win.Resolution = 0.0005; one = copy(False); check("tiny", one.Width == one.Height == 1, one.Width, one.Height); one.Dispose()
        d.SetCBED(30, 20, 10, 20); d.SimulateCBED(); win.Resolution = 0.2; one = copy(False); check("coarse", (one.Width, one.Height) == (int(box.Width * (0.2 / 10)), int(box.Height * (0.2 / 10))), one.Width, one.Height, box.Size); one.Dispose() # 円盤の画素は 20 mm、解像度の上限は 10 mm
        win.Resolution = 0.08; d.SetCBED(4, 0.02, 10, 20); d.SimulateCBED()
        on, off = copy(True), copy(False)
        w, h = on.Width, on.Height
        reach = max([0] + [math.hypot(x - w / 2.0, y - h / 2.0) for x in range(0, w, 7) for y in range(0, h, 7) if on.GetPixel(x, y).ToArgb() != off.GetPixel(x, y).ToArgb()])
        check("rings", reach > 0.8 * math.hypot(w, h) / 2, reach, w, h)
        on.Dispose(); off.Dispose(); spots.Checked = True
        # 一覧で何も選んでいないときも、広げた範囲のデバイ環を描く
        d.Beam_Parallel(); d.Calc_Kinematical(); win.Resolution = 0.02; d.ImageSize(800, 700); ring.Checked = True; main.listBox.ClearSelected()
        d.ImageSize(1200, 950); a = len(main.Crystal.Plane); win.SetVector(); b = len(main.Crystal.Plane); check("rings, no selection", a == b > 0, a, b); ring.Checked = False
        d.Close()
        assert not bad, "\n".join(str(b) for b in bad)
        """);

    /// <summary>条件の文: 計算していない円盤、弱いビームの補正、LACBED、点滅の間の表、反転・異常分散・消滅則・背面ラウエ・菊池線、複数の結晶、対物絞り、名前の文字</summary>
    [Fact]
    public void ConditionTexts() => MacroTests.Run(Common + Files + Checks + """
        crystal("test", 5.43)
        ReciPro.Dir.SetRotationMatrix(1, 0, 0, 0, 1, 0, 0, 0, 1)
        d = ReciPro.DifSim; d.Source_Electron(); d.Energy = 200; d.CameraLength2 = 1000; d.NumberOfDiffractedWaves = 30 # native の無い CI では、既定の波の数の歳差に数分かかる
        win = main.FormDiffractionSimulator; cbed = win.FormDiffractionSimulatorCBED; table = win.FormDiffractionBeamTable
        def head(): return "\n".join(l for l in (call(table, "BuildTableText", False) or "").split("\r\n") if l.startswith("#"))
        spots = field(win, "toolStripButtonDiffractionSpots"); standard()

        # CBED: 計算の前、弱いビームの補正、LACBED、表の計算方法、円盤の TIFF
        d.Open(); d.Beam_Convergence(); d.SetCBED(4, 1, 10, 20); field(cbed, "checkBoxDrawGuideCircles").Checked = True
        want("not calculated", d.RunInfo(), ["no CBED disks", "guide circles: semi-angle 4 mrad"])
        table.Visible = True
        field(cbed, "checkBoxDressedTail").Checked = True; field(cbed, "numericBoxMaxNumOfG").Value = 40
        d.SimulateCBED(); text = d.RunInfo(); want("weak beams", text, ["(40 requested)", "weak-beam correction on"]); want("weak beams table", head(), ["number_of_diffracted_waves: 40", "weak_beam_correction: on"])
        field(cbed, "checkBoxDressedTail").Checked = False; field(cbed, "numericBoxMaxNumOfG").Value = 20
        d.SimulateCBED(); want("no correction", d.RunInfo(), ["(20 requested)", "weak-beam correction off"])
        d.Calc_Kinematical(); win.Draw(); want("method", head(), ["Dynamical (Bloch wave)", "Convergent beam (CBED)", "structure_id"], ["Kinematical"])
        d.Calc_Dynamical()
        field(cbed, "trackBarGamma").Value = 0; call(win, "SaveCbedDisks", folder + "d", False)
        want("disk", tif(next(f for f in Directory.GetFiles(folder) if f.endswith("_0_0_0).tif")))[0], ["equally spaced by", "direction cosines", "thickness 10 nm"])
        for f in Directory.GetFiles(folder): File.Delete(f)
        field(cbed, "radioButtonLACBED").Checked = True; d.SimulateCBED(); want("LACBED", head(), ["LACBED"], ["(CBED)"]); want("LACBED circles", d.RunInfo(), ["guide circles: semi-angle 4 mrad at 0 0 0, crosses at the other reflections (", " reflections in the calculation)"]); field(cbed, "radioButtonCBED").Checked = True
        d.SimulateCBED()

        # 状態の欄からコピーする文: 欄の値と、表示中の円盤の条件
        d.Energy = 300; want("status bar", call(win, "StatusText"), ["Energy:\t300 kV", "Convergence semi-angle:\t4 mrad", "CBED disks shown:\tthickness 10 nm; CBED of test", "200 kV", "other conditions"]); d.Energy = 200; want("status bar", call(win, "StatusText"), ["CBED disks shown"], ["other conditions"])

        # 点滅で斑点が消えている間は、表を書き換えない
        d.Beam_Parallel(); d.Calc_Kinematical(); d.ExcitationError = 0.5; win.Draw()
        timer = field(win, "timerBlinkSpot"); first, count = head(), table.Beams.Length
        timer.Tag = False; ReciPro.Dir.SetRotationMatrix(0, 1, 0, 0, 0, 1, 1, 0, 0); check("blink", head() == first and table.Beams.Length == count, first, head()); timer.Tag = True
        ReciPro.Dir.SetRotationMatrix(1, 0, 0, 0, 1, 0, 0, 0, 1); table.Visible = False

        # 反転、異常分散、消滅則、背面ラウエ、菊池線、複数の結晶
        want("electron", d.RunInfo(), [], ["anomalous", "flipped"])
        field(win, "checkBoxFlipHorizontally").Checked = True; want("flip", d.RunInfo(), ["flipped horizontally"]); field(win, "checkBoxFlipHorizontally").Checked = False
        d.Source_Xray(); d.Wavelength = 0.07; want("X-ray", d.RunInfo(), ["anomalous dispersion on"]); field(win, "checkBoxAnomalousDispersion").Checked = False; want("X-ray", d.RunInfo(), ["anomalous dispersion off"]); field(win, "checkBoxAnomalousDispersion").Checked = True
        d.CameraLength2 = 40; table.Visible = True; win.Draw(); want("X-ray table", head(), ["anomalous_dispersion: on"], ["reflections: "])
        d.Calc_Excitation(); want("excitation", d.RunInfo(), ["lattice centering", "screw axes"]); want("excitation table", head(), ["reflections: absent by the lattice centering"])
        d.CameraLength2 = 1000; d.Source_Electron(); d.Energy = 200; d.Beam_PrecessionElectron(); d.Calc_Excitation(); win.Draw(); want("no precession", head(), ["Parallel beam"], ["Precession", "anomalous"]); d.Calc_Dynamical(); win.Draw(); want("precession", head(), ["Precession (electron)", "precession_steps"])
        table.Visible = False; d.Source_Xray(); d.Wavelength = 0.07; d.Beam_Parallel(); d.Calc_Excitation()
        d.Tau = 0.1; field(win, "radioButtonBeamBackLaue").Checked = True
        want("back Laue", d.RunInfo(), ["white X-rays", "50 keV", "perpendicular to the beam", "only the reflections of |g| <= 42"], ["excitation error only", "reciprocal-lattice spots", "detector tilt tau"])
        d.Tau = 0; d.Source_Electron(); d.Energy = 200; d.Calc_Kinematical()
        field(win, "comboBoxKikuchiMode").SelectedIndex = 0; field(win, "toolStripButtonKikuchiLines").Checked = True; want("Kikuchi", d.RunInfo(), ["Kikuchi lines: geometrical"])
        field(win, "radioButtonKikuchiThresholdOfLength").Checked = True; field(win, "numericBoxKikuchiThresholdOfLength").Value = 0; want("no Kikuchi line", d.RunInfo(), ["no reflection"])
        field(win, "numericBoxKikuchiThresholdOfLength").Value = 5; want("Kikuchi threshold", d.RunInfo(), ["|g| < 5 nm^-1"])
        # 帯が 1 本も計算できない向きでは、幾何の線
        from System.Threading import Thread
        c.BeginCreate("prim"); c.SetSpaceGroupByNumber(221); c.SetCellInAng(5.43); c.AddAtom("Si1", "Si", 0, 0, 0, 1, 0.4); c.Commit()
        ReciPro.Dir.ProjectAlongAxis(1, 1, 1); field(win, "numericBoxKikuchiThresholdOfLength").Value = 2; field(win, "comboBoxKikuchiMode").SelectedIndex = 2
        def wait():
            for i in range(3000):
                win.Draw()
                if call(win, "KikuchiDynamicalLayerFailure") is None: return
                Application.DoEvents(); Thread.CurrentThread.Join(20)
            check("Kikuchi bands not finished", False)
        wait(); want("no band", d.RunInfo(), ["Kikuchi lines: geometrical", "|g| < 2 nm^-1"], ["dynamical, thickness"])
        ReciPro.Dir.ProjectAlongAxis(0, 0, 1); field(win, "numericBoxKikuchiThresholdOfLength").Value = 5; wait(); want("bands", d.RunInfo(), ["Kikuchi bands: dynamical, thickness"])
        field(win, "comboBoxKikuchiMode").SelectedIndex = 0
        spots.Checked = False
        L = ReciPro.CrystalList
        crystal("test other", 4.05); L.Add(); crystal("test another", 4.05); L.Add()
        from System.Windows.Forms import SelectionMode
        main.listBox.SelectionMode = SelectionMode.MultiExtended
        main.listBox.ClearSelected()
        for i in [i for i, x in enumerate(main.listBox.Items) if x.Name in ("test other", "test another")]: main.listBox.SetSelected(i, True)
        check("two crystals", len(main.Crystals) == 2, len(main.Crystals))
        field(win, "toolStripButtonDebyeRing").Checked = True
        text = d.RunInfo(); check("main crystal only", ("test other (" in text) != ("test another (" in text), text)
        spots.Checked = True; text = d.RunInfo(); check("all crystals", "test other (" in text and "test another (" in text, text)
        name = main.Crystal.Name.strip(); want("main crystal", text, ["Kikuchi lines of " + name + ":", "Debye rings of " + name]); field(win, "toolStripButtonDebyeRing").Checked = False
        for save in (d.SaveAsPng, d.SaveAsTif, d.SaveAsEmf):
            try: save(folder + "none\\a"); check("no folder", False, save)
            except IOError: pass
        d.Close()

        # 像の画面の反射の表の対物絞り。ASCII でない名前
        main.listBox.SelectionMode = SelectionMode.One
        crystal(u"\u77f3\u82f1", 5.43)
        w = ReciPro.HRTEM; w.AccVol = 200; w.NumberOfDiffractedWaves = 20; w.ImageSize(16, 16); w.ImageResolution = 0.02; w.ApertureShiftX = w.ApertureShiftY = 0; w.ApertureSemiangle = 0.01; w.OpenAperture = True; w.Open(); w.SingleImageMode()
        img = main.FormImageSimulator; w.Simulate()
        call(img, "ButtonDetailsOfSpots_Click", None, EventArgs.Empty)
        text = "\n".join(l for l in call(field(img, "FormDiffractionSpotInfo") if img.GetType().GetField("FormDiffractionSpotInfo", flags) else prop(img, "FormDiffractionSpotInfo"), "BuildTableText", False).split("\r\n") if l.startswith("#"))
        want("aperture", text, ["objective_aperture", "Parallel beam", "Image simulator"])
        check("commas", not any("," in l for l in text.split("\n")), text)
        sheet = img.FormDiffractionSpotInfo; w.ApertureSemiangle = 0.01; w.OpenAperture = False; inside = sheet.Beams.Length
        want("aperture circle", d.RunInfo(), ["circle of the objective aperture: semi-angle 10 mrad"])
        ReciPro.STEM.Open(); text = call(sheet, "BuildTableText", False); check("STEM table", sheet.Beams.Length > inside and "objective_aperture" not in text and "Image simulator STEM" in text, inside, sheet.Beams.Length, text[:1500])
        w.Open(); w.Thickness = 30; w.SerialImageMode(True, False); w.SerialImageThicknessStart = 10; w.SerialImageThicknessStep = 10; w.SerialImageThicknessNum = 2; ReciPro.Potential.Open(); want("potential table", call(sheet, "BuildTableText", False), ["thickness_nm: 30", "Image simulator POTENTIAL"], ["objective_aperture"])
        w.Open(); w.SingleImageMode(); w.Simulate()
        w.SaveImageAsTif(folder + "q.tif"); want("name", tif(folder + "q.tif")[0], ["\\u77f3\\u82f1"])
        w.Close()
        assert not bad, "\n".join(str(b) for b in bad)
        """);

    /// <summary>像の画面の保存: 計算の後に方位・電圧を変えても、計算したときの条件がファイルの説明に入る。PNG と TIFF、HRTEM とポテンシャル</summary>
    [Fact]
    public void SavedImages() => MacroTests.Run(Common + Files + """
        crystal("test", 5.43)
        start = lambda: ReciPro.Dir.SetRotationMatrix(1, 0, 0, 0, 1, 0, 0, 0, 1)
        for w, name in ((ReciPro.HRTEM, "HRTEM of test (Si), Fm-3m"), (ReciPro.Potential, "Projected potential of test (Si), Fm-3m")):
            start(); w.AccVol = 200; w.NumberOfDiffractedWaves = 20; w.ImageSize(16, 16); w.ImageResolution = 0.02; w.SaveIndividually = False
            w.Open()
            if w is ReciPro.HRTEM:
                w.Thickness = 10; w.SerialImageMode(True, False); w.SerialImageThicknessStart = 10; w.SerialImageThicknessStep = 10; w.SerialImageThicknessNum = 2
            w.Simulate()
            ReciPro.Dir.SetRotationMatrix(0, 1, 0, 0, 0, 1, 1, 0, 0); w.AccVol = 300
            for old in Directory.GetFiles(folder): File.Delete(old)
            w.SaveImageAsPng(folder + "all.png"); w.SaveImageAsTif(folder + "one.tif"); w.SaveIndividually = True; w.SaveImageAsPng(folder + "one.png"); w.SaveIndividually = False
            files = [f[len(folder):] for f in sorted(Directory.GetFiles(folder))]
            tifs, pngs = [f for f in files if f.endswith(".tif")], [f for f in files if f.startswith("one") and f.endswith(".png")]
            assert len(tifs) == len(pngs) > 1, files
            common = (name, "; 200 kV; ", "crystal rotation (row-major) 1 0 0 0 1 0 0 0 1", "pixel size 0.02 nm")
            for f in tifs:
                text = tif(folder + f)[0]
                has(text, *common); assert "display colors" not in text and "-0 nm" not in text, text
                assert png(folder + f[:-3] + "png") == text.replace("ReciPro: ", "ReciPro: picture (the pixel values are display colors); ", 1), text
            has(png(folder + "all.png"), "images: ", *common)
            if w is ReciPro.HRTEM: has(tif(folder + tifs[0])[0], "; thickness 10 nm; "); has(tif(folder + tifs[1])[0], "; thickness 20 nm; "); has(png(folder + "all.png"), "; thickness 10 nm; ", "; thickness 20 nm; "); w.SingleImageMode()
            w.Close()
        start()
        """);

    /// <summary>EBSD の保存: 大きな検出器の値、BSE の分布の記録、投影できない配置</summary>
    [Fact]
    public void EbsdFiles() => MacroTests.Run(Common + """
        from System.IO import File
        crystal("test", 5.43)
        kind = clr.GetClrType(type(main.FormEBSD)).GetNestedType("ExportKind", BindingFlags.NonPublic)
        from System import Enum
        ebsd = main.FormEBSD; ebsd.Visible = True
        n = 16
        plane = Array[Single]([1 + 0.1 * (i % n) + 0.03 * (i // n) for i in range(n * n)])
        planes = Array[Array[Single]]([plane, plane])
        assert field(ebsd, "masterPatternEbsd").SetMasterPattern(MasterPattern(n, Array[float]([20.0]), Array[float]([5.0, 10.0]), planes, planes))
        for name in ("checkBoxShowDyanmicalEBSD", "checkBoxWithBSEDistribution", "radioButtonDetector"): field(ebsd, name).Checked = True
        def save(name):
            path = r"@DIR@" + "\\" + name
            call(ebsd, "SavePatternTo", path, Enum.Parse(kind, "Csv" if name.endswith("csv") else "Tiff"))
            if not File.Exists(path): return None
            if not name.endswith("csv"): return True
            lines = [l for l in File.ReadAllLines(path)]
            return [l for l in lines if l[0] == "#"], [[float(v) for v in l.split(",")] for l in lines if l[0] != "#"]
        ebsd.DetectorPixelWidth, ebsd.DetectorPixelHeight, ebsd.DetectorPixelSize = 2048, 8, 0.02
        small = save("small.csv")
        ebsd.DetectorPixelWidth, ebsd.DetectorPixelHeight, ebsd.DetectorPixelSize = 4096, 16, 0.01
        head, large = save("large.csv")
        assert len(large) == 16 and len(large[0]) == 4096 and any("4096 x 16" in l for l in head), (len(large), len(large[0]), head)
        assert any("with BSE distribution = False" in l for l in head), head # 分布はまだ無い
        for y in range(8):
            for x in range(0, 2048, 37): # 同じ場所の値
                mean = (large[2 * y][2 * x] + large[2 * y][2 * x + 1] + large[2 * y + 1][2 * x] + large[2 * y + 1][2 * x + 1]) / 4
                assert abs(mean - small[1][y][x]) < 1e-3 * abs(mean), (x, y, mean, small[1][y][x])
        assert save("large.tif")
        ebsd.DetectorPixelWidth, ebsd.DetectorPixelHeight, ebsd.DetectorPixelSize = 64, 48, 0.5
        tilt, y = ebsd.DetectorTiltDegree, ebsd.DetectorY
        first = save("a.csv")[1]
        ebsd.DetectorTiltDegree = 90; ebsd.DetectorY = 0 # 検出器の面が試料を通る
        assert save("b.csv") is None and save("b.tif") is None
        ebsd.DetectorTiltDegree = tilt; ebsd.DetectorY = y
        assert save("c.csv")[1] == first
        ebsd.Visible = False
        """);

    /// <summary>Spot ID v1: d は今の電圧・カメラ長の値。結果の一覧は、検索した結晶だけを回す</summary>
    [Fact]
    public void SpotIdV1() => MacroTests.Run(Common + """
        L = ReciPro.CrystalList
        crystal("cubic", 4.05); L.Add()
        crystal("hexagonal", 4.05, 194); L.Add()
        v1 = main.FormSpotIDv1; v1.Visible = True
        box = field(v1, "inputBoxP1L1")
        box.Length = 10; field(v1, "inputBoxP1L2").Length = 10; field(v1, "inputBoxP1L3").Length = 14.142
        spacing = lambda: field(box, "numericBoxDvalue").Value
        camera, energy = field(v1, "numericBoxCamaraLength"), field(v1, "numericBoxAccVol")
        values = []
        for change in (lambda: setattr(camera, "Value", 1000), lambda: setattr(camera, "Value", 2000), lambda: setattr(energy, "Value", 300), lambda: setattr(energy, "Value", 200)):
            change(); values.append(spacing())
            assert abs(spacing() - 10 * field(v1, "photo1").d1) < 1e-3, (spacing(), field(v1, "photo1").d1)
        assert abs(values[1] - 2 * values[0]) < 2e-3 and values[2] < 0.9 * values[1] and abs(values[3] - values[1]) < 1e-3, values
        energy.Value = 300; field(box, "numericBoxDvalue").Value = 2.0
        assert abs(10 * field(v1, "photo1").d1 - 2) < 1e-3 and abs(box.Length - 2000 * math.tan(2 * math.asin(0.00196875 / 0.4))) < 0.02, box.Length # 300 kV の波長 0.00196875 nm

        # 立方晶 (100)・(010) の図形を、2 つの結晶で探す
        main.UseMillerBravais = True
        energy.Value = 200
        for name in ("inputBoxP1L1", "inputBoxP1L2"): field(field(v1, name), "numericBoxDvalue").Value = 4.05 / 2
        field(v1, "inputBoxP1L3").Length = box.Length * math.sqrt(2)
        for name in ("numericBoxPhoto1L1Err", "numericBoxPhoto1L2Err", "numericBoxPhoto1L3Err"): field(v1, name).Value = 10
        rows = lambda name: next(i for i, x in enumerate(main.listBox.Items) if x.Name == name)
        def select(*which):
            main.listBox.ClearSelected()
            for name in which: main.listBox.SetSelected(rows(name), True)
        from System.Windows.Forms import SelectionMode
        main.listBox.SelectionMode = SelectionMode.MultiExtended
        select("cubic", "hexagonal")
        assert len(main.Crystals) == 2, len(main.Crystals)
        call(v1, "buttonSearch_Click", field(v1, "buttonSearchPhoto1"), EventArgs.Empty)
        count = set((str(r.ItemArray[9]), len(r.ItemArray[k].split())) for r in field(field(v1, "formTEMIDResults"), "dataSet").Tables[0].Rows for k in (2, 4, 6))
        assert count == set([("cubic", 3), ("hexagonal", 4)]), count

        # 検索した結晶を一覧から消した後は、別の結晶を回さない
        main.listBox.ClearSelected(); select("cubic")
        call(v1, "buttonSearch_Click", field(v1, "buttonSearchPhoto1"), EventArgs.Empty)
        grid = field(field(v1, "formTEMIDResults"), "dataGridView1")
        def turned():
            ReciPro.Dir.SetRotationMatrix(1, 0, 0, 0, 1, 0, 0, 0, 1); ReciPro.Dir.RotateInDeg(1, 2, 3, 20)
            before = list(ReciPro.Dir.GetRotationMatrix())
            call(field(v1, "formTEMIDResults"), "dataGridView1_CellDoubleClick", grid, DataGridViewCellEventArgs(0, 0))
            return max(abs(x - y) for x, y in zip(before, ReciPro.Dir.GetRotationMatrix())) > 1e-6
        assert turned()
        L.SelectByName("cubic"); L.Delete(); L.SelectByName("hexagonal")
        assert not turned()
        """);
}
