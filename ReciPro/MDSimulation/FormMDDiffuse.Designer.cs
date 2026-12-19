namespace ReciPro.MDSimulation
{
    partial class FormMDDiffuse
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
            comboBoxInterval = new System.Windows.Forms.ComboBox();
            buttonShuffle = new System.Windows.Forms.Button();
            labelStatus = new System.Windows.Forms.Label();
            tableLayoutPanelMaps = new System.Windows.Forms.TableLayoutPanel();
            labelMd = new System.Windows.Forms.Label();
            labelShuffled = new System.Windows.Forms.Label();
            labelIndependent = new System.Windows.Forms.Label();
            pictureBoxMd = new System.Windows.Forms.PictureBox();
            pictureBoxShuffled = new System.Windows.Forms.PictureBox();
            pictureBoxIndependent = new System.Windows.Forms.PictureBox();
            textBoxTable = new System.Windows.Forms.TextBox();
            buttonClose = new System.Windows.Forms.Button();
            tableLayoutPanelMaps.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxMd).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxShuffled).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxIndependent).BeginInit();
            SuspendLayout();
            //
            // comboBoxInterval
            //
            comboBoxInterval.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxInterval.Location = new System.Drawing.Point(12, 12);
            comboBoxInterval.Name = "comboBoxInterval";
            //comboBoxInterval.Size = new System.Drawing.Size(520, 23); // 261219Cl 変更前 (指摘 2)
            comboBoxInterval.Size = new System.Drawing.Size(400, 23); // 261219Cl 変更 (作者の目視 12-19 の指摘 2): 右の文に幅を回す (最長の fr の区間名でも約 320 px)
            comboBoxInterval.TabIndex = 0;
            comboBoxInterval.SelectedIndexChanged += comboBoxInterval_SelectedIndexChanged;
            //
            // buttonShuffle
            //
            buttonShuffle.AutoSize = true;
            //buttonShuffle.Location = new System.Drawing.Point(544, 11); // 261219Cl 変更前 (指摘 2)
            buttonShuffle.Location = new System.Drawing.Point(424, 11); // 261219Cl 変更 (指摘 2)
            buttonShuffle.Name = "buttonShuffle";
            buttonShuffle.TabIndex = 1;
            buttonShuffle.Text = "Shuffle again";
            buttonShuffle.UseVisualStyleBackColor = true;
            buttonShuffle.Click += buttonShuffle_Click;
            //
            // labelStatus
            //
            labelStatus.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            labelStatus.AutoEllipsis = true;
            //labelStatus.Location = new System.Drawing.Point(660, 15); // 261219Cl 変更前 (指摘 2)
            labelStatus.Location = new System.Drawing.Point(572, 6); // 261219Cl 変更 (作者の目視 12-19 の指摘 2): 2 行で折り返す (地図の枠は y = 44 から)
            labelStatus.Name = "labelStatus";
            //labelStatus.Size = new System.Drawing.Size(288, 18); // 261219Cl 変更前 (指摘 2)
            labelStatus.Size = new System.Drawing.Size(376, 36); // 261219Cl 変更 (指摘 2)
            labelStatus.TabIndex = 2;
            labelStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; // 261219Cl 追加 (指摘 2): 1 行のときは釦と同じ高さに
            //
            // tableLayoutPanelMaps
            //
            tableLayoutPanelMaps.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tableLayoutPanelMaps.ColumnCount = 3;
            tableLayoutPanelMaps.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            tableLayoutPanelMaps.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            tableLayoutPanelMaps.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            tableLayoutPanelMaps.Controls.Add(labelMd, 0, 0);
            tableLayoutPanelMaps.Controls.Add(labelShuffled, 1, 0);
            tableLayoutPanelMaps.Controls.Add(labelIndependent, 2, 0);
            tableLayoutPanelMaps.Controls.Add(pictureBoxMd, 0, 1);
            tableLayoutPanelMaps.Controls.Add(pictureBoxShuffled, 1, 1);
            tableLayoutPanelMaps.Controls.Add(pictureBoxIndependent, 2, 1);
            tableLayoutPanelMaps.Location = new System.Drawing.Point(12, 44);
            tableLayoutPanelMaps.Name = "tableLayoutPanelMaps";
            tableLayoutPanelMaps.RowCount = 2;
            tableLayoutPanelMaps.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanelMaps.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanelMaps.Size = new System.Drawing.Size(936, 340);
            tableLayoutPanelMaps.TabIndex = 3;
            //
            // labelMd
            //
            labelMd.AutoSize = true;
            labelMd.Name = "labelMd";
            labelMd.TabIndex = 0;
            labelMd.Text = "MD (time-correlated displacements)";
            //
            // labelShuffled
            //
            labelShuffled.AutoSize = true;
            labelShuffled.Name = "labelShuffled";
            labelShuffled.TabIndex = 1;
            labelShuffled.Text = "Shuffled (each atom reordered in time)";
            //
            // labelIndependent
            //
            labelIndependent.AutoSize = true;
            labelIndependent.Name = "labelIndependent";
            labelIndependent.TabIndex = 2;
            labelIndependent.Text = "Independent atoms (average over shuffles)";
            //
            // pictureBoxMd
            //
            pictureBoxMd.BackColor = System.Drawing.Color.Black;
            pictureBoxMd.Dock = System.Windows.Forms.DockStyle.Fill;
            pictureBoxMd.Name = "pictureBoxMd";
            pictureBoxMd.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            pictureBoxMd.TabIndex = 3;
            pictureBoxMd.TabStop = false;
            pictureBoxMd.MouseMove += pictureBox_MouseMove;
            //
            // pictureBoxShuffled
            //
            pictureBoxShuffled.BackColor = System.Drawing.Color.Black;
            pictureBoxShuffled.Dock = System.Windows.Forms.DockStyle.Fill;
            pictureBoxShuffled.Name = "pictureBoxShuffled";
            pictureBoxShuffled.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            pictureBoxShuffled.TabIndex = 4;
            pictureBoxShuffled.TabStop = false;
            pictureBoxShuffled.MouseMove += pictureBox_MouseMove;
            //
            // pictureBoxIndependent
            //
            pictureBoxIndependent.BackColor = System.Drawing.Color.Black;
            pictureBoxIndependent.Dock = System.Windows.Forms.DockStyle.Fill;
            pictureBoxIndependent.Name = "pictureBoxIndependent";
            pictureBoxIndependent.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            pictureBoxIndependent.TabIndex = 5;
            pictureBoxIndependent.TabStop = false;
            pictureBoxIndependent.MouseMove += pictureBox_MouseMove;
            //
            // textBoxTable
            //
            textBoxTable.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            textBoxTable.Font = new System.Drawing.Font("Consolas", 9F);
            textBoxTable.Location = new System.Drawing.Point(12, 392);
            textBoxTable.Multiline = true;
            textBoxTable.Name = "textBoxTable";
            textBoxTable.ReadOnly = true;
            textBoxTable.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            textBoxTable.Size = new System.Drawing.Size(936, 204);
            textBoxTable.TabIndex = 4;
            textBoxTable.WordWrap = false;
            //
            // buttonClose
            //
            buttonClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            buttonClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            buttonClose.Location = new System.Drawing.Point(873, 604);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new System.Drawing.Size(75, 26);
            buttonClose.TabIndex = 5;
            buttonClose.Text = "Close";
            buttonClose.UseVisualStyleBackColor = true;
            buttonClose.Click += buttonClose_Click;
            //
            // toolTip (261219Cl 追加 U1)
            //
            toolTip.AutoPopDelay = 20000;
            toolTip.InitialDelay = 500;
            toolTip.ReshowDelay = 100;
            //
            // FormMDDiffuse
            //
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            CancelButton = buttonClose;
            ClientSize = new System.Drawing.Size(960, 640);
            Controls.Add(comboBoxInterval);
            Controls.Add(buttonShuffle);
            Controls.Add(labelStatus);
            Controls.Add(tableLayoutPanelMaps);
            Controls.Add(textBoxTable);
            Controls.Add(buttonClose);
            MinimizeBox = false;
            MinimumSize = new System.Drawing.Size(760, 520);
            Name = "FormMDDiffuse";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Diffuse scattering and correlation shuffle (MD Sandbox)";
            FormClosed += FormMDDiffuse_FormClosed;
            tableLayoutPanelMaps.ResumeLayout(false);
            tableLayoutPanelMaps.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxMd).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxShuffled).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxIndependent).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolTip toolTip; // 261219Cl 追加 (U1)
        private System.Windows.Forms.ComboBox comboBoxInterval;
        private System.Windows.Forms.Button buttonShuffle;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelMaps;
        private System.Windows.Forms.Label labelMd;
        private System.Windows.Forms.Label labelShuffled;
        private System.Windows.Forms.Label labelIndependent;
        private System.Windows.Forms.PictureBox pictureBoxMd;
        private System.Windows.Forms.PictureBox pictureBoxShuffled;
        private System.Windows.Forms.PictureBox pictureBoxIndependent;
        private System.Windows.Forms.TextBox textBoxTable;
        private System.Windows.Forms.Button buttonClose;
    }
}
