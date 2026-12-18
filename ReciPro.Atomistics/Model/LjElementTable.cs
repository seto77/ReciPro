namespace ReciPro.Atomistics.Model;

/// <summary>261218Cl 追加 (多元素化 E2、作者 12-18「内蔵の表 + 利用者が編集できる」・codex2 I75-P P422): 内蔵の LJ の元素の表。
/// 希ガスは Wuppertal 大学 Molecular Modelling の Table IV.1 (Ar は従来の 3.405 Å・119.8 K)、金属は Halıcıoğlu &amp; Pound (1975) の Table 1
/// (結晶の物性から見積もった二体ポテンシャル。金属を LJ で表すのは遊び・教材の古典模型)。質量は CIAAW の標準原子量の代表値</summary>
public static class LjElementTable
{
    /// <summary>261218Cl 追加: 表の 1 行 (σ Å・ε/k_B K・質量 u・出典)</summary>
    public sealed record Entry(string Symbol, double SigmaA, double EpsilonOverBoltzmannK, double MassU, string Source)
    {
        /// <summary>261218Cl 追加: LJ の種</summary>
        /// 261218Cl 変更 (I76-D D544): 全元素を同じ変換で (Ar の行を編集しても標準の Ar に戻らない。標準の Ar の値なら <see cref="LennardJonesScale.Argon"/> と同じ値)
        //public LjSpecies Species => new(Symbol, Symbol == "Ar" ? LennardJonesScale.Argon : LennardJonesScale.FromEpsilonOverBoltzmann(SigmaA, EpsilonOverBoltzmannK, MassU)); // 261218Cl 変更前
        public LjSpecies Species => new(Symbol, LennardJonesScale.FromEpsilonOverBoltzmann(SigmaA, EpsilonOverBoltzmannK, MassU));
    }

    const string RareGas = "Molecular Modelling (Univ. Wuppertal), Table IV.1", HaliciogluPound = "Halicioglu & Pound, Phys. Status Solidi A 30, 619 (1975), Table 1";

    /// <summary>261218Cl 追加: 表 (希ガス 4・金属 6)</summary>
    public static IReadOnlyList<Entry> Entries { get; } = Array.AsReadOnly<Entry>([
        new("Ne", 2.780, 37.5, 20.1797, RareGas),
        new("Ar", 3.405, 119.8, 39.948, RareGas),
        new("Kr", 3.660, 170.0, 83.798, RareGas),
        new("Xe", 4.100, 221.0, 131.293, RareGas),
        new("Al", 2.620, 4551, 26.9815384, HaliciogluPound),
        new("Ni", 2.282, 6030, 58.6934, HaliciogluPound),
        new("Cu", 2.338, 4750, 63.546, HaliciogluPound),
        new("Au", 2.637, 5123, 196.96657, HaliciogluPound),
        new("Ag", 2.644, 4001, 107.8682, HaliciogluPound),
        new("Pb", 3.197, 2743, 207.2, HaliciogluPound),
    ]);

    /// <summary>261218Cl 追加: 記号から (無ければ例外)</summary>
    public static Entry Get(string symbol) => Entries.FirstOrDefault(e => e.Symbol == symbol) ?? throw new ArgumentException($"'{symbol}' is not in the built-in LJ table.", nameof(symbol));

    /// <summary>261218Cl 追加 (作者 12-18: B2 の既定は調整した教材用の NiAl): σ_AB を混合則の値の 0.94 倍にする (codex2 I75-P P412。混合則のままでは B2 が力学的に不安定)</summary>
    public const double IllustrativeB2SigmaFactor = 0.94;
}
