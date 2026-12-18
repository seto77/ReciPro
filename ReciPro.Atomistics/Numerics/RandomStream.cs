namespace ReciPro.Atomistics.Numerics;

/// <summary>261216Cl 追加 (M3): 乱数の系列の番号 (= seed から jump する回数。codex2 I1-P §5・X2-D §2)。用途ごとに別の系列を使い、ある用途の消費が別の用途の乱数をずらさないようにする</summary>
public static class RandomStreams
{
    /// <summary>261216Cl 追加 (M3): 0. 初期速度</summary>
    public const int InitialVelocity = 0;
    /// <summary>261216Cl 追加 (M3): 1. 熱浴 (CSVR)</summary>
    public const int Thermostat = 1;
    /// <summary>261216Cl 追加 (M3): 2. 圧力浴 (SCR、M4)</summary>
    public const int Barostat = 2;
    /// <summary>261216Cl 追加 (M3): 3. ADP の表示</summary>
    public const int AdpDisplay = 3;
    /// <summary>261216Cl 追加 (M3): 4. 並べ替え</summary>
    public const int Shuffle = 4;
    /// <summary>261216Cl 追加 (M3): 5. ADP の独立な標本</summary>
    public const int AdpIndependent = 5;
    /// <summary>261216Cl 追加 (M3): 6. bootstrap (予約)</summary>
    public const int Bootstrap = 6;
    /// <summary>261218Cl 追加 (多元素化 E2、codex2 I75-D D521・I75-P P426): 7. 固溶体の元素の割り当て (初期速度・熱浴・圧力浴と独立)</summary>
    public const int Arrangement = 7;
    /// <summary>261216Cl 追加 (M3): 系列の番号の上限</summary>
    //public const int Max = 6; // 261218Cl 変更前 (E2)
    public const int Max = 7;
}

/// <summary>261216Cl 追加 (M3): 乱数の系列の状態 (読み取り専用の値。保存・再現の確認・比較用。進める操作を持たない。I16-D D35)</summary>
public readonly record struct RandomStreamState(ulong S0, ulong S1, ulong S2, ulong S3, ulong InitialSeed, int StreamId, bool HasSpareNormal, double SpareNormal);

// 261216Cl 変更前 (I17-D D50・P P63。XML の summary の中に置くと CS1570 になるので外へ。I18-D D57): 同じ seed・系列・<see cref="AlgorithmVersion"/> なら、どの環境でも同じ整数の列 (浮動小数の値は Math.Log・Sin・Cos の丸めの範囲で同じ)。
/// <summary>261216Cl 追加 (M3): 再現できる乱数の系列 (xoshiro256** を SplitMix64 で種まきし、系列の番号の回数だけ jump する。codex2 I1-P §5)。
/// 一様乱数 ((X ≫ 12) + 0.5)·2⁻⁵² ∈ (0, 1)、正規乱数 (Box–Muller。2 つ目を予備に持つ)、Gamma (Marsaglia–Tsang、形 ≥ 1)、χ²。
/// 261216Cl 変更 (I17-D D50・P P63): 同じ seed・系列・<see cref="AlgorithmVersion"/> なら、NextUInt64 の整数の列はどの環境でも同じ。
/// 正規・Gamma・χ² は Math.Log・Sin・Cos を使い、Gamma の棄却は浮動小数の比較で決まるので、境界で判定が変われば以後の整数の消費位置もずれうる。
/// 同じ実行環境 (.NET の版・アーキテクチャ) と算法の版なら積分のやり直しまで再現するが、環境をまたいだ浮動小数の軌跡の完全な一致は保証しない。
///
/// ⚠ 可変の値型: フィールドやローカル変数の実体に対して Next… を呼ぶ。readonly のフィールドや、プロパティが返した写しに対して呼ぶと、写しだけが進んで黙って同じ乱数が出る。
/// 状態の写しは値の代入 1 回で取れる (試行の開始で写し、確定で戻す。失敗すれば写しを捨てるので乱数も巻き戻る)。値だけで完結させる (配列や参照型のフィールドを置かない)。
/// default(RandomStream) は全 0 の状態で乱数にならないので、Next… は InvalidOperationException (I16-D D35)</summary>
public struct RandomStream
{
    /// <summary>261216Cl 追加 (M3): 算法の版。整数の列 (xoshiro256**・SplitMix64・jump) と、一様・正規・Gamma・χ² の作り方のどれかを変えたら上げる (保存した条件の再現の検査に使う)</summary>
    public const int AlgorithmVersion = 1;

    /// <summary>261216Cl 追加 (M3): 既定の seed</summary>
    public const ulong DefaultSeed = 261216;

