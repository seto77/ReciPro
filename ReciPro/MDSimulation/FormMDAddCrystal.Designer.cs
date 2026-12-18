namespace ReciPro.MDSimulation
{
    partial class FormMDAddCrystal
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
            radioButtonLow = new System.Windows.Forms.RadioButton();
            radioButtonHigh = new System.Windows.Forms.RadioButton();
            checkBoxStatic = new System.Windows.Forms.CheckBox();
            checkBoxSelect = new System.Windows.Forms.CheckBox();
            textBoxSummary = new System.Windows.Forms.TextBox();
            buttonOK = new System.Windows.Forms.Button();
            buttonCancel = new System.Windows.Forms.Button();
            SuspendLayout();
            //
            // radioButtonLow
            //
            radioButtonLow.AutoSize = true;
            radioButtonLow.Location = new System.Drawing.Point(12, 12);
            radioButtonLow.Name = "radioButtonLow";
            radioButtonLow.TabIndex = 0;
            radioButtonLow.TabStop = true;
            radioButtonLow.Text = "Low temperature (latest completed interval)";
            radioButtonLow.UseVisualStyleBackColor = true;
            radioButtonLow.CheckedChanged += inputs_Changed;
            //
            // radioButtonHigh
            //
            radioButtonHigh.AutoSize = true;
            radioButtonHigh.Location = new System.Drawing.Point(12, 36);
            radioButtonHigh.Name = "radioButtonHigh";
            radioButtonHigh.TabIndex = 1;
            radioButtonHigh.TabStop = true;
            radioButtonHigh.Text = "High temperature (latest completed interval)";
            radioButtonHigh.UseVisualStyleBackColor = true;
            radioButtonHigh.CheckedChanged += inputs_Changed;
            //
            // checkBoxStatic
            //
            checkBoxStatic.AutoSize = true;
            checkBoxStatic.Location = new System.Drawing.Point(12, 64);
            checkBoxStatic.Name = "checkBoxStatic";
            checkBoxStatic.TabIndex = 2;
            checkBoxStatic.Text = "Add the estimated static displacements to U (solid solution only)";
            checkBoxStatic.UseVisualStyleBackColor = true;
            checkBoxStatic.CheckedChanged += inputs_Changed;
            //
            // checkBoxSelect
            //
            checkBoxSelect.AutoSize = true;
            checkBoxSelect.Checked = true;
            checkBoxSelect.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxSelect.Location = new System.Drawing.Point(12, 88);
            checkBoxSelect.Name = "checkBoxSelect";
            checkBoxSelect.TabIndex = 3;
            checkBoxSelect.Text = "Select the new crystal in the main window (unapplied edits there may be lost)";
            checkBoxSelect.UseVisualStyleBackColor = true;
            //
            // textBoxSummary
            //
            textBoxSummary.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            textBoxSummary.Location = new System.Drawing.Point(12, 116);
            textBoxSummary.Multiline = true;
            textBoxSummary.Name = "textBoxSummary";
            textBoxSummary.ReadOnly = true;
            textBoxSummary.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            textBoxSummary.Size = new System.Drawing.Size(640, 320);
            textBoxSummary.TabIndex = 4;
            //
            // buttonOK
            //
            buttonOK.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            buttonOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            //buttonOK.Location = new System.Drawing.Point(496, 448); // 261219Cl 変更前 (U1: de の「Hinzufügen」が入らない)
            buttonOK.Location = new System.Drawing.Point(476, 448);
            buttonOK.Name = "buttonOK";
            //buttonOK.Size = new System.Drawing.Size(75, 26); // 261219Cl 変更前 (U1)
            buttonOK.Size = new System.Drawing.Size(95, 26);
            buttonOK.TabIndex = 5;
            buttonOK.Text = "Add";
            buttonOK.UseVisualStyleBackColor = true;
            //
            // buttonCancel
            //
            buttonCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            buttonCancel.Location = new System.Drawing.Point(577, 448);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new System.Drawing.Size(75, 26);
            buttonCancel.TabIndex = 6;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            //
            // toolTip (261219Cl 追加 U1)
            //
            toolTip.AutoPopDelay = 20000;
            toolTip.InitialDelay = 500;
            toolTip.ReshowDelay = 100;
            //
            // FormMDAddCrystal
            //
            AcceptButton = buttonOK;
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            CancelButton = buttonCancel;
            ClientSize = new System.Drawing.Size(664, 486);
            Controls.Add(radioButtonLow);
            Controls.Add(radioButtonHigh);
            Controls.Add(checkBoxStatic);
            Controls.Add(checkBoxSelect);
            Controls.Add(textBoxSummary);
            Controls.Add(buttonOK);
            Controls.Add(buttonCancel);
            MinimizeBox = false;
            MinimumSize = new System.Drawing.Size(520, 360);
            Name = "FormMDAddCrystal";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Add crystal from MD";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.RadioButton radioButtonLow;
        private System.Windows.Forms.RadioButton radioButtonHigh;
        private System.Windows.Forms.CheckBox checkBoxStatic;
        private System.Windows.Forms.CheckBox checkBoxSelect;
        private System.Windows.Forms.TextBox textBoxSummary;
        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.ToolTip toolTip; // 261219Cl 追加 (U1)
    }
}
