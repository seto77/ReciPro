using System.Diagnostics.CodeAnalysis;
using ReciPro.Atomistics.Forces;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Neighbors;
using ReciPro.Atomistics.Numerics;

namespace ReciPro.Atomistics.Dynamics;

/// <summary>261216Cl 追加 (M2c): 完成状態 n から完成状態 n + 1 までの 1 歩を全部持つ積分器 (codex2 I1-D §3.6・X2-D §1.2 の 13 段)。M2c は固定セルの NVE (velocity Verlet) だけ。
/// CSVR (段 2・10) は M3、SCR (段 4〜6 のセルの伸縮) は M4 で、同じ順序の中に足す (NVE・NVT・NPT で別の積分ループを作らない)。
///
/// 状態: 完成状態と試行の 2 組 (<see cref="StepState"/>: 配列・セル・歩・U・W・K・T・P) を持つ。試行 (段 1〜11) は完成状態を読むだけで、試行の側に書く。
/// 段 12 は近接リストの Commit と 2 組の参照の入れ替えだけ (配列の確保・通知・検査を含まない。I13-D D17)。数値の異常では試行の側を捨て (近接リストは Discard)、完成状態は n のまま。
/// 位置は折り返した直交座標 r (Å) と整数の像 I を分けて持つ (連続の位置 = r + H·I)。力場には折り返した r だけを渡す (遠い座標で像の誤差を育てない。IForceProvider の契約)。
/// 時刻は足し込まず Step × Δt。
///
/// 契約 (I13-D D16・D19):
/// ・スレッド安全ではなく、再入もしない (1 つの計算スレッドから順に呼ぶ)。
/// ・渡した近接リストは、この積分器だけが使う (同時に 2 つの積分器へ渡さない。作った後は呼び出し側が Prepare・Commit・Discard・Invalidate を呼ばない)。
/// ・自由度 f の既定 3N − 3 は、重心の運動を除いた初速度を前提とする (除いていなければコンストラクタが拒む)。重心を拘束しない系 (Einstein 模型など) は f = 3N を渡す。
///   K は保持する速度の全運動エネルギー、E = K + U。NVE の各歩では重心の運動を除かない。
/// ・圧力 P = (2K + W)/(3V) は、力場の W が体積の微分と整合する (<see cref="VirialKind.ExtensiveEnergyConsistent"/>) ときだけ。参考の W (DiagnosticOnly) は W だけを持ち、P は null</summary>
public sealed class EnsembleStepper
{
    /// <summary>261216Cl 追加 (M2c): 重心の運動を除いたとみなす全運動量の無次元残差 ‖Σmᵢvᵢ‖/√(Σmᵢ²‖vᵢ‖²) の上限 (丸めだけなら √N·u ほど)</summary>
    internal const double MomentumResidualLimit = 1e-10;

    /// <summary>261216Cl 追加 (M2c): 1 回の折り返しで格子ベクトルを引き直す回数の上限 (悪条件のセルで遠い座標は 1 回では収まらない。無条件に繰り返すと面の上で往復して終わらない。I13-P P29)</summary>
    internal const int MaxWrapPasses = 4;

    readonly IForceProvider forces; // 261216Cl 追加 (M2c)
    readonly VirialKind virialKind; // 261216Cl 追加 (M2c): 力場の宣言 (W の null と P の有無の検査)
    readonly VerletList? neighbors; // 261216Cl 追加 (M2c): null なら毎歩すべての対
    readonly double[] massesU, halfKick; // 261216Cl 追加 (M2c): 質量 (u) と半キックの係数 kᵢ = Δt/(2C·mᵢ) (Å/fs per eV/Å)
    readonly double kineticPerTemperature; // 261216Cl 追加 (M2c): f·k_B/2 (T = K / これ)
    StepState current, trial; // 261216Cl 追加 (M2c): 完成状態と試行 (段 12 で入れ替える)

    /// <summary>261216Cl 追加 (M2c): 原子数 N</summary>
    public int AtomCount { get; }

    /// <summary>261216Cl 追加 (M2c): 時間刻み Δt (fs)</summary>
    public double TimeStepFs { get; }

    /// <summary>261216Cl 追加 (M2c): 温度の自由度 f (T = 2K/(f·k_B))。既定は 3N − 3 (重心の運動を除いた系)</summary>
    public int DegreesOfFreedom { get; }

