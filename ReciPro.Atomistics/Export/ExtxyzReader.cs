using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using ReciPro.Atomistics.Dynamics;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Export;

/// <summary>261217Cl 追加 (A2a-1、codex2 I48-D D263): 自己形式の extxyz の破損 (書式・値・整合の誤り)。
/// 261217Cl 変更 (I49-D D277・I49-P P242): Line は誤りのある行 (1 始まり。行が足りないときは、来るはずだった次の行)、Frame は読んでいたフレームの番号 (0 から = rp_frame の期待値)
/// (変更前は「行は 0 がファイル全体、Frame は分からなければ null」で、行を読む段の誤りはフレームを失い、帯の外の原子はフレームの最後の行を指していた)。
/// I/O の例外・アクセスの拒否・取り消しはこの型にしない (そのまま出る)。
/// 261217Cl 追加 (A2a-2、codex2 I50-D D285): ExceedsLimit は読み手の上限 (<see cref="ExtxyzReadLimits"/>) を超えた (ファイルは正しくても読まない) ことを示す
/// (正常な 4 原子・140,001 枚のファイルは全部を持つ読み手の注釈の予算を超える。照合と画面で破損と区別する)</summary>
//internal sealed class ExtxyzFormatException(string reason, long line, long? frame) // 261217Cl 変更前 (A2a-2)
internal sealed class ExtxyzFormatException(string reason, long line, long? frame, bool exceedsLimit = false)
    : FormatException(frame is { } f ? $"Line {line}, frame {f}: {reason}" : $"Line {line}: {reason}")
{
    /// <summary>261217Cl 追加 (A2a-2、I50-D D285): 上限を超えた (破損とは限らない)</summary>
    public bool ExceedsLimit { get; } = exceedsLimit;

    /// <summary>261217Cl 追加</summary>
    public string Reason { get; } = reason;

    /// <summary>261217Cl 追加</summary>
    public long Line { get; } = line;

    /// <summary>261217Cl 追加</summary>
    public long? Frame { get; } = frame;
}

/// <summary>261217Cl 追加 (A2a-1、I48-D D261): 読み手の上限 (宣言を信じて確保しないために、先に検査する)。MaxAtoms は 1 フレームの原子数、MaxFrames は宣言のフレーム数、
/// MaxRetainedBytes は全フレームを持つ読み手 (<see cref="ExtxyzReader.Read"/>) が持つ原本の総量 (フレーム数 × (36N + 80))、MaxCommentBytes・MaxAtomLineBytes は 1 行の長さ (改行を除く)。
/// 261217Cl 追加 (codex2 I49-D D273・I49-P P238): MaxCommentKeys は 1 つの注釈の行のキーの数 (正常なフレームは 26 まで)、MaxRetainedCommentBytes は全フレームを持つ読み手が持つ注釈の
/// 量 (注釈の行のバイト数の和。各フレームのキーと値の辞書の実際のメモリはその数倍で、配置の原本の予算とは別)。
/// 261217Cl 追加 (I49-D D284): 長さ・数の和が溢れない範囲に限る (原子 2²⁸・フレーム Array.MaxLength・行 2²⁴ バイトまで)</summary>
internal sealed record ExtxyzReadLimits
{
    /// <summary>261217Cl 追加: 既定 = 2²⁰ 原子・2²⁰ フレーム・1 GiB・注釈の行 64 KiB・原子の行 1 KiB (標準の 500 原子・2,001 フレームは原本 36 MB)</summary>
    //public ExtxyzReadLimits(int maxAtoms = 1 << 20, long maxFrames = 1 << 20, long maxRetainedBytes = 1L << 30, int maxCommentBytes = 1 << 16, int maxAtomLineBytes = 1 << 10) // 261217Cl 変更前 (I49)
    /// <remarks>261217Cl 変更 (I49): 注釈のキーの数 (既定 64) と保持する注釈の量 (既定 64 MiB) を足した</remarks>
    public ExtxyzReadLimits(int maxAtoms = 1 << 20, long maxFrames = 1 << 20, long maxRetainedBytes = 1L << 30, int maxCommentBytes = 1 << 16, int maxAtomLineBytes = 1 << 10,
        int maxCommentKeys = 64, long maxRetainedCommentBytes = 1L << 26)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(maxAtoms, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxFrames, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxRetainedBytes, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxCommentBytes, 64);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxAtomLineBytes, 64);
        // 261217Cl 追加 (I49-D D273・D284)
        ArgumentOutOfRangeException.ThrowIfGreaterThan(maxAtoms, 1 << 28);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(maxFrames, Array.MaxLength);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(maxCommentBytes, 1 << 24);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(maxAtomLineBytes, 1 << 24);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxCommentKeys, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxRetainedCommentBytes, 1);
        (MaxAtoms, MaxFrames, MaxRetainedBytes, MaxCommentBytes, MaxAtomLineBytes) = (maxAtoms, maxFrames, maxRetainedBytes, maxCommentBytes, maxAtomLineBytes);
        (MaxCommentKeys, MaxRetainedCommentBytes) = (maxCommentKeys, maxRetainedCommentBytes); // 261217Cl 追加 (I49)
    }

    /// <summary>261217Cl 追加 (I49-D D273)</summary>
    public int MaxCommentKeys { get; }

    /// <summary>261217Cl 追加 (I49-D D273・I49-P P238)</summary>
    public long MaxRetainedCommentBytes { get; }

    /// <summary>261217Cl 追加</summary>
    public int MaxAtoms { get; }

    /// <summary>261217Cl 追加</summary>
    public long MaxFrames { get; }

    /// <summary>261217Cl 追加</summary>
    public long MaxRetainedBytes { get; }

    /// <summary>261217Cl 追加</summary>
    public int MaxCommentBytes { get; }

    /// <summary>261217Cl 追加</summary>
    public int MaxAtomLineBytes { get; }
}

