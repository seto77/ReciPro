using ReciPro.Atomistics.Model;

namespace ReciPro.Atomistics.Runs;

/// <summary>261217Cl 追加 (A1b、設計書 §8.12、codex2 I45-D D238・D243・I45-P D241・D242・P215・P218): 完全な配置の 1 フレーム (不変。どのスレッドからも読める)。
/// その歩の H (列が格子ベクトル、Å)・折り返した直交座標 rᵢ (Å)・整数像 Iᵢ を別々に持つ (連続した位置は rᵢ + H·Iᵢ。原子 ID は添字 = 初期配置の番号)。
/// 位置と像は原子ごとに x・y・z の順 (添字 3i・3i + 1・3i + 2)。時刻は歩 × <see cref="ConfigurationView.TimeStepFs"/>。
/// 再集計で整数像の大きな原子の精度を保つには、原子ごとの固定の原点 oᵢ (例: 対象の最初のフレームの像) を long で先に引いて qᵢ = H⁻¹rᵢ + (Iᵢ − oᵢ) とする
/// (I44 の D236・P214、I45 の P215。一定の oᵢ は時間方向に中心化した共分散を変えない。平均位置には oᵢ − ō を戻す)。
/// 積分を再開するためのチェックポイントではない (速度・力・乱数・浴の仕事を持たない。I45-P P218)</summary>
internal sealed class ConfigurationFrame
{
    readonly double[] positions;
    readonly int[] images;

    /// <summary>261217Cl 追加: 歩・H と、原子ごとの折り返した直交座標・整数像を写す (長さはそろえ、原子は 1 つ以上)</summary>
    internal ConfigurationFrame(long step, in Matrix3d h, ReadOnlySpan<double> x, ReadOnlySpan<double> y, ReadOnlySpan<double> z, ReadOnlySpan<int> ix, ReadOnlySpan<int> iy, ReadOnlySpan<int> iz)
    {
        var n = x.Length;
        if (n < 1 || y.Length != n || z.Length != n || ix.Length != n || iy.Length != n || iz.Length != n)
            throw new ArgumentException($"A configuration needs one or more atoms with equal lengths ({x.Length}, {y.Length}, {z.Length}, {ix.Length}, {iy.Length}, {iz.Length}).");
        (positions, images) = (new double[checked(3 * n)], new int[3 * n]);
        for (var i = 0; i < n; i++)
        {
            (positions[3 * i], positions[3 * i + 1], positions[3 * i + 2]) = (x[i], y[i], z[i]);
            (images[3 * i], images[3 * i + 1], images[3 * i + 2]) = (ix[i], iy[i], iz[i]);
        }
        (Step, H) = (step, h);
    }

    /// <summary>261217Cl 追加: 確定した歩の完成状態を写す</summary>
    internal static ConfigurationFrame Capture(in CompletedStepView step) => new(step.Step, step.Cell.H, step.X, step.Y, step.Z, step.ImageX, step.ImageY, step.ImageZ);

    /// <summary>261217Cl 追加</summary>
    public long Step { get; }

    /// <summary>261217Cl 追加: その歩のセル (列が格子ベクトル、Å)</summary>
    public Matrix3d H { get; }

    /// <summary>261217Cl 追加</summary>
    public int AtomCount => images.Length / 3;

    /// <summary>261217Cl 追加: 折り返した直交座標 (Å、原子ごとに x・y・z)</summary>
    public ReadOnlySpan<double> PositionsA => positions;

    /// <summary>261217Cl 追加: 整数像 (原子ごとに x・y・z)</summary>
    public ReadOnlySpan<int> Images => images;

    /// <summary>261217Cl 追加 (I45-D D240・I45-P D237): 予算に数える 1 フレームの原本の大きさ 36N + 80 バイト (位置 24N・像 12N・H 72・歩 8。配列とオブジェクトの管理領域は数えない)</summary>
    public static Int128 Bytes(Int128 atomCount) => 36 * atomCount + 80;
}