    /// <summary>261216Cl 追加 (M2c): 完成状態の歩の番号 (初期状態が 0)</summary>
    public long Step => current.Step;

    /// <summary>261216Cl 追加 (M2c): 完成状態の物理時刻 (fs) = Step × Δt (足し込まないので丸めが溜まらない)</summary>
    public double TimeFs => current.Step * TimeStepFs;

    /// <summary>261216Cl 追加 (M2c): 完成状態のセル (NVE では初期のまま)</summary>
    public Cell Cell => current.Cell;

    /// <summary>261216Cl 追加 (M2c): 完成状態のポテンシャルエネルギー U (eV)</summary>
    public double PotentialEv => current.PotentialEv;

    /// <summary>261216Cl 追加 (M2c): 完成状態の運動エネルギー K = (C/2)Σmᵢ‖vᵢ‖² (eV)</summary>
    public double KineticEv => current.KineticEv;

    /// <summary>261216Cl 追加 (M2c): 完成状態の全エネルギー E = K + U (eV)</summary>
    public double TotalEnergyEv => current.KineticEv + current.PotentialEv;

    /// <summary>261216Cl 追加 (M2c): 完成状態の温度 T = 2K/(f·k_B) (K)</summary>
    public double TemperatureK => current.TemperatureK;

    /// <summary>261216Cl 追加 (M2c): 完成状態のビリアル W (eV)。力場が返さなければ (<see cref="VirialKind.Unavailable"/>) null</summary>
    public double? VirialEv => current.VirialEv;

    /// <summary>261216Cl 追加 (M2c): 完成状態の圧力 P = (2K + W)/(3V) (eV/Å³)。W が体積の微分と整合する力場のときだけ (ほかは null)</summary>
    public double? PressureEvPerA3 => current.PressureEvPerA3;

    /// <summary>261216Cl 追加 (M2c): 完成状態で力を計算した対の数 (r &lt; r_c)。診断用 (同じ数でも別の対のことがある。カットオフを横切った回数ではない。I13-D §6.4)</summary>
    public long PairsWithinCutoff => current.PairsWithinCutoff;

    // 261216Cl 追加 (M2c): 完成状態の配列の読み取り専用の参照。**次の TryAdvance・NegateVelocities の呼び出しの始まりまで**有効
    // (段 12 で配列が入れ替わり、試行の側として上書きされる)。計算スレッドの中ですぐ読む観測だけに使い、UI・保存へは写して渡す (codex2 I1-D §3.4)
    /// <summary>261216Cl 追加 (M2c): 折り返した直交座標 x (Å)。連続の位置は r + H·I</summary>
    public ReadOnlySpan<double> X => current.X;
    /// <summary>261216Cl 追加 (M2c): 折り返した直交座標 y (Å)</summary>
    public ReadOnlySpan<double> Y => current.Y;
    /// <summary>261216Cl 追加 (M2c): 折り返した直交座標 z (Å)</summary>
    public ReadOnlySpan<double> Z => current.Z;
    /// <summary>261216Cl 追加 (M2c): 整数の像 (a 軸の番号)</summary>
    public ReadOnlySpan<int> ImageX => current.Ix;
    /// <summary>261216Cl 追加 (M2c): 整数の像 (b 軸の番号)</summary>
    public ReadOnlySpan<int> ImageY => current.Iy;
    /// <summary>261216Cl 追加 (M2c): 整数の像 (c 軸の番号)</summary>
    public ReadOnlySpan<int> ImageZ => current.Iz;
    /// <summary>261216Cl 追加 (M2c): 速度 (Å/fs)</summary>
    public ReadOnlySpan<double> Vx => current.Vx;
    /// <summary>261216Cl 追加 (M2c): 速度 (Å/fs)</summary>
    public ReadOnlySpan<double> Vy => current.Vy;
    /// <summary>261216Cl 追加 (M2c): 速度 (Å/fs)</summary>
    public ReadOnlySpan<double> Vz => current.Vz;
    /// <summary>261216Cl 追加 (M2c): 完成状態の配置で評価した力 (eV/Å)</summary>
    public ReadOnlySpan<double> Fx => current.Fx;
    /// <summary>261216Cl 追加 (M2c): 力 (eV/Å)</summary>
    public ReadOnlySpan<double> Fy => current.Fy;
    /// <summary>261216Cl 追加 (M2c): 力 (eV/Å)</summary>
    public ReadOnlySpan<double> Fz => current.Fz;
    /// <summary>261216Cl 追加 (M2c): 質量 (u)</summary>
    public ReadOnlySpan<double> MassesU => massesU;

