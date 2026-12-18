#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Presentation; // 261219Cl 追加 (I85-D D611)
using ReciPro.Atomistics.Runs;

namespace ReciPro.MDSimulation;

/// <summary>261219Cl 追加 (A3a、設計書 §1.5・§8.19、codex2 I84): 散漫散乱と相関シャッフルの窓。親の (hk0) 面の散漫を 3 枚 (MD・シャッフル後・独立した原子) 並べ、
/// Bragg と散漫の点の値を表にする。配置の組は窓を開いた時点で固定し (D595)、Shuffle again は同じ組で次の置換を使う。色の尺度は区間ごとに最初の計算で決め、
/// シャッフルを替えても変えない。計算は背景で、古い計算の結果は捨てる (D603)</summary>
internal partial class FormMDDiffuse : Form
{
    // 261219Cl 変更前 (I85-D D611: 区間は DiffuseSources が選んだ DiffuseSource)
    ///// <summary>261219Cl 追加: 選べる区間 (名前・計画・固定した配置の組・目標の温度)</summary>
    //internal sealed record Source(string Label, StandardHeatingPlan Plan, DiffuseSample Sample, double TargetK);

    /// <summary>261219Cl 追加 (I85-D D614): 描く強度の下限 (1 原子あたり)。独立した原子の 1 − |z̄|² の丸めの残り (約 1e-14) を色にしない</summary>
    const double Floor = 1e-9;

    //readonly IReadOnlyList<Source> sources; // 261219Cl 変更前
    readonly IReadOnlyList<DiffuseSource> sources;
    readonly string origin; // 261219Cl 追加 (I85-D D619): 元素・構造と RunId (ファイル名)
    readonly IReadOnlyList<string> reasons; // 261219Cl 追加 (I85-D D618): 使えない区間の理由
    bool cleaned; // 261219Cl 追加 (I85-D D616)
    readonly int[] shuffles;
    readonly (double I0, double Max)?[] scales;
    DiffuseMapResult? shown;
    CancellationTokenSource? running;
    int generation;

    /// <summary>261219Cl 追加: sources は 1 つ以上 (最後の区間を最初に選ぶ)。261219Cl 変更 (I85-D D616・D618・D619): 表示元の説明と使えない区間の理由を受け取る</summary>
    //public FormMDDiffuse(IReadOnlyList<Source> sources) // 261219Cl 変更前
    public FormMDDiffuse(IReadOnlyList<DiffuseSource> sources, string origin, IReadOnlyList<string> reasons)
    {
        InitializeComponent();
        (this.sources, this.origin, this.reasons) = (sources, origin, reasons);
        Text = $"Diffuse scattering - {origin}";
        Disposed += (_, _) => Cleanup(); // 所有者から直接 Dispose される経路でも後片付けする
        (shuffles, scales) = (Enumerable.Repeat(1, sources.Count).ToArray(), new (double, double)?[sources.Count]);
        foreach (var s in sources) comboBoxInterval.Items.Add(s.Label);
        comboBoxInterval.SelectedIndex = sources.Count - 1;
    }

    void comboBoxInterval_SelectedIndexChanged(object? sender, EventArgs e) => Recompute();

    void buttonShuffle_Click(object? sender, EventArgs e)
    {
        if (comboBoxInterval.SelectedIndex < 0) return;
        shuffles[comboBoxInterval.SelectedIndex]++;
        Recompute();
    }

    void buttonClose_Click(object? sender, EventArgs e) => Close();

    //void FormMDDiffuse_FormClosed(object? sender, FormClosedEventArgs e) // 261219Cl 変更前 (I85-D D616)
    //{
    //    running?.Cancel();
    //    foreach (var box in (PictureBox[])[pictureBoxMd, pictureBoxShuffled, pictureBoxIndependent]) box.Image?.Dispose();
    //}
    void FormMDDiffuse_FormClosed(object? sender, FormClosedEventArgs e) => Cleanup();

    /// <summary>261219Cl 追加 (I85-D D616): 後片付け (一度だけ)。世代を進めて走行中の計算の結果を捨て、取り消し、絵を解放する</summary>
    void Cleanup()
    {
        if (cleaned) return;
        cleaned = true;
        generation++;
        running?.Cancel();
        ClearMaps();
    }

