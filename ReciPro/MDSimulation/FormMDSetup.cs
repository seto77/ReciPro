#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using ReciPro.Atomistics.Model;
using ReciPro.Atomistics.Presentation;
using ReciPro.Atomistics.Runs;

namespace ReciPro.MDSimulation;

/// <summary>261218Cl 追加 (多元素化 E5、設計書 §8.17、codex2 I75・I76-D D551): MD Sandbox の設定の窓。構造 (FCC の単元素・FCC の固溶体・L1₂・B2)・元素 A と B・
/// 固溶体の B の割合・単位胞の数・B2 の σ_AB を 0.94 倍にするか・LJ の表 (σ・ε/k・質量を編集できる) を選ぶ。OK で模型と計画を作り、静的な格子定数を探し (打鍵ごとでなく確定のときだけ)、
/// 走らせられるか (箱の幅・力の評価) を実際の核で確かめる。失敗すれば理由を出して窓を閉じない。原子数は 3D の窓の上限 (500) まで</summary>
internal partial class FormMDSetup : Form
{
    static readonly CultureInfo Culture = CultureInfo.InvariantCulture;
    static readonly (LatticeKind Kind, string Name)[] Structures =
    [
        (LatticeKind.Fcc, "FCC, one element"),
        (LatticeKind.SolidSolution, "FCC solid solution (A, B at random)"),
        (LatticeKind.L12, "L1_2 ordered (A3B, B at the cube corners)"),
        (LatticeKind.B2, "B2 ordered (AB, CsCl type)"),
    ];
    bool skipEvents;
    /// <summary>261218Cl 追加 (I79-D D568): 結果の欄の既定の文 (温度は元素 A の ε で決まることも示す)</summary>
    const string Note = "The lattice constant is the static minimum, found when you press OK. Temperatures are set in units of ε/k of element A (low 0.30, high 0.50), so they change with element A.";

    /// <summary>261218Cl 追加: table は表の値 (前回の編集を含む)、current はいまの実験の計画 (初期の選択)</summary>
    public FormMDSetup(IReadOnlyList<LjElementTable.Entry> table, StandardHeatingPlan current)
    {
        InitializeComponent();
        skipEvents = true;
        comboBoxStructure.Items.AddRange([.. Structures.Select(s => (object)s.Name)]);
        FillTable(table);
        var symbols = table.Select(e => e.Symbol).ToArray();
        comboBoxElementA.Items.AddRange([.. symbols]);
        comboBoxElementB.Items.AddRange([.. symbols]);
        comboBoxStructure.SelectedIndex = Array.FindIndex(Structures, s => s.Kind == current.Lattice);
        comboBoxElementA.SelectedItem = symbols.Contains(current.Model.SpeciesAt(0).Symbol) ? current.Model.SpeciesAt(0).Symbol : "Ar";
        comboBoxElementB.SelectedItem = current.Model.Count > 1 && symbols.Contains(current.Model.SpeciesAt(1).Symbol) ? current.Model.SpeciesAt(1).Symbol : "Kr";
        if (current.Lattice == LatticeKind.SolidSolution) numericUpDownFraction.Value = (decimal)current.FractionB;
        checkBoxShortenAB.Checked = current.Model.SigmaABOverrideA is not null;
        UpdateControls();
        labelResult.Text = Note; // 261218Cl 追加 (I79-D D568)
        numericUpDownCells.Value = Math.Min(numericUpDownCells.Maximum, current.CellsPerEdge);
        skipEvents = false;
    }

    /// <summary>261218Cl 追加: OK で決めた計画 (Cancel なら null)</summary>
    public StandardHeatingPlan? Plan { get; private set; }

    /// <summary>261218Cl 追加: 編集した表 (OK のとき。次に開くときの初期値)</summary>
    public IReadOnlyList<LjElementTable.Entry> Table { get; private set; } = LjElementTable.Entries;

    LatticeKind Kind => Structures[Math.Max(0, comboBoxStructure.SelectedIndex)].Kind;

    void FillTable(IReadOnlyList<LjElementTable.Entry> table)
    {
        dataGridViewTable.Rows.Clear();
        foreach (var e in table)
            dataGridViewTable.Rows.Add(e.Symbol, e.SigmaA.ToString("R", Culture), e.EpsilonOverBoltzmannK.ToString("R", Culture), e.MassU.ToString("R", Culture), e.Source);
    }

    /// <summary>構造に合わせて B・割合・σ_AB の欄を出し入れし、単位胞の数の上限を 500 原子に</summary>
    void UpdateControls()
    {
        var kind = Kind;
        (comboBoxElementB.Enabled, labelElementB.Enabled) = (kind != LatticeKind.Fcc, kind != LatticeKind.Fcc);
        (numericUpDownFraction.Enabled, labelFraction.Enabled) = (kind == LatticeKind.SolidSolution, kind == LatticeKind.SolidSolution);
        checkBoxShortenAB.Enabled = kind == LatticeKind.B2;
        numericUpDownCells.Maximum = kind == LatticeKind.B2 ? 6 : 5; // 4·5³ = 500、2·6³ = 432 (3D の窓は 500 原子まで)
    }

