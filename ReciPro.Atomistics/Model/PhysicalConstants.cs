namespace ReciPro.Atomistics.Model;

/// <summary>261216Cl 追加: 計算の核の物理定数と換算係数 (CODATA 2022)。
/// 核の単位は 位置 Å・速度 Å/fs・時間 fs・力 eV/Å・エネルギー eV・質量 u・温度 K・圧力 eV/Å³・圧縮率 Å³/eV。
/// 換算の原本はここだけに置く (各ファイルに 103.64… のような丸めた数を書かない)。版 <see cref="CodataEdition"/> は計算の来歴に記録する。</summary>
public static class PhysicalConstants
{
    /// <summary>261216Cl 追加: 定数の版。来歴に残し、将来 CODATA を更新しても保存済みの条件が黙って変わらないようにする</summary>
    public const string CodataEdition = "CODATA 2022";

    /// <summary>261216Cl 追加: 原子質量定数 mᵤ [kg] (CODATA 2022。2018 は 1.66053906660e-27 で、C が相対 1.4×10⁻⁹ 違う)</summary>
    public const double AtomicMassKg = 1.66053906892e-27;

    /// <summary>261216Cl 追加: 電気素量 e [C] = 1 eV を J で表した値 (SI の定義で厳密)</summary>
    public const double ElectronVoltJ = 1.602176634e-19;

    /// <summary>261216Cl 追加: Boltzmann 定数 [J/K] (SI の定義で厳密)</summary>
    public const double BoltzmannJPerK = 1.380649e-23;

    /// <summary>261216Cl 追加: Boltzmann 定数 [eV/K] ≈ 8.617333262145177×10⁻⁵</summary>
    public const double BoltzmannEvPerK = BoltzmannJPerK / ElectronVoltJ;

    /// <summary>261216Cl 追加: C = 1 u·(Å/fs)² を eV で表した値 ≈ 103.64269667160805 (= mᵤ·10¹⁰/e、1 Å/fs = 10⁵ m/s)。
    /// 運動エネルギー K = (C/2)Σmᵢ‖vᵢ‖²、加速度 aᵢ = Fᵢ/(C·mᵢ)、初期速度の成分の標準偏差 √[k_B T/(C·mᵢ)] の 3 か所で同じ値を使う。ビリアルには入らない</summary>
    public const double MassVelocityToEv = AtomicMassKg * 1e10 / ElectronVoltJ;

    /// <summary>261216Cl 追加: 1 eV/Å³ を GPa で表した値 = 160.2176634 (= e·10³⁰/10⁹)。
    /// ⚠ 圧縮率は逆向き: κ[Å³/eV] = 160.2176634 × κ[GPa⁻¹]</summary>
    public const double EvPerA3ToGPa = ElectronVoltJ * 1e21;
}
