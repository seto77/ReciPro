using ReciPro.Atomistics.Numerics;
using ReciPro.Atomistics.Tests.Fixtures;

namespace ReciPro.Atomistics.Tests.Numerics;

/// <summary>261216Cl 追加 (M3): 乱数の系列。整数・正規乱数・(R, S) の既知値は codex2 I1-P §5 と、こちらで別に書いた Python の実装 (I16 §1) で一致を確かめたもの</summary>
public class RandomStreamTests(Xunit.Abstractions.ITestOutputHelper output)
{
    const ulong Seed = 261216;

    static RandomStream Stream(int id) => RandomStream.Create(Seed, id);

    [Fact]
    public void SplitMixSeedsTheState()
    {
        var state = Stream(0).State;
        Assert.Equal((0xFF79513E887A150BUL, 0xC6318AA1D60605F8UL, 0xE330E6D9A67B8B55UL, 0x3495C8F9E9B16655UL), (state.S0, state.S1, state.S2, state.S3));
        Assert.Equal(Seed, Stream(3).InitialSeed);
        Assert.Equal(3, Stream(3).StreamId);
    }

    /// <summary>系列 0〜6 (jump の回数) の最初の 2 出力</summary>
    [Theory]
    [InlineData(0, 0x5AAF394F87864FE7UL, 0x9162BCCCAB2E1832UL)]
    [InlineData(1, 0xF603A66E6A260CCEUL, 0x995AD6BA1FF38617UL)]
    [InlineData(2, 0x93754163AA2F0C95UL, 0x9C992716DF0AEF5EUL)]
    [InlineData(3, 0xE41A4C1938D2C9D1UL, 0x8E4519DDF11038B2UL)]
    [InlineData(4, 0xF7A042579C1402E7UL, 0x04738B44ADDDBF11UL)]
    [InlineData(5, 0x08CB071943950740UL, 0x78235EDD9300E262UL)]
    [InlineData(6, 0xCAB92046DFADD2B0UL, 0xFEDFF2F316608A42UL)]
    public void StreamsHaveKnownOutputs(int id, ulong first, ulong second)
    {
        var random = Stream(id);
        Assert.Equal(first, random.NextUInt64());
        Assert.Equal(second, random.NextUInt64());
    }

    [Theory]
    [InlineData(-1)]
    //[InlineData(7)] // 261218Cl 変更前 (E2: 系列 7 = 固溶体の割り当てを足した)
    [InlineData(8)]
    public void StreamIdOutsideTheTableIsRejected(int id) => Assert.Throws<ArgumentOutOfRangeException>(() => RandomStream.Create(Seed, id));

    /// <summary>((X ≫ 12) + 0.5)·2⁻⁵² の端: 0 と 1 を含まない</summary>
    [Fact]
    public void UniformExcludesZeroAndOne()
    {
        Assert.Equal(Math.Pow(2, -53), RandomStream.UniformFrom(0));
        Assert.Equal(1 - Math.Pow(2, -53), RandomStream.UniformFrom(ulong.MaxValue));
        Assert.Equal(0.5 + Math.Pow(2, -53), RandomStream.UniformFrom(1UL << 63));
    }

    [Theory]
    [InlineData(0, -1.3115056420339688, -0.5962680952120331)]
    [InlineData(1, -0.2292107906261376, -0.16443330823046778)]
    [InlineData(2, -0.8020721876640232, -0.678194605039154)]
    public void NormalsHaveKnownValues(int id, double z1, double z2)
    {
        var random = Stream(id);
        Assert.False(random.HasSpareNormal);
        Near.Absolute(z1, random.NextNormal(), 1e-12, "Z1");
        Assert.True(random.HasSpareNormal);
        var state = random.State;
        Near.Absolute(z2, random.NextNormal(), 1e-12, "Z2");
        Assert.Equal((state.S0, state.S1, state.S2, state.S3), (random.State.S0, random.State.S1, random.State.S2, random.State.S3)); // 予備は整数の乱数を消費しない
        Assert.False(random.HasSpareNormal);
        Assert.Equal(0.0, random.State.SpareNormal);
    }