/// <summary>261217Cl 追加 (A1b、I45-D D239・D243・I45-P D242): 1 つの区間の保持した配置の、ある時点の読み取り専用の窓 (不変。どのスレッドからも読める。停止の後も有効)。
/// フレームは区間内の番号 k = Step − b が <see cref="EffectiveStride"/> = q の倍数の歩の全部 (k = q, 2q, …, Count·q、Count = ⌊(ThroughStep − b)/q⌋)。
/// ThroughStep はこの窓の時点で最後に観測した歩 (最後に保持したフレームの歩とは別)。
/// 261217Cl 訂正 (I46-D D255): 間引きで減るのは Count で、最後のフレームの歩は戻らない (間引きの直前の最後のフレーム k = Kq は、K が偶数なので新しい間隔 2q の倍数で残る。
/// 訂正前は「間引きの後は最後のフレームの歩が前より戻ることがある」)。
/// 間引くと Generation が増え Count が減る (前の Count から続きを読む読み手は、Generation が変わったら読み直す。I45-P D242)。既定値 (default) は 0 件</summary>
internal readonly struct ConfigurationView
{
    readonly ConfigurationFrame[]? frames;

    internal ConfigurationView(ConfigurationFrame[] frames, int count, RunSegment segment, long baseStep, long throughStep, long initialStride, long effectiveStride, int generation,
        int atomCount, double timeStepFs)
        => (this.frames, Count, Segment, BaseStep, ThroughStep, InitialStride, EffectiveStride, Generation, AtomCount, TimeStepFs)
            = (frames, count, segment, baseStep, throughStep, initialStride, effectiveStride, generation, atomCount, timeStepFs);

    /// <summary>261217Cl 追加: 区間 (種類と b)</summary>
    public RunSegment Segment { get; }

    /// <summary>261217Cl 追加</summary>
    public long BaseStep { get; }

    /// <summary>261217Cl 追加: この窓の時点で最後に観測した歩</summary>
    public long ThroughStep { get; }

    /// <summary>261217Cl 追加: 最初の間隔 q₀ と、いまの間隔 q = q₀·2^Generation</summary>
    public long InitialStride { get; }

    /// <summary>261217Cl 追加</summary>
    public long EffectiveStride { get; }

    /// <summary>261217Cl 追加: 間引きの回数</summary>
    public int Generation { get; }

    /// <summary>261217Cl 追加: 読めるフレームの数</summary>
    public int Count { get; }

    /// <summary>261217Cl 追加</summary>
    public int AtomCount { get; }

    /// <summary>261217Cl 追加: 時間刻み (fs。時刻 = 歩 × これ)</summary>
    public double TimeStepFs { get; }

    /// <summary>261217Cl 追加: 配置の保持の形式の版</summary>
    public int FormatVersion => ConfigurationLog.FormatVersion;

    /// <summary>261217Cl 追加: index 番目 (0 ≤ index &lt; Count。外なら ArgumentOutOfRangeException)</summary>
    public ConfigurationFrame this[int index] => (uint)index < (uint)Count ? frames![index] : throw new ArgumentOutOfRangeException(nameof(index), index, $"The view holds {Count} frames.");
}

/// <summary>261217Cl 追加 (A1b): <see cref="ConfigurationLog.Prepare"/> が用意した 1 歩の追記 (確定するまで何も公開しない)。
/// Frame は保持するフレーム (無ければ null)、Table は新しい表 (表の拡張か間引き。いまの表を使い続けるなら null)、Count・Stride・Generation は確定の後の値</summary>
internal readonly record struct ConfigurationAppend(long Step, ConfigurationFrame? Frame, ConfigurationFrame[]? Table, int Count, long Stride, int Generation);

