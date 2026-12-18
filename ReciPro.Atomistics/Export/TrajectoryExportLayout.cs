using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Runs;

namespace ReciPro.Atomistics.Export;

/// <summary>261217Cl 追加 (A2a-1、codex2 I48-D D269): 書き出すフレームが無い理由 (None なら 1 枚以上ある)。
/// NotKept は観測の条件が配置を保持しない (間隔 0)、NothingSelected は保持しているが選んだ区間と歩 0 に 1 枚も無い</summary>
internal enum TrajectoryEmptyReason
{
    None,
    NotKept,
    NothingSelected,
}

/// <summary>261217Cl 追加 (A2a-1、設計書 §8.12「A2」、codex2 I48-D D259・D264・D266・D269・I48-P P227・P229・P230): 1 回の書き出しの中身の決定 (不変)。
/// 書き出しの識別 (<see cref="ExportId"/>)・元素記号と質量の列の有無・書くフレームの並び (歩 0 → 選んだ区間の窓を区間の順に。選んだ順に依らない) と総数を、
/// 書き始める前に決める (extxyz の全フレームの rp_frame_count と、後の付属 JSON が同じ値を使う)。区間の一部だけを選ぶことはしない (窓の全部)。
/// 元素記号: 尺度が <see cref="LennardJonesScale.Argon"/> なら既定は Ar。ほかの尺度は呼び手が正規の元素記号を渡さなければ ArgumentException (σ・ε・m から推定しない)。
/// 質量の列 (masses:R:1) は Ar の尺度 (σ・ε・m とも) で元素が Ar のときだけ省く (ほかは書く。ASE は列が無いと元素の標準の質量、X なら 1 を使う。I48-D D266・I48-P P230。
/// 261217Cl 変更 (I49-D D281・I49-P P239): 変更前は質量だけを比べ、σ だけ違う Ar の尺度でも省いていた)。
/// 261218Cl 追記 (多元素化 E4、I76-D D550): 多元素は模型の記号を使い (species は渡せない)、質量の列を常に書く。原子ごとの種は計画の格子 (<see cref="StandardHeatingPlan.Build"/>) から</summary>
internal sealed class TrajectoryExportLayout
{
    //TrajectoryExportLayout(TrajectoryExportSource source, Guid exportId, string species, bool writesMasses, bool includesInitial, IReadOnlyList<ConfigurationView> windows,
    //    IReadOnlyList<RunSegment> selected, long frameCount, TrajectoryEmptyReason emptyReason)
    //    => (Source, ExportId, Species, WritesMasses, IncludesInitial, Windows, SelectedSegments, FrameCount, EmptyReason)
    //        = (source, exportId, species, writesMasses, includesInitial, windows, selected, frameCount, emptyReason); // 261218Cl 変更前 (E4)
    TrajectoryExportLayout(TrajectoryExportSource source, Guid exportId, string[] species, int[]? speciesByAtom, bool writesMasses, bool includesInitial,
        IReadOnlyList<ConfigurationView> windows, IReadOnlyList<RunSegment> selected, long frameCount, TrajectoryEmptyReason emptyReason)
    {
        (Source, ExportId, WritesMasses, IncludesInitial, Windows, SelectedSegments, FrameCount, EmptyReason)
            = (source, exportId, writesMasses, includesInitial, windows, selected, frameCount, emptyReason);
        (this.species, this.speciesByAtom) = (species, speciesByAtom);
        masses = [.. Enumerable.Range(0, species.Length).Select(k => source.Plan.Model.SpeciesAt(k).Scale.MassU)];
    }

    // 261218Cl 追加 (E4): 種ごとの記号と質量、原子ごとの種 (単元素は null)
    readonly string[] species;
    readonly double[] masses;
    readonly int[]? speciesByAtom;

    /// <summary>261217Cl 追加: 入力</summary>
    public TrajectoryExportSource Source { get; }

    /// <summary>261217Cl 追加 (I48-P P227・I48-D D259): 書き出しごとの識別 (同じ実行の別の時点・別の選択の書き出しを区別する)</summary>
    public Guid ExportId { get; }

    ///// <summary>261217Cl 追加: 全原子の元素記号 (単元素)</summary>
    //public string Species { get; } // 261218Cl 変更前 (E4)
    /// <summary>261218Cl 変更 (多元素化 E4): 種ごとの元素記号 (模型の種の順。単元素は 1 つ)</summary>
    public IReadOnlyList<string> Species => Array.AsReadOnly(species);

    /// <summary>261218Cl 追加 (E4): 原子 i (ID − 1) の元素記号</summary>
    public string SymbolOf(int i) => species[speciesByAtom is null ? 0 : speciesByAtom[i]];

