#nullable enable
using System;
using System.Linq;
using ReciPro.Atomistics.Execution;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Runs;

namespace ReciPro.MDSimulation;

/// <summary>261217Cl 追加 (MD Sandbox の試作 V1a、codex2 I54-D D300〜D304・I54-P P256・P260・P269・P270・P272): 背景実行 (<see cref="MdSession"/>) の唯一の持ち主。
/// UI のスレッドのタイマー 1 本 (33 ms) で、フレームを取り (<see cref="MdSession.TryAcquireFrame"/> を呼ぶのはここだけ)、同じフレームを数値の欄と 3D の窓へ渡す。
/// フレームは次の取得までの借り物: Tick の中で読み終え、表示の位置は自前の配列へ写す (フレームそのものを保持しない・非同期に渡さない。D300・P270)。
/// 新着が無くても、倍率の変更・3D の窓の再表示では、いま手元にあるフレームで描き直す (D301・P269)。
/// 数値の欄 (歩・T・P・a・K/N・U/N・瞬間の RMS・距離) はフレームから、状態・グラフ・区間の結果は Snapshot から (同じ RunId でも同じ歩とは限らない。D303・P260)。
/// 表示の位置の基準は歩 0 の計画の FCC (UI が最初に受け取ったフレームではない。D304・P256)。
/// リセットは停止を要求して、終わりをタイマーで確かめてから (Stop(0))、破棄して新しい実験に (UI を固めない。D302・P272)。
/// I55 の直し: Snapshot を先に読み、低温の ā が替わったら数値とシーンの両方を描き直す (D323・P276)。表示の例外ではタイマーを止めず、表示だけを止めて計算の一時停止を要求し、
/// 停止の確認とリセットは続ける (D318・P278)。GL の描画の失敗は 3D の窓だけを無効にする (D321)。Sandbox の窓が隠れている間は、Running の Snapshot を見るたびに
/// 一時停止を要求する (× の時点の Snapshot は古く、適用待ちの開始・再開・加熱を取りこぼすため。加熱待ちの Waiting は Paused に変えない。D319・P277)。
/// 窓が破棄されていたら (FormBase の終了の経路) 後片付けをして止まる (D320・P289)</summary>
internal sealed class MDViewerController : IDisposable
{
    readonly StandardHeatingPlan plan = new();
    readonly ObservationPlan observation;
    readonly DisplayCoordinates display;
    readonly LatticeConfiguration initial;
    readonly double[] px, py, pz;
    readonly int[] zeroImages;
    readonly FormMDSimulation form;
    readonly FormMDViewer viewer;
    readonly System.Windows.Forms.Timer timer = new() { Interval = 33 };
    MdSession? session, stopping;
    long lastSnapshot = -1, pausedForHiddenAt = -1;
    bool valuesDirty = true, sceneDirty = true, graphsDirty = true, busy, disposed;
    Cell? displayedCell;
    double? lowLatticeConstantA;
    Exception? displayError;

    /// <summary>261217Cl 追加</summary>
    public MDViewerController()
    {
        observation = new ObservationPlan(plan.CellsPerEdge);
        display = DisplayCoordinates.ForPlan(plan, observation);
        initial = FccLattice.Build(plan.LatticeConstantA, plan.CellsPerEdge, plan.CellsPerEdge, plan.CellsPerEdge);
        var n = plan.AtomCount;
        (px, py, pz, zeroImages) = (new double[n], new double[n], new double[n], new int[n]);
        form = new FormMDSimulation(this, plan, observation);
        viewer = new FormMDViewer(this, n, observation.PairA, observation.PairB, plan.LatticeConstantA * plan.CellsPerEdge);
        timer.Tick += (_, _) => Tick();
        timer.Start();
    }

    /// <summary>261217Cl 追加: 表示の倍率 (表示だけ。物理量・標本・保存に影響しない)</summary>
    public double Magnification { get; private set; } = 2;

    /// <summary>261217Cl 追加: 反射のグラフを区間の始めからの累積にするか (false なら直近 50 構造標本の移動窓)</summary>
    public bool CumulativeReflections { get; private set; }

