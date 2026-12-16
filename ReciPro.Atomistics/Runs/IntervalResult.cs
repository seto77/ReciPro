using ReciPro.Atomistics.Numerics;

namespace ReciPro.Atomistics.Runs;

/// <summary>261217Cl 追加 (M5b-2a、設計書 §8.12「M5b の統計の仕様」、codex2 I28-D D154・I28-P P150): 区間の H_eff の漂いの診断 (積分の健全性の目安。平衡の判定には使わない)。
/// 終点差 = (区間の最後の歩の累計 − b の累計)/(Nε) (無次元。標本の間隔で区間が割り切れなくても正確)。傾きは熱力学の標本で t = (Step − b)·Δt/1000 ps、
/// y = (累計 − b の累計)/(Nε) の最小二乗の傾き (ps⁻¹。標本が 2 点未満なら null)。傾き × 区間の時間 (無次元)。回帰の誤差は独立の仮定に依るので SE として出さない。
/// 261217Cl 追加 (I30-D D175・I30-P P165): 非有限の量は null (Nε・時間のあふれ、終点差のあふれ、傾き × 時間のあふれ。UI へ非有限を渡さない)</summary>
internal readonly record struct DriftDiagnostic(double? EndpointPerAtomEpsilon, double? SlopePerPs, double? SlopeTimesDuration, double? DurationPs)
{
    /// <summary>261217Cl 追加: 区間の標本と、原子数・ε (eV)・時間刻み (fs) から</summary>
    public static DriftDiagnostic From(SegmentSamples samples, int atomCount, double epsilonEv, double timeStepFs)
    {
        if (atomCount < 1) throw new ArgumentOutOfRangeException(nameof(atomCount), atomCount, "At least one atom is needed.");
        if (!(epsilonEv > 0 && double.IsFinite(epsilonEv))) throw new ArgumentOutOfRangeException(nameof(epsilonEv), epsilonEv, "Epsilon must be positive and finite.");
        if (!(timeStepFs > 0 && double.IsFinite(timeStepFs))) throw new ArgumentOutOfRangeException(nameof(timeStepFs), timeStepFs, "The time step must be positive and finite.");
        static double? Finite(double v) => double.IsFinite(v) ? v : null;
        var scale = atomCount * epsilonEv;
        var (b, baseDrift) = (samples.BaseStep, samples.BaseDriftEv);
        var duration = Finite((samples.LastStep - b) * timeStepFs / 1000);
        if (!double.IsFinite(scale)) return new DriftDiagnostic(null, null, null, duration); // I30-P P165: 黙って 0 にしない
        var endpoint = Finite((samples.LastDriftEv - baseDrift) / scale);
        var thermodynamic = samples.Thermodynamic;
        var n = thermodynamic.Count;
        if (n < 2) return new DriftDiagnostic(endpoint, null, null, duration);
        CompensatedSum st = new(), sy = new();
        foreach (var x in thermodynamic)
        {
            st.Add((x.Step - b) * timeStepFs / 1000);
            sy.Add((x.EffectiveDriftEv - baseDrift) / scale);
        }
        double mt = st.Value / n, my = sy.Value / n;
        CompensatedSum sty = new(), stt = new();
        foreach (var x in thermodynamic)
        {
            double t = (x.Step - b) * timeStepFs / 1000 - mt, y = (x.EffectiveDriftEv - baseDrift) / scale - my;
            sty.Add(t * y);
            stt.Add(t * t);
        }
        var slope = sty.Value / stt.Value;
        if (!(stt.Value > 0 && double.IsFinite(slope))) return new DriftDiagnostic(endpoint, null, null, duration); // I29-D D164
        return new DriftDiagnostic(endpoint, slope, duration is double d ? Finite(slope * d) : null, duration); // I30-P P165: 積のあふれ
    }
}

