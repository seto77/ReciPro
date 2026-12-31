// 261231Cl 新規作成
namespace ReciPro
{
    partial class FormPrecessionStepComparison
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
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle styleIndex = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle styleIntensity = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle styleDifference = new System.Windows.Forms.DataGridViewCellStyle();
            toolTip = new System.Windows.Forms.ToolTip(components);
            flowLayoutPanelTop = new System.Windows.Forms.FlowLayoutPanel();
            numericBoxMaxSteps = new Crystallography.Controls.NumericBox();
            buttonCompute = new System.Windows.Forms.Button();
            dataGridView = new Crystallography.Controls.DpiAwareDataGridView();
            columnH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            columnK = new System.Windows.Forms.DataGridViewTextBoxColumn();
            columnI = new System.Windows.Forms.DataGridViewTextBoxColumn();
            columnL = new System.Windows.Forms.DataGridViewTextBoxColumn();
            columnIntensityQuarter = new System.Windows.Forms.DataGridViewTextBoxColumn();
            columnIntensityHalf = new System.Windows.Forms.DataGridViewTextBoxColumn();
            columnIntensityFull = new System.Windows.Forms.DataGridViewTextBoxColumn();
            columnDifferenceQuarter = new System.Windows.Forms.DataGridViewTextBoxColumn();
            columnDifferenceHalf = new System.Windows.Forms.DataGridViewTextBoxColumn();
            flowLayoutPanelBottom = new System.Windows.Forms.FlowLayoutPanel();
            buttonSaveCsv = new System.Windows.Forms.Button();
            buttonCopy = new System.Windows.Forms.Button();
            labelTotal = new System.Windows.Forms.Label();
            statusStrip = new System.Windows.Forms.StatusStrip();
            toolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            flowLayoutPanelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            flowLayoutPanelBottom.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // toolTip
            // 
            toolTip.AutoPopDelay = 10000;
            toolTip.InitialDelay = 500;
            toolTip.IsBalloon = true;
            toolTip.ReshowDelay = 100;
            // 
            // flowLayoutPanelTop
            // 
            flowLayoutPanelTop.AutoSize = true;
            flowLayoutPanelTop.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            flowLayoutPanelTop.Controls.Add(numericBoxMaxSteps);
            flowLayoutPanelTop.Controls.Add(buttonCompute);
            flowLayoutPanelTop.Dock = System.Windows.Forms.DockStyle.Top;
            flowLayoutPanelTop.Location = new System.Drawing.Point(0, 0);
            flowLayoutPanelTop.Name = "flowLayoutPanelTop";
            flowLayoutPanelTop.Padding = new System.Windows.Forms.Padding(4);
            flowLayoutPanelTop.Size = new System.Drawing.Size(560, 41);
            flowLayoutPanelTop.TabIndex = 0;
            // 
            // numericBoxMaxSteps
            // 
            numericBoxMaxSteps.BackColor = System.Drawing.SystemColors.Control;
            numericBoxMaxSteps.DecimalPlaces = 0;
            numericBoxMaxSteps.HeaderText = "Maximum steps";
            numericBoxMaxSteps.Location = new System.Drawing.Point(7, 9);
            numericBoxMaxSteps.Margin = new System.Windows.Forms.Padding(3, 5, 3, 3);
            numericBoxMaxSteps.Maximum = 1080D;
            numericBoxMaxSteps.Minimum = 8D;
            numericBoxMaxSteps.Name = "numericBoxMaxSteps";
            numericBoxMaxSteps.ShowUpDown = true;
            numericBoxMaxSteps.Size = new System.Drawing.Size(160, 24);
            numericBoxMaxSteps.TabIndex = 0;
            numericBoxMaxSteps.UpDown_Increment = 36D;
            numericBoxMaxSteps.Value = 432D;
            numericBoxMaxSteps.ValueBoxWidth = 44;
            // 
            // buttonCompute
            // 
            buttonCompute.AutoSize = true;
            buttonCompute.Location = new System.Drawing.Point(180, 7);
            buttonCompute.Margin = new System.Windows.Forms.Padding(10, 3, 3, 3);
            buttonCompute.Name = "buttonCompute";
            buttonCompute.Size = new System.Drawing.Size(76, 27);
            buttonCompute.TabIndex = 1;
            buttonCompute.Text = "Calculate";
            buttonCompute.UseVisualStyleBackColor = true;
            buttonCompute.Click += buttonCompute_Click;
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AllowUserToResizeRows = false;
            dataGridView.BackgroundColor = System.Drawing.SystemColors.Control;
            dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { columnH, columnK, columnI, columnL, columnIntensityQuarter, columnIntensityHalf, columnIntensityFull, columnDifferenceQuarter, columnDifferenceHalf });
            dataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            dataGridView.Location = new System.Drawing.Point(0, 41);
            dataGridView.Name = "dataGridView";
            dataGridView.ReadOnly = true;
            dataGridView.RowHeadersVisible = false;
            dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dataGridView.Size = new System.Drawing.Size(560, 266);
            dataGridView.TabIndex = 1;
            // 
            // columnH
            // 
            styleIndex.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            columnH.DefaultCellStyle = styleIndex;
            columnH.HeaderText = "h";
            columnH.Name = "columnH";
            columnH.ReadOnly = true;
            columnH.Width = 38;
            // 
            // columnK
            // 
            columnK.DefaultCellStyle = styleIndex;
            columnK.HeaderText = "k";
            columnK.Name = "columnK";
            columnK.ReadOnly = true;
            columnK.Width = 38;
            // 
            // columnI
            // 
            columnI.DefaultCellStyle = styleIndex;
            columnI.HeaderText = "i";
            columnI.Name = "columnI";
            columnI.ReadOnly = true;
            columnI.Visible = false;
            columnI.Width = 38;
            // 
            // columnL
            // 
            columnL.DefaultCellStyle = styleIndex;
            columnL.HeaderText = "l";
            columnL.Name = "columnL";
            columnL.ReadOnly = true;
            columnL.Width = 38;
            // 
            // columnIntensityQuarter
            // 
            styleIntensity.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            styleIntensity.Format = "g4";
            columnIntensityQuarter.DefaultCellStyle = styleIntensity;
            columnIntensityQuarter.HeaderText = "I (1/4)";
            columnIntensityQuarter.Name = "columnIntensityQuarter";
            columnIntensityQuarter.ReadOnly = true;
            columnIntensityQuarter.Width = 80;
            // 
            // columnIntensityHalf
            // 
            columnIntensityHalf.DefaultCellStyle = styleIntensity;
            columnIntensityHalf.HeaderText = "I (1/2)";
            columnIntensityHalf.Name = "columnIntensityHalf";
            columnIntensityHalf.ReadOnly = true;
            columnIntensityHalf.Width = 80;
            // 
            // columnIntensityFull
            // 
            columnIntensityFull.DefaultCellStyle = styleIntensity;
            columnIntensityFull.HeaderText = "I (1)";
            columnIntensityFull.Name = "columnIntensityFull";
            columnIntensityFull.ReadOnly = true;
            columnIntensityFull.Width = 80;
            // 
            // columnDifferenceQuarter
            // 
            styleDifference.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            styleDifference.Format = "+0.0;-0.0;0.0";
            columnDifferenceQuarter.DefaultCellStyle = styleDifference;
            columnDifferenceQuarter.HeaderText = "ΔI (1/4) %";
            columnDifferenceQuarter.Name = "columnDifferenceQuarter";
            columnDifferenceQuarter.ReadOnly = true;
            columnDifferenceQuarter.Width = 90;
            // 
            // columnDifferenceHalf
            // 
            columnDifferenceHalf.DefaultCellStyle = styleDifference;
            columnDifferenceHalf.HeaderText = "ΔI (1/2) %";
            columnDifferenceHalf.Name = "columnDifferenceHalf";
            columnDifferenceHalf.ReadOnly = true;
            columnDifferenceHalf.Width = 90;
            // 
            // flowLayoutPanelBottom
            // 
            flowLayoutPanelBottom.AutoSize = true;
            flowLayoutPanelBottom.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            flowLayoutPanelBottom.Controls.Add(buttonSaveCsv);
            flowLayoutPanelBottom.Controls.Add(buttonCopy);
            flowLayoutPanelBottom.Controls.Add(labelTotal);
            flowLayoutPanelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            flowLayoutPanelBottom.Location = new System.Drawing.Point(0, 307);
            flowLayoutPanelBottom.Name = "flowLayoutPanelBottom";
            flowLayoutPanelBottom.Padding = new System.Windows.Forms.Padding(4);
            flowLayoutPanelBottom.Size = new System.Drawing.Size(560, 41);
            flowLayoutPanelBottom.TabIndex = 2;
            // 
            // buttonSaveCsv
            // 
            buttonSaveCsv.AutoSize = true;
            buttonSaveCsv.Enabled = false;
            buttonSaveCsv.Location = new System.Drawing.Point(7, 7);
            buttonSaveCsv.Name = "buttonSaveCsv";
            buttonSaveCsv.Size = new System.Drawing.Size(90, 27);
            buttonSaveCsv.TabIndex = 0;
            buttonSaveCsv.Text = "Save as CSV";
            buttonSaveCsv.UseVisualStyleBackColor = true;
            buttonSaveCsv.Click += buttonSaveCsv_Click;
            // 
            // buttonCopy
            // 
            buttonCopy.AutoSize = true;
            buttonCopy.Enabled = false;
            buttonCopy.Location = new System.Drawing.Point(103, 7);
            buttonCopy.Name = "buttonCopy";
            buttonCopy.Size = new System.Drawing.Size(120, 27);
            buttonCopy.TabIndex = 1;
            buttonCopy.Text = "Copy to clipboard";
            buttonCopy.UseVisualStyleBackColor = true;
            buttonCopy.Click += buttonCopy_Click;
            // 
            // labelTotal
            // 
            labelTotal.AutoSize = true;
            labelTotal.Location = new System.Drawing.Point(236, 13);
            labelTotal.Margin = new System.Windows.Forms.Padding(10, 9, 3, 3);
            labelTotal.Name = "labelTotal";
            labelTotal.Size = new System.Drawing.Size(0, 17);
            labelTotal.TabIndex = 2;
            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { toolStripStatusLabel });
            statusStrip.Location = new System.Drawing.Point(0, 348);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new System.Drawing.Size(560, 22);
            statusStrip.TabIndex = 3;
            // 
            // toolStripStatusLabel
            // 
            toolStripStatusLabel.Name = "toolStripStatusLabel";
            toolStripStatusLabel.Size = new System.Drawing.Size(13, 17);
            toolStripStatusLabel.Text = "  ";
            // 
            // FormPrecessionStepComparison
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            ClientSize = new System.Drawing.Size(560, 370);
            Controls.Add(dataGridView);
            Controls.Add(flowLayoutPanelBottom);
            Controls.Add(flowLayoutPanelTop);
            Controls.Add(statusStrip);
            Font = new System.Drawing.Font("Segoe UI", 9.75F);
            captureExtender.SetCapture(this, true);
            MinimumSize = new System.Drawing.Size(420, 260);
            Name = "FormPrecessionStepComparison";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Comparison of precession steps";
            FormClosing += FormPrecessionStepComparison_FormClosing;
            VisibleChanged += FormPrecessionStepComparison_VisibleChanged;
            flowLayoutPanelTop.ResumeLayout(false);
            flowLayoutPanelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            flowLayoutPanelBottom.ResumeLayout(false);
            flowLayoutPanelBottom.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelTop;
        private Crystallography.Controls.NumericBox numericBoxMaxSteps;
        private System.Windows.Forms.Button buttonCompute;
        private Crystallography.Controls.DpiAwareDataGridView dataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnH;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnK;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnI;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnL;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnIntensityQuarter;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnIntensityHalf;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnIntensityFull;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnDifferenceQuarter;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnDifferenceHalf;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelBottom;
        private System.Windows.Forms.Button buttonSaveCsv;
        private System.Windows.Forms.Button buttonCopy;
        private System.Windows.Forms.Label labelTotal;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
    }
}