/// <summary>261217Cl 追加 (A2a-1): フレームに付いた同じ歩の熱力学量 (全系。eV・K・eV/Å³)</summary>
internal sealed record ExtxyzThermodynamics(double PotentialEv, double KineticEv, double TotalEv, double TemperatureK, double? PressureEvPerA3);

/// <summary>261217Cl 追加 (A2a-1): 読んだ 1 フレーム。Configuration は ID の順 (添字 = ID − 1) の配置 (書いたときの H・位置・像・歩とビットで同じ)。
/// 歩 0 (initial) は Segment・SegmentBaseStep・Stride・目標が null。Keys は注釈の行の全部のキーと値 (書いたままの文字列)</summary>
internal sealed record ExtxyzFrame(long Index, ConfigurationFrame Configuration, double TimeFs, RunSegment? Segment, long? SegmentBaseStep, long? Stride,
    double? TargetTemperatureK, double? TargetPressureEvPerA3, ExtxyzThermodynamics? Thermodynamics, IReadOnlyDictionary<string, string> Keys);

/// <summary>261217Cl 追加 (A2a-1): 全フレームを読んだ軌跡。Species・Masses は ID の順 (質量の列が無ければ Masses は null)</summary>
internal sealed record ExtxyzTrajectory(Guid RunId, Guid ExportId, int AtomCount, double TimeStepFs, IReadOnlyList<string> Species, IReadOnlyList<double>? Masses,
    IReadOnlyList<ExtxyzFrame> Frames);

/// <summary>261217Cl 追加 (A2a-1、設計書 §8.12「A2」、codex2 I48-D D261〜D263・D271・I48-P P226・P232): ReciPro が書いた extxyz (<see cref="ExtxyzWriter"/>、rp_version = 1) を
/// 1 フレームずつ厳密に読んで検査する (外部の軌跡の一般の読み込みは A2b)。行は長さの上限つきでバイトから読み (印字できる ASCII と LF だけ。CR・タブ・非 ASCII は拒む)、
/// 原子数・フレーム数・行の長さを確保の前に上限で検査する。破損は <see cref="ExtxyzFormatException"/> (読めたところまでを正常な結果として返さない)。
/// 検査: 版・rp_run と rp_export が全フレームで同じ・rp_frame が 0 から連続し rp_frame_count と一致 (途中の EOF・フレームの境目での切断も)・キーの重複・未知の rp_ キー・
/// Properties が全フレームで同じで species:S:1・pos:R:3・id:I:1・map_shift:I:3 (masses:R:1 は任意。未知の列は型 S・R・I・L と幅を検査して読み飛ばす)・列の重複・
/// ID が 1〜N の完全な集合 (行の順が違えば ID の順に戻す)・元素と質量は ID ごとに全フレームで同じ・Lattice は 9 つの有限数で <see cref="Cell.Create"/> が受ける・
/// 位置は有限で分率が積分器の折り返しの帯 [−η, 1 + η] の中 (<see cref="EnsembleStepper.WrapBand"/>。折り返し直さない)・像は int・Step は増加・Time = Step × rp_dt_fs (ビットで)・
/// 歩 0 は先頭だけ・区間は順に 1 回ずつで、同じ区間の b・q・目標は同じ、歩は b + q, b + 2q, … と続く・熱力学は 4 つそろって有限、K・T ≥ 0、total = K + U (ビットで)。
/// 数値は InvariantCulture。読み手は値を正規化しない (位置・像・H は書いたまま)。
/// 261217Cl 追加 (codex2 I49-D D273〜D283・I49-P P236〜P242): 注釈のキーの数と保持する注釈の量の上限・版を未知の rp_ キーより先に・rp_run と rp_export は小文字の D 形式そのままで空でない・
/// 列の名前は ASE の形 (英字か _ で始まり英数字・_・-) で、ASE が元素や位置として読む Z・numbers・symbols・positions は拒む (未知の列の値は型も有限性も検査しない)・
/// 帯は原子の行ごと・続く物理区間の境目で前の区間の最後のフレームが欠けない (b − 前の歩 < 前の間隔)・低温の 2 区間・高温の 2 区間の熱浴の目標と全区間の目標外圧は同じ
/// (v1 = 標準の加熱実験)・原子の作業配列は最初の注釈を全部検査してから確保する・例外の後は使えない</summary>
internal sealed class ExtxyzFrameReader
{
    static readonly HashSet<string> knownKeys =
    [
        "Lattice", "Properties", "pbc", "Time", "Step", "energy", "rp_version", "rp_run", "rp_export", "rp_frame", "rp_frame_count", "rp_kind", "rp_role", "rp_segment",
        "rp_segment_base", "rp_stride", "rp_dt_fs", "rp_pos_unit", "rp_time_unit", "rp_wrapped", "rp_target_K", "rp_target_eVA3", "rp_kinetic_eV", "rp_total_eV", "rp_temp_K",
        "rp_pressure_eVA3",
    ];

    static readonly string[] segmentNames = [ExtxyzWriter.InitialSegmentName, .. Enum.GetValues<RunSegment>().Select(ExtxyzWriter.SegmentName)];

    readonly LineReader lines;
    readonly ExtxyzReadLimits limits;
    readonly bool retaining;
    long index;
    // 最初のフレームで決まる値
    int atomCount;
    long frameCount;
    Guid runId, exportId;
    double timeStep;
    string properties = "";
    Column[] columns = [];
    int tokensPerAtom;
    Range[] ranges = [];
    string[] species = [];
    double[]? masses;
    double[] x = [], y = [], z = [];
    int[] ix = [], iy = [], iz = [];
    bool[] seen = [];
    // 直前のフレーム
    long previousStep = -1;
    int previousRank = -1;
    long previousBase, previousStride;
    double previousTargetK, previousTargetP;
    // 261217Cl 追加 (I49)
    double? lowTargetK, highTargetK, targetPressure; // I49-P P240: 区間をまたいで同じ目標
    Matrix3d rowInverse; // I49-D D277: 原子の行ごとの帯の検査 (フレームに 1 回作る)
    double rowBand;
    long retainedCommentBytes; // I49-D D273
    bool broken; // I49-D D283

