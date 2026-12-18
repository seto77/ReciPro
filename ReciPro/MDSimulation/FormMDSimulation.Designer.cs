namespace ReciPro.MDSimulation
{
    partial class FormMDSimulation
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

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        // 261217Cl 追加 (MD Sandbox の試作 V1a): 試作の段は英語だけ (Localizable にしない)。11 言語とツールチップは Preview の前に Localizable にしてから足す
        // 261217Cl 変更 (V1b、codex2 I56-D D347・I56-P P304・P308): 倍率は 3D の窓へ移した (変更前の部品はコメントで残す)。延長の釦と、区間の推定値の線の切り替えを足した
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container(); // 261219Cl 追加 (U1)
            toolTip = new System.Windows.Forms.ToolTip(components); // 261219Cl 追加 (U1): 説明は ApplyLocalization で 11 言語
            flowLayoutPanelButtons = new System.Windows.Forms.FlowLayoutPanel();
            buttonStart = new System.Windows.Forms.Button();
            buttonPause = new System.Windows.Forms.Button();
            buttonResume = new System.Windows.Forms.Button();
            buttonHeat = new System.Windows.Forms.Button();
            buttonReset = new System.Windows.Forms.Button();
            buttonShow3D = new System.Windows.Forms.Button();
            //labelMagnification = new System.Windows.Forms.Label(); // 261217Cl 変更前 (V1b)
            //comboBoxMagnification = new System.Windows.Forms.ComboBox();
            buttonExtend = new System.Windows.Forms.Button();
            buttonExtendLong = new System.Windows.Forms.Button(); // 261219Cl 追加 (A4)
            buttonAddCrystal = new System.Windows.Forms.Button(); // 261219Cl 追加 (A4)
            buttonDiffuse = new System.Windows.Forms.Button(); // 261219Cl 追加 (A3a)
            checkBoxEstimates = new System.Windows.Forms.CheckBox();
            labelReflections = new System.Windows.Forms.Label();
            comboBoxReflections = new System.Windows.Forms.ComboBox();
            labelStride = new System.Windows.Forms.Label();
            comboBoxStride = new System.Windows.Forms.ComboBox();
            buttonSave = new System.Windows.Forms.Button();
            buttonCancelSave = new System.Windows.Forms.Button();
            buttonOpen = new System.Windows.Forms.Button(); // 261218Cl 追加 (V3b)
            buttonSetup = new System.Windows.Forms.Button(); // 261218Cl 追加 (E5)
            labelSave = new System.Windows.Forms.Label();
            labelPlan = new System.Windows.Forms.Label();
            labelStatus = new System.Windows.Forms.Label();
            labelValues = new System.Windows.Forms.Label();
            tableLayoutPanelGraphs = new System.Windows.Forms.TableLayoutPanel();
            graphControlTemperature = new Crystallography.Controls.GraphControl();
            graphControlLattice = new Crystallography.Controls.GraphControl();
            graphControlRms = new Crystallography.Controls.GraphControl();
            graphControlReflections = new Crystallography.Controls.GraphControl();
            flowLayoutPanelButtons.SuspendLayout();
            tableLayoutPanelGraphs.SuspendLayout();
            SuspendLayout();
            //
            // flowLayoutPanelButtons
            //
            flowLayoutPanelButtons.AutoSize = true;
            flowLayoutPanelButtons.Controls.Add(buttonStart);
            flowLayoutPanelButtons.Controls.Add(buttonPause);
            flowLayoutPanelButtons.Controls.Add(buttonResume);
            flowLayoutPanelButtons.Controls.Add(buttonHeat);
            flowLayoutPanelButtons.Controls.Add(buttonExtend);
            flowLayoutPanelButtons.Controls.Add(buttonExtendLong); // 261219Cl 追加 (A4)
            flowLayoutPanelButtons.Controls.Add(buttonReset);
            flowLayoutPanelButtons.Controls.Add(buttonShow3D);
            //flowLayoutPanelButtons.Controls.Add(labelMagnification); // 261217Cl 変更前 (V1b)
            //flowLayoutPanelButtons.Controls.Add(comboBoxMagnification);
            flowLayoutPanelButtons.Controls.Add(labelReflections);
            flowLayoutPanelButtons.Controls.Add(comboBoxReflections);
            flowLayoutPanelButtons.Controls.Add(checkBoxEstimates);
            flowLayoutPanelButtons.Controls.Add(labelStride);
            flowLayoutPanelButtons.Controls.Add(comboBoxStride);
            flowLayoutPanelButtons.Controls.Add(buttonSave);
            flowLayoutPanelButtons.Controls.Add(buttonOpen); // 261218Cl 追加 (V3b)
            flowLayoutPanelButtons.Controls.Add(buttonSetup); // 261218Cl 追加 (E5)
            flowLayoutPanelButtons.Controls.Add(buttonAddCrystal); // 261219Cl 追加 (A4)
            flowLayoutPanelButtons.Controls.Add(buttonDiffuse); // 261219Cl 追加 (A3a)
            flowLayoutPanelButtons.Controls.Add(buttonCancelSave);
            flowLayoutPanelButtons.Controls.Add(labelSave);
            flowLayoutPanelButtons.Dock = System.Windows.Forms.DockStyle.Top;
            flowLayoutPanelButtons.Location = new System.Drawing.Point(0, 0);
            flowLayoutPanelButtons.Name = "flowLayoutPanelButtons";
            flowLayoutPanelButtons.Padding = new System.Windows.Forms.Padding(4);
            flowLayoutPanelButtons.SetFlowBreak(checkBoxEstimates, true);
            flowLayoutPanelButtons.Size = new System.Drawing.Size(1104, 68);
            flowLayoutPanelButtons.TabIndex = 0;
            //
            // buttonStart
            //
            buttonStart.AutoSize = true;
            buttonStart.Name = "buttonStart";
            buttonStart.TabIndex = 0;
            buttonStart.Text = "Start";
            buttonStart.UseVisualStyleBackColor = true;
            buttonStart.Click += buttonStart_Click;
            //
            // buttonPause
            //
            buttonPause.AutoSize = true;
            buttonPause.Name = "buttonPause";
            buttonPause.TabIndex = 1;
            //buttonPause.Text = "Pause"; // 261218Cl 変更前 (I59-P P340: 3D の再生と区別する)
            buttonPause.Text = "Pause simulation";
            buttonPause.UseVisualStyleBackColor = true;
            buttonPause.Click += buttonPause_Click;
            //
            // buttonResume
            //
            buttonResume.AutoSize = true;
            buttonResume.Name = "buttonResume";
            buttonResume.TabIndex = 2;
            //buttonResume.Text = "Resume"; // 261218Cl 変更前 (I59-P P340)
            buttonResume.Text = "Resume simulation";
            buttonResume.UseVisualStyleBackColor = true;
            buttonResume.Click += buttonResume_Click;
            //
            // buttonHeat
            //
            buttonHeat.AutoSize = true;
            buttonHeat.Name = "buttonHeat";
            buttonHeat.TabIndex = 3;
            buttonHeat.Text = "Heat";
            buttonHeat.UseVisualStyleBackColor = true;
            buttonHeat.Click += buttonHeat_Click;
            //
            // buttonExtend
            //
            buttonExtend.AutoSize = true;
            buttonExtend.Name = "buttonExtend";
            buttonExtend.TabIndex = 10;
            buttonExtend.Text = "Extend";
            buttonExtend.UseVisualStyleBackColor = true;
            buttonExtend.Click += buttonExtend_Click;
            //
            // buttonExtendLong (261219Cl 追加 A4、作者 12-19: 延長を 5 回まとめて要求する)
            //
            buttonExtendLong.AutoSize = true;
            buttonExtendLong.Name = "buttonExtendLong";
            buttonExtendLong.TabIndex = 19;
            buttonExtendLong.Text = "+100,000 steps";
            buttonExtendLong.UseVisualStyleBackColor = true;
            buttonExtendLong.Click += buttonExtendLong_Click;
            //
            // buttonReset
            //
            buttonReset.AutoSize = true;
            buttonReset.Name = "buttonReset";
            buttonReset.TabIndex = 4;
            buttonReset.Text = "Reset";
            buttonReset.UseVisualStyleBackColor = true;
            buttonReset.Click += buttonReset_Click;
            //
            // buttonShow3D
            //
            buttonShow3D.AutoSize = true;
            buttonShow3D.Name = "buttonShow3D";
            buttonShow3D.TabIndex = 5;
            buttonShow3D.Text = "Show 3D";
            buttonShow3D.UseVisualStyleBackColor = true;
            buttonShow3D.Click += buttonShow3D_Click;
            //
            // labelMagnification
            //
            //labelMagnification.Anchor = System.Windows.Forms.AnchorStyles.Left;
            //labelMagnification.AutoSize = true;
            //labelMagnification.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            //labelMagnification.Name = "labelMagnification";
            //labelMagnification.TabIndex = 6;
            //labelMagnification.Text = "Displacements in 3D";
            //
            // comboBoxMagnification
            //
            //comboBoxMagnification.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            //comboBoxMagnification.FormattingEnabled = true;
            //comboBoxMagnification.Items.AddRange(new object[] { "×1", "×2", "×5", "×10" });
            //comboBoxMagnification.Name = "comboBoxMagnification";
            //comboBoxMagnification.Size = new System.Drawing.Size(60, 23);
            //comboBoxMagnification.TabIndex = 7;
            //comboBoxMagnification.SelectedIndexChanged += comboBoxMagnification_SelectedIndexChanged;
            // 261217Cl 変更前 (V1b) ここまで
            //
            // checkBoxEstimates
            //
            checkBoxEstimates.Anchor = System.Windows.Forms.AnchorStyles.Left;
            checkBoxEstimates.AutoSize = true;
            checkBoxEstimates.Checked = true;
            checkBoxEstimates.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxEstimates.Margin = new System.Windows.Forms.Padding(12, 3, 3, 3);
            checkBoxEstimates.Name = "checkBoxEstimates";
            checkBoxEstimates.TabIndex = 11;
            checkBoxEstimates.Text = "Interval estimates (±1 SE)";
            checkBoxEstimates.UseVisualStyleBackColor = true;
            checkBoxEstimates.CheckedChanged += checkBoxEstimates_CheckedChanged;
            //
            // labelReflections
            //
            labelReflections.Anchor = System.Windows.Forms.AnchorStyles.Left;
            labelReflections.AutoSize = true;
            labelReflections.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            labelReflections.Name = "labelReflections";
            labelReflections.TabIndex = 8;
            labelReflections.Text = "Reflections";
            //
            // comboBoxReflections
            //
            comboBoxReflections.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxReflections.FormattingEnabled = true;
            comboBoxReflections.Items.AddRange(new object[] { "Moving (last 50 samples)", "Cumulative (from the segment start)" });
            comboBoxReflections.Name = "comboBoxReflections";
            comboBoxReflections.Size = new System.Drawing.Size(250, 23);
            comboBoxReflections.TabIndex = 9;
            comboBoxReflections.SelectedIndexChanged += comboBoxReflections_SelectedIndexChanged;
            //
            // labelStride (261218Cl 追加 V3a、I62-D D421・P380: 保持する配置の間隔。開始の時点で固定)
            //
            labelStride.Anchor = System.Windows.Forms.AnchorStyles.Left;
            labelStride.AutoSize = true;
            labelStride.Margin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            labelStride.Name = "labelStride";
            labelStride.TabIndex = 12;
            labelStride.Text = "Stored frames";
            //
            // comboBoxStride (261218Cl 追加 V3a)
            //
            comboBoxStride.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxStride.FormattingEnabled = true;
            comboBoxStride.Items.AddRange(new object[] { "Every 50 steps", "Every 20 steps (finer replay, more memory)" });
            comboBoxStride.Name = "comboBoxStride";
            comboBoxStride.Size = new System.Drawing.Size(270, 23);
            comboBoxStride.TabIndex = 13;
            comboBoxStride.SelectedIndexChanged += comboBoxStride_SelectedIndexChanged;
            //
            // buttonSave (261218Cl 追加 V3a、I62-D D413・D414: run.extxyz と run.extxyz.json を書く)
            //
            buttonSave.AutoSize = true;
            buttonSave.Margin = new System.Windows.Forms.Padding(12, 3, 3, 3);
            buttonSave.Name = "buttonSave";
            buttonSave.TabIndex = 14;
            buttonSave.Text = "Save run...";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            //
            // buttonOpen (261218Cl 追加 V3b、I69-D D465・D468: 保存した run.extxyz と run.extxyz.json を照合して開き、同じ窓で再生する)
            //
            buttonOpen.AutoSize = true;
            buttonOpen.Name = "buttonOpen";
            buttonOpen.TabIndex = 17;
            buttonOpen.Text = "Open run...";
            buttonOpen.UseVisualStyleBackColor = true;
            buttonOpen.Click += buttonOpen_Click;
            //
            // buttonSetup (261218Cl 追加 E5: 元素・構造・単位胞の数を選ぶ窓。決めると実験を作り直す)
            //
            buttonSetup.AutoSize = true;
            buttonSetup.Name = "buttonSetup";
            buttonSetup.TabIndex = 18;
            buttonSetup.Text = "Setup...";
            buttonSetup.UseVisualStyleBackColor = true;
            buttonSetup.Click += buttonSetup_Click;
            //
            // buttonAddCrystal (261219Cl 追加 A4: 確定した統計の区間から「T の結晶」を主画面の一覧へ)
            //
            buttonAddCrystal.AutoSize = true;
            buttonAddCrystal.Name = "buttonAddCrystal";
            buttonAddCrystal.TabIndex = 20;
            buttonAddCrystal.Text = "Add crystal...";
            buttonAddCrystal.UseVisualStyleBackColor = true;
            buttonAddCrystal.Click += buttonAddCrystal_Click;
            //
            // buttonDiffuse (261219Cl 追加 A3a: 散漫散乱と相関シャッフルの窓)
            //
            buttonDiffuse.AutoSize = true;
            buttonDiffuse.Name = "buttonDiffuse";
            buttonDiffuse.TabIndex = 21;
            buttonDiffuse.Text = "Diffuse...";
            buttonDiffuse.UseVisualStyleBackColor = true;
            buttonDiffuse.Click += buttonDiffuse_Click;
            //
            // buttonCancelSave (261218Cl 追加 V3a。261218Cl 変更 V3b: 読み込みの取り消しにも使う。文言は窓が替える)
            //
            buttonCancelSave.AutoSize = true;
            buttonCancelSave.Name = "buttonCancelSave";
            buttonCancelSave.TabIndex = 15;
            buttonCancelSave.Text = "Cancel save";
            buttonCancelSave.UseVisualStyleBackColor = true;
            buttonCancelSave.Click += buttonCancelSave_Click;
            //
            // labelSave (261218Cl 追加 V3a、I62-D D415: 保存の進み具合)
            //
            labelSave.Anchor = System.Windows.Forms.AnchorStyles.Left;
            labelSave.AutoSize = true;
            labelSave.Name = "labelSave";
            labelSave.TabIndex = 16;
            //
            // labelPlan
            //
            labelPlan.AutoSize = true;
            labelPlan.Dock = System.Windows.Forms.DockStyle.Top;
            labelPlan.Name = "labelPlan";
            labelPlan.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            labelPlan.TabIndex = 1;
            labelPlan.Text = "plan";
            //
            // labelStatus
            //
            labelStatus.AutoSize = true;
            labelStatus.Dock = System.Windows.Forms.DockStyle.Top;
            labelStatus.Name = "labelStatus";
            labelStatus.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            labelStatus.TabIndex = 2;
            labelStatus.Text = "status";
            //
            // labelValues
            //
            labelValues.AutoSize = true;
            labelValues.Dock = System.Windows.Forms.DockStyle.Top;
            labelValues.Name = "labelValues";
            labelValues.Padding = new System.Windows.Forms.Padding(6, 2, 6, 6);
            labelValues.TabIndex = 3;
            labelValues.Text = "values";
            //
            // tableLayoutPanelGraphs
            //
            tableLayoutPanelGraphs.ColumnCount = 2;
            tableLayoutPanelGraphs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanelGraphs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanelGraphs.Controls.Add(graphControlTemperature, 0, 0);
            tableLayoutPanelGraphs.Controls.Add(graphControlLattice, 1, 0);
            tableLayoutPanelGraphs.Controls.Add(graphControlRms, 0, 1);
            tableLayoutPanelGraphs.Controls.Add(graphControlReflections, 1, 1);
            tableLayoutPanelGraphs.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanelGraphs.Name = "tableLayoutPanelGraphs";
            tableLayoutPanelGraphs.RowCount = 2;
            tableLayoutPanelGraphs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanelGraphs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tableLayoutPanelGraphs.TabIndex = 4;
            //
            // graphControlTemperature
            //
            graphControlTemperature.Dock = System.Windows.Forms.DockStyle.Fill;
            graphControlTemperature.Interpolation = false;
            graphControlTemperature.Name = "graphControlTemperature";
            graphControlTemperature.Smoothing = false;
            graphControlTemperature.TabIndex = 0;
            //
            // graphControlLattice
            //
            graphControlLattice.Dock = System.Windows.Forms.DockStyle.Fill;
            graphControlLattice.Interpolation = false;
            graphControlLattice.Name = "graphControlLattice";
            graphControlLattice.Smoothing = false;
            graphControlLattice.TabIndex = 1;
            //
            // graphControlRms
            //
            graphControlRms.Dock = System.Windows.Forms.DockStyle.Fill;
            graphControlRms.Interpolation = false;
            graphControlRms.Name = "graphControlRms";
            graphControlRms.Smoothing = false;
            graphControlRms.TabIndex = 2;
            //
            // graphControlReflections
            //
            graphControlReflections.Dock = System.Windows.Forms.DockStyle.Fill;
            graphControlReflections.Interpolation = false;
            graphControlReflections.Name = "graphControlReflections";
            graphControlReflections.Smoothing = false;
            graphControlReflections.TabIndex = 3;
            //
            // toolTip (261219Cl 追加 U1)
            //
            toolTip.AutoPopDelay = 20000;
            toolTip.InitialDelay = 500;
            toolTip.ReshowDelay = 100;
            //
            // FormMDSimulation
            //
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            ClientSize = new System.Drawing.Size(1104, 761);
            Controls.Add(tableLayoutPanelGraphs);
            Controls.Add(labelValues);
            Controls.Add(labelStatus);
            Controls.Add(labelPlan);
            Controls.Add(flowLayoutPanelButtons);
            Name = "FormMDSimulation";
            ShowIcon = false;
            StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            Location = new System.Drawing.Point(40, 40);
            Text = "MD Sandbox (trial)";
            FormClosing += FormMDSimulation_FormClosing;
            Resize += FormMDSimulation_Resize;
            flowLayoutPanelButtons.ResumeLayout(false);
            flowLayoutPanelButtons.PerformLayout();
            tableLayoutPanelGraphs.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelButtons;
        private System.Windows.Forms.Button buttonStart;
        private System.Windows.Forms.Button buttonPause;
        private System.Windows.Forms.Button buttonResume;
        private System.Windows.Forms.Button buttonHeat;
        private System.Windows.Forms.Button buttonReset;
        private System.Windows.Forms.Button buttonShow3D;
        //private System.Windows.Forms.Label labelMagnification; // 261217Cl 変更前 (V1b)
        //private System.Windows.Forms.ComboBox comboBoxMagnification;
        private System.Windows.Forms.Button buttonExtend;
        private System.Windows.Forms.CheckBox checkBoxEstimates;
        private System.Windows.Forms.Label labelReflections;
        private System.Windows.Forms.ComboBox comboBoxReflections;
        private System.Windows.Forms.Label labelStride; // 261218Cl 追加 (V3a)
        private System.Windows.Forms.ComboBox comboBoxStride; // 261218Cl 追加 (V3a)
        private System.Windows.Forms.Button buttonSave; // 261218Cl 追加 (V3a)
        private System.Windows.Forms.Button buttonCancelSave; // 261218Cl 追加 (V3a)
        private System.Windows.Forms.Label labelSave; // 261218Cl 追加 (V3a)
        private System.Windows.Forms.Button buttonOpen; // 261218Cl 追加 (V3b)
        private System.Windows.Forms.Button buttonSetup; // 261218Cl 追加 (E5)
        private System.Windows.Forms.Button buttonExtendLong; // 261219Cl 追加 (A4)
        private System.Windows.Forms.Button buttonAddCrystal; // 261219Cl 追加 (A4)
        private System.Windows.Forms.Button buttonDiffuse; // 261219Cl 追加 (A3a)
        private System.Windows.Forms.Label labelPlan;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.Label labelValues;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelGraphs;
        private Crystallography.Controls.GraphControl graphControlTemperature;
        private Crystallography.Controls.GraphControl graphControlLattice;
        private Crystallography.Controls.GraphControl graphControlRms;
        private Crystallography.Controls.GraphControl graphControlReflections;
        private System.Windows.Forms.ToolTip toolTip; // 261219Cl 追加 (U1)
    }
}
