using ReciPro.Atomistics.Model;

namespace ReciPro.Atomistics.Forces;

/// <summary>261216Cl 追加: 力場。全系の力・ポテンシャルエネルギー U・ビリアル W を一度に評価する (原子や対ごとの仮想呼び出しはしない)。
/// 単位は Å・eV・eV/Å。W の符号は P = (2K + W)/(3V) に統一する (反発で正)。
/// 力の配列をゼロにするのは Evaluate の責任。座標は読み取り専用で、配列の所有権は呼び出し元が持つ (Evaluate は参照を保持しない)</summary>
public interface IForceProvider
{
    /// <summary>この力場が何を要し、何を返せるか</summary>
    ForceCapabilities Capabilities { get; }

    /// <summary>261216Cl 追加: 力を output に書き、U・W を返す。異常 (重なり・非有限) は <see cref="ForceEvaluationException"/></summary>
    ForceResult Evaluate(in ForceInput input, in NeighborView neighbors, ForceOutput output);
}

/// <summary>261216Cl 追加: 力の評価の入力。セルと、各原子の直交座標 (Å)。座標は折り返していなくてもよい (最小像を取り直す)</summary>
public readonly ref struct ForceInput(Cell cell, ReadOnlySpan<double> x, ReadOnlySpan<double> y, ReadOnlySpan<double> z)
{
    public Cell Cell { get; } = cell;
    public ReadOnlySpan<double> X { get; } = x;
    public ReadOnlySpan<double> Y { get; } = y;
    public ReadOnlySpan<double> Z { get; } = z;
}

/// <summary>261216Cl 追加: 力の書き込み先 (eV/Å)。前の値は Evaluate が上書きする</summary>
public readonly ref struct ForceOutput(Span<double> fx, Span<double> fy, Span<double> fz)
{
    public Span<double> Fx { get; } = fx;
    public Span<double> Fy { get; } = fy;
    public Span<double> Fz { get; } = fz;
}

/// <summary>261216Cl 追加: どの原子対を調べるか。M1c は全対だけ (近接リストは M2a で足す)</summary>
public readonly ref struct NeighborView
{
    public NeighborMode Mode { get; }

    NeighborView(NeighborMode mode) => Mode = mode;

    /// <summary>すべての対 i &lt; j を、そのつど最小像で調べる</summary>
    public static NeighborView AllPairs => new(NeighborMode.AllPairs);
}

/// <summary>261216Cl 追加: 近接情報の種類</summary>
public enum NeighborMode
{
    /// <summary>全対を二重ループで調べる (対の配列は作らない)</summary>
    AllPairs,
}