    /// <summary>261218Cl 追加 (E4): 原子 i (ID − 1) の質量 (u)</summary>
    public double MassOf(int i) => masses[speciesByAtom is null ? 0 : speciesByAtom[i]];

    /// <summary>261217Cl 追加: 質量の列を書くか</summary>
    public bool WritesMasses { get; }

    ///// <summary>261217Cl 追加: 書く質量 (u)</summary>
    //public double MassU => Source.Plan.Scale.MassU; // 261218Cl 変更前 (E4)
    /// <summary>261218Cl 変更 (多元素化 E4): 種ごとの質量 (u、模型の種の順)</summary>
    public IReadOnlyList<double> MassesU => Array.AsReadOnly(masses);

    /// <summary>261217Cl 追加: 歩 0 を先頭に書くか (選んで、かつ保持しているとき)</summary>
    public bool IncludesInitial { get; }

    /// <summary>261217Cl 追加: 書く窓 (区間の順。0 件の窓も含む)</summary>
    public IReadOnlyList<ConfigurationView> Windows { get; }

    /// <summary>261217Cl 追加: 選んだ区間 (区間の順。null を渡せば全部)</summary>
    public IReadOnlyList<RunSegment> SelectedSegments { get; }

    /// <summary>261217Cl 追加: 書くフレームの総数</summary>
    public long FrameCount { get; }

    /// <summary>261217Cl 追加: フレームが無い理由 (None でなければ書き手は InvalidOperationException。ファイルを作る前に確かめる)</summary>
    public TrajectoryEmptyReason EmptyReason { get; }

    /// <summary>261217Cl 追加: segments は書く区間 (null なら全部。重複は 1 つ)、includeInitial は歩 0 を書くか、species は元素記号 (null なら Ar の尺度だけ既定の Ar)、
    /// exportId は書き出しの識別 (空なら新しい Guid。試験とバイト列の比較では固定する)</summary>
    public static TrajectoryExportLayout Create(TrajectoryExportSource source, IEnumerable<RunSegment>? segments = null, bool includeInitial = true, string? species = null,
        Guid exportId = default)
    {
        ArgumentNullException.ThrowIfNull(source);
        //if (source.Plan.Model.Count != 1) throw new NotSupportedException("Saving multi-element runs is not supported yet."); // 261218Cl 変更前 (I76-D D542: E4 まで)
        var scale = source.Plan.Scale;
        var argon = LennardJonesScale.Argon;
        var model = source.Plan.Model;
        string[]? symbols = null; // 261218Cl 追加 (多元素化 E4)
        int[]? speciesByAtom = null;
        if (model.Count > 1)
        {
            // 261218Cl 追加 (E4): 多元素は模型の記号 (LjSpecies が正規の記号を保証)。原子ごとの種は計画から作り直す (乱数の系列 7 と種で決まる)
            if (species is not null) throw new ArgumentException("The element symbols of a multi-element run come from its model.", nameof(species));
            symbols = [.. Enumerable.Range(0, model.Count).Select(k => model.SpeciesAt(k).Symbol)];
            speciesByAtom = source.Plan.Build().Species;
        }
        // 261218Cl 変更 (I78-D D557): 明示した模型は記号が正本 (別の記号は拒む)。旧い尺度だけの入口 (記号は仮定) は従来どおり、Ar の尺度以外で記号を求める
        //else if (species is null)
        //{
        //    if (scale != argon) throw new ArgumentException("The element symbol must be given for a Lennard-Jones scale other than argon.", nameof(species));
        //    species = "Ar";
        //}
        else if (!model.SymbolAssumed)
        {
            if (species is not null && species != model.SpeciesAt(0).Symbol)
                throw new ArgumentException($"The model gives the element {model.SpeciesAt(0).Symbol}; '{species}' cannot replace it.", nameof(species));
            species = model.SpeciesAt(0).Symbol;
        }
        else if (species is null)
        {
            if (scale != argon) throw new ArgumentException("The element symbol must be given for a Lennard-Jones scale other than argon.", nameof(species));
            species = "Ar";
        }
        else if (!ElementSymbols.TryCanonical(species, out var canonical)) throw new ArgumentException($"'{species}' is not an element symbol.", nameof(species));
        else species = canonical;
        symbols ??= [species!];
        //var writesMasses = !(species == "Ar" && scale.MassU == argon.MassU); // 261217Cl 変更前 (I49)
        //var writesMasses = !(species == "Ar" && scale == argon); // 261217Cl 変更 (I49-D D281・I49-P P239): 設計書どおり // 261218Cl 変更前 (E4)
        var writesMasses = model.Count > 1 || !(species == "Ar" && scale == argon); // 261218Cl 変更 (E4): 多元素は常に書く
        var chosen = segments is null ? null : new HashSet<RunSegment>(segments);
        var selected = Enum.GetValues<RunSegment>().Where(s => chosen is null || chosen.Contains(s)).ToArray();
        var windows = source.Configurations.Where(v => chosen is null || chosen.Contains(v.Segment)).ToArray();
        var includesInitial = includeInitial && source.InitialConfiguration is not null;
        var count = (includesInitial ? 1L : 0L) + windows.Sum(v => (long)v.Count);
        var empty = count > 0 ? TrajectoryEmptyReason.None : source.Observation.ConfigurationStride == 0 ? TrajectoryEmptyReason.NotKept : TrajectoryEmptyReason.NothingSelected;
        //return new TrajectoryExportLayout(source, exportId == Guid.Empty ? Guid.NewGuid() : exportId, species, writesMasses, includesInitial, Array.AsReadOnly(windows),
        //    Array.AsReadOnly(selected), count, empty); // 261218Cl 変更前 (E4)
        return new TrajectoryExportLayout(source, exportId == Guid.Empty ? Guid.NewGuid() : exportId, symbols, speciesByAtom, writesMasses, includesInitial,
            Array.AsReadOnly(windows), Array.AsReadOnly(selected), count, empty);
    }
}

