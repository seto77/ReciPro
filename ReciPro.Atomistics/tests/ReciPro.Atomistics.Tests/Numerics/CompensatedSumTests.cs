using ReciPro.Atomistics.Numerics;
using ReciPro.Atomistics.Tests.Fixtures;

namespace ReciPro.Atomistics.Tests.Numerics;

/// <summary>261216Cl 追加 (M1d): Neumaier の補償和 (codex2 I3-P §7.1: 補償を外す変異を検出したのは有限差分の丸めに依存する 1 本だけだった)</summary>
public class CompensatedSumTests
{
    [Fact] // 261216Cl 追加 (M1d)
    public void NeumaierCancellation()
    {
        // 大きな正負の項が打ち消すとき、素朴な和は 1 を失って 0 になる。Neumaier は小さな項が先でも後でも取り戻す (Kahan は 2 番目の並びで失う)
        foreach (var terms in new[] { new[] { 1e16, 1, -1e16 }, new[] { 1, 1e16, -1e16 }, new[] { 1e100, 1, -1e100, 1e-100 } })
        {
            var sum = new CompensatedSum();
            foreach (var t in terms) sum.Add(t);
            Near.Absolute(1, sum.Value, 1e-15, string.Join(", ", terms));
        }
        Assert.Equal(0, new CompensatedSum().Value);
    }
}
