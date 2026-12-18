namespace ReciPro.MDSimulation
{
    partial class FormMDSetup
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>Required method for Designer support - do not modify the contents of this method with the code editor.</summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container(); // 261219Cl 追加 (U1)
            toolTip = new System.Windows.Forms.ToolTip(components); // 261219Cl 追加 (U1): 説明は ApplyLocalization で 11 言語
            labelStructure = new System.Windows.Forms.Label();
            comboBoxStructure = new System.Windows.Forms.ComboBox();
            labelElementA = new System.Windows.Forms.Label();
            comboBoxElementA = new System.Windows.Forms.ComboBox();
            labelElementB = new System.Windows.Forms.Label();
            comboBoxElementB = new System.Windows.Forms.ComboBox();
            labelFraction = new System.Windows.Forms.Label();
            numericUpDownFraction = new System.Windows.Forms.NumericUpDown();
            labelCells = new System.Windows.Forms.Label();
            numericUpDownCells = new System.Windows.Forms.NumericUpDown();
            checkBoxShortenAB = new System.Windows.Forms.CheckBox();
            labelTable = new System.Windows.Forms.Label();
            dataGridViewTable = new System.Windows.Forms.DataGridView();
            columnSymbol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            columnSigma = new System.Windows.Forms.DataGridViewTextBoxColumn();
            columnEpsilon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            columnMass = new System.Windows.Forms.DataGridViewTextBoxColumn();
            columnSource = new System.Windows.Forms.DataGridViewTextBoxColumn();
            buttonResetTable = new System.Windows.Forms.Button();
            labelResult = new System.Windows.Forms.Label();
            buttonOK = new System.Windows.Forms.Button();
            buttonCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDownFraction).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownCells).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTable).BeginInit();
            SuspendLayout();
            //
            // labelStructure
            //
            labelStructure.AutoSize = true;
            labelStructure.Location = new System.Drawing.Point(12, 15);
            labelStructure.Name = "labelStructure";
            labelStructure.TabIndex = 0;
            labelStructure.Text = "Structure";
            //
            // comboBoxStructure
            //
            comboBoxStructure.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxStructure.Location = new System.Drawing.Point(130, 12);
            comboBoxStructure.Name = "comboBoxStructure";
            comboBoxStructure.Size = new System.Drawing.Size(260, 23);
            comboBoxStructure.TabIndex = 1;
            comboBoxStructure.SelectedIndexChanged += comboBoxStructure_SelectedIndexChanged;
            //
            // labelElementA
            //
            labelElementA.AutoSize = true;
            labelElementA.Location = new System.Drawing.Point(12, 47);
            labelElementA.Name = "labelElementA";
            labelElementA.TabIndex = 2;
            labelElementA.Text = "Element A";
            //
            // comboBoxElementA
            //
            comboBoxElementA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxElementA.Location = new System.Drawing.Point(130, 44);
            comboBoxElementA.Name = "comboBoxElementA";
            comboBoxElementA.Size = new System.Drawing.Size(80, 23);
            comboBoxElementA.TabIndex = 3;
            comboBoxElementA.SelectedIndexChanged += inputs_Changed;
            //
            // labelElementB
            //
            labelElementB.AutoSize = true;
            labelElementB.Location = new System.Drawing.Point(230, 47);
            labelElementB.Name = "labelElementB";
            labelElementB.TabIndex = 4;
            labelElementB.Text = "Element B";
            //
            // comboBoxElementB
            //
            comboBoxElementB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxElementB.Location = new System.Drawing.Point(310, 44);
            comboBoxElementB.Name = "comboBoxElementB";
            comboBoxElementB.Size = new System.Drawing.Size(80, 23);
            comboBoxElementB.TabIndex = 5;
            comboBoxElementB.SelectedIndexChanged += inputs_Changed;
            //
            // labelFraction
            //
            labelFraction.AutoSize = true;
            labelFraction.Location = new System.Drawing.Point(12, 79);
            labelFraction.Name = "labelFraction";
            labelFraction.TabIndex = 6;
            labelFraction.Text = "Fraction of B";
            //
            // numericUpDownFraction
            //
            numericUpDownFraction.DecimalPlaces = 2;
            numericUpDownFraction.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            numericUpDownFraction.Location = new System.Drawing.Point(130, 76);
            numericUpDownFraction.Maximum = new decimal(new int[] { 99, 0, 0, 131072 });
            numericUpDownFraction.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            numericUpDownFraction.Name = "numericUpDownFraction";
            numericUpDownFraction.Size = new System.Drawing.Size(80, 23);
            numericUpDownFraction.TabIndex = 7;
            numericUpDownFraction.Value = new decimal(new int[] { 30, 0, 0, 131072 });
            numericUpDownFraction.ValueChanged += inputs_Changed;
            //
            // labelCells
            //
            labelCells.AutoSize = true;
            labelCells.Location = new System.Drawing.Point(230, 79);
            labelCells.Name = "labelCells";
            labelCells.TabIndex = 8;
            labelCells.Text = "Unit cells per edge";
            //
            // numericUpDownCells
            //
            numericUpDownCells.Location = new System.Drawing.Point(350, 76);
            numericUpDownCells.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            numericUpDownCells.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            numericUpDownCells.Name = "numericUpDownCells";
            numericUpDownCells.Size = new System.Drawing.Size(40, 23);
            numericUpDownCells.TabIndex = 9;
            numericUpDownCells.Value = new decimal(new int[] { 5, 0, 0, 0 });
            numericUpDownCells.ValueChanged += inputs_Changed;
            //
            // checkBoxShortenAB
            //
            checkBoxShortenAB.AutoSize = true;
            checkBoxShortenAB.Location = new System.Drawing.Point(12, 108);
            checkBoxShortenAB.Name = "checkBoxShortenAB";
            checkBoxShortenAB.TabIndex = 10;
            checkBoxShortenAB.Text = "Shorten σ_AB to 0.94 × the mixing rule (illustrative B2 setting)"; // 261218Cl 変更 (I79-D D568): 任意の編集値で安定とは言えない
            checkBoxShortenAB.UseVisualStyleBackColor = true;
            checkBoxShortenAB.CheckedChanged += inputs_Changed;
            //
            // labelTable
            //
            labelTable.AutoSize = true;
            labelTable.Location = new System.Drawing.Point(12, 140);
            labelTable.Name = "labelTable";
            labelTable.TabIndex = 11;
            labelTable.Text = "Lennard-Jones parameters (editable; unlike pairs follow the Lorentz–Berthelot rule)";
            //
            // dataGridViewTable
            //
            dataGridViewTable.AllowUserToAddRows = false;
            dataGridViewTable.AllowUserToDeleteRows = false;
            dataGridViewTable.AllowUserToResizeRows = false;
            dataGridViewTable.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewTable.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { columnSymbol, columnSigma, columnEpsilon, columnMass, columnSource });
            dataGridViewTable.Location = new System.Drawing.Point(12, 160);
            dataGridViewTable.Name = "dataGridViewTable";
            dataGridViewTable.RowHeadersVisible = false;
            dataGridViewTable.Size = new System.Drawing.Size(560, 250);
            dataGridViewTable.TabIndex = 12;
            dataGridViewTable.CellValueChanged += inputs_Changed;
            //
            // columnSymbol
            //
            columnSymbol.FillWeight = 40F;
            columnSymbol.HeaderText = "Element";
            columnSymbol.Name = "columnSymbol";
            columnSymbol.ReadOnly = true;
            //
            // columnSigma
            //
            columnSigma.FillWeight = 50F;
            columnSigma.HeaderText = "σ (Å)";
            columnSigma.Name = "columnSigma";
            //
            // columnEpsilon
            //
            columnEpsilon.FillWeight = 50F;
            columnEpsilon.HeaderText = "ε/k (K)";
            columnEpsilon.Name = "columnEpsilon";
            //
            // columnMass
            //
            columnMass.FillWeight = 55F;
            columnMass.HeaderText = "Mass (u)";
            columnMass.Name = "columnMass";
            //
            // columnSource
            //
            columnSource.FillWeight = 160F;
            columnSource.HeaderText = "Source";
            columnSource.Name = "columnSource";
            columnSource.ReadOnly = true;
            //
            // buttonResetTable
            //
            buttonResetTable.AutoSize = true;
            buttonResetTable.Location = new System.Drawing.Point(12, 416);
            buttonResetTable.Name = "buttonResetTable";
            buttonResetTable.TabIndex = 13;
            buttonResetTable.Text = "Restore the built-in values";
            buttonResetTable.UseVisualStyleBackColor = true;
            buttonResetTable.Click += buttonResetTable_Click;
            //
            // labelResult
            //
            labelResult.Location = new System.Drawing.Point(12, 448);
            labelResult.Name = "labelResult";
            labelResult.Size = new System.Drawing.Size(560, 64);
            labelResult.TabIndex = 14;
            labelResult.Text = "The lattice constant is the static minimum, found when you press OK.";
            //
            // buttonOK
            //
            buttonOK.Location = new System.Drawing.Point(416, 518);
            buttonOK.Name = "buttonOK";
            buttonOK.Size = new System.Drawing.Size(75, 27);
            buttonOK.TabIndex = 15;
            buttonOK.Text = "OK";
            buttonOK.UseVisualStyleBackColor = true;
            buttonOK.Click += buttonOK_Click;
            //
            // buttonCancel
            //
            buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            buttonCancel.Location = new System.Drawing.Point(497, 518);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new System.Drawing.Size(75, 27);
            buttonCancel.TabIndex = 16;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            //
            // toolTip (261219Cl 追加 U1)
            //
            toolTip.AutoPopDelay = 20000;
            toolTip.InitialDelay = 500;
            toolTip.ReshowDelay = 100;
            //
            // FormMDSetup
            //
            AcceptButton = buttonOK;
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            CancelButton = buttonCancel;
            ClientSize = new System.Drawing.Size(584, 557);
            Controls.Add(labelStructure);
            Controls.Add(comboBoxStructure);
            Controls.Add(labelElementA);
            Controls.Add(comboBoxElementA);
            Controls.Add(labelElementB);
            Controls.Add(comboBoxElementB);
            Controls.Add(labelFraction);
            Controls.Add(numericUpDownFraction);
            Controls.Add(labelCells);
            Controls.Add(numericUpDownCells);
            Controls.Add(checkBoxShortenAB);
            Controls.Add(labelTable);
            Controls.Add(dataGridViewTable);
            Controls.Add(buttonResetTable);
            Controls.Add(labelResult);
            Controls.Add(buttonOK);
            Controls.Add(buttonCancel);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormMDSetup";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "MD Sandbox setup";
            ((System.ComponentModel.ISupportInitialize)numericUpDownFraction).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownCells).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTable).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label labelStructure;
        private System.Windows.Forms.ComboBox comboBoxStructure;
        private System.Windows.Forms.Label labelElementA;
        private System.Windows.Forms.ComboBox comboBoxElementA;
        private System.Windows.Forms.Label labelElementB;
        private System.Windows.Forms.ComboBox comboBoxElementB;
        private System.Windows.Forms.Label labelFraction;
        private System.Windows.Forms.NumericUpDown numericUpDownFraction;
        private System.Windows.Forms.Label labelCells;
        private System.Windows.Forms.NumericUpDown numericUpDownCells;
        private System.Windows.Forms.CheckBox checkBoxShortenAB;
        private System.Windows.Forms.Label labelTable;
        private System.Windows.Forms.DataGridView dataGridViewTable;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnSymbol;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnSigma;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnEpsilon;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnMass;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnSource;
        private System.Windows.Forms.Button buttonResetTable;
        private System.Windows.Forms.Label labelResult;
        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.ToolTip toolTip; // 261219Cl 追加 (U1)
    }
}