    /// <summary>熱浴の系列で R = 正規、S = χ²(1496) を交互に引いた列 (CSVR の 500 原子 f = 1497 の 1 半歩ずつ)</summary>
    [Fact]
    public void ThermostatSequenceHasKnownValues()
    {
        var random = Stream(1);
        (double R, double S)[] expected = [(-0.2292107906261376, 1486.3589844616695), (0.2292866632459801, 1451.6891427637227), (-0.6770522597904806, 1496.227471798146)];
        foreach (var (r, s) in expected)
        {
            Near.Absolute(r, random.NextNormal(), 1e-12, "R");
            Near.Absolute(s, random.NextChiSquared(1496), 1e-10, "S");
        }
    }

    /// <summary>jump は予備の正規乱数を捨てる (別の系列の値を持ち越さない)</summary>
    [Fact]
    public void JumpDropsTheSpareNormal()
    {
        var random = Stream(0);
        random.NextNormal();
        Assert.True(random.HasSpareNormal);
        random.Jump();
        Assert.False(random.HasSpareNormal);
    }

    [Fact]
    public void ChiSquaredSpecialDegrees()
    {
        var random = Stream(1);
        var state = random.State;
        Assert.Equal(0.0, random.NextChiSquared(0));
        Assert.Equal(state, random.State); // 0 は消費しない
        Assert.False(random.HasSpareNormal);
        Assert.Throws<ArgumentOutOfRangeException>(() => { var copy = random; copy.NextChiSquared(-1); });
        var negative = random;
        try { negative.NextChiSquared(-1); } catch (ArgumentOutOfRangeException) { }
        Assert.Equal(state, negative.State); // 負は消費しない

        var reference = random;
        var z = reference.NextNormal();
        Assert.Equal(z * z, random.NextChiSquared(1)); // 1 → Z²
        Assert.Equal(reference.State, random.State);
        Assert.Equal(reference.HasSpareNormal, random.HasSpareNormal);

        reference = random; // 奇数 3 → Z² を先に引いてから 2·Gamma(1)
        var first = reference.NextNormal();
        var expected = first * first + 2 * reference.NextGamma(1);
        Assert.Equal(expected, random.NextChiSquared(3));
        Assert.Equal(reference.State, random.State);

        reference = random; // 偶数 4 → 2·Gamma(2)
        Assert.Equal(2 * reference.NextGamma(2), random.NextChiSquared(4));
        Assert.Equal(reference.State, random.State);
    }