    /// <summary>261217Cl 追加: retaining は全フレームを持つ読み手か (最初のフレームの宣言で、フレーム数 × (36N + 80) を <see cref="ExtxyzReadLimits.MaxRetainedBytes"/> で検査する)</summary>
    public ExtxyzFrameReader(Stream input, ExtxyzReadLimits? limits = null, bool retaining = false)
    {
        ArgumentNullException.ThrowIfNull(input);
        this.limits = limits ?? new ExtxyzReadLimits();
        this.retaining = retaining;
        //lines = new LineReader(input, Math.Max(this.limits.MaxCommentBytes, this.limits.MaxAtomLineBytes)); // 261217Cl 変更前 (I49)
        lines = new LineReader(input, Math.Max(this.limits.MaxCommentBytes, this.limits.MaxAtomLineBytes), this); // 261217Cl 変更 (I49-D D277): 行の誤りにフレームの番号を付ける
    }

    /// <summary>261217Cl 追加: 最初のフレームを読んだ後の値 (読む前は既定値)</summary>
    public int AtomCount => atomCount;

    /// <summary>261217Cl 追加</summary>
    public long DeclaredFrameCount => frameCount;

    /// <summary>261217Cl 追加</summary>
    public Guid RunId => runId;

    /// <summary>261217Cl 追加</summary>
    public Guid ExportId => exportId;

    /// <summary>261217Cl 追加</summary>
    public double TimeStepFs => timeStep;

    /// <summary>261217Cl 追加: ID の順の元素記号 (最初のフレームの後)。261217Cl 変更 (I49-D D283): 読み取り専用の包み (変更前は配列そのもので、外から書き換えると次のフレームの照合が変わった)</summary>
    //public IReadOnlyList<string> Species => species; // 261217Cl 変更前 (I49)
    public IReadOnlyList<string> Species => Array.AsReadOnly(species);

    /// <summary>261217Cl 追加: ID の順の質量 (質量の列が無ければ null)。261217Cl 変更 (I49-D D283): 読み取り専用の包み</summary>
    //public IReadOnlyList<double>? Masses => masses; // 261217Cl 変更前 (I49)
    public IReadOnlyList<double>? Masses => masses is null ? null : Array.AsReadOnly(masses);

    /// <summary>261217Cl 追加: 次のフレームを読んで検査する (true)。フレームの境目で EOF なら、読んだ数が宣言と一致することを確かめて false。破損は ExtxyzFormatException。
    /// 261217Cl 追加 (I49-D D283): 例外 (破損・I/O・取り消し) を出した後は使えない (次の呼び出しは InvalidOperationException。途中まで読んだ状態から続けて、正常な EOF を返さない)。
    /// 全部を検査するには false が返るまで読む (宣言の数を読んだところで止めない)</summary>
    public bool TryRead([NotNullWhen(true)] out ExtxyzFrame? frame, CancellationToken cancellation = default)
    {
        if (broken) throw new InvalidOperationException("The reader stopped at an exception and cannot read further.");
        try
        {
            return TryReadFrame(out frame, cancellation);
        }
        catch
        {
            broken = true;
            throw;
        }
    }