    ulong s0, s1, s2, s3; // 261216Cl 追加 (M3): xoshiro256** の状態 (全 0 は不動点なので受けない)
    double spare; // 261216Cl 追加 (M3): Box–Muller の予備 (Z2)
    bool hasSpare; // 261216Cl 追加 (M3)

    /// <summary>261216Cl 追加 (M3): 種 (Create に渡した値)</summary>
    public ulong InitialSeed { get; }

    /// <summary>261216Cl 追加 (M3): 系列の番号 (<see cref="RandomStreams"/>)</summary>
    public int StreamId { get; }

    /// <summary>261216Cl 追加 (M3): 状態 (4 語・種・系列・予備の正規乱数)。<see cref="FromState"/> で同じ系列を続けられる</summary>
    public readonly RandomStreamState State => new(s0, s1, s2, s3, InitialSeed, StreamId, hasSpare, spare);

    /// <summary>261216Cl 追加 (M3): Box–Muller の予備の正規乱数を持っているか (次の <see cref="NextNormal"/> はそれを返す)</summary>
    public readonly bool HasSpareNormal => hasSpare;

    RandomStream(ulong seed, int streamId) => (InitialSeed, StreamId) = (seed, streamId); // 261216Cl 追加 (M3)

    /// <summary>261216Cl 追加 (M3): <see cref="State"/> で取った状態から続ける (全 0・範囲外の系列・非有限の予備は ArgumentException)。
    /// 保存した状態を使うときは、保存時の <see cref="AlgorithmVersion"/> が同じことを呼び出し側で確かめる</summary>
    public static RandomStream FromState(RandomStreamState state)
    {
        if ((state.S0 | state.S1 | state.S2 | state.S3) == 0) throw new ArgumentException("Random state is all zero.", nameof(state));
        if (state.StreamId < 0 || state.StreamId > RandomStreams.Max) throw new ArgumentException($"Stream {state.StreamId} is outside 0..{RandomStreams.Max}.", nameof(state));
        if (state.HasSpareNormal && !double.IsFinite(state.SpareNormal)) throw new ArgumentException("Spare normal is not finite.", nameof(state));
        return new RandomStream(state.InitialSeed, state.StreamId)
        {
            s0 = state.S0, s1 = state.S1, s2 = state.S2, s3 = state.S3,
            hasSpare = state.HasSpareNormal, spare = state.HasSpareNormal ? state.SpareNormal : 0,
        };
    }

    /// <summary>261216Cl 追加 (M3): seed の SplitMix64 の 4 出力を状態にし、streamId 回 jump する (0 ≤ streamId ≤ <see cref="RandomStreams.Max"/>)</summary>
    public static RandomStream Create(ulong seed, int streamId)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(streamId);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(streamId, RandomStreams.Max);
        var random = new RandomStream(seed, streamId);
        var x = seed;
        random.s0 = SplitMix64(ref x);
        random.s1 = SplitMix64(ref x);
        random.s2 = SplitMix64(ref x);
        random.s3 = SplitMix64(ref x);
        // SplitMix64 の 4 出力が全 0 になる seed は無いが (出力は全単射の像で、連続 4 個が 0 にならない)、全 0 は不動点なので検査を置く
        if ((random.s0 | random.s1 | random.s2 | random.s3) == 0) throw new InvalidOperationException("Random state is all zero.");
        for (var i = 0; i < streamId; i++) random.Jump();
        return random;