/// <summary>261217Cl 追加 (A2a-1、I48-D D266): 正規の元素記号 (118 元素。H〜Og)。原子行に空白・引用符・改行を含む任意の文字列を書かないため</summary>
internal static class ElementSymbols
{
    /// <summary>261217Cl 追加: 原子番号の順</summary>
    public static readonly IReadOnlyList<string> All = Array.AsReadOnly(
    [
        "H", "He", "Li", "Be", "B", "C", "N", "O", "F", "Ne", "Na", "Mg", "Al", "Si", "P", "S", "Cl", "Ar", "K", "Ca",
        "Sc", "Ti", "V", "Cr", "Mn", "Fe", "Co", "Ni", "Cu", "Zn", "Ga", "Ge", "As", "Se", "Br", "Kr", "Rb", "Sr", "Y", "Zr",
        "Nb", "Mo", "Tc", "Ru", "Rh", "Pd", "Ag", "Cd", "In", "Sn", "Sb", "Te", "I", "Xe", "Cs", "Ba", "La", "Ce", "Pr", "Nd",
        "Pm", "Sm", "Eu", "Gd", "Tb", "Dy", "Ho", "Er", "Tm", "Yb", "Lu", "Hf", "Ta", "W", "Re", "Os", "Ir", "Pt", "Au", "Hg",
        "Tl", "Pb", "Bi", "Po", "At", "Rn", "Fr", "Ra", "Ac", "Th", "Pa", "U", "Np", "Pu", "Am", "Cm", "Bk", "Cf", "Es", "Fm",
        "Md", "No", "Lr", "Rf", "Db", "Sg", "Bh", "Hs", "Mt", "Ds", "Rg", "Cn", "Nh", "Fl", "Mc", "Lv", "Ts", "Og",
    ]);

    static readonly Dictionary<int, string> byKey = All.ToDictionary(s => Key(s.Length > 1 ? (byte)s[1] : (byte)0, (byte)s[0]), s => s);

    static int Key(byte second, byte first) => first | second << 8;

    /// <summary>261217Cl 追加: 大文字・小文字まで正規の記号なら、その記号 (同じ文字列の参照) を返す</summary>
    public static bool TryCanonical(string symbol, out string canonical)
    {
        canonical = "";
        if (symbol.Length is < 1 or > 2 || symbol.Any(c => c > 0x7F)) return false;
        return TryCanonical(symbol.Select(c => (byte)c).ToArray(), out canonical);
    }

    /// <summary>261217Cl 追加: ASCII のバイト列から (読み手用。割り当てない)</summary>
    public static bool TryCanonical(ReadOnlySpan<byte> symbol, out string canonical)
    {
        canonical = "";
        if (symbol.Length is < 1 or > 2) return false;
        if (!byKey.TryGetValue(Key(symbol.Length > 1 ? symbol[1] : (byte)0, symbol[0]), out var found)) return false;
        if (found.Length != symbol.Length) return false; // 261217Cl 追加 (I49): 1 文字の記号の鍵は 2 文字目 0 と同じ ("H\0" が "H" に化けていた)
        canonical = found;
        return true;
    }
}
