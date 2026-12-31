namespace ReciPro
{
    partial class FormStructureViewer
    {
        /// <summary>必要なデザイナ変数です。</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>使用中のリソースをすべてクリーンアップします。</summary>
        /// <param name="disposing">マネージ リソースが破棄される場合 true、破棄されない場合は false です。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows フォーム デザイナで生成されたコード

        /// <summary>
        /// デザイナ サポートに必要なメソッドです。このメソッドの内容を
        /// コード エディタで変更しないでください。
        /// </summary>
        // (260323Ch) renamed numeric container controls:
        // groupBox1 -> groupBoxProjection
        // groupBox2 -> groupBoxAccessoryControls
        // groupBox3 -> groupBoxRenderingQuality
        // groupBox4 -> groupBoxLabel
        // groupBox5 -> groupBoxTransparency
        // groupBox6 -> groupBoxBondedAtoms
        // groupBox7 -> groupBoxProjectionCenter
        // flowLayoutPanel1 -> flowLayoutPanelLatticePlaneOptions
        // flowLayoutPanel2 -> flowLayoutPanelBoundType
        // flowLayoutPanel3 -> flowLayoutPanelLatticePlaneOpacity
        // flowLayoutPanel4 -> flowLayoutPanelGraphicsInfo
        // flowLayoutPanel5 -> flowLayoutPanelCellEdgeColors
        // flowLayoutPanel6 -> flowLayoutPanelCellPlaneColors
        // panel1 -> panelClientSize
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormStructureViewer));
            splitContainer2 = new System.Windows.Forms.SplitContainer();
            textBoxCalcInformation = new System.Windows.Forms.TextBox();
            label11 = new System.Windows.Forms.Label();
            textBoxAtomInformation = new System.Windows.Forms.TextBox();
            label13 = new System.Windows.Forms.Label();
            splitContainer1 = new System.Windows.Forms.SplitContainer();
            flowLayoutPanelLegend = new System.Windows.Forms.FlowLayoutPanel();
            tabControl = new System.Windows.Forms.TabControl();
            tabPageBounds = new System.Windows.Forms.TabPage();
            tabControlBoundOption = new System.Windows.Forms.TabControl();
            tabPageBoundUnitcell = new System.Windows.Forms.TabPage();
            buttonSetRange2 = new System.Windows.Forms.Button();
            buttonSetRange4 = new System.Windows.Forms.Button();
            buttonSetRange3 = new System.Windows.Forms.Button();
            buttonSetCenter1 = new System.Windows.Forms.Button();
            buttonCenter2 = new System.Windows.Forms.Button();
            buttonSetCenter3 = new System.Windows.Forms.Button();
            buttonSetRange0 = new System.Windows.Forms.Button();
            buttonSetRange1 = new System.Windows.Forms.Button();
            numericBoxCRange = new NumericBox();
            numericBoxBRange = new NumericBox();
            numericBoxARange = new NumericBox();
            numericBoxCCenter = new NumericBox();
            numericBoxBCenter = new NumericBox();
            numericBoxACenter = new NumericBox();
            label2 = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            tabPageBoundPlane = new System.Windows.Forms.TabPage();
            flowLayoutPanelLatticePlaneOptions = new System.Windows.Forms.FlowLayoutPanel();
            checkBoxShowBoundPlanes = new System.Windows.Forms.CheckBox();
            numericBoxBoundPlanesOpacity = new NumericBox();
            checkBoxClipObjects = new System.Windows.Forms.CheckBox();
            flowLayoutPanelBoundType = new System.Windows.Forms.FlowLayoutPanel();
            radioButtonBoundUnitCell = new System.Windows.Forms.RadioButton();
            radioButtonBoundPlane = new System.Windows.Forms.RadioButton();
            tabPageAtom = new System.Windows.Forms.TabPage();
            labelMessage = new System.Windows.Forms.Label();
            tabPageBond = new System.Windows.Forms.TabPage();
            tabPageUnitCell = new System.Windows.Forms.TabPage();
            checkBoxUnitCell = new System.Windows.Forms.CheckBox();
            groupBoxShowUnitCell = new System.Windows.Forms.GroupBox();
            flowLayoutPanelCellPlaneColors = new System.Windows.Forms.FlowLayoutPanel();
            radioButtonCellPlaneColorAll = new System.Windows.Forms.RadioButton();
            colorControlCellPlane = new ColorControl();
            radioButtonCellPlaneColorEach = new System.Windows.Forms.RadioButton();
            colorControlCellPlaneA = new ColorControl();
            colorControlCellPlaneB = new ColorControl();
            colorControlCellPlaneC = new ColorControl();
            numericBoxCellPlaneAlpha = new NumericBox();
            flowLayoutPanelCellEdgeColors = new System.Windows.Forms.FlowLayoutPanel();
            radioButtonCellEdgeColorAll = new System.Windows.Forms.RadioButton();
            colorControlCellEdge = new ColorControl();
            radioButtonCellEdgeColorEach = new System.Windows.Forms.RadioButton();
            colorControlCellEdgeA = new ColorControl();
            colorControlCellEdgeB = new ColorControl();
            colorControlCellEdgeC = new ColorControl();
            flowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
            label8 = new System.Windows.Forms.Label();
            trackBarCellEdgeWidth = new System.Windows.Forms.TrackBar();
            numericBoxCellTranslationC = new NumericBox();
            numericBoxCellTranslationB = new NumericBox();
            numericBoxCellTranslationA = new NumericBox();
            checkBoxShowSubCell = new System.Windows.Forms.CheckBox();
            checkBoxCellShowEdge = new System.Windows.Forms.CheckBox();
            numericBoxSubCellB = new NumericBox();
            label10 = new System.Windows.Forms.Label();
            checkBoxCellShowPlane = new System.Windows.Forms.CheckBox();
            numericBoxSubCellC = new NumericBox();
            numericBoxSubCellA = new NumericBox();
            tabPageLatticePlane = new System.Windows.Forms.TabPage();
            flowLayoutPanelLatticePlaneOpacity = new System.Windows.Forms.FlowLayoutPanel();
            numericBoxLatticePlaneOpacity = new NumericBox();
            tabPageCoordinateInformation = new System.Windows.Forms.TabPage();
            atomCoordinateTable1 = new AtomCoordinateTable();
            tabPageInformation = new System.Windows.Forms.TabPage();
            flowLayoutPanelGraphicsInfo = new System.Windows.Forms.FlowLayoutPanel();
            labelGraphicsCard = new System.Windows.Forms.Label();
            labelGraphicsDriver = new System.Windows.Forms.Label();
            labelOpenGLversion = new System.Windows.Forms.Label();
            tabPageProjection = new System.Windows.Forms.TabPage();
            groupBoxProjectionCenter = new System.Windows.Forms.GroupBox();
            flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            radioButtonProjectionCenter1 = new System.Windows.Forms.RadioButton();
            radioButtonProjectionCenter2 = new System.Windows.Forms.RadioButton();
            radioButtonProjectionCenterCustom = new System.Windows.Forms.RadioButton();
            flowLayoutPanelProjectionCenter = new System.Windows.Forms.FlowLayoutPanel();
            numericBoxProjectionCenterX = new NumericBox();
            numericBoxProjectionCenterY = new NumericBox();
            numericBoxProjectionCenterZ = new NumericBox();
            label9 = new System.Windows.Forms.Label();
            groupBoxProjection = new System.Windows.Forms.GroupBox();
            comboBoxProjectionMode = new System.Windows.Forms.ComboBox();
            trackBarPerspective = new System.Windows.Forms.TrackBar();
            groupBoxTransparency = new System.Windows.Forms.GroupBox();
            comboBoxTransparency = new System.Windows.Forms.ComboBox();
            checkBoxDepthFadingOut = new System.Windows.Forms.CheckBox();
            groupBoxRenderingQuality = new System.Windows.Forms.GroupBox();
            comboBoxRenderingQuality = new System.Windows.Forms.ComboBox();
            groupBoxDepthCueing = new System.Windows.Forms.GroupBox();
            trackBarAdvancedDepthCueingNear = new TrackBarAdvanced();
            label6 = new System.Windows.Forms.Label();
            trackBarAdvancedDepthCueingFar = new TrackBarAdvanced();
            label5 = new System.Windows.Forms.Label();
            tabPageSymElems = new System.Windows.Forms.TabPage();
            groupBoxInversion = new System.Windows.Forms.GroupBox();
            checkBoxSymElems_Inversions = new System.Windows.Forms.CheckBox();
            numericBoxInversionSymbolSize = new NumericBox();
            colorControlInversion = new ColorControl();
            groupBoxPlanes = new System.Windows.Forms.GroupBox();
            checkBoxSymElems_Glides = new System.Windows.Forms.CheckBox();
            numericBoxPlaneSymbolSize = new NumericBox();
            numericBoxPlaneLineWidth = new NumericBox();
            checkBoxSymElems_Mirrors = new System.Windows.Forms.CheckBox();
            colorControlPlane = new ColorControl();
            groupBoxAxes = new System.Windows.Forms.GroupBox();
            checkBoxSymElems_Rotation = new System.Windows.Forms.CheckBox();
            numericBoxAxisSymbolSize = new NumericBox();
            numericBoxAxisLineWidth = new NumericBox();
            checkBoxSymElems_Rotinversions = new System.Windows.Forms.CheckBox();
            checkBoxSymElems_Screws = new System.Windows.Forms.CheckBox();
            colorControlAxisColor = new ColorControl();
            checkBoxShowSymmetryElements = new System.Windows.Forms.CheckBox();
            tabPageMisc = new System.Windows.Forms.TabPage();
            groupBoxLabel = new System.Windows.Forms.GroupBox();
            flowLayoutPanel5 = new System.Windows.Forms.FlowLayoutPanel();
            radioButtonUseMaterialColor = new System.Windows.Forms.RadioButton();
            radioButtonLabelUseFixedColor = new System.Windows.Forms.RadioButton();
            colorControlLabelColor = new ColorControl();
            flowLayoutPanel6 = new System.Windows.Forms.FlowLayoutPanel();
            numericBoxLabelSize = new NumericBox();
            checkBoxLabelWhiteEdge = new System.Windows.Forms.CheckBox();
            flowLayoutPanel7 = new System.Windows.Forms.FlowLayoutPanel();
            checkBoxShowLabel = new System.Windows.Forms.CheckBox();
            label7 = new System.Windows.Forms.Label();
            groupBoxBondedAtoms = new System.Windows.Forms.GroupBox();
            checkBoxShowBondedAtoms = new System.Windows.Forms.CheckBox();
            groupBoxAccessoryControls = new System.Windows.Forms.GroupBox();
            flowLayoutPanel4 = new System.Windows.Forms.FlowLayoutPanel();
            numericBoxLegendSize = new NumericBox();
            checkBoxGroupByElement = new System.Windows.Forms.CheckBox();
            flowLayoutPanel3 = new System.Windows.Forms.FlowLayoutPanel();
            numericBoxLightSize = new NumericBox();
            numericBoxAxesSize = new NumericBox();
            toolStrip1 = new System.Windows.Forms.ToolStrip();
            toolStripButtonCrystalAxes = new System.Windows.Forms.ToolStripButton();
            toolStripButtonLightDirection = new System.Windows.Forms.ToolStripButton();
            toolStripButtonLegend = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            toolStripButtonLikeVesta = new System.Windows.Forms.ToolStripButton();
            toolStripButtonResetRotation = new System.Windows.Forms.ToolStripButton();
            toolStripButtonAtomObjects = new System.Windows.Forms.ToolStripButton();
            toolStripButtonAtomLabels = new System.Windows.Forms.ToolStripButton();
            toolStripButtonUnitCell = new System.Windows.Forms.ToolStripButton();
            toolStripButtonSymmetryElements = new System.Windows.Forms.ToolStripButton();
            menuStrip1 = new System.Windows.Forms.MenuStrip();
            saveImageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            saveImageToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            saveMainToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            saveLegendToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            saveAxesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            saveLightToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            copyToClipboardToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            copyMainToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            copyLegendToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            copyAxesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            copyLightToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            saveMovieToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            SaveMovieMainImageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            SaveMovieCrystalAxesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            exportModelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem(); // 260803Cl 追加: 3Dプリント用STLエクスポート
            toolToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            iLikeVESTAToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            shortcutHint02ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            shortcutHint03ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            shortcutHint04ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            shortcutHint05ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            shortcutHint08ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            shortcutHint09ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            cTRLSHIFTcMainImageToClipboardCTRLRightDoubleClickChangePerspectiveOrthogonalAlternatelyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            cTRLRightDoubleClickChangePerspectiveOrthogonalAlternatelyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            toolTip = new System.Windows.Forms.ToolTip(components);
            sizeControl1 = new SizeControl();
            numericBoxProjWidth = new NumericBox();
            printPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            panelTop = new System.Windows.Forms.Panel();
            statusStrip1 = new System.Windows.Forms.StatusStrip();
            toolStripStatusLabelInitialization = new System.Windows.Forms.ToolStripStatusLabel();
            toolStripStatusLabelRendering = new System.Windows.Forms.ToolStripStatusLabel();
            printDialog1 = new System.Windows.Forms.PrintDialog();
            pageSetupDialog1 = new System.Windows.Forms.PageSetupDialog();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            tabControl.SuspendLayout();
            tabPageBounds.SuspendLayout();
            tabControlBoundOption.SuspendLayout();
            tabPageBoundUnitcell.SuspendLayout();
            flowLayoutPanelLatticePlaneOptions.SuspendLayout();
            flowLayoutPanelBoundType.SuspendLayout();
            tabPageAtom.SuspendLayout();
            tabPageUnitCell.SuspendLayout();
            groupBoxShowUnitCell.SuspendLayout();
            flowLayoutPanelCellPlaneColors.SuspendLayout();
            flowLayoutPanelCellEdgeColors.SuspendLayout();
            flowLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarCellEdgeWidth).BeginInit();
            tabPageLatticePlane.SuspendLayout();
            flowLayoutPanelLatticePlaneOpacity.SuspendLayout();
            tabPageCoordinateInformation.SuspendLayout();
            tabPageInformation.SuspendLayout();
            flowLayoutPanelGraphicsInfo.SuspendLayout();
            tabPageProjection.SuspendLayout();
            groupBoxProjectionCenter.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            flowLayoutPanelProjectionCenter.SuspendLayout();
            groupBoxProjection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarPerspective).BeginInit();
            groupBoxTransparency.SuspendLayout();
            groupBoxRenderingQuality.SuspendLayout();
            groupBoxDepthCueing.SuspendLayout();
            tabPageSymElems.SuspendLayout();
            groupBoxInversion.SuspendLayout();
            groupBoxPlanes.SuspendLayout();
            groupBoxAxes.SuspendLayout();
            tabPageMisc.SuspendLayout();
            groupBoxLabel.SuspendLayout();
            flowLayoutPanel5.SuspendLayout();
            flowLayoutPanel6.SuspendLayout();
            flowLayoutPanel7.SuspendLayout();
            groupBoxBondedAtoms.SuspendLayout();
            groupBoxAccessoryControls.SuspendLayout();
            flowLayoutPanel4.SuspendLayout();
            flowLayoutPanel3.SuspendLayout();
            toolStrip1.SuspendLayout();
            menuStrip1.SuspendLayout();
            panelTop.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer2
            // 
            resources.ApplyResources(splitContainer2, "splitContainer2");
            splitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            splitContainer2.Panel1.Controls.Add(textBoxCalcInformation);
            splitContainer2.Panel1.Controls.Add(label11);
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(textBoxAtomInformation);
            splitContainer2.Panel2.Controls.Add(label13);
            // 
            // textBoxCalcInformation
            // 
            resources.ApplyResources(textBoxCalcInformation, "textBoxCalcInformation");
            textBoxCalcInformation.Name = "textBoxCalcInformation";
            textBoxCalcInformation.ReadOnly = true;
            // 
            // label11
            // 
            resources.ApplyResources(label11, "label11");
            label11.Name = "label11";
            // 
            // textBoxAtomInformation
            // 
            resources.ApplyResources(textBoxAtomInformation, "textBoxAtomInformation");
            textBoxAtomInformation.Name = "textBoxAtomInformation";
            textBoxAtomInformation.ReadOnly = true;
            // 
            // label13
            // 
            resources.ApplyResources(label13, "label13");
            label13.Name = "label13";
            // 
            // splitContainer1
            // 
            resources.ApplyResources(splitContainer1, "splitContainer1");
            splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(flowLayoutPanelLegend);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(tabControl);
            // 
            // flowLayoutPanelLegend
            // 
            resources.ApplyResources(flowLayoutPanelLegend, "flowLayoutPanelLegend");
            flowLayoutPanelLegend.BackColor = System.Drawing.Color.White;
            flowLayoutPanelLegend.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            flowLayoutPanelLegend.Name = "flowLayoutPanelLegend";
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabPageBounds);
            tabControl.Controls.Add(tabPageAtom);
            tabControl.Controls.Add(tabPageBond);
            tabControl.Controls.Add(tabPageUnitCell);
            tabControl.Controls.Add(tabPageLatticePlane);
            tabControl.Controls.Add(tabPageCoordinateInformation);
            tabControl.Controls.Add(tabPageInformation);
            tabControl.Controls.Add(tabPageProjection);
            tabControl.Controls.Add(tabPageSymElems);
            tabControl.Controls.Add(tabPageMisc);
            resources.ApplyResources(tabControl, "tabControl");
            tabControl.HotTrack = true;
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.SelectedIndexChanged += tabControl_SelectedIndexChanged;
            // 
            // tabPageBounds
            // 
            tabPageBounds.BackColor = System.Drawing.SystemColors.Control;
            captureExtender.SetCapture(tabPageBounds, true);
            tabPageBounds.Controls.Add(tabControlBoundOption);
            tabPageBounds.Controls.Add(flowLayoutPanelLatticePlaneOptions);
            tabPageBounds.Controls.Add(flowLayoutPanelBoundType);
            resources.ApplyResources(tabPageBounds, "tabPageBounds");
            tabPageBounds.Name = "tabPageBounds";
            // 
            // tabControlBoundOption
            // 
            resources.ApplyResources(tabControlBoundOption, "tabControlBoundOption");
            tabControlBoundOption.Controls.Add(tabPageBoundUnitcell);
            tabControlBoundOption.Controls.Add(tabPageBoundPlane);
            tabControlBoundOption.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            //tabControlBoundOption.Multiline = true; //260731Cl 削除: 一行表示にするため (falseは既定値なので行ごと不要)
            tabControlBoundOption.Name = "tabControlBoundOption";
            tabControlBoundOption.SelectedIndex = 0;
            tabControlBoundOption.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            // 
            // tabPageBoundUnitcell
            // 
            tabPageBoundUnitcell.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            captureExtender.SetCapture(tabPageBoundUnitcell, true);
            tabPageBoundUnitcell.Controls.Add(buttonSetRange2);
            tabPageBoundUnitcell.Controls.Add(buttonSetRange4);
            tabPageBoundUnitcell.Controls.Add(buttonSetRange3);
            tabPageBoundUnitcell.Controls.Add(buttonSetCenter1);
            tabPageBoundUnitcell.Controls.Add(buttonCenter2);
            tabPageBoundUnitcell.Controls.Add(buttonSetCenter3);
            tabPageBoundUnitcell.Controls.Add(buttonSetRange0);
            tabPageBoundUnitcell.Controls.Add(buttonSetRange1);
            tabPageBoundUnitcell.Controls.Add(numericBoxCRange);
            tabPageBoundUnitcell.Controls.Add(numericBoxBRange);
            tabPageBoundUnitcell.Controls.Add(numericBoxARange);
            tabPageBoundUnitcell.Controls.Add(numericBoxCCenter);
            tabPageBoundUnitcell.Controls.Add(numericBoxBCenter);
            tabPageBoundUnitcell.Controls.Add(numericBoxACenter);
            tabPageBoundUnitcell.Controls.Add(label2);
            tabPageBoundUnitcell.Controls.Add(label4);
            tabPageBoundUnitcell.Controls.Add(label3);
            tabPageBoundUnitcell.Controls.Add(label1);
            resources.ApplyResources(tabPageBoundUnitcell, "tabPageBoundUnitcell");
            tabPageBoundUnitcell.Name = "tabPageBoundUnitcell";
            // 
            // buttonSetRange2
            // 
            resources.ApplyResources(buttonSetRange2, "buttonSetRange2");
            buttonSetRange2.Name = "buttonSetRange2";
            buttonSetRange2.Tag = "0.75";
            toolTip.SetToolTip(buttonSetRange2, resources.GetString("buttonSetRange2.ToolTip"));
            buttonSetRange2.UseVisualStyleBackColor = true;
            buttonSetRange2.Click += buttonSetCenterOrRange_Click;
            // 
            // buttonSetRange4
            // 
            resources.ApplyResources(buttonSetRange4, "buttonSetRange4");
            buttonSetRange4.Name = "buttonSetRange4";
            buttonSetRange4.Tag = "1.5";
            toolTip.SetToolTip(buttonSetRange4, resources.GetString("buttonSetRange4.ToolTip"));
            buttonSetRange4.UseVisualStyleBackColor = true;
            buttonSetRange4.Click += buttonSetCenterOrRange_Click;
            // 
            // buttonSetRange3
            // 
            resources.ApplyResources(buttonSetRange3, "buttonSetRange3");
            buttonSetRange3.Name = "buttonSetRange3";
            buttonSetRange3.Tag = "1";
            toolTip.SetToolTip(buttonSetRange3, resources.GetString("buttonSetRange3.ToolTip"));
            buttonSetRange3.UseVisualStyleBackColor = true;
            buttonSetRange3.Click += buttonSetCenterOrRange_Click;
            // 
            // buttonSetCenter1
            // 
            resources.ApplyResources(buttonSetCenter1, "buttonSetCenter1");
            buttonSetCenter1.Name = "buttonSetCenter1";
            buttonSetCenter1.Tag = "0";
            toolTip.SetToolTip(buttonSetCenter1, resources.GetString("buttonSetCenter1.ToolTip"));
            buttonSetCenter1.UseVisualStyleBackColor = true;
            buttonSetCenter1.Click += buttonSetCenterOrRange_Click;
            // 
            // buttonCenter2
            // 
            resources.ApplyResources(buttonCenter2, "buttonCenter2");
            buttonCenter2.Name = "buttonCenter2";
            buttonCenter2.Tag = "0.25";
            toolTip.SetToolTip(buttonCenter2, resources.GetString("buttonCenter2.ToolTip"));
            buttonCenter2.UseVisualStyleBackColor = true;
            buttonCenter2.Click += buttonSetCenterOrRange_Click;
            // 
            // buttonSetCenter3
            // 
            resources.ApplyResources(buttonSetCenter3, "buttonSetCenter3");
            buttonSetCenter3.Name = "buttonSetCenter3";
            buttonSetCenter3.Tag = "0.5";
            toolTip.SetToolTip(buttonSetCenter3, resources.GetString("buttonSetCenter3.ToolTip"));
            buttonSetCenter3.UseVisualStyleBackColor = true;
            buttonSetCenter3.Click += buttonSetCenterOrRange_Click;
            // 
            // buttonSetRange0
            // 
            resources.ApplyResources(buttonSetRange0, "buttonSetRange0");
            buttonSetRange0.Name = "buttonSetRange0";
            buttonSetRange0.Tag = "0.25";
            toolTip.SetToolTip(buttonSetRange0, resources.GetString("buttonSetRange0.ToolTip"));
            buttonSetRange0.UseVisualStyleBackColor = true;
            buttonSetRange0.Click += buttonSetCenterOrRange_Click;
            // 
            // buttonSetRange1
            // 
            resources.ApplyResources(buttonSetRange1, "buttonSetRange1");
            buttonSetRange1.Name = "buttonSetRange1";
            buttonSetRange1.Tag = "0.5";
            toolTip.SetToolTip(buttonSetRange1, resources.GetString("buttonSetRange1.ToolTip"));
            buttonSetRange1.UseVisualStyleBackColor = true;
            buttonSetRange1.Click += buttonSetCenterOrRange_Click;
            // 
            // numericBoxCRange
            // 
            numericBoxCRange.BackColor = System.Drawing.SystemColors.Control;
            numericBoxCRange.DecimalPlaces = 2;
            resources.ApplyResources(numericBoxCRange, "numericBoxCRange");
            numericBoxCRange.Maximum = 10D;
            numericBoxCRange.Minimum = 0D;
            numericBoxCRange.Name = "numericBoxCRange";
            numericBoxCRange.ShowFraction = true;
            numericBoxCRange.ShowUpDown = true;
            numericBoxCRange.ThousandsSeparator = true;
            toolTip.SetToolTip(numericBoxCRange, resources.GetString("numericBoxCRange.ToolTip"));
            numericBoxCRange.UpDown_Increment = 0.25D;
            numericBoxCRange.Value = 0.5D;
            numericBoxCRange.ValueChanged += numericBoxCMax_ValueChanged;
            // 
            // numericBoxBRange
            // 
            numericBoxBRange.BackColor = System.Drawing.SystemColors.Control;
            numericBoxBRange.DecimalPlaces = 2;
            resources.ApplyResources(numericBoxBRange, "numericBoxBRange");
            numericBoxBRange.Maximum = 10D;
            numericBoxBRange.Minimum = 0D;
            numericBoxBRange.Name = "numericBoxBRange";
            numericBoxBRange.ShowFraction = true;
            numericBoxBRange.ShowUpDown = true;
            numericBoxBRange.ThousandsSeparator = true;
            toolTip.SetToolTip(numericBoxBRange, resources.GetString("numericBoxBRange.ToolTip"));
            numericBoxBRange.UpDown_Increment = 0.25D;
            numericBoxBRange.Value = 0.5D;
            numericBoxBRange.ValueChanged += numericBoxCMax_ValueChanged;
            // 
            // numericBoxARange
            // 
            numericBoxARange.BackColor = System.Drawing.SystemColors.Control;
            numericBoxARange.DecimalPlaces = 2;
            resources.ApplyResources(numericBoxARange, "numericBoxARange");
            numericBoxARange.Maximum = 10D;
            numericBoxARange.Minimum = 0D;
            numericBoxARange.Name = "numericBoxARange";
            numericBoxARange.ShowFraction = true;
            numericBoxARange.ShowUpDown = true;
            numericBoxARange.ThousandsSeparator = true;
            toolTip.SetToolTip(numericBoxARange, resources.GetString("numericBoxARange.ToolTip"));
            numericBoxARange.UpDown_Increment = 0.25D;
            numericBoxARange.Value = 0.5D;
            numericBoxARange.ValueChanged += numericBoxCMax_ValueChanged;
            // 
            // numericBoxCCenter
            // 
            numericBoxCCenter.BackColor = System.Drawing.SystemColors.Control;
            numericBoxCCenter.DecimalPlaces = 2;
            resources.ApplyResources(numericBoxCCenter, "numericBoxCCenter");
            numericBoxCCenter.Maximum = 10D;
            //numericBoxCCenter.Minimum = 0D; // 261105Cl 変更前
            numericBoxCCenter.Minimum = -10D; // 261105Cl 変更 (監査 H3): Center の符号を反転したので (正で +c の向き)、旧版で Center = v だった範囲を −v で再現できるよう負も許す
            numericBoxCCenter.Name = "numericBoxCCenter";
            numericBoxCCenter.ShowFraction = true;
            numericBoxCCenter.ShowUpDown = true;
            numericBoxCCenter.ThousandsSeparator = true;
            toolTip.SetToolTip(numericBoxCCenter, resources.GetString("numericBoxCCenter.ToolTip"));
            numericBoxCCenter.UpDown_Increment = 0.25D;
            numericBoxCCenter.ValueChanged += numericBoxCMax_ValueChanged;
            // 
            // numericBoxBCenter
            // 
            numericBoxBCenter.BackColor = System.Drawing.SystemColors.Control;
            numericBoxBCenter.DecimalPlaces = 2;
            resources.ApplyResources(numericBoxBCenter, "numericBoxBCenter");
            numericBoxBCenter.Maximum = 10D;
            //numericBoxBCenter.Minimum = 0D; // 261105Cl 変更前
            numericBoxBCenter.Minimum = -10D; // 261105Cl 変更 (監査 H3): Center の符号を反転したので (正で +b の向き)、旧版で Center = v だった範囲を −v で再現できるよう負も許す
            numericBoxBCenter.Name = "numericBoxBCenter";
            numericBoxBCenter.ShowFraction = true;
            numericBoxBCenter.ShowUpDown = true;
            numericBoxBCenter.ThousandsSeparator = true;
            toolTip.SetToolTip(numericBoxBCenter, resources.GetString("numericBoxBCenter.ToolTip"));
            numericBoxBCenter.UpDown_Increment = 0.25D;
            numericBoxBCenter.ValueChanged += numericBoxCMax_ValueChanged;
            // 
            // numericBoxACenter
            // 
            numericBoxACenter.BackColor = System.Drawing.SystemColors.Control;
            numericBoxACenter.DecimalPlaces = 2;
            resources.ApplyResources(numericBoxACenter, "numericBoxACenter");
            numericBoxACenter.Maximum = 10D;
            //numericBoxACenter.Minimum = 0D; // 261105Cl 変更前
            numericBoxACenter.Minimum = -10D; // 261105Cl 変更 (監査 H3): Center の符号を反転したので (正で +a の向き)、旧版で Center = v だった範囲を −v で再現できるよう負も許す
            numericBoxACenter.Name = "numericBoxACenter";
            numericBoxACenter.ShowFraction = true;
            numericBoxACenter.ShowUpDown = true;
            numericBoxACenter.ThousandsSeparator = true;
            toolTip.SetToolTip(numericBoxACenter, resources.GetString("numericBoxACenter.ToolTip"));
            numericBoxACenter.UpDown_Increment = 0.25D;
            numericBoxACenter.ValueChanged += numericBoxCMax_ValueChanged;
            // 
            // label2
            // 
            resources.ApplyResources(label2, "label2");
            label2.Name = "label2";
            toolTip.SetToolTip(label2, resources.GetString("label2.ToolTip"));
            // 
            // label4
            // 
            resources.ApplyResources(label4, "label4");
            label4.Name = "label4";
            toolTip.SetToolTip(label4, resources.GetString("label4.ToolTip"));
            // 
            // label3
            // 
            resources.ApplyResources(label3, "label3");
            label3.Name = "label3";
            toolTip.SetToolTip(label3, resources.GetString("label3.ToolTip"));
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.Name = "label1";
            toolTip.SetToolTip(label1, resources.GetString("label1.ToolTip"));
            // 
            // tabPageBoundPlane
            // 
            tabPageBoundPlane.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            captureExtender.SetCapture(tabPageBoundPlane, true);
            resources.ApplyResources(tabPageBoundPlane, "tabPageBoundPlane");
            tabPageBoundPlane.Name = "tabPageBoundPlane";
            // 
            // flowLayoutPanelLatticePlaneOptions
            // 
            resources.ApplyResources(flowLayoutPanelLatticePlaneOptions, "flowLayoutPanelLatticePlaneOptions");
            flowLayoutPanelLatticePlaneOptions.Controls.Add(checkBoxShowBoundPlanes);
            flowLayoutPanelLatticePlaneOptions.Controls.Add(numericBoxBoundPlanesOpacity);
            flowLayoutPanelLatticePlaneOptions.Controls.Add(checkBoxClipObjects);
            flowLayoutPanelLatticePlaneOptions.Name = "flowLayoutPanelLatticePlaneOptions";
            // 
            // checkBoxShowBoundPlanes
            // 
            resources.ApplyResources(checkBoxShowBoundPlanes, "checkBoxShowBoundPlanes");
            checkBoxShowBoundPlanes.Name = "checkBoxShowBoundPlanes";
            toolTip.SetToolTip(checkBoxShowBoundPlanes, resources.GetString("checkBoxShowBoundPlanes.ToolTip"));
            checkBoxShowBoundPlanes.UseVisualStyleBackColor = true;
            checkBoxShowBoundPlanes.CheckedChanged += checkBoxShowBoundPlanes_CheckedChanged;
            // 
            // numericBoxBoundPlanesOpacity
            // 
            numericBoxBoundPlanesOpacity.BackColor = System.Drawing.SystemColors.Control;
            numericBoxBoundPlanesOpacity.DecimalPlaces = 1;
            resources.ApplyResources(numericBoxBoundPlanesOpacity, "numericBoxBoundPlanesOpacity");
            numericBoxBoundPlanesOpacity.Maximum = 1D;
            numericBoxBoundPlanesOpacity.Minimum = 0D;
            numericBoxBoundPlanesOpacity.Name = "numericBoxBoundPlanesOpacity";
            numericBoxBoundPlanesOpacity.ShowUpDown = true;
            numericBoxBoundPlanesOpacity.SkipEventDuringInput = false;
            numericBoxBoundPlanesOpacity.ThousandsSeparator = true;
            toolTip.SetToolTip(numericBoxBoundPlanesOpacity, resources.GetString("numericBoxBoundPlanesOpacity.ToolTip"));
            numericBoxBoundPlanesOpacity.UpDown_Increment = 0.1D;
            numericBoxBoundPlanesOpacity.Value = 0.7D;
            numericBoxBoundPlanesOpacity.ValueChanged += numericBoxLatticePlaneOpacity_ValueChanged;
            // 
            // checkBoxClipObjects
            // 
            resources.ApplyResources(checkBoxClipObjects, "checkBoxClipObjects");
            checkBoxClipObjects.Name = "checkBoxClipObjects";
            toolTip.SetToolTip(checkBoxClipObjects, resources.GetString("checkBoxClipObjects.ToolTip"));
            checkBoxClipObjects.UseVisualStyleBackColor = true;
            checkBoxClipObjects.CheckedChanged += checkBoxShowBoundPlanes_CheckedChanged;
            // 
            // flowLayoutPanelBoundType
            // 
            resources.ApplyResources(flowLayoutPanelBoundType, "flowLayoutPanelBoundType");
            flowLayoutPanelBoundType.Controls.Add(radioButtonBoundUnitCell);
            flowLayoutPanelBoundType.Controls.Add(radioButtonBoundPlane);
            flowLayoutPanelBoundType.Name = "flowLayoutPanelBoundType";
            // 
            // radioButtonBoundUnitCell
            // 
            resources.ApplyResources(radioButtonBoundUnitCell, "radioButtonBoundUnitCell");
            radioButtonBoundUnitCell.Checked = true;
            radioButtonBoundUnitCell.Name = "radioButtonBoundUnitCell";
            radioButtonBoundUnitCell.TabStop = true;
            toolTip.SetToolTip(radioButtonBoundUnitCell, resources.GetString("radioButtonBoundUnitCell.ToolTip"));
            radioButtonBoundUnitCell.UseVisualStyleBackColor = true;
            radioButtonBoundUnitCell.CheckedChanged += radioButtonUnitCell_CheckedChanged;
            // 
            // radioButtonBoundPlane
            // 
            resources.ApplyResources(radioButtonBoundPlane, "radioButtonBoundPlane");
            radioButtonBoundPlane.Name = "radioButtonBoundPlane";
            toolTip.SetToolTip(radioButtonBoundPlane, resources.GetString("radioButtonBoundPlane.ToolTip"));
            radioButtonBoundPlane.UseVisualStyleBackColor = true;
            // 
            // tabPageAtom
            // 
            captureExtender.SetCapture(tabPageAtom, true);
            tabPageAtom.Controls.Add(labelMessage);
            resources.ApplyResources(tabPageAtom, "tabPageAtom");
            tabPageAtom.Name = "tabPageAtom";
            // 
            // labelMessage
            // 
            resources.ApplyResources(labelMessage, "labelMessage");
            labelMessage.ForeColor = System.Drawing.Color.Red;
            labelMessage.Name = "labelMessage";
            // 
            // tabPageBond
            // 
            captureExtender.SetCapture(tabPageBond, true);
            resources.ApplyResources(tabPageBond, "tabPageBond");
            tabPageBond.Name = "tabPageBond";
            // 
            // tabPageUnitCell
            // 
            tabPageUnitCell.BackColor = System.Drawing.Color.Transparent;
            captureExtender.SetCapture(tabPageUnitCell, true);
            tabPageUnitCell.Controls.Add(checkBoxUnitCell);
            tabPageUnitCell.Controls.Add(groupBoxShowUnitCell);
            resources.ApplyResources(tabPageUnitCell, "tabPageUnitCell");
            tabPageUnitCell.Name = "tabPageUnitCell";
            tabPageUnitCell.UseVisualStyleBackColor = true;
            // 
            // checkBoxUnitCell
            // 
            resources.ApplyResources(checkBoxUnitCell, "checkBoxUnitCell");
            checkBoxUnitCell.BackColor = System.Drawing.SystemColors.Control;
            checkBoxUnitCell.Checked = true;
            checkBoxUnitCell.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxUnitCell.Name = "checkBoxUnitCell";
            toolTip.SetToolTip(checkBoxUnitCell, resources.GetString("checkBoxUnitCell.ToolTip"));
            checkBoxUnitCell.UseVisualStyleBackColor = false;
            checkBoxUnitCell.CheckedChanged += unitCell_PropertyChanged;
            // 
            // groupBoxShowUnitCell
            // 
            groupBoxShowUnitCell.BackColor = System.Drawing.SystemColors.Control;
            groupBoxShowUnitCell.Controls.Add(flowLayoutPanelCellPlaneColors);
            groupBoxShowUnitCell.Controls.Add(flowLayoutPanelCellEdgeColors);
            groupBoxShowUnitCell.Controls.Add(numericBoxCellTranslationC);
            groupBoxShowUnitCell.Controls.Add(numericBoxCellTranslationB);
            groupBoxShowUnitCell.Controls.Add(numericBoxCellTranslationA);
            groupBoxShowUnitCell.Controls.Add(checkBoxShowSubCell);
            groupBoxShowUnitCell.Controls.Add(checkBoxCellShowEdge);
            groupBoxShowUnitCell.Controls.Add(numericBoxSubCellB);
            groupBoxShowUnitCell.Controls.Add(label10);
            groupBoxShowUnitCell.Controls.Add(checkBoxCellShowPlane);
            groupBoxShowUnitCell.Controls.Add(numericBoxSubCellC);
            groupBoxShowUnitCell.Controls.Add(numericBoxSubCellA);
            resources.ApplyResources(groupBoxShowUnitCell, "groupBoxShowUnitCell");
            groupBoxShowUnitCell.Name = "groupBoxShowUnitCell";
            groupBoxShowUnitCell.TabStop = false;
            toolTip.SetToolTip(groupBoxShowUnitCell, resources.GetString("groupBoxShowUnitCell.ToolTip"));
            // 
            // flowLayoutPanelCellPlaneColors
            // 
            resources.ApplyResources(flowLayoutPanelCellPlaneColors, "flowLayoutPanelCellPlaneColors");
            flowLayoutPanelCellPlaneColors.Controls.Add(radioButtonCellPlaneColorAll);
            flowLayoutPanelCellPlaneColors.Controls.Add(colorControlCellPlane);
            flowLayoutPanelCellPlaneColors.Controls.Add(radioButtonCellPlaneColorEach);
            flowLayoutPanelCellPlaneColors.Controls.Add(colorControlCellPlaneA);
            flowLayoutPanelCellPlaneColors.Controls.Add(colorControlCellPlaneB);
            flowLayoutPanelCellPlaneColors.Controls.Add(colorControlCellPlaneC);
            flowLayoutPanelCellPlaneColors.Controls.Add(numericBoxCellPlaneAlpha);
            flowLayoutPanelCellPlaneColors.Name = "flowLayoutPanelCellPlaneColors";
            // 
            // radioButtonCellPlaneColorAll
            // 
            resources.ApplyResources(radioButtonCellPlaneColorAll, "radioButtonCellPlaneColorAll");
            radioButtonCellPlaneColorAll.Checked = true;
            radioButtonCellPlaneColorAll.Name = "radioButtonCellPlaneColorAll";
            radioButtonCellPlaneColorAll.TabStop = true;
            toolTip.SetToolTip(radioButtonCellPlaneColorAll, resources.GetString("radioButtonCellPlaneColorAll.ToolTip"));
            radioButtonCellPlaneColorAll.UseVisualStyleBackColor = true;
            radioButtonCellPlaneColorAll.CheckedChanged += unitCell_PropertyChanged;
            // 
            // colorControlCellPlane
            // 
            resources.ApplyResources(colorControlCellPlane, "colorControlCellPlane");
            colorControlCellPlane.BackColor = System.Drawing.SystemColors.Control;
            colorControlCellPlane.BoxSize = new System.Drawing.Size(20, 20);
            colorControlCellPlane.Color = System.Drawing.Color.FromArgb(192, 192, 192);
            colorControlCellPlane.Name = "colorControlCellPlane";
            toolTip.SetToolTip(colorControlCellPlane, resources.GetString("colorControlCellPlane.ToolTip"));
            colorControlCellPlane.ColorChanged += unitCell_PropertyChanged;
            // 
            // radioButtonCellPlaneColorEach
            // 
            resources.ApplyResources(radioButtonCellPlaneColorEach, "radioButtonCellPlaneColorEach");
            radioButtonCellPlaneColorEach.Name = "radioButtonCellPlaneColorEach";
            toolTip.SetToolTip(radioButtonCellPlaneColorEach, resources.GetString("radioButtonCellPlaneColorEach.ToolTip"));
            radioButtonCellPlaneColorEach.UseVisualStyleBackColor = true;
            radioButtonCellPlaneColorEach.CheckedChanged += unitCell_PropertyChanged;
            // 
            // colorControlCellPlaneA
            // 
            resources.ApplyResources(colorControlCellPlaneA, "colorControlCellPlaneA");
            colorControlCellPlaneA.BackColor = System.Drawing.SystemColors.Control;
            colorControlCellPlaneA.BoxSize = new System.Drawing.Size(20, 20);
            colorControlCellPlaneA.Color = System.Drawing.Color.FromArgb(255, 0, 0);
            colorControlCellPlaneA.Name = "colorControlCellPlaneA";
            toolTip.SetToolTip(colorControlCellPlaneA, resources.GetString("colorControlCellPlaneA.ToolTip"));
            colorControlCellPlaneA.ColorChanged += unitCell_PropertyChanged;
            // 
            // colorControlCellPlaneB
            // 
            resources.ApplyResources(colorControlCellPlaneB, "colorControlCellPlaneB");
            colorControlCellPlaneB.BackColor = System.Drawing.SystemColors.Control;
            colorControlCellPlaneB.BoxSize = new System.Drawing.Size(20, 20);
            colorControlCellPlaneB.Color = System.Drawing.Color.FromArgb(0, 128, 0);
            colorControlCellPlaneB.Name = "colorControlCellPlaneB";
            toolTip.SetToolTip(colorControlCellPlaneB, resources.GetString("colorControlCellPlaneB.ToolTip"));
            colorControlCellPlaneB.ColorChanged += unitCell_PropertyChanged;
            // 
            // colorControlCellPlaneC
            // 
            resources.ApplyResources(colorControlCellPlaneC, "colorControlCellPlaneC");
            colorControlCellPlaneC.BackColor = System.Drawing.SystemColors.Control;
            colorControlCellPlaneC.BoxSize = new System.Drawing.Size(20, 20);
            colorControlCellPlaneC.Color = System.Drawing.Color.FromArgb(0, 0, 255);
            colorControlCellPlaneC.Name = "colorControlCellPlaneC";
            toolTip.SetToolTip(colorControlCellPlaneC, resources.GetString("colorControlCellPlaneC.ToolTip"));
            colorControlCellPlaneC.ColorChanged += unitCell_PropertyChanged;
            // 
            // numericBoxCellPlaneAlpha
            // 
            numericBoxCellPlaneAlpha.BackColor = System.Drawing.Color.Transparent;
            numericBoxCellPlaneAlpha.DecimalPlaces = 1;
            resources.ApplyResources(numericBoxCellPlaneAlpha, "numericBoxCellPlaneAlpha");
            numericBoxCellPlaneAlpha.Maximum = 1D;
            numericBoxCellPlaneAlpha.Minimum = 0D;
            numericBoxCellPlaneAlpha.Name = "numericBoxCellPlaneAlpha";
            numericBoxCellPlaneAlpha.ShowUpDown = true;
            numericBoxCellPlaneAlpha.SkipEventDuringInput = false;
            numericBoxCellPlaneAlpha.ThousandsSeparator = true;
            toolTip.SetToolTip(numericBoxCellPlaneAlpha, resources.GetString("numericBoxCellPlaneAlpha.ToolTip"));
            numericBoxCellPlaneAlpha.UpDown_Increment = 0.1D;
            numericBoxCellPlaneAlpha.Value = 0.3D;
            numericBoxCellPlaneAlpha.ValueBoxWidth = 50;
            numericBoxCellPlaneAlpha.ValueChanged += unitCell_PropertyChanged;
            // 
            // flowLayoutPanelCellEdgeColors
            // 
            resources.ApplyResources(flowLayoutPanelCellEdgeColors, "flowLayoutPanelCellEdgeColors");
            flowLayoutPanelCellEdgeColors.Controls.Add(radioButtonCellEdgeColorAll);
            flowLayoutPanelCellEdgeColors.Controls.Add(colorControlCellEdge);
            flowLayoutPanelCellEdgeColors.Controls.Add(radioButtonCellEdgeColorEach);
            flowLayoutPanelCellEdgeColors.Controls.Add(colorControlCellEdgeA);
            flowLayoutPanelCellEdgeColors.Controls.Add(colorControlCellEdgeB);
            flowLayoutPanelCellEdgeColors.Controls.Add(colorControlCellEdgeC);
            flowLayoutPanelCellEdgeColors.Controls.Add(flowLayoutPanel2);
            flowLayoutPanelCellEdgeColors.Name = "flowLayoutPanelCellEdgeColors";
            // 
            // radioButtonCellEdgeColorAll
            // 
            resources.ApplyResources(radioButtonCellEdgeColorAll, "radioButtonCellEdgeColorAll");
            radioButtonCellEdgeColorAll.Name = "radioButtonCellEdgeColorAll";
            toolTip.SetToolTip(radioButtonCellEdgeColorAll, resources.GetString("radioButtonCellEdgeColorAll.ToolTip"));
            radioButtonCellEdgeColorAll.UseVisualStyleBackColor = true;
            radioButtonCellEdgeColorAll.CheckedChanged += unitCell_PropertyChanged;
            // 
            // colorControlCellEdge
            // 
            resources.ApplyResources(colorControlCellEdge, "colorControlCellEdge");
            colorControlCellEdge.BackColor = System.Drawing.SystemColors.Control;
            colorControlCellEdge.BoxSize = new System.Drawing.Size(20, 20);
            colorControlCellEdge.Color = System.Drawing.Color.FromArgb(128, 128, 128);
            colorControlCellEdge.Name = "colorControlCellEdge";
            toolTip.SetToolTip(colorControlCellEdge, resources.GetString("colorControlCellEdge.ToolTip"));
            colorControlCellEdge.ColorChanged += unitCell_PropertyChanged;
            // 
            // radioButtonCellEdgeColorEach
            // 
            resources.ApplyResources(radioButtonCellEdgeColorEach, "radioButtonCellEdgeColorEach");
            radioButtonCellEdgeColorEach.Checked = true;
            radioButtonCellEdgeColorEach.Name = "radioButtonCellEdgeColorEach";
            radioButtonCellEdgeColorEach.TabStop = true;
            toolTip.SetToolTip(radioButtonCellEdgeColorEach, resources.GetString("radioButtonCellEdgeColorEach.ToolTip"));
            radioButtonCellEdgeColorEach.UseVisualStyleBackColor = true;
            radioButtonCellEdgeColorEach.CheckedChanged += unitCell_PropertyChanged;
            // 
            // colorControlCellEdgeA
            // 
            resources.ApplyResources(colorControlCellEdgeA, "colorControlCellEdgeA");
            colorControlCellEdgeA.BackColor = System.Drawing.SystemColors.Control;
            colorControlCellEdgeA.BoxSize = new System.Drawing.Size(20, 20);
            colorControlCellEdgeA.Color = System.Drawing.Color.FromArgb(255, 0, 0);
            colorControlCellEdgeA.Name = "colorControlCellEdgeA";
            toolTip.SetToolTip(colorControlCellEdgeA, resources.GetString("colorControlCellEdgeA.ToolTip"));
            colorControlCellEdgeA.ColorChanged += unitCell_PropertyChanged;
            // 
            // colorControlCellEdgeB
            // 
            resources.ApplyResources(colorControlCellEdgeB, "colorControlCellEdgeB");
            colorControlCellEdgeB.BackColor = System.Drawing.SystemColors.Control;
            colorControlCellEdgeB.BoxSize = new System.Drawing.Size(20, 20);
            colorControlCellEdgeB.Color = System.Drawing.Color.FromArgb(0, 128, 0);
            colorControlCellEdgeB.Name = "colorControlCellEdgeB";
            toolTip.SetToolTip(colorControlCellEdgeB, resources.GetString("colorControlCellEdgeB.ToolTip"));
            colorControlCellEdgeB.ColorChanged += unitCell_PropertyChanged;
            // 
            // colorControlCellEdgeC
            // 
            resources.ApplyResources(colorControlCellEdgeC, "colorControlCellEdgeC");
            colorControlCellEdgeC.BackColor = System.Drawing.SystemColors.Control;
            colorControlCellEdgeC.BoxSize = new System.Drawing.Size(20, 20);
            colorControlCellEdgeC.Color = System.Drawing.Color.FromArgb(0, 0, 255);
            colorControlCellEdgeC.Name = "colorControlCellEdgeC";
            toolTip.SetToolTip(colorControlCellEdgeC, resources.GetString("colorControlCellEdgeC.ToolTip"));
            colorControlCellEdgeC.ColorChanged += unitCell_PropertyChanged;
            // 
            // flowLayoutPanel2
            // 
            resources.ApplyResources(flowLayoutPanel2, "flowLayoutPanel2");
            flowLayoutPanel2.Controls.Add(label8);
            flowLayoutPanel2.Controls.Add(trackBarCellEdgeWidth);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            // 
            // label8
            // 
            resources.ApplyResources(label8, "label8");
            label8.Name = "label8";
            toolTip.SetToolTip(label8, resources.GetString("label8.ToolTip"));
            // 
            // trackBarCellEdgeWidth
            // 
            resources.ApplyResources(trackBarCellEdgeWidth, "trackBarCellEdgeWidth");
            trackBarCellEdgeWidth.LargeChange = 1;
            trackBarCellEdgeWidth.Maximum = 5;
            trackBarCellEdgeWidth.Minimum = 1;
            trackBarCellEdgeWidth.Name = "trackBarCellEdgeWidth";
            toolTip.SetToolTip(trackBarCellEdgeWidth, resources.GetString("trackBarCellEdgeWidth.ToolTip"));
            trackBarCellEdgeWidth.Value = 1;
            trackBarCellEdgeWidth.ValueChanged += unitCell_PropertyChanged;
            // 
            // numericBoxCellTranslationC
            // 
            numericBoxCellTranslationC.BackColor = System.Drawing.SystemColors.Control;
            numericBoxCellTranslationC.DecimalPlaces = 2;
            resources.ApplyResources(numericBoxCellTranslationC, "numericBoxCellTranslationC");
            numericBoxCellTranslationC.Maximum = 10D;
            numericBoxCellTranslationC.Minimum = -10D;
            numericBoxCellTranslationC.Name = "numericBoxCellTranslationC";
            numericBoxCellTranslationC.ShowUpDown = true;
            numericBoxCellTranslationC.ThousandsSeparator = true;
            toolTip.SetToolTip(numericBoxCellTranslationC, resources.GetString("numericBoxCellTranslationC.ToolTip"));
            numericBoxCellTranslationC.UpDown_Increment = 0.1D;
            numericBoxCellTranslationC.ValueChanged += unitCell_PropertyChanged;
            // 
            // numericBoxCellTranslationB
            // 
            numericBoxCellTranslationB.BackColor = System.Drawing.SystemColors.Control;
            numericBoxCellTranslationB.DecimalPlaces = 2;
            resources.ApplyResources(numericBoxCellTranslationB, "numericBoxCellTranslationB");
            numericBoxCellTranslationB.Maximum = 10D;
            numericBoxCellTranslationB.Minimum = -10D;
            numericBoxCellTranslationB.Name = "numericBoxCellTranslationB";
            numericBoxCellTranslationB.ShowUpDown = true;
            numericBoxCellTranslationB.ThousandsSeparator = true;
            toolTip.SetToolTip(numericBoxCellTranslationB, resources.GetString("numericBoxCellTranslationB.ToolTip"));
            numericBoxCellTranslationB.UpDown_Increment = 0.1D;
            numericBoxCellTranslationB.ValueChanged += unitCell_PropertyChanged;
            // 
            // numericBoxCellTranslationA
            // 
            numericBoxCellTranslationA.BackColor = System.Drawing.SystemColors.Control;
            numericBoxCellTranslationA.DecimalPlaces = 2;
            resources.ApplyResources(numericBoxCellTranslationA, "numericBoxCellTranslationA");
            numericBoxCellTranslationA.Maximum = 10D;
            numericBoxCellTranslationA.Minimum = -10D;
            numericBoxCellTranslationA.Name = "numericBoxCellTranslationA";
            numericBoxCellTranslationA.ShowUpDown = true;
            numericBoxCellTranslationA.ThousandsSeparator = true;
            toolTip.SetToolTip(numericBoxCellTranslationA, resources.GetString("numericBoxCellTranslationA.ToolTip"));
            numericBoxCellTranslationA.UpDown_Increment = 0.1D;
            numericBoxCellTranslationA.ValueChanged += unitCell_PropertyChanged;
            // 
            // checkBoxShowSubCell
            // 
            resources.ApplyResources(checkBoxShowSubCell, "checkBoxShowSubCell");
            checkBoxShowSubCell.BackColor = System.Drawing.SystemColors.Control;
            checkBoxShowSubCell.Name = "checkBoxShowSubCell";
            toolTip.SetToolTip(checkBoxShowSubCell, resources.GetString("checkBoxShowSubCell.ToolTip"));
            checkBoxShowSubCell.UseVisualStyleBackColor = false;
            checkBoxShowSubCell.CheckedChanged += unitCell_PropertyChanged;
            // 
            // checkBoxCellShowEdge
            // 
            resources.ApplyResources(checkBoxCellShowEdge, "checkBoxCellShowEdge");
            checkBoxCellShowEdge.Checked = true;
            checkBoxCellShowEdge.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxCellShowEdge.Name = "checkBoxCellShowEdge";
            toolTip.SetToolTip(checkBoxCellShowEdge, resources.GetString("checkBoxCellShowEdge.ToolTip"));
            checkBoxCellShowEdge.UseVisualStyleBackColor = true;
            checkBoxCellShowEdge.CheckedChanged += unitCell_PropertyChanged;
            // 
            // numericBoxSubCellB
            // 
            numericBoxSubCellB.BackColor = System.Drawing.Color.Transparent;
            numericBoxSubCellB.DecimalPlaces = 0;
            resources.ApplyResources(numericBoxSubCellB, "numericBoxSubCellB");
            numericBoxSubCellB.Maximum = 10D;
            numericBoxSubCellB.Minimum = 1D;
            numericBoxSubCellB.Name = "numericBoxSubCellB";
            numericBoxSubCellB.ShowUpDown = true;
            toolTip.SetToolTip(numericBoxSubCellB, resources.GetString("numericBoxSubCellB.ToolTip"));
            numericBoxSubCellB.Value = 1D;
            numericBoxSubCellB.ValueBoxWidth = 20;
            numericBoxSubCellB.ValueChanged += unitCell_PropertyChanged;
            // 
            // label10
            // 
            resources.ApplyResources(label10, "label10");
            label10.Name = "label10";
            toolTip.SetToolTip(label10, resources.GetString("label10.ToolTip"));
            // 
            // checkBoxCellShowPlane
            // 
            resources.ApplyResources(checkBoxCellShowPlane, "checkBoxCellShowPlane");
            checkBoxCellShowPlane.Name = "checkBoxCellShowPlane";
            toolTip.SetToolTip(checkBoxCellShowPlane, resources.GetString("checkBoxCellShowPlane.ToolTip"));
            checkBoxCellShowPlane.UseVisualStyleBackColor = true;
            checkBoxCellShowPlane.CheckedChanged += unitCell_PropertyChanged;
            // 
            // numericBoxSubCellC
            // 
            numericBoxSubCellC.BackColor = System.Drawing.Color.Transparent;
            numericBoxSubCellC.DecimalPlaces = 0;
            resources.ApplyResources(numericBoxSubCellC, "numericBoxSubCellC");
            numericBoxSubCellC.Maximum = 10D;
            numericBoxSubCellC.Minimum = 1D;
            numericBoxSubCellC.Name = "numericBoxSubCellC";
            numericBoxSubCellC.ShowUpDown = true;
            toolTip.SetToolTip(numericBoxSubCellC, resources.GetString("numericBoxSubCellC.ToolTip"));
            numericBoxSubCellC.Value = 1D;
            numericBoxSubCellC.ValueBoxWidth = 20;
            numericBoxSubCellC.ValueChanged += unitCell_PropertyChanged;
            // 
            // numericBoxSubCellA
            // 
            numericBoxSubCellA.BackColor = System.Drawing.Color.Transparent;
            numericBoxSubCellA.DecimalPlaces = 0;
            resources.ApplyResources(numericBoxSubCellA, "numericBoxSubCellA");
            numericBoxSubCellA.Maximum = 10D;
            numericBoxSubCellA.Minimum = 1D;
            numericBoxSubCellA.Name = "numericBoxSubCellA";
            numericBoxSubCellA.ShowUpDown = true;
            toolTip.SetToolTip(numericBoxSubCellA, resources.GetString("numericBoxSubCellA.ToolTip"));
            numericBoxSubCellA.Value = 1D;
            numericBoxSubCellA.ValueBoxWidth = 20;
            numericBoxSubCellA.ValueChanged += unitCell_PropertyChanged;
            // 
            // tabPageLatticePlane
            // 
            tabPageLatticePlane.BackColor = System.Drawing.SystemColors.Control;
            captureExtender.SetCapture(tabPageLatticePlane, true);
            tabPageLatticePlane.Controls.Add(flowLayoutPanelLatticePlaneOpacity);
            resources.ApplyResources(tabPageLatticePlane, "tabPageLatticePlane");
            tabPageLatticePlane.Name = "tabPageLatticePlane";
            // 
            // flowLayoutPanelLatticePlaneOpacity
            // 
            resources.ApplyResources(flowLayoutPanelLatticePlaneOpacity, "flowLayoutPanelLatticePlaneOpacity");
            flowLayoutPanelLatticePlaneOpacity.Controls.Add(numericBoxLatticePlaneOpacity);
            flowLayoutPanelLatticePlaneOpacity.Name = "flowLayoutPanelLatticePlaneOpacity";
            // 
            // numericBoxLatticePlaneOpacity
            // 
            numericBoxLatticePlaneOpacity.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(numericBoxLatticePlaneOpacity, "numericBoxLatticePlaneOpacity");
            numericBoxLatticePlaneOpacity.Maximum = 1D;
            numericBoxLatticePlaneOpacity.Minimum = 0D;
            numericBoxLatticePlaneOpacity.Name = "numericBoxLatticePlaneOpacity";
            numericBoxLatticePlaneOpacity.ShowUpDown = true;
            numericBoxLatticePlaneOpacity.SkipEventDuringInput = false;
            numericBoxLatticePlaneOpacity.ThousandsSeparator = true;
            toolTip.SetToolTip(numericBoxLatticePlaneOpacity, resources.GetString("numericBoxLatticePlaneOpacity.ToolTip"));
            numericBoxLatticePlaneOpacity.UpDown_Increment = 0.1D;
            numericBoxLatticePlaneOpacity.Value = 0.5D;
            numericBoxLatticePlaneOpacity.ValueFontSize = 9F;
            numericBoxLatticePlaneOpacity.ValueChanged += numericBoxLatticePlaneOpacity_ValueChanged;
            // 
            // tabPageCoordinateInformation
            // 
            captureExtender.SetCapture(tabPageCoordinateInformation, true);
            tabPageCoordinateInformation.Controls.Add(atomCoordinateTable1);
            resources.ApplyResources(tabPageCoordinateInformation, "tabPageCoordinateInformation");
            tabPageCoordinateInformation.Name = "tabPageCoordinateInformation";
            // 
            // atomCoordinateTable1
            // 
            resources.ApplyResources(atomCoordinateTable1, "atomCoordinateTable1");
            atomCoordinateTable1.Name = "atomCoordinateTable1";
            // 
            // tabPageInformation
            // 
            captureExtender.SetCapture(tabPageInformation, true);
            tabPageInformation.Controls.Add(splitContainer2);
            tabPageInformation.Controls.Add(flowLayoutPanelGraphicsInfo);
            resources.ApplyResources(tabPageInformation, "tabPageInformation");
            tabPageInformation.Name = "tabPageInformation";
            // 
            // flowLayoutPanelGraphicsInfo
            // 
            resources.ApplyResources(flowLayoutPanelGraphicsInfo, "flowLayoutPanelGraphicsInfo");
            flowLayoutPanelGraphicsInfo.Controls.Add(labelGraphicsCard);
            flowLayoutPanelGraphicsInfo.Controls.Add(labelGraphicsDriver);
            flowLayoutPanelGraphicsInfo.Controls.Add(labelOpenGLversion);
            flowLayoutPanelGraphicsInfo.Name = "flowLayoutPanelGraphicsInfo";
            // 
            // labelGraphicsCard
            // 
            resources.ApplyResources(labelGraphicsCard, "labelGraphicsCard");
            labelGraphicsCard.Name = "labelGraphicsCard";
            // 
            // labelGraphicsDriver
            // 
            resources.ApplyResources(labelGraphicsDriver, "labelGraphicsDriver");
            labelGraphicsDriver.Name = "labelGraphicsDriver";
            // 
            // labelOpenGLversion
            // 
            resources.ApplyResources(labelOpenGLversion, "labelOpenGLversion");
            labelOpenGLversion.Name = "labelOpenGLversion";
            // 
            // tabPageProjection
            // 
            tabPageProjection.BackColor = System.Drawing.SystemColors.Control;
            captureExtender.SetCapture(tabPageProjection, true);
            tabPageProjection.Controls.Add(groupBoxProjectionCenter);
            tabPageProjection.Controls.Add(groupBoxProjection);
            tabPageProjection.Controls.Add(groupBoxTransparency);
            tabPageProjection.Controls.Add(checkBoxDepthFadingOut);
            tabPageProjection.Controls.Add(groupBoxRenderingQuality);
            tabPageProjection.Controls.Add(groupBoxDepthCueing);
            resources.ApplyResources(tabPageProjection, "tabPageProjection");
            tabPageProjection.Name = "tabPageProjection";
            // 
            // groupBoxProjectionCenter
            // 
            resources.ApplyResources(groupBoxProjectionCenter, "groupBoxProjectionCenter");
            groupBoxProjectionCenter.Controls.Add(flowLayoutPanel1);
            groupBoxProjectionCenter.Controls.Add(label9);
            groupBoxProjectionCenter.Name = "groupBoxProjectionCenter";
            groupBoxProjectionCenter.TabStop = false;
            // 
            // flowLayoutPanel1
            // 
            resources.ApplyResources(flowLayoutPanel1, "flowLayoutPanel1");
            flowLayoutPanel1.Controls.Add(radioButtonProjectionCenter1);
            flowLayoutPanel1.Controls.Add(radioButtonProjectionCenter2);
            flowLayoutPanel1.Controls.Add(radioButtonProjectionCenterCustom);
            flowLayoutPanel1.Controls.Add(flowLayoutPanelProjectionCenter);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            // 
            // radioButtonProjectionCenter1
            // 
            resources.ApplyResources(radioButtonProjectionCenter1, "radioButtonProjectionCenter1");
            radioButtonProjectionCenter1.Name = "radioButtonProjectionCenter1";
            toolTip.SetToolTip(radioButtonProjectionCenter1, resources.GetString("radioButtonProjectionCenter1.ToolTip"));
            radioButtonProjectionCenter1.UseVisualStyleBackColor = true;
            radioButtonProjectionCenter1.CheckedChanged += radioButtonScreenCenter1_CheckedChanged;
            // 
            // radioButtonProjectionCenter2
            // 
            resources.ApplyResources(radioButtonProjectionCenter2, "radioButtonProjectionCenter2");
            radioButtonProjectionCenter2.Checked = true;
            radioButtonProjectionCenter2.Name = "radioButtonProjectionCenter2";
            radioButtonProjectionCenter2.TabStop = true;
            toolTip.SetToolTip(radioButtonProjectionCenter2, resources.GetString("radioButtonProjectionCenter2.ToolTip"));
            radioButtonProjectionCenter2.UseVisualStyleBackColor = true;
            radioButtonProjectionCenter2.CheckedChanged += radioButtonScreenCenter1_CheckedChanged;
            // 
            // radioButtonProjectionCenterCustom
            // 
            resources.ApplyResources(radioButtonProjectionCenterCustom, "radioButtonProjectionCenterCustom");
            radioButtonProjectionCenterCustom.Name = "radioButtonProjectionCenterCustom";
            toolTip.SetToolTip(radioButtonProjectionCenterCustom, resources.GetString("radioButtonProjectionCenterCustom.ToolTip"));
            radioButtonProjectionCenterCustom.UseVisualStyleBackColor = true;
            radioButtonProjectionCenterCustom.CheckedChanged += radioButtonScreenCenter1_CheckedChanged;
            // 
            // flowLayoutPanelProjectionCenter
            // 
            resources.ApplyResources(flowLayoutPanelProjectionCenter, "flowLayoutPanelProjectionCenter");
            flowLayoutPanelProjectionCenter.Controls.Add(numericBoxProjectionCenterX);
            flowLayoutPanelProjectionCenter.Controls.Add(numericBoxProjectionCenterY);
            flowLayoutPanelProjectionCenter.Controls.Add(numericBoxProjectionCenterZ);
            flowLayoutPanelProjectionCenter.Name = "flowLayoutPanelProjectionCenter";
            // 
            // numericBoxProjectionCenterX
            // 
            numericBoxProjectionCenterX.BackColor = System.Drawing.SystemColors.Control;
            numericBoxProjectionCenterX.DecimalPlaces = 2;
            resources.ApplyResources(numericBoxProjectionCenterX, "numericBoxProjectionCenterX");
            numericBoxProjectionCenterX.Maximum = 1D;
            numericBoxProjectionCenterX.Minimum = -1D;
            numericBoxProjectionCenterX.Name = "numericBoxProjectionCenterX";
            numericBoxProjectionCenterX.ShowUpDown = true;
            numericBoxProjectionCenterX.ThousandsSeparator = true;
            toolTip.SetToolTip(numericBoxProjectionCenterX, resources.GetString("numericBoxProjectionCenterX.ToolTip"));
            numericBoxProjectionCenterX.UpDown_Increment = 0.05D;
            numericBoxProjectionCenterX.Value = 0.5D;
            numericBoxProjectionCenterX.ValueBoxWidth = 40;
            numericBoxProjectionCenterX.ValueChanged += numericBoxProjectionCenterX_ValueChanged;
            // 
            // numericBoxProjectionCenterY
            // 
            numericBoxProjectionCenterY.BackColor = System.Drawing.SystemColors.Control;
            numericBoxProjectionCenterY.DecimalPlaces = 2;
            resources.ApplyResources(numericBoxProjectionCenterY, "numericBoxProjectionCenterY");
            numericBoxProjectionCenterY.Maximum = 1D;
            numericBoxProjectionCenterY.Minimum = -1D;
            numericBoxProjectionCenterY.Name = "numericBoxProjectionCenterY";
            numericBoxProjectionCenterY.ShowUpDown = true;
            numericBoxProjectionCenterY.ThousandsSeparator = true;
            toolTip.SetToolTip(numericBoxProjectionCenterY, resources.GetString("numericBoxProjectionCenterY.ToolTip"));
            numericBoxProjectionCenterY.UpDown_Increment = 0.05D;
            numericBoxProjectionCenterY.Value = 0.5D;
            numericBoxProjectionCenterY.ValueBoxWidth = 40;
            numericBoxProjectionCenterY.ValueChanged += numericBoxProjectionCenterX_ValueChanged;
            // 
            // numericBoxProjectionCenterZ
            // 
            numericBoxProjectionCenterZ.BackColor = System.Drawing.SystemColors.Control;
            numericBoxProjectionCenterZ.DecimalPlaces = 2;
            resources.ApplyResources(numericBoxProjectionCenterZ, "numericBoxProjectionCenterZ");
            numericBoxProjectionCenterZ.Maximum = 1D;
            numericBoxProjectionCenterZ.Minimum = -1D;
            numericBoxProjectionCenterZ.Name = "numericBoxProjectionCenterZ";
            numericBoxProjectionCenterZ.ShowUpDown = true;
            numericBoxProjectionCenterZ.ThousandsSeparator = true;
            toolTip.SetToolTip(numericBoxProjectionCenterZ, resources.GetString("numericBoxProjectionCenterZ.ToolTip"));
            numericBoxProjectionCenterZ.UpDown_Increment = 0.05D;
            numericBoxProjectionCenterZ.Value = 0.5D;
            numericBoxProjectionCenterZ.ValueBoxWidth = 40;
            numericBoxProjectionCenterZ.ValueChanged += numericBoxProjectionCenterX_ValueChanged;
            // 
            // label9
            // 
            resources.ApplyResources(label9, "label9");
            label9.Name = "label9";
            toolTip.SetToolTip(label9, resources.GetString("label9.ToolTip"));
            // 
            // groupBoxProjection
            // 
            groupBoxProjection.Controls.Add(comboBoxProjectionMode);
            groupBoxProjection.Controls.Add(trackBarPerspective);
            resources.ApplyResources(groupBoxProjection, "groupBoxProjection");
            groupBoxProjection.Name = "groupBoxProjection";
            groupBoxProjection.TabStop = false;
            // 
            // comboBoxProjectionMode
            // 
            comboBoxProjectionMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxProjectionMode.FormattingEnabled = true;
            comboBoxProjectionMode.Items.AddRange(new object[] { resources.GetString("comboBoxProjectionMode.Items"), resources.GetString("comboBoxProjectionMode.Items1") });
            resources.ApplyResources(comboBoxProjectionMode, "comboBoxProjectionMode");
            comboBoxProjectionMode.Name = "comboBoxProjectionMode";
            toolTip.SetToolTip(comboBoxProjectionMode, resources.GetString("comboBoxProjectionMode.ToolTip"));
            comboBoxProjectionMode.SelectedIndexChanged += comboBoxProjectionMode_SelectedIndexChanged;
            // 
            // trackBarPerspective
            // 
            resources.ApplyResources(trackBarPerspective, "trackBarPerspective");
            trackBarPerspective.Maximum = 120;
            trackBarPerspective.Name = "trackBarPerspective";
            trackBarPerspective.SmallChange = 10;
            trackBarPerspective.TickFrequency = 3;
            toolTip.SetToolTip(trackBarPerspective, resources.GetString("trackBarPerspective.ToolTip"));
            trackBarPerspective.Value = 100;
            trackBarPerspective.Scroll += trackBarPerspective_Scroll;
            // 
            // groupBoxTransparency
            // 
            groupBoxTransparency.Controls.Add(comboBoxTransparency);
            resources.ApplyResources(groupBoxTransparency, "groupBoxTransparency");
            groupBoxTransparency.Name = "groupBoxTransparency";
            groupBoxTransparency.TabStop = false;
            // 
            // comboBoxTransparency
            // 
            comboBoxTransparency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxTransparency.DropDownWidth = 500;
            comboBoxTransparency.FormattingEnabled = true;
            comboBoxTransparency.Items.AddRange(new object[] { resources.GetString("comboBoxTransparency.Items"), resources.GetString("comboBoxTransparency.Items1"), resources.GetString("comboBoxTransparency.Items2") });
            resources.ApplyResources(comboBoxTransparency, "comboBoxTransparency");
            comboBoxTransparency.Name = "comboBoxTransparency";
            toolTip.SetToolTip(comboBoxTransparency, resources.GetString("comboBoxTransparency.ToolTip"));
            comboBoxTransparency.SelectedIndexChanged += comboBoxTransparency_SelectedIndexChanged;
            // 
            // checkBoxDepthFadingOut
            // 
            resources.ApplyResources(checkBoxDepthFadingOut, "checkBoxDepthFadingOut");
            checkBoxDepthFadingOut.Checked = true;
            checkBoxDepthFadingOut.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxDepthFadingOut.Name = "checkBoxDepthFadingOut";
            toolTip.SetToolTip(checkBoxDepthFadingOut, resources.GetString("checkBoxDepthFadingOut.ToolTip"));
            checkBoxDepthFadingOut.UseVisualStyleBackColor = true;
            checkBoxDepthFadingOut.CheckedChanged += checkBoxDepthCueing_CheckedChanged;
            // 
            // groupBoxRenderingQuality
            // 
            groupBoxRenderingQuality.Controls.Add(comboBoxRenderingQuality);
            resources.ApplyResources(groupBoxRenderingQuality, "groupBoxRenderingQuality");
            groupBoxRenderingQuality.Name = "groupBoxRenderingQuality";
            groupBoxRenderingQuality.TabStop = false;
            // 
            // comboBoxRenderingQuality
            // 
            comboBoxRenderingQuality.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxRenderingQuality.DropDownWidth = 100;
            comboBoxRenderingQuality.FormattingEnabled = true;
            comboBoxRenderingQuality.Items.AddRange(new object[] { resources.GetString("comboBoxRenderingQuality.Items"), resources.GetString("comboBoxRenderingQuality.Items1"), resources.GetString("comboBoxRenderingQuality.Items2") });
            resources.ApplyResources(comboBoxRenderingQuality, "comboBoxRenderingQuality");
            comboBoxRenderingQuality.Name = "comboBoxRenderingQuality";
            toolTip.SetToolTip(comboBoxRenderingQuality, resources.GetString("comboBoxRenderingQuality.ToolTip"));
            comboBoxRenderingQuality.SelectedIndexChanged += comboBoxRenderingQuality_SelectedIndexChanged;
            // 
            // groupBoxDepthCueing
            // 
            groupBoxDepthCueing.Controls.Add(trackBarAdvancedDepthCueingNear);
            groupBoxDepthCueing.Controls.Add(label6);
            groupBoxDepthCueing.Controls.Add(trackBarAdvancedDepthCueingFar);
            groupBoxDepthCueing.Controls.Add(label5);
            resources.ApplyResources(groupBoxDepthCueing, "groupBoxDepthCueing");
            groupBoxDepthCueing.Name = "groupBoxDepthCueing";
            groupBoxDepthCueing.TabStop = false;
            // 
            // trackBarAdvancedDepthCueingNear
            // 
            resources.ApplyResources(trackBarAdvancedDepthCueingNear, "trackBarAdvancedDepthCueingNear");
            trackBarAdvancedDepthCueingNear.ControlHeight = 25;
            trackBarAdvancedDepthCueingNear.DecimalPlaces = 1;
            trackBarAdvancedDepthCueingNear.Maximum = 30D;
            trackBarAdvancedDepthCueingNear.Minimum = -30D;
            trackBarAdvancedDepthCueingNear.Name = "trackBarAdvancedDepthCueingNear";
            trackBarAdvancedDepthCueingNear.ValueBoxWidth = 72; // 260920Cl 変更: NumericBoxSize = 105 → 数値欄の幅を直接指定 (実測: 外形 105 は維持。105 - 33 （Å + spin）)
            toolTip.SetToolTip(trackBarAdvancedDepthCueingNear, resources.GetString("trackBarAdvancedDepthCueingNear.ToolTip"));
            trackBarAdvancedDepthCueingNear.Value = 5D;
            trackBarAdvancedDepthCueingNear.ValueChanged += trackBarAdvanced2_ValueChanged;
            // 
            // label6
            // 
            resources.ApplyResources(label6, "label6");
            label6.Name = "label6";
            toolTip.SetToolTip(label6, resources.GetString("label6.ToolTip"));
            // 
            // trackBarAdvancedDepthCueingFar
            // 
            resources.ApplyResources(trackBarAdvancedDepthCueingFar, "trackBarAdvancedDepthCueingFar");
            trackBarAdvancedDepthCueingFar.ControlHeight = 25;
            trackBarAdvancedDepthCueingFar.DecimalPlaces = 1;
            trackBarAdvancedDepthCueingFar.Maximum = 30D;
            trackBarAdvancedDepthCueingFar.Minimum = -30D;
            trackBarAdvancedDepthCueingFar.Name = "trackBarAdvancedDepthCueingFar";
            trackBarAdvancedDepthCueingFar.ValueBoxWidth = 72; // 260920Cl 変更: NumericBoxSize = 105 → 数値欄の幅を直接指定 (実測: 外形 105 は維持。105 - 33 （Å + spin）)
            toolTip.SetToolTip(trackBarAdvancedDepthCueingFar, resources.GetString("trackBarAdvancedDepthCueingFar.ToolTip"));
            trackBarAdvancedDepthCueingFar.Value = -15D;
            trackBarAdvancedDepthCueingFar.ValueChanged += trackBarAdvanced2_ValueChanged;
            // 
            // label5
            // 
            resources.ApplyResources(label5, "label5");
            label5.Name = "label5";
            toolTip.SetToolTip(label5, resources.GetString("label5.ToolTip"));
            // 
            // tabPageSymElems
            // 
            tabPageSymElems.BackColor = System.Drawing.SystemColors.Control;
            tabPageSymElems.Controls.Add(groupBoxInversion);
            tabPageSymElems.Controls.Add(groupBoxPlanes);
            tabPageSymElems.Controls.Add(groupBoxAxes);
            tabPageSymElems.Controls.Add(checkBoxShowSymmetryElements);
            resources.ApplyResources(tabPageSymElems, "tabPageSymElems");
            tabPageSymElems.Name = "tabPageSymElems";
            // 
            // groupBoxInversion
            // 
            groupBoxInversion.Controls.Add(checkBoxSymElems_Inversions);
            groupBoxInversion.Controls.Add(numericBoxInversionSymbolSize);
            groupBoxInversion.Controls.Add(colorControlInversion);
            resources.ApplyResources(groupBoxInversion, "groupBoxInversion");
            groupBoxInversion.Name = "groupBoxInversion";
            groupBoxInversion.TabStop = false;
            // 
            // checkBoxSymElems_Inversions
            // 
            resources.ApplyResources(checkBoxSymElems_Inversions, "checkBoxSymElems_Inversions");
            checkBoxSymElems_Inversions.Checked = true;
            checkBoxSymElems_Inversions.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxSymElems_Inversions.Name = "checkBoxSymElems_Inversions";
            toolTip.SetToolTip(checkBoxSymElems_Inversions, resources.GetString("checkBoxSymElems_Inversions.ToolTip"));
            checkBoxSymElems_Inversions.UseVisualStyleBackColor = true;
            checkBoxSymElems_Inversions.CheckedChanged += symmetryElement_PropertyChanged;
            // 
            // numericBoxInversionSymbolSize
            // 
            numericBoxInversionSymbolSize.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(numericBoxInversionSymbolSize, "numericBoxInversionSymbolSize");
            numericBoxInversionSymbolSize.Maximum = 500D;
            numericBoxInversionSymbolSize.Minimum = 20D;
            numericBoxInversionSymbolSize.Name = "numericBoxInversionSymbolSize";
            numericBoxInversionSymbolSize.ShowUpDown = true;
            toolTip.SetToolTip(numericBoxInversionSymbolSize, resources.GetString("numericBoxInversionSymbolSize.ToolTip"));
            numericBoxInversionSymbolSize.UpDown_Increment = 20D;
            numericBoxInversionSymbolSize.Value = 100D;
            numericBoxInversionSymbolSize.ValueBoxWidth = 36;
            numericBoxInversionSymbolSize.ValueChanged += symmetryElement_PropertyChanged;
            // 
            // colorControlInversion
            // 
            resources.ApplyResources(colorControlInversion, "colorControlInversion");
            colorControlInversion.BackColor = System.Drawing.SystemColors.Control;
            colorControlInversion.BoxSize = new System.Drawing.Size(20, 20);
            colorControlInversion.Color = System.Drawing.Color.FromArgb(0, 64, 64);
            colorControlInversion.Name = "colorControlInversion";
            colorControlInversion.ColorChanged += symmetryElement_PropertyChanged;
            // 
            // groupBoxPlanes
            // 
            groupBoxPlanes.Controls.Add(checkBoxSymElems_Glides);
            groupBoxPlanes.Controls.Add(numericBoxPlaneSymbolSize);
            groupBoxPlanes.Controls.Add(numericBoxPlaneLineWidth);
            groupBoxPlanes.Controls.Add(checkBoxSymElems_Mirrors);
            groupBoxPlanes.Controls.Add(colorControlPlane);
            resources.ApplyResources(groupBoxPlanes, "groupBoxPlanes");
            groupBoxPlanes.Name = "groupBoxPlanes";
            groupBoxPlanes.TabStop = false;
            // 
            // checkBoxSymElems_Glides
            // 
            resources.ApplyResources(checkBoxSymElems_Glides, "checkBoxSymElems_Glides");
            checkBoxSymElems_Glides.Checked = true;
            checkBoxSymElems_Glides.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxSymElems_Glides.Name = "checkBoxSymElems_Glides";
            toolTip.SetToolTip(checkBoxSymElems_Glides, resources.GetString("checkBoxSymElems_Glides.ToolTip"));
            checkBoxSymElems_Glides.UseVisualStyleBackColor = true;
            checkBoxSymElems_Glides.CheckedChanged += symmetryElement_PropertyChanged;
            // 
            // numericBoxPlaneSymbolSize
            // 
            numericBoxPlaneSymbolSize.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(numericBoxPlaneSymbolSize, "numericBoxPlaneSymbolSize");
            numericBoxPlaneSymbolSize.Maximum = 500D;
            numericBoxPlaneSymbolSize.Minimum = 20D;
            numericBoxPlaneSymbolSize.Name = "numericBoxPlaneSymbolSize";
            numericBoxPlaneSymbolSize.ShowUpDown = true;
            toolTip.SetToolTip(numericBoxPlaneSymbolSize, resources.GetString("numericBoxPlaneSymbolSize.ToolTip"));
            numericBoxPlaneSymbolSize.UpDown_Increment = 20D;
            numericBoxPlaneSymbolSize.Value = 100D;
            numericBoxPlaneSymbolSize.ValueBoxWidth = 36;
            numericBoxPlaneSymbolSize.ValueChanged += symmetryElement_PropertyChanged;
            // 
            // numericBoxPlaneLineWidth
            // 
            numericBoxPlaneLineWidth.BackColor = System.Drawing.Color.Transparent;
            numericBoxPlaneLineWidth.DecimalPlaces = 1;
            resources.ApplyResources(numericBoxPlaneLineWidth, "numericBoxPlaneLineWidth");
            numericBoxPlaneLineWidth.Maximum = 10D;
            numericBoxPlaneLineWidth.Minimum = 0.5D;
            numericBoxPlaneLineWidth.Name = "numericBoxPlaneLineWidth";
            numericBoxPlaneLineWidth.ShowUpDown = true;
            toolTip.SetToolTip(numericBoxPlaneLineWidth, resources.GetString("numericBoxPlaneLineWidth.ToolTip"));
            numericBoxPlaneLineWidth.UpDown_Increment = 0.5D;
            numericBoxPlaneLineWidth.Value = 2D;
            numericBoxPlaneLineWidth.ValueBoxWidth = 30;
            numericBoxPlaneLineWidth.ValueChanged += symmetryElement_PropertyChanged;
            // 
            // checkBoxSymElems_Mirrors
            // 
            resources.ApplyResources(checkBoxSymElems_Mirrors, "checkBoxSymElems_Mirrors");
            checkBoxSymElems_Mirrors.Checked = true;
            checkBoxSymElems_Mirrors.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxSymElems_Mirrors.Name = "checkBoxSymElems_Mirrors";
            toolTip.SetToolTip(checkBoxSymElems_Mirrors, resources.GetString("checkBoxSymElems_Mirrors.ToolTip"));
            checkBoxSymElems_Mirrors.UseVisualStyleBackColor = true;
            checkBoxSymElems_Mirrors.CheckedChanged += symmetryElement_PropertyChanged;
            // 
            // colorControlPlane
            // 
            resources.ApplyResources(colorControlPlane, "colorControlPlane");
            colorControlPlane.BackColor = System.Drawing.SystemColors.Control;
            colorControlPlane.BoxSize = new System.Drawing.Size(20, 20);
            colorControlPlane.Color = System.Drawing.Color.FromArgb(0, 0, 128);
            colorControlPlane.Name = "colorControlPlane";
            colorControlPlane.ColorChanged += symmetryElement_PropertyChanged;
            // 
            // groupBoxAxes
            // 
            groupBoxAxes.Controls.Add(checkBoxSymElems_Rotation);
            groupBoxAxes.Controls.Add(numericBoxAxisSymbolSize);
            groupBoxAxes.Controls.Add(numericBoxAxisLineWidth);
            groupBoxAxes.Controls.Add(checkBoxSymElems_Rotinversions);
            groupBoxAxes.Controls.Add(checkBoxSymElems_Screws);
            groupBoxAxes.Controls.Add(colorControlAxisColor);
            resources.ApplyResources(groupBoxAxes, "groupBoxAxes");
            groupBoxAxes.Name = "groupBoxAxes";
            groupBoxAxes.TabStop = false;
            // 
            // checkBoxSymElems_Rotation
            // 
            resources.ApplyResources(checkBoxSymElems_Rotation, "checkBoxSymElems_Rotation");
            checkBoxSymElems_Rotation.Checked = true;
            checkBoxSymElems_Rotation.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxSymElems_Rotation.Name = "checkBoxSymElems_Rotation";
            toolTip.SetToolTip(checkBoxSymElems_Rotation, resources.GetString("checkBoxSymElems_Rotation.ToolTip"));
            checkBoxSymElems_Rotation.UseVisualStyleBackColor = true;
            checkBoxSymElems_Rotation.CheckedChanged += symmetryElement_PropertyChanged;
            // 
            // numericBoxAxisSymbolSize
            // 
            numericBoxAxisSymbolSize.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(numericBoxAxisSymbolSize, "numericBoxAxisSymbolSize");
            numericBoxAxisSymbolSize.Maximum = 500D;
            numericBoxAxisSymbolSize.Minimum = 20D;
            numericBoxAxisSymbolSize.Name = "numericBoxAxisSymbolSize";
            numericBoxAxisSymbolSize.ShowUpDown = true;
            toolTip.SetToolTip(numericBoxAxisSymbolSize, resources.GetString("numericBoxAxisSymbolSize.ToolTip"));
            numericBoxAxisSymbolSize.UpDown_Increment = 20D;
            numericBoxAxisSymbolSize.Value = 100D;
            numericBoxAxisSymbolSize.ValueBoxWidth = 36;
            numericBoxAxisSymbolSize.ValueChanged += symmetryElement_PropertyChanged;
            // 
            // numericBoxAxisLineWidth
            // 
            numericBoxAxisLineWidth.BackColor = System.Drawing.Color.Transparent;
            numericBoxAxisLineWidth.DecimalPlaces = 1;
            resources.ApplyResources(numericBoxAxisLineWidth, "numericBoxAxisLineWidth");
            numericBoxAxisLineWidth.Maximum = 10D;
            numericBoxAxisLineWidth.Minimum = 0.5D;
            numericBoxAxisLineWidth.Name = "numericBoxAxisLineWidth";
            numericBoxAxisLineWidth.ShowUpDown = true;
            toolTip.SetToolTip(numericBoxAxisLineWidth, resources.GetString("numericBoxAxisLineWidth.ToolTip"));
            numericBoxAxisLineWidth.UpDown_Increment = 0.5D;
            numericBoxAxisLineWidth.Value = 2D;
            numericBoxAxisLineWidth.ValueBoxWidth = 30;
            numericBoxAxisLineWidth.ValueChanged += symmetryElement_PropertyChanged;
            // 
            // checkBoxSymElems_Rotinversions
            // 
            resources.ApplyResources(checkBoxSymElems_Rotinversions, "checkBoxSymElems_Rotinversions");
            checkBoxSymElems_Rotinversions.Checked = true;
            checkBoxSymElems_Rotinversions.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxSymElems_Rotinversions.Name = "checkBoxSymElems_Rotinversions";
            toolTip.SetToolTip(checkBoxSymElems_Rotinversions, resources.GetString("checkBoxSymElems_Rotinversions.ToolTip"));
            checkBoxSymElems_Rotinversions.UseVisualStyleBackColor = true;
            checkBoxSymElems_Rotinversions.CheckedChanged += symmetryElement_PropertyChanged;
            // 
            // checkBoxSymElems_Screws
            // 
            resources.ApplyResources(checkBoxSymElems_Screws, "checkBoxSymElems_Screws");
            checkBoxSymElems_Screws.Checked = true;
            checkBoxSymElems_Screws.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxSymElems_Screws.Name = "checkBoxSymElems_Screws";
            toolTip.SetToolTip(checkBoxSymElems_Screws, resources.GetString("checkBoxSymElems_Screws.ToolTip"));
            checkBoxSymElems_Screws.UseVisualStyleBackColor = true;
            checkBoxSymElems_Screws.CheckedChanged += symmetryElement_PropertyChanged;
            // 
            // colorControlAxisColor
            // 
            resources.ApplyResources(colorControlAxisColor, "colorControlAxisColor");
            colorControlAxisColor.BackColor = System.Drawing.SystemColors.Control;
            colorControlAxisColor.BoxSize = new System.Drawing.Size(20, 20);
            colorControlAxisColor.Color = System.Drawing.Color.FromArgb(128, 0, 0);
            colorControlAxisColor.Name = "colorControlAxisColor";
            colorControlAxisColor.ColorChanged += symmetryElement_PropertyChanged;
            // 
            // checkBoxShowSymmetryElements
            // 
            resources.ApplyResources(checkBoxShowSymmetryElements, "checkBoxShowSymmetryElements");
            checkBoxShowSymmetryElements.Name = "checkBoxShowSymmetryElements";
            toolTip.SetToolTip(checkBoxShowSymmetryElements, resources.GetString("checkBoxShowSymmetryElements.ToolTip"));
            checkBoxShowSymmetryElements.UseVisualStyleBackColor = true;
            checkBoxShowSymmetryElements.CheckedChanged += checkBoxShowSymmetryElements_CheckedChanged;
            // 
            // tabPageMisc
            // 
            captureExtender.SetCapture(tabPageMisc, true);
            tabPageMisc.Controls.Add(groupBoxLabel);
            tabPageMisc.Controls.Add(groupBoxBondedAtoms);
            tabPageMisc.Controls.Add(groupBoxAccessoryControls);
            resources.ApplyResources(tabPageMisc, "tabPageMisc");
            tabPageMisc.Name = "tabPageMisc";
            // 
            // groupBoxLabel
            // 
            groupBoxLabel.Controls.Add(flowLayoutPanel5);
            groupBoxLabel.Controls.Add(flowLayoutPanel6);
            groupBoxLabel.Controls.Add(flowLayoutPanel7);
            resources.ApplyResources(groupBoxLabel, "groupBoxLabel");
            groupBoxLabel.Name = "groupBoxLabel";
            groupBoxLabel.TabStop = false;
            // 
            // flowLayoutPanel5
            // 
            resources.ApplyResources(flowLayoutPanel5, "flowLayoutPanel5");
            flowLayoutPanel5.Controls.Add(radioButtonUseMaterialColor);
            flowLayoutPanel5.Controls.Add(radioButtonLabelUseFixedColor);
            flowLayoutPanel5.Controls.Add(colorControlLabelColor);
            flowLayoutPanel5.Name = "flowLayoutPanel5";
            // 
            // radioButtonUseMaterialColor
            // 
            resources.ApplyResources(radioButtonUseMaterialColor, "radioButtonUseMaterialColor");
            radioButtonUseMaterialColor.Checked = true;
            radioButtonUseMaterialColor.Name = "radioButtonUseMaterialColor";
            radioButtonUseMaterialColor.TabStop = true;
            toolTip.SetToolTip(radioButtonUseMaterialColor, resources.GetString("radioButtonUseMaterialColor.ToolTip"));
            radioButtonUseMaterialColor.UseVisualStyleBackColor = true;
            radioButtonUseMaterialColor.CheckedChanged += numericBoxLabelSize_ValueChanged;
            // 
            // radioButtonLabelUseFixedColor
            // 
            resources.ApplyResources(radioButtonLabelUseFixedColor, "radioButtonLabelUseFixedColor");
            radioButtonLabelUseFixedColor.Name = "radioButtonLabelUseFixedColor";
            toolTip.SetToolTip(radioButtonLabelUseFixedColor, resources.GetString("radioButtonLabelUseFixedColor.ToolTip"));
            radioButtonLabelUseFixedColor.UseVisualStyleBackColor = true;
            // 
            // colorControlLabelColor
            // 
            resources.ApplyResources(colorControlLabelColor, "colorControlLabelColor");
            colorControlLabelColor.BackColor = System.Drawing.SystemColors.Control;
            colorControlLabelColor.BoxSize = new System.Drawing.Size(20, 20);
            colorControlLabelColor.Color = System.Drawing.Color.FromArgb(0, 0, 0);
            colorControlLabelColor.Name = "colorControlLabelColor";
            toolTip.SetToolTip(colorControlLabelColor, resources.GetString("colorControlLabelColor.ToolTip"));
            colorControlLabelColor.ColorChanged += numericBoxLabelSize_ValueChanged;
            // 
            // flowLayoutPanel6
            // 
            resources.ApplyResources(flowLayoutPanel6, "flowLayoutPanel6");
            flowLayoutPanel6.Controls.Add(numericBoxLabelSize);
            flowLayoutPanel6.Controls.Add(checkBoxLabelWhiteEdge);
            flowLayoutPanel6.Name = "flowLayoutPanel6";
            // 
            // numericBoxLabelSize
            // 
            numericBoxLabelSize.BackColor = System.Drawing.Color.Transparent;
            numericBoxLabelSize.DecimalPlaces = 0;
            resources.ApplyResources(numericBoxLabelSize, "numericBoxLabelSize");
            numericBoxLabelSize.Maximum = 200D;
            numericBoxLabelSize.Minimum = 0D;
            numericBoxLabelSize.Name = "numericBoxLabelSize";
            numericBoxLabelSize.ShowUpDown = true;
            numericBoxLabelSize.SmartIncrement = true;
            numericBoxLabelSize.ThousandsSeparator = true;
            toolTip.SetToolTip(numericBoxLabelSize, resources.GetString("numericBoxLabelSize.ToolTip"));
            numericBoxLabelSize.Value = 12D;
            numericBoxLabelSize.ValueBoxWidth = 30;
            numericBoxLabelSize.ValueFontSize = 9F;
            numericBoxLabelSize.ValueChanged += numericBoxLabelSize_ValueChanged;
            // 
            // checkBoxLabelWhiteEdge
            // 
            resources.ApplyResources(checkBoxLabelWhiteEdge, "checkBoxLabelWhiteEdge");
            checkBoxLabelWhiteEdge.Checked = true;
            checkBoxLabelWhiteEdge.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxLabelWhiteEdge.Name = "checkBoxLabelWhiteEdge";
            toolTip.SetToolTip(checkBoxLabelWhiteEdge, resources.GetString("checkBoxLabelWhiteEdge.ToolTip"));
            checkBoxLabelWhiteEdge.UseVisualStyleBackColor = true;
            checkBoxLabelWhiteEdge.CheckedChanged += numericBoxLabelSize_ValueChanged;
            // 
            // flowLayoutPanel7
            // 
            resources.ApplyResources(flowLayoutPanel7, "flowLayoutPanel7");
            flowLayoutPanel7.Controls.Add(checkBoxShowLabel);
            flowLayoutPanel7.Controls.Add(label7);
            flowLayoutPanel7.Name = "flowLayoutPanel7";
            // 
            // checkBoxShowLabel
            // 
            resources.ApplyResources(checkBoxShowLabel, "checkBoxShowLabel");
            checkBoxShowLabel.Name = "checkBoxShowLabel";
            toolTip.SetToolTip(checkBoxShowLabel, resources.GetString("checkBoxShowLabel.ToolTip"));
            checkBoxShowLabel.UseVisualStyleBackColor = true;
            checkBoxShowLabel.CheckedChanged += checkBoxShowLabel_CheckedChanged;
            // 
            // label7
            // 
            resources.ApplyResources(label7, "label7");
            label7.Name = "label7";
            // 
            // groupBoxBondedAtoms
            // 
            resources.ApplyResources(groupBoxBondedAtoms, "groupBoxBondedAtoms");
            groupBoxBondedAtoms.Controls.Add(checkBoxShowBondedAtoms);
            groupBoxBondedAtoms.Name = "groupBoxBondedAtoms";
            groupBoxBondedAtoms.TabStop = false;
            // 
            // checkBoxShowBondedAtoms
            // 
            resources.ApplyResources(checkBoxShowBondedAtoms, "checkBoxShowBondedAtoms");
            checkBoxShowBondedAtoms.Checked = true;
            checkBoxShowBondedAtoms.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxShowBondedAtoms.Name = "checkBoxShowBondedAtoms";
            toolTip.SetToolTip(checkBoxShowBondedAtoms, resources.GetString("checkBoxShowBondedAtoms.ToolTip"));
            checkBoxShowBondedAtoms.UseVisualStyleBackColor = true;
            checkBoxShowBondedAtoms.CheckedChanged += checkBoxShowBoundPlanes_CheckedChanged;
            // 
            // groupBoxAccessoryControls
            // 
            groupBoxAccessoryControls.Controls.Add(flowLayoutPanel4);
            groupBoxAccessoryControls.Controls.Add(flowLayoutPanel3);
            resources.ApplyResources(groupBoxAccessoryControls, "groupBoxAccessoryControls");
            groupBoxAccessoryControls.Name = "groupBoxAccessoryControls";
            groupBoxAccessoryControls.TabStop = false;
            // 
            // flowLayoutPanel4
            // 
            resources.ApplyResources(flowLayoutPanel4, "flowLayoutPanel4");
            flowLayoutPanel4.Controls.Add(numericBoxLegendSize);
            flowLayoutPanel4.Controls.Add(checkBoxGroupByElement);
            flowLayoutPanel4.Name = "flowLayoutPanel4";
            // 
            // numericBoxLegendSize
            // 
            numericBoxLegendSize.BackColor = System.Drawing.Color.Transparent;
            numericBoxLegendSize.DecimalPlaces = 0;
            resources.ApplyResources(numericBoxLegendSize, "numericBoxLegendSize");
            numericBoxLegendSize.Maximum = 200D;
            numericBoxLegendSize.Minimum = 0D;
            numericBoxLegendSize.Name = "numericBoxLegendSize";
            numericBoxLegendSize.ShowUpDown = true;
            numericBoxLegendSize.SmartIncrement = true;
            numericBoxLegendSize.ThousandsSeparator = true;
            toolTip.SetToolTip(numericBoxLegendSize, resources.GetString("numericBoxLegendSize.ToolTip"));
            numericBoxLegendSize.Value = 50D;
            numericBoxLegendSize.ValueBoxWidth = 32;
            numericBoxLegendSize.ValueChanged += numericBoxLegendSize_ValueChanged;
            // 
            // checkBoxGroupByElement
            // 
            resources.ApplyResources(checkBoxGroupByElement, "checkBoxGroupByElement");
            checkBoxGroupByElement.Name = "checkBoxGroupByElement";
            toolTip.SetToolTip(checkBoxGroupByElement, resources.GetString("checkBoxGroupByElement.ToolTip"));
            checkBoxGroupByElement.UseVisualStyleBackColor = true;
            checkBoxGroupByElement.CheckedChanged += numericBoxLegendSize_ValueChanged;
            // 
            // flowLayoutPanel3
            // 
            resources.ApplyResources(flowLayoutPanel3, "flowLayoutPanel3");
            flowLayoutPanel3.Controls.Add(numericBoxLightSize);
            flowLayoutPanel3.Controls.Add(numericBoxAxesSize);
            flowLayoutPanel3.Name = "flowLayoutPanel3";
            // 
            // numericBoxLightSize
            // 
            numericBoxLightSize.BackColor = System.Drawing.Color.Transparent;
            numericBoxLightSize.DecimalPlaces = 0;
            resources.ApplyResources(numericBoxLightSize, "numericBoxLightSize");
            numericBoxLightSize.Maximum = 200D;
            numericBoxLightSize.Minimum = 0D;
            numericBoxLightSize.Name = "numericBoxLightSize";
            numericBoxLightSize.ShowUpDown = true;
            numericBoxLightSize.SmartIncrement = true;
            numericBoxLightSize.ThousandsSeparator = true;
            toolTip.SetToolTip(numericBoxLightSize, resources.GetString("numericBoxLightSize.ToolTip"));
            numericBoxLightSize.Value = 80D;
            numericBoxLightSize.ValueBoxWidth = 32;
            numericBoxLightSize.ValueChanged += numericBoxLightSize_ValueChanged;
            // 
            // numericBoxAxesSize
            // 
            numericBoxAxesSize.BackColor = System.Drawing.Color.Transparent;
            numericBoxAxesSize.DecimalPlaces = 0;
            resources.ApplyResources(numericBoxAxesSize, "numericBoxAxesSize");
            numericBoxAxesSize.Maximum = 200D;
            numericBoxAxesSize.Minimum = 0D;
            numericBoxAxesSize.Name = "numericBoxAxesSize";
            numericBoxAxesSize.ShowUpDown = true;
            numericBoxAxesSize.SmartIncrement = true;
            numericBoxAxesSize.ThousandsSeparator = true;
            toolTip.SetToolTip(numericBoxAxesSize, resources.GetString("numericBoxAxesSize.ToolTip"));
            numericBoxAxesSize.Value = 80D;
            numericBoxAxesSize.ValueBoxWidth = 32;
            numericBoxAxesSize.ValueChanged += numericBoxAxesSize_ValueChanged;
            // 
            // toolStrip1
            // 
            captureExtender.SetCapture(toolStrip1, true);
            resources.ApplyResources(toolStrip1, "toolStrip1");
            toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { toolStripButtonCrystalAxes, toolStripButtonLightDirection, toolStripButtonLegend, toolStripSeparator3, toolStripButtonLikeVesta, toolStripButtonResetRotation, toolStripButtonAtomObjects, toolStripButtonAtomLabels, toolStripButtonUnitCell, toolStripButtonSymmetryElements });
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Stretch = true;
            // 
            // toolStripButtonCrystalAxes
            // 
            toolStripButtonCrystalAxes.Checked = true;
            toolStripButtonCrystalAxes.CheckOnClick = true;
            toolStripButtonCrystalAxes.CheckState = System.Windows.Forms.CheckState.Checked;
            toolStripButtonCrystalAxes.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            toolStripButtonCrystalAxes.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            resources.ApplyResources(toolStripButtonCrystalAxes, "toolStripButtonCrystalAxes");
            toolStripButtonCrystalAxes.Name = "toolStripButtonCrystalAxes";
            toolStripButtonCrystalAxes.CheckedChanged += toolStripButtonCrystalAxes_CheckedChanged;
            // 
            // toolStripButtonLightDirection
            // 
            toolStripButtonLightDirection.BackColor = System.Drawing.SystemColors.Control;
            toolStripButtonLightDirection.Checked = true;
            toolStripButtonLightDirection.CheckOnClick = true;
            toolStripButtonLightDirection.CheckState = System.Windows.Forms.CheckState.Checked;
            toolStripButtonLightDirection.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            toolStripButtonLightDirection.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            resources.ApplyResources(toolStripButtonLightDirection, "toolStripButtonLightDirection");
            toolStripButtonLightDirection.Name = "toolStripButtonLightDirection";
            toolStripButtonLightDirection.CheckedChanged += toolStripButtonLightingBall_CheckedChanged;
            // 
            // toolStripButtonLegend
            // 
            toolStripButtonLegend.Checked = true;
            toolStripButtonLegend.CheckOnClick = true;
            toolStripButtonLegend.CheckState = System.Windows.Forms.CheckState.Checked;
            toolStripButtonLegend.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            toolStripButtonLegend.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            resources.ApplyResources(toolStripButtonLegend, "toolStripButtonLegend");
            toolStripButtonLegend.Name = "toolStripButtonLegend";
            toolStripButtonLegend.CheckedChanged += toolStripButtonLegend_CheckedChanged;
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            toolStripSeparator3.Name = "toolStripSeparator3";
            resources.ApplyResources(toolStripSeparator3, "toolStripSeparator3");
            // 
            // toolStripButtonLikeVesta
            // 
            toolStripButtonLikeVesta.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            toolStripButtonLikeVesta.BackColor = System.Drawing.Color.SteelBlue;
            toolStripButtonLikeVesta.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            toolStripButtonLikeVesta.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            resources.ApplyResources(toolStripButtonLikeVesta, "toolStripButtonLikeVesta");
            toolStripButtonLikeVesta.Name = "toolStripButtonLikeVesta";
            toolStripButtonLikeVesta.Click += toolStripButtonLikeVesta_Click;
            // 
            // toolStripButtonResetRotation
            // 
            toolStripButtonResetRotation.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            toolStripButtonResetRotation.BackColor = System.Drawing.Color.IndianRed;
            toolStripButtonResetRotation.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            toolStripButtonResetRotation.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            resources.ApplyResources(toolStripButtonResetRotation, "toolStripButtonResetRotation");
            toolStripButtonResetRotation.Margin = new System.Windows.Forms.Padding(0, 1, 3, 2);
            toolStripButtonResetRotation.Name = "toolStripButtonResetRotation";
            toolStripButtonResetRotation.Click += toolStripButtonResetRotation_Click;
            // 
            // toolStripButtonAtomObjects
            // 
            toolStripButtonAtomObjects.Checked = true;
            toolStripButtonAtomObjects.CheckOnClick = true;
            toolStripButtonAtomObjects.CheckState = System.Windows.Forms.CheckState.Checked;
            toolStripButtonAtomObjects.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            toolStripButtonAtomObjects.ForeColor = System.Drawing.Color.Salmon;
            resources.ApplyResources(toolStripButtonAtomObjects, "toolStripButtonAtomObjects");
            toolStripButtonAtomObjects.Name = "toolStripButtonAtomObjects";
            toolStripButtonAtomObjects.CheckedChanged += toolStripButtonAtomObjects_CheckedChanged;
            // 
            // toolStripButtonAtomLabels
            // 
            toolStripButtonAtomLabels.CheckOnClick = true;
            toolStripButtonAtomLabels.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            toolStripButtonAtomLabels.ForeColor = System.Drawing.Color.Salmon;
            resources.ApplyResources(toolStripButtonAtomLabels, "toolStripButtonAtomLabels");
            toolStripButtonAtomLabels.Name = "toolStripButtonAtomLabels";
            toolStripButtonAtomLabels.CheckedChanged += toolStripButtonAtomLabels_CheckedChanged;
            // 
            // toolStripButtonUnitCell
            // 
            toolStripButtonUnitCell.Checked = true;
            toolStripButtonUnitCell.CheckOnClick = true;
            toolStripButtonUnitCell.CheckState = System.Windows.Forms.CheckState.Checked;
            toolStripButtonUnitCell.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            toolStripButtonUnitCell.ForeColor = System.Drawing.Color.Salmon;
            resources.ApplyResources(toolStripButtonUnitCell, "toolStripButtonUnitCell");
            toolStripButtonUnitCell.Name = "toolStripButtonUnitCell";
            toolStripButtonUnitCell.CheckedChanged += toolStripButtonUnitCell_CheckedChanged;
            // 
            // toolStripButtonSymmetryElements
            // 
            toolStripButtonSymmetryElements.CheckOnClick = true;
            toolStripButtonSymmetryElements.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            toolStripButtonSymmetryElements.ForeColor = System.Drawing.Color.Salmon;
            resources.ApplyResources(toolStripButtonSymmetryElements, "toolStripButtonSymmetryElements");
            toolStripButtonSymmetryElements.Name = "toolStripButtonSymmetryElements";
            toolStripButtonSymmetryElements.CheckedChanged += toolStripButtonSymmetryElements_CheckedChanged;
            // 
            // menuStrip1
            // 
            captureExtender.SetCapture(menuStrip1, true);
            resources.ApplyResources(menuStrip1, "menuStrip1");
            menuStrip1.GripMargin = new System.Windows.Forms.Padding(2);
            menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { saveImageToolStripMenuItem, toolToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Name = "menuStrip1";
            menuStrip1.ShowItemToolTips = true;
            // 
            // saveImageToolStripMenuItem
            // 
            captureExtender.SetCapture(saveImageToolStripMenuItem, true);
            saveImageToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { saveImageToolStripMenuItem1, copyToClipboardToolStripMenuItem, saveMovieToolStripMenuItem, exportModelToolStripMenuItem }); // 260803Cl 変更: 3Dモデルエクスポートを追加. 旧: { saveImageToolStripMenuItem1, copyToClipboardToolStripMenuItem, saveMovieToolStripMenuItem }
            resources.ApplyResources(saveImageToolStripMenuItem, "saveImageToolStripMenuItem");
            saveImageToolStripMenuItem.Name = "saveImageToolStripMenuItem";
            // 
            // saveImageToolStripMenuItem1
            // 
            saveImageToolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { saveMainToolStripMenuItem, saveLegendToolStripMenuItem, saveAxesToolStripMenuItem, saveLightToolStripMenuItem });
            saveImageToolStripMenuItem1.Name = "saveImageToolStripMenuItem1";
            resources.ApplyResources(saveImageToolStripMenuItem1, "saveImageToolStripMenuItem1");
            // 
            // saveMainToolStripMenuItem
            // 
            saveMainToolStripMenuItem.Name = "saveMainToolStripMenuItem";
            resources.ApplyResources(saveMainToolStripMenuItem, "saveMainToolStripMenuItem");
            saveMainToolStripMenuItem.Click += saveImageToolStripMenuItem_Click;
            // 
            // saveLegendToolStripMenuItem
            // 
            resources.ApplyResources(saveLegendToolStripMenuItem, "saveLegendToolStripMenuItem");
            saveLegendToolStripMenuItem.Name = "saveLegendToolStripMenuItem";
            saveLegendToolStripMenuItem.Click += saveImageToolStripMenuItem_Click; // 261105Cl 追加: 凡例の保存 (処理がつながっていなかった)
            //
            // saveAxesToolStripMenuItem
            // 
            saveAxesToolStripMenuItem.Name = "saveAxesToolStripMenuItem";
            resources.ApplyResources(saveAxesToolStripMenuItem, "saveAxesToolStripMenuItem");
            saveAxesToolStripMenuItem.Click += saveImageToolStripMenuItem_Click;
            // 
            // saveLightToolStripMenuItem
            // 
            saveLightToolStripMenuItem.Name = "saveLightToolStripMenuItem";
            resources.ApplyResources(saveLightToolStripMenuItem, "saveLightToolStripMenuItem");
            saveLightToolStripMenuItem.Click += saveImageToolStripMenuItem_Click;
            // 
            // copyToClipboardToolStripMenuItem
            // 
            copyToClipboardToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { copyMainToolStripMenuItem, copyLegendToolStripMenuItem1, copyAxesToolStripMenuItem, copyLightToolStripMenuItem });
            copyToClipboardToolStripMenuItem.Name = "copyToClipboardToolStripMenuItem";
            resources.ApplyResources(copyToClipboardToolStripMenuItem, "copyToClipboardToolStripMenuItem");
            // 
            // copyMainToolStripMenuItem
            // 
            copyMainToolStripMenuItem.Name = "copyMainToolStripMenuItem";
            resources.ApplyResources(copyMainToolStripMenuItem, "copyMainToolStripMenuItem");
            copyMainToolStripMenuItem.Click += saveImageToolStripMenuItem_Click;
            // 
            // copyLegendToolStripMenuItem1
            // 
            resources.ApplyResources(copyLegendToolStripMenuItem1, "copyLegendToolStripMenuItem1");
            copyLegendToolStripMenuItem1.Name = "copyLegendToolStripMenuItem1";
            copyLegendToolStripMenuItem1.Click += saveImageToolStripMenuItem_Click; // 261105Cl 追加: 凡例のコピー (処理がつながっていなかった)
            //
            // copyAxesToolStripMenuItem
            // 
            copyAxesToolStripMenuItem.Name = "copyAxesToolStripMenuItem";
            resources.ApplyResources(copyAxesToolStripMenuItem, "copyAxesToolStripMenuItem");
            copyAxesToolStripMenuItem.Click += saveImageToolStripMenuItem_Click;
            // 
            // copyLightToolStripMenuItem
            // 
            copyLightToolStripMenuItem.Name = "copyLightToolStripMenuItem";
            resources.ApplyResources(copyLightToolStripMenuItem, "copyLightToolStripMenuItem");
            copyLightToolStripMenuItem.Click += saveImageToolStripMenuItem_Click;
            // 
            // saveMovieToolStripMenuItem
            // 
            saveMovieToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { SaveMovieMainImageToolStripMenuItem, SaveMovieCrystalAxesToolStripMenuItem });
            saveMovieToolStripMenuItem.Name = "saveMovieToolStripMenuItem";
            resources.ApplyResources(saveMovieToolStripMenuItem, "saveMovieToolStripMenuItem");
            // 
            // SaveMovieMainImageToolStripMenuItem
            // 
            SaveMovieMainImageToolStripMenuItem.Name = "SaveMovieMainImageToolStripMenuItem";
            resources.ApplyResources(SaveMovieMainImageToolStripMenuItem, "SaveMovieMainImageToolStripMenuItem");
            SaveMovieMainImageToolStripMenuItem.Click += SaveMovieMainImageToolStripMenuItem_Click;
            // 
            // SaveMovieCrystalAxesToolStripMenuItem
            // 
            SaveMovieCrystalAxesToolStripMenuItem.Name = "SaveMovieCrystalAxesToolStripMenuItem";
            resources.ApplyResources(SaveMovieCrystalAxesToolStripMenuItem, "SaveMovieCrystalAxesToolStripMenuItem");
            SaveMovieCrystalAxesToolStripMenuItem.Click += SaveMovieMainImageToolStripMenuItem_Click;
            //
            // exportModelToolStripMenuItem (260803Cl 追加)
            //
            exportModelToolStripMenuItem.Name = "exportModelToolStripMenuItem";
            resources.ApplyResources(exportModelToolStripMenuItem, "exportModelToolStripMenuItem");
            exportModelToolStripMenuItem.Click += exportModelToolStripMenuItem_Click;
            //
            // toolToolStripMenuItem
            //
            captureExtender.SetCapture(toolToolStripMenuItem, true);
            toolToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { iLikeVESTAToolStripMenuItem });
            toolToolStripMenuItem.Name = "toolToolStripMenuItem";
            resources.ApplyResources(toolToolStripMenuItem, "toolToolStripMenuItem");
            // 
            // iLikeVESTAToolStripMenuItem
            // 
            iLikeVESTAToolStripMenuItem.Name = "iLikeVESTAToolStripMenuItem";
            resources.ApplyResources(iLikeVESTAToolStripMenuItem, "iLikeVESTAToolStripMenuItem");
            iLikeVESTAToolStripMenuItem.Click += toolStripButtonLikeVesta_Click;
            // 
            // shortcutHint02ToolStripMenuItem
            // 
            resources.ApplyResources(shortcutHint02ToolStripMenuItem, "shortcutHint02ToolStripMenuItem");
            shortcutHint02ToolStripMenuItem.Name = "shortcutHint02ToolStripMenuItem";
            // 
            // shortcutHint03ToolStripMenuItem
            // 
            resources.ApplyResources(shortcutHint03ToolStripMenuItem, "shortcutHint03ToolStripMenuItem");
            shortcutHint03ToolStripMenuItem.Name = "shortcutHint03ToolStripMenuItem";
            // 
            // shortcutHint04ToolStripMenuItem
            // 
            resources.ApplyResources(shortcutHint04ToolStripMenuItem, "shortcutHint04ToolStripMenuItem");
            shortcutHint04ToolStripMenuItem.Name = "shortcutHint04ToolStripMenuItem";
            // 
            // shortcutHint05ToolStripMenuItem
            // 
            resources.ApplyResources(shortcutHint05ToolStripMenuItem, "shortcutHint05ToolStripMenuItem");
            shortcutHint05ToolStripMenuItem.Name = "shortcutHint05ToolStripMenuItem";
            // 
            // shortcutHint08ToolStripMenuItem
            // 
            resources.ApplyResources(shortcutHint08ToolStripMenuItem, "shortcutHint08ToolStripMenuItem");
            shortcutHint08ToolStripMenuItem.Name = "shortcutHint08ToolStripMenuItem";
            // 
            // shortcutHint09ToolStripMenuItem
            // 
            resources.ApplyResources(shortcutHint09ToolStripMenuItem, "shortcutHint09ToolStripMenuItem");
            shortcutHint09ToolStripMenuItem.Name = "shortcutHint09ToolStripMenuItem";
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { cTRLSHIFTcMainImageToClipboardCTRLRightDoubleClickChangePerspectiveOrthogonalAlternatelyToolStripMenuItem, shortcutHint02ToolStripMenuItem, shortcutHint03ToolStripMenuItem, shortcutHint04ToolStripMenuItem, shortcutHint05ToolStripMenuItem, toolStripMenuItem2, cTRLRightDoubleClickChangePerspectiveOrthogonalAlternatelyToolStripMenuItem, shortcutHint08ToolStripMenuItem, shortcutHint09ToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            resources.ApplyResources(helpToolStripMenuItem, "helpToolStripMenuItem");
            captureExtender.SetCapture(helpToolStripMenuItem, true);
            // 
            // cTRLSHIFTcMainImageToClipboardCTRLRightDoubleClickChangePerspectiveOrthogonalAlternatelyToolStripMenuItem
            // 
            resources.ApplyResources(cTRLSHIFTcMainImageToClipboardCTRLRightDoubleClickChangePerspectiveOrthogonalAlternatelyToolStripMenuItem, "cTRLSHIFTcMainImageToClipboardCTRLRightDoubleClickChangePerspectiveOrthogonalAlternatelyToolStripMenuItem");
            cTRLSHIFTcMainImageToClipboardCTRLRightDoubleClickChangePerspectiveOrthogonalAlternatelyToolStripMenuItem.Name = "cTRLSHIFTcMainImageToClipboardCTRLRightDoubleClickChangePerspectiveOrthogonalAlternatelyToolStripMenuItem";
            // 
            // cTRLRightDoubleClickChangePerspectiveOrthogonalAlternatelyToolStripMenuItem
            // 
            resources.ApplyResources(cTRLRightDoubleClickChangePerspectiveOrthogonalAlternatelyToolStripMenuItem, "cTRLRightDoubleClickChangePerspectiveOrthogonalAlternatelyToolStripMenuItem");
            cTRLRightDoubleClickChangePerspectiveOrthogonalAlternatelyToolStripMenuItem.Name = "cTRLRightDoubleClickChangePerspectiveOrthogonalAlternatelyToolStripMenuItem";
            // 
            // toolStripMenuItem2
            // 
            resources.ApplyResources(toolStripMenuItem2, "toolStripMenuItem2");
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            // 
            // toolTip
            // 
            toolTip.AutoPopDelay = 10000;
            toolTip.InitialDelay = 500;
            toolTip.IsBalloon = true;
            toolTip.ReshowDelay = 100;
            // 
            // sizeControl1
            // 
            resources.ApplyResources(sizeControl1, "sizeControl1");
            sizeControl1.Maximum = 4000;
            sizeControl1.Name = "sizeControl1";
            toolTip.SetToolTip(sizeControl1, resources.GetString("sizeControl1.ToolTip"));
            sizeControl1.ValueChanged += sizeControl1_ValueChanged;
            // 
            // numericBoxProjWidth
            // 
            numericBoxProjWidth.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(numericBoxProjWidth, "numericBoxProjWidth");
            numericBoxProjWidth.Minimum = 0.01D;
            numericBoxProjWidth.Name = "numericBoxProjWidth";
            numericBoxProjWidth.ShowUpDown = true;
            numericBoxProjWidth.SmartIncrement = true;
            toolTip.SetToolTip(numericBoxProjWidth, resources.GetString("numericBoxProjWidth.ToolTip"));
            numericBoxProjWidth.Value = 3D;
            numericBoxProjWidth.ValueBoxWidth = 50;
            numericBoxProjWidth.ValueChanged += numericBoxProjWidth_ValueChanged;
            // 
            // printPreviewDialog1
            // 
            resources.ApplyResources(printPreviewDialog1, "printPreviewDialog1");
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.Name = "printPreviewDialog1";
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // panelTop
            // 
            resources.ApplyResources(panelTop, "panelTop");
            panelTop.Controls.Add(numericBoxProjWidth);
            panelTop.Controls.Add(menuStrip1);
            panelTop.Controls.Add(sizeControl1);
            panelTop.Name = "panelTop";
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { toolStripStatusLabelInitialization, toolStripStatusLabelRendering });
            resources.ApplyResources(statusStrip1, "statusStrip1");
            statusStrip1.Name = "statusStrip1";
            // 
            // toolStripStatusLabelInitialization
            // 
            toolStripStatusLabelInitialization.Name = "toolStripStatusLabelInitialization";
            resources.ApplyResources(toolStripStatusLabelInitialization, "toolStripStatusLabelInitialization");
            // 
            // toolStripStatusLabelRendering
            // 
            toolStripStatusLabelRendering.Name = "toolStripStatusLabelRendering";
            resources.ApplyResources(toolStripStatusLabelRendering, "toolStripStatusLabelRendering");
            // 
            // printDialog1
            // 
            printDialog1.Document = printDocument1;
            printDialog1.UseEXDialog = true;
            // 
            // pageSetupDialog1
            // 
            pageSetupDialog1.Document = printDocument1;
            // 
            // FormStructureViewer
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            captureExtender.SetCapture(this, true);
            Controls.Add(splitContainer1);
            Controls.Add(toolStrip1);
            Controls.Add(statusStrip1);
            Controls.Add(panelTop);
            KeyPreview = true;
            MainMenuStrip = menuStrip1;
            Name = "FormStructureViewer";
            FormClosing += FormStructureViewer_FormClosing;
            Load += FormStructureViewer_Load;
            ResizeBegin += FormStructureViewer_ResizeBegin;
            ResizeEnd += FormStructureViewer_ResizeEnd;
            VisibleChanged += FormStructureViewer_VisibleChanged;
            KeyDown += FormStructureViewer_KeyDown;
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel1.PerformLayout();
            splitContainer2.Panel2.ResumeLayout(false);
            splitContainer2.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            tabControl.ResumeLayout(false);
            tabPageBounds.ResumeLayout(false);
            tabPageBounds.PerformLayout();
            tabControlBoundOption.ResumeLayout(false);
            tabPageBoundUnitcell.ResumeLayout(false);
            tabPageBoundUnitcell.PerformLayout();
            flowLayoutPanelLatticePlaneOptions.ResumeLayout(false);
            flowLayoutPanelLatticePlaneOptions.PerformLayout();
            flowLayoutPanelBoundType.ResumeLayout(false);
            flowLayoutPanelBoundType.PerformLayout();
            tabPageAtom.ResumeLayout(false);
            tabPageAtom.PerformLayout();
            tabPageUnitCell.ResumeLayout(false);
            tabPageUnitCell.PerformLayout();
            groupBoxShowUnitCell.ResumeLayout(false);
            groupBoxShowUnitCell.PerformLayout();
            flowLayoutPanelCellPlaneColors.ResumeLayout(false);
            flowLayoutPanelCellPlaneColors.PerformLayout();
            flowLayoutPanelCellEdgeColors.ResumeLayout(false);
            flowLayoutPanelCellEdgeColors.PerformLayout();
            flowLayoutPanel2.ResumeLayout(false);
            flowLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarCellEdgeWidth).EndInit();
            tabPageLatticePlane.ResumeLayout(false);
            tabPageLatticePlane.PerformLayout();
            flowLayoutPanelLatticePlaneOpacity.ResumeLayout(false);
            tabPageCoordinateInformation.ResumeLayout(false);
            tabPageInformation.ResumeLayout(false);
            tabPageInformation.PerformLayout();
            flowLayoutPanelGraphicsInfo.ResumeLayout(false);
            flowLayoutPanelGraphicsInfo.PerformLayout();
            tabPageProjection.ResumeLayout(false);
            tabPageProjection.PerformLayout();
            groupBoxProjectionCenter.ResumeLayout(false);
            groupBoxProjectionCenter.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            flowLayoutPanelProjectionCenter.ResumeLayout(false);
            flowLayoutPanelProjectionCenter.PerformLayout();
            groupBoxProjection.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)trackBarPerspective).EndInit();
            groupBoxTransparency.ResumeLayout(false);
            groupBoxRenderingQuality.ResumeLayout(false);
            groupBoxDepthCueing.ResumeLayout(false);
            groupBoxDepthCueing.PerformLayout();
            tabPageSymElems.ResumeLayout(false);
            tabPageSymElems.PerformLayout();
            groupBoxInversion.ResumeLayout(false);
            groupBoxInversion.PerformLayout();
            groupBoxPlanes.ResumeLayout(false);
            groupBoxPlanes.PerformLayout();
            groupBoxAxes.ResumeLayout(false);
            groupBoxAxes.PerformLayout();
            tabPageMisc.ResumeLayout(false);
            tabPageMisc.PerformLayout();
            groupBoxLabel.ResumeLayout(false);
            groupBoxLabel.PerformLayout();
            flowLayoutPanel5.ResumeLayout(false);
            flowLayoutPanel5.PerformLayout();
            flowLayoutPanel6.ResumeLayout(false);
            flowLayoutPanel6.PerformLayout();
            flowLayoutPanel7.ResumeLayout(false);
            flowLayoutPanel7.PerformLayout();
            groupBoxBondedAtoms.ResumeLayout(false);
            groupBoxBondedAtoms.PerformLayout();
            groupBoxAccessoryControls.ResumeLayout(false);
            groupBoxAccessoryControls.PerformLayout();
            flowLayoutPanel4.ResumeLayout(false);
            flowLayoutPanel4.PerformLayout();
            flowLayoutPanel3.ResumeLayout(false);
            flowLayoutPanel3.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem saveImageToolStripMenuItem;
        public System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.ToolStripMenuItem saveImageToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem copyToClipboardToolStripMenuItem;
        private System.Windows.Forms.PrintDialog printDialog1;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.PageSetupDialog pageSetupDialog1;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripMenuItem saveMainToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveLegendToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveAxesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveLightToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem copyMainToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem copyLegendToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem copyAxesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem copyLightToolStripMenuItem;
        private System.Windows.Forms.ToolStripButton toolStripButtonCrystalAxes;
        private System.Windows.Forms.ToolStripButton toolStripButtonLightDirection;
        private System.Windows.Forms.ToolStripButton toolStripButtonLegend;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem shortcutHint02ToolStripMenuItem; // 261124Cl 追加
        private System.Windows.Forms.ToolStripMenuItem shortcutHint03ToolStripMenuItem; // 261124Cl 追加
        private System.Windows.Forms.ToolStripMenuItem shortcutHint04ToolStripMenuItem; // 261124Cl 追加
        private System.Windows.Forms.ToolStripMenuItem shortcutHint05ToolStripMenuItem; // 261124Cl 追加
        private System.Windows.Forms.ToolStripMenuItem shortcutHint08ToolStripMenuItem; // 261124Cl 追加
        private System.Windows.Forms.ToolStripMenuItem shortcutHint09ToolStripMenuItem; // 261124Cl 追加
        private System.Windows.Forms.ToolStripMenuItem cTRLSHIFTcMainImageToClipboardCTRLRightDoubleClickChangePerspectiveOrthogonalAlternatelyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cTRLRightDoubleClickChangePerspectiveOrthogonalAlternatelyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem toolToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem iLikeVESTAToolStripMenuItem;
        private System.Windows.Forms.ToolStripButton toolStripButtonResetRotation;
        private System.Windows.Forms.ToolStripButton toolStripButtonLikeVesta;
        private System.Windows.Forms.ToolStripMenuItem saveMovieToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportModelToolStripMenuItem; // 260803Cl 追加
        private System.Windows.Forms.ToolStripMenuItem SaveMovieMainImageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem SaveMovieCrystalAxesToolStripMenuItem;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabPageBounds;
        private System.Windows.Forms.TabControl tabControlBoundOption;
        private System.Windows.Forms.TabPage tabPageBoundUnitcell;
        private System.Windows.Forms.Button buttonSetRange2;
        private System.Windows.Forms.Button buttonSetRange4;
        private System.Windows.Forms.Button buttonSetRange3;
        private System.Windows.Forms.Button buttonSetCenter1;
        private System.Windows.Forms.Button buttonCenter2;
        private System.Windows.Forms.Button buttonSetCenter3;
        private System.Windows.Forms.Button buttonSetRange0;
        private System.Windows.Forms.Button buttonSetRange1;
        private NumericBox numericBoxCRange;
        private NumericBox numericBoxBRange;
        private NumericBox numericBoxARange;
        private NumericBox numericBoxCCenter;
        private NumericBox numericBoxBCenter;
        private NumericBox numericBoxACenter;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tabPageBoundPlane;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelLatticePlaneOptions;
        private System.Windows.Forms.CheckBox checkBoxShowBoundPlanes;
        private NumericBox numericBoxBoundPlanesOpacity;
        private System.Windows.Forms.CheckBox checkBoxClipObjects;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelBoundType;
        private System.Windows.Forms.RadioButton radioButtonBoundUnitCell;
        private System.Windows.Forms.RadioButton radioButtonBoundPlane;
        private System.Windows.Forms.TabPage tabPageAtom;
        private System.Windows.Forms.Label labelMessage;
        private System.Windows.Forms.TabPage tabPageBond;
        private System.Windows.Forms.TabPage tabPageUnitCell;
        private System.Windows.Forms.CheckBox checkBoxUnitCell;
        private System.Windows.Forms.GroupBox groupBoxShowUnitCell;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelCellPlaneColors;
        private System.Windows.Forms.RadioButton radioButtonCellPlaneColorAll;
        private ColorControl colorControlCellPlane;
        private System.Windows.Forms.RadioButton radioButtonCellPlaneColorEach;
        private ColorControl colorControlCellPlaneA;
        private ColorControl colorControlCellPlaneB;
        private ColorControl colorControlCellPlaneC;
        private NumericBox numericBoxCellPlaneAlpha;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelCellEdgeColors;
        private System.Windows.Forms.RadioButton radioButtonCellEdgeColorAll;
        private ColorControl colorControlCellEdge;
        private System.Windows.Forms.RadioButton radioButtonCellEdgeColorEach;
        private ColorControl colorControlCellEdgeA;
        private ColorControl colorControlCellEdgeB;
        private ColorControl colorControlCellEdgeC;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TrackBar trackBarCellEdgeWidth;
        private NumericBox numericBoxCellTranslationC;
        private NumericBox numericBoxCellTranslationB;
        private NumericBox numericBoxCellTranslationA;
        private System.Windows.Forms.CheckBox checkBoxShowSubCell;
        private System.Windows.Forms.CheckBox checkBoxCellShowEdge;
        private Crystallography.Controls.NumericBox numericBoxSubCellB;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.CheckBox checkBoxCellShowPlane;
        private Crystallography.Controls.NumericBox numericBoxSubCellC;
        private Crystallography.Controls.NumericBox numericBoxSubCellA;
        private System.Windows.Forms.TabPage tabPageLatticePlane;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelLatticePlaneOpacity;
        private NumericBox numericBoxLatticePlaneOpacity;
        private System.Windows.Forms.TabPage tabPageCoordinateInformation;
        private AtomCoordinateTable atomCoordinateTable1;
        private System.Windows.Forms.TabPage tabPageInformation;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox textBoxCalcInformation;
        private System.Windows.Forms.Panel panelTop;
        // 260521Cl: numericBoxClientWidth/Height は sizeControl1 へ置換したため削除
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelGraphicsInfo;
        private System.Windows.Forms.Label labelGraphicsCard;
        private System.Windows.Forms.Label labelGraphicsDriver;
        private System.Windows.Forms.Label labelOpenGLversion;
        private System.Windows.Forms.TabPage tabPageProjection;
        private System.Windows.Forms.GroupBox groupBoxProjectionCenter;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelProjectionCenter;
        private NumericBox numericBoxProjectionCenterX;
        private NumericBox numericBoxProjectionCenterY;
        private NumericBox numericBoxProjectionCenterZ;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.RadioButton radioButtonProjectionCenterCustom;
        private System.Windows.Forms.RadioButton radioButtonProjectionCenter1;
        private System.Windows.Forms.RadioButton radioButtonProjectionCenter2;
        private System.Windows.Forms.GroupBox groupBoxProjection;
        private System.Windows.Forms.ComboBox comboBoxProjectionMode;
        private System.Windows.Forms.TrackBar trackBarPerspective;
        private System.Windows.Forms.GroupBox groupBoxTransparency;
        private System.Windows.Forms.ComboBox comboBoxTransparency;
        private System.Windows.Forms.CheckBox checkBoxDepthFadingOut;
        private System.Windows.Forms.GroupBox groupBoxRenderingQuality;
        private System.Windows.Forms.ComboBox comboBoxRenderingQuality;
        private System.Windows.Forms.GroupBox groupBoxDepthCueing;
        private TrackBarAdvanced trackBarAdvancedDepthCueingNear;
        private System.Windows.Forms.Label label6;
        private TrackBarAdvanced trackBarAdvancedDepthCueingFar;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TabPage tabPageMisc;
        private System.Windows.Forms.GroupBox groupBoxBondedAtoms;
        private System.Windows.Forms.CheckBox checkBoxShowBondedAtoms;
        private System.Windows.Forms.GroupBox groupBoxLabel;
        private ColorControl colorControlLabelColor;
        private System.Windows.Forms.CheckBox checkBoxShowLabel;
        private System.Windows.Forms.RadioButton radioButtonUseMaterialColor;
        private System.Windows.Forms.RadioButton radioButtonLabelUseFixedColor;
        private NumericBox numericBoxLabelSize;
        private System.Windows.Forms.CheckBox checkBoxLabelWhiteEdge;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox groupBoxAccessoryControls;
        private NumericBox numericBoxLegendSize;
        private NumericBox numericBoxAxesSize;
        private NumericBox numericBoxLightSize;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelLegend;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TextBox textBoxAtomInformation;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelInitialization;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelRendering;
        private System.Windows.Forms.ToolStripButton toolStripButtonUnitCell;
        private System.Windows.Forms.ToolStripButton toolStripButtonSymmetryElements;
        private System.Windows.Forms.ToolStripButton toolStripButtonAtomLabels;
        private System.Windows.Forms.ToolStripButton toolStripButtonAtomObjects;
        private System.Windows.Forms.TabPage tabPageSymElems;
        private System.Windows.Forms.CheckBox checkBoxSymElems_Mirrors;
        private System.Windows.Forms.CheckBox checkBoxSymElems_Glides;
        private System.Windows.Forms.CheckBox checkBoxSymElems_Rotation;
        private System.Windows.Forms.CheckBox checkBoxSymElems_Rotinversions;
        private System.Windows.Forms.CheckBox checkBoxSymElems_Screws;
        private System.Windows.Forms.CheckBox checkBoxShowSymmetryElements;
        private System.Windows.Forms.CheckBox checkBoxSymElems_Inversions;
        private System.Windows.Forms.GroupBox groupBoxAxes;
        private NumericBox numericBoxAxisSymbolSize;
        private NumericBox numericBoxAxisLineWidth;
        private ColorControl colorControlAxisColor;
        private System.Windows.Forms.GroupBox groupBoxInversion;
        private NumericBox numericBoxInversionSymbolSize;
        private ColorControl colorControlInversion;
        private System.Windows.Forms.GroupBox groupBoxPlanes;
        private NumericBox numericBoxPlaneSymbolSize;
        private NumericBox numericBoxPlaneLineWidth;
        private ColorControl colorControlPlane;
        private SizeControl sizeControl1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private NumericBox numericBoxProjWidth; // (260629Ch)
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel5;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel6;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel7;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel4;
        private System.Windows.Forms.CheckBox checkBoxGroupByElement;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel3;
    }
}
