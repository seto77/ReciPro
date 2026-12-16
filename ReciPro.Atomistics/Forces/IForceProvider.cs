using ReciPro.Atomistics.Model;

namespace ReciPro.Atomistics.Forces;

/// <summary>261216Cl 追加: 力場。全系の力・ポテンシャルエネルギー U・ビリアル W を一度に評価する (原子や対ごとの仮想呼び出しはしない)。
/// 単位は Å・eV・eV/Å。W の符号は P = (2K + W)/(3V) に統一する (反発で正)。
/// 力の配列をゼロにするのは Evaluate の責任。座標は読み取り専用で、配列の所有権は呼び出し元が持つ (Evaluate は参照を保持しない)。
/// 261216Cl 追加 (M1d) 契約 (codex2 I3-D §4.2・R04・R06):
/// ・出力の Fx・Fy・Fz は互いに、また座標の X・Y・Z のどれとも領域を共有しない (一部の重なりも含む)。違反は計算の前に ArgumentException。座標どうしの共有は許す。
/// ・正常に終われば出力の全成分が有効。例外で終わったときの出力の中身は未定義で、呼び出し元は使わない。座標と直前の完成状態は変えない。
///   → 完成状態の力の配列 Fⁿ を、次の歩 Fⁿ⁺¹ の出力先に使わない (失敗から戻ってやり直すときに Fⁿ が要る)。積分器は試行用の配列に書かせ、確定のときに入れ替える。
/// ・例外の種類: 呼び出しの誤り (配列の長さ・重なり・未初期化の近接情報・小さすぎるセル) は ArgumentException、対応しない近接情報は NotSupportedException、
///   261216Cl 追加 (M2a・I9): 不正な対の一覧 (保証の半径の不足・原子数の不一致・範囲・順) も ArgumentException。
///   計算の異常 (座標・変位・結果の非有限、重なり) は <see cref="ForceEvaluationException"/></summary>
public interface IForceProvider
{
    /// <summary>261216Cl 追加: この力場が何を要し、何を返せるか</summary>
    ForceCapabilities Capabilities { get; }

    /// <summary>261216Cl 追加: 力を output に書き、U・W を返す。異常 (重なり・非有限) は <see cref="ForceEvaluationException"/></summary>
    ForceResult Evaluate(in ForceInput input, in NeighborView neighbors, ForceOutput output);
}

/// <summary>261216Cl 追加: 力の評価の入力。セルと、各原子の直交座標 (Å)。座標は折り返していなくてもよい (最小像を取り直す)。
/// 261216Cl 追加 (M1e): ただし周期像を確かに決められる範囲に限る。外れると力場は ArgumentException。
/// 261216Cl 変更 (I6): 範囲の書き方を直した (以前は「分率座標の大きさ S で 2ρ·S &lt; ½ など」と書き、コードの条件と 2 倍ずれていた)。
/// 折り返した座標 (分率座標がどれも [−1, 1]) なら、幅の条件を満たすセルでは必ず受ける (ρ &lt; 1/16 から誤差の見積もり &lt; 0.29)。
/// 折り返さない座標は、原子の分率座標の最大 a (計算した分率座標 B·r の成分の絶対値の最大。261216Cl 追加 (I7)) について 4ρa/(1 − 2ρ) ≥ ½ で拒み (ρ はセルの逆行列の残差)、座標が遠いほど距離の丸めの余裕も育って幅の条件が厳しくなる。積分器は折り返した座標と整数の像を分けて持ち、巨大な連続座標を力場へ渡さない (codex2 I5-D §3.2)。
/// 261216Cl 追加 (M2a): 近接情報の添字の配列も、力の出力と記憶の領域を共有しない (型を変えた別名で渡さない。I8-D §2.5。検査はしない)。
/// 整数の像は持たない (近接リストは原子ごとの移動を格子ベクトルの分だけずらして測るので要らない。固定結合など、連続の位置が要る力場を足すときに加える)</summary>
public readonly ref struct ForceInput(Cell cell, ReadOnlySpan<double> x, ReadOnlySpan<double> y, ReadOnlySpan<double> z)
{
    public Cell Cell { get; } = cell; // 261216Cl 追加
    public ReadOnlySpan<double> X { get; } = x; // 261216Cl 追加
    public ReadOnlySpan<double> Y { get; } = y; // 261216Cl 追加
    public ReadOnlySpan<double> Z { get; } = z; // 261216Cl 追加
}

/// <summary>261216Cl 追加: 力の書き込み先 (eV/Å)。前の値は Evaluate が上書きする</summary>
public readonly ref struct ForceOutput(Span<double> fx, Span<double> fy, Span<double> fz)
{
    public Span<double> Fx { get; } = fx; // 261216Cl 追加
    public Span<double> Fy { get; } = fy; // 261216Cl 追加
    public Span<double> Fz { get; } = fz; // 261216Cl 追加
}