    [Theory]
    [InlineData(0.5)]
    [InlineData(0.0)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void GammaShapeBelowOneIsRejected(double shape)
    {
        var random = Stream(1);
        var state = random.State;
        try { random.NextGamma(shape); Assert.Fail("no exception"); } catch (ArgumentOutOfRangeException) { }
        Assert.Equal(state, random.State);
    }

    /// <summary>Marsaglia–Tsang の受理の 3 分岐 (形 1: d = 2/3、c = 1/√6)。Z = 0・U = 0.5 は速い受理。Z = 2 で 1 − 0.0331Z⁴ = 0.4704 なので
    /// U = 0.5 は速い受理を外れ、ln 0.5 = −0.693 &lt; Z²/2 + d(1 − v + ln v) ≈ −0.133 で log の受理、U = 0.95 (ln = −0.051) は棄却</summary>
    [Fact]
    public void GammaDecisionBranches()
    {
        var d = 2.0 / 3;
        var c = 1 / Math.Sqrt(9 * d);
        double V(double z) => Math.Pow(1 + c * z, 3);
        Assert.Equal(RandomStream.GammaPath.QuickAccept, RandomStream.GammaDecision(d, 0, V(0), 0.5));
        Assert.Equal(RandomStream.GammaPath.LogAccept, RandomStream.GammaDecision(d, 2, V(2), 0.5));
        Assert.Equal(RandomStream.GammaPath.Reject, RandomStream.GammaDecision(d, 2, V(2), 0.95));
        // 境界: U = 1 − 0.0331Z⁴ ちょうどは速い受理ではない (厳密な不等号)
        Assert.NotEqual(RandomStream.GammaPath.QuickAccept, RandomStream.GammaDecision(d, 2, V(2), 1 - 0.0331 * 16));
    }

    /// <summary>NextGamma を、この試験の中で別に書いた Marsaglia–Tsang (w ≤ 0 なら U を引かずに引き直す) と比べる。
    /// 形 1 で多数の seed を回し、w ≤ 0・速い受理・log の受理・棄却の 4 つの経路をすべて通ったことも確かめる</summary>
    [Fact]
    public void GammaMatchesIndependentMarsagliaTsang()
    {
        int wNonPositive = 0, quick = 0, logAccept = 0, reject = 0;
        foreach (var shape in new[] { 1.0, 1.5, 10.0, 748.0 })
            for (ulong seed = 1; seed <= 400; seed++)
            {
                var random = RandomStream.Create(seed, 1);
                var reference = random;
                var d = shape - 1.0 / 3;
                var c = 1 / Math.Sqrt(9 * d);
                double expected;
                while (true)
                {
                    var z = reference.NextNormal();
                    var w = 1 + c * z;
                    if (w <= 0) { wNonPositive++; continue; }
                    var v = w * w * w;
                    var u = reference.NextUniform();
                    if (u < 1 - 0.0331 * z * z * z * z) { quick++; expected = d * v; break; }
                    if (Math.Log(u) < z * z / 2 + d * (1 - v + Math.Log(v))) { logAccept++; expected = d * v; break; }
                    reject++;
                }
                Assert.Equal(expected, random.NextGamma(shape));
                Assert.Equal(reference.State, random.State);
                Assert.Equal(reference.HasSpareNormal, random.HasSpareNormal);
            }
        output.WriteLine($"w<=0 {wNonPositive}, quick {quick}, log {logAccept}, reject {reject}");
        Assert.True(wNonPositive > 0 && quick > 0 && logAccept > 0 && reject > 0);
    }

    /// <summary>χ² の平均 n・分散 2n (M = 10⁵、4 SE。SE(平均) = √(2n/M)、SE(分散) ≈ √((8n² + 48n)/M)。I1-P §5)</summary>
    [Theory]
    [InlineData(1496)]
    [InlineData(3)]
    [InlineData(1)]
    [InlineData(20)]
    public void ChiSquaredMoments(int n)
    {
        const int m = 100_000;
        var random = Stream(1);
        double sum = 0, sum2 = 0;
        var x = new double[m];
        for (var k = 0; k < m; k++) sum += x[k] = random.NextChiSquared(n);
        var mean = sum / m;
        for (var k = 0; k < m; k++) sum2 += (x[k] - mean) * (x[k] - mean);
        var variance = sum2 / (m - 1);
        var seMean = Math.Sqrt(2.0 * n / m);
        var seVariance = Math.Sqrt((8.0 * n * n + 48.0 * n) / m);
        output.WriteLine($"n {n}: mean {mean:F4} ({(mean - n) / seMean:F2} SE), var {variance:F3} ({(variance - 2 * n) / seVariance:F2} SE)");
        Assert.True(Math.Abs(mean - n) <= 4 * seMean, $"mean {mean}");
        Assert.True(Math.Abs(variance - 2 * n) <= 4 * seVariance, $"variance {variance}");
    }

    /// <summary>正規乱数の平均 0・分散 1・尖度 3 (M = 2×10⁵、4 SE)</summary>
    [Fact]
    public void NormalMoments()
    {
        const int m = 200_000;
        var random = Stream(0);
        double s1 = 0, s2 = 0, s4 = 0;
        for (var k = 0; k < m; k++)
        {
            var z = random.NextNormal();
            (s1, s2, s4) = (s1 + z, s2 + z * z, s4 + z * z * z * z);
        }
        var (mean, variance, fourth) = (s1 / m, s2 / m, s4 / m);
        output.WriteLine($"mean {mean:E3}, var {variance:F5}, E[z⁴] {fourth:F4}");
        Assert.True(Math.Abs(mean) <= 4 / Math.Sqrt(m));
        Assert.True(Math.Abs(variance - 1) <= 4 * Math.Sqrt(2.0 / m));
        Assert.True(Math.Abs(fourth - 3) <= 4 * Math.Sqrt(96.0 / m)); // Var(z⁴) = 105 − 9
    }

    /// <summary>jump で分けた系列どうしの一様乱数の相関が小さい (|r| ≤ 4/√M)、同じ系列の隣どうしも</summary>
    [Fact]
    public void StreamsAreUncorrelated()
    {
        const int m = 100_000;
        var streams = Enumerable.Range(0, RandomStreams.Max + 1).Select(Stream).ToArray();
        var u = new double[streams.Length][];
        for (var j = 0; j < streams.Length; j++)
        {
            u[j] = new double[m];
            for (var k = 0; k < m; k++) u[j][k] = streams[j].NextUniform();
        }
        static double Correlation(ReadOnlySpan<double> a, ReadOnlySpan<double> b)
        {
            double ma = 0, mb = 0;
            for (var k = 0; k < a.Length; k++) (ma, mb) = (ma + a[k], mb + b[k]);
            (ma, mb) = (ma / a.Length, mb / b.Length);
            double sab = 0, saa = 0, sbb = 0;
            for (var k = 0; k < a.Length; k++) (sab, saa, sbb) = (sab + (a[k] - ma) * (b[k] - mb), saa + (a[k] - ma) * (a[k] - ma), sbb + (b[k] - mb) * (b[k] - mb));
            return sab / Math.Sqrt(saa * sbb);
        }
        var limit = 4 / Math.Sqrt(m);
        for (var i = 0; i < streams.Length; i++)
        {
            Assert.True(Math.Abs(Correlation(u[i].AsSpan(1), u[i].AsSpan(0, m - 1))) <= limit, $"lag 1 in stream {i}");
            for (var j = i + 1; j < streams.Length; j++)
                Assert.True(Math.Abs(Correlation(u[i], u[j])) <= limit, $"streams {i} and {j}");
        }
    }

    /// <summary>I16-D D44: Create(seed, 1) の直後の Gamma(1) が各経路を通る seed (D が Python と .NET の独立実装で照合)。値と、消費した後の次の整数</summary>
    [Theory]
    [InlineData(2UL, 1.6841197876991805, 0xC60581E5BF9C6A93UL)]   // 速い受理
    [InlineData(1UL, 3.457137869634672, 0x4E6D496401657F6DUL)]    // log の受理
    [InlineData(13UL, 0.041263081607131255, 0x91F21D1728AB03ADUL)] // 棄却 → 速い受理
    [InlineData(54UL, 0.012612925099351044, 0x1F4F40BCB9A1DF10UL)] // w ≤ 0 → 速い受理 (U を引かずに引き直す)
    public void GammaPathsHaveKnownValues(ulong seed, double expected, ulong nextInteger)
    {
        var random = RandomStream.Create(seed, 1);
        Near.Relative(expected, random.NextGamma(1), 1e-14, "Gamma(1)");
        Assert.Equal(nextInteger, random.NextUInt64());
    }

    /// <summary>default(RandomStream) は全 0 で乱数にならない: 使えば InvalidOperationException (I16-D D35)</summary>
    [Fact]
    public void DefaultStreamIsRejected()
    {
        var random = default(RandomStream);
        Assert.Throws<InvalidOperationException>(() => random.NextUInt64());
        Assert.Throws<InvalidOperationException>(() => random.NextNormal());
        Assert.Throws<ArgumentException>(() => RandomStream.FromState(default));
    }

    /// <summary>状態から続ける: 予備の正規乱数も含めて同じ列。範囲外の系列・非有限の予備は拒む</summary>
    [Fact]
    public void FromStateContinuesTheStream()
    {
        var random = Stream(1);
        random.NextNormal();
        var copy = RandomStream.FromState(random.State);
        Assert.Equal(random.State, copy.State);
        for (var k = 0; k < 10; k++) Assert.Equal(random.NextNormal(), copy.NextNormal());
        var state = Stream(1).State;
        Assert.Throws<ArgumentException>(() => RandomStream.FromState(state with { StreamId = 8 }) /* 261218Cl 変更 (E2): 7 → 8 */);
        Assert.Throws<ArgumentException>(() => RandomStream.FromState(state with { HasSpareNormal = true, SpareNormal = double.NaN }));
    }

    /// <summary>可変の値型: 写しを進めても元は進まない (積分器の試行の写しと確定の前提)</summary>
    [Fact]
    public void CopiesAdvanceIndependently()
    {
        var random = Stream(1);
        var copy = random;
        copy.NextNormal();
        Assert.False(random.HasSpareNormal);
        Assert.Equal(Stream(1).State, random.State);
        Assert.NotEqual(random.State, copy.State);
    }
}
