using ReciPro.Atomistics.Dynamics;
using ReciPro.Atomistics.Forces;
using ReciPro.Atomistics.Model;

namespace ReciPro.Atomistics.Runs;

/// <summary>261217Cl 追加 (M5a-1、設計書 §2.2・§8.12、codex2 I26-D D116・I26-P P117): MD Sandbox の標準の加熱実験の条件 (再現できる実験の入力)。
/// LJ (TS 模型) の FCC nc³ を静的平衡の格子定数で置き、系列 0 の初速度 (温度を合わせない、重心は除く) で始めた NPT (CSVR + 等方 SCR) を、
/// 低温の平衡化 → 低温の統計 → (利用者の加熱) → 高温の平衡化 → 高温の統計 と進める。
/// 温度・圧力・時間・圧縮率・距離は換算値 (LJ の単位) が原本で、物理単位の値は <see cref="Scale"/> から求める取得専用の性質 (積分器にはこれを渡す)。
/// 検査はコンストラクタで済ませる。性質は取得専用なので、with で検査を経ずに値を変えることはできない (I26-D D116)。歩数は long で、合計を checked で検査する。
/// 既定の値は M4d の標準実験 (BarostatStepperTests.StandardHeatingExperiment) と同じ軌跡になるようにしてある (試験は製品のこの型を使わない独立の参照として残す)。
/// 261218Cl 追加 (多元素化 E2、作者 12-18・codex2 I75): 模型 <see cref="Model"/> (1〜2 種の LJ) と格子 <see cref="Lattice"/> (FCC・固溶体・L1₂・B2)。
/// 換算値の単位は種 A の尺度 (<see cref="Scale"/>)。ただし時間刻みの単位は種の対の最短の時間尺度 τᵢⱼ = σᵢⱼ√(2μᵢⱼ C/εᵢⱼ) (μ は換算質量、I75-P P424。単元素は従来の Scale.TimeFs のまま)。
/// 熱浴・圧力浴の時定数と圧縮率は種 A の尺度 (古典的な遊びの模型なので、ここは凝らない。作者 12-18「最初から高い品質を狙わない」)</summary>
public sealed record StandardHeatingPlan
{
    /// <summary>261217Cl 追加: 静的平衡の格子定数 (σ 単位、r_c = 2.5σ の TS 模型)。× 3.405 Å が設計書 §2.2 の 5.276399659024653 Å に丸めまで一致する値</summary>
    public const double StaticLatticeConstantInSigma = 1.5496034240894723;

    /// <summary>261217Cl 追加: LJ の尺度 (既定は Ar)。261218Cl 追記 (E2): 多元素では種 A の尺度 (換算値の単位)</summary>
    public LennardJonesScale Scale { get; }

    /// <summary>261218Cl 追加 (E2): LJ の模型 (単元素の既定は Scale の 1 種で、記号は Ar)</summary>
    public LjModel Model { get; }

    /// <summary>261218Cl 追加 (E2): 格子の種類</summary>
    public LatticeKind Lattice { get; }

    /// <summary>261218Cl 追加 (E2): 固溶体の B の割合 (ほかの格子は 0)</summary>
    public double FractionB { get; }

    /// <summary>261217Cl 追加: 各方向の FCC の単位胞の数 (原子数は 4nc³)</summary>
    public int CellsPerEdge { get; }

    /// <summary>261217Cl 追加: 初期の格子定数 (σ 単位)</summary>
    public double LatticeConstantInSigma { get; }

    /// <summary>261217Cl 追加: 低温・高温の熱浴の目標温度 T* (換算)。初速度も低温の温度で引く</summary>
    public double LowTemperature { get; }

    /// <summary>261217Cl 追加</summary>
    public double HighTemperature { get; }

    /// <summary>261217Cl 追加: 圧力浴の目標圧力 P* (換算、圧縮を正)</summary>
    public double Pressure { get; }

    /// <summary>261217Cl 追加: 時間刻み Δt* (換算)</summary>
    public double TimeStep { get; }

    /// <summary>261217Cl 追加: 熱浴・圧力浴の時定数 τ_T*・τ_p* (換算)</summary>
    public double ThermostatTimeConstant { get; }

    /// <summary>261217Cl 追加</summary>
    public double BarostatTimeConstant { get; }

    /// <summary>261217Cl 追加: 圧力浴の圧縮率 κ* (換算、σ³/ε 単位)</summary>
    public double Compressibility { get; }

    /// <summary>261217Cl 追加: LJ のカットオフ r_c と近接リストの skin (σ 単位)</summary>
    public double CutoffInSigma { get; }