    /// <summary>261216Cl 追加 (M2c): 初期状態 (歩 0) を写して持ち (入力の配列は後で変えてよい)、その配置の力 F⁰・U・W を評価する。
    /// positionsA は折り返していなくてよい (<see cref="Wrap"/> で折り返し、その番号を初期の整数の像にする。ただし像を確かに決められる範囲。遠すぎれば力場・近接リストが拒む)。
    /// velocitiesAPerFs はそのまま使う。massesU は原子ごと (正で有限)。timeStepFs は正で有限。neighbors が null なら毎歩すべての対 (<see cref="NeighborView.AllPairs"/>) を渡す。
    /// 渡す近接リストは未使用のもの (型の説明の契約)。degreesOfFreedom の既定 (−1) は 3N − 3 で、1 ≤ f ≤ 3N。f = 3N − 3 なら重心の速度を除いた初速度でなければならない
    /// (全運動量の無次元残差 &gt; <see cref="MomentumResidualLimit"/> は ArgumentException。速度がすべて 0 は受ける)。
    /// 力場が固定結合 (FixedBonds) を要すれば NotSupportedException (M3 以降)。F⁰ の評価の失敗 (重なりなど) は力場・近接リストの例外のまま投げ、近接リストは確定しない</summary>
    public EnsembleStepper(IForceProvider forces, Cell cell, ReadOnlySpan<Vec3d> positionsA, ReadOnlySpan<Vec3d> velocitiesAPerFs, ReadOnlySpan<double> massesU,
        double timeStepFs, VerletList? neighbors = null, int degreesOfFreedom = -1)
    {
        // 1. 引数・力場の能力
        ArgumentNullException.ThrowIfNull(forces);
        ArgumentNullException.ThrowIfNull(cell);
        var n = positionsA.Length;
        if (n == 0) throw new ArgumentException("At least one atom is required.", nameof(positionsA));
        if (velocitiesAPerFs.Length != n) throw new ArgumentException($"Velocities have {velocitiesAPerFs.Length} atoms, positions {n}.", nameof(velocitiesAPerFs));
        if (massesU.Length != n) throw new ArgumentException($"Masses have {massesU.Length} atoms, positions {n}.", nameof(massesU));
        if (!(double.IsFinite(timeStepFs) && timeStepFs > 0)) throw new ArgumentOutOfRangeException(nameof(timeStepFs), timeStepFs, "Time step must be positive and finite.");
        var maxDegrees = (int)Math.Min(int.MaxValue, 3L * n);
        if (degreesOfFreedom == -1) degreesOfFreedom = maxDegrees - 3;
        if (degreesOfFreedom < 1 || degreesOfFreedom > maxDegrees)
            throw new ArgumentOutOfRangeException(nameof(degreesOfFreedom), degreesOfFreedom, $"Degrees of freedom must be between 1 and 3N = {maxDegrees} (the default 3N − 3 needs two or more atoms).");
        var capabilities = forces.Capabilities ?? throw new ArgumentException("Force provider has no capabilities.", nameof(forces));
        if (capabilities.Neighbors == NeighborRequirement.FixedBonds) throw new NotSupportedException("Force providers with fixed bonds are not supported yet.");
        // 3V が桁あふれするセルでは P の式が有限の 0 を返しうる (I13-D D22)
        if (!double.IsFinite(3 * cell.VolumeA3)) throw new ArgumentException($"Cell volume {cell.VolumeA3} A^3 is too large.", nameof(cell));

        // 2. 配列を確保して写し、位置を折り返す
        (this.forces, this.neighbors, virialKind, AtomCount, TimeStepFs, DegreesOfFreedom) = (forces, neighbors, capabilities.Virial, n, timeStepFs, degreesOfFreedom);
        kineticPerTemperature = 0.5 * degreesOfFreedom * PhysicalConstants.BoltzmannEvPerK;
        this.massesU = new double[n];
        halfKick = new double[n];
        current = new StepState(n, cell);
        trial = new StepState(n, cell);
        var (h, inverse, band) = (cell.H, cell.InverseH, WrapBand(cell));
        double px = 0, py = 0, pz = 0, momentumNorm = 0;
        var twice = new CompensatedSum();
        for (var i = 0; i < n; i++)
        {
            var m = massesU[i];
            if (!(double.IsFinite(m) && m > 0)) throw new ArgumentOutOfRangeException(nameof(massesU), m, $"Mass of atom {i} must be positive and finite.");
            var k = timeStepFs / (2 * PhysicalConstants.MassVelocityToEv * m);
            if (!(double.IsFinite(k) && k > 0)) throw new ArgumentOutOfRangeException(nameof(massesU), m, $"Mass of atom {i} is too large or too small for the time step {timeStepFs} fs.");
            (this.massesU[i], halfKick[i]) = (m, k);
            var (v, r) = (velocitiesAPerFs[i], positionsA[i]);
            if (!v.IsFinite) throw new ArgumentException($"Velocity of atom {i} is not finite.", nameof(velocitiesAPerFs));
            if (!r.IsFinite) throw new ArgumentException($"Position of atom {i} is not finite.", nameof(positionsA));
            (current.Vx[i], current.Vy[i], current.Vz[i]) = (v.X, v.Y, v.Z);
            (px, py, pz, momentumNorm) = (px + m * v.X, py + m * v.Y, pz + m * v.Z, momentumNorm + m * m * v.LengthSquared);
            twice.Add(m * v.LengthSquared);
            double x = r.X, y = r.Y, z = r.Z;
            int ix = 0, iy = 0, iz = 0;
            if (!Wrap(h, inverse, band, ref x, ref y, ref z, ref ix, ref iy, ref iz))
                throw new ArgumentException($"Position of atom {i} is too far from the cell to be wrapped.", nameof(positionsA));
            (current.X[i], current.Y[i], current.Z[i], current.Ix[i], current.Iy[i], current.Iz[i]) = (x, y, z, ix, iy, iz);
        }

        // 3. 初期の K・T と、f = 3N − 3 の前提 (重心の運動を除いた初速度)
        var kinetic = 0.5 * PhysicalConstants.MassVelocityToEv * twice.Value; // K = (C/2)Σmᵢ‖vᵢ‖² (段 9 と同じ式・同じ順)
        if (!(double.IsFinite(kinetic) && double.IsFinite(momentumNorm))) throw new ArgumentException("Initial kinetic energy is not finite.", nameof(velocitiesAPerFs));
        if (degreesOfFreedom == maxDegrees - 3 && momentumNorm > 0 && Math.Sqrt(px * px + py * py + pz * pz) > MomentumResidualLimit * Math.Sqrt(momentumNorm))
            throw new ArgumentException("Initial velocities carry center-of-mass motion, but the degrees of freedom 3N − 3 assume it has been removed (pass 3N to keep it).", nameof(velocitiesAPerFs));

        // 4〜7. 歩 0 の力 (完成状態はまだ無いので、出力は完成状態の配列に直接書く)。派生量の検査を通ってから近接リストを確定する (I13-D D17)
        var owns = false;
        try
        {
            var input = new ForceInput(cell, current.X, current.Y, current.Z);
            var view = neighbors is null ? NeighborView.AllPairs : neighbors.Prepare(input, 0);
            owns = neighbors is not null; // Prepare が例外で終わればここに来ない (自分が始めた試行だけを捨てる)
            var result = forces.Evaluate(input, view, new ForceOutput(current.Fx, current.Fy, current.Fz));
            if (!SetScalars(current, result, kinetic, 0, out var problem)) throw new ArgumentException($"Initial state is not valid: {problem}", nameof(positionsA));
            if (owns)
            {
                neighbors!.Commit();
                owns = false;
            }
        }
        finally
        {
            if (owns) neighbors!.Discard();
        }
    }

