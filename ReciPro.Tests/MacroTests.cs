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

    // 261212Ch 追加。恒等方位から X 方向への 30° 傾斜、2 厚さの計算、保存時の古い結果の拒否。
    [Fact]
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
            except Exception:
                return
            raise Exception("Expected rejection")
        reject(lambda: d.SelectCBEDThickness(2))
        reject(lambda: d.SetCBED(1, 5, 10))
        reject(lambda: d.SetHolderTiltsInDeg(181, 0))
        d.SetCBED(2, 0.5, 30, 20)
        reject(lambda: d.SaveAsTif(r"@DIR@\stale.tif"))
        reject(lambda: d.SaveAsEmf(r"@DIR@\stale.emf"))
        assert d.SimulateCBED() == 1
        assert d.SelectCBEDThickness(0) == 30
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
}
