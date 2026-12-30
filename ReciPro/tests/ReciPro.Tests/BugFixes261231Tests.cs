using System.Diagnostics;
using System.Text.Json.Nodes;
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
}
