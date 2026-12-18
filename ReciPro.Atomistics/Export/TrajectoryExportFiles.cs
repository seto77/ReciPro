//using System.Security.Cryptography; // 261217Cl 変更前 (I52): 中身の確認 (SHA-256) を使わない

namespace ReciPro.Atomistics.Export;

/// <summary>261217Cl 追加 (A2a-2): 公開した 2 つのファイル (完全なパス)・extxyz の書き出しの結果・JSON のバイト数・作成の時刻 (UTC)</summary>
internal sealed record TrajectoryExportPublished(string ExtxyzPath, string ManifestPath, ExtxyzWriteResult Extxyz, long ManifestBytes, DateTime CreatedUtc);

/// <summary>261218Cl 追加 (V3a、codex2 I62-D D415): 保存の段階 (Writing = extxyz を書く・Manifest = 付属 JSON を書く・Publishing = 2 つの名前を変える・Done = 公開を終えた)</summary>
internal enum TrajectoryExportStage
{
    Writing,
    Manifest,
    Publishing,
    Done,
    /// <summary>261218Cl 追加 (V3b、I69-D D475): 読み込みの段階。Reading = 2 つのファイルを照合しながら読む</summary>
    Reading,
    /// <summary>261218Cl 追加 (V3b): 読んだ配置から再生の表とグラフの値を用意する (<see cref="Presentation.SavedRun.Create"/>)</summary>
    Preparing,
}

/// <summary>261218Cl 追加 (V3a、codex2 I62-D D415): 保存の進み具合 (書き手のスレッドが書き、窓のタイマーが読む。どのスレッドからも読める)。
/// Frames は書き終えたフレームの数 (extxyz の書き手が 1 枚ごとに上げる)、Stage は段階。失敗・取り消しでは最後の値のまま (結果は Publish の例外で分かる)</summary>
internal sealed class TrajectoryExportProgress
{
    long frames;
    int stage;
    long total; // 261218Cl 追加 (V3b)

    /// <summary>261218Cl 追加</summary>
    public long Frames => Interlocked.Read(ref frames);

    /// <summary>261218Cl 追加</summary>
    public TrajectoryExportStage Stage => (TrajectoryExportStage)Volatile.Read(ref stage);

    /// <summary>261218Cl 追加: 書き終えたフレームの数を知らせる</summary>
    internal void ReportFrames(long count) => Interlocked.Exchange(ref frames, count);

    /// <summary>261218Cl 追加 (V3b): フレームの総数 (知らせる前は 0。読み込みでは付属 JSON を読んだ後に分かる)</summary>
    public long Total => Interlocked.Read(ref total);

    /// <summary>261218Cl 追加 (V3b)</summary>
    internal void ReportTotal(long count) => Interlocked.Exchange(ref total, count);

    /// <summary>261218Cl 追加: 段階を知らせる</summary>
    internal void Enter(TrajectoryExportStage value) => Volatile.Write(ref stage, (int)value);
}

/// <summary>261218Cl 追加 (V3b、設計書 §8.15、codex2 I62-D D416・P382): 照合と読み込みを 1 回で済ませた保存の組 (付属 JSON の値と、照合を通った全フレーム)</summary>
internal sealed record SavedTrajectory(string ExtxyzPath, string ManifestPath, TrajectoryManifest Manifest, IReadOnlyList<ExtxyzFrame> Frames);

/// <summary>261217Cl 追加 (A2a-2): 公開が使うファイルの操作 (試験は派生して失敗を差し込む)。既定は実際のファイル</summary>
internal class TrajectoryFileOperations
{
    /// <summary>261217Cl 追加: 実際のファイル</summary>
    public static TrajectoryFileOperations Default { get; } = new();

    /// <summary>261217Cl 追加: path の名前のファイルかフォルダがある</summary>
    public virtual bool Exists(string path) => File.Exists(path) || Directory.Exists(path);

    /// <summary>261217Cl 追加: 新しいファイルを作って書く (あれば IOException)</summary>
    public virtual Stream CreateNew(string path) => new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 1 << 16);

    /// <summary>261217Cl 追加: 書いた内容を記憶装置まで出す</summary>
    public virtual void Flush(Stream stream)
    {
        if (stream is FileStream file) file.Flush(flushToDisk: true);
        else stream.Flush();
    }

    /// <summary>261217Cl 追加: 名前を変える (移動先があれば上書きせずに IOException)</summary>
    public virtual void Move(string from, string to) => File.Move(from, to, overwrite: false);

    /// <summary>261217Cl 追加: 消す (無ければ何もしない)</summary>
    public virtual void Delete(string path) => File.Delete(path);

    // 261217Cl 変更前 (I52-D D299・I52-P P255): 取り下げを使わないので中身の確認も使わない
