using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Execution;

/// <summary>261217Cl 追加 (M6b、設計書 §8.12、codex2 I34-D D196〜D199・I34-P D196〜D199): 時系列のグラフに渡す熱力学の 1 標本 (区間と b、区間の基準からの H_eff の漂い)。
/// SegmentDriftEv = EffectiveDriftEv − 区間の BaseDriftEv (eV。区間の最初の歩の前の累計を基準にする。非有限もそのまま)。延長は (Segment, b) が変わらないので、
/// 境目は <see cref="SessionSnapshot.Commands"/> の受理された延長の OldEndStep・NewEndStep から引く</summary>
internal readonly record struct TimelineThermodynamic(RunSegment Segment, long SegmentBaseStep, double SegmentDriftEv, ThermodynamicSample Sample);

/// <summary>261217Cl 追加 (M6b): 時系列のグラフに渡す構造の 1 標本 (区間と b)。反射は複素振幅 (強度は平均してから二乗する。<see cref="StructuralSample"/>)</summary>
internal readonly record struct TimelineStructural(RunSegment Segment, long SegmentBaseStep, StructuralSample Sample);

/// <summary>261217Cl 追加 (M6b、I34-D D199・I34-P D196): 追記だけの標本の列 (書き手 1)。固定長の塊に書き、塊の表は増やすときだけ作り直す (古い表の塊は同じ参照のまま。
/// 書いた要素は二度と変えない。塊は返却・再利用しない)。読み手には <see cref="View"/> (その時点の表と件数) だけを渡し、可視性は view を含む Snapshot の発行
/// (<see cref="System.Threading.Volatile.Write{T}(ref T, T)"/>) で保証する。書き手のスレッドだけが <see cref="Add"/>・<see cref="View"/> を呼ぶ</summary>
internal sealed class SampleLog<T> where T : unmanaged
{
    readonly int chunkSize;
    T[][] chunks = [];
    int allocated;
    long count;

    /// <summary>261217Cl 追加: chunkSize は塊の長さ (既定 4,096。試験では小さくして表の拡張を何度も通す)</summary>
    internal SampleLog(int chunkSize = 4096)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(chunkSize, 1);
        this.chunkSize = chunkSize;
    }

    /// <summary>261217Cl 追加: 書いた件数</summary>
    public long Count => count;

    /// <summary>261217Cl 追加: 1 つ追記する (塊が要れば、表と塊を用意してから書く)</summary>
    public void Add(in T value)
    {
        var chunk = checked((int)(count / chunkSize));
        if (chunk == allocated)
        {
            if (allocated == chunks.Length)
            {
                var table = new T[checked(Math.Max(4, 2 * chunks.Length))][];
                Array.Copy(chunks, table, allocated);
                chunks = table;
            }
            chunks[allocated] = new T[chunkSize]; // I35-D D204・I35-P D203: 確保に失敗したら数を進めない
            allocated++;
        }
        chunks[chunk][count % chunkSize] = value;
        count++;
    }

    /// <summary>261217Cl 追加: いまの表と件数の view (後の追記・表の拡張でも、この view の件数と内容は変わらない)</summary>
    public SampleView<T> View => new(chunks, count, chunkSize);
}

/// <summary>261217Cl 追加 (M6b、I34-D D197・I34-P D196): 標本の列の、ある時点までの読み取り専用の窓 (不変。どのスレッドからも読める。停止の後も有効)。
/// 既定値 (default) は 0 件</summary>
internal readonly struct SampleView<T> where T : unmanaged
{
    readonly T[][]? chunks;
    readonly int chunkSize;

    internal SampleView(T[][] chunks, long count, int chunkSize) => (this.chunks, Count, this.chunkSize) = (chunks, count, chunkSize);

    /// <summary>261217Cl 追加: 読める件数</summary>
    public long Count { get; }

    /// <summary>261217Cl 追加: index 番目 (0 ≤ index &lt; Count。外なら ArgumentOutOfRangeException)</summary>
    public T this[long index]
    {
        get
        {
            if ((ulong)index >= (ulong)Count) throw new ArgumentOutOfRangeException(nameof(index), index, $"The view holds {Count} samples.");
            return chunks![index / chunkSize][index % chunkSize];
        }
    }

    /// <summary>261217Cl 追加: start から写せるだけ (destination の長さと Count − start の小さい方) 写して、写した数を返す (0 ≤ start ≤ Count。外なら ArgumentOutOfRangeException)。
    /// 塊の境目をまたいで写す</summary>
    public int CopyTo(long start, Span<T> destination)
    {
        if (start < 0 || start > Count) throw new ArgumentOutOfRangeException(nameof(start), start, $"The view holds {Count} samples.");
        var n = (int)Math.Min(destination.Length, Count - start);
        for (var done = 0; done < n;)
        {
            var index = start + done;
            var offset = (int)(index % chunkSize);
            var length = Math.Min(n - done, chunkSize - offset);
            chunks![index / chunkSize].AsSpan(offset, length).CopyTo(destination[done..]);
            done += length;
        }
        return n;
    }
}
