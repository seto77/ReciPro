using System.Diagnostics;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Xunit;

namespace ReciPro.Tests;

// 261231Cl 追加: 12-31 に直した不具合のうち、画面を操作せずに確かめられるものの試験。
// 画面の部品は、BacklogFixes261230CTests と同じく ReciPro.exe のマクロ (IronPython) から作って調べる (利用者の設定・マクロの一覧には保存しない)
[Collection("Macro CLI")]
public class BugFixes261231Tests
{
    [Fact]
    public void ControlsAndMacro()
    {
        var dir = Directory.CreateTempSubdirectory("recipro_macro_");
        try
        {
            var input = Path.Combine(dir.FullName, "test.mcr");
            var output = Path.Combine(dir.FullName, "result.txt");
            File.WriteAllText(input, """
                import clr
                for name in ("System.Windows.Forms", "Crystallography", "Crystallography.Controls", "Crystallography.OpenGL", "OpenTK.Mathematics"):
                    clr.AddReference(name)
                from System import Activator, Array, Object
                from System.Reflection import BindingFlags
                from System.Windows.Forms import Application
                from OpenTK.Mathematics import Color4, Vector3d
                from Crystallography import Material, Vector3DBase
                from Crystallography.Controls import AtomCoordinateTable, TrackBarAdvanced
                import Crystallography.OpenGL as GL
                main = next(w for w in Application.OpenForms if w.GetType().Name == "FormMain")
                c = ReciPro.Crystal
                flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public
                def field(o, name): return o.GetType().GetField(name, flags).GetValue(o)

                def create(name, group, cell):
                    c.BeginCreate(name); c.SetSpaceGroup(group); c.SetCellInAng(*cell); c.AddAtom("Po1", "Po", 0, 0, 0, 1, 0.5); c.Commit()
                    return main.Crystal

                # 原子間の距離の一覧: 単純立方 (a = 1 Å) の、半径 √100.5 Å の中の格子点は 4169 個 (整数の 3 つ組の数え上げ)
                table = AtomCoordinateTable()
                cubic = create("cubic", "P m -3 m", (1.0,))
                assert table.Search(cubic, cubic.Atoms[0], 100.5 ** 0.5).Count == 4169
                # 斜めの胞: 60° の菱面体の胞は、√2 倍の面心立方と同じ格子
                fcc, skew = create("fcc", "F m -3 m", (2 * 2 ** 0.5,)), create("skew", "P 1", (2.0, 2.0, 2.0, 60, 60, 60))
                n = [table.Search(x, x.Atoms[0], 30.1).Count for x in (fcc, skew)]
                assert n[0] == n[1] > 10000, n

                # 下書きを確定しても、元の結晶の原子は変わらない
                main.Crystal = fcc
                before = main.Crystal
                state = lambda x: (x.SymmetrySeriesNumber, x.Atoms.Length, x.Atoms[0].Atom.Count, x.Atoms[0].SymmetrySeriesNumber, x.Atoms[0].Multiplicity)
                old, atom = state(before), before.Atoms[0]
                c.BeginEdit(); c.SetSpaceGroup("P 1"); c.SetCellInAng(3, 4, 5, 80, 85, 95); c.Commit()
                assert main.Crystal.Atoms[0].Atom.Count == 1
                assert not Object.ReferenceEquals(main.Crystal.Atoms[0], atom) and state(before) == old, (state(before), old)

                # 対数のトラックバー (符号をまたぐ範囲の境目は 0)
                def track(lo, hi):
                    t = TrackBarAdvanced(); t.LogScrollBar = True; t.Maximum = hi; t.Minimum = lo
                    return t, field(t, "trackBar")
                # 目盛りの端は範囲の端。目盛り → 値 → 目盛り で元に戻る (範囲が 1 より狭くても)
                for lo, hi in ((0, 1000), (0, 0.5), (-100, 100), (-1, 100), (5, 6), (-0.000001, 100)):
                    t, bar = track(lo, hi)
                    for k in range(0, bar.Maximum + 1, max(1, bar.Maximum // 20)):
                        t.Value = lo if k else hi
                        bar.Value = k
                        v = t.Value
                        t.Value = hi if k == 0 else lo
                        t.Value = v
                        assert abs(bar.Value - k) <= 1, (lo, hi, k, v, bar.Value)
                    for value, k in ((lo, 0), (hi, bar.Maximum)):
                        t.Value = (lo + hi) / 2.0
                        t.Value = value
                        assert bar.Value == k, (lo, hi, value, bar.Value)
                        t.Value = (lo + hi) / 2.0
                        bar.Value = k
                        assert abs(t.Value - value) < 1e-9, (lo, hi, k, t.Value)
                t, bar = track(-100, 100)
                bar.Value = int(bar.Maximum / 2.0 + 0.5)
                assert t.Value == 0, t.Value

                # 多面体: 辺の中点を頂点に足しても、立方体の面は 6 枚
                mat = Activator.CreateInstance(clr.GetClrType(Material), Array[Object]([Color4.Blue]))
                cube = [Vector3DBase(x, y, z) for x in (-1, 1) for y in (-1, 1) for z in (-1, 1)]
                def faces(points): return sum(1 for t in field(GL.Polyhedron(Array[Vector3DBase](points), mat, GL.DrawingMode.Surfaces), "Primitives") if "Fan" in str(t))
                assert faces(cube) == 6 and faces(cube + [Vector3DBase(0, 1, 1)]) == 6, (faces(cube), faces(cube + [Vector3DBase(0, 1, 1)]))

                # 円環: どの頂点も、法線に垂直な面から断面の半径の中にある
                torus = GL.Torus(Vector3d(0, 0, 0), Vector3d(1, 2, 3), 1.0, 0.1, mat, GL.DrawingMode.Surfaces)
                far = max(abs(p.Position.X + 2 * p.Position.Y + 3 * p.Position.Z) / 14 ** 0.5 for p in field(torus, "Vertices"))
                assert 0.09 < far < 0.1001, far # 断面は 10 角形

                # 読み込んだマクロの行が選ばれる (続けて編集して保存しても、前のマクロを上書きしない)。サンプルは、どれも構文が正しい
                from System.Collections.Generic import KeyValuePair
                from System.IO import File, Path
                KV = KeyValuePair[str, str]
                f = main.FormMacro
                f.SetMacroList(Array[KV]([KV("A", "a = 1"), KV("B", "b = 1")]))
                path = Path.Combine(Path.GetDirectoryName("INPUT"), "C.mcr")
                File.WriteAllText(path, "c = 1")
                f.ReadMacroFile(path)
                box = field(f, "listBoxMacro")
                assert (box.SelectedIndex, box.Items.Count) == (2, 3), (box.SelectedIndex, box.Items.Count)
                for sample in ReciPro.SampleMacros:
                    compile(sample.Item2, "sample", "exec")

                # 動的圧縮: 時刻が 1 種類のファイルも読め、縦線 2 本が入る。読めるデータの無いファイルは、前のグラフを消す
                from System.Windows.Forms import DataFormats, DataObject, DragDropEffects, DragEventArgs
                ReciPro.DifSim.Open()
                d = main.FormDiffractionSimulator.FormDiffractionSimulatorDynamicCompression
                graph, drop = field(d, "graphControl"), d.GetType().GetMethod("FormDiffractionSimulatorDynamicCompression_DragDrop", flags)
                def load(text):
                    path = Path.Combine(Path.GetDirectoryName("INPUT"), "pressure.txt")
                    File.WriteAllText(path, text)
                    drop.Invoke(d, Array[Object]([d, DragEventArgs(DataObject(DataFormats.FileDrop, Array[str]([path])), 0, 0, 0, DragDropEffects.Copy, DragDropEffects.Copy)]))
                load("\n".join("%d\t0\t%d" % (x, x) for x in range(11)))
                assert graph.Profile.Pt.Count == 11 and graph.VerticalLines.Length == 2, graph.VerticalLines
                load("")
                assert graph.Profile is None

                # 像のグリッド: 折返しで空いたセルに、前の像が残らない
                from Crystallography import PseudoBitmap
                sim = main.FormImageSimulator
                show = sim.GetType().GetMethod("SetPseudoBitamap", flags)
                for n in (8, 7, 9, 7):
                    images = Array.CreateInstance(PseudoBitmap, 3, 3)
                    for i in range(n): images.SetValue(PseudoBitmap(Array[float]([float(k) for k in range(16)]), 4), i // 3, i % 3)
                    show.Invoke(sim, Array[Object]([images]))
                    filled = sum(1 for box in field(sim, "pictureBoxes") if box.PseudoBitmap.Width > 0)
                    assert filled == n, (n, filled)

                # 粉末の表示 (ビーム相互作用): 対称心の無い結晶でも h と −h は 1 本。多重度と強度はマクロ GetPowderPeaks (ラウエ群でまとめる) と同じ
                c.BeginCreate("GaAs"); c.SetSpaceGroup("F -4 3 m"); c.SetCellInAng(5.6533); c.AddAtom("Ga", "Ga", 0, 0, 0, 1, 0.6); c.AddAtom("As", "As", 0.25, 0.25, 0.25, 1, 0.6); c.Commit()
                beam = main.crystalControl.FormBeamInteraction
                wave = field(beam, "waveLengthControl")
                from Crystallography import WaveSource
                wave.WaveSource = WaveSource.Xray; wave.Energy = 11.0
                field(beam, "checkBoxBragBrentano").Checked = True
                beam.GetType().GetMethod("SetSortedPlanes", flags).Invoke(beam, None)
                rows = dict(((int(r[0]), int(r[1]), int(r[2])), (r["Multi"], r["RelInt"])) for r in field(beam, "dataSet").Tables["DataTableScatteringFactor"].Rows if r["TwoTheta"] < 119.9)
                peaks = dict(((int(p[1]), int(p[2]), int(p[3])), (int(p[4]), p[8])) for p in ReciPro.Crystal.GetPowderPeaks("xray", wave.WaveLength * 10, 119.9))
                top = [max(v[1] for v in x.values()) for x in (rows, peaks)]
                assert len(rows) > 10 and all(k in peaks and rows[k][0] == peaks[k][0] and abs(rows[k][1] / top[0] - peaks[k][1] / top[1]) < 1e-6 for k in rows), (rows, peaks)

                # 回折シミュレータを開いている間 (複数選択) も、番号・追加・複製で選んだ結晶に切り替わる
                crystals = main.listBox
                for i in (2, 5, 0):
                    ReciPro.CrystalList.SelectedIndex = i
                    assert [n for n in crystals.SelectedIndices] == [i] and main.Crystal.Name == crystals.Items[i].Name, (i, main.Crystal.Name)
                create("added", "P m -3 m", (4.0,))
                main.AddCrystal()
                assert (crystals.SelectedIndex, main.Crystal.Name) == (crystals.Items.Count - 1, "added"), (crystals.SelectedIndex, main.Crystal.Name)
                main.DuplicateCrystal()
                assert (crystals.SelectedIndex, main.Crystal.Name) == (crystals.Items.Count - 1, "added #1"), (crystals.SelectedIndex, main.Crystal.Name)

                # ステップ実行の待ちの間に、一覧で行の少ない別のマクロを選んでも、走っているマクロは最後まで進む
                from System import EventArgs
                from System.Windows.Forms import Timer
                f.SetMacroList(Array[KV]([KV("long", "s1 = 1\ns2 = 2\ns3 = 3\ns4 = 4"), KV("short", "s0 = 1")]))
                f.SelectMacro("long")
                timer = Timer(); timer.Interval = 100
                step = f.GetType().GetMethod("buttonNextStep_Click", flags)
                def tick(sender, e):
                    f.SelectMacro("short")
                    step.Invoke(f, Array[Object]([f, EventArgs.Empty]))
                timer.Tick += tick
                timer.Start()
                f.RunMacro(True)
                timer.Stop()
                assert box.SelectedIndex == 1 and (s1, s2, s3, s4) == (1, 2, 3, 4), box.SelectedIndex
                f.RunMacro(False) # ステップ実行を解く

                # フォルダの部分だけを返す
                assert ReciPro.File.GetDirectoryPath("C:\\Windows\\a.txt") == "C:\\Windows\\"
                """.Replace("INPUT", input.Replace("\\", "/")));
            var start = new ProcessStartInfo(McpServerProcess.ExePath)
            {
                UseShellExecute = false, WindowStyle = ProcessWindowStyle.Hidden,
                ArgumentList = { "/m", input, "/o", output, "/x" },
                Environment = { ["RECIPRO_MACRO_TEST_NO_SAVE"] = "1", ["CRYSTALLOGRAPHY_DISABLE_OPENGL"] = "1" }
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

    /// <summary>AI 連携: "." で終わる化学式は、化学式でない名前として扱う (以前は内部エラー)。粉末回折の範囲が空のときは、d の上限を指す</summary>
    [Fact]
    public void McpArguments()
    {
        using var s = new McpServerProcess();
        s.Initialize();
        s.CallOk("resolve_crystal", new JsonObject { ["query"] = "NaCl." });
        var error = s.Call("powder_pattern", new JsonObject { ["crystal_id"] = s.ResolveId("silicon"), ["d_min_angstrom"] = 5, ["d_max_angstrom"] = 2 })["structuredContent"]!["error"]!;
        Assert.Equal(("INVALID_ARGUMENT", "/d_max_angstrom"), ((string)error["code"], (string)error["field"]));
    }

    /// <summary>配布の台本と ReciPro.csproj に手で書いてある言語の一覧は、アプリの対応言語 (英語以外) と同じ (言語を足したときの書き漏れを見つける)</summary>
    [Fact]
    public void CultureListsInReleaseScripts()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (!Directory.Exists(Path.Combine(root.FullName, ".github", "workflows"))) root = root.Parent;
        var expected = string.Join(",", Crystallography.SupportedCultures.All.Select(c => c.Name).Where(n => n != "en").Order());
        var lists = Directory.GetFiles(Path.Combine(root.FullName, ".github", "workflows"), "*.yml").Append(Path.Combine(root.FullName, "ReciPro", "ReciPro.csproj"))
            .SelectMany(f => File.ReadLines(f).Select((line, i) => (Where: $"{Path.GetFileName(f)}:{i + 1}", Line: line.Replace("%3B", ";"))))
            .Where(l => !l.Line.TrimStart().StartsWith('#'))
            .Select(l => (l.Where, Names: Regex.Matches(l.Line, @"(?<=[;'""=])[a-z]{2}(-[A-Z][a-z]+)?(?=[;'""\s])").Select(m => m.Value).Where(n => n != "en").Order().ToList()))
            .Where(l => l.Names.Count >= 3).ToList(); // 言語の符号が 3 つ以上並ぶ行
        Assert.NotEmpty(lists);
        Assert.All(lists, l => Assert.Equal((l.Where, expected), (l.Where, string.Join(",", l.Names))));
    }
}