    //public bool TryRead([NotNullWhen(true)] out ExtxyzFrame? frame, CancellationToken cancellation = default) // 261217Cl 変更前 (I49: 本体を分けた)
    /// <summary>261217Cl 追加 (I49): <see cref="TryRead"/> の本体</summary>
    bool TryReadFrame([NotNullWhen(true)] out ExtxyzFrame? frame, CancellationToken cancellation)
    {
        frame = null;
        cancellation.ThrowIfCancellationRequested();
        if (!lines.TryRead(limits.MaxAtomLineBytes, out var countLine))
        {
            //if (index == 0) throw Error("The file has no frame."); // 261217Cl 変更前 (I49)
            //if (index != frameCount) throw Error($"The file ends after {index} of {frameCount} frames.");
            if (index == 0) throw Error("The file has no frame.", lines.LineNumber + 1); // 261217Cl 変更 (I49-D D277): 行が足りないときは来るはずだった行
            if (index != frameCount) throw Error($"The file ends after {index} of {frameCount} frames.", lines.LineNumber + 1);
            return false;
        }
        if (index > 0 && index >= frameCount) throw Error($"The file has more frames than the declared {frameCount}.");
        if (!int.TryParse(countLine, NumberStyles.None, CultureInfo.InvariantCulture, out var n) || n < 1)
            throw Error("The first line of a frame is not a positive atom count.");
        if (index == 0)
        {
            if (n > limits.MaxAtoms) throw Error($"The frame declares {n} atoms; at most {limits.MaxAtoms} are read.", limit: true); // 261217Cl 変更 (A2a-2、I50-D D285): 上限の印
        }
        else if (n != atomCount) throw Error($"The frame has {n} atoms; the first frame has {atomCount}.");
        //if (!lines.TryRead(limits.MaxCommentBytes, out var commentLine)) throw Error("The file ends before the comment line."); // 261217Cl 変更前 (I49)
        if (!lines.TryRead(limits.MaxCommentBytes, out var commentLine)) throw Error("The file ends before the comment line.", lines.LineNumber + 1);
        // 261217Cl 追加 (I49-D D273・I49-P P238): 全フレームを持つ読み手は、保持する注釈の量を注釈の行のバイト数の和で配置の原本と別に抑える
        if (retaining && (retainedCommentBytes += commentLine.Length) > limits.MaxRetainedCommentBytes)
            throw Error($"The comment lines kept so far exceed {limits.MaxRetainedCommentBytes} bytes.", limit: true); // 261217Cl 変更 (I50-D D285)
        var keys = ParseComment(commentLine);
        var header = Header(keys, n);
        var cell = header.Cell;
        // 261217Cl 追加 (I49-D D280): 原子の作業配列は最初の注釈を全部検査してから確保する (変更前は Header の中で、セル・歩・区間を検査する前)
        if (index == 0)
        {
            (species, x, y, z, ix, iy, iz, seen) = (new string[n], new double[n], new double[n], new double[n], new int[n], new int[n], new int[n], new bool[n]);
            if (columns.Any(c => c.Kind == ColumnKind.Masses)) masses = new double[n];
        }
        // 261217Cl 追加 (I49-D D277・I49-P P242): 折り返しの帯は原子の行ごとに検査する (例外がその行を指す)。逆行列と η はフレームに 1 回
        (rowInverse, rowBand) = (cell.InverseH, EnsembleStepper.WrapBand(cell));
        // 原子の行
        Array.Clear(seen);
        for (var row = 0; row < n; row++)
        {
            if (row > 0 && row % 4096 == 0) cancellation.ThrowIfCancellationRequested();
            //if (!lines.TryRead(limits.MaxAtomLineBytes, out var line)) throw Error($"The file ends after {row} of {n} atom lines."); // 261217Cl 変更前 (I49)
            if (!lines.TryRead(limits.MaxAtomLineBytes, out var line)) throw Error($"The file ends after {row} of {n} atom lines.", lines.LineNumber + 1);
            AtomRow(line);
        }
        //// 折り返しの帯 (積分器と同じ η と同じ分率の計算。折り返し直さない) // 261217Cl 変更前 (I49: 原子の行ごとに。AtomRow)
        //var band = EnsembleStepper.WrapBand(cell);
        //var inverse = cell.InverseH;
        //for (var i = 0; i < n; i++)
        //{
        //    var s = inverse * new Vec3d(x[i], y[i], z[i]);
        //    if (!(Inside(s.X) && Inside(s.Y) && Inside(s.Z)))
        //        throw Error($"Atom {i + 1} has fractional coordinates ({s.X}, {s.Y}, {s.Z}) outside the wrapped range [-{band}, 1 + {band}].");
        //}
        frame = new ExtxyzFrame(index, new ConfigurationFrame(header.Step, cell.H, x, y, z, ix, iy, iz), header.Time, header.Segment, header.Base, header.Stride,
            header.TargetK, header.TargetP, header.Thermodynamics, keys.AsReadOnly());
        index++;
        return true;

        //bool Inside(double s) => s >= -band && s <= 1 + band; // 261217Cl 変更前 (I49)
    }

