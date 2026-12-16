using System.Numerics;
using ReciPro.Atomistics.Numerics;
using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Execution;

/// <summary>261217Cl 追加 (M6c): 間引いた折れ線の 1 点。StartsLine は前の点と結ばない (区間の境目・欠測の後・最初の点)</summary>
internal readonly record struct PlotPoint(double X, double Y, bool StartsLine);

/// <summary>261217Cl 追加 (M6c、設計書 §8.12、codex2 I34-D P183・P184・I34-P P183・P184): 時系列のグラフの表示の計算 (状態を持たない。UI のスレッドで呼ぶ)。
/// 反射の強度は複素振幅を平均してから二乗する (瞬間の |S|² の平均は揺らぎの分 ⟨|S − ⟨S⟩|²⟩ だけ大きく、区間の結果 R = |⟨S⟩|² と違うものになる)。
/// 平均は区間 (Segment, b) をまたがない (延長は同じ区間なので続ける)。間引きは画素ごとに先頭・最小・最大・末尾を時刻の順に残し、区間の境目・欠測では線を切る。
/// 移動平均などの物理量は間引きの前に全標本から求める。区間の平均と SE は区間の結果の値を使い、間引いた点から求め直さない。
/// 入力の範囲 (I38-D D212・I38-P): 累積は対象の区間の先頭から、移動窓は表示の始まりより window − 1 標本前から渡す (新着の標本だけを渡すと起点が変わる。
/// 表示を拡大しても見える左端から始め直さない)。間引きは表示に要る全点を 1 回で渡す (呼ぶたびに最初の点が線の始まりになる)</summary>
internal static class TimelineMath
{
    /// <summary>261217Cl 追加: 区間の始めからの累積の複素平均の強度 R(j) = |(1/j) Σₖ₌₁ʲ S(k)|² (I34-D P183)。区間 (Segment, b) が替わったら和を戻す。
    /// 実部・虚部を補償和で足すので、区間の終点の値は区間の結果の R と丸めの範囲で一致する。output は samples と同じ長さ</summary>
    public static void CumulativeIntensity(ReadOnlySpan<TimelineStructural> samples, Func<StructuralSample, Complex> amplitude, Span<double> output)
    {
        ArgumentNullException.ThrowIfNull(amplitude);
        if (output.Length != samples.Length) throw new ArgumentException($"The output holds {output.Length} values for {samples.Length} samples.", nameof(output));
        CompensatedSum re = default, im = default;
        long count = 0;
        for (var i = 0; i < samples.Length; i++)
        {
            if (i > 0 && !SameSegment(samples[i - 1], samples[i])) (re, im, count) = (default, default, 0);
            var s = amplitude(samples[i].Sample);
            re.Add(s.Real);
            im.Add(s.Imaginary);
            count++;
            var (mr, mi) = (re.Value / count, im.Value / count);
            output[i] = mr * mr + mi * mi;
        }
    }

    /// <summary>261217Cl 追加: 直近 window 標本 (右端の標本を含む) の複素平均の強度 (I34-P P183。既定の表示は 50 構造標本 = 500 歩)。窓は区間 (Segment, b) をまたがず、
    /// 区間の中で window 標本そろうまでは NaN (値を出さない)。和は窓ごとに足し直す (足し引きの丸めを溜めない)。output は samples と同じ長さ</summary>
    public static void MovingIntensity(ReadOnlySpan<TimelineStructural> samples, Func<StructuralSample, Complex> amplitude, int window, Span<double> output)
    {
        ArgumentNullException.ThrowIfNull(amplitude);
        ArgumentOutOfRangeException.ThrowIfLessThan(window, 1);
        if (output.Length != samples.Length) throw new ArgumentException($"The output holds {output.Length} values for {samples.Length} samples.", nameof(output));
        var start = 0; // いまの区間の最初の添字
        for (var i = 0; i < samples.Length; i++)
        {
            if (i > 0 && !SameSegment(samples[i - 1], samples[i])) start = i;
            if (i - start + 1 < window)
            {
                output[i] = double.NaN;
                continue;
            }
            CompensatedSum re = default, im = default;
            for (var k = i - window + 1; k <= i; k++)
            {
                var s = amplitude(samples[k].Sample);
                re.Add(s.Real);
                im.Add(s.Imaginary);
            }
            var (mr, mi) = (re.Value / window, im.Value / window);
            output[i] = mr * mr + mi * mi;
        }
    }

    static bool SameSegment(in TimelineStructural a, in TimelineStructural b) => a.Segment == b.Segment && a.SegmentBaseStep == b.SegmentBaseStep;

