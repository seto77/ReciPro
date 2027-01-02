using System.Diagnostics;
using Xunit;

namespace ReciPro.Tests;

// 261231Cl 追加: 作者の判断で直したものの試験 (EBSD の選んだセルの印、動的圧縮の 2019 model)
[Collection("Macro CLI")]
public class AuthorDecisions261231Tests
{
    /// <summary>EBSD: 選んだ検出器のセルの印は、描き直しても残り、コピーする画像には入らず、枠の外のダブルクリックで消える。
    /// 動的圧縮: 2019 model の回転軸・傾きの広がり・吸収</summary>
    [Fact]
    public void EbsdCellAndDynamicCompression()
    {
        var dir = Directory.CreateTempSubdirectory("recipro_macro_");
        try
        {
            var input = Path.Combine(dir.FullName, "test.mcr");
            var output = Path.Combine(dir.FullName, "result.txt");
            File.WriteAllText(input, """
                import clr
                for name in ("System.Windows.Forms", "System.Drawing", "Crystallography", "Crystallography.Controls"):
                    clr.AddReference(name)
                from System import Array, EventArgs, Math, Object
                from System.Drawing import Bitmap, Graphics
                from System.Reflection import BindingFlags
                from System.Windows.Forms import Application, MouseButtons, MouseEventArgs
                from Crystallography import Matrix3D, PointD, Profile
                main = next(w for w in Application.OpenForms if w.GetType().Name == "FormMain")
                flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public
                def field(o, name): return o.GetType().GetField(name, flags).GetValue(o)
                def prop(o, name): return o.GetType().GetProperty(name, flags).GetValue(o)
                def call(o, name, *args): return o.GetType().GetMethod(name, flags).Invoke(o, Array[Object](args))

                # ---- EBSD: 選んだ検出器のセルの印
                ebsd = main.FormEBSD
                ebsd.Visible = True
                box = field(ebsd, "graphicsBox")
                for name in ("checkBoxShowOverlays", "checkBoxDrawDetectorOutline", "checkBoxShowMesh"): field(ebsd, name).Checked = True
                field(ebsd, "checkBoxShowDyanmicalEBSD").Checked = False
                from System.Drawing import Size # 261231Cl 追加
                field(ebsd, "sizeControl").Value = Size(294, 279) # 261231Cl 追加: 画面の広さによらず、CI の小さな画面での大きさにそろえる
                def at(cx, cy):
                    # 検出器の幅・高さを 1、中心を 0 とした座標 → 画面の画素
                    o, u = call(ebsd, "convertScreenToDetector", PointD(0, 0)), call(ebsd, "convertScreenToDetector", PointD(100, 100))
                    center = prop(ebsd, "DetectorCenterView")
                    x, y = center.X + cx * 2 * ebsd.DetHalfWidth, center.Y + cy * 2 * ebsd.DetHalfHeight
                    return int(round((x - o.X) / (u.X - o.X) * 100)), int(round((y - o.Y) / (u.Y - o.Y) * 100))
                def double(p): call(ebsd, "graphicsBox_MouseDown", box, MouseEventArgs(MouseButtons.Left, 2, p[0], p[1], 0))
                def pixels(b): return [b.GetPixel(*p).ToArgb() for p in points]
                def screen():
                    b = box.RenderedImage
                    try: return pixels(b)
                    finally: b.Dispose()
                def copied():
                    # 保存・コピーと同じ経路
                    b = Bitmap(box.ClientSize.Width, box.ClientSize.Height); g = Graphics.FromImage(b)
                    try:
                        call(ebsd, "RenderViewTo", g, box.ClientSize, prop(ebsd, "ViewCenter"), ebsd.Resolution, False)
                        return pixels(b)
                    finally: g.Dispose(); b.Dispose()
                def marked(a, b): return [k for k in range(25) if a[k] != b[k]]
                for flip in (False, True):
                    ebsd.FlipDetectorLeftRight = flip
                    ebsd.Draw()
                    # 261231Cl 追加: 検出器の全体と、枠の外の点が見える倍率にする (小さな画面では、はみ出していた)
                    call(ebsd, "SetView", prop(ebsd, "DetectorCenterView"), 2.5 * max(ebsd.DetHalfWidth / box.ClientSize.Width, ebsd.DetHalfHeight / box.ClientSize.Height), True)
                    points = [at((i + 0.37) / 5.0 - 0.5, (j + 0.41) / 5.0 - 0.5) for j in range(5) for i in range(5)] # 5 x 5 のセルの中の、線に重ならない点
                    assert all(0 <= x < box.ClientSize.Width and 0 <= y < box.ClientSize.Height for x, y in points), (points, box.ClientSize)
                    outside = at(0.55, 0)
                    plain, plainCopy = screen(), copied()
                    for k in (7, 18):
                        double(points[k])
                        assert marked(screen(), plain) == [k], (flip, k, marked(screen(), plain))
                        cell = field(ebsd, "selectedCell")
                        assert (cell.Item1, cell.Item2) == (k % 5 if flip else 4 - k % 5, k // 5), (flip, k, cell) # セルの番号は検出器の座標
                        ebsd.Draw() # 描き直しても消えない
                        assert marked(screen(), plain) == [k], (flip, k, "redraw")
                        assert marked(copied(), plainCopy) == [], (flip, k, "copy")
                    # 分割線・外枠を隠しても、印は残る
                    for name in ("checkBoxShowMesh", "checkBoxDrawDetectorOutline"):
                        field(ebsd, name).Checked = False
                        ebsd.Draw()
                        assert marked(screen(), plain) == [18], (flip, name, marked(screen(), plain))
                    for name in ("checkBoxShowMesh", "checkBoxDrawDetectorOutline"): field(ebsd, name).Checked = True
                    # 左右反転を切り替えると、同じ検出器のセルに付いてくる
                    ebsd.FlipDetectorLeftRight = not flip
                    ebsd.Draw()
                    mirrored = screen()
                    ebsd.FlipDetectorLeftRight = flip
                    ebsd.Draw()
                    double(outside)
                    assert field(ebsd, "selectedCell") is None and marked(screen(), plain) == []
                    ebsd.FlipDetectorLeftRight = not flip
                    ebsd.Draw()
                    assert marked(mirrored, screen()) == [16], marked(mirrored, screen())
                ebsd.Visible = False

                # ---- 動的圧縮の 2019 model。圧力 0 (ひずみ無し) の層 1 つで、回転と吸収だけを見る
                c = ReciPro.Crystal
                c.BeginCreate("Al"); c.SetSpaceGroup("F m -3 m"); c.SetCellInAng(4.05); c.AddAtom("Al1", "Al", 0, 0, 0, 1, 0.5); c.Commit()
                d = ReciPro.DifSim; d.Open(); d.Source_Electron(); d.Energy = 200
                sim = main.FormDiffractionSimulator
                sim.CameraLength2 = 500; sim.ExcitationError = 0.2; d.TauInDeg = d.PhiInDeg = 0
                geo = sim.FormDiffractionSimulatorGeometry
                geo.DetectorWidth = geo.DetectorHeight = 96; geo.DetectorPixelSize = 0.5; geo.FootX = geo.FootY = 48
                form = sim.FormDiffractionSimulatorDynamicCompression
                form.Visible = True
                def setv(**kw):
                    for k in kw: field(form, "numericBox" + k).Value = kw[k]
                field(form, "checkBoxSkipDrawing").Checked = field(form, "radioButton2019Model").Checked = True
                field(form, "checkBoxOmegaStep").Checked = field(form, "checkBoxSaveSimulatedPattern").Checked = False
                graph = field(form, "graphControl")
                def run(front, back, rot, layers=1):
                    graph.Profile = Profile([PointD(5 + 10 * i, 0) for i in range(layers + 1) for _ in range(4)]) # 4 点ずつ平均される
                    graph.VerticalLines = Array[PointD]([PointD(front, 0), PointD(back, 0)])
                    main.Crystal.RotationMatrix = rot
                    call(form, "buttonSimulate_Click", None, EventArgs.Empty)
                    t = field(form, "toolStripStatusLabel1").Text
                    assert "Completed" in t, t
                    return list(field(geo, "pseudBitmap").SrcValuesGray)
                def diff(a, b): return max(abs(x - y) for x, y in zip(a, b)) / max(b)
                def rotation(v, t):
                    # 軸 v のまわりに t ラジアン (ロドリゲスの式)
                    n = sum(q * q for q in v) ** 0.5
                    x, y, z = [q / n for q in v]
                    co, si = Math.Cos(t), Math.Sin(t)
                    m = Matrix3D(); k = 1 - co
                    m.E11, m.E12, m.E13 = k * x * x + co, k * x * y - z * si, k * x * z + y * si
                    m.E21, m.E22, m.E23 = k * x * y + z * si, k * y * y + co, k * y * z - x * si
                    m.E31, m.E32, m.E33 = k * x * z - y * si, k * y * z + x * si, k * z * z + co
                    return m
                def product(a, b):
                    m = Matrix3D()
                    for i in "123":
                        for j in "123":
                            setattr(m, "E" + i + j, sum(getattr(a, "E" + i + k) * getattr(b, "E" + k + j) for k in "123"))
                    return m
                base = rotation((0.2, 0.5, 0.8), 0.4)
                setv(MassAbsorption=0, CompressedOmega=10, CompressedOmegaSigma=0, ReleasedOmega=0, ReleasedOmegaSigma=0, CompressedThetaA=0, CompressedThetaB=0, ReleasedThetaA=0, ReleasedThetaB=0,
                     Up=10, Ur=10, DivisionOfRotationAxis=9, DivisionOfRotationAngle=4, ShockedPlaneH=1, ShockedPlaneK=0, ShockedPlaneL=0)
                # 広がりが 0 なら、スリップ面と圧縮面の外積のまわりに ω だけ回した結晶と同じ像
                for hkl, axis in (((1, 1, 1), (0, 1, -1)), ((-1, 1, 3), (0, -3, 1))):
                    setv(SlipPlaneH=hkl[0], SlipPlaneK=hkl[1], SlipPlaneL=hkl[2])
                    e = diff(run(0, 100, base), run(100, 200, product(base, rotation(axis, 10 * Math.PI / 180))))
                    assert e < 1e-6, (hkl, e)
                # 回転軸がちょうど入射の向き (±z) のとき。圧縮面は入射に平行で有効な厚さが ∞ だが、吸収が無ければ計算できる
                unit = rotation((0, 0, 1), 0)
                for k in (1, -1):
                    setv(SlipPlaneH=1, SlipPlaneK=k, SlipPlaneL=0)
                    e = diff(run(0, 100, unit), run(100, 200, rotation((0, 0, -k), 10 * Math.PI / 180)))
                    assert e < 1e-6, (k, e)
                # 解放域の傾きの広がりは、圧縮域の a と解放域の a の和 (経過時間は掛からない)
                setv(SlipPlaneH=1, SlipPlaneK=1, SlipPlaneL=1, Up=2)
                def released(compressed, release):
                    setv(CompressedThetaA=compressed, ReleasedThetaA=release)
                    return run(0, 6, base)
                sharp, wide = released(0, 0), released(0, 4)
                assert diff(sharp, wide) > 0.1, diff(sharp, wide)
                assert diff(released(4, 0), wide) < 1e-6
                # 圧縮面の法線がどちらを向いても、吸収は同じ
                setv(CompressedThetaA=0, ReleasedThetaA=0, ShockedPlaneH=0)
                def absorbed(l, mu):
                    setv(ShockedPlaneL=l, MassAbsorption=mu)
                    return run(100, 200, base)
                up, down, free = absorbed(1, 100), absorbed(-1, 100), absorbed(1, 0)
                assert diff(up, down) < 1e-6 and max(down) < 0.9 * max(free), (max(up), max(down), max(free))
                # 270102Cl 追加: 回折の画面の拡大率・表示の設定では、像は変わらない
                resolution, spots = sim.Resolution, field(sim, "toolStripButtonDiffractionSpots")
                sim.Resolution = resolution / 20
                assert diff(run(100, 200, base), free) < 1e-9
                sim.Resolution = resolution; spots.Checked = False
                assert diff(run(100, 200, base), free) < 1e-9
                spots.Checked = True
                # 270102Cl 追加: 計算の途中は、条件の欄とほかの画面を使えない。検出器の中心を動かしても、始めたときの位置で計算する
                from System import Action
                setv(ShockedPlaneH=1, ShockedPlaneK=0, ShockedPlaneL=0, MassAbsorption=0, CompressedOmega=10, Up=10)
                geo.Visible = True
                parts = [field(form, "numericBoxMassAbsorption"), field(form, "numericBoxUp"), graph, main, sim, geo]
                def during(action, work):
                    # work の計算の 1 層目の後 (最初の DoEvents) に、action を 1 回呼ぶ
                    ran = []
                    def once(): ran.append(field(form, "buttonSimulate").Enabled); action()
                    form.BeginInvoke(Action(once)); result = work()
                    assert ran == [False], ran
                    return result
                seen, done = [], []
                def move():
                    seen.append([x.Enabled for x in parts]); done.append(field(form, "toolStripProgressBar").Value); geo.FootX = 60
                moved = during(move, lambda: run(0, 200, base, 3)); geo.FootX = 48
                assert len(seen) > 0 and not any(any(x) for x in seen), seen
                assert done[0] < 3, done # 最後の層より前に動かした
                assert diff(moved, run(0, 200, base, 3)) < 1e-9
                assert all(x.Enabled for x in parts)
                # 270102Cl 追加: 途中で結晶が替わったら、止めて知らせる
                al = main.Crystal
                c.BeginCreate("Cu"); c.SetSpaceGroup("F m -3 m"); c.SetCellInAng(3.61); c.AddAtom("Cu1", "Cu", 0, 0, 0, 1, 0.5); c.Commit()
                other = main.Crystal; other.RotationMatrix = rotation((1, 2, 3), 0.5); turned = other.RotationMatrix.E12; main.crystalControl.Crystal = al
                def message():
                    try: run(0, 200, base, 3)
                    except AssertionError as e: return str(e)
                def swap(): main.crystalControl.Crystal = other
                text = during(swap, message)
                assert text and "replaced" in text and main.Crystal.Name.strip() == "Al" and all(x.Enabled for x in parts), (text, main.Crystal.Name)
                assert other.RotationMatrix.E12 == turned and abs(main.Crystal.RotationMatrix.E12 - base.E12) < 1e-12, (other.RotationMatrix.E12, main.Crystal.RotationMatrix.E12) # 替わった先の結晶の方位は、そのまま
                start = main.SelectedCrystalIndex; assert start >= 0
                def pick(): main.SelectedCrystalIndex = (start + 1) % main.CrystalCount
                text = during(pick, message); assert text and "replaced" in text and main.SelectedCrystalIndex == start and main.Crystal.Name.strip() == "Al", (text, main.SelectedCrystalIndex, main.Crystal.Name) # 一覧の選択も戻る
                # 270102Cl 追加: 途中で線源が変わったときも
                def slower(): d.Energy = 100
                text = during(slower, message); assert text and "radiation" in text, text
                d.Energy = 200
                # 270102Cl 追加: 揺動で検出器へ入ってくる反射も入る (回す前の位置では検出器の外)
                geo.DetectorWidth = 20; geo.FootX = 10; geo.DetectorHeight = 40; geo.FootY = 20
                # 検出器の端から 2.7 画素外の斑点 (±2 0 0) は、左右のどちらにも入らない
                geo.DetectorWidth = 21; sim.CameraLength2 = 513; sim.ExcitationError = 0.5; a = run(100, 200, unit); geo.DetectorWidth = 20; sim.CameraLength2 = 500; sim.ExcitationError = 0.2
                e = max(abs(a[y * 21 + x] - a[y * 21 + 20 - x]) for y in range(40) for x in range(10)) / max(a); assert e < 1e-6, e
                setv(CompressedOmega=90, SlipPlaneH=1, SlipPlaneK=1, SlipPlaneL=0)
                a, b = run(0, 100, unit), run(100, 200, rotation((0, 0, -1), Math.PI / 2))
                assert max(b) > 0 and diff(a, b) < 1e-6, (max(a), max(b))
                geo.DetectorWidth = geo.DetectorHeight = 96; geo.FootX = geo.FootY = 48; setv(CompressedOmega=10, SlipPlaneL=1)
                # 270102Cl 追加: X 線の異常分散の設定に従う。後ろ側の検出器にも回折する
                d.Source_Xray(); d.Wavelength = 0.15; sim.CameraLength2 = 20; sim.ExcitationError = 0.5
                box = field(sim, "checkBoxAnomalousDispersion")
                box.Checked = True; a = run(100, 200, base); box.Checked = False; b = run(100, 200, base); box.Checked = True
                assert max(b) > 0 and diff(a, b) > 1e-6, (max(a), max(b))
                d.TauInDeg = 180; assert max(run(100, 200, base)) > 0; d.TauInDeg = 0
                """);
            var start = new ProcessStartInfo(McpServerProcess.ExePath)
            {
                UseShellExecute = false, WindowStyle = ProcessWindowStyle.Hidden,
                ArgumentList = { "/m", input, "/o", output, "/x" },
                // 動的圧縮は一時フォルダの決まった名前のファイルに書くので、ほかの ReciPro とぶつからないよう分ける
                Environment = { ["RECIPRO_MACRO_TEST_NO_SAVE"] = "1", ["CRYSTALLOGRAPHY_DISABLE_OPENGL"] = "1", ["TMP"] = dir.FullName, ["TEMP"] = dir.FullName }
            };
            using var p = Process.Start(start);
            if (!p.WaitForExit(300000))
            {
                p.Kill();
                p.WaitForExit();
                throw new TimeoutException("Macro took longer than 300 seconds.");
            }
            var text = File.Exists(output) ? File.ReadAllText(output) : "No macro output";
            Assert.True(p.ExitCode == 0 && File.Exists(output) && string.IsNullOrWhiteSpace(text), text);
        }
        finally { dir.Delete(true); }
    }
}
