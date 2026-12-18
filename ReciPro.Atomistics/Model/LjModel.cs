namespace ReciPro.Atomistics.Model;

/// <summary>261218Cl 追加 (多元素化 E1、codex2 I75-D D517・I75-P P420): LJ の 1 種 (元素記号と σ・ε・質量)。尺度の検査は <see cref="LennardJonesScale"/> のもの</summary>
public sealed record LjSpecies
{
    /// <summary>261218Cl 追加: 元素記号 (表示・書き出しの名前。同じ模型の 2 種は別の記号)</summary>
    public string Symbol { get; }

    /// <summary>261218Cl 追加: σ・ε・質量</summary>
    public LennardJonesScale Scale { get; }

    /// <summary>261218Cl 追加</summary>
    public LjSpecies(string symbol, LennardJonesScale scale)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(symbol);
        ArgumentNullException.ThrowIfNull(scale);
        (Symbol, Scale) = (symbol, scale);
    }
}

/// <summary>261218Cl 追加 (多元素化 E1、codex2 I75): 1〜2 種の古典的な LJ 12-6 の模型。異種間は Lorentz–Berthelot (σ_AB = (σ_A + σ_B)/2、ε_AB = √(ε_A ε_B)) を既定に、
/// σ_AB・ε_AB を個別に上書きできる (例: B2 の教材用の NiAl は σ_AB を混合値の 0.94 倍。I75-P P412)。AB と BA は同じ値。
/// 作者 12-18「最初から高い品質を狙わない。古典的なモデルで十分」: 対ごとの切断 2.5σᵢⱼ とエネルギーのずらしだけで、末尾補正・多体の項は持たない。
/// 値の等価 (種と上書きが同じなら等しい。計画 <see cref="Runs.StandardHeatingPlan"/> の等価と manifest の照合が使う)</summary>
public sealed class LjModel : IEquatable<LjModel>
{
    readonly LjSpecies[] species;

    /// <summary>261218Cl 追加: 種 (1 つか 2 つ。番号 0 = A、1 = B)</summary>
    public IReadOnlyList<LjSpecies> Species => Array.AsReadOnly(species);

    /// <summary>261218Cl 追加: 種の数</summary>
    public int Count => species.Length;

    /// <summary>261218Cl 追加: 上書きした σ_AB・ε_AB (null なら混合則)</summary>
    public double? SigmaABOverrideA { get; }

    /// <summary>261218Cl 追加</summary>
    public double? EpsilonABOverrideEv { get; }

    /// <summary>261218Cl 追加: b が null なら単元素 (上書きは渡せない)。値は正で有限、2 種の記号は別</summary>
    public LjModel(LjSpecies a, LjSpecies? b = null, double? sigmaABA = null, double? epsilonABEv = null)
    {
        ArgumentNullException.ThrowIfNull(a);
        if (b is null && (sigmaABA is not null || epsilonABEv is not null)) throw new ArgumentException("A single-element model has no unlike pair to override.");
        if (b is not null && b.Symbol == a.Symbol) throw new ArgumentException($"The two species must be different elements (both are {a.Symbol}).", nameof(b));
        if (sigmaABA is { } s && !(double.IsFinite(s) && s > 0)) throw new ArgumentOutOfRangeException(nameof(sigmaABA), s, "Must be positive and finite.");
        if (epsilonABEv is { } e && !(double.IsFinite(e) && e > 0)) throw new ArgumentOutOfRangeException(nameof(epsilonABEv), e, "Must be positive and finite.");
        species = b is null ? [a] : [a, b];
        (SigmaABOverrideA, EpsilonABOverrideEv) = (sigmaABA, epsilonABEv);
    }

    /// <summary>261218Cl 追加: 単元素の模型 (従来の <see cref="LennardJonesScale"/> の入口。記号の既定は Ar)</summary>
    public static LjModel Single(LennardJonesScale scale, string symbol = "Ar") => new(new LjSpecies(symbol, scale));

    /// <summary>261218Cl 追加</summary>
    public bool Equals(LjModel? other) => other is not null && species.AsSpan().SequenceEqual(other.species)
        && Nullable.Equals(SigmaABOverrideA, other.SigmaABOverrideA) && Nullable.Equals(EpsilonABOverrideEv, other.EpsilonABOverrideEv);

    /// <summary>261218Cl 追加</summary>
    public override bool Equals(object? obj) => Equals(obj as LjModel);

    /// <summary>261218Cl 追加</summary>
    public override int GetHashCode() => HashCode.Combine(species[0], species.Length > 1 ? species[1] : null, SigmaABOverrideA, EpsilonABOverrideEv);

    /// <summary>261218Cl 追加: 種 i・j の対の σ (Å)・ε (eV)。同種は種の値そのもの (単元素の計算の順を変えない)</summary>
    public (double SigmaA, double EpsilonEv) Pair(int i, int j)
    {
        if ((uint)i >= (uint)species.Length || (uint)j >= (uint)species.Length) throw new ArgumentOutOfRangeException(i < 0 || i >= species.Length ? nameof(i) : nameof(j));
        if (i == j) return (species[i].Scale.SigmaA, species[i].Scale.EpsilonEv);
        LennardJonesScale a = species[0].Scale, b = species[1].Scale;
        return (SigmaABOverrideA ?? 0.5 * (a.SigmaA + b.SigmaA), EpsilonABOverrideEv ?? Math.Sqrt(a.EpsilonEv * b.EpsilonEv));
    }
}