/// <summary>261217Cl 追加 (M5b-2b、codex2 I28-P P151・I28-D D155・I29-D D167・I29-P P161): 平衡化の区間の最後の診断 (記録と表示の印だけ。延長の判定にはまだ使わない)。
/// 最後の 5,000 歩 (区間が短ければ区間全体) を前後半に分け、符号つきで B_T = ⟨T⟩窓/T₀ − 1、D_T = (⟨T⟩後 − ⟨T⟩前)/T₀、D_a = (ā後 − ā前)/ā窓。
/// 印は候補 A (|B_T| &gt; 5 % または |D_a| &gt; 0.5 %、ちょうどは通す。D_T は記録だけ)。8 seed の予備測定 (D167・P161) で標準の 10,000 歩は低温・高温とも 0/8、
/// 5,000 歩なら 7〜8/8。自動延長の判定は独立の seed で検証してから。前後半のどちらかに標本が無ければ診断できない (<see cref="IsDiagnosable"/>、印は立てない)。
/// 261217Cl 追加 (I30-D D170・D171・I30-P P163・P164): 温度は uᵢ = Tᵢ − T₀ の補償和の平均で B_T = ⟨u⟩窓/T₀、D_T = (⟨u⟩後 − ⟨u⟩前)/T₀ (目標と同じ定数列は正確に 0、
/// ちょうど 5 % が丸めで外へ出ない)。格子定数の平均も補償和。非有限の値と、正で有限でない ā窓 は null (診断できない)。
/// 261217Cl 追加 (I31-P・I31-D D185): 平均を標本数で割る丸めと ā窓 の丸めで、正確にちょうどの値でも数 ulp 外へ出る (T₀ = 35.334 に 37.1007 K、399a₂ = 401a₁ など)。
/// 一般の値で境目を正確に保つことはできないので、目安との比較は丸めの範囲 (<see cref="BoundaryTolerance"/>、相対 10⁻¹²) を含めて通す (作者の方針: 一致は丸め誤差の範囲で判定)</summary>
internal readonly record struct EquilibrationDiagnostic(long WindowSteps, double TargetTemperatureK, double? TemperatureDeviation, double? TemperatureChange, double? LatticeChange)
{
    /// <summary>261217Cl 追加 (I29-D D167): 3 つの量がそろい、どれも有限か (標本不足・数値の異常を正常な平衡化と取り違えない。I30-D D170・I30-P P163)</summary>
    public bool IsDiagnosable => TemperatureDeviation is double b && double.IsFinite(b) && TemperatureChange is double t && double.IsFinite(t)
        && LatticeChange is double a && double.IsFinite(a);

    /// <summary>261217Cl 追加: 窓の長さ (歩)</summary>
    public const long DefaultWindowSteps = 5000;

    /// <summary>261217Cl 追加: 印の目安</summary>
    public const double TemperatureDeviationLimit = 0.05, LatticeChangeLimit = 0.005;

    /// <summary>261217Cl 追加 (I31-P・I31-D D185): 目安との比較で通す丸めの範囲 (相対)。統計の揺らぎ (相対 10⁻³ 以上) よりはるかに小さく、平均の丸め (相対 10⁻¹⁴ 程度) より大きい</summary>
    public const double BoundaryTolerance = 1e-12;

    /// <summary>261217Cl 追加: 診断でき、目安を超えた量があるか (診断できなければ立てない。I30-D D170・I30-P P163: 標本 1 つの B_T だけで立てていた)。
    /// 261217Cl 変更 (I31): 目安の丸めの範囲 (<see cref="BoundaryTolerance"/>) までは通す</summary>
    public bool Flagged => IsDiagnosable && (Math.Abs(TemperatureDeviation!.Value) > TemperatureDeviationLimit * (1 + BoundaryTolerance)
        || Math.Abs(LatticeChange!.Value) > LatticeChangeLimit * (1 + BoundaryTolerance));

    /// <summary>261217Cl 追加: 平衡化の区間の標本と目標温度 (K) から。窓は区間の最後の歩から数える</summary>
    public static EquilibrationDiagnostic From(SegmentSamples samples, double targetTemperatureK, long windowSteps = DefaultWindowSteps)
    {
        if (!(targetTemperatureK > 0 && double.IsFinite(targetTemperatureK))) throw new ArgumentOutOfRangeException(nameof(targetTemperatureK), targetTemperatureK, "The target must be positive and finite.");
        if (windowSteps < 2) throw new ArgumentOutOfRangeException(nameof(windowSteps), windowSteps, "The window needs at least two steps.");
        var last = samples.LastStep;
        var window = Math.Min(windowSteps, last - samples.BaseStep);
        var (start, middle) = (last - window, last - window / 2);
        // 前半 (start, middle]・後半 (middle, last] と窓全体の補償和 (歩は増える順なので後ろから窓の始まりまで)
        CompensatedSum u1 = new(), u2 = new(), u = new(), a1 = new(), a2 = new(), a = new();
        long n1 = 0, n2 = 0;
        var thermodynamic = samples.Thermodynamic;
        for (var i = thermodynamic.Count - 1; i >= 0 && thermodynamic[i].Step > start; i--)
        {
            var (dt, lattice) = (thermodynamic[i].TemperatureK - targetTemperatureK, thermodynamic[i].LatticeConstantA);
            if (thermodynamic[i].Step > middle) { u2.Add(dt); a2.Add(lattice); n2++; }
            else { u1.Add(dt); a1.Add(lattice); n1++; }
            u.Add(dt);
            a.Add(lattice);
        }
        static double? Finite(double v) => double.IsFinite(v) ? v : null;
        double? deviation = n1 + n2 == 0 ? null : Finite(u.Value / (n1 + n2) / targetTemperatureK), change = null, latticeChange = null;
        if (n1 > 0 && n2 > 0)
        {
            change = Finite((u2.Value / n2 - u1.Value / n1) / targetTemperatureK);
            var mean = a.Value / (n1 + n2);
            if (mean > 0 && double.IsFinite(mean)) latticeChange = Finite((a2.Value / n2 - a1.Value / n1) / mean);
        }
        return new EquilibrationDiagnostic(window, targetTemperatureK, deviation, change, latticeChange);
    }
}