    /// <summary>261217Cl 追加</summary>
    public double SkinInSigma { get; }

    /// <summary>261217Cl 追加: 実行の守り。LJ の停止の距離と 1 歩の移動の上限 (σ 単位。codex2 I26 D114・P116 の 0.70σ・0.15σ)</summary>
    public double StopDistanceInSigma { get; }

    /// <summary>261217Cl 追加</summary>
    public double MaxDriftInSigma { get; }

    /// <summary>261217Cl 追加: 乱数の種 (初速度・熱浴・圧力浴の 3 系列)</summary>
    public ulong Seed { get; }

    /// <summary>261217Cl 追加: 平衡化・統計の区間の歩数と、統計の延長 1 回の歩数</summary>
    public long EquilibrationSteps { get; }

    /// <summary>261217Cl 追加</summary>
    public long StatisticsSteps { get; }

    /// <summary>261217Cl 追加</summary>
    public long ExtensionSteps { get; }

    /// <summary>261217Cl 追加: 既定は M4d の標準実験 (Ar、5³ = 500 原子、T* 0.30 → 0.50、P* 0.10、Δt* 0.002、τ_T* 0.5、τ_p* 2、κ* 0.02、r_c 2.5σ、skin 0.3σ、
    /// 停止 0.70σ、移動 0.15σ、seed 261216、平衡化 10,000 歩・統計 40,000 歩・延長 20,000 歩)。scale の null は Ar。
    /// 値の範囲の誤りは ArgumentOutOfRangeException、歩数の合計が long を超えれば OverflowException (どちらも積分器を作る前)。
    /// 261217Cl 追加 (I27-D D125・P123): 換算した物理単位の値 (格子定数・skin・移動の上限・カットオフ・刻み・両方の熱浴・圧力浴) も正で有限か検査する。高温は低温より高い (P128)</summary>
    public StandardHeatingPlan(LennardJonesScale? scale = null, int cellsPerEdge = 5, double latticeConstantInSigma = StaticLatticeConstantInSigma,
        double lowTemperature = 0.30, double highTemperature = 0.50, double pressure = 0.10, double timeStep = 0.002, double thermostatTimeConstant = 0.5,
        double barostatTimeConstant = 2, double compressibility = 0.02, double cutoffInSigma = 2.5, double skinInSigma = 0.3,
        double stopDistanceInSigma = 0.70, double maxDriftInSigma = 0.15, ulong seed = 261216,
        long equilibrationSteps = 10_000, long statisticsSteps = 40_000, long extensionSteps = 20_000,
        LjModel? model = null, LatticeKind lattice = LatticeKind.Fcc, double fractionB = 0) // 261218Cl 追加 (E2): model・lattice・fractionB
    {
        static void Positive(double value, string name)
        {
            if (!(double.IsFinite(value) && value > 0)) throw new ArgumentOutOfRangeException(name, value, "Must be positive and finite.");
        }
        if (cellsPerEdge is < 1 or > 256) throw new ArgumentOutOfRangeException(nameof(cellsPerEdge), cellsPerEdge, "Unit cells per edge must be 1 to 256 (at most 4·256³ atoms).");
        Positive(latticeConstantInSigma, nameof(latticeConstantInSigma));
        Positive(lowTemperature, nameof(lowTemperature));
        Positive(highTemperature, nameof(highTemperature));
        if (!(highTemperature > lowTemperature)) throw new ArgumentOutOfRangeException(nameof(highTemperature), highTemperature, "The heating experiment needs a higher second temperature."); // 261217Cl 追加 (I27-P P128): 冷却は区間の名前を一般化する段で
        if (!double.IsFinite(pressure)) throw new ArgumentOutOfRangeException(nameof(pressure), pressure, "Pressure must be finite.");
        Positive(timeStep, nameof(timeStep));
        Positive(thermostatTimeConstant, nameof(thermostatTimeConstant));
        Positive(barostatTimeConstant, nameof(barostatTimeConstant));
        Positive(compressibility, nameof(compressibility));
        if (!(double.IsFinite(cutoffInSigma) && cutoffInSigma > 1)) throw new ArgumentOutOfRangeException(nameof(cutoffInSigma), cutoffInSigma, "Cutoff must be finite and larger than sigma."); // I27-D D125: LJ と同じ
        Positive(skinInSigma, nameof(skinInSigma));
        if (!(stopDistanceInSigma >= LennardJonesTS.OverlapDistanceInSigma && stopDistanceInSigma < cutoffInSigma))
            throw new ArgumentOutOfRangeException(nameof(stopDistanceInSigma), stopDistanceInSigma, $"Stop distance must be at least {LennardJonesTS.OverlapDistanceInSigma} sigma and below the cutoff.");
        Positive(maxDriftInSigma, nameof(maxDriftInSigma));
        if (equilibrationSteps < 1) throw new ArgumentOutOfRangeException(nameof(equilibrationSteps), equilibrationSteps, "Must be at least one step.");
        if (statisticsSteps < 1) throw new ArgumentOutOfRangeException(nameof(statisticsSteps), statisticsSteps, "Must be at least one step.");
        if (extensionSteps < 1) throw new ArgumentOutOfRangeException(nameof(extensionSteps), extensionSteps, "Must be at least one step.");
        _ = checked(2 * (equilibrationSteps + statisticsSteps)); // 延長なしの全歩数が long に収まる

        //Scale = scale ?? LennardJonesScale.Argon; // 261218Cl 変更前 (E2)
        // 261218Cl 変更 (E2): 模型を渡したら尺度は種 A のもの (別の尺度を同時に渡せない)。格子の種の数と模型の種の数をそろえる
        if (model is not null && scale is not null && scale != model.SpeciesAt(0).Scale) throw new ArgumentException("Give either a scale or a model (the scale is that of species A).", nameof(scale));
        if (!Enum.IsDefined(lattice)) throw new ArgumentOutOfRangeException(nameof(lattice), lattice, "Unknown lattice.");
        Scale = model?.SpeciesAt(0).Scale ?? scale ?? LennardJonesScale.Argon;
        //Model = model ?? LjModel.Single(Scale); // 261218Cl 変更前 (I78-D D557)
        Model = model ?? LjModel.Assumed(Scale); // 261218Cl 変更 (I78-D D557): 尺度だけの入口の記号 Ar は仮定 (等価は同じ)
        if (Model.Count != CubicLattice.SpeciesCount(lattice))
            throw new ArgumentException($"The {lattice} lattice needs {CubicLattice.SpeciesCount(lattice)} species, the model has {Model.Count}.", nameof(model));
        if (lattice == LatticeKind.SolidSolution ? !(fractionB > 0 && fractionB < 1) : fractionB != 0)
            throw new ArgumentOutOfRangeException(nameof(fractionB), fractionB, "The fraction of B is for solid solutions only (0 < x < 1).");
        if (lattice == LatticeKind.SolidSolution) _ = CubicLattice.SolidSolutionCount(fractionB, CubicLattice.AtomsPerCell(lattice) * cellsPerEdge * cellsPerEdge * cellsPerEdge); // 261218Cl 追加 (I76-D D540)
        if ((Int128)CubicLattice.AtomsPerCell(lattice) * cellsPerEdge * cellsPerEdge * cellsPerEdge > FccLattice.MaxAtoms) throw new ArgumentOutOfRangeException(nameof(cellsPerEdge), cellsPerEdge, "Too many atoms.");
        (Lattice, FractionB) = (lattice, fractionB);
        (CellsPerEdge, LatticeConstantInSigma, LowTemperature, HighTemperature, Pressure, TimeStep) = (cellsPerEdge, latticeConstantInSigma, lowTemperature, highTemperature, pressure, timeStep);
        (ThermostatTimeConstant, BarostatTimeConstant, Compressibility, CutoffInSigma, SkinInSigma) = (thermostatTimeConstant, barostatTimeConstant, compressibility, cutoffInSigma, skinInSigma);
        (StopDistanceInSigma, MaxDriftInSigma, Seed) = (stopDistanceInSigma, maxDriftInSigma, seed);
        (EquilibrationSteps, StatisticsSteps, ExtensionSteps) = (equilibrationSteps, statisticsSteps, extensionSteps);

        // 261217Cl 追加 (I27-D D125): 物理単位へ換算した値も検査する (換算で +∞ になった移動の上限は守りを外し、高温の熱浴は Heat で初めて拒まれていた)。
        // セルの幅と skin の最終の判定は、初期状態を作る積分器・近接リストに任せる
        Positive(LatticeConstantA, nameof(LatticeConstantA));
        Positive(SkinA, nameof(SkinA));
        Positive(MaxDriftA, nameof(MaxDriftA));
        Positive(CutoffInSigma * Scale.SigmaA, "CutoffA");
        Positive(TimeStepFs, nameof(TimeStepFs));
        if (!double.IsNormal(0.5 * TimeStepFs)) throw new ArgumentOutOfRangeException(nameof(timeStep), TimeStepFs, "Half of the time step must be a normal number.");
        _ = Thermostat(high: false);
        _ = Thermostat(high: true);
        _ = Barostat;
    }