/// <summary>261217Cl 追加 (A1b、設計書 §8.12、codex2 I45-D D237〜D245・I45-P D237〜D243): 1 つの区間 (種類と b) の完全な配置の保持 (書き手は観測者 = 計算スレッドだけ)。
/// 区間内の番号 k = Step − b が間隔 q (最初は <see cref="InitialStride"/>) の倍数の歩 (k &gt; 0) のフレームを、上限 K (<see cref="Capacity"/>、偶数) 件まで保持する。
/// 上限を超える次のフレーム (k = (K + 1)q) が来たら 1 つおきに間引いて q を 2 倍にする (k が 2q の倍数のフレームが残る。K が偶数なので、間引きを起こした歩のフレームは残らない)。
/// 常に Count = ⌊(ThroughStep − b)/q⌋、q = min{q₀·2ʲ : ⌊k/(q₀·2ʲ)⌋ ≤ K} (延長・一時停止・発行の頻度に依らず歩だけで決まる。I45-D D242・I45-P D240)。
/// 最初の K 件だけ・最新の K 件だけを残す方式は採らない (統計・ADP の計算し直しで時間の偏りが出る)。
/// 書いたフレームと、公開した表の Count 未満の要素は二度と変えない。間引きは新しい表を作り、古い表は古い窓が読み続ける (表は再利用しない。I45-D D243・I45-P D242)。
/// 追記は <see cref="Prepare"/> (検査・表の確保。何も変えない) と <see cref="Commit"/> (例外の出ない確定) の 2 段で、観測者は原子ごとのモーメントより前に Prepare する (I45-D D245・I45-P D243)。
/// 確定の直前の窓を 1 つ持ち (<see cref="ViewThrough"/>)、観測者の外側が投げて最後に観測した歩が 1 つ前に留まっても、その歩の窓 (間引きの前の世代) を返せる (I45-D D244・I45-P D238)。
/// 261217Cl 追加 (I46-D D250): 最後の確定が間引きなら、確定の前の窓は間引きの前の表を持ち続ける (区間を閉じた後・待ちの間も)。それでも生きているフレームは区間あたり K 件以内なので、
/// 保持の実メモリは Count ではなく K 件で見積もる。<see cref="Prepare"/> は区間の毎歩、ThroughStep の次の歩で呼ぶ (歩を飛ばすと Count = ⌊k/q⌋ が崩れる。I46-D D248・I46-P P223)</summary>
internal sealed class ConfigurationLog
{
    /// <summary>261217Cl 追加: 配置の保持の形式の版 (A2 の書き出しなどで形式を変えるときに上げる。区間の結果の観測・統計の版とは別。I45-D D239・I45-P D243)</summary>
    public const int FormatVersion = 1;

    const int InitialTableLength = 16;

    ConfigurationFrame[] frames;
    int count, generation;
    long stride, throughStep;
    ConfigurationView previous;