        static ulong SplitMix64(ref ulong x)
        {
            unchecked // 桁あふれは算法の一部
            {
                var z = x += 0x9E3779B97F4A7C15UL;
                z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
                z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
                return z ^ (z >> 31);
            }
        }
    }

    /// <summary>261216Cl 追加 (M3): 次の 64 ビットの整数 (xoshiro256**: rotl(5·s1, 7)·9)</summary>
    public ulong NextUInt64()
    {
        if ((s0 | s1 | s2 | s3) == 0) throw new InvalidOperationException("Random stream is not initialized (all-zero state); create it with RandomStream.Create.");
        var result = unchecked(ulong.RotateLeft(s1 * 5, 7) * 9);
        var t = s1 << 17;
        s2 ^= s0;
        s3 ^= s1;
        s1 ^= s2;
        s0 ^= s3;
        s2 ^= t;
        s3 = ulong.RotateLeft(s3, 45);
        return result;
    }

    /// <summary>261216Cl 追加 (M3): 2¹²⁸ 回分進める (系列を分ける。jump の多項式は xoshiro256** の原典のもの)。予備の正規乱数は捨てる (別の系列の値を持ち越さない)</summary>
    internal void Jump()
    {
        ReadOnlySpan<ulong> polynomial = [0x180EC6D33CFD0ABAUL, 0xD5A61266F0C9392CUL, 0xA9582618E03FC9AAUL, 0x39ABDC4529B1661CUL];
        ulong a0 = 0, a1 = 0, a2 = 0, a3 = 0;
        foreach (var word in polynomial)
            for (var bit = 0; bit < 64; bit++)
            {
                if ((word & (1UL << bit)) != 0) (a0, a1, a2, a3) = (a0 ^ s0, a1 ^ s1, a2 ^ s2, a3 ^ s3);
                NextUInt64();
            }
        (s0, s1, s2, s3) = (a0, a1, a2, a3);
        (hasSpare, spare) = (false, 0);
    }

    /// <summary>261216Cl 追加 (M3): 一様乱数 ((X ≫ 12) + 0.5)·2⁻⁵² ∈ (0, 1) (0 と 1 を含まない: ln U が有限)</summary>
    public double NextUniform() => UniformFrom(NextUInt64());

    /// <summary>261216Cl 追加 (M3): 64 ビットの整数を一様乱数に変える (試験で端の値を確かめるため分けた)</summary>
    internal static double UniformFrom(ulong x) => ((x >> 12) + 0.5) * (1.0 / (1UL << 52));

    /// <summary>261216Cl 追加 (M3): 標準正規乱数 (Box–Muller: r = √(−2 ln U₁)、φ = 2πU₂。Z₁ = r cos φ を返し、Z₂ = r sin φ を予備に持って次に返す)</summary>
    public double NextNormal()
    {
        if (hasSpare)
        {
            var z = spare;
            (hasSpare, spare) = (false, 0); // 使った予備を 0 に戻す (同じ振る舞いの状態が State で等しくなるように)
            return z;
        }
        var u1 = NextUniform();
        var u2 = NextUniform();
        var r = Math.Sqrt(-2 * Math.Log(u1));
        var phi = 2 * Math.PI * u2;
        (spare, hasSpare) = (r * Math.Sin(phi), true);
        return r * Math.Cos(phi);
    }

    /// <summary>261216Cl 追加 (M3): Gamma(shape, 1) の乱数 (Marsaglia–Tsang 2000。shape ≥ 1 だけ。d = shape − 1/3、c = 1/√(9d)。
    /// Z を引き、w = 1 + cZ ≤ 0 なら引き直し、v = w³、U を引いて <see cref="GammaDecision"/> で受理を決める)</summary>
    public double NextGamma(double shape)
    {
        if (!(shape >= 1 && double.IsFinite(shape))) throw new ArgumentOutOfRangeException(nameof(shape), shape, "Gamma shape must be at least 1 and finite.");
        var d = shape - 1.0 / 3;
        var c = 1 / Math.Sqrt(9 * d);
        while (true)
        {
            var z = NextNormal();
            var w = 1 + c * z;
            if (w <= 0) continue; // U を引かずに引き直す (原典どおり)
            var v = w * w * w;
            var u = NextUniform();
            if (GammaDecision(d, z, v, u) != GammaPath.Reject) return d * v;
        }
    }

    /// <summary>261216Cl 追加 (M3): Marsaglia–Tsang の受理の判定 (w &gt; 0 の後)。U &lt; 1 − 0.0331Z⁴ なら速い受理、
    /// そうでなく ln U &lt; Z²/2 + d(1 − v + ln v) なら log の受理、どちらでもなければ棄却。分岐ごとに試験できるよう分けた</summary>
    internal static GammaPath GammaDecision(double d, double z, double v, double u)
    {
        var z2 = z * z;
        if (u < 1 - 0.0331 * z2 * z2) return GammaPath.QuickAccept;
        if (Math.Log(u) < 0.5 * z2 + d * (1 - v + Math.Log(v))) return GammaPath.LogAccept;
        return GammaPath.Reject;
    }

    /// <summary>261216Cl 追加 (M3): <see cref="GammaDecision"/> の結果</summary>
    internal enum GammaPath { QuickAccept, LogAccept, Reject }

    /// <summary>261216Cl 追加 (M3): χ²(degrees) の乱数。0 → 0 (乱数を消費しない)、1 → Z²、偶数 → 2·Gamma(n/2)、奇数 ≥ 3 → Z² + 2·Gamma((n − 1)/2) (Z を先に引く)。
    /// 負は ArgumentOutOfRangeException (乱数を消費しない)</summary>
    public double NextChiSquared(int degrees)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(degrees);
        if (degrees == 0) return 0;
        if (degrees == 1)
        {
            var z = NextNormal();
            return z * z;
        }
        if (degrees % 2 == 0) return 2 * NextGamma(degrees / 2);
        var first = NextNormal();
        return first * first + 2 * NextGamma((degrees - 1) / 2);
    }
}
