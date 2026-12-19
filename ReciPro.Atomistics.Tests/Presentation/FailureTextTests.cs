using ReciPro.Atomistics.Dynamics;
using ReciPro.Atomistics.Execution;
using ReciPro.Atomistics.Forces;
using ReciPro.Atomistics.Presentation;

namespace ReciPro.Atomistics.Tests.Presentation;

/// <summary>261219Cl 追加 (作者の目視 12-19 の指摘 4): 止まった理由の文。原子の番号は 1 始まり、接近・重なりの r は √Value、元素の対は渡したときだけ、
/// ほかの失敗は記録の文、例外は種類と例外の文</summary>
public class FailureTextTests
{
    [Fact]
    public void DescribesTheStepFailureWithOneBasedAtomIdsAndTheDistance()
    {
        var close = new StepFailure(63717, StepStage.Forces, StepFailureKind.ForceEvaluation, 112, 314, 2.3806465988662455 * 2.3806465988662455,
            "Atoms 112 and 314 (Ar-Ar) are closer than the stop distance (r = 2.3806465988662455 A, stop 0.7 sigma).", ForceFailureKind.CloseApproach);
        var failure = new SessionFailure(SessionFailureKind.Integration, 63716, 63716, close);
        Assert.Equal("Stopped at step 63,717: atoms 113 and 315 (Ar–Ar) came closer than the stop distance (r = 2.38 Å). The run cannot continue; press Reset to start a new run.",
            FailureText.Text(failure, i => i is 112 or 314 ? "Ar" : "Cu"));
        Assert.Equal("Stopped at step 63,717: atoms 113 and 315 came closer than the stop distance (r = 2.38 Å). The run cannot continue; press Reset to start a new run.",
            FailureText.Text(failure));

        var overlap = close with { Kind = StepFailureKind.ForceEvaluation, ForceKind = ForceFailureKind.Overlap, Value = 0.25 };
        Assert.StartsWith("Stopped at step 63,717: atoms 113 and 315 (Cu–Cu) overlapped (r = 0.50 Å).", FailureText.Text(failure with { StepFailure = overlap }, _ => "Cu"));

        var drift = new StepFailure(10, StepStage.Drift, StepFailureKind.ExcessiveDrift, 0, -1, 0.6125, "Atom 0 moved 0.6125 A.");
        Assert.StartsWith("Stopped at step 10: atom 1 moved 0.61 Å in one step, more than allowed.", FailureText.Text(failure with { StepFailure = drift }, _ => "Ar"));

        // 値が壊れている・ほかの種類は記録の文 (文の中の内部の添字も 1 始まりに。I92-D D677)
        var nonFinite = close with { Value = double.NaN };
        Assert.StartsWith("Stopped at step 63,717: Atoms 113 and 315 (Ar-Ar) are closer", FailureText.Text(failure with { StepFailure = nonFinite }));
        var wrap = new StepFailure(5, StepStage.Drift, StepFailureKind.WrapFailed, 3, -1, 1e10, "Position of atom 3 cannot be wrapped into the cell: image overflow (1E+10).");
        Assert.Equal("Stopped at step 5: Position of atom 4 cannot be wrapped into the cell: image overflow (1E+10). The run cannot continue; press Reset to start a new run.",
            FailureText.Text(failure with { StepFailure = wrap }));
        var distance = new StepFailure(7, StepStage.Forces, StepFailureKind.ForceEvaluation, 0, 9, double.NaN, "Distance between atoms 0 and 9 is not finite.", ForceFailureKind.NonFiniteResult);
        Assert.StartsWith("Stopped at step 7: Distance between atoms 1 and 10 is not finite.", FailureText.Text(failure with { StepFailure = distance }));
    }

    [Fact]
    public void DescribesExceptionsByKind()
    {
        Assert.Equal("Stopped: an error occurred while recording the observations (boom). The run cannot continue; press Reset to start a new run.",
            FailureText.Text(new SessionFailure(SessionFailureKind.Observer, 3, 2, Exception: new InvalidOperationException("boom."))));
        Assert.Equal("Stopped: the run could not be initialized. The run cannot continue; press Reset to start a new run.",
            FailureText.Text(new SessionFailure(SessionFailureKind.Initialization, null, null)));
        Assert.StartsWith("Stopped: an error occurred while advancing", FailureText.Text(new SessionFailure(SessionFailureKind.IntegrationException, 1, 1, Exception: new Exception(""))));
        Assert.StartsWith("Stopped: an error occurred while building the results.", FailureText.Text(new SessionFailure(SessionFailureKind.ResultBuild, 1, 1)));
    }
}
