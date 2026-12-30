using System.Diagnostics;
using Xunit;

namespace ReciPro.Tests;

// 261230Cl 追加: マクロの小さな修正の試験。MacroTests と同じく ReciPro.exe を /m /o /x で起動し、利用者の設定・マクロの一覧には保存しない。
[Collection("Macro CLI")]
public class BacklogFixes261230CTests
{
    // 261230Cl 追加
    [Fact]
    public void RunningMacroAndSamples()
    {
        var dir = Directory.CreateTempSubdirectory("recipro_macro_");
        try
        {
            var input = Path.Combine(dir.FullName, "test.mcr");
            var output = Path.Combine(dir.FullName, "result.txt");
            File.WriteAllText(input, """
                # API の番号と、消えた項目
                assert ReciPro.ApiVersion >= 4
                assert not hasattr(ReciPro.STEM, "HolzLayers") and not hasattr(ReciPro.STEM, "ElasticLimit")

                # 07-01〜07-03 は、サンプル 07 のバリエーション
                variations = [s.Item2 for s in ReciPro.SampleMacros if s.Item1.startswith("07-0")]
                assert len(variations) == 3
                for body in variations:
                    assert "Variation of 07" in body or u"07 の" in body, body.split("\n")[0].encode("unicode_escape")

                import clr
                clr.AddReference("System.Windows.Forms")
                from System import Array
                from System.Collections.Generic import KeyValuePair
                from System.Windows.Forms import Application
                f = next(w for w in Application.OpenForms if w.GetType().Name == "FormMain").FormMacro

                # 実行中は、外からの実行を断る
                assert f.RunMacro("refused = 1", True).Item2 == "Another macro is running."
                assert "refused" not in globals()

                # マクロの中から別のマクロを呼ぶ使い方 (IPAnalyzer の自動処理) は止めない。終わっても、外側は実行中のまま
                KV = KeyValuePair[str, str]
                f.SetMacroList(Array[KV]([KV("inner", "called = 1")]))
                f.RunMacroName("inner")
                assert called == 1
                assert f.RunMacro("refused = 1", True).Item2 == "Another macro is running."

                # 編集していなければ、何も聞かずに終了してよい
                assert f.ConfirmSaveDirty(True)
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