    /// <summary>261219Cl 追加 (I85-D D612): 絵・表・読み取りの元を消す</summary>
    void ClearMaps()
    {
        shown = null;
        foreach (var box in (PictureBox[])[pictureBoxMd, pictureBoxShuffled, pictureBoxIndependent])
        {
            var old = box.Image;
            box.Image = null;
            old?.Dispose();
        }
        textBoxTable.Text = "";
    }

    /// <summary>261219Cl 追加: 選んだ区間・シャッフルの回数で背景に計算する (前の計算は取り消し、結果が来ても捨てる)</summary>
    async void Recompute()
    {
        var index = comboBoxInterval.SelectedIndex;
        //if (index < 0) return; // 261219Cl 変更前
        if (index < 0 || cleaned) return;
        running?.Cancel();
        ClearMaps(); // 261219Cl 追加 (I85-D D612): 前の区間・シャッフルの絵と表を残さない (成功したときだけ新しい一式を出す)
        var cancellation = new CancellationTokenSource();
        running = cancellation;
        var g = ++generation;
        var (source, number) = (sources[index], shuffles[index]);
        buttonShuffle.Enabled = false;
        labelStatus.Text = "Computing...";
        var progress = new Progress<double>(f => { if (g == generation && !IsDisposed) labelStatus.Text = $"Computing... {f:P0}"; });
        try
        {
            var result = await Task.Run(() => DiffuseMap.Compute(source.Plan, source.Sample, number, cancellation: cancellation.Token, progress: progress));
            if (g != generation || IsDisposed) return;
            scales[index] ??= Scale(result);
            Show(result, scales[index]!.Value, source);
            shown = result; // 261219Cl 変更 (I85-D D612): 描けた後で読み取りの元にする
            labelStatus.Text = $"Shuffle #{number}. Move the mouse over a map to read values.";
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            //if (g == generation && !IsDisposed) labelStatus.Text = $"Failed: {ex.Message}"; // 261219Cl 変更前 (I86-D D627)
            if (g == generation && !IsDisposed)
            {
                ClearMaps(); // 描きかけの絵を残さない
                labelStatus.Text = $"Failed: {ex.Message}";
            }
        }
        finally
        {
            if (g == generation && !IsDisposed) buttonShuffle.Enabled = true;
            cancellation.Dispose();
            if (ReferenceEquals(running, cancellation)) running = null;
        }
    }

    /// <summary>261219Cl 追加: 色の尺度 log(1 + I/I0)。I0 は独立した原子の図の正の値の中央値、上限は 3 枚の最大 (区間ごとに最初の計算で決める)。
    /// 261219Cl 変更 (I85-D D614): 下限 Floor 以下は 0 として扱う (全図が下限以下なら黒一色)</summary>
    static (double I0, double Max) Scale(DiffuseMapResult r)
    {
        //var positive = r.DiffuseIndependent.Where(v => v > 0).OrderBy(v => v).ToArray(); // 261219Cl 変更前
        //var i0 = positive.Length > 0 ? positive[positive.Length / 2] : 1;
        //var max = new[] { r.Diffuse, r.DiffuseShuffled, r.DiffuseIndependent }.SelectMany(m => m).Max(v => Math.Log(1 + Math.Max(v, 0) / i0));
        var positive = r.DiffuseIndependent.Where(v => v > Floor).OrderBy(v => v).ToArray();
        var i0 = positive.Length > 0 ? positive[positive.Length / 2] : 1;
        var max = new[] { r.Diffuse, r.DiffuseShuffled, r.DiffuseIndependent }.SelectMany(m => m).Max(v => Math.Log(1 + Clip(v) / i0));
        return (i0, max > 0 ? max : 1);
    }

    /// <summary>261219Cl 追加 (I85-D D614): 描く値 (下限以下は 0)</summary>
    static double Clip(double v) => v > Floor ? v : 0;