    /// <summary>注釈の行の値を検査し、最初のフレームでは共通の値を決める (261217Cl 変更 I49-D D280: 作業の配列は TryRead が全部の検査の後に確保する)</summary>
    (Cell Cell, long Step, double Time, RunSegment? Segment, long? Base, long? Stride, double? TargetK, double? TargetP, ExtxyzThermodynamics? Thermodynamics) Header(
        Dictionary<string, string> keys, int n)
    {
        //foreach (var key in keys.Keys) // 261217Cl 変更前 (I49-D D282: 版を先に確かめる)
        //    if (key.StartsWith("rp_", StringComparison.Ordinal) && !knownKeys.Contains(key)) throw Error($"Unknown key {key} for rp_version {ExtxyzWriter.FormatVersion}.");
        string Required(string key) => keys.TryGetValue(key, out var v) ? v : throw Error($"The key {key} is missing.");
        void Expect(string key, string value)
        {
            if (Required(key) != value) throw Error($"{key} must be {value}, not {keys[key]}.");
        }
        long Long(string key) => long.TryParse(Required(key), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var v) ? v : throw Error($"{key} is not an integer.");
        double Finite(string key) => double.TryParse(Required(key), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) && double.IsFinite(v) ? v
            : throw Error($"{key} is not a finite number.");
        //Guid Id(string key) => Guid.TryParseExact(Required(key), "D", out var v) ? v : throw Error($"{key} is not a GUID in the D format."); // 261217Cl 変更前 (I49)
        // 261217Cl 変更 (I49-D D276・I49-P P241): 書き手が書く形 (小文字の D 形式) とそのまま同じ文字列で、空の Guid でない (TryParseExact は 0x・+・前後の空白も受けていた)
        Guid Id(string key) => Guid.TryParseExact(Required(key), "D", out var v) && v != Guid.Empty && v.ToString("D") == keys[key] ? v
            : throw Error($"{key} is not a non-empty GUID written in the lowercase D format.");

        Expect("rp_version", ExtxyzWriter.FormatVersion.ToString(CultureInfo.InvariantCulture));
        foreach (var key in keys.Keys) // 261217Cl 変更 (I49-D D282): 版の後に (未対応の版は版の誤りとして知らせる)
            if (key.StartsWith("rp_", StringComparison.Ordinal) && !knownKeys.Contains(key)) throw Error($"Unknown key {key} for rp_version {ExtxyzWriter.FormatVersion}.");
        var run = Id("rp_run");
        var export = Id("rp_export");
        if (Long("rp_frame") != index) throw Error($"rp_frame is {keys["rp_frame"]}; the frame is number {index}.");
        var count = Long("rp_frame_count");
        Expect("rp_kind", "md");
        Expect("pbc", "T T T");
        Expect("rp_pos_unit", "A");
        Expect("rp_time_unit", "fs");
        Expect("rp_wrapped", "T");
        var dt = Finite("rp_dt_fs");
        var props = Required("Properties");
        if (index == 0)
        {
            //if (count < 1 || count > limits.MaxFrames) throw Error($"rp_frame_count {count} is outside 1 to {limits.MaxFrames}."); // 261217Cl 変更前 (A2a-2: 破損と上限を分けた)
            if (count < 1) throw Error($"rp_frame_count {count} is not positive.");
            if (count > limits.MaxFrames) throw Error($"rp_frame_count {count} is outside 1 to {limits.MaxFrames}.", limit: true); // 261217Cl 変更 (I50-D D285)
            if (retaining && (Int128)count * ConfigurationFrame.Bytes(n) > limits.MaxRetainedBytes)
                throw Error($"{count} frames of {n} atoms need {(Int128)count * ConfigurationFrame.Bytes(n)} bytes; at most {limits.MaxRetainedBytes} are kept.", limit: true); // 261217Cl 変更 (I50-D D285)
            if (!(dt > 0)) throw Error("rp_dt_fs must be positive.");
            (columns, tokensPerAtom) = ParseProperties(props);
            ranges = new Range[tokensPerAtom + 1];
            (atomCount, frameCount, runId, exportId, timeStep, properties) = (n, count, run, export, dt, props);
            //(species, x, y, z, ix, iy, iz, seen) = (new string[n], new double[n], new double[n], new double[n], new int[n], new int[n], new int[n], new bool[n]); // 261217Cl 変更前 (I49-D D280: TryRead へ)
            //if (columns.Any(c => c.Kind == ColumnKind.Masses)) masses = new double[n];
        }
        else
        {
            if (run != runId || export != exportId) throw Error("rp_run or rp_export differs from the first frame.");
            if (count != frameCount) throw Error($"rp_frame_count {count} differs from the first frame ({frameCount}).");
            if (BitConverter.DoubleToInt64Bits(dt) != BitConverter.DoubleToInt64Bits(timeStep)) throw Error($"rp_dt_fs {dt} differs from the first frame ({timeStep}).");
            if (props != properties) throw Error("Properties differs from the first frame.");
        }

        // セル (列が a・b・c)
        var lattice = Required("Lattice").Split(' ');
        if (lattice.Length != 9) throw Error($"Lattice has {lattice.Length} numbers, not 9.");
        var l = new double[9];
        for (var i = 0; i < 9; i++)
            if (!double.TryParse(lattice[i], NumberStyles.Float, CultureInfo.InvariantCulture, out l[i]) || !double.IsFinite(l[i])) throw Error($"Lattice number {i + 1} is not finite.");
        Cell cell;
        try
        {
            cell = Cell.Create(Matrix3d.FromColumns(new(l[0], l[1], l[2]), new(l[3], l[4], l[5]), new(l[6], l[7], l[8])));
        }
        catch (ArgumentException e)
        {
            throw Error($"Lattice is not a valid cell: {e.Message}");
        }

        // 歩と時刻
        var step = Long("Step");
        if (step < 0 || step <= previousStep) throw Error($"Step {step} does not follow step {previousStep}.");
        var time = Finite("Time");
        if (BitConverter.DoubleToInt64Bits(time) != BitConverter.DoubleToInt64Bits(step * dt)) throw Error($"Time {time} is not Step × rp_dt_fs = {step * dt}.");

        // 役割と区間
        var role = Required("rp_role");
        var segmentName = Required("rp_segment");
        var rank = Array.IndexOf(segmentNames, segmentName);
        if (rank < 0) throw Error($"rp_segment {segmentName} is unknown.");
        string[] thermoKeys = ["energy", "rp_kinetic_eV", "rp_total_eV", "rp_temp_K"];
        if (role == "initial")
        {
            if (rank != 0 || index != 0 || step != 0) throw Error("Only the first frame can be the initial configuration (rp_segment=initial, Step=0).");
            foreach (var key in (string[])["rp_segment_base", "rp_stride", "rp_target_K", "rp_target_eVA3", "rp_pressure_eVA3", .. thermoKeys])
                if (keys.ContainsKey(key)) throw Error($"The initial configuration has {key}.");
            (previousStep, previousRank) = (step, 0);
            return (cell, step, time, null, null, null, null, null, null);
        }
        if (role != "trajectory") throw Error($"rp_role {role} is unknown.");
        if (rank == 0) throw Error("A trajectory frame cannot be in the initial segment.");
        var segment = (RunSegment)(rank - 1);
        var b = Long("rp_segment_base");
        var q = Long("rp_stride");
        if (b < 0 || q < 1 || step <= b || (step - b) % q != 0) throw Error($"Step {step} is not base {b} plus a positive multiple of stride {q}.");
        var targetK = Finite("rp_target_K");
        var targetP = Finite("rp_target_eVA3");
        if (!(targetK > 0)) throw Error("rp_target_K must be positive.");
        if (rank == previousRank)
        {
            if (b != previousBase || q != previousStride) throw Error("rp_segment_base or rp_stride changes within a segment.");
            if (step - previousStep != q) throw Error($"Step {step} skips frames after step {previousStep} at stride {q}.");
            //if (BitConverter.DoubleToInt64Bits(targetK) != BitConverter.DoubleToInt64Bits(previousTargetK) || BitConverter.DoubleToInt64Bits(targetP) != BitConverter.DoubleToInt64Bits(previousTargetP)) // 261217Cl 変更前 (I49-P P240: 下の区間をまたぐ検査に含めた)
            //    throw Error("The targets change within a segment.");
        }
        else
        {
            if (rank < previousRank) throw Error($"Segment {segmentName} follows a later segment.");
            if (b < previousStep) throw Error($"Segment {segmentName} begins at step {b}, before the previous frame at step {previousStep}.");
            // 261217Cl 追加 (I49-D D275): 続く物理区間の境目 (次の区間の b = 前の区間の終わり) で、前の区間の最後のフレーム (b 以前の最後の間隔の倍数) が欠けていない。区間を飛ばして選んだ書き出しには当てない
            if (previousRank > 0 && rank == previousRank + 1 && b - previousStep >= previousStride)
                throw Error($"Segment {segmentName} begins at step {b}, but the previous segment has no frame after step {previousStep} at stride {previousStride}.");
            if (step - b != q) throw Error($"The first frame of segment {segmentName} is not at base {b} plus stride {q}.");
        }
        // 261217Cl 追加 (I49-P P240): v1 は標準の加熱実験。低温の 2 区間・高温の 2 区間の熱浴の目標と、全区間の目標外圧はビットで同じ (変更前は同じ区間の中だけを比べた)
        var high = segment is RunSegment.HighEquilibration or RunSegment.HighStatistics;
        if ((high ? highTargetK : lowTargetK) is { } sameK && BitConverter.DoubleToInt64Bits(sameK) != BitConverter.DoubleToInt64Bits(targetK)
            || targetPressure is { } sameP && BitConverter.DoubleToInt64Bits(sameP) != BitConverter.DoubleToInt64Bits(targetP))
            throw Error("rp_target_K or rp_target_eVA3 differs from an earlier frame (the temperature target is shared by the two segments at the same temperature, the pressure target by all).");

        // 熱力学 (4 つそろって。圧力は任意)
        ExtxyzThermodynamics? thermodynamics = null;
        var present = thermoKeys.Count(keys.ContainsKey);
        if (present == 0 && keys.ContainsKey("rp_pressure_eVA3")) throw Error("rp_pressure_eVA3 appears without the energies.");
        if (present is > 0 and < 4) throw Error("energy, rp_kinetic_eV, rp_total_eV and rp_temp_K must appear together.");
        if (present == 4)
        {
            double u = Finite("energy"), k = Finite("rp_kinetic_eV"), total = Finite("rp_total_eV"), t = Finite("rp_temp_K");
            if (!(k >= 0) || !(t >= 0)) throw Error("Kinetic energy and temperature must not be negative.");
            if (BitConverter.DoubleToInt64Bits(total) != BitConverter.DoubleToInt64Bits(k + u)) throw Error($"rp_total_eV {total} is not rp_kinetic_eV + energy = {k + u}.");
            thermodynamics = new ExtxyzThermodynamics(u, k, total, t, keys.ContainsKey("rp_pressure_eVA3") ? Finite("rp_pressure_eVA3") : null);
        }
        (previousStep, previousRank, previousBase, previousStride, previousTargetK, previousTargetP) = (step, rank, b, q, targetK, targetP);
        if (high) highTargetK = targetK; // 261217Cl 追加 (I49-P P240)
        else lowTargetK = targetK;
        targetPressure = targetP;
        return (cell, step, time, segment, b, q, targetK, targetP, thermodynamics);
    }