    /// <summary>261216Cl 追加 (M2c): 1 歩進める。成功すれば true で、完成状態が n + 1 になる。
    /// 数値の異常 (力場の <see cref="ForceEvaluationException"/>・非有限・像のあふれ) は false と failure を返し、完成状態・近接リスト・Step は n のまま (もう一度呼べば同じ n からやり直す)。
    /// それ以外の例外 (近接リストの幅の ArgumentException・対の数の上限の InvalidOperationException・力場の能力と結果の食い違い・手順の誤りなど) は、
    /// この試行で準備した近接リストを Discard してから投げ直す (完成状態は n のまま。I13-D D20: 実装の誤りを数値の異常に見せない)</summary>
    public bool TryAdvance([NotNullWhen(false)] out StepFailure? failure)
    {
        // 1. 試行を始める (NVE には条件も乱数も無い。M3・M4 でここに条件と乱数の写しを足す)
        var attempted = checked(current.Step + 1);
        var n = AtomCount;
        var cell = current.Cell;
        var (h, inverse, band) = (cell.H, cell.InverseH, WrapBand(cell));
        var dt = TimeStepFs;
        var next = trial;
        ReadOnlySpan<double> k = halfKick;
        ReadOnlySpan<double> cx = current.X, cy = current.Y, cz = current.Z, cvx = current.Vx, cvy = current.Vy, cvz = current.Vz, cfx = current.Fx, cfy = current.Fy, cfz = current.Fz;
        ReadOnlySpan<int> cix = current.Ix, ciy = current.Iy, ciz = current.Iz;
        Span<double> tx = next.X, ty = next.Y, tz = next.Z, tvx = next.Vx, tvy = next.Vy, tvz = next.Vz;
        Span<int> tix = next.Ix, tiy = next.Iy, tiz = next.Iz;

        // 3. 古い力で半キック vʰ = vⁿ + kᵢ·Fⁿ、6. 位置を進めて r = rⁿ + Δt·vʰ、折り返して像を足す (完成状態は読むだけ。像は全原子に書く: 試行の側には 2 歩前の値が残っている。I13-D D18)
        for (var i = 0; i < n; i++)
        {
            double vx = cvx[i] + k[i] * cfx[i], vy = cvy[i] + k[i] * cfy[i], vz = cvz[i] + k[i] * cfz[i];
            if (!(double.IsFinite(vx) && double.IsFinite(vy) && double.IsFinite(vz)))
                return Fail(out failure, attempted, StepStage.FirstHalfKick, StepFailureKind.NonFiniteState, i, FirstNonFinite(vx, vy, vz), $"Velocity of atom {i} (A/fs) became non-finite in the first half kick.");
            (tvx[i], tvy[i], tvz[i]) = (vx, vy, vz);
            double x = cx[i] + dt * vx, y = cy[i] + dt * vy, z = cz[i] + dt * vz;
            int ix = cix[i], iy = ciy[i], iz = ciz[i];
            if (!(double.IsFinite(x) && double.IsFinite(y) && double.IsFinite(z)))
                return Fail(out failure, attempted, StepStage.Drift, StepFailureKind.NonFiniteState, i, FirstNonFinite(x, y, z), $"Position of atom {i} (A) became non-finite.");
            if (!Wrap(h, inverse, band, ref x, ref y, ref z, ref ix, ref iy, ref iz))
                return Fail(out failure, attempted, StepStage.Drift, StepFailureKind.WrapFailed, i, x, $"Position of atom {i} could not be wrapped into the cell (image overflow or no convergence).");
            (tx[i], ty[i], tz[i], tix[i], tiy[i], tiz[i]) = (x, y, z, ix, iy, iz);
        }

        var stage = StepStage.Neighbors;
        var owns = false; // この試行で近接リストの Prepare に成功したか (I13-D D16: 自分が始めた試行だけを Discard する)
        try
        {
            // 7. 近接情報 (要れば候補の側に作り直す)、8. 新しい配置の力・U・W (試行の側に書く。完成状態の Fⁿ は出力先にしない)
            var input = new ForceInput(cell, next.X, next.Y, next.Z);
            var view = neighbors is null ? NeighborView.AllPairs : neighbors.Prepare(input, attempted);
            owns = neighbors is not null; // Prepare が例外で終わればここに来ない
            stage = StepStage.Forces;
            var result = forces.Evaluate(input, view, new ForceOutput(next.Fx, next.Fy, next.Fz));

            // 9. 新しい力で半キック vⁿ⁺¹ = vʰ + kᵢ·Fⁿ⁺¹。運動エネルギーも同じループで
            stage = StepStage.SecondHalfKick;
            ReadOnlySpan<double> tfx = next.Fx, tfy = next.Fy, tfz = next.Fz, m = massesU;
            var twice = new CompensatedSum();
            for (var i = 0; i < n; i++)
            {
                double vx = tvx[i] + k[i] * tfx[i], vy = tvy[i] + k[i] * tfy[i], vz = tvz[i] + k[i] * tfz[i];
                if (!(double.IsFinite(vx) && double.IsFinite(vy) && double.IsFinite(vz)))
                    return Fail(out failure, attempted, stage, StepFailureKind.NonFiniteState, i, FirstNonFinite(vx, vy, vz), $"Velocity of atom {i} (A/fs) became non-finite in the second half kick.");
                (tvx[i], tvy[i], tvz[i]) = (vx, vy, vz);
                twice.Add(m[i] * (vx * vx + vy * vy + vz * vz));
            }

            // 11. K・T・P・E と時刻を求めて検査
            stage = StepStage.Check;
            if (!SetScalars(next, result, 0.5 * PhysicalConstants.MassVelocityToEv * twice.Value, attempted, out var problem))
                return Fail(out failure, attempted, stage, StepFailureKind.NonFiniteState, -1, next.KineticEv, problem);

            // 12. 確定 (失敗しない: 近接リストの入れ替えと、完成状態・試行の参照の入れ替えだけ)
            if (owns)
            {
                neighbors!.Commit();
                owns = false;
            }
            (current, trial) = (next, current);
            failure = null;
            return true;
        }
        catch (ForceEvaluationException e)
        {
            failure = new StepFailure(attempted, stage, StepFailureKind.ForceEvaluation, e.Atom, e.OtherAtom, e.Value, e.Message, e.Kind);
            return false;
        }
        finally
        {
            if (owns) neighbors!.Discard();
        }
    }