    void comboBoxStructure_SelectedIndexChanged(object? sender, EventArgs e)
    {
        UpdateControls();
        if (skipEvents) return;
        skipEvents = true;
        //// 2 種の構造で A と B が同じなら、その構造の例の組にする (作者 12-18: B2 の既定は σ_AB 0.94 倍の NiAl)
        //if (Kind != LatticeKind.Fcc && Equals(comboBoxElementA.SelectedItem, comboBoxElementB.SelectedItem)) // 261218Cl 変更前 (I79)
        // 261218Cl 変更 (I79-D D565): 2 種の構造に替えたら、いつもその構造の既定の組にする (作者 12-18: L1₂ は Cu₃Au、B2 は σ_AB 0.94 倍の NiAl、固溶体は Ar–Kr)
        if (Kind != LatticeKind.Fcc)
            (comboBoxElementA.SelectedItem, comboBoxElementB.SelectedItem) = Kind switch { LatticeKind.L12 => ("Cu", "Au"), LatticeKind.B2 => ("Ni", "Al"), _ => ("Ar", "Kr") };
        checkBoxShortenAB.Checked = Kind == LatticeKind.B2;
        numericUpDownCells.Value = Kind == LatticeKind.B2 ? 6 : 5;
        skipEvents = false;
        inputs_Changed(sender, e);
    }

    void inputs_Changed(object? sender, EventArgs e)
    {
        if (skipEvents) return;
        //labelResult.Text = "The lattice constant is the static minimum, found when you press OK."; // 261218Cl 変更前 (I79)
        labelResult.Text = Note; // 261218Cl 変更 (I79-D D568)
    }

    void buttonResetTable_Click(object? sender, EventArgs e)
    {
        FillTable(LjElementTable.Entries);
        inputs_Changed(sender, e);
    }

    /// <summary>表の値を読む (正で有限の数でなければ、その行と列を示して null)</summary>
    List<LjElementTable.Entry>? ReadTable(out string error)
    {
        var entries = new List<LjElementTable.Entry>();
        foreach (DataGridViewRow row in dataGridViewTable.Rows)
        {
            var symbol = Convert.ToString(row.Cells[0].Value, Culture) ?? ""; // 261218Cl 変更 (I79): null 許容の警告
            var values = new double[3];
            for (var c = 0; c < 3; c++)
                if (!double.TryParse(Convert.ToString(row.Cells[c + 1].Value, Culture), NumberStyles.Float, Culture, out values[c]) || !(double.IsFinite(values[c]) && values[c] > 0))
                {
                    error = $"{symbol}: {dataGridViewTable.Columns[c + 1].HeaderText} must be a positive number.";
                    return null;
                }
            //entries.Add(new LjElementTable.Entry(symbol, values[0], values[1], values[2], (string)row.Cells[4].Value)); // 261218Cl 変更前 (I79)
            // 261218Cl 変更 (I79-D D566): 組み込みの値と違う行は出典に (user-edited) を足す (値は "R" で書いた文字列から読むので、編集しなければ厳密に一致する)
            var builtIn = LjElementTable.Entries.FirstOrDefault(t => t.Symbol == symbol);
            var source = builtIn is null ? Convert.ToString(row.Cells[4].Value, Culture) ?? ""
                : builtIn.SigmaA == values[0] && builtIn.EpsilonOverBoltzmannK == values[1] && builtIn.MassU == values[2] ? builtIn.Source : builtIn.Source + " (user-edited)";
            entries.Add(new LjElementTable.Entry(symbol, values[0], values[1], values[2], source));
        }
        error = "";
        return entries;
    }

    void buttonOK_Click(object? sender, EventArgs e)
    {
        var table = ReadTable(out var error);
        if (table is null)
        {
            labelResult.Text = error;
            return;
        }
        var kind = Kind;
        var nc = (int)numericUpDownCells.Value;
        var x = kind == LatticeKind.SolidSolution ? (double)numericUpDownFraction.Value : 0;
        Cursor = Cursors.WaitCursor;
        try
        {
            var a = table.First(t => t.Symbol == (string?)comboBoxElementA.SelectedItem); // 261218Cl 変更 (I79): null 許容の警告
            LjModel model;
            if (kind == LatticeKind.Fcc) model = new LjModel(a.Species);
            else
            {
                var b = table.First(t => t.Symbol == (string?)comboBoxElementB.SelectedItem);
                double? sigmaAB = kind == LatticeKind.B2 && checkBoxShortenAB.Checked ? LjElementTable.IllustrativeB2SigmaFactor * 0.5 * (a.SigmaA + b.SigmaA) : null;
                model = new LjModel(a.Species, b.Species, sigmaAB);
            }
            var latticeConstant = kind == LatticeKind.Fcc ? StandardHeatingPlan.StaticLatticeConstantInSigma
                : StandardHeatingPlan.MinimizeStaticLatticeConstant(model, kind, nc, x);
            var plan = new StandardHeatingPlan(model: model, lattice: kind, cellsPerEdge: nc, latticeConstantInSigma: latticeConstant, fractionB: x);
            _ = new MdRunCore(plan); // 走らせられるか (箱の幅・力の評価) を実際の核で確かめる
            (Plan, Table) = (plan, table.AsReadOnly());
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or Atomistics.Forces.ForceEvaluationException)
        {
            labelResult.Text = $"This setup cannot run: {ex.Message}";
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    /// <summary>261218Cl 追加: 計画の説明 (確認の文・状態の欄に使う)</summary>
    public static string Describe(StandardHeatingPlan plan) =>
        string.Format(Culture, "{0} ({1}), {2} atoms, a = {3:F4} Å, Δt = {4:F3} fs, T = {5:F0} K → {6:F0} K ({7:0.##} and {8:0.##} ε_A/k)",
            SandboxSaveText.Elements(plan), SandboxSaveText.LatticeName(plan), plan.AtomCount, plan.LatticeConstantA, plan.TimeStepFs, plan.LowTemperatureK, plan.HighTemperatureK,
            plan.LowTemperature, plan.HighTemperature);
}
