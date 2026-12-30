using System.Reflection;
using MemoryPack;
using Xunit;

namespace ReciPro.Tests;

// 261230Cl 追加: 像シミュレータの小さな直し (プリセットに足したポテンシャル像の表示の項目、全画素が同じ値の像の正規化)
public class BacklogFixes261230ATests
{
    static Type AppType(string name) => Assembly.LoadFrom(Path.ChangeExtension(McpServerProcess.ExePath, ".dll")).GetType(name, throwOnError: true);

    /// <summary>項目が 41 個だった版 (2026-12-26 の d2e69562 から 12-29 まで) の ReciPro が書いた、プリセット 1 件の実物のバイト列</summary>
    const string OldPreset = "KfX///8KAAAAb2xkIHByZXNldAAAAAAAAQAAAAAAAAAAAGlAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAKUAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAACAAAAAAAAAAAAJEAAAAAAAAA0QP////8AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA/////wAAAAAAAAAAAAAAAAAAAAAAAAAAAwAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAEAAAD/////AAAAAAAAAAAB";

    [Fact]
    public void OldPresetIsReadAndLeavesPotentialDisplay()
    {
        var type = AppType("ReciPro.ImageSimulatorSetting");
        var setting = MemoryPackSerializer.Deserialize(type, Convert.FromBase64String(OldPreset));
        object Get(string name) => type.GetField(name).GetValue(setting);
        Assert.Equal("old preset", Get("Name"));
        Assert.Equal(200.0, Get("AccVol"));
        Assert.Equal(12.5, Get("Thickness"));
        Assert.Equal(new[] { 10.0, 20.0 }, (double[])Get("ThicknessArray"));
        Assert.Equal(3, Get("SerialThicknessNum"));
        Assert.Equal(-1, Get("StemHolzLayers"));
        Assert.True((bool)Get("StemAngleManual")); // 前の版の最後の項目
        Assert.Null(Get("PotentialUg")); // null = 今の画面の選択を変えない
    }

    [Fact]
    public void PotentialDisplayIsKeptInPresetAndFile()
    {
        var type = AppType("ReciPro.ImageSimulatorSetting");
        var setting = Activator.CreateInstance(type);
        type.GetField("PotentialUg").SetValue(setting, false);
        type.GetField("PotentialUgPrime").SetValue(setting, true);
        type.GetField("PotentialMagAndPhase").SetValue(setting, true);
        foreach (var (name, value) in new[] { ("PotentialMagPhaseShow", 2), ("PotentialRealImagShow", 1) })
            type.GetField(name).SetValue(setting, Enum.ToObject(type.GetField(name).FieldType, value));

        void Check(object read)
        {
            foreach (var name in new[] { "PotentialUg", "PotentialUgPrime", "PotentialMagAndPhase", "PotentialMagPhaseShow", "PotentialRealImagShow" })
                Assert.Equal(type.GetField(name).GetValue(setting), type.GetField(name).GetValue(read));
        }
        Check(MemoryPackSerializer.Deserialize(type, MemoryPackSerializer.Serialize(type, setting)));

        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var file = Path.Combine(dir.FullName, "a.rpis");
            type.GetMethod("SaveXml").Invoke(setting, [file]);
            var load = type.GetMethod("LoadXml");
            Check(load.Invoke(null, [file, Activator.CreateInstance(type)]));
            // 前の版のファイル (項目が無い) では、起動時の値でも補わない
            File.WriteAllText(file, "<ImageSimulatorSetting />");
            Assert.Null(type.GetField("PotentialUg").GetValue(load.Invoke(null, [file, setting])));
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(true, true, 0.0)]
    [InlineData(true, false, 0.0)]
    [InlineData(false, true, 5.0)] // 最大だけを指定: 下端は元の値のまま
    public void UniformImageIsNormalizedToFiniteValue(bool min, bool max, double expected)
    {
        // 画面は作らず、Normalize が読む 2 つの数値欄だけを入れる
        var type = AppType("ReciPro.FormImageSimulator");
        var form = System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(type);
        GC.SuppressFinalize(form);
        foreach (var (name, value) in new[] { ("numericBoxIntensityMin", 0.0), ("numericBoxIntensityMax", 1.0) })
        {
            var field = type.GetField(name, BindingFlags.NonPublic | BindingFlags.Instance);
            var box = Activator.CreateInstance(field.FieldType);
            field.FieldType.GetProperty("Value").SetValue(box, value);
            field.SetValue(form, box);
        }
        var one = type.GetMethod("Normalize", [typeof(double[]), typeof(bool), typeof(bool)]);
        var all = type.GetMethod("Normalize", [typeof(double[][][]), typeof(bool), typeof(bool)]);
        double[] uniform = [5, 5, 5], varied = [1, 2, 3];
        Assert.Equal(new[] { expected, expected, expected }, (double[])one.Invoke(form, [uniform, min, max]));
        Assert.Equal(new[] { expected, expected, expected }, ((double[][][])all.Invoke(form, [new[] { new[] { uniform } }, min, max]))[0][0]);
        Assert.Equal(new[] { 0.0, 0.5, 1.0 }, (double[])one.Invoke(form, [varied, true, true])); // 値に幅がある像は従来どおり
    }
}
