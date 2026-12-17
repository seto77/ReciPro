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
        private void InitializeComponent()
        {
            panelGL = new System.Windows.Forms.Panel();
            labelUnavailable = new System.Windows.Forms.Label();
            panelGL.SuspendLayout();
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
            // FormMDViewer
            //
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            ClientSize = new System.Drawing.Size(624, 601);
            Controls.Add(panelGL);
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
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelGL;
        private System.Windows.Forms.Label labelUnavailable;
    }
}