    enum ColumnKind
    {
        Species,
        Position,
        Id,
        Image,
        Masses,
        Skipped,
    }

    readonly record struct Column(ColumnKind Kind, int Width);

    /// <summary>Properties の列 (名前:型:幅 の並び)。必須の 4 列と任意の質量、ほかは型と幅を検査して読み飛ばす。名前の重複は拒む。
    /// 261217Cl 追加 (I49-D D282・I49-P P236): 名前は ASE の形 (英字か _ で始まり、英数字・_・-)。ASE が元素 (Z・numbers・symbols) や位置 (positions) として読む名前は、
    /// species・pos と別の配置を ASE に読ませるので拒む。読み飛ばす列の値は検査しない (型も有限性も保証しない)</summary>
    (Column[] Columns, int Tokens) ParseProperties(string text)
    {
        var parts = text.Split(':');
        if (parts.Length % 3 != 0) throw Error("Properties is not a list of name:type:width.");
        var list = new List<Column>();
        var names = new HashSet<string>(StringComparer.Ordinal);
        var tokens = 0;
        for (var i = 0; i < parts.Length; i += 3)
        {
            var (name, type) = (parts[i], parts[i + 1]);
            if (!int.TryParse(parts[i + 2], NumberStyles.None, CultureInfo.InvariantCulture, out var width) || width is < 1 or > 9) throw Error($"Column {name} has an invalid width.");
            if (name.Length == 0 || !(char.IsAsciiLetter(name[0]) || name[0] == '_') || !name.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-'))
                throw Error($"Column name '{name}' is not a name."); // 261217Cl 追加 (I49-D D282)
            if (!names.Add(name)) throw Error($"Column {name} appears twice.");
            var kind = (name, type, width) switch
            {
                ("species", "S", 1) => ColumnKind.Species,
                ("pos", "R", 3) => ColumnKind.Position,
                ("id", "I", 1) => ColumnKind.Id,
                ("map_shift", "I", 3) => ColumnKind.Image,
                ("masses", "R", 1) => ColumnKind.Masses,
                ("species" or "pos" or "id" or "map_shift" or "masses", _, _) => throw Error($"Column {name} must be {Expected(name)}."),
                ("Z" or "numbers" or "symbols" or "positions", _, _) => throw Error($"Column {name} would give ASE other elements or positions than species and pos."), // 261217Cl 追加 (I49-P P236)
                (_, "S" or "R" or "I" or "L", _) => ColumnKind.Skipped,
                _ => throw Error($"Column {name} has the unknown type {type}."),
            };
            list.Add(new Column(kind, width));
            tokens += width;
        }
        foreach (var required in (string[])["species", "pos", "id", "map_shift"])
            if (!names.Contains(required)) throw Error($"Column {required} is missing.");
        if (tokens > (limits.MaxAtomLineBytes + 1) / 2) // 261217Cl 変更 (A2a-2、I50-D D285): 上限の印
            throw Error($"Properties declares {tokens} values per atom; an atom line of {limits.MaxAtomLineBytes} bytes holds at most {(limits.MaxAtomLineBytes + 1) / 2}.", limit: true);
        return (list.ToArray(), tokens);

        static string Expected(string name) => name switch
        {
            "species" => "species:S:1",
            "pos" => "pos:R:3",
            "id" => "id:I:1",
            "map_shift" => "map_shift:I:3",
            _ => "masses:R:1",
        };
    }

    /// <summary>1 原子の行を読み、ID の位置へ置く (元素・質量は最初のフレームで決め、後のフレームでは同じことを確かめる)</summary>
    void AtomRow(ReadOnlySpan<byte> line)
    {
        var count = Split(line, ranges);
        if (count != tokensPerAtom) throw Error($"An atom line has {count} values; Properties declares {tokensPerAtom}.");
        var t = 0;
        var row = (Species: default(Range), X: 0.0, Y: 0.0, Z: 0.0, Id: 0, IX: 0, IY: 0, IZ: 0, Mass: 0.0);
        foreach (var c in columns)
        {
            switch (c.Kind)
            {
                case ColumnKind.Species:
                    row.Species = ranges[t];
                    break;
                case ColumnKind.Position:
                    (row.X, row.Y, row.Z) = (FiniteValue(line[ranges[t]]), FiniteValue(line[ranges[t + 1]]), FiniteValue(line[ranges[t + 2]]));
                    break;
                case ColumnKind.Id:
                    row.Id = IntValue(line[ranges[t]], "id");
                    break;
                case ColumnKind.Image:
                    (row.IX, row.IY, row.IZ) = (IntValue(line[ranges[t]], "map_shift"), IntValue(line[ranges[t + 1]], "map_shift"), IntValue(line[ranges[t + 2]], "map_shift"));
                    break;
                case ColumnKind.Masses:
                    row.Mass = FiniteValue(line[ranges[t]]);
                    if (!(row.Mass > 0)) throw Error("A mass is not positive.");
                    break;
            }
            t += c.Width;
        }
        if (row.Id < 1 || row.Id > atomCount) throw Error($"id {row.Id} is outside 1 to {atomCount}.");
        var a = row.Id - 1;
        if (seen[a]) throw Error($"id {row.Id} appears twice in the frame.");
        seen[a] = true;
        if (!ElementSymbols.TryCanonical(line[row.Species], out var symbol)) throw Error($"Atom {row.Id} has a species that is not an element symbol.");
        if (index == 0) species[a] = symbol;
        else if (!ReferenceEquals(species[a], symbol)) throw Error($"Atom {row.Id} changes its species from {species[a]} to {symbol}.");
        if (masses is not null)
        {
            if (index == 0) masses[a] = row.Mass;
            else if (BitConverter.DoubleToInt64Bits(masses[a]) != BitConverter.DoubleToInt64Bits(row.Mass)) throw Error($"Atom {row.Id} changes its mass.");
        }
        // 261217Cl 追加 (I49-D D277・I49-P P242): 折り返しの帯 (積分器と同じ η と同じ分率の計算。折り返し直さない)。この行で検査する
        var s = rowInverse * new Vec3d(row.X, row.Y, row.Z);
        if (!(s.X >= -rowBand && s.X <= 1 + rowBand && s.Y >= -rowBand && s.Y <= 1 + rowBand && s.Z >= -rowBand && s.Z <= 1 + rowBand))
            throw Error($"Atom {row.Id} has fractional coordinates ({s.X}, {s.Y}, {s.Z}) outside the wrapped range [-{rowBand}, 1 + {rowBand}].");
        (x[a], y[a], z[a], ix[a], iy[a], iz[a]) = (row.X, row.Y, row.Z, row.IX, row.IY, row.IZ);
    }

    double FiniteValue(ReadOnlySpan<byte> text) => double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) && double.IsFinite(v) ? v
        : throw Error("A real value is not a finite number.");

