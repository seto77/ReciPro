using System.Diagnostics;
using System.Text.RegularExpressions;
using Xunit;

namespace ReciPro.Tests;

// 261231Cl 追加: キー操作の共通の仕組み (Crystallography.Controls の ShortcutRouter と ReciPro の Shortcuts)
[Collection("Macro CLI")]
public class ShortcutTests
{
    /// <summary>本物の画面の部品にキーを渡して (ProcessCmdKey)、回転のキーがすべてのウィンドウから 1 回だけ働き、マクロのエディタとモーダルのダイアログでは働かないことを見る。
    /// 続けて、キーの一覧をマニュアルの 21 章 (11 言語) とメニューのキーに照らす</summary>
    [Fact]
    public void KeysReachEveryWindowAndMatchTheManual()
    {
        var dir = Directory.CreateTempSubdirectory("recipro_macro_");
        try
        {
            var (input, output, list) = (Path.Combine(dir.FullName, "test.mcr"), Path.Combine(dir.FullName, "result.txt"), Path.Combine(dir.FullName, "list.txt"));
            File.WriteAllText(input, """
                import clr
                for name in ("System.Windows.Forms", "Crystallography", "Crystallography.Controls"):
                    clr.AddReference(name)
                from System import Array, Boolean, Environment, Func, IntPtr, Object
                from System.IO import File
                from System.Reflection import BindingFlags
                from System.Windows.Forms import Application, Button, Control, DataGridView, Keys, Message, TextBox
                from Crystallography import Matrix3D
                from Crystallography.Controls import FormBase, NumericBox, ShortcutCommand, ShortcutRouter
                main = next(w for w in Application.OpenForms if w.GetType().Name == "FormMain")
                flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static
                shortcuts = main.GetType().Assembly.GetType("ReciPro.Shortcuts")
                pressed = set()
                shortcuts.GetField("IsKeyDown", flags).SetValue(None, Func[Keys, Boolean](lambda k: k in pressed))

                process = clr.GetClrType(Control).GetMethod("ProcessCmdKey", flags)
                def send(control, key, repeat=False):
                    # キーのメッセージの前処理 (Control.PreProcessMessage) が最初に呼ぶ入口。部品から親へ、ウィンドウまで上がる
                    return process.Invoke(control, Array[Object]([Message.Create(control.Handle, 0x100, IntPtr(int(key & Keys.KeyCode)), IntPtr(1 | (1 << 30 if repeat else 0))), key]))
                def tree(c):
                    for k in c.Controls:
                        yield k
                        for g in tree(k): yield g
                def elements(): return [getattr(main.Crystal.RotationMatrix, "E%d%d" % (i, j)) for i in (1, 2, 3) for j in (1, 2, 3)]
                def same(a, b): return max(abs(x - y) for x, y in zip(a, b)) < 1e-9
                start = Matrix3D.Rot(0.3, 0.4, 0.5)
                button = lambda name: main.GetType().GetField(name, flags).GetValue(main)
                def after(action): main.SetRotation(start); action(); return elements()
                right, diagonal, unmoved = after(lambda: button("buttonRight").PerformClick()), after(lambda: button("buttonTopLeft").PerformClick()), after(lambda: None)
                assert not same(right, unmoved) and not same(diagonal, unmoved) and not same(right, diagonal)

                # 一覧のキーは取り合いにならない。取り合いは見つけられる
                commands = ShortcutRouter.Commands
                assert list(ShortcutRouter.FindConflicts(commands)) == [], list(ShortcutRouter.FindConflicts(commands))
                twice = ShortcutCommand(); twice.Id = "twice"; twice.Keys = Array[Keys]([Keys.Control | Keys.C])
                assert len(list(ShortcutRouter.FindConflicts(Array[ShortcutCommand](list(commands) + [twice])))) == 1

                # 結晶の回転: どのウィンドウの、どの部品から来ても 1 回だけ回る (部品から親へ上がる経路だけなので、ウィンドウは表示しない)
                CS = Keys.Control | Keys.Shift
                names = ("FormStructureViewer", "FormStereonet", "FormDiffractionSimulator", "FormSpotIDv1", "FormSpotIDv2", "FormImageSimulator", "FormEBSD", "FormRotation", "FormTrajectory", "FormCrystalDatabase")
                for w in [main] + [getattr(main, n) for n in names]:
                    boxes = [c for c in tree(w) if isinstance(c, TextBox)][:1]
                    for c in [w] + boxes:
                        for keys, expected in (([Keys.Right], right), ([Keys.Left, Keys.Up], diagonal), ([], unmoved)):
                            for repeat in (False, True):
                                pressed.clear(); pressed.update(keys)
                                used = []; result = after(lambda: used.append(send(c, CS | (keys + [Keys.Right])[0], repeat)))
                                assert used == [True] and same(result, expected), (w.Name, c.Name, keys, repeat, used)
                        pressed.clear(); pressed.add(Keys.Right)
                        assert same(after(lambda: send(c, CS | Keys.Alt | Keys.Right)), unmoved), (w.Name, "Alt") # 修飾キーは完全に一致したときだけ
                    assert len(boxes) == 1, w.Name

                # マクロのエディタでは、単語ごとの選択のままにする。モーダルのダイアログからは、後ろの結晶を回さない
                pressed.clear(); pressed.add(Keys.Right)
                macro = main.FormMacro
                used = []; result = after(lambda: used.append(send(macro, CS | Keys.Right)))
                assert same(result, unmoved) and used == [False], used
                class Window(FormBase): pass
                dialog = Window(); box = TextBox(); dialog.Controls.Add(box); seen = []
                def shown(s, e):
                    try: seen.append((dialog.Modal, send(box, CS | Keys.Right), same(elements(), unmoved)))
                    finally: dialog.Close()
                dialog.Shown += shown
                main.SetRotation(start); dialog.ShowDialog()
                assert seen == [(True, False, True)], seen

                find = lambda f, k: getattr(ShortcutRouter.Find(getattr(main, f).GetType(), k), "Id", None)
                # 押し続けたときの繰り返しは Repeat の操作だけ。使えないとき (false) と、ほかの仕組みが受けるキーは、部品へ渡る
                calls = []
                def command(id, key, repeat, result, passive=False):
                    c = ShortcutCommand(); c.Id = id; c.Keys = Array[Keys]([key]); c.Repeat = repeat
                    if not passive: c.Execute = Func[FormBase, Keys, Boolean](lambda f, k: (calls.append((id, f is dialog2, k == key)), result)[1])
                    return c
                dialog2 = Window(); box2 = TextBox(); dialog2.Controls.Add(box2); dialog2.Show()
                try:
                    ShortcutRouter.Commands = Array[ShortcutCommand]([command("once", Keys.F5, False, True), command("again", Keys.F6, True, True), command("no", Keys.F7, True, False), command("other", Keys.F8, True, True, True)])
                    got = [(send(box2, k), send(box2, k, True)) for k in (Keys.F5, Keys.F6, Keys.F7, Keys.F8)]
                    assert got == [(True, True), (True, True), (False, False), (False, False)], got
                    assert calls == [("once", True, True)] + [("again", True, True)] * 2 + [("no", True, True)] * 2, calls
                    # 表のセルの編集中は、表が先にキーを使う (Esc で取り消し、矢印でカーソル移動)
                    grid = DataGridView(); dialog2.Controls.Add(grid); grid.Columns.Add("a", "a"); grid.Rows.Add("1"); grid.CurrentCell = grid.Rows[0].Cells[0]
                    assert grid.BeginEdit(True) and not send(grid.EditingControl, Keys.F6) and len(calls) == 5, calls
                    grid.EndEdit()
                    assert send(grid, Keys.F6) and len(calls) == 6, calls
                    ShortcutRouter.Commands = Array[ShortcutCommand]([])
                    assert not send(box2, Keys.F5)

                    # F5・Shift+F5: 5 つの画面の開始・停止のボタンを 1 回だけ押す。計算はさせずに、ボタンを数えるだけのものに差し替えて見る
                    ShortcutRouter.Commands = commands
                    clicks = []
                    def counter(name):
                        b = Button(); b.Name = name; b.Click += lambda s, e: clicks.append(name); dialog2.Controls.Add(b)
                        return b
                    start_, stop_ = counter("start"), counter("stop")
                    for form, first, last in (("FormImageSimulator", "buttonSimulate", "buttonStop"), ("FormSpotIDv1", "buttonSearchAll", None), ("FormSpotIDv2", "buttonIdentifySpots", "buttonStop"),
                                              ("FormEBSD", "buttonCreateMasterPattern", "buttonStop"), ("FormTrajectory", "buttonSimulate", None)):
                        w = getattr(main, form)
                        fields = [(w.GetType().GetField(n, flags), b) for n, b in ((first, start_), (last, stop_)) if n]
                        old = [f.GetValue(w) for f, b in fields]
                        try:
                            for f, b in fields: f.SetValue(w, b)
                            for enabled, visible, expected in ((True, True, ["start"] + ["stop"] * (last is not None)), (False, True, []), (True, False, [])):
                                for b in (start_, stop_): b.Enabled = enabled; b.Visible = visible
                                del clicks[:]
                                used = [send(w, k, repeat) for k in (Keys.F5, Keys.Shift | Keys.F5) for repeat in (False, True)]
                                assert clicks == expected and used == [True, True] + [last is not None] * 2, (form, enabled, visible, clicks, used)
                        finally:
                            for (f, b), o in zip(fields, old): f.SetValue(w, o)
                    assert find("FormStereonet", Keys.F5) is None and find("FormMacro", Keys.F5) is None
                    # 書きかけの数値は、計算の前に確定する
                    number = NumericBox(); dialog2.Controls.Add(number); number.Value = 1
                    text = next(c for c in tree(number) if isinstance(c, TextBox)); text.Select(); text.Text = "25"
                    for b in (start_, stop_): b.Enabled = b.Visible = True
                    assert number.Value == 1
                    values = []; start_.Click += lambda s, e: values.append(number.Value)
                    shortcuts.GetMethod("click", flags).Invoke(None, Array[Object]([start_]))
                    assert values == [25], values
                finally: ShortcutRouter.Commands = commands; dialog2.Close()

                # 入力欄の Ctrl+C は、像のコピーに取られない。Spot ID v2 の Ctrl+矢印はスポットの移動
                hrtem = main.FormImageSimulator
                assert not send(next(c for c in tree(hrtem) if isinstance(c, TextBox)), Keys.Control | Keys.C)
                assert find("FormSpotIDv2", Keys.Control | Keys.Up) == "spotid2.spot.move" and find("FormEBSD", Keys.Control | Keys.Up) is None
                assert find("FormStructureViewer", CS | Keys.C) == "structure.image.copy" and find("FormStereonet", CS | Keys.C) is None

                File.WriteAllLines(Environment.GetEnvironmentVariable("SHORTCUT_LIST"), Array[str](["%s|%d" % (c.Id, int(c.Keys[0])) for c in commands]))
                """);
            var start = new ProcessStartInfo(McpServerProcess.ExePath)
            {
                UseShellExecute = false, WindowStyle = ProcessWindowStyle.Hidden, ArgumentList = { "/m", input, "/o", output, "/x" },
                Environment = { ["RECIPRO_MACRO_TEST_NO_SAVE"] = "1", ["CRYSTALLOGRAPHY_DISABLE_OPENGL"] = "1", ["SHORTCUT_LIST"] = list }
            };
            using var p = Process.Start(start);
            if (!p.WaitForExit(180000))
            {
                p.Kill();
                p.WaitForExit();
                throw new TimeoutException("Macro took longer than 180 seconds.");
            }
            var text = File.Exists(output) ? File.ReadAllText(output) : "No macro output";
            Assert.True(p.ExitCode == 0 && File.Exists(output) && string.IsNullOrWhiteSpace(text), text);

            // マニュアルの 21 章: 一覧のキーが、11 言語とも同じ表記で載っている
            var root = AppContext.BaseDirectory;
            while (!Directory.Exists(Path.Combine(root, "docs", "src"))) root = Path.GetDirectoryName(root);
            var pages = Directory.GetFiles(Path.Combine(root, "docs", "src"), "21-shortcuts.md", SearchOption.AllDirectories);
            Assert.Equal(11, pages.Length);
            const int Shift = 0x10000, Control = 0x20000, Alt = 0x40000;
            var menu = new List<string>();
            foreach (var line in File.ReadAllLines(list))
            {
                var (id, keys) = (line.Split('|')[0], int.Parse(line.Split('|')[1]));
                int code = keys & 0xFFFF;
                bool arrow = code is >= 37 and <= 40;
                string name = code == 27 ? "ESC" : code >= 112 ? $"F{code - 111}" : ((char)code).ToString();
                var modifiers = new[] { (Control, "CTRL"), (Shift, "SHIFT"), (Alt, "ALT") }.Where(m => (keys & m.Item1) != 0).Select(m => m.Item2);
                if (id.StartsWith("ebsd.")) { menu.Add(string.Concat(modifiers.Select(m => m == "CTRL" ? "Ctrl+" : m)) + name); continue; } // メニューに出るキーは 21 章に載せない
                if (id == "holder.tilt") continue; // 修飾キーの無い矢印。言葉で書いてある
                var kbd = string.Join(@"\+", modifiers.Append(arrow ? null : name).Where(s => s != null).Select(s => $"<kbd>{s}</kbd>"));
                foreach (var page in pages)
                    Assert.True(Regex.IsMatch(File.ReadAllText(page), $@"(?<!\+){kbd}(?!\+<kbd>)"), $"{id}: {kbd} is not in {page}");
            }

            // メニューの ShortcutKeys は、一覧にあるものだけ (勝手に増えると、取り合いを検査できない)
            var used = Directory.GetFiles(Path.Combine(root, "ReciPro"), "*.resx", SearchOption.AllDirectories)
                .SelectMany(f => Regex.Matches(File.ReadAllText(f), @"\.ShortcutKeys""[^>]*>\s*<value>([^<]+)</value>").Select(m => m.Groups[1].Value)).Distinct();
            Assert.Equal(menu.Order(), used.Order());
        }
        finally { dir.Delete(true); }
    }
}