    /// <summary>261217Cl 追加: 実行中の実験があるか (リセットの途中は false)</summary>
    public bool HasSession => session is not null;

    /// <summary>261217Cl 追加: リセットの途中か</summary>
    public bool Resetting => stopping is not null;

    /// <summary>261217Cl 追加 (I55-D D318): 表示が例外で止まっているか (リセットで解除)</summary>
    public bool DisplayFailed => displayError is not null;

    /// <summary>261217Cl 追加: 窓を出す (viewer なら 3D の窓も)</summary>
    public void ShowWindows(bool viewer)
    {
        if (disposed || form.IsDisposed) return;
        form.Show();
        form.Activate();
        if (viewer) ShowViewer();
    }

    /// <summary>261217Cl 追加</summary>
    public void ShowViewer()
    {
        if (disposed || viewer.IsDisposed) return;
        viewer.Show();
        viewer.Activate();
        sceneDirty = true;
    }

    /// <summary>261217Cl 追加: 3D の窓が表示・大きさ・最小化を変えた (描き直す)</summary>
    public void MarkSceneDirty() => sceneDirty = true;

    /// <summary>261217Cl 追加 (I55-D D330): グラフの窓の大きさが変わった (間引きをやり直す)</summary>
    public void MarkGraphsDirty() => graphsDirty = true;

    /// <summary>261217Cl 追加</summary>
    public void SetMagnification(double value)
    {
        if (!(double.IsFinite(value) && value > 0) || value == Magnification) return;
        Magnification = value;
        (valuesDirty, sceneDirty) = (true, true);
    }

    /// <summary>261217Cl 追加</summary>
    public void SetCumulativeReflections(bool value)
    {
        if (value == CumulativeReflections) return;
        CumulativeReflections = value;
        graphsDirty = true;
    }

    /// <summary>261217Cl 追加: 開始 (実験が無いときだけ新しく作る。表示が止まっているときは始めない)</summary>
    public void Start()
    {
        if (disposed || session is not null || stopping is not null || displayError is not null) return;
        session = new MdSession(plan, observation: observation);
        session.Start();
        (lastSnapshot, pausedForHiddenAt, lowLatticeConstantA) = (-1, -1, null);
        (valuesDirty, sceneDirty, graphsDirty) = (true, true, true);
    }

    /// <summary>261217Cl 追加: 一時停止・再開・加熱の要求 (受け付けたかは Snapshot の Commands で分かる)</summary>
    public void Pause() => session?.RequestPause();

    /// <summary>261217Cl 追加</summary>
    public void Resume() => session?.RequestResume();

    /// <summary>261217Cl 追加</summary>
    public void Heat() => session?.RequestHeat();

    /// <summary>261217Cl 追加: リセット (停止を要求し、終わったら表示を初期の配置に戻す。終わりはタイマーで確かめる)。実験が無くても表示の失敗の状態は解除する</summary>
    public void Reset()
    {
        if (stopping is not null) return;
        if (session is null)
        {
            if (displayError is null) return;
            displayError = null;
            (valuesDirty, sceneDirty, graphsDirty) = (true, true, true);
            form.ClearRun();
            return;
        }
        session.RequestStop();
        (stopping, session) = (session, null);
        form.ShowResetting();
    }