/// <summary>261216Cl 追加: どの原子対を調べるか。M1c は全対だけ (近接リストは M2a で足す)。
/// 261216Cl 追加 (M2a): 対の一覧 (<see cref="NeighborMode.Pairs"/>)。作るのは近接リスト (<see cref="Neighbors.VerletList.Prepare"/>) だけ (生成の口は internal:
/// 形式の検査では必要な対の欠落を見つけられないため。codex2 I8-D §2.3)。対の像は持たず、力場が評価のたびに現在の座標と H から取り直す。
/// 寿命 (I8-D §3.4): Prepare に渡したセル・座標の評価にだけ、同じスレッドで使う。評価が終わるまで入力を変えない。次の Prepare・Commit・Discard で失効する。
/// 完成状態・履歴・表示に保持しない (古い近接情報の誤用は検出しない)。将来の Si の三体 (PerCenterNeighbors)・固定結合 (FixedBonds) は別の種類として足す</summary>
public readonly ref struct NeighborView
{
    public NeighborMode Mode { get; } // 261216Cl 追加

    /// <summary>261216Cl 追加 (M2a): 対の小さい方の添字 (Pairs のとき)</summary>
    public ReadOnlySpan<int> First { get; }

    /// <summary>261216Cl 追加 (M2a): 対の大きい方の添字 (Pairs のとき)</summary>
    public ReadOnlySpan<int> Second { get; }

    /// <summary>261216Cl 追加 (M2a): この近接情報を準備したときのセルと座標について、カットオフがこれ以下の力場が数える対をすべて含むと保証する半径 (Å)。
    /// 余分な対を含んでよい。全対は +∞。力場は自分のカットオフ以上であることを確かめる (Verlet リストは skin を足した r_list でなく、作り直しの条件で保証した r_c を渡す)。
    /// 261216Cl 追加 (I9): 保証は、力場が像と変位を <see cref="RoundingImage"/> (いまの座標の a で作る) で求め、倍精度の r² を r_c² と比べることを前提とする
    /// (作り直しの条件の E_t がその距離の誤差の上限)。別の距離の式 (Cell.NearestImage など) を使う力場は、その誤差が <see cref="RoundingImage.DistanceErrorBoundA"/> 以下であることを示してから使う</summary>
    public double GuaranteedRadiusA { get; }

    /// <summary>261216Cl 追加 (M2a): Pairs のときの原子数 N (力場が入力の原子数と比べ、別の系の近接情報の取り違えを拾う。I8-D §2.3)。全対は −1</summary>
    public int AtomCount { get; }

    //NeighborView(NeighborMode mode) => Mode = mode; // 261216Cl 変更前 (M2a で対の一覧を足した)
    NeighborView(NeighborMode mode, ReadOnlySpan<int> first, ReadOnlySpan<int> second, double guaranteedRadiusA, int atomCount) // 261216Cl 変更 (M2a)
    {
        Mode = mode;
        First = first; // Span はタプルに入れられないので 1 つずつ代入する
        Second = second;
        GuaranteedRadiusA = guaranteedRadiusA;
        AtomCount = atomCount;
    }

    /// <summary>261216Cl 追加: すべての対 i &lt; j を、そのつど最小像で調べる</summary>
    //public static NeighborView AllPairs => new(NeighborMode.AllPairs); // 261216Cl 変更前 (M2a)
    public static NeighborView AllPairs => new(NeighborMode.AllPairs, default, default, double.PositiveInfinity, -1); // 261216Cl 変更 (M2a)

    /// <summary>261216Cl 追加 (M2a): 対の一覧 (近接リストと試験だけが作る)。対は 0 ≤ First[k] &lt; Second[k] &lt; N で、(First, Second) の辞書順に厳密に増える (重複なし)。
    /// 力場は評価の前に確かめる (違えば ArgumentException)。この順なら力場は全対と同じ順に足す。M2b の cell list も同じ出力の契約にする (I8-D §2.2)</summary>
    internal static NeighborView Pairs(ReadOnlySpan<int> first, ReadOnlySpan<int> second, double guaranteedRadiusA, int atomCount)
    {
        if (first.Length != second.Length) throw new ArgumentException("Pair arrays must have the same length.", nameof(second));
        if (!(guaranteedRadiusA > 0 && double.IsFinite(guaranteedRadiusA))) throw new ArgumentOutOfRangeException(nameof(guaranteedRadiusA), guaranteedRadiusA, "Guaranteed radius must be positive and finite.");
        ArgumentOutOfRangeException.ThrowIfNegative(atomCount);
        return new(NeighborMode.Pairs, first, second, guaranteedRadiusA, atomCount);
    }
}

/// <summary>261216Cl 追加: 近接情報の種類</summary>
public enum NeighborMode
{
    /// <summary>261216Cl 追加 (M1d): 作っていない (default(NeighborView))。力場は ArgumentException にする (近接リストの準備を忘れて黙って全対に戻らないため。codex2 I3-D §4.1)</summary>
    Uninitialized,
    /// <summary>261216Cl 追加: 全対を二重ループで調べる (対の配列は作らない)</summary>
    AllPairs,
    /// <summary>261216Cl 追加 (M2a): 対の一覧 (Verlet リストなど)</summary>
    Pairs,
}