    /// <summary>261217Cl 追加: 原子数 4nc³。261218Cl 変更 (E2): 単位胞の原子数 × nc³ (B2 は 2nc³)</summary>
    //public int AtomCount => 4 * CellsPerEdge * CellsPerEdge * CellsPerEdge; // 261218Cl 変更前 (E2)
    public int AtomCount => AtomsPerCell * CellsPerEdge * CellsPerEdge * CellsPerEdge;

    /// <summary>261218Cl 追加 (E2): 単位胞の原子数</summary>
    public int AtomsPerCell => CubicLattice.AtomsPerCell(Lattice);

    /// <summary>261218Cl 追加 (E2): 歩 0 の超格子 (静的平衡の格子定数) と原子 ID ごとの種の番号。固溶体の割り当ては seed から (系列 7)</summary>
    public (LatticeConfiguration Lattice, int[] Species) Build() => CubicLattice.Build(Lattice, LatticeConstantA, CellsPerEdge, FractionB, Seed);

    /// <summary>261218Cl 追加 (E2): 原子 ID ごとの質量 (u)</summary>
    public double[] MassesU(int[] species)
    {
        ArgumentNullException.ThrowIfNull(species);
        var masses = new double[species.Length];
        for (var i = 0; i < masses.Length; i++) masses[i] = Model.SpeciesAt(species[i]).Scale.MassU;
        return masses;
    }