    void Tick()
    {
        if (busy || disposed) return;
        if (form.IsDisposed || viewer.IsDisposed)
        {
            Dispose();
            return;
        }
        busy = true;
        try
        {
            if (stopping is not null)
            {
                if (!stopping.Stop(TimeSpan.Zero)) return;
                stopping.Dispose();
                stopping = null;
                (lastSnapshot, pausedForHiddenAt, lowLatticeConstantA, displayedCell, displayError) = (-1, -1, null, null, null);
                (valuesDirty, sceneDirty, graphsDirty) = (true, true, true);
                form.ClearRun();
            }
            if (displayError is not null) return; // 表示は止めたまま。停止の確認とリセットだけ続ける (D318)

            if (session is null)
            {
                if (valuesDirty)
                {
                    var p = initial.PositionsA;
                    var (x, y, z) = (p.Select(v => v.X).ToArray(), p.Select(v => v.Y).ToArray(), p.Select(v => v.Z).ToArray());
                    var sample = display.Compute(0, initial.Cell, x, y, z, zeroImages, zeroImages, zeroImages, Magnification, px, py, pz);
                    displayedCell = initial.Cell;
                    form.ShowInitial(sample);
                    (valuesDirty, sceneDirty) = (false, true);
                }
                DrawScene();
                return;
            }

            var snapshot = session.Snapshot;
            if (!form.Visible && snapshot.State == SessionState.Running && pausedForHiddenAt != snapshot.Number)
            {
                session.RequestPause(); // Sandbox の窓が隠れている間は進めない (D319・P277)
                pausedForHiddenAt = snapshot.Number;
            }
            var snapshotChanged = snapshot.Number != lastSnapshot;
            if (snapshotChanged)
            {
                var low = snapshot.CompletedResults.LastOrDefault(r => r.Segment == RunSegment.LowStatistics)?.Statistics.LatticeConstantA.Value;
                if (low != lowLatticeConstantA) (lowLatticeConstantA, valuesDirty, sceneDirty) = (low, true, true);
            }

            var acquired = session.TryAcquireFrame();
            var frame = session.Frame;
            if (frame.Number != 0 && frame.RunId == session.RunId && frame.Cell is { } cell && (acquired || valuesDirty))
            {
                var sample = display.Compute(frame.Step, cell, frame.X, frame.Y, frame.Z, frame.ImageX, frame.ImageY, frame.ImageZ, Magnification, px, py, pz);
                displayedCell = cell;
                form.ShowFrame(frame, sample, lowLatticeConstantA);
                (valuesDirty, sceneDirty) = (false, true);
            }

            if (snapshotChanged || graphsDirty)
            {
                lastSnapshot = snapshot.Number;
                graphsDirty = false;
                form.ShowSnapshot(snapshot, lowLatticeConstantA);
            }
            DrawScene();
        }
        catch (Exception ex)
        {
            displayError = ex;
            try
            {
                session?.RequestPause();
                form.ShowError(ex);
            }
            catch { } // 表示の失敗の知らせ自体が失敗しても、停止の確認は続ける
        }
        finally
        {
            busy = false;
        }
    }

    /// <summary>描ける (表示中・最小化でない・GL が使える) ときだけ、いまの表示の位置で描き直す。GL の失敗は 3D の窓だけを無効にする (D321)</summary>
    void DrawScene()
    {
        if (!sceneDirty || displayedCell is null || !viewer.CanRender) return;
        try
        {
            viewer.UpdateScene(px, py, pz, displayedCell.H, lowLatticeConstantA * plan.CellsPerEdge);
        }
        catch (Exception ex)
        {
            viewer.DisableGL($"3D drawing failed: {ex.Message}");
        }
        sceneDirty = false;
    }

    /// <summary>261217Cl 追加: 終わり (主画面を閉じたとき・窓が破棄されたとき)。計算を止め (背景のスレッドなので待ちは短く)、GL の後片付けをしてから窓を破棄する
    /// (片付けが失敗しても窓は破棄する。D321・P290)</summary>
    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        timer.Stop();
        timer.Dispose();
        foreach (var s in new[] { session, stopping })
        {
            if (s is null) continue;
            s.RequestStop();
            if (s.Stop(TimeSpan.FromSeconds(2))) s.Dispose();
            else System.Diagnostics.Debug.WriteLine("MD Sandbox: the run did not stop within 2 s at exit."); // 背景のスレッドなのでプロセスの終了は妨げない
        }
        (session, stopping) = (null, null);
        try
        {
            if (!viewer.IsDisposed) viewer.ReleaseScene();
        }
        finally
        {
            if (!viewer.IsDisposed) viewer.Dispose();
            if (!form.IsDisposed) form.Dispose();
        }
    }
}