    /// <summary>261216Cl 追加 (M2c): 完成状態の速度の向きをすべて反転する (時間反転の試験用)。位置・力・K・T・P は変わらない。完成状態の速度の参照を失効させる</summary>
    internal void NegateVelocities()
    {
        for (var i = 0; i < AtomCount; i++) (current.Vx[i], current.Vy[i], current.Vz[i]) = (-current.Vx[i], -current.Vy[i], -current.Vz[i]);
    }

    /// <summary>261216Cl 追加 (M2c): 力場の結果と K から、状態のスカラー (歩・U・W・K・T・P・対の数) を書く。非有限・力場の宣言との食い違いは false と理由。
    /// 力場の宣言と W の有無の食い違い (W を返すと宣言して null など) は力場の誤りなので InvalidOperationException (I13-D D21)</summary>
    bool SetScalars(StepState state, in ForceResult result, double kinetic, long step, out string problem)
    {
        var w = result.VirialEv;
        if ((virialKind == VirialKind.Unavailable) != (w is null) && virialKind != VirialKind.DiagnosticOnly)
            throw new InvalidOperationException($"Force provider declares virial {virialKind} but returned {(w is null ? "none" : "a value")}.");
        if (result.PairsWithinCutoff < 0) throw new InvalidOperationException($"Force provider returned a negative pair count {result.PairsWithinCutoff}.");
        double? pressure = virialKind == VirialKind.ExtensiveEnergyConsistent ? (2 * kinetic + w!.Value) / (3 * state.Cell.VolumeA3) : null;
        var temperature = kinetic / kineticPerTemperature;
        (state.Step, state.PotentialEv, state.KineticEv, state.TemperatureK, state.VirialEv, state.PressureEvPerA3, state.PairsWithinCutoff)
            = (step, result.PotentialEv, kinetic, temperature, w, pressure, result.PairsWithinCutoff);
        problem = !double.IsFinite(kinetic) ? "kinetic energy (eV) is not finite"
            : !double.IsFinite(temperature) ? "temperature (K) is not finite"
            : !double.IsFinite(result.PotentialEv) || !double.IsFinite(kinetic + result.PotentialEv) ? "potential or total energy (eV) is not finite"
            : w is { } wv && !double.IsFinite(wv) ? "virial (eV) is not finite"
            : pressure is { } p && !double.IsFinite(p) ? "pressure (eV/A^3) is not finite"
            : !double.IsFinite(step * TimeStepFs) ? "time (fs) is not finite"
            : "";
        return problem.Length == 0;
    }