    /// <summary>261218Cl 追加 (E2、I75-P P424): 時間刻みの単位 (fs)。単元素は Scale.TimeFs、多元素は種の対の最短の τᵢⱼ = σᵢⱼ√(2μᵢⱼ C/εᵢⱼ) (μᵢⱼ = mᵢmⱼ/(mᵢ + mⱼ))</summary>
    public double TimeUnitFs
    {
        get
        {
            if (Model.Count == 1) return Scale.TimeFs;
            var tau = double.PositiveInfinity;
            for (var i = 0; i < Model.Count; i++)
                for (var j = i; j < Model.Count; j++)
                {
                    var (sigma, epsilon) = Model.Pair(i, j);
                    double mi = Model.SpeciesAt(i).Scale.MassU, mj = Model.SpeciesAt(j).Scale.MassU;
                    tau = Math.Min(tau, sigma * Math.Sqrt(2 * (mi * mj / (mi + mj)) * PhysicalConstants.MassVelocityToEv / epsilon));
                }
            return tau;
        }
    }

    /// <summary>261218Cl 追加 (E2): 模型と格子の静的平衡 (0 K・圧力 0) の格子定数 (種 A の σ 単位)。実際の超格子 (固溶体は seed の割り当て) の U(a) を全対で求め、
    /// a/σ_A = 0.8〜3.6 を 0.01 刻みで粗く探してから黄金分割で詰める。切断の外で力は不連続だが U は連続 (I75-D D522: 固溶体の原子に残る力や規則相の安定性はこれでは分からない。
    /// 古典的な遊びの模型として、動かしてみて崩れれば実行中の診断で知らせる)。単元素の FCC は <see cref="StaticLatticeConstantInSigma"/> を使う。
    /// 261218Cl 追加 (I76-D D537・D538・D549): 最良点が探索の端か、隣がセル不足 (∞) なら極小を挟んでいないので ArgumentException。
    /// 切断の殻で極小が複数あるとき、選ぶのは刻みの上で最も低いもの (初期の格子定数の近似。例: B2 の Pb–Ne と Ne–Pb で 0.3 % 違う。作者 12-18「高い品質を狙わない」)</summary>
    public static double MinimizeStaticLatticeConstant(LjModel model, LatticeKind lattice, int cellsPerEdge, double fractionB = 0, ulong seed = 261216, double cutoffInSigma = 2.5)
    {
        ArgumentNullException.ThrowIfNull(model);
        if (model.Count != CubicLattice.SpeciesCount(lattice)) throw new ArgumentException($"The {lattice} lattice needs {CubicLattice.SpeciesCount(lattice)} species, the model has {model.Count}.", nameof(model)); // 261218Cl 追加 (I76-D D549)
        var sigma = model.SpeciesAt(0).Scale.SigmaA;
        var species = CubicLattice.Build(lattice, sigma, cellsPerEdge, fractionB, seed).Species;
        var lj = new LennardJonesTS(model, species, cutoffInSigma);
        double Energy(double aInSigma)
        {
            var (l, _) = CubicLattice.Build(lattice, aInSigma * sigma, cellsPerEdge, fractionB, seed);
            var n = l.PositionsA.Length;
            double[] x = new double[n], y = new double[n], z = new double[n], fx = new double[n], fy = new double[n], fz = new double[n];
            for (var i = 0; i < n; i++) (x[i], y[i], z[i]) = l.PositionsA[i];
            try { return lj.Evaluate(new ForceInput(l.Cell, x, y, z), NeighborView.AllPairs, new ForceOutput(fx, fy, fz)).PotentialEv; }
            catch (ArgumentException) { return double.PositiveInfinity; } // セルが切断に対して小さすぎる
            catch (ForceEvaluationException) { return double.PositiveInfinity; }
        }
        //double best = double.NaN, bestEnergy = double.PositiveInfinity; // 261218Cl 変更前 (I76-D D537: 0.9〜2.4 で、端を平衡として返していた)
        //for (var k = 90; k <= 240; k++)
        // 261218Cl 変更 (I76-D D537): 0.8〜3.6 で探し、最良点が端か隣が ∞ なら拒む
        const int first = 80, last = 360;
        double best = double.NaN, bestEnergy = double.PositiveInfinity;
        for (var k = first; k <= last; k++)
        {
            var e = Energy(k / 100.0);
            if (e < bestEnergy) (best, bestEnergy) = (k / 100.0, e);
        }
        if (double.IsNaN(best) || Math.Round(best * 100) is first or last || double.IsPositiveInfinity(Energy(best - 0.01)) || double.IsPositiveInfinity(Energy(best + 0.01)))
            throw new ArgumentException($"No static equilibrium was found between {first / 100.0} and {last / 100.0} sigma that fits the cell and the cutoff (best {best}); change the parameters or use more unit cells.");
        double lo = best - 0.01, hi = best + 0.01, g = (Math.Sqrt(5) - 1) / 2;
        double c = hi - g * (hi - lo), d = lo + g * (hi - lo), ec = Energy(c), ed = Energy(d);
        for (var k = 0; k < 60; k++)
            if (ec < ed)
            {
                (hi, d, ed) = (d, c, ec);
                c = hi - g * (hi - lo);
                ec = Energy(c);
            }
            else
            {
                (lo, c, ec) = (c, d, ed);
                d = lo + g * (hi - lo);
                ed = Energy(d);
            }
        return 0.5 * (lo + hi);
    }

