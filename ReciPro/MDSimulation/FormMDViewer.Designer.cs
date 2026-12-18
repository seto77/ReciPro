namespace ReciPro.MDSimulation
{
    partial class FormMDViewer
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
        // 261217Cl 追加 (MD Sandbox の試作 V1a): GL の窓は Load で panelGL に入れる (既存の FormTrajectory と同じ。GL の無効化の判定を主画面の起動処理の後にするため)。
        //  試作の段は英語だけ (Localizable にしない)。11 言語とツールチップは Preview の前に Localizable にしてから足す
        // 261217Cl 追加 (V1b、codex2 d2 §4.3・I56-D D338): 3D の表示の操作 (倍率・重心の追従・周期像・楕円体・Fit・画像) を上の欄へ (V1a は MD Sandbox に倍率があった)。
        //  操作の説明 (ダブルクリックで A、Shift + ダブルクリックで B) を常設し、下の欄に楕円体の出典を出す
        // 261218Cl 追加 (V2、codex2 I59-D D379・I59-P P328・P340): 下に再生の欄 (前・再生/一時停止・次・加熱の直前へ・Live・速さ、トラックバー、再生の説明)。
        //  トラックバーの値は保持した配置の通し番号 (Scroll = 利用者の操作だけを Controller へ)
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container(); // 261219Cl 追加 (U1)
            toolTip = new System.Windows.Forms.ToolTip(components); // 261219Cl 追加 (U1): 説明は ApplyLocalization で 11 言語
            panelGL = new System.Windows.Forms.Panel();
            labelUnavailable = new System.Windows.Forms.Label();
            flowLayoutPanelTools = new System.Windows.Forms.FlowLayoutPanel();
            labelMagnification = new System.Windows.Forms.Label();
            comboBoxMagnification = new System.Windows.Forms.ComboBox();
            checkBoxFollow = new System.Windows.Forms.CheckBox();
            labelPeriodic = new System.Windows.Forms.Label();
            comboBoxPeriodic = new System.Windows.Forms.ComboBox();
            checkBoxEllipsoids = new System.Windows.Forms.CheckBox();
            buttonFit = new System.Windows.Forms.Button();
            buttonCopyImage = new System.Windows.Forms.Button();
            buttonSaveImage = new System.Windows.Forms.Button();
            labelHint = new System.Windows.Forms.Label();
            labelInfo = new System.Windows.Forms.Label();
            tableLayoutPanelReplay = new System.Windows.Forms.TableLayoutPanel();
            flowLayoutPanelReplay = new System.Windows.Forms.FlowLayoutPanel();
            buttonPrevFrame = new System.Windows.Forms.Button();
            buttonPlay = new System.Windows.Forms.Button();
            buttonNextFrame = new System.Windows.Forms.Button();
            buttonBeforeHeating = new System.Windows.Forms.Button();
            buttonLive = new System.Windows.Forms.Button();
            labelSpeed = new System.Windows.Forms.Label();
            comboBoxSpeed = new System.Windows.Forms.ComboBox();
            trackBarReplay = new System.Windows.Forms.TrackBar();
            labelReplay = new System.Windows.Forms.Label();
            panelGL.SuspendLayout();
            flowLayoutPanelTools.SuspendLayout();
            tableLayoutPanelReplay.SuspendLayout();
            flowLayoutPanelReplay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarReplay).BeginInit();
            SuspendLayout();
            //
            // panelGL
            //
            panelGL.Controls.Add(labelUnavailable);
            panelGL.Dock = System.Windows.Forms.DockStyle.Fill;
            panelGL.Location = new System.Drawing.Point(0, 0);
            panelGL.Name = "panelGL";
            panelGL.Size = new System.Drawing.Size(624, 601);
            panelGL.TabIndex = 0;
            //
            // labelUnavailable
            //
            labelUnavailable.Dock = System.Windows.Forms.DockStyle.Fill;
            labelUnavailable.Location = new System.Drawing.Point(0, 0);
            labelUnavailable.Name = "labelUnavailable";
            labelUnavailable.Padding = new System.Windows.Forms.Padding(12);
            labelUnavailable.Size = new System.Drawing.Size(624, 601);
            labelUnavailable.TabIndex = 0;
            labelUnavailable.Text = "OpenGL is not available.";
            labelUnavailable.Visible = false;
            //
            // flowLayoutPanelTools
            //
            flowLayoutPanelTools.AutoSize = true;
            flowLayoutPanelTools.Controls.Add(labelMagnification);
            flowLayoutPanelTools.Controls.Add(comboBoxMagnification);
            flowLayoutPanelTools.Controls.Add(checkBoxFollow);
            flowLayoutPanelTools.Controls.Add(labelPeriodic);
            flowLayoutPanelTools.Controls.Add(comboBoxPeriodic);
            flowLayoutPanelTools.Controls.Add(checkBoxEllipsoids);
            flowLayoutPanelTools.Controls.Add(buttonFit);
            flowLayoutPanelTools.Controls.Add(buttonCopyImage);
            flowLayoutPanelTools.Controls.Add(buttonSaveImage);
            flowLayoutPanelTools.Dock = System.Windows.Forms.DockStyle.Top;
            flowLayoutPanelTools.Name = "flowLayoutPanelTools";
            flowLayoutPanelTools.Padding = new System.Windows.Forms.Padding(3);
            flowLayoutPanelTools.TabIndex = 1;
            //
            // labelMagnification
            //
            labelMagnification.Anchor = System.Windows.Forms.AnchorStyles.Left;
            labelMagnification.AutoSize = true;
            labelMagnification.Name = "labelMagnification";
            labelMagnification.TabIndex = 0;
            labelMagnification.Text = "Displacements";
            //
            // comboBoxMagnification
            //
            comboBoxMagnification.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxMagnification.FormattingEnabled = true;
            comboBoxMagnification.Items.AddRange(new object[] { "×1", "×2", "×5", "×10" });
            comboBoxMagnification.Name = "comboBoxMagnification";
            comboBoxMagnification.Size = new System.Drawing.Size(52, 23);
            comboBoxMagnification.TabIndex = 1;
            comboBoxMagnification.SelectedIndexChanged += comboBoxMagnification_SelectedIndexChanged;
            //
            // checkBoxFollow
            //
            checkBoxFollow.Anchor = System.Windows.Forms.AnchorStyles.Left;
            checkBoxFollow.AutoSize = true;
            checkBoxFollow.Checked = true;
            checkBoxFollow.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxFollow.Margin = new System.Windows.Forms.Padding(9, 3, 3, 3);
            checkBoxFollow.Name = "checkBoxFollow";
            checkBoxFollow.TabIndex = 2;
            checkBoxFollow.Text = "Follow centre of mass";
            checkBoxFollow.UseVisualStyleBackColor = true;
            checkBoxFollow.CheckedChanged += checkBoxFollow_CheckedChanged;
            //
            // labelPeriodic
            //
            labelPeriodic.Anchor = System.Windows.Forms.AnchorStyles.Left;
            labelPeriodic.AutoSize = true;
            labelPeriodic.Margin = new System.Windows.Forms.Padding(9, 0, 3, 0);
            labelPeriodic.Name = "labelPeriodic";
            labelPeriodic.TabIndex = 3;
            labelPeriodic.Text = "Periodic images";
            //
            // comboBoxPeriodic
            //
            comboBoxPeriodic.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxPeriodic.FormattingEnabled = true;
            comboBoxPeriodic.Items.AddRange(new object[] { "Near the lattice points", "Folded into the cell", "Continuous" });
            comboBoxPeriodic.Name = "comboBoxPeriodic";
            comboBoxPeriodic.Size = new System.Drawing.Size(160, 23);
            comboBoxPeriodic.TabIndex = 4;
            comboBoxPeriodic.SelectedIndexChanged += comboBoxPeriodic_SelectedIndexChanged;
            //
            // checkBoxEllipsoids
            //
            checkBoxEllipsoids.Anchor = System.Windows.Forms.AnchorStyles.Left;
            checkBoxEllipsoids.AutoSize = true;
            checkBoxEllipsoids.Margin = new System.Windows.Forms.Padding(9, 3, 3, 3);
            checkBoxEllipsoids.Name = "checkBoxEllipsoids";
            checkBoxEllipsoids.TabIndex = 5;
            checkBoxEllipsoids.Text = "Ellipsoids of A and B";
            checkBoxEllipsoids.UseVisualStyleBackColor = true;
            checkBoxEllipsoids.CheckedChanged += checkBoxEllipsoids_CheckedChanged;
            //
            // buttonFit
            //
            buttonFit.AutoSize = true;
            buttonFit.Margin = new System.Windows.Forms.Padding(9, 3, 3, 3);
            buttonFit.Name = "buttonFit";
            buttonFit.TabIndex = 6;
            buttonFit.Text = "Fit";
            buttonFit.UseVisualStyleBackColor = true;
            buttonFit.Click += buttonFit_Click;
            //
            // buttonCopyImage
            //
            buttonCopyImage.AutoSize = true;
            buttonCopyImage.Name = "buttonCopyImage";
            buttonCopyImage.TabIndex = 7;
            buttonCopyImage.Text = "Copy image";
            buttonCopyImage.UseVisualStyleBackColor = true;
            buttonCopyImage.Click += buttonCopyImage_Click;
            //
            // buttonSaveImage
            //
            buttonSaveImage.AutoSize = true;
            buttonSaveImage.Name = "buttonSaveImage";
            buttonSaveImage.TabIndex = 8;
            buttonSaveImage.Text = "Save image…";
            buttonSaveImage.UseVisualStyleBackColor = true;
            buttonSaveImage.Click += buttonSaveImage_Click;
            //
            // labelHint
            //
            labelHint.AutoSize = true;
            labelHint.Dock = System.Windows.Forms.DockStyle.Top;
            labelHint.Name = "labelHint";
            labelHint.Padding = new System.Windows.Forms.Padding(6, 0, 6, 3);
            labelHint.TabIndex = 2;
            labelHint.Text = "Double-click an atom: A    Shift + double-click: B    (left drag: rotate, middle drag: move, right drag or wheel: zoom)";
            //
            // labelInfo
            //
            labelInfo.AutoSize = true;
            //labelInfo.Dock = System.Windows.Forms.DockStyle.Bottom; // 261218Cl 変更前 (V2: 再生の欄の表の 4 行目へ。Dock の AutoSize は折り返さず 1 行目が切れていた)
            labelInfo.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            labelInfo.Name = "labelInfo";
            labelInfo.Padding = new System.Windows.Forms.Padding(6, 3, 6, 3);
            labelInfo.TabIndex = 3;
            labelInfo.Text = "info";
            //
            // tableLayoutPanelReplay
            //
            tableLayoutPanelReplay.AutoSize = true;
            tableLayoutPanelReplay.ColumnCount = 1;
            tableLayoutPanelReplay.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanelReplay.Controls.Add(flowLayoutPanelReplay, 0, 0);
            tableLayoutPanelReplay.Controls.Add(trackBarReplay, 0, 1);
            tableLayoutPanelReplay.Controls.Add(labelReplay, 0, 2);
            tableLayoutPanelReplay.Controls.Add(labelInfo, 0, 3);
            tableLayoutPanelReplay.Dock = System.Windows.Forms.DockStyle.Bottom;
            tableLayoutPanelReplay.Name = "tableLayoutPanelReplay";
            tableLayoutPanelReplay.Padding = new System.Windows.Forms.Padding(3, 0, 3, 0);
            tableLayoutPanelReplay.RowCount = 4;
            tableLayoutPanelReplay.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanelReplay.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanelReplay.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanelReplay.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanelReplay.TabIndex = 4;
            //
            // flowLayoutPanelReplay
            //
            flowLayoutPanelReplay.AutoSize = true;
            flowLayoutPanelReplay.Controls.Add(buttonPrevFrame);
            flowLayoutPanelReplay.Controls.Add(buttonPlay);
            flowLayoutPanelReplay.Controls.Add(buttonNextFrame);
            flowLayoutPanelReplay.Controls.Add(buttonBeforeHeating);
            flowLayoutPanelReplay.Controls.Add(buttonLive);
            flowLayoutPanelReplay.Controls.Add(labelSpeed);
            flowLayoutPanelReplay.Controls.Add(comboBoxSpeed);
            flowLayoutPanelReplay.Dock = System.Windows.Forms.DockStyle.Fill;
            flowLayoutPanelReplay.Margin = new System.Windows.Forms.Padding(0);
            flowLayoutPanelReplay.Name = "flowLayoutPanelReplay";
            flowLayoutPanelReplay.TabIndex = 0;
            //
            // buttonPrevFrame
            //
            buttonPrevFrame.AutoSize = true;
            buttonPrevFrame.Name = "buttonPrevFrame";
            buttonPrevFrame.Size = new System.Drawing.Size(36, 25);
            buttonPrevFrame.TabIndex = 0;
            buttonPrevFrame.Text = "◀";
            buttonPrevFrame.UseVisualStyleBackColor = true;
            buttonPrevFrame.Click += buttonPrevFrame_Click;
            //
            // buttonPlay
            //
            buttonPlay.AutoSize = true;
            buttonPlay.Name = "buttonPlay";
            buttonPlay.TabIndex = 1;
            buttonPlay.Text = "Play replay";
            buttonPlay.UseVisualStyleBackColor = true;
            buttonPlay.Click += buttonPlay_Click;
            //
            // buttonNextFrame
            //
            buttonNextFrame.AutoSize = true;
            buttonNextFrame.Name = "buttonNextFrame";
            buttonNextFrame.Size = new System.Drawing.Size(36, 25);
            buttonNextFrame.TabIndex = 2;
            buttonNextFrame.Text = "▶";
            buttonNextFrame.UseVisualStyleBackColor = true;
            buttonNextFrame.Click += buttonNextFrame_Click;
            //
            // buttonBeforeHeating
            //
            buttonBeforeHeating.AutoSize = true;
            buttonBeforeHeating.Margin = new System.Windows.Forms.Padding(9, 3, 3, 3);
            buttonBeforeHeating.Name = "buttonBeforeHeating";
            buttonBeforeHeating.TabIndex = 3;
            buttonBeforeHeating.Text = "Before heating";
            buttonBeforeHeating.UseVisualStyleBackColor = true;
            buttonBeforeHeating.Click += buttonBeforeHeating_Click;
            //
            // buttonLive
            //
            buttonLive.AutoSize = true;
            buttonLive.Margin = new System.Windows.Forms.Padding(9, 3, 3, 3);
            buttonLive.Name = "buttonLive";
            buttonLive.TabIndex = 4;
            buttonLive.Text = "Live";
            buttonLive.UseVisualStyleBackColor = true;
            buttonLive.Click += buttonLive_Click;
            //
            // labelSpeed
            //
            labelSpeed.Anchor = System.Windows.Forms.AnchorStyles.Left;
            labelSpeed.AutoSize = true;
            labelSpeed.Margin = new System.Windows.Forms.Padding(9, 0, 3, 0);
            labelSpeed.Name = "labelSpeed";
            labelSpeed.TabIndex = 5;
            labelSpeed.Text = "Speed";
            //
            // comboBoxSpeed
            //
            comboBoxSpeed.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxSpeed.FormattingEnabled = true;
            comboBoxSpeed.Items.AddRange(new object[] { "0.5 ps/s", "2 ps/s", "5 ps/s", "20 ps/s" });
            comboBoxSpeed.Name = "comboBoxSpeed";
            comboBoxSpeed.Size = new System.Drawing.Size(76, 23);
            comboBoxSpeed.TabIndex = 6;
            comboBoxSpeed.SelectedIndexChanged += comboBoxSpeed_SelectedIndexChanged;
            //
            // trackBarReplay
            //
            trackBarReplay.Dock = System.Windows.Forms.DockStyle.Fill;
            trackBarReplay.LargeChange = 10;
            trackBarReplay.Maximum = 1;
            trackBarReplay.Name = "trackBarReplay";
            trackBarReplay.TabIndex = 1;
            trackBarReplay.TickStyle = System.Windows.Forms.TickStyle.None;
            trackBarReplay.Scroll += trackBarReplay_Scroll;
            trackBarReplay.MouseDown += trackBarReplay_MouseDown;
            trackBarReplay.MouseUp += trackBarReplay_MouseUp;
            trackBarReplay.MouseCaptureChanged += trackBarReplay_MouseCaptureChanged;
            //
            // labelReplay
            //
            labelReplay.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            labelReplay.AutoSize = true;
            labelReplay.Name = "labelReplay";
            labelReplay.Padding = new System.Windows.Forms.Padding(3, 0, 3, 3);
            labelReplay.TabIndex = 2;
            labelReplay.Text = "replay";
            //
            // toolTip (261219Cl 追加 U1)
            //
            toolTip.AutoPopDelay = 20000;
            toolTip.InitialDelay = 500;
            toolTip.ReshowDelay = 100;
            //
            // FormMDViewer
            //
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            //ClientSize = new System.Drawing.Size(624, 601); // 261217Cl 変更前 (V1b)
            //ClientSize = new System.Drawing.Size(760, 680); // 261218Cl 変更前 (V2: 再生の欄の分だけ高く)
            ClientSize = new System.Drawing.Size(760, 760);
            Controls.Add(panelGL);
            Controls.Add(tableLayoutPanelReplay); // 261218Cl 追加 (V2): 再生の欄と説明の欄 (表の中)
            //Controls.Add(labelInfo); // 261218Cl 変更前 (V2)
            Controls.Add(labelHint);
            Controls.Add(flowLayoutPanelTools);
            Name = "FormMDViewer";
            ShowIcon = false;
            StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            Location = new System.Drawing.Point(720, 80);
            Text = "MD Sandbox - 3D (trial)";
            FormClosing += FormMDViewer_FormClosing;
            Load += FormMDViewer_Load;
            VisibleChanged += FormMDViewer_VisibleChanged;
            Resize += FormMDViewer_Resize;
            panelGL.ResumeLayout(false);
            flowLayoutPanelTools.ResumeLayout(false);
            flowLayoutPanelTools.PerformLayout();
            tableLayoutPanelReplay.ResumeLayout(false);
            tableLayoutPanelReplay.PerformLayout();
            flowLayoutPanelReplay.ResumeLayout(false);
            flowLayoutPanelReplay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarReplay).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelGL;
        private System.Windows.Forms.Label labelUnavailable;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelTools;
        private System.Windows.Forms.Label labelMagnification;
        private System.Windows.Forms.ComboBox comboBoxMagnification;
        private System.Windows.Forms.CheckBox checkBoxFollow;
        private System.Windows.Forms.Label labelPeriodic;
        private System.Windows.Forms.ComboBox comboBoxPeriodic;
        private System.Windows.Forms.CheckBox checkBoxEllipsoids;
        private System.Windows.Forms.Button buttonFit;
        private System.Windows.Forms.Button buttonCopyImage;
        private System.Windows.Forms.Button buttonSaveImage;
        private System.Windows.Forms.Label labelHint;
        private System.Windows.Forms.Label labelInfo;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelReplay;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelReplay;
        private System.Windows.Forms.Button buttonPrevFrame;
        private System.Windows.Forms.Button buttonPlay;
        private System.Windows.Forms.Button buttonNextFrame;
        private System.Windows.Forms.Button buttonBeforeHeating;
        private System.Windows.Forms.Button buttonLive;
        private System.Windows.Forms.Label labelSpeed;
        private System.Windows.Forms.ComboBox comboBoxSpeed;
        private System.Windows.Forms.TrackBar trackBarReplay;
        private System.Windows.Forms.Label labelReplay;
        private System.Windows.Forms.ToolTip toolTip; // 261219Cl 追加 (U1)
    }
}