//    /// <summary>261217Cl 追加 (I51-D D288・I51-P P250): path の中身が bytes バイトで、SHA-256 が sha256 か</summary>
//    public virtual bool HasContent(string path, long bytes, byte[] sha256)
//    {
//        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 16);
//        return stream.Length == bytes && SHA256.HashData(stream).AsSpan().SequenceEqual(sha256);
//    }
}

/// <summary>261217Cl 追加 (A2a-2、設計書 §8.12「A2」の 2 ファイルの公開、codex2 I48-D D260・I48-P P234・I49-D §5): extxyz と付属 JSON を 2 つのファイルとして公開する。
/// 書式の処理 (<see cref="ExtxyzWriter"/>・<see cref="TrajectoryManifestWriter"/>) は Stream へ書き、ここはファイル名・一時ファイル・公開・取り消し・片付けだけを持つ。
/// 手順: 書くフレームが無ければ何も作らずに InvalidOperationException → どちらかの名前が既にあれば何も作らずに IOException (上書きしない。V3 の保存の画面で作者に問う) →
/// それぞれの公開先と同じフォルダに自分専用の一時ファイル (新規に作る) へ extxyz・JSON の順に書き、記憶装置まで出して閉じる (Flush・Dispose の失敗も公開の失敗) →
/// 公開の直前に取り消しを確かめる → extxyz・JSON の順に名前を変える (移動先があれば上書きせずに失敗)。公開の途中で取り消しは見ない。
/// 失敗・取り消しでは、自分が作った一時ファイルだけを消して、元の例外を出す (片付けの I/O の失敗は元の例外を隠さない)。
/// 2 つの名前の変更の間に、extxyz だけが見える短い時間がある (付属 JSON の無い extxyz は照合なしの単独の読み込みになる)。
/// 261217Cl 変更 (I52-D D299・I52-P P255): 公開した extxyz は消さない。名前でも中身 (長さと SHA-256) でも自分のファイルとは確かめられない
/// (同じ layout で別に公開した同じ中身のファイルを消しうる。ハンドルで消す手段は純 .NET に無い)。JSON の公開に失敗したら、公開した extxyz は残し、
/// 消せなかった一時ファイルとともに元の例外の Data[<see cref="LeftPathsKey"/>] (string[]) で知らせる (呼び手が利用者に示して扱いを決める)。
/// 自分専用の一時ファイルの名前 (乱数を含む) を外の処理が変える・入れ替える場合は保証しない (自分が作ったと思って消しうる)。
//261217Cl 変更前 (I52): 「公開した extxyz は名前だけを根拠に消さない。自分専用の名前へ移してから中身 (長さと SHA-256) を確かめ、自分のものなら消し、違えば元の名前へ戻す」(I51-D D288・I51-P P250)
/// 記憶装置へ出すのはファイルの中身だけで、名前の変更 (フォルダの項目) の永続性は保証しない。一時ファイルの名前は公開先の名前の先頭 64 文字まで (I51-D D296)</summary>
internal static class TrajectoryExportFiles
{
    /// <summary>261217Cl 追加 (I51-D D288): 片付けで消せなかった・戻せなかったパス (string[]) を載せる、元の例外の Data のキー。
    /// 261217Cl 変更 (I52-D D299・I52-P P255): 消せなかった一時ファイルと、JSON の公開に失敗したときに残した (消さない) 公開済みの extxyz。
    /// 261217Cl 追加 (I53-D D304・I53-P P259): 載せるのは公開・片付けを試みた名前で、いまの存在・中身・所有者は保証しない (外の処理が移した・入れ替えた・
    /// 別の公開が同じ名前に組を置いた場合もある)。呼び手はこの一覧を根拠に自動で消さない (利用者に示す)</summary>
    public const string LeftPathsKey = "ReciPro.Atomistics.Export.LeftPaths";