    /// <summary>261217Cl 追加: 延長なしの全歩数 2 × (平衡化 + 統計)</summary>
    public long TotalSteps => 2 * (EquilibrationSteps + StatisticsSteps);

    /// <summary>261217Cl 追加: 物理単位の値 (Å・K・eV/Å³・fs・Å³/eV)。換算値 × 単位 (圧縮率は ÷ 圧力の単位)</summary>
    public double LatticeConstantA => LatticeConstantInSigma * Scale.SigmaA;

    /// <summary>261217Cl 追加</summary>
    public double LowTemperatureK => LowTemperature * Scale.TemperatureK;

    /// <summary>261217Cl 追加</summary>
    public double HighTemperatureK => HighTemperature * Scale.TemperatureK;

    /// <summary>261217Cl 追加</summary>
    public double PressureEvPerA3 => Pressure * Scale.PressureEvPerA3;

    /// <summary>261217Cl 追加。261218Cl 変更 (E2): 単位は <see cref="TimeUnitFs"/> (単元素は従来の Scale.TimeFs)</summary>
    //public double TimeStepFs => TimeStep * Scale.TimeFs; // 261218Cl 変更前 (E2)
    public double TimeStepFs => TimeStep * TimeUnitFs;

    /// <summary>261217Cl 追加</summary>
    public double SkinA => SkinInSigma * Scale.SigmaA;

    /// <summary>261217Cl 追加</summary>
    public double MaxDriftA => MaxDriftInSigma * Scale.SigmaA;

    /// <summary>261217Cl 追加: 熱浴の条件 (低温か高温)</summary>
    public ThermostatConditions Thermostat(bool high) => new((high ? HighTemperature : LowTemperature) * Scale.TemperatureK, ThermostatTimeConstant * Scale.TimeFs);

    /// <summary>261217Cl 追加: 圧力浴の条件</summary>
    public BarostatConditions Barostat => new(PressureEvPerA3, BarostatTimeConstant * Scale.TimeFs, Compressibility / Scale.PressureEvPerA3);
}
