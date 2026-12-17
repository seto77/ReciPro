namespace ReciPro.Atomistics.Export;

/// <summary>261217Cl 追加 (A2a-2): 公開した 2 つのファイル (完全なパス)・extxyz の書き出しの結果・JSON のバイト数・作成の時刻 (UTC)</summary>
internal sealed record TrajectoryExportPublished(string ExtxyzPath, string ManifestPath, ExtxyzWriteResult Extxyz, long ManifestBytes, DateTime CreatedUtc);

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
}

/// <summary>261217Cl 追加 (A2a-2、設計書 §8.12「A2」の 2 ファイルの公開、codex2 I48-D D260・I48-P P234・I49-D §5): extxyz と付属 JSON を 2 つのファイルとして公開する。
/// 書式の処理 (<see cref="ExtxyzWriter"/>・<see cref="TrajectoryManifestWriter"/>) は Stream へ書き、ここはファイル名・一時ファイル・公開・取り消し・片付けだけを持つ。
/// 手順: 書くフレームが無ければ何も作らずに InvalidOperationException → どちらかの名前が既にあれば何も作らずに IOException (上書きしない。V3 の保存の画面で作者に問う) →
/// それぞれの公開先と同じフォルダに自分専用の一時ファイル (新規に作る) へ extxyz・JSON の順に書き、記憶装置まで出して閉じる (Flush・Dispose の失敗も公開の失敗) →
/// 公開の直前に取り消しを確かめる → extxyz・JSON の順に名前を変える (移動先があれば上書きせずに失敗)。公開の途中で取り消しは見ない。
/// 失敗・取り消しでは、自分が作った一時ファイルと、自分が公開した extxyz (JSON の公開に失敗したとき) だけを消して、元の例外を出す (片付けの I/O の失敗は元の例外を隠さない)。
/// 2 つの名前の変更の間に、extxyz だけが見える短い時間がある (付属 JSON の無い extxyz は照合なしの単独の読み込みになる)</summary>
internal static class TrajectoryExportFiles
{
    /// <summary>261217Cl 追加: layout を extxyzPath と manifestPath (違うパス) に公開する。createdUtc は JSON の作成の時刻 (null なら書き終えた時の UTC)。
    /// files は試験が失敗を差し込むため (null なら実際のファイル)</summary>
    public static TrajectoryExportPublished Publish(TrajectoryExportLayout layout, string extxyzPath, string manifestPath, DateTimeOffset? createdUtc = null,
        CancellationToken cancellation = default, TrajectoryFileOperations? files = null)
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
        var temporary = new List<string>();
        string? published = null;
        try
        {
            var extxyzTemporary = Temporary(extxyz);
            var result = WriteFile(files, extxyzTemporary, temporary, s => ExtxyzWriter.Write(s, layout, cancellation));
            var created = (createdUtc ?? DateTimeOffset.UtcNow).UtcDateTime;
            var manifestTemporary = Temporary(manifest);
            var manifestBytes = WriteFile(files, manifestTemporary, temporary, s => TrajectoryManifestWriter.Write(s, layout, result, created, Path.GetFileName(extxyz)));
            cancellation.ThrowIfCancellationRequested();
            files.Move(extxyzTemporary, extxyz);
            temporary.Remove(extxyzTemporary);
            published = extxyz;
            files.Move(manifestTemporary, manifest);
            temporary.Remove(manifestTemporary);
            return new TrajectoryExportPublished(extxyz, manifest, result, manifestBytes, created);
        }
        catch
        {
            foreach (var path in temporary) TryDelete(files, path);
            if (published is not null) TryDelete(files, published);
            throw;
        }
    }

    /// <summary>261217Cl 追加: 2 つのファイルを照合する (<see cref="TrajectoryPairVerifier.Verify"/>)</summary>
    public static TrajectoryManifest Verify(string extxyzPath, string manifestPath, ExtxyzReadLimits? limits = null, CancellationToken cancellation = default)
    {
        using var extxyz = new FileStream(extxyzPath, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 16);
        using var manifest = new FileStream(manifestPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        return TrajectoryPairVerifier.Verify(extxyz, manifest, limits, cancellation);
    }

    /// <summary>公開先と同じフォルダの自分専用の一時ファイルの名前 (隠しの印の . で始め、公開先の名前と乱数を含める)</summary>
    static string Temporary(string target) => Path.Combine(Path.GetDirectoryName(target)!, $".{Path.GetFileName(target)}.{Guid.NewGuid():N}.tmp");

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

    static void TryDelete(TrajectoryFileOperations files, string path)
    {
        try
        {
            files.Delete(path);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }
    }
}