    /// <summary>261217Cl 追加 (I34-D P184・I34-P P184): 折れ線を画素の幅に間引く。x は時刻の昇順 (同じ値は可)、y の NaN・±∞ は欠測 (結ばず、点も出さない。圧力の null も NaN で渡す)。
    /// keys が空でなければ同じ長さで、値が替わるところ (区間の境目) で線を切る。画素は floor((x − x0)·pixels / (x1 − x0)) (範囲の外も同じ幅で数える)。
    /// 線の切れ目 (区間・欠測) と画素ごとに、先頭・最小・最大・末尾の点を元の順に重複なく足す (最小・最大が同じ値なら先に出た方)。
    /// 1 画素に 1 点だけなら 1 点。足した点の数を返す。pixels ≥ 1、x0 &lt; x1 (有限) でなければ ArgumentOutOfRangeException、x が有限の昇順でなければ ArgumentException
    /// (時刻は先に全部検査し、例外のときは output を変えない。I38-D D211)。画素番号は (x − x0)·pixels / (x1 − x0) の順に求める (幅で先に割ると境目の点が隣の画素に入り極値を落とす。
    /// I38-D D210・I38-P P190)。積・幅があふれる極端な尺度では比を先に・半分にして求める (I38-P P191。範囲のごく遠い外の点は ±∞ の番号で 1 つの画素にまとまる。I39-P)。
    /// V1 の描画も同じ変換にそろえる</summary>
    public static int Decimate(ReadOnlySpan<double> x, ReadOnlySpan<double> y, double x0, double x1, int pixels, List<PlotPoint> output, ReadOnlySpan<long> keys = default)
    {
        ArgumentNullException.ThrowIfNull(output);
        ArgumentOutOfRangeException.ThrowIfLessThan(pixels, 1);
        if (!double.IsFinite(x0)) throw new ArgumentOutOfRangeException(nameof(x0), x0, "The range must be finite.");
        if (!(double.IsFinite(x1) && x0 < x1)) throw new ArgumentOutOfRangeException(nameof(x1), x1, $"The range must be finite and increasing from {x0}.");
        if (y.Length != x.Length) throw new ArgumentException($"{y.Length} values for {x.Length} times.", nameof(y));
        if (!keys.IsEmpty && keys.Length != x.Length) throw new ArgumentException($"{keys.Length} keys for {x.Length} times.", nameof(keys));
        for (var i = 0; i < x.Length; i++)
        {
            if (!double.IsFinite(x[i])) throw new ArgumentException($"Time {i} is not finite.", nameof(x));
            if (i > 0 && x[i] < x[i - 1]) throw new ArgumentException($"Time {i} ({x[i]}) is before time {i - 1} ({x[i - 1]}).", nameof(x));
        }
        var width = x1 - x0;
        var before = output.Count;
        var (first, min, max, last) = (-1, -1, -1, -1);
        double bucket = 0;
        var startsLine = true;
        for (var i = 0; i < x.Length; i++)
        {
            var breaks = i > 0 && !keys.IsEmpty && keys[i] != keys[i - 1] || !double.IsFinite(y[i]);
            double dx = x[i] - x0, w = width;
            if (!double.IsFinite(dx) || !double.IsFinite(w)) (dx, w) = (0.5 * x[i] - 0.5 * x0, 0.5 * x1 - 0.5 * x0);
            var product = dx * pixels;
            var b = Math.Floor(double.IsFinite(product) ? product / w : dx / w * pixels);
            if (first >= 0 && (breaks || b != bucket))
            {
                Flush(x, y, output, first, min, max, last, ref startsLine);
                first = -1;
            }
            if (breaks) startsLine = true;
            if (!double.IsFinite(y[i])) continue;
            if (first < 0) (first, min, max, bucket) = (i, i, i, b);
            if (y[i] < y[min]) min = i;
            if (y[i] > y[max]) max = i;
            last = i;
        }
        if (first >= 0) Flush(x, y, output, first, min, max, last, ref startsLine);
        return output.Count - before;
    }

    /// <summary>1 画素の先頭・最小・最大・末尾を元の順に重複なく足す (最初の点だけが startsLine を持ち得る)</summary>
    static void Flush(ReadOnlySpan<double> x, ReadOnlySpan<double> y, List<PlotPoint> output, int first, int min, int max, int last, ref bool startsLine)
    {
        Span<int> order = [first, min, max, last];
        order.Sort();
        var previous = -1;
        foreach (var i in order)
        {
            if (i == previous) continue;
            output.Add(new PlotPoint(x[i], y[i], startsLine));
            (startsLine, previous) = (false, i);
        }
    }
}