    /// <summary>261217Cl 追加: layout を extxyzPath と manifestPath (違うパス) に公開する。createdUtc は JSON の作成の時刻 (null なら書き終えた時の UTC)。
    /// files は試験が失敗を差し込むため (null なら実際のファイル)。261218Cl 追加 (V3a、I62-D D415): progress に書いたフレームの数と段階を知らせる (null なら知らせない)</summary>
    //public static TrajectoryExportPublished Publish(TrajectoryExportLayout layout, string extxyzPath, string manifestPath, DateTimeOffset? createdUtc = null,
    //    CancellationToken cancellation = default, TrajectoryFileOperations? files = null) // 261218Cl 変更前 (V3a)
    public static TrajectoryExportPublished Publish(TrajectoryExportLayout layout, string extxyzPath, string manifestPath, DateTimeOffset? createdUtc = null,
        CancellationToken cancellation = default, TrajectoryFileOperations? files = null, TrajectoryExportProgress? progress = null)
    {
        ArgumentNullException.ThrowIfNull(layout);
        ArgumentException.ThrowIfNullOrEmpty(extxyzPath);
        ArgumentException.ThrowIfNullOrEmpty(manifestPath);
        if (layout.EmptyReason != TrajectoryEmptyReason.None) throw new InvalidOperationException($"There is no frame to write ({layout.EmptyReason}).");
        var (extxyz, manifest) = (Path.GetFullPath(extxyzPath), Path.GetFullPath(manifestPath));
        if (string.Equals(extxyz, manifest, StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("The extxyz and the manifest need different paths.", nameof(manifestPath));
        files ??= TrajectoryFileOperations.Default;
        foreach (var path in (string[])[extxyz, manifest])
            if (files.Exists(path)) throw new IOException($"'{path}' already exists; the export does not overwrite it.");
        cancellation.ThrowIfCancellationRequested();
        //var temporary = new List<string>(); // 261217Cl 変更前 (I51)
        //string? published = null; // 261217Cl 変更前 (I51)
        // 261217Cl 変更 (I51-D D288・D295): 片付けの一覧は先に容量を確保し (作った直後の Add で確保に失敗しない)、公開した extxyz は中身を確かめて取り下げる
        // 261217Cl 変更 (I52-D D299・I53-D D305): 取り下げはやめた。公開した extxyz は消さずに left で知らせる
        var (temporary, left) = (new List<string>(2), new List<string>(4));
        string? publishedExtxyz = null;
        ExtxyzWriteResult? result = null;
        try
        {
            var extxyzTemporary = Temporary(extxyz);
            //result = WriteFile(files, extxyzTemporary, temporary, s => ExtxyzWriter.Write(s, layout, cancellation)); // 261218Cl 変更前 (V3a)
            progress?.Enter(TrajectoryExportStage.Writing);
            result = WriteFile(files, extxyzTemporary, temporary, s => ExtxyzWriter.Write(s, layout, cancellation, progress));
            progress?.Enter(TrajectoryExportStage.Manifest);
            var created = (createdUtc ?? DateTimeOffset.UtcNow).UtcDateTime;
            var manifestTemporary = Temporary(manifest);
            var extxyzResult = result;
            //var manifestBytes = WriteFile(files, manifestTemporary, temporary, s => TrajectoryManifestWriter.Write(s, layout, result, created, Path.GetFileName(extxyz))); // 261217Cl 変更前 (I51)
            var manifestBytes = WriteFile(files, manifestTemporary, temporary, s => TrajectoryManifestWriter.Write(s, layout, extxyzResult, created, Path.GetFileName(extxyz), cancellation));
            var published = new TrajectoryExportPublished(extxyz, manifest, result, manifestBytes, created); // 261217Cl 追加 (I51-D D295): 確定の後に確保しない
            cancellation.ThrowIfCancellationRequested();
            progress?.Enter(TrajectoryExportStage.Publishing); // 261218Cl 追加 (V3a): ここから先は取り消しを見ない
            files.Move(extxyzTemporary, extxyz);
            temporary.Remove(extxyzTemporary);
            publishedExtxyz = extxyz;
            files.Move(manifestTemporary, manifest);
            temporary.Remove(manifestTemporary);
            progress?.Enter(TrajectoryExportStage.Done); // 261218Cl 追加 (V3a)
            //return new TrajectoryExportPublished(extxyz, manifest, result, manifestBytes, created); // 261217Cl 変更前 (I51)
            return published;
        }
        catch (Exception e)
        {
            //foreach (var path in temporary) TryDelete(files, path); // 261217Cl 変更前 (I51)
            //if (published is not null) TryDelete(files, published); // 261217Cl 変更前 (I51)
            foreach (var path in temporary)
                if (!TryDelete(files, path)) left.Add(path);
            //if (publishedExtxyz is not null) Withdraw(files, publishedExtxyz, result!, left); // 261217Cl 変更前 (I52)
            if (publishedExtxyz is not null) left.Add(publishedExtxyz); // 261217Cl 変更 (I52-D D299・I52-P P255): 消さずに知らせる
            if (left.Count > 0)
            {
                try
                {
                    e.Data[LeftPathsKey] = left.ToArray();
                }
                catch (Exception)
                {
                }
            }
            throw;
        }
    }

    // 261217Cl 変更前 (I52-D D299・I52-P P255): 取り下げは使わない (公開した extxyz は消さずに知らせる)
//    /// <summary>261217Cl 追加 (I51-D D288・I51-P P250): 公開した extxyz を取り下げる。自分専用の名前へ移してから中身 (長さと SHA-256) を確かめ、自分のものなら消し、
//    /// 違えば元の名前へ戻す (上書きしない)。移せない・確かめられない・消せない・戻せないものは left に足す</summary>
//    static void Withdraw(TrajectoryFileOperations files, string published, ExtxyzWriteResult result, List<string> left)
//    {
//        var aside = Temporary(published);
//        try
//        {
//            files.Move(published, aside);
//        }
//        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
//        {
//            left.Add(published);
//            return;
//        }
//        bool ours;
//        try
//        {
//            ours = files.HasContent(aside, result.Bytes, result.Sha256);
//        }
//        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
//        {
//            left.Add(aside);
//            return;
//        }
//        if (ours)
//        {
//            if (!TryDelete(files, aside)) left.Add(aside);
//            return;
//        }
//        try
//        {
//            files.Move(aside, published);
//        }
//        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
//        {
//            left.Add(aside);
//        }
//    }

    /// <summary>261217Cl 追加: 2 つのファイルを照合する (<see cref="TrajectoryPairVerifier.Verify"/>)。261217Cl 変更 (I51-D D293): JSON の大きさの上限を渡せる</summary>
    //public static TrajectoryManifest Verify(string extxyzPath, string manifestPath, ExtxyzReadLimits? limits = null, CancellationToken cancellation = default) // 261217Cl 変更前 (I51)
    public static TrajectoryManifest Verify(string extxyzPath, string manifestPath, ExtxyzReadLimits? limits = null, CancellationToken cancellation = default,
        int maxManifestBytes = TrajectoryManifestReader.DefaultMaxBytes)
    {
        using var extxyz = new FileStream(extxyzPath, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 16);
        using var manifest = new FileStream(manifestPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        //return TrajectoryPairVerifier.Verify(extxyz, manifest, limits, cancellation); // 261217Cl 変更前 (I51)
        return TrajectoryPairVerifier.Verify(extxyz, manifest, limits, cancellation, maxManifestBytes);
    }

    /// <summary>261218Cl 追加 (V3b、I62-D D416・P382): 2 つのファイルを照合しながら全フレームを読む (照合した後にパスから開き直さない)。どちらも FileShare.Read で開き、
    /// 付属 JSON → extxyz の順に読む。照合・形式・上限の失敗は Verify と同じ例外で、何も返さない。progress に照合を通ったフレームの数と総数を知らせる</summary>
    public static SavedTrajectory Load(string extxyzPath, string manifestPath, ExtxyzReadLimits? limits = null, CancellationToken cancellation = default,
        int maxManifestBytes = TrajectoryManifestReader.DefaultMaxBytes, TrajectoryExportProgress? progress = null)
    {
        var (extxyzFull, manifestFull) = (Path.GetFullPath(extxyzPath), Path.GetFullPath(manifestPath));
        using var extxyz = new FileStream(extxyzFull, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 16);
        using var manifest = new FileStream(manifestFull, FileMode.Open, FileAccess.Read, FileShare.Read);
        progress?.Enter(TrajectoryExportStage.Reading);
        var (m, frames) = TrajectoryPairVerifier.Read(extxyz, manifest, limits, cancellation, maxManifestBytes, progress);
        return new SavedTrajectory(extxyzFull, manifestFull, m, frames);
    }

    /// <summary>公開先と同じフォルダの自分専用の一時ファイルの名前 (隠しの印の . で始め、公開先の名前と乱数を含める)。
    /// 261217Cl 変更 (I51-D D296): 公開先の名前は先頭 64 文字まで (長い名前に 38 文字を足すと、名前の長さの上限 255 を超えた)</summary>
    //static string Temporary(string target) => Path.Combine(Path.GetDirectoryName(target)!, $".{Path.GetFileName(target)}.{Guid.NewGuid():N}.tmp"); // 261217Cl 変更前 (I51)
    static string Temporary(string target)
    {
        var name = Path.GetFileName(target);
        if (name.Length > 64) name = name[..(char.IsHighSurrogate(name[63]) ? 63 : 64)];
        return Path.Combine(Path.GetDirectoryName(target)!, $".{name}.{Guid.NewGuid():N}.tmp");
    }

    /// <summary>新しいファイルを作って write で書き、記憶装置まで出して閉じる (作れたら temporary に足す。書く・出す・閉じるのどの失敗も例外)</summary>
    static T WriteFile<T>(TrajectoryFileOperations files, string path, List<string> temporary, Func<Stream, T> write)
    {
        var stream = files.CreateNew(path);
        temporary.Add(path);
        T value;
        try
        {
            value = write(stream);
            files.Flush(stream);
        }
        catch
        {
            try
            {
                stream.Dispose();
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
            }
            throw;
        }
        stream.Dispose();
        return value;
    }

    /// <summary>261217Cl 変更 (I51-D D288): 消せたかを返す</summary>
    //static void TryDelete(TrajectoryFileOperations files, string path) // 261217Cl 変更前 (I51)
    static bool TryDelete(TrajectoryFileOperations files, string path)
    {
        try
        {
            files.Delete(path);
            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }
}