/// <summary>261217Cl 追加 (M5b-2a、codex2 I29-D D162〜D164・I29-P P158・P159): 1 つの区間の不変の結果。区間の識別は (RunId, Segment, BaseStep)。
/// ThroughStep は観測を終えた最後の歩 (<see cref="SegmentSamples.LastStep"/>。観測者の失敗で積分だけ進んだ歩は含まない)、EndStep は作った時点の予定の終わり。
/// 区間の終わりまで観測した結果 (IsComplete) だけに版 (1, 2, … 延長して終わるたび) を付け、途中の結果の Version は null (表示の頻度で版が変わらない)。
/// 統計の状態 (各 Estimate) と区間の完了は別のもの (40,000 歩で完了しても ā は暫定)。標本の一覧は参照しない。
/// 261217Cl 追加 (A1a、codex2 I40-D D217・D218): Displacements は統計の区間の原子ごとの平均位置と変位の共分散 (平衡化の区間は null。原子ごとの表は版のある結果だけ)</summary>
//internal sealed record IntervalResult(Guid RunId, RunSegment Segment, long BaseStep, long ThroughStep, long EndStep, long? Version, int ObservationVersion, int StatisticsVersion,
//    long ThermodynamicSamples, long StructuralSamples, SegmentStatistics Statistics, DriftDiagnostic Drift, EquilibrationDiagnostic? Equilibration) // 261217Cl 変更前
internal sealed record IntervalResult(Guid RunId, RunSegment Segment, long BaseStep, long ThroughStep, long EndStep, long? Version, int ObservationVersion, int StatisticsVersion,
    long ThermodynamicSamples, long StructuralSamples, SegmentStatistics Statistics, DriftDiagnostic Drift, EquilibrationDiagnostic? Equilibration,
    AtomicDisplacementStatistics? Displacements = null)
{
    /// <summary>261217Cl 追加: 観測の定義 (間隔・量・選んだ原子) と統計の算法 (ブロック・判定) の版。変えたら上げる。
    /// 261217Cl 変更 (A1a): 原子ごとの変位を足したので観測 2・統計 2 (I40-D D218)</summary>
    //public const int CurrentObservationVersion = 1, CurrentStatisticsVersion = 1; // 261217Cl 変更前
    public const int CurrentObservationVersion = 2, CurrentStatisticsVersion = 2;

    /// <summary>261217Cl 追加: 予定の終わりまで観測した結果か</summary>
    public bool IsComplete => ThroughStep == EndStep;
}