    /// <summary>261217Cl 追加: 区間・b・最初の間隔・上限 K (偶数、2 以上)・原子数・時間刻み (fs)</summary>
    public ConfigurationLog(RunSegment segment, long baseStep, long initialStride, int capacity, int atomCount, double timeStepFs)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(baseStep);
        ArgumentOutOfRangeException.ThrowIfLessThan(initialStride, 1);
        if (capacity < 2 || capacity % 2 != 0) throw new ArgumentOutOfRangeException(nameof(capacity), capacity, "The capacity must be an even number of at least two frames.");
        ArgumentOutOfRangeException.ThrowIfLessThan(atomCount, 1);
        if (!(double.IsFinite(timeStepFs) && timeStepFs > 0)) throw new ArgumentOutOfRangeException(nameof(timeStepFs), timeStepFs, "The time step must be positive and finite.");
        (Segment, BaseStep, InitialStride, Capacity, AtomCount, TimeStepFs) = (segment, baseStep, initialStride, capacity, atomCount, timeStepFs);
        (frames, stride, throughStep) = (new ConfigurationFrame[Math.Min(capacity, InitialTableLength)], initialStride, baseStep);
        previous = View;
    }

    /// <summary>261217Cl 追加</summary>
    public RunSegment Segment { get; }

    /// <summary>261217Cl 追加</summary>
    public long BaseStep { get; }

    /// <summary>261217Cl 追加</summary>
    public long InitialStride { get; }

    /// <summary>261217Cl 追加: 上限 K</summary>
    public int Capacity { get; }

    /// <summary>261217Cl 追加</summary>
    public int AtomCount { get; }

    /// <summary>261217Cl 追加</summary>
    public double TimeStepFs { get; }

    /// <summary>261217Cl 追加: いまの間隔 q</summary>
    public long EffectiveStride => stride;

    /// <summary>261217Cl 追加: 最後に確定した歩 (無ければ b)</summary>
    public long ThroughStep => throughStep;

    /// <summary>261217Cl 追加</summary>
    public int Count => count;

    /// <summary>261217Cl 追加</summary>
    public int Generation => generation;

    /// <summary>261217Cl 追加: いまの窓 (後の追記・間引きでも、この窓の件数と内容は変わらない)</summary>
    public ConfigurationView View => new(frames, count, Segment, BaseStep, throughStep, InitialStride, stride, generation, AtomCount, TimeStepFs);

    /// <summary>261217Cl 追加 (I45-D D244・I45-P D238): 歩 step の時点の窓。ThroughStep 以上ならいまの窓、最後の確定の直前の歩 (確定の前の ThroughStep) ならその時点の窓
    /// (観測者の外側が投げて、実行の最後に観測した歩が内側の確定より 1 つ前に留まったとき。間引きの前の世代を返せる)。それより前は ArgumentOutOfRangeException</summary>
    public ConfigurationView ViewThrough(long step) => step >= throughStep ? View : step == previous.ThroughStep ? previous
        : throw new ArgumentOutOfRangeException(nameof(step), step, $"Only step {previous.ThroughStep} and steps from {throughStep} are kept.");

    /// <summary>261217Cl 追加: 歩 step のフレームを保持するか (k が間隔の倍数で、上限に達していない。上限に達した後の倍数の歩は間引きの歩で、保持しない)</summary>
    public bool Keeps(long step) => step > BaseStep && (step - BaseStep) % stride == 0 && count < Capacity;

    /// <summary>261217Cl 追加: 歩 step (ThroughStep の次の歩) の追記を用意する (何も変えない)。frame は <see cref="Keeps"/> が true の歩だけ、その歩のフレームを渡す
    /// (ほかの歩は null。違えば ArgumentException・ArgumentNullException)。表の拡張と、間引きの新しい表はここで作る。
    /// 261217Cl 変更 (I46-D D248・I46-P P223): 次の歩でなければ ArgumentOutOfRangeException (変更前は後の歩なら飛ばしても受け付け、保持すべき歩を飛ばすと Count が規則より少なくなった)</summary>
    public ConfigurationAppend Prepare(long step, ConfigurationFrame? frame)
    {
        //if (step <= throughStep) throw new ArgumentOutOfRangeException(nameof(step), step, $"Configurations must follow step {throughStep}."); // 261217Cl 変更前
        if (step <= throughStep || step - throughStep != 1) throw new ArgumentOutOfRangeException(nameof(step), step, $"Configurations must be prepared at every step; the next is the step after {throughStep}.");
        var k = step - BaseStep;
        if (k % stride != 0)
        {
            if (frame is not null) throw new ArgumentException($"No frame is kept at step {step}.", nameof(frame));
            return new(step, null, null, count, stride, generation);
        }
        if (count < Capacity)
        {
            ArgumentNullException.ThrowIfNull(frame);
            if (frame.Step != step || frame.AtomCount != AtomCount)
                throw new ArgumentException($"The frame of step {frame.Step} with {frame.AtomCount} atoms does not fit step {step} with {AtomCount} atoms.", nameof(frame));
            ConfigurationFrame[]? table = null;
            if (count == frames.Length)
            {
                table = new ConfigurationFrame[(int)Math.Min(Capacity, 2L * frames.Length)];
                Array.Copy(frames, table, count);
            }
            return new(step, frame, table, count + 1, stride, generation);
        }
        // 上限を超える次のフレーム k = (K + 1)q: k が 2q の倍数のフレームだけを新しい表に残す (K が偶数なので、この歩は残らない)
        if (frame is not null) throw new ArgumentException($"The frame of step {step} is not kept; the configurations are thinned at this step.", nameof(frame));
        var wider = checked(2 * stride);
        if (k % wider == 0) throw new InvalidOperationException($"Step {step} would be kept after thinning to every {wider} steps ({count} of {Capacity} frames).");
        var thinned = new ConfigurationFrame[Capacity];
        var kept = 0;
        for (var i = 0; i < count; i++)
            if ((frames[i].Step - BaseStep) % wider == 0) thinned[kept++] = frames[i];
        return new(step, null, thinned, kept, wider, generation + 1);
    }

    /// <summary>261217Cl 追加: <see cref="Prepare"/> の結果を確定する (例外を出さない。同じ歩の Prepare の直後に 1 回だけ)。確定の前の窓を <see cref="ViewThrough"/> 用に残す</summary>
    public void Commit(in ConfigurationAppend append)
    {
        previous = View;
        if (append.Table is not null) frames = append.Table;
        if (append.Frame is not null) frames[append.Count - 1] = append.Frame;
        (count, stride, generation, throughStep) = (append.Count, append.Stride, append.Generation, append.Step);
    }
}