    //void Show(DiffuseMapResult r, (double I0, double Max) scale, Source source) // 261219Cl 変更前
    void Show(DiffuseMapResult r, (double I0, double Max) scale, DiffuseSource source)
    {
        var size = r.Size;
        var block = Math.Max(1, Math.Min(pictureBoxMd.ClientSize.Width, pictureBoxMd.ClientSize.Height) / size);
        foreach (var (box, map) in ((PictureBox, double[])[])[(pictureBoxMd, r.Diffuse), (pictureBoxShuffled, r.DiffuseShuffled), (pictureBoxIndependent, r.DiffuseIndependent)])
        {
            var bitmap = new Bitmap(size * block, size * block);
            try // 261219Cl 追加 (I86-D D627): 描画の途中の例外で作りかけの Bitmap を残さない
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    for (var k = -r.HalfWidth; k <= r.HalfWidth; k++)
                        for (var h = -r.HalfWidth; h <= r.HalfWidth; h++)
                        {
                            //var t = Math.Log(1 + Math.Max(r.At(map, h, k), 0) / scale.I0) / scale.Max; // 261219Cl 変更前
                            var t = Math.Log(1 + Clip(r.At(map, h, k)) / scale.I0) / scale.Max; // 261219Cl 変更 (I85-D D614)
                            using var brush = new SolidBrush(Colour(t));
                            graphics.FillRectangle(brush, (h + r.HalfWidth) * block, (r.HalfWidth - k) * block, block, block);
                        }
                    // Bragg の位置 (平均振幅の強い点) を灰色の枠で
                    using var pen = new Pen(Color.Gray);
                    var atoms = r.At(r.Coherent, 0, 0); // 原点の Coherent = N
                    for (var k = -r.HalfWidth; k <= r.HalfWidth; k++)
                        for (var h = -r.HalfWidth; h <= r.HalfWidth; h++)
                            if (r.At(r.Coherent, h, k) > 0.01 * atoms && block >= 3)
                                graphics.DrawRectangle(pen, (h + r.HalfWidth) * block, (r.HalfWidth - k) * block, block - 1, block - 1);
                }
            }
            catch
            {
                bitmap.Dispose();
                throw;
            }
            var old = box.Image;
            box.Image = bitmap;
            old?.Dispose();
        }
        //textBoxTable.Text = Table(r, scale, source); // 261219Cl 変更前
        textBoxTable.Text = Table(r, scale, source, origin, reasons);
    }

    /// <summary>261219Cl 追加: 0〜1 の値の色 (黒 → 紫 → 赤 → 黄 → 白)</summary>
    static Color Colour(double t)
    {
        t = Math.Clamp(double.IsFinite(t) ? t : 0, 0, 1);
        (double At, int R, int G, int B)[] stops = [(0, 0, 0, 0), (0.25, 80, 18, 123), (0.5, 196, 48, 72), (0.75, 251, 155, 6), (1, 252, 255, 230)];
        for (var j = 1; j < stops.Length; j++)
            if (t <= stops[j].At)
            {
                var (a, b) = (stops[j - 1], stops[j]);
                var f = (t - a.At) / (b.At - a.At);
                return Color.FromArgb((int)(a.R + f * (b.R - a.R)), (int)(a.G + f * (b.G - a.G)), (int)(a.B + f * (b.B - a.B)));
            }
        return Color.White;
    }

    void pictureBox_MouseMove(object? sender, MouseEventArgs e)
    {
        if (shown is not { } r || sender is not PictureBox { Image: { } image } box) return;
        var block = image.Width / r.Size;
        var (x, y) = (e.X - (box.ClientSize.Width - image.Width) / 2, e.Y - (box.ClientSize.Height - image.Height) / 2);
        if (block < 1 || x < 0 || y < 0 || x >= image.Width || y >= image.Height) return;
        var (h, k) = (x / block - r.HalfWidth, r.HalfWidth - y / block);
        labelStatus.Text = string.Format(CultureInfo.InvariantCulture, "h k 0 = {0:0.###} {1:0.###} 0: MD {2:G4}, shuffled {3:G4}, independent {4:G4}; Bragg {5:G4}",
            (double)h / r.CellsPerEdge, (double)k / r.CellsPerEdge, r.At(r.Diffuse, h, k), r.At(r.DiffuseShuffled, h, k), r.At(r.DiffuseIndependent, h, k), r.At(r.Coherent, h, k));
    }

    /// <summary>261219Cl 追加: 表 (Bragg と散漫の点) と説明</summary>
    //static string Table(DiffuseMapResult r, (double I0, double Max) scale, Source source) // 261219Cl 変更前
    static string Table(DiffuseMapResult r, (double I0, double Max) scale, DiffuseSource source, string origin, IReadOnlyList<string> reasons)
    {
        var c = CultureInfo.InvariantCulture;
        var nc = r.CellsPerEdge;
        var b = new StringBuilder();
        b.AppendLine(origin); // 261219Cl 追加 (I85-D D619)
        b.AppendLine(string.Format(c, "{0}: steps {1:N0}-{2:N0}; {3} stored configurations, {4} used{5}; shuffle #{6}.", source.Label, r.BaseStep + 1, r.ThroughStep,
            r.Available, r.FrameCount, r.FrameCount < r.Available ? " (evenly thinned)" : "", r.ShuffleNumber));
        b.AppendLine(string.Format(c, "Intensities per atom in the (hk0) plane of the cubic cell; {0}. Colour: log(1 + I/I0), I0 = {1:G3}, one scale for the three maps and all shuffles of this interval.",
            r.Weighted ? "mass-weighted model amplitudes (no X-ray or electron scattering factors)" : "equal weights (no scattering factors)", scale.I0));
        b.AppendLine("These configurations differ from the live reflections and from Add crystal (stored configurations only).");
        // 261219Cl 追加 (I85-D D619): 灰色の枠の意味
        b.AppendLine("Grey squares: points whose Bragg intensity exceeds 1% of the origin's (|mean amplitude|^2 > 0.01). Weak superlattice reflections may have no square;");
        b.AppendLine("in a solid solution, strong points of the static mean amplitude also get one.");
        foreach (var reason in reasons) b.AppendLine($"Not available: {reason}"); // 261219Cl 追加 (I85-D D618)
        b.AppendLine();
        b.AppendLine("  h      k      l   |  Bragg MD     Bragg shuffled |  Diffuse MD   Diffuse shuffled  Independent");
        var lattice = source.Plan.Lattice;
        var rows = new List<(int H, int K)> { (2 * nc, 0), (2 * nc, 2 * nc) };
        if (lattice is LatticeKind.L12 or LatticeKind.B2) rows.InsertRange(0, [(nc, 0), (nc, nc)]);
        rows.AddRange([(2 * nc + 1, 0), (2 * nc, 1), ((5 * nc + 1) / 2, 0), (3 * nc, nc)]);
        foreach (var (h, k) in rows.Where(p => Math.Abs(p.H) <= r.HalfWidth && Math.Abs(p.K) <= r.HalfWidth))
            b.AppendLine(string.Format(c, "{0,6:0.###} {1,6:0.###}  0   | {2,10:G5}   {3,10:G5}     | {4,10:G5}   {5,10:G5}      {6,10:G5}", (double)h / nc, (double)k / nc,
                r.At(r.Coherent, h, k), r.At(r.CoherentShuffled, h, k), r.At(r.Diffuse, h, k), r.At(r.DiffuseShuffled, h, k), r.At(r.DiffuseIndependent, h, k)));
        b.AppendLine();
        b.AppendLine("Shuffling reorders each atom's stored displacements in time, independently for every atom. Each atom keeps its mean position, its U and its whole");
        b.AppendLine("displacement distribution, so the mean amplitude and the Bragg intensities stay the same (to rounding); only the diffuse intensity that comes");
        b.AppendLine("from correlations between atoms changes. The shuffled configurations are not a time evolution.");
        b.AppendLine("Independent: the average over all shuffles, i.e. each atom keeps its own displacement distribution but atoms move independently");
        b.AppendLine("(not a value fixed by the ADPs alone; one shuffle scatters around it).");
        if (lattice == LatticeKind.SolidSolution)
            b.AppendLine("Solid solution: the fixed arrangement of the elements and their static shifts belong to the mean amplitude; these maps show only the time-varying part.");
        return b.ToString();
    }
}
