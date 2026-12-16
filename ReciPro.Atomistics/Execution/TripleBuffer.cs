namespace ReciPro.Atomistics.Execution;

/// <summary>261217Cl 追加 (M6a、設計書 §8.12「M6a の設計」、codex2 I30-D D181・I30-P P172): 書き手 1・読み手 1 の三重バッファ。
/// 書き手は <see cref="Back"/> だけを書き、<see cref="Publish"/> で Back と交換用 (Middle) を入れ替えて「未読」にする (未読の古いものは新しいもので置き換わる)。
/// 読み手は <see cref="TryAcquire"/> で未読があるときだけ Front と Middle を入れ替える (未読が無ければ Front を保つ。古いものへ戻らない)。
/// 番号の交換だけを短いロックで守り、中身の書き込み・読み取りはロックの外 (ロックの出入りが中身の可視性を保証する)。
/// 契約: 書き手は Front を書かない。読み手は次の TryAcquire まで Front を持てる (描画の途中で TryAcquire しない)</summary>
internal sealed class TripleBuffer<T> where T : class
{
    readonly T[] slots;
    readonly Lock gate = new();
    int front, back = 1, middle = 2;
    bool pending;

    /// <summary>261217Cl 追加: 3 つの別々の入れ物 (同じものを渡せば ArgumentException)</summary>
    public TripleBuffer(T first, T second, T third)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        ArgumentNullException.ThrowIfNull(third);
        if (ReferenceEquals(first, second) || ReferenceEquals(second, third) || ReferenceEquals(first, third)) throw new ArgumentException("The three slots must be distinct.");
        slots = [first, second, third];
    }

    /// <summary>261217Cl 追加: 書き手の入れ物 (書き手のスレッドだけが使う)</summary>
    public T Back => slots[back];

    /// <summary>261217Cl 追加: 読み手の入れ物 (読み手のスレッドだけが使う。最初は未発行の入れ物)</summary>
    public T Front => slots[front];

    /// <summary>261217Cl 追加: Back を書き終えたら呼ぶ (書き手)</summary>
    public void Publish()
    {
        lock (gate)
        {
            (back, middle) = (middle, back);
            pending = true;
        }
    }

    /// <summary>261217Cl 追加: 未読があれば Front にして true (読み手)。無ければ Front を保って false</summary>
    public bool TryAcquire()
    {
        lock (gate)
        {
            if (!pending) return false;
            (front, middle) = (middle, front);
            pending = false;
            return true;
        }
    }
}
