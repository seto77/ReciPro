using System.Diagnostics;
using ReciPro.Atomistics.Execution;

namespace ReciPro.Atomistics.Tests.Execution;

/// <summary>261217Cl 追加 (M6b、codex2 I34-D D201・I34-P D200・P185): 追記だけの標本の列と、その時点で固定した窓。塊の境目をまたぐ写し・範囲の検査・古い窓の固定・書き手 1 と読み手 3 の競合</summary>
public class SampleLogTests
{
    /// <summary>連番から決まる値を全部持つ要素 (破れの検出)</summary>
    readonly record struct Probe(long K, long NotK, double Root)
    {
        public static Probe Of(long k) => new(k, ~k, Math.Sqrt(k));
    }

    static T[] All<T>(SampleView<T> view) where T : unmanaged
    {
        var a = new T[view.Count];
        Assert.Equal(a.Length, view.CopyTo(0, a));
        return a;
    }

    /// <summary>4,096 の塊で 0・4,095・4,096・4,097・3·4,096 + 5 件、長さ 3 の塊で開始と長さを総当たり: 写した数は min(長さ, Count − start)、値は連番。
    /// 写した数より後ろの写し先は変えない。空の写し先・start = Count は 0、start &lt; 0・&gt; Count と添字の外は ArgumentOutOfRangeException。既定の窓は 0 件</summary>
    [Fact]
    public void CopyAcrossChunkBoundaries()
    {
        foreach (var n in new long[] { 0, 4095, 4096, 4097, 3 * 4096 + 5 })
        {
            var log = new SampleLog<long>();
            for (long k = 0; k < n; k++) log.Add(k);
            var view = log.View;
            Assert.Equal(n, view.Count);
            Assert.Equal(Enumerable.Range(0, (int)n).Select(k => (long)k), All(view));
            if (n > 0) Assert.Equal(n - 1, view[n - 1]);
        }
        var small = new SampleLog<long>(3);
        for (long k = 0; k < 17; k++) small.Add(k);
        var v = small.View;
        for (long start = 0; start <= 17; start++)
            foreach (var length in new[] { 0, 1, 2, 3, 4, 7, 20 })
            {
                var buffer = new long[length];
                Array.Fill(buffer, -1);
                var copied = v.CopyTo(start, buffer);
                Assert.Equal((int)Math.Min(length, 17 - start), copied);
                for (var i = 0; i < copied; i++) Assert.Equal(start + i, buffer[i]);
                for (var i = copied; i < length; i++) Assert.Equal(-1, buffer[i]); // 写した数より後ろは書かない (I35-P)
            }
        Assert.Throws<ArgumentOutOfRangeException>(() => v.CopyTo(-1, new long[1]));
        Assert.Throws<ArgumentOutOfRangeException>(() => v.CopyTo(18, new long[1]));
        Assert.Throws<ArgumentOutOfRangeException>(() => v[17]);
        Assert.Throws<ArgumentOutOfRangeException>(() => v[-1]);
        Assert.Throws<ArgumentOutOfRangeException>(() => new SampleLog<long>(0));
        var none = default(SampleView<long>);
        Assert.Equal((0L, 0), (none.Count, none.CopyTo(0, new long[4])));
    }

    /// <summary>窓を取った後に同じ塊へ追記し、表を何度も拡張しても、古い窓の件数と内容は変わらない (新しい窓は全部見える)</summary>
    [Fact]
    public void OldViewIsFixed()
    {
        var log = new SampleLog<Probe>(4);
        for (long k = 0; k < 6; k++) log.Add(Probe.Of(k));
        var old = log.View;
        for (long k = 6; k < 1000; k++) log.Add(Probe.Of(k));
        Assert.Equal(6L, old.Count);
        Assert.Equal(Enumerable.Range(0, 6).Select(k => Probe.Of(k)), All(old));
        Assert.Equal(Enumerable.Range(0, 1000).Select(k => Probe.Of(k)), All(log.View));
    }

    sealed class Box(SampleView<Probe> view)
    {
        public SampleView<Probe> View { get; } = view;
    }

    /// <summary>書き手 1 が長さ 4 の塊に 200,000 件を書き、1 件ごとに窓を Volatile.Write で公開する (1 件目の後は読み手 3 が全員見るまで待つ)。読み手は前に見た件数から減らず、
    /// 前回の続きから写した要素が全部連番どおり (欠落・重複・破れなし)。最後に全件を照合</summary>
    [Fact]
    public void ConcurrentReadersSeePublishedPrefixes()
    {
        const long n = 200_000;
        var log = new SampleLog<Probe>(4);
        var shared = new Box(log.View);
        using var ready = new CountdownEvent(3);
        string? writerError = null;
        var writer = new Thread(() =>
        {
            for (long k = 0; k < n; k++)
            {
                log.Add(Probe.Of(k));
                Volatile.Write(ref shared, new Box(log.View));
                // 読み手が全員 1 件目を見るまで待つ (書き手の先走りで試験が空振りしない。I35-P P187)。期限切れは失敗 (I36-D D209・I36-P P189)
                if (k == 0 && !ready.Wait(TimeSpan.FromSeconds(60))) { writerError = "The readers did not see the first sample."; return; }
            }
        }) { IsBackground = true };
        var errors = new string?[3];
        var readers = Enumerable.Range(0, 3).Select(r => new Thread(() =>
        {
            var clock = Stopwatch.StartNew();
            long read = 0, previous = 0;
            var signalled = false;
            var buffer = new Probe[1 + 37 * r];
            while (read < n)
            {
                if (clock.Elapsed > TimeSpan.FromSeconds(60)) { errors[r] = $"Stalled at {read}."; return; }
                var view = Volatile.Read(ref shared).View;
                if (view.Count < previous) { errors[r] = $"The count went back from {previous} to {view.Count}."; return; }
                previous = view.Count;
                if (!signalled && view.Count > 0) (signalled, _) = (true, ready.Signal());
                var copied = view.CopyTo(read, buffer);
                for (var i = 0; i < copied; i++)
                    if (buffer[i] != Probe.Of(read + i)) { errors[r] = $"Sample {read + i} was {buffer[i]}."; return; }
                read += copied;
            }
        }) { IsBackground = true }).ToArray();
        writer.Start();
        foreach (var t in readers) t.Start();
        Assert.True(writer.Join(TimeSpan.FromSeconds(60)));
        foreach (var t in readers) Assert.True(t.Join(TimeSpan.FromSeconds(60)));
        Assert.Null(writerError);
        Assert.All(errors, Assert.Null);
        Assert.Equal(Enumerable.Range(0, (int)n).Select(k => Probe.Of(k)), All(Volatile.Read(ref shared).View));
    }
}
