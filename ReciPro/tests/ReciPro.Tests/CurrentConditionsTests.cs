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
        win = main.FormDiffractionSimulator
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
        geo.ShowDetectorArea = False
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
        button.Checked = True; assert table.Beams.Length > 0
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
                has(png(folder + "all.png"), f[5:-5], "images: ", *common)
            if w is ReciPro.HRTEM: has(tif(folder + tifs[0])[0], "thickness 10 nm"); has(tif(folder + tifs[1])[0], "thickness 20 nm"); w.SingleImageMode()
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