    /// <summary>261216Cl 追加 (M2c): 折り返さずに受ける分率のはみ出しの幅 4ρ + 64u (ρ はセルの逆行列の残差。通常のセルで 10⁻¹⁴ ほど、悪条件のセルで 10⁻⁵ ほど。I13-P P29)</summary>
    static double WrapBand(Cell cell) => 4 * cell.InverseResidual + 64 * Cell.RoundingUnit;

    /// <summary>261216Cl 追加 (M2c): 位置を折り返す。分率 s = B·r の各成分が [−band, 1 + band] にあれば何もしない (面の上で丸めにより毎歩行き来しない)。
    /// 外れた成分は n = floor(s) (s − n が丸めで 1 になれば n + 1。<see cref="Cell.WrapFractional"/> と同じ端の規則) とし、直交座標から格子ベクトル H·n を引いて像に n を足す。
    /// 直交座標を H·(s − n) で作り直さないのは、動かない原子の座標に毎歩丸めを入れないため ((q − Hn) + H(I + n) = q + HI は n の選び方によらない。I13-P §3.1)。
    /// 帯が無いと、−10⁻¹⁷ のような負の微小な座標が L − 10⁻¹⁷ → L に丸められて、静止した対の採否が変わる (I13-D D18・I13-P §3.5 の反例。TS の力の不連続と丸めの帯)。
    /// 悪条件のセルでは 1 回で収まらないことがある (遠い座標は B の残差が座標の大きさに比例して効く) ので、引き直しを <see cref="MaxWrapPasses"/> 回まで繰り返す。
    /// 収まらない・像が int を超える・座標が非有限になれば false (位置と像は途中のまま。呼び出し側は捨てる)</summary>
    static bool Wrap(in Matrix3d h, in Matrix3d inverse, double band, ref double x, ref double y, ref double z, ref int ix, ref int iy, ref int iz)
    {
        for (var pass = 0; pass < MaxWrapPasses; pass++)
        {
            var s = inverse * new Vec3d(x, y, z);
            double nx = Shift(s.X), ny = Shift(s.Y), nz = Shift(s.Z);
            if (nx == 0 && ny == 0 && nz == 0) return true; // 非有限の s は Shift が NaN を返し、下の範囲の検査で false になる
            double jx = ix + nx, jy = iy + ny, jz = iz + nz; // 和は double で正確 (|n| が 2⁵² 未満なら)。範囲外・NaN は false
            if (!(Math.Abs(jx) <= int.MaxValue && Math.Abs(jy) <= int.MaxValue && Math.Abs(jz) <= int.MaxValue)) return false;
            x -= h.M00 * nx + h.M01 * ny + h.M02 * nz;
            y -= h.M10 * nx + h.M11 * ny + h.M12 * nz;
            z -= h.M20 * nx + h.M21 * ny + h.M22 * nz;
            (ix, iy, iz) = ((int)jx, (int)jy, (int)jz);
            if (!(double.IsFinite(x) && double.IsFinite(y) && double.IsFinite(z))) return false;
        }
        return false;

        double Shift(double s)
        {
            if (s >= -band && s <= 1 + band) return 0;
            var n = Math.Floor(s);
            return s - n >= 1 ? n + 1 : n;
        }
    }