    int IntValue(ReadOnlySpan<byte> text, string name) => int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var v) ? v
        : throw Error($"A value of {name} is not an int.");

    /// <summary>空白 (1 つ以上) で区切る。ranges の長さを超えれば超えた数 (= 長さ) を返す</summary>
    static int Split(ReadOnlySpan<byte> line, Span<Range> ranges)
    {
        var count = 0;
        var i = 0;
        while (true)
        {
            while (i < line.Length && line[i] == (byte)' ') i++;
            if (i == line.Length) return count;
            var start = i;
            while (i < line.Length && line[i] != (byte)' ') i++;
            if (count == ranges.Length) return count + 1;
            ranges[count++] = start..i;
        }
    }

    /// <summary>注釈の行の key=value の並び (値は引用符で囲めば空白を含められる。エスケープは無い)。キーの重複は拒む。
    /// 261217Cl 追加 (I49-D D273): キーの数は <see cref="ExtxyzReadLimits.MaxCommentKeys"/> まで。既知のキーの文字列はフレームの間で共有する (保持する辞書を小さく)</summary>
    Dictionary<string, string> ParseComment(ReadOnlySpan<byte> line)
    {
        var keys = new Dictionary<string, string>(StringComparer.Ordinal);
        var i = 0;
        while (true)
        {
            while (i < line.Length && line[i] == (byte)' ') i++;
            if (i == line.Length) return keys;
            var start = i;
            while (i < line.Length && line[i] != (byte)'=' && line[i] != (byte)' ') i++;
            if (i == line.Length || line[i] != (byte)'=' || i == start) throw Error("The comment line has a key without a value.");
            var key = System.Text.Encoding.ASCII.GetString(line[start..i]);
            if (!(char.IsAsciiLetter(key[0]) || key[0] == '_') || !key.All(c => char.IsAsciiLetterOrDigit(c) || c == '_')) throw Error($"The key {key} has invalid characters.");
            if (keys.Count == limits.MaxCommentKeys) throw Error($"The comment line has more than {limits.MaxCommentKeys} keys.", limit: true); // 261217Cl 追加 (I49-D D273)。261217Cl 変更 (I50-D D285): 上限の印
            if (knownKeys.TryGetValue(key, out var shared)) key = shared; // 261217Cl 追加 (I49-D D273)
            i++;
            string value;
            if (i < line.Length && line[i] == (byte)'"')
            {
                var close = line[(i + 1)..].IndexOf((byte)'"');
                if (close < 0) throw Error($"The value of {key} has no closing quote.");
                value = System.Text.Encoding.ASCII.GetString(line.Slice(i + 1, close));
                i += close + 2;
                if (i < line.Length && line[i] != (byte)' ') throw Error($"The quoted value of {key} is followed by other characters.");
            }
            else
            {
                var vs = i;
                while (i < line.Length && line[i] != (byte)' ') i++;
                if (i == vs) throw Error($"The key {key} has an empty value.");
                value = System.Text.Encoding.ASCII.GetString(line[vs..i]);
                if (value.Contains('"')) throw Error($"The value of {key} contains a quote.");
            }
            if (!keys.TryAdd(key, value)) throw Error($"The key {key} appears twice.");
        }
    }

    //ExtxyzFormatException Error(string reason) => new(reason, lines.LineNumber, atomCount == 0 && index == 0 ? null : index); // 261217Cl 変更前 (I49)
    /// <summary>261217Cl 変更 (I49-D D277): line は既定でいま読んだ行 (行が足りないときは呼び手が次の行を渡す)。フレームは読んでいるフレームの番号</summary>
    //ExtxyzFormatException Error(string reason, long? line = null) => new(reason, line ?? lines.LineNumber, index); // 261217Cl 変更前 (A2a-2)
    ExtxyzFormatException Error(string reason, long? line = null, bool limit = false) => new(reason, line ?? lines.LineNumber, index, limit); // 261217Cl 変更 (A2a-2、I50-D D285): 上限の印

    /// <summary>行を長さの上限つきでバイトから読む (印字できる ASCII と LF だけ。最後の行も LF で終わる)。返す行は次の読み出しまで有効</summary>
    //sealed class LineReader(Stream input, int maxLine) // 261217Cl 変更前 (I49)
    sealed class LineReader(Stream input, int maxLine, ExtxyzFrameReader owner) // 261217Cl 変更 (I49-D D277): 誤りに読んでいるフレームの番号を付ける
    {
        readonly byte[] buffer = new byte[Math.Max(1 << 16, maxLine + 1)];
        int start, end;
        bool eof;

        /// <summary>261217Cl 追加: いま読んだ行の番号 (1 始まり)</summary>
        public long LineNumber { get; private set; }

        public bool TryRead(int limit, out ReadOnlySpan<byte> line)
        {
            line = default;
            var scanned = 0;
            while (true)
            {
                var found = buffer.AsSpan(start + scanned, end - start - scanned).IndexOf((byte)'\n');
                if (found >= 0)
                {
                    var length = scanned + found;
                    LineNumber++;
                    //if (length > limit) throw new ExtxyzFormatException($"The line is longer than {limit} bytes.", LineNumber, null); // 261217Cl 変更前 (I49)
                    if (length > limit) throw owner.Error($"The line is longer than {limit} bytes.", LineNumber, limit: true); // 261217Cl 変更 (I50-D D285): 上限の印
                    line = buffer.AsSpan(start, length);
                    foreach (var b in line)
                        //if (b is < 0x20 or > 0x7E) throw new ExtxyzFormatException($"The line has the byte 0x{b:X2} (only printable ASCII and LF).", LineNumber, null); // 261217Cl 変更前 (I49)
                        if (b is < 0x20 or > 0x7E) throw owner.Error($"The line has the byte 0x{b:X2} (only printable ASCII and LF).", LineNumber);
                    start += length + 1;
                    return true;
                }
                scanned = end - start;
                //if (scanned > limit) throw new ExtxyzFormatException($"The line is longer than {limit} bytes.", LineNumber + 1, null); // 261217Cl 変更前 (I49)
                if (scanned > limit) throw owner.Error($"The line is longer than {limit} bytes.", LineNumber + 1, limit: true); // 261217Cl 変更 (I50-D D285)
                if (eof)
                {
                    if (scanned == 0) return false;
                    //throw new ExtxyzFormatException("The file ends inside a line (no LF).", LineNumber + 1, null); // 261217Cl 変更前 (I49)
                    throw owner.Error("The file ends inside a line (no LF).", LineNumber + 1);
                }
                if (start > 0)
                {
                    Array.Copy(buffer, start, buffer, 0, scanned);
                    (start, end) = (0, scanned);
                }
                var read = input.Read(buffer, end, buffer.Length - end);
                if (read == 0) eof = true;
                end += read;
            }
        }
    }
}

