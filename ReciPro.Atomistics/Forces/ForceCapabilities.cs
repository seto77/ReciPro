namespace ReciPro.Atomistics.Forces;

/// <summary>261216Cl 追加: 力場の能力。積分器はこれを見て、使えるアンサンブル (NPT など) と近接情報の作り方を決める</summary>
/// <param name="Neighbors">要する近接情報</param>
/// <param name="CellChange">セルを変えてよいか (力場としての能力。どの変形を許すかはアンサンブルの側でさらに絞る)</param>
/// <param name="Virial">返す W の意味。NPT は <see cref="VirialKind.ExtensiveEnergyConsistent"/> のときだけ</param>
/// <param name="InteractionRangeA">相互作用の届く距離 (Å)。周期像の条件に使う。届く距離の無い力場は null。
/// 261216Cl 変更 (I6): 以前は条件を「2·(この距離 + skin) &lt; min h」と書いていたが、M1e で計算した幅は真の幅を上回りうると分かり、
/// 条件は丸めの余裕を見込んだ 2(R(1 + 10⁻¹²) + Δ) &lt; 真の幅の下限 (R はこの距離 + skin) にした。判定は力場と近接リストの側が行う。
/// 261216Cl 追加 (I23-D D93): 3 つの半径を分ける。力場はこの距離 R_f で、近接リストは保証の半径 r_c (≥ R_f) と作る半径 r_c + skin で、それぞれ同じ形の条件を判定する
/// (積分器の段 7 は R_f をまず確かめ、近接リストの r_c・r_c + skin は近接リストが確かめる)</param>
public sealed record ForceCapabilities(NeighborRequirement Neighbors, CellChangeSupport CellChange, VirialKind Virial, double? InteractionRangeA);

/// <summary>261216Cl 追加: 要する近接情報</summary>
public enum NeighborRequirement
{
    /// <summary>261216Cl 追加: 要らない (理想気体など)</summary>
    None,
    /// <summary>261216Cl 追加: 距離で決まる対 (毎回最小像を取り直す)</summary>
    DynamicPairs,
    /// <summary>261216Cl 追加: 固定した結合 (基準の周期像を保つ)</summary>
    FixedBonds,
}

/// <summary>261216Cl 追加: セルの変形への対応</summary>
public enum CellChangeSupport
{
    FixedOnly, // 261216Cl 追加
    Isotropic, // 261216Cl 追加
    General, // 261216Cl 追加
}

/// <summary>261216Cl 追加: W の意味</summary>
public enum VirialKind
{
    /// <summary>261216Cl 追加: W を返さない (ForceResult.VirialEv = null)。NPT には使えない</summary>
    Unavailable,
    /// <summary>261216Cl 追加: 全系の W (eV)。エネルギーの体積微分と整合する (W = −3V dU/dV)。運動項を含まない</summary>
    ExtensiveEnergyConsistent,
    /// <summary>261216Cl 追加: 参考値 (体積微分と整合する保証が無い)。NPT には使えない</summary>
    DiagnosticOnly,
}