    static double FirstNonFinite(double a, double b, double c) => !double.IsFinite(a) ? a : !double.IsFinite(b) ? b : c; // 261216Cl 追加 (M2c)

    static bool Fail(out StepFailure? failure, long attempted, StepStage stage, StepFailureKind kind, int atom, double value, string message) // 261216Cl 追加 (M2c)
    {
        failure = new StepFailure(attempted, stage, kind, atom, -1, value, message);
        return false;
    }

    /// <summary>261216Cl 追加 (M2c): 状態の 1 組 (SoA の配列とスカラー)。位置 (折り返した直交座標 Å)・整数の像・速度 (Å/fs)・力 (eV/Å)、セル・歩・U・W・K・T・P・対の数。
    /// 完成状態と試行の 2 組を段 12 で入れ替える (I13-D D23: スカラーも一緒に入れ替えて、代入の忘れや新旧の混在を防ぐ)。M4 ではセルも試行の側に書く</summary>
    sealed class StepState(int n, Cell cell)
    {
        public readonly double[] X = new double[n], Y = new double[n], Z = new double[n]; // 261216Cl 追加
        public readonly int[] Ix = new int[n], Iy = new int[n], Iz = new int[n]; // 261216Cl 追加
        public readonly double[] Vx = new double[n], Vy = new double[n], Vz = new double[n]; // 261216Cl 追加
        public readonly double[] Fx = new double[n], Fy = new double[n], Fz = new double[n]; // 261216Cl 追加
        public Cell Cell = cell; // 261216Cl 追加
        public long Step, PairsWithinCutoff; // 261216Cl 追加
        public double PotentialEv, KineticEv, TemperatureK; // 261216Cl 追加
        public double? VirialEv, PressureEvPerA3; // 261216Cl 追加
    }
}