/// <summary>261217Cl 追加 (A2a-1、I48-D D261・D263): 自己形式の extxyz の全フレームを読む (<see cref="ExtxyzFrameReader"/> の検査を全部通したときだけ返す。
/// 保持する原本の総量は最初のフレームの宣言で上限を検査する)。付属 JSON との照合は A2a-2</summary>
internal static class ExtxyzReader
{
    /// <summary>261217Cl 追加</summary>
    public static ExtxyzTrajectory Read(Stream input, ExtxyzReadLimits? limits = null, CancellationToken cancellation = default)
    {
        var reader = new ExtxyzFrameReader(input, limits, retaining: true);
        var frames = new List<ExtxyzFrame>();
        while (reader.TryRead(out var frame, cancellation))
        {
            //if (frames.Count == 0) frames.Capacity = (int)Math.Min(reader.DeclaredFrameCount, 1 << 20); // 261217Cl 変更前 (I49)
            if (frames.Count == 0) frames.Capacity = (int)Math.Min(reader.DeclaredFrameCount, 1024); // 261217Cl 変更 (I49-D D280): 宣言を信じて大きく確保しない (読めた数に従って増やす)
            frames.Add(frame);
        }
        return new ExtxyzTrajectory(reader.RunId, reader.ExportId, reader.AtomCount, reader.TimeStepFs, Array.AsReadOnly(reader.Species.ToArray()),
            reader.Masses is { } m ? Array.AsReadOnly(m.ToArray()) : null, frames.AsReadOnly());
    }
}
