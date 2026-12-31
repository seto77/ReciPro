using System.Diagnostics;
using Xunit;

namespace ReciPro.Tests;

// 261231Cl 追加: 方位の分かっている図形を作り、Spot ID v2 がその方位を見つけるかを確かめる
[Collection("Macro CLI")]
public class SpotIdKnownAnswerTests
{
    /// <summary>スポットの位置は、製品の式を使わずにエワルド球との交点から作る (誤差 0.3 画素を足す)。
    /// 正しい方位が候補の一覧の上のほうにあること。1 つの晶帯のスポットだけでは、晶帯軸のまわりに 180° 回した方位 (指数の符号が逆) と区別できないので、2 つとも出ること</summary>
    [Fact]
    public void FindsTheOrientation()
    {
        var dir = Directory.CreateTempSubdirectory("recipro_macro_");
        try
        {
            var input = Path.Combine(dir.FullName, "test.mcr");
            var output = Path.Combine(dir.FullName, "result.txt");
            File.WriteAllText(input, "folder = r'" + dir.FullName + "'\n" + """
                import clr, math
                for name in ("System.Windows.Forms", "System.Drawing", "Crystallography", "Crystallography.Controls"):
                    clr.AddReference(name)
                from System import Array, DateTime, Int32, Random, ValueTuple
                from System.Collections.Generic import List
                from System.Drawing import Bitmap, Color, Graphics, SolidBrush
                from System.Drawing.Drawing2D import PixelOffsetMode, SmoothingMode
                from System.Reflection import BindingFlags
                from System.Windows.Forms import Application, DataGridViewCellMouseEventArgs, MouseButtons, MouseEventArgs, SelectionMode
                from Crystallography import Crystal, Matrix3D, SymmetryStatic
                main = next(w for w in Application.OpenForms if w.GetType().Name == "FormMain")
                v2 = main.FormSpotIDv2
                table = v2.GetType().GetField("dataSet", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).GetValue(v2).DataTableSpot
                s = ReciPro.SpotID
                rnd = Random(20261231)
                def uniform(a, b): return a + (b - a) * rnd.NextDouble()
                def gauss(sigma): return sigma * math.sqrt(-2 * math.log(1 - rnd.NextDouble())) * math.cos(2 * math.pi * rnd.NextDouble())
                def mul(a, b): return [[sum(a[i][k] * b[k][j] for k in range(3)) for j in range(3)] for i in range(3)]
                def vec(m, v): return [sum(m[i][k] * v[k] for k in range(3)) for i in range(3)]
                def norm(v): return math.sqrt(sum(x * x for x in v))
                def rot(axis, deg):
                    x, y, z = [t / norm(axis) for t in axis]; c, n = math.cos(math.radians(deg)), math.sin(math.radians(deg))
                    return [[c + x*x*(1-c), x*y*(1-c) - z*n, x*z*(1-c) + y*n], [y*x*(1-c) + z*n, c + y*y*(1-c), y*z*(1-c) - x*n], [z*x*(1-c) - y*n, z*y*(1-c) + x*n, c + z*z*(1-c)]]
                def angle(a, b): return math.degrees(math.acos(max(-1, min(1, (sum(a[i][j] * b[i][j] for i in range(3) for j in range(3)) - 1) / 2))))
                def general():
                    q = [gauss(1) for _ in range(4)]
                    return rot(q[1:], math.degrees(2 * math.acos(max(-1, min(1, q[0] / norm(q))))))
                L, pixel, lam = 500.0, 0.05, 12.2643 / math.sqrt(200e3 * (1 + 0.978476e-6 * 200e3)) / 10 # mm, mm, nm
                blank = folder + "/blank.png"
                b = Bitmap(1024, 1024); b.Save(blank); b.Dispose()
                s.Source_Electron(); s.Energy = 200; s.CameraLength = L; s.PixelSizeInMM = pixel; s.AcceptableError = 2; s.IgnoreProhibitedReflections = False

                class Phase:
                    def __init__(self, name, cell, number, smax, H=14, gmax=10):
                        series = next(i for i in range(SymmetryStatic.Symmetries.Length) if SymmetryStatic.Symmetries[i].SpaceGroupNumber == number)
                        c = Crystal(ValueTuple.Create(*(cell[:3] + tuple(math.radians(x) for x in cell[3:]))), series, name, Color.Red)
                        self.name, self.crystal, self.smax = name, c, smax
                        self.real = [[getattr(v, k) for v in (c.A_Axis, c.B_Axis, c.C_Axis)] for k in "XYZ"]
                        star = [[getattr(v, k) for v in (c.A_Star, c.B_Star, c.C_Star)] for k in "XYZ"]
                        two = lambda v: rot(vec(self.real, v), 180)
                        three = rot((1, 1, 1), 120)
                        self.ops = {2: [rot((0, 0, 1), 0)], 10: [rot((0, 0, 1), 0), two((0, 1, 0))]}.get(number)
                        if number == 225: # 立方晶の 24 個の回転
                            self.ops = [mul(mul(p, q), r) for p in (rot((0, 0, 1), 0), three, mul(three, three)) for q in (rot((0, 0, 1), 0), two((1, 0, 0)), two((0, 1, 0)), two((0, 0, 1))) for r in (rot((0, 0, 1), 0), two((1, 1, 0)))]
                        n = range(-H, H + 1)
                        self.g = [g for g in (vec(star, (h, k, l)) for h in n for k in n for l in n if (h, k, l) != (0, 0, 0) and (number != 225 or h % 2 == k % 2 == l % 2)) if norm(g) < gmax]
                    def near_zone(self): # 晶帯軸を入射線に合わせてから、少し傾ける
                        d = vec(self.real, [(1,0,0), (0,1,0), (0,0,1), (1,1,0), (1,0,1), (0,1,1), (1,1,1)][rnd.Next(7)])
                        up = rot((d[1], -d[0], 0) if math.hypot(d[0], d[1]) > 1e-9 else (1, 0, 0), math.degrees(math.acos(max(-1, min(1, d[2] / norm(d))))))
                        return mul(rot((gauss(1), gauss(1), 0), uniform(0.2, 2)), mul(rot((0, 0, 1), uniform(0, 360)), up))
                    def spots(self, R, count):
                        result = []
                        for g in self.g:
                            x, y, z = vec(R, g); z -= 1 / lam # 入射線は -z の向き
                            if abs(norm((x, y, z)) - 1 / lam) < self.smax:
                                px, py = 511.5 - L * x / z / pixel, 511.5 + L * y / z / pixel
                                if 5 < px < 1018 and 5 < py < 1018: result.append((px + gauss(0.3), py + gauss(0.3)))
                        result.sort(key=lambda t: math.hypot(t[0] - 511.5, t[1] - 511.5))
                        return result[:count]
                    def deviation(self, R, m): return min(angle(mul(R, o), m) for o in self.ops)

                def draw(phase, orientation, count, minimum):
                    while True:
                        R = orientation(); spots = phase.spots(R, count)
                        a = [math.degrees(math.atan2(y - 511.5, x - 511.5)) for x, y in spots]
                        pairs = [30 < min(abs(p - q), 360 - abs(p - q)) < 150 for i, p in enumerate(a) for q in a[:i]]
                        if len(spots) >= minimum and sum(pairs) > 0.4 * len(pairs): return R, spots # 探索は 30〜150° の組から始めるので、ほぼ一列の図形は使わない
                def candidates():
                    s.Identify()
                    result = []
                    for line in s.CandidateList().split("\r\n")[1:]:
                        if not line: continue
                        x = line.split(",")
                        if int(x[0]) == 60: break # 上位だけを見る
                        if int(x[0]) == len(result): result.append([])
                        result[-1].append(([[float(x[6 + 3 * i + j]) for j in range(3)] for i in range(3)], [int(t.split(":")[0]) for t in x[17].split(";")]))
                    return result
                def identify(phase, spots):
                    main.Crystal = phase.crystal
                    table.Clear()
                    for k, t in enumerate([(511.5, 511.5)] + spots): table.Add(k == 0, 5.0, t[0], t[1], 3.0, 3.0, 0.0, 0.5, 1e4, 0.0, 0.0, 0.0, 0.01)
                    return candidates()

                phases = [Phase("cubic", (0.40786, 0.40786, 0.40786, 90, 90, 90), 225, 0.3), Phase("monoclinic", (0.95, 0.88, 0.52, 90, 106, 90), 10, 0.05), Phase("triclinic", (0.81, 1.28, 0.71, 94, 116, 88), 2, 0.05)]
                s.LoadFile(blank); s.MultiGrain = False
                for phase in phases:
                    for case in range(8):
                        zone = case % 2 == 0 or phase.name == "cubic" # 立方晶の一般の方位は、スポットが少なすぎる
                        R, spots = draw(phase, phase.near_zone if zone else general, 25, 10)
                        found = identify(phase, spots)
                        rank = next((k for k, c in enumerate(found) if phase.deviation(R, c[0][0]) < 3), None)
                        assert rank is not None and rank < 10, (phase.name, case, "rank", rank, "of", len(found))
                        assert len(found[rank][0][1]) >= 0.8 * len(spots), (phase.name, case, len(found[rank][0][1]), len(spots))
                        if zone and phase.name == "triclinic": # 180° 回した方位も一覧にある (晶帯軸は入射線から 2° 以内なので、入射線のまわりの回転で代える)
                            assert any(phase.deviation(mul(rot((0, 0, 1), 180), R), c[0][0]) < 6 for c in found), (phase.name, case)
                        for i, c in enumerate(found): # 結晶の対称で同じになる方位は、1 つにまとまっている
                            assert all(phase.deviation(c[0][0], d[0][0]) > 0.3 for d in found[:i]), (phase.name, case, i)

                # 2 つの粒: 正しい組が上のほうにあり、順位は 2 つの粒が説明するスポットの数 (共通のものは 1 個) で決まる
                s.MultiGrain = True; s.MaxNumberOfGrains = 2
                phase = phases[2]
                for case in range(2):
                    R1, first = draw(phase, general, 18, 14)
                    R2, second = draw(phase, general, 14, 12)
                    second = [t for t in second if all(math.hypot(t[0] - u[0], t[1] - u[1]) > 5 for u in first)]
                    found = identify(phase, first + second)
                    assert any(all(any(phase.deviation(R, g[0]) < 3 for g in c) for R in (R1, R2)) for c in found[:10]), (case, len(found)) # 180° 回した粒との組が同点で並ぶ
                    explained = [len(set(n for g in c for n in g[1])) for c in found]
                    assert explained == sorted(explained, reverse=True) and explained[0] >= 0.8 * len(first + second), explained[:10]

                # 大きな単位胞 (15 nm³): 外側まで散らばったスポットからも、短い時間で見つかる (反射は 25000 個より多く、スポットの組に合う方位は数百万になる)
                big = Phase("large", (2.1, 2.5, 2.9, 95, 103, 98), 2, 0.02, 32, 12)
                R = general(); spots = big.spots(R, 100000); spots = spots[::len(spots) // 40][:40]
                assert math.hypot(spots[-1][0] - 511.5, spots[-1][1] - 511.5) > 250
                s.MultiGrain = False; t0 = DateTime.Now
                found = identify(big, spots)
                assert big.deviation(R, found[0][0][0]) < 3 and len(found[0][0][1]) >= 36, (len(found), len(found[0][0][1]))
                assert (DateTime.Now - t0).TotalSeconds < 60

                # 5 つの相・最大 10 粒: 足せる粒が無くても、同じ候補が増えない
                box = main.listBox; mode, row = box.SelectionMode, max(box.SelectedIndex, 0); box.SelectionMode = SelectionMode.MultiExtended; box.ClearSelected()
                for i in range(5): box.SetSelected(i, True)
                s.MultiGrain = True; s.MaxNumberOfGrains = 10; s.AcceptableError = 5
                table.Clear(); table.Add(True, 5.0, 511.5, 511.5, 3.0, 3.0, 0.0, 0.5, 1e4, 0.0, 0.0, 0.0, 0.01)
                for x, y in ((121, 0), (0, 121), (-121, 0), (0, -121)): table.Add(False, 5.0, 511.5 + x, 511.5 + y, 3.0, 3.0, 0.0, 0.5, 1e4, 0.0, 0.0, 0.0, 0.01)
                count = s.Identify()
                assert 2 <= count <= 5, count
                box.ClearSelected(); box.SelectionMode = mode; box.SetSelected(row, True); s.AcceptableError = 2

                # 順位と表の数は、異なるスポットの数で決まる (2 つの粒に共通のスポットは 1 個)。割り当ての合計なら順位が逆になる例
                owner = v2.GetType(); Grain = type(v2).Grain; hidden = BindingFlags.Static | BindingFlags.NonPublic
                def pair(*spots):
                    result = List[Grain]()
                    for x in spots: result.Add(Grain(Matrix3D(), 0.001, Array[ValueTuple[Int32, Int32, Int32, Int32]]([ValueTuple[Int32, Int32, Int32, Int32](n, 1, 0, 0) for n in x]), 0))
                    return result
                shared, separate = pair((1, 2, 3, 4), (1, 2, 3, 5)), pair((1, 2, 3), (4, 5, 6))
                call = lambda name, *a: owner.GetMethod(name, hidden).Invoke(None, Array[object](a))
                assert (call("CountAssignedSpots", shared), call("CountAssignedSpots", separate)) == (5, 6)
                assert call("compareCandidate", separate, shared) < 0 < call("compareCandidate", shared, separate)

                # 画像から: スポットを見つけるところから通す
                phase, R = phases[0], mul(rot((0.3, 1, 0), 1.0), rot((0, 0, 1), 17)) # [001] から 1° 傾ける
                b = Bitmap(1024, 1024); g = Graphics.FromImage(b); g.Clear(Color.Black); g.SmoothingMode = SmoothingMode.AntiAlias; g.PixelOffsetMode = PixelOffsetMode.Half
                spots = phase.spots(R, 20)
                for t, size in [((511.5, 511.5), 2.0)] + [(t, 1.0) for t in spots]:
                    for radius, level in ((4.0, 50), (3.0, 120), (2.0, 200)):
                        d = radius * size; g.FillEllipse(SolidBrush(Color.FromArgb(level, level, level)), t[0] + 0.5 - d, t[1] + 0.5 - d, 2 * d, 2 * d)
                g.Dispose(); b.Save(folder + "/spots.png"); b.Dispose()
                main.Crystal = phase.crystal; s.MultiGrain = False
                s.LoadFile(folder + "/spots.png"); s.MaxNumberOfSpots = len(spots) + 1; s.FindSpots()
                assert s.NumberOfDetectedSpots == len(spots) + 1 > 10, (s.NumberOfDetectedSpots, len(spots))
                found = candidates()
                assert len(found) > 0 and phase.deviation(R, found[0][0][0]) < 3, (len(found), phase.deviation(R, found[0][0][0]) if found else None)

                # スポット一覧の番号をダブルクリックすると、そのスポットへズームする (ほかの欄では動かない)
                shown = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public
                grid, view = [owner.GetField(n, shown).GetValue(v2) for n in ("dataGridViewSpots", "scalablePictureBoxAdvanced")]
                no = owner.GetField("noDataGridViewTextBoxColumn", shown).GetValue(v2).Index
                owner.GetField("bindingSourceObsSpots", shown).GetValue(v2).Position = 3
                for column, factor in ((no + 2, 1), (no, 2)):
                    before = view.ZoomAndCenter.Item1
                    owner.GetMethod("DataGridViewSpots_CellMouseDoubleClick", shown).Invoke(v2, Array[object]([grid, DataGridViewCellMouseEventArgs(column, 3, 1, 1, MouseEventArgs(MouseButtons.Left, 2, 1, 1, 0))]))
                    assert abs(view.ZoomAndCenter.Item1 / before - factor) < 1e-6, (column, before, view.ZoomAndCenter.Item1)
                """);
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
}
