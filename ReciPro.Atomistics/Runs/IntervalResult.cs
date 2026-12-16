using ReciPro.Atomistics.Numerics;

namespace ReciPro.Atomistics.Runs;

/// <summary>261217Cl 追加 (M5b-2a、設計書 §8.12「M5b の統計の仕様」、codex2 I28-D D154・I28-P P150): 区間の H_eff の漂いの診断 (積分の健全性の目安。平衡の判定には使わない)。
/// 終点差 = (区間の最後の歩の累計 − b の累計)/(Nε) (無次元。標本の間隔で区間が割り切れなくても正確)。傾きは熱力学の標本で t = (Step − b)·Δt/1000 ps、
/// y = (累計 − b の累計)/(Nε) の最小二乗の傾き (ps⁻¹。標本が 2 点未満なら null)。傾き × 区間の時間 (無次元)。回帰の誤差は独立の仮定に依るので SE として出さない</summary>
internal readonly record struct DriftDiagnostic(double EndpointPerAtomEpsilon, double? SlopePerPs, double? SlopeTimesDuration, double DurationPs)
{
    /// <summary>261217Cl 追加: 区間の標本と、原子数・ε (eV)・時間刻み (fs) から</summary>
    public static DriftDiagnostic From(SegmentSamples samples, int atomCount, double epsilonEv, double timeStepFs)
    {
        if (atomCount < 1) throw new ArgumentOutOfRangeException(nameof(atomCount), atomCount, "At least one atom is needed.");
        if (!(epsilonEv > 0 && double.IsFinite(epsilonEv))) throw new ArgumentOutOfRangeException(nameof(epsilonEv), epsilonEv, "Epsilon must be positive and finite.");
        if (!(timeStepFs > 0 && double.IsFinite(timeStepFs))) throw new ArgumentOutOfRangeException(nameof(timeStepFs), timeStepFs, "The time step must be positive and finite.");
        var scale = atomCount * epsilonEv;
        var (b, baseDrift) = (samples.BaseStep, samples.BaseDriftEv);
        var duration = (samples.LastStep - b) * timeStepFs / 1000;
        var endpoint = (samples.LastDriftEv - baseDrift) / scale;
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
        return new DriftDiagnostic(endpoint, slope, slope * duration, duration);
    }
}

/// <summary>261217Cl 追加 (M5b-2b、codex2 I28-P P151・I28-D D155・I29-D D167・I29-P P161): 平衡化の区間の最後の診断 (記録と表示の印だけ。延長の判定にはまだ使わない)。
/// 最後の 5,000 歩 (区間が短ければ区間全体) を前後半に分け、符号つきで B_T = ⟨T⟩窓/T₀ − 1、D_T = (⟨T⟩後 − ⟨T⟩前)/T₀、D_a = (ā後 − ā前)/ā窓。
/// 印は候補 A (|B_T| &gt; 5 % または |D_a| &gt; 0.5 %、ちょうどは通す。D_T は記録だけ)。8 seed の予備測定 (D167・P161) で標準の 10,000 歩は低温・高温とも 0/8、
/// 5,000 歩なら 7〜8/8。自動延長の判定は独立の seed で検証してから。前後半のどちらかに標本が無ければ診断できない (<see cref="IsDiagnosable"/>、印は立てない)</summary>
internal readonly record struct EquilibrationDiagnostic(long WindowSteps, double TargetTemperatureK, double? TemperatureDeviation, double? TemperatureChange, double? LatticeChange)
{
    /// <summary>261217Cl 追加 (I29-D D167): 3 つの量がそろうか (標本不足を正常な平衡化と取り違えない)</summary>
    public bool IsDiagnosable => TemperatureDeviation.HasValue && TemperatureChange.HasValue && LatticeChange.HasValue;

    /// <summary>261217Cl 追加: 窓の長さ (歩)</summary>
    public const long DefaultWindowSteps = 5000;

    /// <summary>261217Cl 追加: 印の目安</summary>
    public const double TemperatureDeviationLimit = 0.05, LatticeChangeLimit = 0.005;

    /// <summary>261217Cl 追加: 目安を超えた量があるか (値の無い量は数えない)</summary>
    public bool Flagged => Math.Abs(TemperatureDeviation ?? 0) > TemperatureDeviationLimit || Math.Abs(LatticeChange ?? 0) > LatticeChangeLimit;

    /// <summary>261217Cl 追加: 平衡化の区間の標本と目標温度 (K) から。窓は区間の最後の歩から数える</summary>
    public static EquilibrationDiagnostic From(SegmentSamples samples, double targetTemperatureK, long windowSteps = DefaultWindowSteps)
    {
        if (!(targetTemperatureK > 0 && double.IsFinite(targetTemperatureK))) throw new ArgumentOutOfRangeException(nameof(targetTemperatureK), targetTemperatureK, "The target must be positive and finite.");
        if (windowSteps < 2) throw new ArgumentOutOfRangeException(nameof(windowSteps), windowSteps, "The window needs at least two steps.");
        var last = samples.LastStep;
        var window = Math.Min(windowSteps, last - samples.BaseStep);
        var (start, middle) = (last - window, last - window / 2);
        var first = samples.Thermodynamic.Where(x => x.Step > start && x.Step <= middle).ToArray();
        var second = samples.Thermodynamic.Where(x => x.Step > middle).ToArray();
        double? Mean(ThermodynamicSample[] s, Func<ThermodynamicSample, double> f) => s.Length == 0 ? null : s.Average(f);
        var (t1, t2, a1, a2) = (Mean(first, x => x.TemperatureK), Mean(second, x => x.TemperatureK), Mean(first, x => x.LatticeConstantA), Mean(second, x => x.LatticeConstantA));
        var both = first.Concat(second).ToArray();
        return new EquilibrationDiagnostic(window, targetTemperatureK, Mean(both, x => x.TemperatureK) / targetTemperatureK - 1, (t2 - t1) / targetTemperatureK,
            (a2 - a1) / Mean(both, x => x.LatticeConstantA));
    }
}

/// <summary>261217Cl 追加 (M5b-2a、codex2 I29-D D162〜D164・I29-P P158・P159): 1 つの区間の不変の結果。区間の識別は (RunId, Segment, BaseStep)。
/// ThroughStep は観測を終えた最後の歩 (<see cref="SegmentSamples.LastStep"/>。観測者の失敗で積分だけ進んだ歩は含まない)、EndStep は作った時点の予定の終わり。
/// 区間の終わりまで観測した結果 (IsComplete) だけに版 (1, 2, … 延長して終わるたび) を付け、途中の結果の Version は null (表示の頻度で版が変わらない)。
/// 統計の状態 (各 Estimate) と区間の完了は別のもの (40,000 歩で完了しても ā は暫定)。標本の一覧は参照しない</summary>
internal sealed record IntervalResult(Guid RunId, RunSegment Segment, long BaseStep, long ThroughStep, long EndStep, long? Version, int ObservationVersion, int StatisticsVersion,
    long ThermodynamicSamples, long StructuralSamples, SegmentStatistics Statistics, DriftDiagnostic Drift, EquilibrationDiagnostic? Equilibration)
{
    /// <summary>261217Cl 追加: 観測の定義 (間隔・量・選んだ原子) と統計の算法 (ブロック・判定) の版。変えたら上げる</summary>
    public const int CurrentObservationVersion = 1, CurrentStatisticsVersion = 1;

    /// <summary>261217Cl 追加: 予定の終わりまで観測した結果か</summary>
    public bool IsComplete => ThroughStep == EndStep;
}
