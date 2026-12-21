using System;

namespace ReciPro
{
    partial class FormImageSimulator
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
                scaleImage.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        // (260323Ch) renamed numeric container controls:
        // groupBox1 -> groupBoxSimulation
        // groupBox2 -> groupBoxDisplay
        // groupBox3 -> groupBoxAdjust
        // groupBox4 -> groupBoxTEMConditions
        // groupBox6 -> groupBoxImageMode
        // groupBox7 -> groupBoxDiffractedWaves
        // groupBox8 -> groupBoxImageProperty
        // panel1 -> panelImageStatus
        // panel2 -> panelDisplaySettings
        // flowLayoutPanel6 -> flowLayoutPanelIntensityRange
        // panel3 -> panelModeOptions
        // panel5 -> panelSerialSettings
        // flowLayoutPanel4 -> flowLayoutPanelSimulationMode
        // flowLayoutPanel11 -> flowLayoutPanelPotentialMode
        // panel6 -> panelImageProperties
        // flowLayoutPanel15 -> flowLayoutPanelOuterRadius
        // flowLayoutPanel9 -> flowLayoutPanelInnerRadius
        // flowLayoutPanel2 -> flowLayoutPanelConvergenceRadius
        // flowLayoutPanel1 -> flowLayoutPanelSpotCount
        // flowLayoutPanel5 -> flowLayoutPanelObjectiveAperture
        // flowLayoutPanel3 -> flowLayoutPanelScherzer
        // flowLayoutPanel14 -> flowLayoutPanelModeSelection
        // flowLayoutPanel16 -> flowLayoutPanelImageType
        // panel4 -> panelSimulationActions
        // 261210Cl 追加 (査読 12-10、FormEBSD の GitHub issue #68 と同じ対処): toolStripStatusLabel1.Spring = true + AutoToolTip = true
        //   (+ resx 側で AutoSize=False / TextAlign=MiddleLeft、Size の幅は小さく)。StatusStrip は、欄の本来の幅 (= 文の長さ) が入らないと欄を丸ごと隠す。
        //   STEM の完了の文に基底の句を足すと、既定の窓幅 (984 px) で約 780〜920 px になり、欄が完了の文ごと消えた。AutoSize を切って本来の幅を小さく見せ、
        //   Spring で残りの幅いっぱいに伸ばすと、長い文も右端で切れて途中まで出る。全文はマウスを載せたときのツールチップで見せる
        //   (AutoToolTip は ToolTipText が空のとき Text を出す。STEM の完了では、欄の全文と基底の詳細を ToolTipText に入れる)。
        //   VS デザイナで保存し直すと resx の Size にレイアウト後の幅が書かれるので、コンストラクタで毎回幅を 1 に戻す (FormEBSD と同じ)
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormImageSimulator));
            splitContainer1 = new System.Windows.Forms.SplitContainer();
            tableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            panelImageStatus = new System.Windows.Forms.Panel();
            pictureBoxScaleOfIntensity = new System.Windows.Forms.PictureBox();
            labelMousePositionValue = new System.Windows.Forms.Label();
            label33 = new System.Windows.Forms.Label();
            labelMousePositionY = new System.Windows.Forms.Label();
            labelMousePositionX = new System.Windows.Forms.Label();
            label31 = new System.Windows.Forms.Label();
            label27 = new System.Windows.Forms.Label();
            label30 = new System.Windows.Forms.Label();
            label29 = new System.Windows.Forms.Label();
            label26 = new System.Windows.Forms.Label();
            label28 = new System.Windows.Forms.Label();
            panelDisplaySettings = new System.Windows.Forms.Panel();
            groupBoxAdjust = new System.Windows.Forms.GroupBox();
            flowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
            label25 = new System.Windows.Forms.Label();
            comboBoxScaleColorScale = new System.Windows.Forms.ComboBox();
            checkBoxGaussianBlur = new System.Windows.Forms.CheckBox();
            numericBoxGaussianBlurRadius = new NumericBox();
            trackBarAdvancedMax = new TrackBarAdvanced();
            trackBarAdvancedMin = new TrackBarAdvanced();
            panel1 = new System.Windows.Forms.Panel();
            groupBoxNormalization = new System.Windows.Forms.GroupBox();
            checkBoxEdxCommonScale = new System.Windows.Forms.CheckBox();
            checkBoxNormarizeIndividually = new System.Windows.Forms.CheckBox();
            flowLayoutPanelIntensityRange = new System.Windows.Forms.FlowLayoutPanel();
            checkBoxIntensityMin = new System.Windows.Forms.CheckBox();
            numericBoxIntensityMin = new NumericBox();
            checkBoxIntensityMax = new System.Windows.Forms.CheckBox();
            numericBoxIntensityMax = new NumericBox();
            panel9 = new System.Windows.Forms.Panel();
            groupBoxSTEMoption3 = new System.Windows.Forms.GroupBox();
            comboBoxEdxDisplay = new System.Windows.Forms.ComboBox();
            tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            radioButtonSTEM_target_both = new System.Windows.Forms.RadioButton();
            radioButtonSTEM_target_elas = new System.Windows.Forms.RadioButton();
            radioButtonSTEM_target_EDX = new System.Windows.Forms.RadioButton();
            radioButtonSTEM_target_TDS = new System.Windows.Forms.RadioButton();
            groupBoxDisplay = new System.Windows.Forms.GroupBox();
            colorControlScale = new ColorControl();
            numericBoxScaleLength = new NumericBox();
            checkBoxShowScale = new System.Windows.Forms.CheckBox();
            colorControlLabel = new ColorControl();
            numericBoxLabelFontSize = new NumericBox();
            checkBoxShowLabel = new System.Windows.Forms.CheckBox();
            checkBoxShowUnitcell = new System.Windows.Forms.CheckBox();
            groupBoxSimulation = new System.Windows.Forms.GroupBox();
            panelModeOptions = new System.Windows.Forms.Panel();
            groupBoxSerialImage = new System.Windows.Forms.GroupBox();
            panelSerial = new System.Windows.Forms.Panel();
            panelSerialDefocus = new System.Windows.Forms.Panel();
            numericBoxDefocusNum = new NumericBox();
            numericBoxDefocusStep = new NumericBox();
            numericBoxDefocusStart = new NumericBox();
            textBoxDefocusList = new System.Windows.Forms.TextBox();
            panelSerialThickness = new System.Windows.Forms.Panel();
            numericBoxThicknessNum = new NumericBox();
            numericBoxThicknessStep = new NumericBox();
            numericBoxThicknessStart = new NumericBox();
            textBoxThicknessList = new System.Windows.Forms.TextBox();
            panelSerialSettings = new System.Windows.Forms.Panel();
            checkBoxSerialThickness = new System.Windows.Forms.CheckBox();
            checkBoxSerialDefocus = new System.Windows.Forms.CheckBox();
            flowLayoutPanelHorizontalDirection = new System.Windows.Forms.FlowLayoutPanel();
            label6 = new System.Windows.Forms.Label();
            radioButtonHorizontalDefocus = new System.Windows.Forms.RadioButton();
            radioButtonHorizontalThickness = new System.Windows.Forms.RadioButton();
            flowLayoutPanelSimulationMode = new System.Windows.Forms.FlowLayoutPanel();
            radioButtonSingleMode = new System.Windows.Forms.RadioButton();
            radioButtonSerialMode = new System.Windows.Forms.RadioButton();
            groupBoxPotentialOption = new System.Windows.Forms.GroupBox();
            flowLayoutPanelPotentialMode = new System.Windows.Forms.FlowLayoutPanel();
            radioButtonPotentialModeMagAndPhase = new System.Windows.Forms.RadioButton();
            flowLayoutPanelMagAndPhase = new System.Windows.Forms.FlowLayoutPanel();
            radioButtonPotentialShowMagAndPhase = new System.Windows.Forms.RadioButton();
            radioButtonPotentialShowMag = new System.Windows.Forms.RadioButton();
            radioButtonPotentialShowPhase = new System.Windows.Forms.RadioButton();
            panelPhaseScale = new System.Windows.Forms.Panel();
            label24 = new System.Windows.Forms.Label();
            label23 = new System.Windows.Forms.Label();
            label22 = new System.Windows.Forms.Label();
            label21 = new System.Windows.Forms.Label();
            label20 = new System.Windows.Forms.Label();
            label19 = new System.Windows.Forms.Label();
            label18 = new System.Windows.Forms.Label();
            pictureBoxPhaseScale = new System.Windows.Forms.PictureBox();
            label17 = new System.Windows.Forms.Label();
            label16 = new System.Windows.Forms.Label();
            label15 = new System.Windows.Forms.Label();
            label14 = new System.Windows.Forms.Label();
            label11 = new System.Windows.Forms.Label();
            label12 = new System.Windows.Forms.Label();
            label13 = new System.Windows.Forms.Label();
            label10 = new System.Windows.Forms.Label();
            radioButtonPotentialModeRealAndImag = new System.Windows.Forms.RadioButton();
            flowLayoutPanelRealAndImaiginary = new System.Windows.Forms.FlowLayoutPanel();
            radioButtonPotentialShowRealAndImag = new System.Windows.Forms.RadioButton();
            radioButtonPotentialShowReal = new System.Windows.Forms.RadioButton();
            radioButtonPotentialShowImag = new System.Windows.Forms.RadioButton();
            checkBoxPotentialUgPrime = new System.Windows.Forms.CheckBox();
            checkBoxPotentialUg = new System.Windows.Forms.CheckBox();
            groupBoxSTEMoption2 = new System.Windows.Forms.GroupBox();
            flowLayoutPanel11 = new System.Windows.Forms.FlowLayoutPanel();
            numericBoxSTEM_AngleResolution = new NumericBox();
            labelEdxProbeGrid = new System.Windows.Forms.Label();
            numericBoxSTEM_SliceThicknessForInelastic = new NumericBox();
            flowLayoutPanelStemMethod = new System.Windows.Forms.FlowLayoutPanel();
            labelStemMethod = new System.Windows.Forms.Label();
            comboBoxStemMethod = new System.Windows.Forms.ComboBox();
            labelStemHolzLayers = new System.Windows.Forms.Label();
            comboBoxStemHolzLayers = new System.Windows.Forms.ComboBox();
            flowLayoutPanelStemElasticLimit = new System.Windows.Forms.FlowLayoutPanel();
            numericBoxStemElasticLimit = new NumericBox();
            checkBoxStemElasticLimitAuto = new System.Windows.Forms.CheckBox();
            labelStemForecast = new System.Windows.Forms.Label();
            labelStemStaticLattice = new System.Windows.Forms.Label();
            labelStemBasis = new System.Windows.Forms.Label();
            labelStemRingBeams = new System.Windows.Forms.Label();
            groupBoxHREMoption2 = new System.Windows.Forms.GroupBox();
            flowLayoutPanel10 = new System.Windows.Forms.FlowLayoutPanel();
            radioButtonModeQuasiCoherent = new System.Windows.Forms.RadioButton();
            radioButtonModeTransmissionCrossCoefficient = new System.Windows.Forms.RadioButton();
            panelImageProperties = new System.Windows.Forms.Panel();
            groupBoxImageProperty = new System.Windows.Forms.GroupBox();
            numericBoxResolution = new NumericBox();
            sizeControl1 = new SizeControl();
            panel8 = new System.Windows.Forms.Panel();
            groupBoxDiffractedWaves = new System.Windows.Forms.GroupBox();
            numericBoxNumOfBlochWave = new NumericBox();
            groupBoxOpticalProperty = new System.Windows.Forms.GroupBox();
            groupBoxSTEMoption1 = new System.Windows.Forms.GroupBox();
            contextMenuStripSTEM = new System.Windows.Forms.ContextMenuStrip(components);
            typicalBF02MradToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            typicalABF1224MradToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            typicalLAADF2560MradToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            typicalHAADF80250MradToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            groupBoxSTEMoption4 = new System.Windows.Forms.GroupBox();
            flowLayoutPanelEdxDetector = new System.Windows.Forms.FlowLayoutPanel();
            numericBoxEdxTakeOffAngle = new NumericBox();
            flowLayoutPanel9 = new System.Windows.Forms.FlowLayoutPanel();
            labelEdxDetectorWindow = new System.Windows.Forms.Label();
            comboBoxEdxDetectorWindow = new System.Windows.Forms.ComboBox();
            labelEdxSummary = new System.Windows.Forms.Label();
            flowLayoutPanel13 = new System.Windows.Forms.FlowLayoutPanel();
            checkBoxCalculateEdx = new System.Windows.Forms.CheckBox();
            checkBoxEdxSelfAbsorption = new System.Windows.Forms.CheckBox();
            checkBoxEdxLineSeries = new System.Windows.Forms.CheckBox();
            groupBox1 = new System.Windows.Forms.GroupBox();
            flowLayoutPanelOuterRadius = new System.Windows.Forms.FlowLayoutPanel();
            numericBoxSTEM_DetectorOuterAngle = new NumericBox();
            textBoxOuterRadius = new System.Windows.Forms.TextBox();
            label38 = new System.Windows.Forms.Label();
            flowLayoutPanelInnerRadius = new System.Windows.Forms.FlowLayoutPanel();
            numericBoxSTEM_DetectorInnerAngle = new NumericBox();
            textBoxInnerRadius = new System.Windows.Forms.TextBox();
            label37 = new System.Windows.Forms.Label();
            numericBoxSTEM_EffectiveSourceSize = new NumericBox();
            flowLayoutPanelConvergenceRadius = new System.Windows.Forms.FlowLayoutPanel();
            numericBoxSTEM_ConvergenceAngle = new NumericBox();
            textBoxConvRadius = new System.Windows.Forms.TextBox();
            label36 = new System.Windows.Forms.Label();
            groupBoxHREMoption1 = new System.Windows.Forms.GroupBox();
            flowLayoutPanelSpotCount = new System.Windows.Forms.FlowLayoutPanel();
            buttonDetailsOfSpots = new System.Windows.Forms.Button();
            label8 = new System.Windows.Forms.Label();
            flowLayoutPanel7 = new System.Windows.Forms.FlowLayoutPanel();
            numericBoxHRTEM_ObjAperX = new NumericBox();
            numericBoxHRTEM_ObjAperY = new NumericBox();
            textBoxNumOfSpots = new System.Windows.Forms.TextBox();
            label9 = new System.Windows.Forms.Label();
            flowLayoutPanel6 = new System.Windows.Forms.FlowLayoutPanel();
            numericBoxObjAperRadius = new NumericBox();
            checkBoxOpenAperture = new System.Windows.Forms.CheckBox();
            flowLayoutPanelObjectiveAperture = new System.Windows.Forms.FlowLayoutPanel();
            textBoxObjAperRadius = new System.Windows.Forms.TextBox();
            label7 = new System.Windows.Forms.Label();
            groupBoxTEMConditions = new System.Windows.Forms.GroupBox();
            contextMenuStripTEMcondition = new System.Windows.Forms.ContextMenuStrip(components);
            setoZeroDefocusToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            setoScherzerDefocusToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            setAllAToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            presets1ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            presets2ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            presets3ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            presets4ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            checkBoxCTF = new System.Windows.Forms.CheckBox();
            flowLayoutPanel5 = new System.Windows.Forms.FlowLayoutPanel();
            numericBoxCs = new NumericBox();
            numericBoxCc = new NumericBox();
            numericBoxHRTEM_BetaAgnle = new NumericBox();
            flowLayoutPanel4 = new System.Windows.Forms.FlowLayoutPanel();
            numericBoxDefocus = new NumericBox();
            flowLayoutPanelScherzer = new System.Windows.Forms.FlowLayoutPanel();
            label3 = new System.Windows.Forms.Label();
            textBoxScherzer = new System.Windows.Forms.TextBox();
            label4 = new System.Windows.Forms.Label();
            flowLayoutPanel3 = new System.Windows.Forms.FlowLayoutPanel();
            numericBoxAccVol = new NumericBox();
            numericBoxDeltaV = new NumericBox();
            flowLayoutPanelModeSelection = new System.Windows.Forms.FlowLayoutPanel();
            groupBoxImageMode = new System.Windows.Forms.GroupBox();
            flowLayoutPanelImageType = new System.Windows.Forms.FlowLayoutPanel();
            radioButtonHRTEM = new System.Windows.Forms.RadioButton();
            radioButtonSTEM = new System.Windows.Forms.RadioButton();
            radioButtonProjectedPotential = new System.Windows.Forms.RadioButton();
            groupBoxSampleProperty = new System.Windows.Forms.GroupBox();
            numericBoxThickness = new NumericBox();
            panelSimulationActions = new System.Windows.Forms.Panel();
            checkBoxPreset = new System.Windows.Forms.CheckBox();
            checkBoxRealTimeSimulation = new System.Windows.Forms.CheckBox();
            buttonSimulate = new System.Windows.Forms.Button();
            menuStrip1 = new System.Windows.Forms.MenuStrip();
            fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            shortcutHintsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            shortcutHint01ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            shortcutHint02ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            shortcutHint03ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            shortcutHint04ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            shortcutHint05ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            shortcutHint06ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            shortcutHint07ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            shortcutHint08ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolStripMenuItemSave = new System.Windows.Forms.ToolStripMenuItem();
            toolStripMenuItemSavePNG = new System.Windows.Forms.ToolStripMenuItem();
            toolStripMenuItemSaveTIFF = new System.Windows.Forms.ToolStripMenuItem();
            toolStripMenuItemSaveMetafile = new System.Windows.Forms.ToolStripMenuItem();
            toolStripMenuItemSaveIndividually = new System.Windows.Forms.ToolStripMenuItem();
            copyImageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolStripMenuItemCopyImage = new System.Windows.Forms.ToolStripMenuItem();
            toolStripMenuItemCopyMetafile = new System.Windows.Forms.ToolStripMenuItem();
            toolStripMenuItemOverprintSymbols = new System.Windows.Forms.ToolStripMenuItem();
            toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            loadTEMParameterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            saveTEMParametersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            detailsOfHRTEMSimulationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            calculationLibraryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolStripComboBoxCaclulationLibrary = new System.Windows.Forms.ToolStripComboBox();
            toolTip = new System.Windows.Forms.ToolTip(components);
            buttonStop = new System.Windows.Forms.Button();
            statusStrip1 = new System.Windows.Forms.StatusStrip();
            toolStripProgressBar = new System.Windows.Forms.ToolStripProgressBar();
            toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            toolStripStatusLabel3 = new System.Windows.Forms.ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            panelImageStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxScaleOfIntensity).BeginInit();
            panelDisplaySettings.SuspendLayout();
            groupBoxAdjust.SuspendLayout();
            flowLayoutPanel2.SuspendLayout();
            groupBoxNormalization.SuspendLayout();
            flowLayoutPanelIntensityRange.SuspendLayout();
            groupBoxSTEMoption3.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            groupBoxDisplay.SuspendLayout();
            groupBoxSimulation.SuspendLayout();
            panelModeOptions.SuspendLayout();
            groupBoxSerialImage.SuspendLayout();
            panelSerial.SuspendLayout();
            panelSerialDefocus.SuspendLayout();
            panelSerialThickness.SuspendLayout();
            panelSerialSettings.SuspendLayout();
            flowLayoutPanelHorizontalDirection.SuspendLayout();
            flowLayoutPanelSimulationMode.SuspendLayout();
            groupBoxPotentialOption.SuspendLayout();
            flowLayoutPanelPotentialMode.SuspendLayout();
            flowLayoutPanelMagAndPhase.SuspendLayout();
            panelPhaseScale.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxPhaseScale).BeginInit();
            flowLayoutPanelRealAndImaiginary.SuspendLayout();
            groupBoxSTEMoption2.SuspendLayout();
            flowLayoutPanel11.SuspendLayout();
            flowLayoutPanelStemMethod.SuspendLayout();
            flowLayoutPanelStemElasticLimit.SuspendLayout();
            groupBoxHREMoption2.SuspendLayout();
            flowLayoutPanel10.SuspendLayout();
            panelImageProperties.SuspendLayout();
            groupBoxImageProperty.SuspendLayout();
            groupBoxDiffractedWaves.SuspendLayout();
            groupBoxOpticalProperty.SuspendLayout();
            groupBoxSTEMoption1.SuspendLayout();
            contextMenuStripSTEM.SuspendLayout();
            groupBoxSTEMoption4.SuspendLayout();
            flowLayoutPanelEdxDetector.SuspendLayout();
            flowLayoutPanel9.SuspendLayout();
            flowLayoutPanel13.SuspendLayout();
            groupBox1.SuspendLayout();
            flowLayoutPanelOuterRadius.SuspendLayout();
            flowLayoutPanelInnerRadius.SuspendLayout();
            flowLayoutPanelConvergenceRadius.SuspendLayout();
            groupBoxHREMoption1.SuspendLayout();
            flowLayoutPanelSpotCount.SuspendLayout();
            flowLayoutPanel7.SuspendLayout();
            flowLayoutPanel6.SuspendLayout();
            flowLayoutPanelObjectiveAperture.SuspendLayout();
            groupBoxTEMConditions.SuspendLayout();
            contextMenuStripTEMcondition.SuspendLayout();
            flowLayoutPanel5.SuspendLayout();
            flowLayoutPanel4.SuspendLayout();
            flowLayoutPanelScherzer.SuspendLayout();
            flowLayoutPanel3.SuspendLayout();
            flowLayoutPanelModeSelection.SuspendLayout();
            groupBoxImageMode.SuspendLayout();
            flowLayoutPanelImageType.SuspendLayout();
            groupBoxSampleProperty.SuspendLayout();
            panelSimulationActions.SuspendLayout();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            resources.ApplyResources(splitContainer1, "splitContainer1");
            splitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            splitContainer1.Cursor = System.Windows.Forms.Cursors.VSplit;
            splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            resources.ApplyResources(splitContainer1.Panel1, "splitContainer1.Panel1");
            splitContainer1.Panel1.Controls.Add(tableLayoutPanel);
            splitContainer1.Panel1.Controls.Add(panelImageStatus);
            splitContainer1.Panel1.Controls.Add(panelDisplaySettings);
            splitContainer1.Panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
            toolTip.SetToolTip(splitContainer1.Panel1, resources.GetString("splitContainer1.Panel1.ToolTip"));
            // 
            // splitContainer1.Panel2
            // 
            resources.ApplyResources(splitContainer1.Panel2, "splitContainer1.Panel2");
            splitContainer1.Panel2.Controls.Add(groupBoxSimulation);
            splitContainer1.Panel2.Controls.Add(groupBoxOpticalProperty);
            splitContainer1.Panel2.Controls.Add(flowLayoutPanelModeSelection);
            splitContainer1.Panel2.Controls.Add(panelSimulationActions);
            splitContainer1.Panel2.Cursor = System.Windows.Forms.Cursors.Arrow;
            toolTip.SetToolTip(splitContainer1.Panel2, resources.GetString("splitContainer1.Panel2.ToolTip"));
            toolTip.SetToolTip(splitContainer1, resources.GetString("splitContainer1.ToolTip"));
            // 
            // tableLayoutPanel
            // 
            resources.ApplyResources(tableLayoutPanel, "tableLayoutPanel");
            tableLayoutPanel.BackColor = System.Drawing.SystemColors.ActiveCaption;
            tableLayoutPanel.CausesValidation = false;
            tableLayoutPanel.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize;
            tableLayoutPanel.Name = "tableLayoutPanel";
            toolTip.SetToolTip(tableLayoutPanel, resources.GetString("tableLayoutPanel.ToolTip"));
            tableLayoutPanel.Enter += TableLayoutPanel_Enter;
            tableLayoutPanel.Leave += TableLayoutPanel_Leave;
            // 
            // panelImageStatus
            // 
            resources.ApplyResources(panelImageStatus, "panelImageStatus");
            panelImageStatus.Controls.Add(pictureBoxScaleOfIntensity);
            panelImageStatus.Controls.Add(labelMousePositionValue);
            panelImageStatus.Controls.Add(label33);
            panelImageStatus.Controls.Add(labelMousePositionY);
            panelImageStatus.Controls.Add(labelMousePositionX);
            panelImageStatus.Controls.Add(label31);
            panelImageStatus.Controls.Add(label27);
            panelImageStatus.Controls.Add(label30);
            panelImageStatus.Controls.Add(label29);
            panelImageStatus.Controls.Add(label26);
            panelImageStatus.Controls.Add(label28);
            panelImageStatus.Name = "panelImageStatus";
            toolTip.SetToolTip(panelImageStatus, resources.GetString("panelImageStatus.ToolTip"));
            // 
            // pictureBoxScaleOfIntensity
            // 
            resources.ApplyResources(pictureBoxScaleOfIntensity, "pictureBoxScaleOfIntensity");
            pictureBoxScaleOfIntensity.Name = "pictureBoxScaleOfIntensity";
            pictureBoxScaleOfIntensity.TabStop = false;
            toolTip.SetToolTip(pictureBoxScaleOfIntensity, resources.GetString("pictureBoxScaleOfIntensity.ToolTip"));
            // 
            // labelMousePositionValue
            // 
            resources.ApplyResources(labelMousePositionValue, "labelMousePositionValue");
            labelMousePositionValue.Name = "labelMousePositionValue";
            toolTip.SetToolTip(labelMousePositionValue, resources.GetString("labelMousePositionValue.ToolTip"));
            // 
            // label33
            // 
            resources.ApplyResources(label33, "label33");
            label33.Name = "label33";
            toolTip.SetToolTip(label33, resources.GetString("label33.ToolTip"));
            // 
            // labelMousePositionY
            // 
            resources.ApplyResources(labelMousePositionY, "labelMousePositionY");
            labelMousePositionY.Name = "labelMousePositionY";
            toolTip.SetToolTip(labelMousePositionY, resources.GetString("labelMousePositionY.ToolTip"));
            // 
            // labelMousePositionX
            // 
            resources.ApplyResources(labelMousePositionX, "labelMousePositionX");
            labelMousePositionX.Name = "labelMousePositionX";
            toolTip.SetToolTip(labelMousePositionX, resources.GetString("labelMousePositionX.ToolTip"));
            // 
            // label31
            // 
            resources.ApplyResources(label31, "label31");
            label31.Name = "label31";
            toolTip.SetToolTip(label31, resources.GetString("label31.ToolTip"));
            // 
            // label27
            // 
            resources.ApplyResources(label27, "label27");
            label27.Name = "label27";
            toolTip.SetToolTip(label27, resources.GetString("label27.ToolTip"));
            // 
            // label30
            // 
            resources.ApplyResources(label30, "label30");
            label30.Name = "label30";
            toolTip.SetToolTip(label30, resources.GetString("label30.ToolTip"));
            // 
            // label29
            // 
            resources.ApplyResources(label29, "label29");
            label29.Name = "label29";
            toolTip.SetToolTip(label29, resources.GetString("label29.ToolTip"));
            // 
            // label26
            // 
            resources.ApplyResources(label26, "label26");
            label26.Name = "label26";
            toolTip.SetToolTip(label26, resources.GetString("label26.ToolTip"));
            // 
            // label28
            // 
            resources.ApplyResources(label28, "label28");
            label28.Name = "label28";
            toolTip.SetToolTip(label28, resources.GetString("label28.ToolTip"));
            // 
            // panelDisplaySettings
            // 
            resources.ApplyResources(panelDisplaySettings, "panelDisplaySettings");
            panelDisplaySettings.Controls.Add(groupBoxAdjust);
            panelDisplaySettings.Controls.Add(panel1);
            panelDisplaySettings.Controls.Add(groupBoxNormalization);
            panelDisplaySettings.Controls.Add(panel9);
            panelDisplaySettings.Controls.Add(groupBoxSTEMoption3);
            panelDisplaySettings.Controls.Add(groupBoxDisplay);
            panelDisplaySettings.Name = "panelDisplaySettings";
            toolTip.SetToolTip(panelDisplaySettings, resources.GetString("panelDisplaySettings.ToolTip"));
            // 
            // groupBoxAdjust
            // 
            resources.ApplyResources(groupBoxAdjust, "groupBoxAdjust");
            captureExtender.SetCapture(groupBoxAdjust, true);
            groupBoxAdjust.Controls.Add(flowLayoutPanel2);
            groupBoxAdjust.Controls.Add(trackBarAdvancedMax);
            groupBoxAdjust.Controls.Add(trackBarAdvancedMin);
            groupBoxAdjust.Name = "groupBoxAdjust";
            groupBoxAdjust.TabStop = false;
            toolTip.SetToolTip(groupBoxAdjust, resources.GetString("groupBoxAdjust.ToolTip"));
            // 
            // flowLayoutPanel2
            // 
            resources.ApplyResources(flowLayoutPanel2, "flowLayoutPanel2");
            flowLayoutPanel2.Controls.Add(label25);
            flowLayoutPanel2.Controls.Add(comboBoxScaleColorScale);
            flowLayoutPanel2.Controls.Add(checkBoxGaussianBlur);
            flowLayoutPanel2.Controls.Add(numericBoxGaussianBlurRadius);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            toolTip.SetToolTip(flowLayoutPanel2, resources.GetString("flowLayoutPanel2.ToolTip"));
            // 
            // label25
            // 
            resources.ApplyResources(label25, "label25");
            label25.Name = "label25";
            toolTip.SetToolTip(label25, resources.GetString("label25.ToolTip"));
            // 
            // comboBoxScaleColorScale
            // 
            resources.ApplyResources(comboBoxScaleColorScale, "comboBoxScaleColorScale");
            comboBoxScaleColorScale.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxScaleColorScale.FormattingEnabled = true;
            comboBoxScaleColorScale.Items.AddRange(new object[] { resources.GetString("comboBoxScaleColorScale.Items"), resources.GetString("comboBoxScaleColorScale.Items1") });
            comboBoxScaleColorScale.Name = "comboBoxScaleColorScale";
            toolTip.SetToolTip(comboBoxScaleColorScale, resources.GetString("comboBoxScaleColorScale.ToolTip"));
            comboBoxScaleColorScale.SelectedIndexChanged += ComboBoxScaleColorScale_SelectedIndexChanged;
            // 
            // checkBoxGaussianBlur
            // 
            resources.ApplyResources(checkBoxGaussianBlur, "checkBoxGaussianBlur");
            checkBoxGaussianBlur.Name = "checkBoxGaussianBlur";
            toolTip.SetToolTip(checkBoxGaussianBlur, resources.GetString("checkBoxGaussianBlur.ToolTip"));
            checkBoxGaussianBlur.UseVisualStyleBackColor = true;
            checkBoxGaussianBlur.CheckedChanged += CheckBoxGaussianBlur_CheckedChanged;
            // 
            // numericBoxGaussianBlurRadius
            // 
            resources.ApplyResources(numericBoxGaussianBlurRadius, "numericBoxGaussianBlurRadius");
            numericBoxGaussianBlurRadius.BackColor = System.Drawing.SystemColors.Control;
            numericBoxGaussianBlurRadius.DecimalPlaces = 1;
            numericBoxGaussianBlurRadius.Maximum = 100D;
            numericBoxGaussianBlurRadius.Minimum = 0D;
            numericBoxGaussianBlurRadius.Name = "numericBoxGaussianBlurRadius";
            numericBoxGaussianBlurRadius.ShowUpDown = true;
            numericBoxGaussianBlurRadius.SkipEventDuringInput = false;
            numericBoxGaussianBlurRadius.SmartIncrement = true;
            toolTip.SetToolTip(numericBoxGaussianBlurRadius, resources.GetString("numericBoxGaussianBlurRadius.ToolTip"));
            numericBoxGaussianBlurRadius.Value = 20D;
            numericBoxGaussianBlurRadius.ValueFontSize = 9F;
            numericBoxGaussianBlurRadius.ValueChanged += CheckBoxGaussianBlur_CheckedChanged;
            // 
            // trackBarAdvancedMax
            // 
            resources.ApplyResources(trackBarAdvancedMax, "trackBarAdvancedMax");
            trackBarAdvancedMax.ControlHeight = 25;
            trackBarAdvancedMax.Maximum = 1D;
            trackBarAdvancedMax.Minimum = 0D;
            trackBarAdvancedMax.Name = "trackBarAdvancedMax";
            toolTip.SetToolTip(trackBarAdvancedMax, resources.GetString("trackBarAdvancedMax.ToolTip"));
            trackBarAdvancedMax.UpDown_Increment = 0.01D;
            trackBarAdvancedMax.Value = 1D;
            trackBarAdvancedMax.ValueBoxWidth = 45;
            trackBarAdvancedMax.ValueChanged += TrackBarAdvancedMin_ValueChanged;
            // 
            // trackBarAdvancedMin
            // 
            resources.ApplyResources(trackBarAdvancedMin, "trackBarAdvancedMin");
            trackBarAdvancedMin.ControlHeight = 25;
            trackBarAdvancedMin.Maximum = 65535D;
            trackBarAdvancedMin.Minimum = 0D;
            trackBarAdvancedMin.Name = "trackBarAdvancedMin";
            toolTip.SetToolTip(trackBarAdvancedMin, resources.GetString("trackBarAdvancedMin.ToolTip"));
            trackBarAdvancedMin.ValueBoxWidth = 48;
            trackBarAdvancedMin.ValueChanged += TrackBarAdvancedMin_ValueChanged;
            // 
            // panel1
            // 
            resources.ApplyResources(panel1, "panel1");
            panel1.Name = "panel1";
            toolTip.SetToolTip(panel1, resources.GetString("panel1.ToolTip"));
            // 
            // groupBoxNormalization
            // 
            resources.ApplyResources(groupBoxNormalization, "groupBoxNormalization");
            captureExtender.SetCapture(groupBoxNormalization, true);
            groupBoxNormalization.Controls.Add(checkBoxEdxCommonScale);
            groupBoxNormalization.Controls.Add(checkBoxNormarizeIndividually);
            groupBoxNormalization.Controls.Add(flowLayoutPanelIntensityRange);
            groupBoxNormalization.Name = "groupBoxNormalization";
            groupBoxNormalization.TabStop = false;
            toolTip.SetToolTip(groupBoxNormalization, resources.GetString("groupBoxNormalization.ToolTip"));
            // 
            // checkBoxEdxCommonScale
            // 
            resources.ApplyResources(checkBoxEdxCommonScale, "checkBoxEdxCommonScale");
            checkBoxEdxCommonScale.Name = "checkBoxEdxCommonScale";
            toolTip.SetToolTip(checkBoxEdxCommonScale, resources.GetString("checkBoxEdxCommonScale.ToolTip"));
            checkBoxEdxCommonScale.UseVisualStyleBackColor = true;
            checkBoxEdxCommonScale.CheckedChanged += checkBoxIntensityMin_CheckedChanged;
            // 
            // checkBoxNormarizeIndividually
            // 
            resources.ApplyResources(checkBoxNormarizeIndividually, "checkBoxNormarizeIndividually");
            checkBoxNormarizeIndividually.Checked = true;
            checkBoxNormarizeIndividually.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxNormarizeIndividually.Name = "checkBoxNormarizeIndividually";
            toolTip.SetToolTip(checkBoxNormarizeIndividually, resources.GetString("checkBoxNormarizeIndividually.ToolTip"));
            checkBoxNormarizeIndividually.UseVisualStyleBackColor = true;
            checkBoxNormarizeIndividually.CheckedChanged += checkBoxIntensityMin_CheckedChanged;
            // 
            // flowLayoutPanelIntensityRange
            // 
            resources.ApplyResources(flowLayoutPanelIntensityRange, "flowLayoutPanelIntensityRange");
            flowLayoutPanelIntensityRange.Controls.Add(checkBoxIntensityMin);
            flowLayoutPanelIntensityRange.Controls.Add(numericBoxIntensityMin);
            flowLayoutPanelIntensityRange.Controls.Add(checkBoxIntensityMax);
            flowLayoutPanelIntensityRange.Controls.Add(numericBoxIntensityMax);
            flowLayoutPanelIntensityRange.Name = "flowLayoutPanelIntensityRange";
            toolTip.SetToolTip(flowLayoutPanelIntensityRange, resources.GetString("flowLayoutPanelIntensityRange.ToolTip"));
            // 
            // checkBoxIntensityMin
            // 
            resources.ApplyResources(checkBoxIntensityMin, "checkBoxIntensityMin");
            checkBoxIntensityMin.Checked = true;
            checkBoxIntensityMin.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxIntensityMin.Name = "checkBoxIntensityMin";
            toolTip.SetToolTip(checkBoxIntensityMin, resources.GetString("checkBoxIntensityMin.ToolTip"));
            checkBoxIntensityMin.UseVisualStyleBackColor = true;
            checkBoxIntensityMin.CheckedChanged += checkBoxIntensityMin_CheckedChanged;
            // 
            // numericBoxIntensityMin
            // 
            resources.ApplyResources(numericBoxIntensityMin, "numericBoxIntensityMin");
            numericBoxIntensityMin.BackColor = System.Drawing.SystemColors.Control;
            numericBoxIntensityMin.DecimalPlaces = 0;
            numericBoxIntensityMin.Maximum = 65535D;
            numericBoxIntensityMin.Minimum = 0D;
            numericBoxIntensityMin.Name = "numericBoxIntensityMin";
            numericBoxIntensityMin.ShowUpDown = true;
            numericBoxIntensityMin.SmartIncrement = true;
            toolTip.SetToolTip(numericBoxIntensityMin, resources.GetString("numericBoxIntensityMin.ToolTip"));
            numericBoxIntensityMin.ValueBoxWidth = 36;
            numericBoxIntensityMin.ValueFontSize = 9F;
            numericBoxIntensityMin.ValueChanged += checkBoxIntensityMin_CheckedChanged;
            // 
            // checkBoxIntensityMax
            // 
            resources.ApplyResources(checkBoxIntensityMax, "checkBoxIntensityMax");
            checkBoxIntensityMax.Checked = true;
            checkBoxIntensityMax.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxIntensityMax.Name = "checkBoxIntensityMax";
            toolTip.SetToolTip(checkBoxIntensityMax, resources.GetString("checkBoxIntensityMax.ToolTip"));
            checkBoxIntensityMax.UseVisualStyleBackColor = true;
            checkBoxIntensityMax.CheckedChanged += checkBoxIntensityMin_CheckedChanged;
            // 
            // numericBoxIntensityMax
            // 
            resources.ApplyResources(numericBoxIntensityMax, "numericBoxIntensityMax");
            numericBoxIntensityMax.BackColor = System.Drawing.SystemColors.Control;
            numericBoxIntensityMax.DecimalPlaces = 0;
            numericBoxIntensityMax.Maximum = 65535D;
            numericBoxIntensityMax.Minimum = 1D;
            numericBoxIntensityMax.Name = "numericBoxIntensityMax";
            numericBoxIntensityMax.ShowUpDown = true;
            numericBoxIntensityMax.SmartIncrement = true;
            toolTip.SetToolTip(numericBoxIntensityMax, resources.GetString("numericBoxIntensityMax.ToolTip"));
            numericBoxIntensityMax.Value = 1D;
            numericBoxIntensityMax.ValueBoxWidth = 36;
            numericBoxIntensityMax.ValueFontSize = 9F;
            numericBoxIntensityMax.ValueChanged += checkBoxIntensityMin_CheckedChanged;
            // 
            // panel9
            // 
            resources.ApplyResources(panel9, "panel9");
            panel9.Name = "panel9";
            toolTip.SetToolTip(panel9, resources.GetString("panel9.ToolTip"));
            // 
            // groupBoxSTEMoption3
            // 
            resources.ApplyResources(groupBoxSTEMoption3, "groupBoxSTEMoption3");
            captureExtender.SetCapture(groupBoxSTEMoption3, true);
            groupBoxSTEMoption3.Controls.Add(comboBoxEdxDisplay);
            groupBoxSTEMoption3.Controls.Add(tableLayoutPanel1);
            groupBoxSTEMoption3.Name = "groupBoxSTEMoption3";
            groupBoxSTEMoption3.TabStop = false;
            toolTip.SetToolTip(groupBoxSTEMoption3, resources.GetString("groupBoxSTEMoption3.ToolTip"));
            // 
            // comboBoxEdxDisplay
            // 
            resources.ApplyResources(comboBoxEdxDisplay, "comboBoxEdxDisplay");
            comboBoxEdxDisplay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxEdxDisplay.FormattingEnabled = true;
            comboBoxEdxDisplay.Name = "comboBoxEdxDisplay";
            toolTip.SetToolTip(comboBoxEdxDisplay, resources.GetString("comboBoxEdxDisplay.ToolTip"));
            comboBoxEdxDisplay.SelectedIndexChanged += ComboBoxEdxDisplay_SelectedIndexChanged;
            // 
            // tableLayoutPanel1
            // 
            resources.ApplyResources(tableLayoutPanel1, "tableLayoutPanel1");
            tableLayoutPanel1.Controls.Add(radioButtonSTEM_target_both, 0, 0);
            tableLayoutPanel1.Controls.Add(radioButtonSTEM_target_elas, 1, 0);
            tableLayoutPanel1.Controls.Add(radioButtonSTEM_target_EDX, 1, 1);
            tableLayoutPanel1.Controls.Add(radioButtonSTEM_target_TDS, 0, 1);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            toolTip.SetToolTip(tableLayoutPanel1, resources.GetString("tableLayoutPanel1.ToolTip"));
            // 
            // radioButtonSTEM_target_both
            // 
            resources.ApplyResources(radioButtonSTEM_target_both, "radioButtonSTEM_target_both");
            radioButtonSTEM_target_both.Checked = true;
            radioButtonSTEM_target_both.Name = "radioButtonSTEM_target_both";
            radioButtonSTEM_target_both.TabStop = true;
            toolTip.SetToolTip(radioButtonSTEM_target_both, resources.GetString("radioButtonSTEM_target_both.ToolTip"));
            radioButtonSTEM_target_both.UseVisualStyleBackColor = true;
            radioButtonSTEM_target_both.CheckedChanged += radioButtonSTEM_target_both_CheckedChanged;
            // 
            // radioButtonSTEM_target_elas
            // 
            resources.ApplyResources(radioButtonSTEM_target_elas, "radioButtonSTEM_target_elas");
            radioButtonSTEM_target_elas.Name = "radioButtonSTEM_target_elas";
            toolTip.SetToolTip(radioButtonSTEM_target_elas, resources.GetString("radioButtonSTEM_target_elas.ToolTip"));
            radioButtonSTEM_target_elas.UseVisualStyleBackColor = true;
            radioButtonSTEM_target_elas.CheckedChanged += radioButtonSTEM_target_both_CheckedChanged;
            // 
            // radioButtonSTEM_target_EDX
            // 
            resources.ApplyResources(radioButtonSTEM_target_EDX, "radioButtonSTEM_target_EDX");
            radioButtonSTEM_target_EDX.Name = "radioButtonSTEM_target_EDX";
            toolTip.SetToolTip(radioButtonSTEM_target_EDX, resources.GetString("radioButtonSTEM_target_EDX.ToolTip"));
            radioButtonSTEM_target_EDX.UseVisualStyleBackColor = true;
            radioButtonSTEM_target_EDX.CheckedChanged += radioButtonSTEM_target_both_CheckedChanged;
            // 
            // radioButtonSTEM_target_TDS
            // 
            resources.ApplyResources(radioButtonSTEM_target_TDS, "radioButtonSTEM_target_TDS");
            radioButtonSTEM_target_TDS.Name = "radioButtonSTEM_target_TDS";
            toolTip.SetToolTip(radioButtonSTEM_target_TDS, resources.GetString("radioButtonSTEM_target_TDS.ToolTip"));
            radioButtonSTEM_target_TDS.UseVisualStyleBackColor = true;
            radioButtonSTEM_target_TDS.CheckedChanged += radioButtonSTEM_target_both_CheckedChanged;
            // 
            // groupBoxDisplay
            // 
            resources.ApplyResources(groupBoxDisplay, "groupBoxDisplay");
            captureExtender.SetCapture(groupBoxDisplay, true);
            groupBoxDisplay.Controls.Add(colorControlScale);
            groupBoxDisplay.Controls.Add(numericBoxScaleLength);
            groupBoxDisplay.Controls.Add(checkBoxShowScale);
            groupBoxDisplay.Controls.Add(colorControlLabel);
            groupBoxDisplay.Controls.Add(numericBoxLabelFontSize);
            groupBoxDisplay.Controls.Add(checkBoxShowLabel);
            groupBoxDisplay.Controls.Add(checkBoxShowUnitcell);
            groupBoxDisplay.Name = "groupBoxDisplay";
            groupBoxDisplay.TabStop = false;
            toolTip.SetToolTip(groupBoxDisplay, resources.GetString("groupBoxDisplay.ToolTip"));
            // 
            // colorControlScale
            // 
            resources.ApplyResources(colorControlScale, "colorControlScale");
            colorControlScale.BackColor = System.Drawing.SystemColors.Control;
            colorControlScale.BoxSize = new System.Drawing.Size(20, 20);
            colorControlScale.Color = System.Drawing.Color.FromArgb(135, 205, 250);
            colorControlScale.Name = "colorControlScale";
            toolTip.SetToolTip(colorControlScale, resources.GetString("colorControlScale.ToolTip"));
            colorControlScale.ColorChanged += CheckBoxShowLabel_CheckedChanged;
            // 
            // numericBoxScaleLength
            // 
            resources.ApplyResources(numericBoxScaleLength, "numericBoxScaleLength");
            numericBoxScaleLength.BackColor = System.Drawing.SystemColors.Control;
            numericBoxScaleLength.DecimalPlaces = 1;
            numericBoxScaleLength.Maximum = 100D;
            numericBoxScaleLength.Minimum = 0.2D;
            numericBoxScaleLength.Name = "numericBoxScaleLength";
            numericBoxScaleLength.ShowUpDown = true;
            numericBoxScaleLength.SkipEventDuringInput = false;
            toolTip.SetToolTip(numericBoxScaleLength, resources.GetString("numericBoxScaleLength.ToolTip"));
            numericBoxScaleLength.UpDown_Increment = 0.2D;
            numericBoxScaleLength.Value = 0.5D;
            numericBoxScaleLength.ValueFontSize = 9F;
            numericBoxScaleLength.ValueChanged += CheckBoxShowLabel_CheckedChanged;
            // 
            // checkBoxShowScale
            // 
            resources.ApplyResources(checkBoxShowScale, "checkBoxShowScale");
            checkBoxShowScale.Checked = true;
            checkBoxShowScale.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxShowScale.Name = "checkBoxShowScale";
            toolTip.SetToolTip(checkBoxShowScale, resources.GetString("checkBoxShowScale.ToolTip"));
            checkBoxShowScale.UseVisualStyleBackColor = true;
            checkBoxShowScale.CheckedChanged += CheckBoxShowLabel_CheckedChanged;
            // 
            // colorControlLabel
            // 
            resources.ApplyResources(colorControlLabel, "colorControlLabel");
            colorControlLabel.BackColor = System.Drawing.SystemColors.Control;
            colorControlLabel.BoxSize = new System.Drawing.Size(20, 20);
            colorControlLabel.Color = System.Drawing.Color.FromArgb(173, 255, 47);
            colorControlLabel.Name = "colorControlLabel";
            toolTip.SetToolTip(colorControlLabel, resources.GetString("colorControlLabel.ToolTip"));
            colorControlLabel.ColorChanged += CheckBoxShowLabel_CheckedChanged;
            // 
            // numericBoxLabelFontSize
            // 
            resources.ApplyResources(numericBoxLabelFontSize, "numericBoxLabelFontSize");
            numericBoxLabelFontSize.BackColor = System.Drawing.SystemColors.Control;
            numericBoxLabelFontSize.DecimalPlaces = 0;
            numericBoxLabelFontSize.Maximum = 20D;
            numericBoxLabelFontSize.Minimum = 1D;
            numericBoxLabelFontSize.Name = "numericBoxLabelFontSize";
            numericBoxLabelFontSize.ShowUpDown = true;
            numericBoxLabelFontSize.SkipEventDuringInput = false;
            toolTip.SetToolTip(numericBoxLabelFontSize, resources.GetString("numericBoxLabelFontSize.ToolTip"));
            numericBoxLabelFontSize.Value = 9D;
            numericBoxLabelFontSize.ValueBoxWidth = 32;
            numericBoxLabelFontSize.ValueFontSize = 9F;
            numericBoxLabelFontSize.ValueChanged += CheckBoxShowLabel_CheckedChanged;
            // 
            // checkBoxShowLabel
            // 
            resources.ApplyResources(checkBoxShowLabel, "checkBoxShowLabel");
            checkBoxShowLabel.Checked = true;
            checkBoxShowLabel.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxShowLabel.Name = "checkBoxShowLabel";
            toolTip.SetToolTip(checkBoxShowLabel, resources.GetString("checkBoxShowLabel.ToolTip"));
            checkBoxShowLabel.UseVisualStyleBackColor = true;
            checkBoxShowLabel.CheckedChanged += CheckBoxShowLabel_CheckedChanged;
            // 
            // checkBoxShowUnitcell
            // 
            resources.ApplyResources(checkBoxShowUnitcell, "checkBoxShowUnitcell");
            checkBoxShowUnitcell.Checked = true;
            checkBoxShowUnitcell.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxShowUnitcell.Name = "checkBoxShowUnitcell";
            toolTip.SetToolTip(checkBoxShowUnitcell, resources.GetString("checkBoxShowUnitcell.ToolTip"));
            checkBoxShowUnitcell.UseVisualStyleBackColor = true;
            checkBoxShowUnitcell.CheckedChanged += CheckBoxShowLabel_CheckedChanged;
            // 
            // groupBoxSimulation
            // 
            resources.ApplyResources(groupBoxSimulation, "groupBoxSimulation");
            captureExtender.SetCapture(groupBoxSimulation, true);
            groupBoxSimulation.Controls.Add(panelModeOptions);
            groupBoxSimulation.Name = "groupBoxSimulation";
            groupBoxSimulation.TabStop = false;
            toolTip.SetToolTip(groupBoxSimulation, resources.GetString("groupBoxSimulation.ToolTip"));
            // 
            // panelModeOptions
            // 
            resources.ApplyResources(panelModeOptions, "panelModeOptions");
            panelModeOptions.Controls.Add(groupBoxSerialImage);
            panelModeOptions.Controls.Add(groupBoxPotentialOption);
            panelModeOptions.Controls.Add(groupBoxSTEMoption2);
            panelModeOptions.Controls.Add(groupBoxHREMoption2);
            panelModeOptions.Controls.Add(panelImageProperties);
            panelModeOptions.Name = "panelModeOptions";
            toolTip.SetToolTip(panelModeOptions, resources.GetString("panelModeOptions.ToolTip"));
            // 
            // groupBoxSerialImage
            // 
            resources.ApplyResources(groupBoxSerialImage, "groupBoxSerialImage");
            captureExtender.SetCapture(groupBoxSerialImage, true);
            groupBoxSerialImage.Controls.Add(panelSerial);
            groupBoxSerialImage.Controls.Add(flowLayoutPanelSimulationMode);
            groupBoxSerialImage.Name = "groupBoxSerialImage";
            groupBoxSerialImage.TabStop = false;
            toolTip.SetToolTip(groupBoxSerialImage, resources.GetString("groupBoxSerialImage.ToolTip"));
            // 
            // panelSerial
            // 
            resources.ApplyResources(panelSerial, "panelSerial");
            panelSerial.Controls.Add(panelSerialDefocus);
            panelSerial.Controls.Add(panelSerialThickness);
            panelSerial.Controls.Add(panelSerialSettings);
            panelSerial.Controls.Add(flowLayoutPanelHorizontalDirection);
            panelSerial.Name = "panelSerial";
            toolTip.SetToolTip(panelSerial, resources.GetString("panelSerial.ToolTip"));
            // 
            // panelSerialDefocus
            // 
            resources.ApplyResources(panelSerialDefocus, "panelSerialDefocus");
            panelSerialDefocus.Controls.Add(numericBoxDefocusNum);
            panelSerialDefocus.Controls.Add(numericBoxDefocusStep);
            panelSerialDefocus.Controls.Add(numericBoxDefocusStart);
            panelSerialDefocus.Controls.Add(textBoxDefocusList);
            panelSerialDefocus.Name = "panelSerialDefocus";
            toolTip.SetToolTip(panelSerialDefocus, resources.GetString("panelSerialDefocus.ToolTip"));
            // 
            // numericBoxDefocusNum
            // 
            resources.ApplyResources(numericBoxDefocusNum, "numericBoxDefocusNum");
            numericBoxDefocusNum.BackColor = System.Drawing.SystemColors.Control;
            numericBoxDefocusNum.DecimalPlaces = 0;
            numericBoxDefocusNum.Maximum = 21D;
            numericBoxDefocusNum.Minimum = 1D;
            numericBoxDefocusNum.Name = "numericBoxDefocusNum";
            numericBoxDefocusNum.ShowUpDown = true;
            toolTip.SetToolTip(numericBoxDefocusNum, resources.GetString("numericBoxDefocusNum.ToolTip"));
            numericBoxDefocusNum.Value = 4D;
            numericBoxDefocusNum.ValueFontSize = 9F;
            numericBoxDefocusNum.ValueChanged += NumericBoxDefocusSerial_ValueChanged;
            // 
            // numericBoxDefocusStep
            // 
            resources.ApplyResources(numericBoxDefocusStep, "numericBoxDefocusStep");
            numericBoxDefocusStep.BackColor = System.Drawing.SystemColors.Control;
            numericBoxDefocusStep.DecimalPlaces = 1;
            numericBoxDefocusStep.Maximum = 100D;
            numericBoxDefocusStep.Minimum = -100D;
            numericBoxDefocusStep.Name = "numericBoxDefocusStep";
            numericBoxDefocusStep.ShowUpDown = true;
            toolTip.SetToolTip(numericBoxDefocusStep, resources.GetString("numericBoxDefocusStep.ToolTip"));
            numericBoxDefocusStep.UpDown_Increment = 10D;
            numericBoxDefocusStep.Value = -20D;
            numericBoxDefocusStep.ValueFontSize = 9F;
            numericBoxDefocusStep.ValueChanged += NumericBoxDefocusSerial_ValueChanged;
            // 
            // numericBoxDefocusStart
            // 
            resources.ApplyResources(numericBoxDefocusStart, "numericBoxDefocusStart");
            numericBoxDefocusStart.BackColor = System.Drawing.SystemColors.Control;
            numericBoxDefocusStart.DecimalPlaces = 1;
            numericBoxDefocusStart.Maximum = 1000D;
            numericBoxDefocusStart.Minimum = -1000D;
            numericBoxDefocusStart.Name = "numericBoxDefocusStart";
            numericBoxDefocusStart.ShowUpDown = true;
            toolTip.SetToolTip(numericBoxDefocusStart, resources.GetString("numericBoxDefocusStart.ToolTip"));
            numericBoxDefocusStart.UpDown_Increment = 10D;
            numericBoxDefocusStart.Value = -70D;
            numericBoxDefocusStart.ValueFontSize = 9F;
            numericBoxDefocusStart.ValueChanged += NumericBoxDefocusSerial_ValueChanged;
            // 
            // textBoxDefocusList
            // 
            resources.ApplyResources(textBoxDefocusList, "textBoxDefocusList");
            textBoxDefocusList.Name = "textBoxDefocusList";
            toolTip.SetToolTip(textBoxDefocusList, resources.GetString("textBoxDefocusList.ToolTip"));
            // 
            // panelSerialThickness
            // 
            resources.ApplyResources(panelSerialThickness, "panelSerialThickness");
            panelSerialThickness.Controls.Add(numericBoxThicknessNum);
            panelSerialThickness.Controls.Add(numericBoxThicknessStep);
            panelSerialThickness.Controls.Add(numericBoxThicknessStart);
            panelSerialThickness.Controls.Add(textBoxThicknessList);
            panelSerialThickness.Name = "panelSerialThickness";
            toolTip.SetToolTip(panelSerialThickness, resources.GetString("panelSerialThickness.ToolTip"));
            // 
            // numericBoxThicknessNum
            // 
            resources.ApplyResources(numericBoxThicknessNum, "numericBoxThicknessNum");
            numericBoxThicknessNum.BackColor = System.Drawing.SystemColors.Control;
            numericBoxThicknessNum.DecimalPlaces = 0;
            numericBoxThicknessNum.Maximum = 21D;
            numericBoxThicknessNum.Minimum = 1D;
            numericBoxThicknessNum.Name = "numericBoxThicknessNum";
            numericBoxThicknessNum.ShowUpDown = true;
            toolTip.SetToolTip(numericBoxThicknessNum, resources.GetString("numericBoxThicknessNum.ToolTip"));
            numericBoxThicknessNum.Value = 4D;
            numericBoxThicknessNum.ValueFontSize = 9F;
            numericBoxThicknessNum.ValueChanged += NumericBoxThicknessSerial_ValueChanged;
            // 
            // numericBoxThicknessStep
            // 
            resources.ApplyResources(numericBoxThicknessStep, "numericBoxThicknessStep");
            numericBoxThicknessStep.BackColor = System.Drawing.SystemColors.Control;
            numericBoxThicknessStep.DecimalPlaces = 1;
            numericBoxThicknessStep.Maximum = 1000D;
            numericBoxThicknessStep.Minimum = 1D;
            numericBoxThicknessStep.Name = "numericBoxThicknessStep";
            numericBoxThicknessStep.ShowUpDown = true;
            toolTip.SetToolTip(numericBoxThicknessStep, resources.GetString("numericBoxThicknessStep.ToolTip"));
            numericBoxThicknessStep.UpDown_Increment = 10D;
            numericBoxThicknessStep.Value = 20D;
            numericBoxThicknessStep.ValueFontSize = 9F;
            numericBoxThicknessStep.ValueChanged += NumericBoxThicknessSerial_ValueChanged;
            // 
            // numericBoxThicknessStart
            // 
            resources.ApplyResources(numericBoxThicknessStart, "numericBoxThicknessStart");
            numericBoxThicknessStart.BackColor = System.Drawing.SystemColors.Control;
            numericBoxThicknessStart.DecimalPlaces = 1;
            numericBoxThicknessStart.Maximum = 1000D;
            numericBoxThicknessStart.Minimum = 0.1D;
            numericBoxThicknessStart.Name = "numericBoxThicknessStart";
            numericBoxThicknessStart.ShowUpDown = true;
            toolTip.SetToolTip(numericBoxThicknessStart, resources.GetString("numericBoxThicknessStart.ToolTip"));
            numericBoxThicknessStart.UpDown_Increment = 10D;
            numericBoxThicknessStart.Value = 20D;
            numericBoxThicknessStart.ValueFontSize = 9F;
            numericBoxThicknessStart.ValueChanged += NumericBoxThicknessSerial_ValueChanged;
            // 
            // textBoxThicknessList
            // 
            resources.ApplyResources(textBoxThicknessList, "textBoxThicknessList");
            textBoxThicknessList.Name = "textBoxThicknessList";
            toolTip.SetToolTip(textBoxThicknessList, resources.GetString("textBoxThicknessList.ToolTip"));
            textBoxThicknessList.TextChanged += TextBoxThicknessList_TextChanged;
            // 
            // panelSerialSettings
            // 
            resources.ApplyResources(panelSerialSettings, "panelSerialSettings");
            panelSerialSettings.Controls.Add(checkBoxSerialThickness);
            panelSerialSettings.Controls.Add(checkBoxSerialDefocus);
            panelSerialSettings.Name = "panelSerialSettings";
            toolTip.SetToolTip(panelSerialSettings, resources.GetString("panelSerialSettings.ToolTip"));
            // 
            // checkBoxSerialThickness
            // 
            resources.ApplyResources(checkBoxSerialThickness, "checkBoxSerialThickness");
            checkBoxSerialThickness.Checked = true;
            checkBoxSerialThickness.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxSerialThickness.Name = "checkBoxSerialThickness";
            toolTip.SetToolTip(checkBoxSerialThickness, resources.GetString("checkBoxSerialThickness.ToolTip"));
            checkBoxSerialThickness.UseVisualStyleBackColor = true;
            checkBoxSerialThickness.CheckedChanged += CheckBoxSerialDefocus_CheckedChanged;
            // 
            // checkBoxSerialDefocus
            // 
            resources.ApplyResources(checkBoxSerialDefocus, "checkBoxSerialDefocus");
            checkBoxSerialDefocus.Checked = true;
            checkBoxSerialDefocus.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxSerialDefocus.Name = "checkBoxSerialDefocus";
            toolTip.SetToolTip(checkBoxSerialDefocus, resources.GetString("checkBoxSerialDefocus.ToolTip"));
            checkBoxSerialDefocus.UseVisualStyleBackColor = true;
            checkBoxSerialDefocus.CheckedChanged += CheckBoxSerialDefocus_CheckedChanged;
            // 
            // flowLayoutPanelHorizontalDirection
            // 
            resources.ApplyResources(flowLayoutPanelHorizontalDirection, "flowLayoutPanelHorizontalDirection");
            flowLayoutPanelHorizontalDirection.Controls.Add(label6);
            flowLayoutPanelHorizontalDirection.Controls.Add(radioButtonHorizontalDefocus);
            flowLayoutPanelHorizontalDirection.Controls.Add(radioButtonHorizontalThickness);
            flowLayoutPanelHorizontalDirection.Name = "flowLayoutPanelHorizontalDirection";
            toolTip.SetToolTip(flowLayoutPanelHorizontalDirection, resources.GetString("flowLayoutPanelHorizontalDirection.ToolTip"));
            // 
            // label6
            // 
            resources.ApplyResources(label6, "label6");
            label6.ForeColor = System.Drawing.Color.Black;
            label6.Name = "label6";
            toolTip.SetToolTip(label6, resources.GetString("label6.ToolTip"));
            // 
            // radioButtonHorizontalDefocus
            // 
            resources.ApplyResources(radioButtonHorizontalDefocus, "radioButtonHorizontalDefocus");
            radioButtonHorizontalDefocus.Checked = true;
            radioButtonHorizontalDefocus.Name = "radioButtonHorizontalDefocus";
            radioButtonHorizontalDefocus.TabStop = true;
            toolTip.SetToolTip(radioButtonHorizontalDefocus, resources.GetString("radioButtonHorizontalDefocus.ToolTip"));
            radioButtonHorizontalDefocus.UseVisualStyleBackColor = true;
            radioButtonHorizontalDefocus.CheckedChanged += DisplaySelection_Changed; // 261105Cl 追加: 表示の選択を変えたら描き直す
            // 
            // radioButtonHorizontalThickness
            // 
            resources.ApplyResources(radioButtonHorizontalThickness, "radioButtonHorizontalThickness");
            radioButtonHorizontalThickness.Name = "radioButtonHorizontalThickness";
            toolTip.SetToolTip(radioButtonHorizontalThickness, resources.GetString("radioButtonHorizontalThickness.ToolTip"));
            radioButtonHorizontalThickness.UseVisualStyleBackColor = true;
            radioButtonHorizontalThickness.CheckedChanged += DisplaySelection_Changed; // 261105Cl 追加: 表示の選択を変えたら描き直す
            // 
            // flowLayoutPanelSimulationMode
            // 
            resources.ApplyResources(flowLayoutPanelSimulationMode, "flowLayoutPanelSimulationMode");
            flowLayoutPanelSimulationMode.Controls.Add(radioButtonSingleMode);
            flowLayoutPanelSimulationMode.Controls.Add(radioButtonSerialMode);
            flowLayoutPanelSimulationMode.Name = "flowLayoutPanelSimulationMode";
            toolTip.SetToolTip(flowLayoutPanelSimulationMode, resources.GetString("flowLayoutPanelSimulationMode.ToolTip"));
            // 
            // radioButtonSingleMode
            // 
            resources.ApplyResources(radioButtonSingleMode, "radioButtonSingleMode");
            radioButtonSingleMode.Checked = true;
            radioButtonSingleMode.Name = "radioButtonSingleMode";
            radioButtonSingleMode.TabStop = true;
            toolTip.SetToolTip(radioButtonSingleMode, resources.GetString("radioButtonSingleMode.ToolTip"));
            radioButtonSingleMode.UseVisualStyleBackColor = true;
            radioButtonSingleMode.CheckedChanged += CheckBoxSerialDefocus_CheckedChanged;
            // 
            // radioButtonSerialMode
            // 
            resources.ApplyResources(radioButtonSerialMode, "radioButtonSerialMode");
            radioButtonSerialMode.Name = "radioButtonSerialMode";
            toolTip.SetToolTip(radioButtonSerialMode, resources.GetString("radioButtonSerialMode.ToolTip"));
            radioButtonSerialMode.UseVisualStyleBackColor = true;
            // 
            // groupBoxPotentialOption
            // 
            resources.ApplyResources(groupBoxPotentialOption, "groupBoxPotentialOption");
            captureExtender.SetCapture(groupBoxPotentialOption, true);
            groupBoxPotentialOption.Controls.Add(flowLayoutPanelPotentialMode);
            groupBoxPotentialOption.Controls.Add(checkBoxPotentialUgPrime);
            groupBoxPotentialOption.Controls.Add(checkBoxPotentialUg);
            groupBoxPotentialOption.Name = "groupBoxPotentialOption";
            groupBoxPotentialOption.TabStop = false;
            toolTip.SetToolTip(groupBoxPotentialOption, resources.GetString("groupBoxPotentialOption.ToolTip"));
            // 
            // flowLayoutPanelPotentialMode
            // 
            resources.ApplyResources(flowLayoutPanelPotentialMode, "flowLayoutPanelPotentialMode");
            flowLayoutPanelPotentialMode.Controls.Add(radioButtonPotentialModeMagAndPhase);
            flowLayoutPanelPotentialMode.Controls.Add(flowLayoutPanelMagAndPhase);
            flowLayoutPanelPotentialMode.Controls.Add(panelPhaseScale);
            flowLayoutPanelPotentialMode.Controls.Add(radioButtonPotentialModeRealAndImag);
            flowLayoutPanelPotentialMode.Controls.Add(flowLayoutPanelRealAndImaiginary);
            flowLayoutPanelPotentialMode.Name = "flowLayoutPanelPotentialMode";
            toolTip.SetToolTip(flowLayoutPanelPotentialMode, resources.GetString("flowLayoutPanelPotentialMode.ToolTip"));
            // 
            // radioButtonPotentialModeMagAndPhase
            // 
            resources.ApplyResources(radioButtonPotentialModeMagAndPhase, "radioButtonPotentialModeMagAndPhase");
            radioButtonPotentialModeMagAndPhase.Checked = true;
            radioButtonPotentialModeMagAndPhase.Name = "radioButtonPotentialModeMagAndPhase";
            radioButtonPotentialModeMagAndPhase.TabStop = true;
            toolTip.SetToolTip(radioButtonPotentialModeMagAndPhase, resources.GetString("radioButtonPotentialModeMagAndPhase.ToolTip"));
            radioButtonPotentialModeMagAndPhase.UseVisualStyleBackColor = true;
            radioButtonPotentialModeMagAndPhase.CheckedChanged += RadioButtonPotentialAsMagnitudeAndPhase_CheckedChanged;
            // 
            // flowLayoutPanelMagAndPhase
            // 
            resources.ApplyResources(flowLayoutPanelMagAndPhase, "flowLayoutPanelMagAndPhase");
            flowLayoutPanelMagAndPhase.Controls.Add(radioButtonPotentialShowMagAndPhase);
            flowLayoutPanelMagAndPhase.Controls.Add(radioButtonPotentialShowMag);
            flowLayoutPanelMagAndPhase.Controls.Add(radioButtonPotentialShowPhase);
            flowLayoutPanelMagAndPhase.Name = "flowLayoutPanelMagAndPhase";
            toolTip.SetToolTip(flowLayoutPanelMagAndPhase, resources.GetString("flowLayoutPanelMagAndPhase.ToolTip"));
            // 
            // radioButtonPotentialShowMagAndPhase
            // 
            resources.ApplyResources(radioButtonPotentialShowMagAndPhase, "radioButtonPotentialShowMagAndPhase");
            radioButtonPotentialShowMagAndPhase.Checked = true;
            radioButtonPotentialShowMagAndPhase.Name = "radioButtonPotentialShowMagAndPhase";
            radioButtonPotentialShowMagAndPhase.TabStop = true;
            toolTip.SetToolTip(radioButtonPotentialShowMagAndPhase, resources.GetString("radioButtonPotentialShowMagAndPhase.ToolTip"));
            radioButtonPotentialShowMagAndPhase.UseVisualStyleBackColor = true;
            radioButtonPotentialShowMagAndPhase.CheckedChanged += DisplaySelection_Changed; // 261105Cl 追加: 表示の選択を変えたら描き直す
            // 
            // radioButtonPotentialShowMag
            // 
            resources.ApplyResources(radioButtonPotentialShowMag, "radioButtonPotentialShowMag");
            radioButtonPotentialShowMag.Name = "radioButtonPotentialShowMag";
            toolTip.SetToolTip(radioButtonPotentialShowMag, resources.GetString("radioButtonPotentialShowMag.ToolTip"));
            radioButtonPotentialShowMag.UseVisualStyleBackColor = true;
            radioButtonPotentialShowMag.CheckedChanged += DisplaySelection_Changed; // 261105Cl 追加: 表示の選択を変えたら描き直す
            // 
            // radioButtonPotentialShowPhase
            // 
            resources.ApplyResources(radioButtonPotentialShowPhase, "radioButtonPotentialShowPhase");
            radioButtonPotentialShowPhase.ForeColor = System.Drawing.SystemColors.ControlText;
            radioButtonPotentialShowPhase.Name = "radioButtonPotentialShowPhase";
            toolTip.SetToolTip(radioButtonPotentialShowPhase, resources.GetString("radioButtonPotentialShowPhase.ToolTip"));
            radioButtonPotentialShowPhase.UseVisualStyleBackColor = true;
            radioButtonPotentialShowPhase.CheckedChanged += DisplaySelection_Changed; // 261105Cl 変更: 旧 radioButtonPotentialShowPhase_CheckedChanged (空のハンドラ)
            // 
            // panelPhaseScale
            // 
            resources.ApplyResources(panelPhaseScale, "panelPhaseScale");
            panelPhaseScale.Controls.Add(label24);
            panelPhaseScale.Controls.Add(label23);
            panelPhaseScale.Controls.Add(label22);
            panelPhaseScale.Controls.Add(label21);
            panelPhaseScale.Controls.Add(label20);
            panelPhaseScale.Controls.Add(label19);
            panelPhaseScale.Controls.Add(label18);
            panelPhaseScale.Controls.Add(pictureBoxPhaseScale);
            panelPhaseScale.Controls.Add(label17);
            panelPhaseScale.Controls.Add(label16);
            panelPhaseScale.Controls.Add(label15);
            panelPhaseScale.Controls.Add(label14);
            panelPhaseScale.Controls.Add(label11);
            panelPhaseScale.Controls.Add(label12);
            panelPhaseScale.Controls.Add(label13);
            panelPhaseScale.Controls.Add(label10);
            panelPhaseScale.Name = "panelPhaseScale";
            toolTip.SetToolTip(panelPhaseScale, resources.GetString("panelPhaseScale.ToolTip"));
            // 
            // label24
            // 
            resources.ApplyResources(label24, "label24");
            label24.Name = "label24";
            toolTip.SetToolTip(label24, resources.GetString("label24.ToolTip"));
            // 
            // label23
            // 
            resources.ApplyResources(label23, "label23");
            label23.Name = "label23";
            toolTip.SetToolTip(label23, resources.GetString("label23.ToolTip"));
            // 
            // label22
            // 
            resources.ApplyResources(label22, "label22");
            label22.Name = "label22";
            toolTip.SetToolTip(label22, resources.GetString("label22.ToolTip"));
            // 
            // label21
            // 
            resources.ApplyResources(label21, "label21");
            label21.Name = "label21";
            toolTip.SetToolTip(label21, resources.GetString("label21.ToolTip"));
            // 
            // label20
            // 
            resources.ApplyResources(label20, "label20");
            label20.Name = "label20";
            toolTip.SetToolTip(label20, resources.GetString("label20.ToolTip"));
            // 
            // label19
            // 
            resources.ApplyResources(label19, "label19");
            label19.Name = "label19";
            toolTip.SetToolTip(label19, resources.GetString("label19.ToolTip"));
            // 
            // label18
            // 
            resources.ApplyResources(label18, "label18");
            label18.Name = "label18";
            toolTip.SetToolTip(label18, resources.GetString("label18.ToolTip"));
            // 
            // pictureBoxPhaseScale
            // 
            resources.ApplyResources(pictureBoxPhaseScale, "pictureBoxPhaseScale");
            pictureBoxPhaseScale.Name = "pictureBoxPhaseScale";
            pictureBoxPhaseScale.TabStop = false;
            toolTip.SetToolTip(pictureBoxPhaseScale, resources.GetString("pictureBoxPhaseScale.ToolTip"));
            // 
            // label17
            // 
            resources.ApplyResources(label17, "label17");
            label17.Name = "label17";
            toolTip.SetToolTip(label17, resources.GetString("label17.ToolTip"));
            // 
            // label16
            // 
            resources.ApplyResources(label16, "label16");
            label16.Name = "label16";
            toolTip.SetToolTip(label16, resources.GetString("label16.ToolTip"));
            // 
            // label15
            // 
            resources.ApplyResources(label15, "label15");
            label15.Name = "label15";
            toolTip.SetToolTip(label15, resources.GetString("label15.ToolTip"));
            // 
            // label14
            // 
            resources.ApplyResources(label14, "label14");
            label14.Name = "label14";
            toolTip.SetToolTip(label14, resources.GetString("label14.ToolTip"));
            // 
            // label11
            // 
            resources.ApplyResources(label11, "label11");
            label11.Name = "label11";
            toolTip.SetToolTip(label11, resources.GetString("label11.ToolTip"));
            // 
            // label12
            // 
            resources.ApplyResources(label12, "label12");
            label12.Name = "label12";
            toolTip.SetToolTip(label12, resources.GetString("label12.ToolTip"));
            // 
            // label13
            // 
            resources.ApplyResources(label13, "label13");
            label13.Name = "label13";
            toolTip.SetToolTip(label13, resources.GetString("label13.ToolTip"));
            // 
            // label10
            // 
            resources.ApplyResources(label10, "label10");
            label10.Name = "label10";
            toolTip.SetToolTip(label10, resources.GetString("label10.ToolTip"));
            // 
            // radioButtonPotentialModeRealAndImag
            // 
            resources.ApplyResources(radioButtonPotentialModeRealAndImag, "radioButtonPotentialModeRealAndImag");
            radioButtonPotentialModeRealAndImag.Name = "radioButtonPotentialModeRealAndImag";
            toolTip.SetToolTip(radioButtonPotentialModeRealAndImag, resources.GetString("radioButtonPotentialModeRealAndImag.ToolTip"));
            radioButtonPotentialModeRealAndImag.UseVisualStyleBackColor = true;
            // 
            // flowLayoutPanelRealAndImaiginary
            // 
            resources.ApplyResources(flowLayoutPanelRealAndImaiginary, "flowLayoutPanelRealAndImaiginary");
            flowLayoutPanelRealAndImaiginary.Controls.Add(radioButtonPotentialShowRealAndImag);
            flowLayoutPanelRealAndImaiginary.Controls.Add(radioButtonPotentialShowReal);
            flowLayoutPanelRealAndImaiginary.Controls.Add(radioButtonPotentialShowImag);
            flowLayoutPanelRealAndImaiginary.Name = "flowLayoutPanelRealAndImaiginary";
            toolTip.SetToolTip(flowLayoutPanelRealAndImaiginary, resources.GetString("flowLayoutPanelRealAndImaiginary.ToolTip"));
            // 
            // radioButtonPotentialShowRealAndImag
            // 
            resources.ApplyResources(radioButtonPotentialShowRealAndImag, "radioButtonPotentialShowRealAndImag");
            radioButtonPotentialShowRealAndImag.Checked = true;
            radioButtonPotentialShowRealAndImag.Name = "radioButtonPotentialShowRealAndImag";
            radioButtonPotentialShowRealAndImag.TabStop = true;
            toolTip.SetToolTip(radioButtonPotentialShowRealAndImag, resources.GetString("radioButtonPotentialShowRealAndImag.ToolTip"));
            radioButtonPotentialShowRealAndImag.UseVisualStyleBackColor = true;
            radioButtonPotentialShowRealAndImag.CheckedChanged += DisplaySelection_Changed; // 261105Cl 追加: 表示の選択を変えたら描き直す
            // 
            // radioButtonPotentialShowReal
            // 
            resources.ApplyResources(radioButtonPotentialShowReal, "radioButtonPotentialShowReal");
            radioButtonPotentialShowReal.Name = "radioButtonPotentialShowReal";
            toolTip.SetToolTip(radioButtonPotentialShowReal, resources.GetString("radioButtonPotentialShowReal.ToolTip"));
            radioButtonPotentialShowReal.UseVisualStyleBackColor = true;
            radioButtonPotentialShowReal.CheckedChanged += DisplaySelection_Changed; // 261105Cl 追加: 表示の選択を変えたら描き直す
            // 
            // radioButtonPotentialShowImag
            // 
            resources.ApplyResources(radioButtonPotentialShowImag, "radioButtonPotentialShowImag");
            radioButtonPotentialShowImag.Name = "radioButtonPotentialShowImag";
            toolTip.SetToolTip(radioButtonPotentialShowImag, resources.GetString("radioButtonPotentialShowImag.ToolTip"));
            radioButtonPotentialShowImag.UseVisualStyleBackColor = true;
            radioButtonPotentialShowImag.CheckedChanged += DisplaySelection_Changed; // 261105Cl 追加: 表示の選択を変えたら描き直す
            // 
            // checkBoxPotentialUgPrime
            // 
            resources.ApplyResources(checkBoxPotentialUgPrime, "checkBoxPotentialUgPrime");
            checkBoxPotentialUgPrime.Checked = true;
            checkBoxPotentialUgPrime.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxPotentialUgPrime.Name = "checkBoxPotentialUgPrime";
            toolTip.SetToolTip(checkBoxPotentialUgPrime, resources.GetString("checkBoxPotentialUgPrime.ToolTip"));
            checkBoxPotentialUgPrime.UseVisualStyleBackColor = true;
            checkBoxPotentialUgPrime.CheckedChanged += DisplaySelection_Changed; // 261105Cl 追加: 表示の選択を変えたら描き直す
            // 
            // checkBoxPotentialUg
            // 
            resources.ApplyResources(checkBoxPotentialUg, "checkBoxPotentialUg");
            checkBoxPotentialUg.Checked = true;
            checkBoxPotentialUg.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxPotentialUg.Name = "checkBoxPotentialUg";
            toolTip.SetToolTip(checkBoxPotentialUg, resources.GetString("checkBoxPotentialUg.ToolTip"));
            checkBoxPotentialUg.UseVisualStyleBackColor = true;
            checkBoxPotentialUg.CheckedChanged += DisplaySelection_Changed; // 261105Cl 追加: 表示の選択を変えたら描き直す
            // 
            // groupBoxSTEMoption2
            // 
            resources.ApplyResources(groupBoxSTEMoption2, "groupBoxSTEMoption2");
            captureExtender.SetCapture(groupBoxSTEMoption2, true);
            groupBoxSTEMoption2.Controls.Add(flowLayoutPanel11);
            groupBoxSTEMoption2.Name = "groupBoxSTEMoption2";
            groupBoxSTEMoption2.TabStop = false;
            toolTip.SetToolTip(groupBoxSTEMoption2, resources.GetString("groupBoxSTEMoption2.ToolTip"));
            // 
            // flowLayoutPanel11
            // 
            resources.ApplyResources(flowLayoutPanel11, "flowLayoutPanel11");
            flowLayoutPanel11.Controls.Add(flowLayoutPanelStemMethod);
            flowLayoutPanel11.Controls.Add(flowLayoutPanelStemElasticLimit);
            flowLayoutPanel11.Controls.Add(labelStemForecast);
            flowLayoutPanel11.Controls.Add(labelStemStaticLattice);
            flowLayoutPanel11.Controls.Add(numericBoxSTEM_AngleResolution);
            flowLayoutPanel11.Controls.Add(labelEdxProbeGrid);
            flowLayoutPanel11.Controls.Add(numericBoxSTEM_SliceThicknessForInelastic);
            flowLayoutPanel11.Controls.Add(labelStemBasis);
            flowLayoutPanel11.Controls.Add(labelStemRingBeams);
            flowLayoutPanel11.Name = "flowLayoutPanel11";
            toolTip.SetToolTip(flowLayoutPanel11, resources.GetString("flowLayoutPanel11.ToolTip"));
            // 
            // flowLayoutPanelStemMethod
            // 
            resources.ApplyResources(flowLayoutPanelStemMethod, "flowLayoutPanelStemMethod");
            flowLayoutPanelStemMethod.Controls.Add(labelStemMethod);
            flowLayoutPanelStemMethod.Controls.Add(comboBoxStemMethod);
            flowLayoutPanelStemMethod.Controls.Add(labelStemHolzLayers);
            flowLayoutPanelStemMethod.Controls.Add(comboBoxStemHolzLayers);
            flowLayoutPanelStemMethod.Name = "flowLayoutPanelStemMethod";
            // 
            // labelStemMethod
            // 
            resources.ApplyResources(labelStemMethod, "labelStemMethod");
            labelStemMethod.Name = "labelStemMethod";
            toolTip.SetToolTip(labelStemMethod, resources.GetString("labelStemMethod.ToolTip"));
            // 
            // comboBoxStemMethod
            // 
            resources.ApplyResources(comboBoxStemMethod, "comboBoxStemMethod");
            comboBoxStemMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxStemMethod.FormattingEnabled = true;
            comboBoxStemMethod.Items.AddRange(new object[] { resources.GetString("comboBoxStemMethod.Items"), resources.GetString("comboBoxStemMethod.Items1"), resources.GetString("comboBoxStemMethod.Items2") });
            comboBoxStemMethod.Name = "comboBoxStemMethod";
            toolTip.SetToolTip(comboBoxStemMethod, resources.GetString("comboBoxStemMethod.ToolTip"));
            comboBoxStemMethod.SelectedIndexChanged += StemMethod_Changed;
            // 
            // labelStemHolzLayers
            // 
            resources.ApplyResources(labelStemHolzLayers, "labelStemHolzLayers");
            labelStemHolzLayers.Name = "labelStemHolzLayers";
            toolTip.SetToolTip(labelStemHolzLayers, resources.GetString("labelStemHolzLayers.ToolTip"));
            // 
            // comboBoxStemHolzLayers
            // 
            resources.ApplyResources(comboBoxStemHolzLayers, "comboBoxStemHolzLayers");
            comboBoxStemHolzLayers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxStemHolzLayers.FormattingEnabled = true;
            comboBoxStemHolzLayers.Items.AddRange(new object[] { resources.GetString("comboBoxStemHolzLayers.Items"), resources.GetString("comboBoxStemHolzLayers.Items1"), resources.GetString("comboBoxStemHolzLayers.Items2"), resources.GetString("comboBoxStemHolzLayers.Items3"), resources.GetString("comboBoxStemHolzLayers.Items4"), resources.GetString("comboBoxStemHolzLayers.Items5"), resources.GetString("comboBoxStemHolzLayers.Items6"), resources.GetString("comboBoxStemHolzLayers.Items7"), resources.GetString("comboBoxStemHolzLayers.Items8"), resources.GetString("comboBoxStemHolzLayers.Items9") });
            comboBoxStemHolzLayers.Name = "comboBoxStemHolzLayers";
            toolTip.SetToolTip(comboBoxStemHolzLayers, resources.GetString("comboBoxStemHolzLayers.ToolTip"));
            comboBoxStemHolzLayers.SelectedIndexChanged += StemMethod_Changed;
            // 
            // flowLayoutPanelStemElasticLimit
            // 
            resources.ApplyResources(flowLayoutPanelStemElasticLimit, "flowLayoutPanelStemElasticLimit");
            flowLayoutPanelStemElasticLimit.Controls.Add(numericBoxStemElasticLimit);
            flowLayoutPanelStemElasticLimit.Controls.Add(checkBoxStemElasticLimitAuto);
            flowLayoutPanelStemElasticLimit.Name = "flowLayoutPanelStemElasticLimit";
            // 
            // numericBoxStemElasticLimit
            // 
            resources.ApplyResources(numericBoxStemElasticLimit, "numericBoxStemElasticLimit");
            numericBoxStemElasticLimit.BackColor = System.Drawing.SystemColors.Control;
            numericBoxStemElasticLimit.DecimalPlaces = 1;
            numericBoxStemElasticLimit.Maximum = 523D;
            numericBoxStemElasticLimit.Minimum = 1D;
            numericBoxStemElasticLimit.Name = "numericBoxStemElasticLimit";
            numericBoxStemElasticLimit.ReadOnly = true;
            numericBoxStemElasticLimit.ShowUpDown = true;
            numericBoxStemElasticLimit.SmartIncrement = true;
            toolTip.SetToolTip(numericBoxStemElasticLimit, resources.GetString("numericBoxStemElasticLimit.ToolTip"));
            numericBoxStemElasticLimit.Value = 75D;
            numericBoxStemElasticLimit.ValueBoxWidth = 40;
            numericBoxStemElasticLimit.ValueFontSize = 9F;
            numericBoxStemElasticLimit.ValueChanged += StemElasticLimit_Changed;
            // 
            // checkBoxStemElasticLimitAuto
            // 
            resources.ApplyResources(checkBoxStemElasticLimitAuto, "checkBoxStemElasticLimitAuto");
            checkBoxStemElasticLimitAuto.Checked = true;
            checkBoxStemElasticLimitAuto.CheckState = System.Windows.Forms.CheckState.Checked;
            checkBoxStemElasticLimitAuto.Name = "checkBoxStemElasticLimitAuto";
            toolTip.SetToolTip(checkBoxStemElasticLimitAuto, resources.GetString("checkBoxStemElasticLimitAuto.ToolTip"));
            checkBoxStemElasticLimitAuto.UseVisualStyleBackColor = true;
            checkBoxStemElasticLimitAuto.CheckedChanged += StemElasticLimit_Changed;
            // 
            // labelStemForecast
            // 
            resources.ApplyResources(labelStemForecast, "labelStemForecast");
            labelStemForecast.Name = "labelStemForecast";
            toolTip.SetToolTip(labelStemForecast, resources.GetString("labelStemForecast.ToolTip"));
            // 
            // labelStemStaticLattice
            // 
            resources.ApplyResources(labelStemStaticLattice, "labelStemStaticLattice");
            labelStemStaticLattice.ForeColor = System.Drawing.Color.DarkOrange;
            labelStemStaticLattice.Name = "labelStemStaticLattice";
            toolTip.SetToolTip(labelStemStaticLattice, resources.GetString("labelStemStaticLattice.ToolTip"));
            // 
            // numericBoxSTEM_AngleResolution
            // 
            resources.ApplyResources(numericBoxSTEM_AngleResolution, "numericBoxSTEM_AngleResolution");
            numericBoxSTEM_AngleResolution.BackColor = System.Drawing.SystemColors.Control;
            numericBoxSTEM_AngleResolution.DecimalPlaces = 3;
            numericBoxSTEM_AngleResolution.Maximum = 1D;
            numericBoxSTEM_AngleResolution.Minimum = 0.001D;
            numericBoxSTEM_AngleResolution.Name = "numericBoxSTEM_AngleResolution";
            numericBoxSTEM_AngleResolution.ShowUpDown = true;
            numericBoxSTEM_AngleResolution.SmartIncrement = true;
            toolTip.SetToolTip(numericBoxSTEM_AngleResolution, resources.GetString("numericBoxSTEM_AngleResolution.ToolTip"));
            numericBoxSTEM_AngleResolution.Value = 0.4D;
            numericBoxSTEM_AngleResolution.ValueBoxWidth = 36;
            numericBoxSTEM_AngleResolution.ValueFontSize = 9F;
            numericBoxSTEM_AngleResolution.ValueChanged += NumericBoxSTEM_AngleResolution_ValueChanged;
            // 
            // labelEdxProbeGrid
            // 
            resources.ApplyResources(labelEdxProbeGrid, "labelEdxProbeGrid");
            labelEdxProbeGrid.Name = "labelEdxProbeGrid";
            toolTip.SetToolTip(labelEdxProbeGrid, resources.GetString("labelEdxProbeGrid.ToolTip"));
            // 
            // numericBoxSTEM_SliceThicknessForInelastic
            // 
            resources.ApplyResources(numericBoxSTEM_SliceThicknessForInelastic, "numericBoxSTEM_SliceThicknessForInelastic");
            numericBoxSTEM_SliceThicknessForInelastic.BackColor = System.Drawing.SystemColors.Control;
            numericBoxSTEM_SliceThicknessForInelastic.DecimalPlaces = 1;
            numericBoxSTEM_SliceThicknessForInelastic.Maximum = 10D;
            numericBoxSTEM_SliceThicknessForInelastic.Minimum = 0.1D;
            numericBoxSTEM_SliceThicknessForInelastic.Name = "numericBoxSTEM_SliceThicknessForInelastic";
            numericBoxSTEM_SliceThicknessForInelastic.ShowUpDown = true;
            numericBoxSTEM_SliceThicknessForInelastic.SmartIncrement = true;
            toolTip.SetToolTip(numericBoxSTEM_SliceThicknessForInelastic, resources.GetString("numericBoxSTEM_SliceThicknessForInelastic.ToolTip"));
            numericBoxSTEM_SliceThicknessForInelastic.Value = 1D;
            numericBoxSTEM_SliceThicknessForInelastic.ValueBoxWidth = 36;
            numericBoxSTEM_SliceThicknessForInelastic.ValueFontSize = 9F;
            //
            // labelStemBasis
            //
            resources.ApplyResources(labelStemBasis, "labelStemBasis");
            labelStemBasis.Name = "labelStemBasis";
            //
            // labelStemRingBeams
            //
            resources.ApplyResources(labelStemRingBeams, "labelStemRingBeams");
            labelStemRingBeams.Name = "labelStemRingBeams";
            //
            // groupBoxHREMoption2
            // 
            resources.ApplyResources(groupBoxHREMoption2, "groupBoxHREMoption2");
            captureExtender.SetCapture(groupBoxHREMoption2, true);
            groupBoxHREMoption2.Controls.Add(flowLayoutPanel10);
            groupBoxHREMoption2.Name = "groupBoxHREMoption2";
            groupBoxHREMoption2.TabStop = false;
            toolTip.SetToolTip(groupBoxHREMoption2, resources.GetString("groupBoxHREMoption2.ToolTip"));
            // 
            // flowLayoutPanel10
            // 
            resources.ApplyResources(flowLayoutPanel10, "flowLayoutPanel10");
            flowLayoutPanel10.Controls.Add(radioButtonModeQuasiCoherent);
            flowLayoutPanel10.Controls.Add(radioButtonModeTransmissionCrossCoefficient);
            flowLayoutPanel10.Name = "flowLayoutPanel10";
            toolTip.SetToolTip(flowLayoutPanel10, resources.GetString("flowLayoutPanel10.ToolTip"));
            // 
            // radioButtonModeQuasiCoherent
            // 
            resources.ApplyResources(radioButtonModeQuasiCoherent, "radioButtonModeQuasiCoherent");
            radioButtonModeQuasiCoherent.Checked = true;
            radioButtonModeQuasiCoherent.Name = "radioButtonModeQuasiCoherent";
            radioButtonModeQuasiCoherent.TabStop = true;
            toolTip.SetToolTip(radioButtonModeQuasiCoherent, resources.GetString("radioButtonModeQuasiCoherent.ToolTip"));
            radioButtonModeQuasiCoherent.UseVisualStyleBackColor = true;
            // 
            // radioButtonModeTransmissionCrossCoefficient
            // 
            resources.ApplyResources(radioButtonModeTransmissionCrossCoefficient, "radioButtonModeTransmissionCrossCoefficient");
            radioButtonModeTransmissionCrossCoefficient.Name = "radioButtonModeTransmissionCrossCoefficient";
            toolTip.SetToolTip(radioButtonModeTransmissionCrossCoefficient, resources.GetString("radioButtonModeTransmissionCrossCoefficient.ToolTip"));
            radioButtonModeTransmissionCrossCoefficient.UseVisualStyleBackColor = true;
            // 
            // panelImageProperties
            // 
            resources.ApplyResources(panelImageProperties, "panelImageProperties");
            panelImageProperties.Controls.Add(groupBoxImageProperty);
            panelImageProperties.Controls.Add(panel8);
            panelImageProperties.Controls.Add(groupBoxDiffractedWaves);
            panelImageProperties.Name = "panelImageProperties";
            toolTip.SetToolTip(panelImageProperties, resources.GetString("panelImageProperties.ToolTip"));
            // 
            // groupBoxImageProperty
            // 
            resources.ApplyResources(groupBoxImageProperty, "groupBoxImageProperty");
            captureExtender.SetCapture(groupBoxImageProperty, true);
            groupBoxImageProperty.Controls.Add(numericBoxResolution);
            groupBoxImageProperty.Controls.Add(sizeControl1);
            groupBoxImageProperty.Name = "groupBoxImageProperty";
            groupBoxImageProperty.TabStop = false;
            toolTip.SetToolTip(groupBoxImageProperty, resources.GetString("groupBoxImageProperty.ToolTip"));
            // 
            // numericBoxResolution
            // 
            resources.ApplyResources(numericBoxResolution, "numericBoxResolution");
            numericBoxResolution.BackColor = System.Drawing.SystemColors.Control;
            numericBoxResolution.DecimalPlaces = 3;
            numericBoxResolution.Maximum = 100D;
            numericBoxResolution.Minimum = 0.01D;
            numericBoxResolution.Name = "numericBoxResolution";
            numericBoxResolution.ShowUpDown = true;
            numericBoxResolution.SmartIncrement = true;
            toolTip.SetToolTip(numericBoxResolution, resources.GetString("numericBoxResolution.ToolTip"));
            numericBoxResolution.Value = 2D;
            numericBoxResolution.ValueBoxWidth = 45;
            numericBoxResolution.ValueFontSize = 9F;
            // 
            // sizeControl1
            // 
            resources.ApplyResources(sizeControl1, "sizeControl1");
            sizeControl1.Maximum = 2048;
            sizeControl1.Minimum = 8;
            sizeControl1.Name = "sizeControl1";
            toolTip.SetToolTip(sizeControl1, resources.GetString("sizeControl1.ToolTip"));
            sizeControl1.Value = new System.Drawing.Size(512, 512);
            sizeControl1.ValueBoxWidth = 52;
            sizeControl1.ValueFontSize = 9F;
            // 
            // panel8
            // 
            resources.ApplyResources(panel8, "panel8");
            panel8.Name = "panel8";
            toolTip.SetToolTip(panel8, resources.GetString("panel8.ToolTip"));
            // 
            // groupBoxDiffractedWaves
            // 
            resources.ApplyResources(groupBoxDiffractedWaves, "groupBoxDiffractedWaves");
            captureExtender.SetCapture(groupBoxDiffractedWaves, true);
            groupBoxDiffractedWaves.Controls.Add(numericBoxNumOfBlochWave);
            groupBoxDiffractedWaves.Name = "groupBoxDiffractedWaves";
            groupBoxDiffractedWaves.TabStop = false;
            toolTip.SetToolTip(groupBoxDiffractedWaves, resources.GetString("groupBoxDiffractedWaves.ToolTip"));
            // 
            // numericBoxNumOfBlochWave
            // 
            resources.ApplyResources(numericBoxNumOfBlochWave, "numericBoxNumOfBlochWave");
            numericBoxNumOfBlochWave.BackColor = System.Drawing.SystemColors.Control;
            numericBoxNumOfBlochWave.DecimalPlaces = 0;
            numericBoxNumOfBlochWave.Maximum = 1024D;
            numericBoxNumOfBlochWave.Minimum = 2D;
            numericBoxNumOfBlochWave.Name = "numericBoxNumOfBlochWave";
            numericBoxNumOfBlochWave.ShowUpDown = true;
            numericBoxNumOfBlochWave.SmartIncrement = true;
            toolTip.SetToolTip(numericBoxNumOfBlochWave, resources.GetString("numericBoxNumOfBlochWave.ToolTip"));
            numericBoxNumOfBlochWave.Value = 80D;
            numericBoxNumOfBlochWave.ValueBoxWidth = 36;
            numericBoxNumOfBlochWave.ValueFontSize = 9F;
            numericBoxNumOfBlochWave.ValueChanged += NumericBoxNumOfBlochWave_ValueChanged;
            // 
            // groupBoxOpticalProperty
            // 
            resources.ApplyResources(groupBoxOpticalProperty, "groupBoxOpticalProperty");
            groupBoxOpticalProperty.Controls.Add(groupBoxSTEMoption1);
            groupBoxOpticalProperty.Controls.Add(groupBoxHREMoption1);
            groupBoxOpticalProperty.Controls.Add(groupBoxTEMConditions);
            groupBoxOpticalProperty.Name = "groupBoxOpticalProperty";
            groupBoxOpticalProperty.TabStop = false;
            toolTip.SetToolTip(groupBoxOpticalProperty, resources.GetString("groupBoxOpticalProperty.ToolTip"));
            // 
            // groupBoxSTEMoption1
            // 
            resources.ApplyResources(groupBoxSTEMoption1, "groupBoxSTEMoption1");
            captureExtender.SetCapture(groupBoxSTEMoption1, true);
            groupBoxSTEMoption1.ContextMenuStrip = contextMenuStripSTEM;
            groupBoxSTEMoption1.Controls.Add(groupBoxSTEMoption4);
            groupBoxSTEMoption1.Controls.Add(groupBox1);
            groupBoxSTEMoption1.Controls.Add(numericBoxSTEM_EffectiveSourceSize);
            groupBoxSTEMoption1.Controls.Add(flowLayoutPanelConvergenceRadius);
            groupBoxSTEMoption1.Name = "groupBoxSTEMoption1";
            groupBoxSTEMoption1.TabStop = false;
            toolTip.SetToolTip(groupBoxSTEMoption1, resources.GetString("groupBoxSTEMoption1.ToolTip"));
            // 
            // contextMenuStripSTEM
            // 
            resources.ApplyResources(contextMenuStripSTEM, "contextMenuStripSTEM");
            contextMenuStripSTEM.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { typicalBF02MradToolStripMenuItem, typicalABF1224MradToolStripMenuItem, typicalLAADF2560MradToolStripMenuItem, typicalHAADF80250MradToolStripMenuItem });
            contextMenuStripSTEM.Name = "contextMenuStripSTEM";
            toolTip.SetToolTip(contextMenuStripSTEM, resources.GetString("contextMenuStripSTEM.ToolTip"));
            // 
            // typicalBF02MradToolStripMenuItem
            // 
            resources.ApplyResources(typicalBF02MradToolStripMenuItem, "typicalBF02MradToolStripMenuItem");
            typicalBF02MradToolStripMenuItem.Name = "typicalBF02MradToolStripMenuItem";
            typicalBF02MradToolStripMenuItem.Click += typicalBF02MradToolStripMenuItem_Click;
            // 
            // typicalABF1224MradToolStripMenuItem
            // 
            resources.ApplyResources(typicalABF1224MradToolStripMenuItem, "typicalABF1224MradToolStripMenuItem");
            typicalABF1224MradToolStripMenuItem.Name = "typicalABF1224MradToolStripMenuItem";
            typicalABF1224MradToolStripMenuItem.Click += typicalABF1224MradToolStripMenuItem_Click;
            // 
            // typicalLAADF2560MradToolStripMenuItem
            // 
            resources.ApplyResources(typicalLAADF2560MradToolStripMenuItem, "typicalLAADF2560MradToolStripMenuItem");
            typicalLAADF2560MradToolStripMenuItem.Name = "typicalLAADF2560MradToolStripMenuItem";
            typicalLAADF2560MradToolStripMenuItem.Click += typicalLAADF2560MradToolStripMenuItem_Click;
            // 
            // typicalHAADF80250MradToolStripMenuItem
            // 
            resources.ApplyResources(typicalHAADF80250MradToolStripMenuItem, "typicalHAADF80250MradToolStripMenuItem");
            typicalHAADF80250MradToolStripMenuItem.Name = "typicalHAADF80250MradToolStripMenuItem";
            typicalHAADF80250MradToolStripMenuItem.Click += typicalHAADF80250MradToolStripMenuItem_Click;
            // 
            // groupBoxSTEMoption4
            // 
            resources.ApplyResources(groupBoxSTEMoption4, "groupBoxSTEMoption4");
            captureExtender.SetCapture(groupBoxSTEMoption4, true);
            groupBoxSTEMoption4.Controls.Add(flowLayoutPanelEdxDetector);
            groupBoxSTEMoption4.Controls.Add(labelEdxSummary);
            groupBoxSTEMoption4.Controls.Add(flowLayoutPanel13);
            groupBoxSTEMoption4.Name = "groupBoxSTEMoption4";
            groupBoxSTEMoption4.TabStop = false;
            toolTip.SetToolTip(groupBoxSTEMoption4, resources.GetString("groupBoxSTEMoption4.ToolTip"));
            // 
            // flowLayoutPanelEdxDetector
            // 
            resources.ApplyResources(flowLayoutPanelEdxDetector, "flowLayoutPanelEdxDetector");
            flowLayoutPanelEdxDetector.Controls.Add(numericBoxEdxTakeOffAngle);
            flowLayoutPanelEdxDetector.Controls.Add(flowLayoutPanel9);
            flowLayoutPanelEdxDetector.Name = "flowLayoutPanelEdxDetector";
            toolTip.SetToolTip(flowLayoutPanelEdxDetector, resources.GetString("flowLayoutPanelEdxDetector.ToolTip"));
            // 
            // numericBoxEdxTakeOffAngle
            // 
            resources.ApplyResources(numericBoxEdxTakeOffAngle, "numericBoxEdxTakeOffAngle");
            numericBoxEdxTakeOffAngle.BackColor = System.Drawing.SystemColors.Control;
            numericBoxEdxTakeOffAngle.DecimalPlaces = 1;
            numericBoxEdxTakeOffAngle.Maximum = 89D;
            numericBoxEdxTakeOffAngle.Minimum = 1D;
            numericBoxEdxTakeOffAngle.Name = "numericBoxEdxTakeOffAngle";
            numericBoxEdxTakeOffAngle.ShowUpDown = true;
            numericBoxEdxTakeOffAngle.SmartIncrement = true;
            toolTip.SetToolTip(numericBoxEdxTakeOffAngle, resources.GetString("numericBoxEdxTakeOffAngle.ToolTip"));
            numericBoxEdxTakeOffAngle.Value = 30D;
            numericBoxEdxTakeOffAngle.ValueBoxWidth = 36;
            numericBoxEdxTakeOffAngle.ValueFontSize = 9F;
            // 
            // flowLayoutPanel9
            // 
            resources.ApplyResources(flowLayoutPanel9, "flowLayoutPanel9");
            flowLayoutPanel9.Controls.Add(labelEdxDetectorWindow);
            flowLayoutPanel9.Controls.Add(comboBoxEdxDetectorWindow);
            flowLayoutPanel9.Name = "flowLayoutPanel9";
            toolTip.SetToolTip(flowLayoutPanel9, resources.GetString("flowLayoutPanel9.ToolTip"));
            // 
            // labelEdxDetectorWindow
            // 
            resources.ApplyResources(labelEdxDetectorWindow, "labelEdxDetectorWindow");
            labelEdxDetectorWindow.Name = "labelEdxDetectorWindow";
            toolTip.SetToolTip(labelEdxDetectorWindow, resources.GetString("labelEdxDetectorWindow.ToolTip"));
            // 
            // comboBoxEdxDetectorWindow
            // 
            resources.ApplyResources(comboBoxEdxDetectorWindow, "comboBoxEdxDetectorWindow");
            comboBoxEdxDetectorWindow.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            comboBoxEdxDetectorWindow.FormattingEnabled = true;
            comboBoxEdxDetectorWindow.Items.AddRange(new object[] { resources.GetString("comboBoxEdxDetectorWindow.Items"), resources.GetString("comboBoxEdxDetectorWindow.Items1"), resources.GetString("comboBoxEdxDetectorWindow.Items2") });
            comboBoxEdxDetectorWindow.Name = "comboBoxEdxDetectorWindow";
            toolTip.SetToolTip(comboBoxEdxDetectorWindow, resources.GetString("comboBoxEdxDetectorWindow.ToolTip"));
            // 
            // labelEdxSummary
            // 
            resources.ApplyResources(labelEdxSummary, "labelEdxSummary");
            labelEdxSummary.Name = "labelEdxSummary";
            toolTip.SetToolTip(labelEdxSummary, resources.GetString("labelEdxSummary.ToolTip"));
            // 
            // flowLayoutPanel13
            // 
            resources.ApplyResources(flowLayoutPanel13, "flowLayoutPanel13");
            flowLayoutPanel13.Controls.Add(checkBoxCalculateEdx);
            flowLayoutPanel13.Controls.Add(checkBoxEdxSelfAbsorption);
            flowLayoutPanel13.Controls.Add(checkBoxEdxLineSeries);
            flowLayoutPanel13.Name = "flowLayoutPanel13";
            toolTip.SetToolTip(flowLayoutPanel13, resources.GetString("flowLayoutPanel13.ToolTip"));
            // 
            // checkBoxCalculateEdx
            // 
            resources.ApplyResources(checkBoxCalculateEdx, "checkBoxCalculateEdx");
            checkBoxCalculateEdx.Name = "checkBoxCalculateEdx";
            toolTip.SetToolTip(checkBoxCalculateEdx, resources.GetString("checkBoxCalculateEdx.ToolTip"));
            checkBoxCalculateEdx.UseVisualStyleBackColor = true;
            checkBoxCalculateEdx.CheckedChanged += CheckBoxCalculateEdx_CheckedChanged;
            // 
            // checkBoxEdxSelfAbsorption
            // 
            resources.ApplyResources(checkBoxEdxSelfAbsorption, "checkBoxEdxSelfAbsorption");
            checkBoxEdxSelfAbsorption.Name = "checkBoxEdxSelfAbsorption";
            toolTip.SetToolTip(checkBoxEdxSelfAbsorption, resources.GetString("checkBoxEdxSelfAbsorption.ToolTip"));
            checkBoxEdxSelfAbsorption.UseVisualStyleBackColor = true;
            //
            // checkBoxEdxLineSeries
            //
            resources.ApplyResources(checkBoxEdxLineSeries, "checkBoxEdxLineSeries");
            checkBoxEdxLineSeries.Name = "checkBoxEdxLineSeries";
            toolTip.SetToolTip(checkBoxEdxLineSeries, resources.GetString("checkBoxEdxLineSeries.ToolTip"));
            checkBoxEdxLineSeries.UseVisualStyleBackColor = true;
            checkBoxEdxLineSeries.CheckedChanged += CheckBoxEdxLineSeries_CheckedChanged;
            //
            // groupBox1
            //
            resources.ApplyResources(groupBox1, "groupBox1");
            groupBox1.Controls.Add(flowLayoutPanelOuterRadius);
            groupBox1.Controls.Add(flowLayoutPanelInnerRadius);
            groupBox1.Name = "groupBox1";
            groupBox1.TabStop = false;
            toolTip.SetToolTip(groupBox1, resources.GetString("groupBox1.ToolTip"));
            // 
            // flowLayoutPanelOuterRadius
            // 
            resources.ApplyResources(flowLayoutPanelOuterRadius, "flowLayoutPanelOuterRadius");
            flowLayoutPanelOuterRadius.Controls.Add(numericBoxSTEM_DetectorOuterAngle);
            flowLayoutPanelOuterRadius.Controls.Add(textBoxOuterRadius);
            flowLayoutPanelOuterRadius.Controls.Add(label38);
            flowLayoutPanelOuterRadius.Name = "flowLayoutPanelOuterRadius";
            toolTip.SetToolTip(flowLayoutPanelOuterRadius, resources.GetString("flowLayoutPanelOuterRadius.ToolTip"));
            // 
            // numericBoxSTEM_DetectorOuterAngle
            // 
            resources.ApplyResources(numericBoxSTEM_DetectorOuterAngle, "numericBoxSTEM_DetectorOuterAngle");
            numericBoxSTEM_DetectorOuterAngle.BackColor = System.Drawing.SystemColors.Control;
            numericBoxSTEM_DetectorOuterAngle.DecimalPlaces = 1;
            numericBoxSTEM_DetectorOuterAngle.Maximum = 1570D;
            numericBoxSTEM_DetectorOuterAngle.Minimum = 0.5D;
            numericBoxSTEM_DetectorOuterAngle.Name = "numericBoxSTEM_DetectorOuterAngle";
            numericBoxSTEM_DetectorOuterAngle.ShowUpDown = true;
            numericBoxSTEM_DetectorOuterAngle.SmartIncrement = true;
            toolTip.SetToolTip(numericBoxSTEM_DetectorOuterAngle, resources.GetString("numericBoxSTEM_DetectorOuterAngle.ToolTip"));
            numericBoxSTEM_DetectorOuterAngle.UpDown_Increment = 0.5D;
            // numericBoxSTEM_DetectorOuterAngle.Value = 20D; // 261222Cl 変更前
            numericBoxSTEM_DetectorOuterAngle.Value = 250D; // 261222Cl 変更 (作者の判断 12-22): 既定の検出器を HAADF 80–250 mrad に (収束角 10 mrad では 0–20 mrad が明視野の円盤を丸ごと含む)
            numericBoxSTEM_DetectorOuterAngle.ValueBoxWidth = 36;
            numericBoxSTEM_DetectorOuterAngle.ValueFontSize = 9F;
            numericBoxSTEM_DetectorOuterAngle.ValueChanged += numericBoxSTEM_ConvergenceAngle_ValueChanged;
            // 
            // textBoxOuterRadius
            // 
            resources.ApplyResources(textBoxOuterRadius, "textBoxOuterRadius");
            textBoxOuterRadius.BackColor = System.Drawing.SystemColors.InactiveCaption;
            textBoxOuterRadius.ForeColor = System.Drawing.Color.DimGray;
            textBoxOuterRadius.Name = "textBoxOuterRadius";
            textBoxOuterRadius.ReadOnly = true;
            toolTip.SetToolTip(textBoxOuterRadius, resources.GetString("textBoxOuterRadius.ToolTip"));
            // 
            // label38
            // 
            resources.ApplyResources(label38, "label38");
            label38.ForeColor = System.Drawing.Color.Black;
            label38.Name = "label38";
            toolTip.SetToolTip(label38, resources.GetString("label38.ToolTip"));
            // 
            // flowLayoutPanelInnerRadius
            // 
            resources.ApplyResources(flowLayoutPanelInnerRadius, "flowLayoutPanelInnerRadius");
            flowLayoutPanelInnerRadius.Controls.Add(numericBoxSTEM_DetectorInnerAngle);
            flowLayoutPanelInnerRadius.Controls.Add(textBoxInnerRadius);
            flowLayoutPanelInnerRadius.Controls.Add(label37);
            flowLayoutPanelInnerRadius.Name = "flowLayoutPanelInnerRadius";
            toolTip.SetToolTip(flowLayoutPanelInnerRadius, resources.GetString("flowLayoutPanelInnerRadius.ToolTip"));
            // 
            // numericBoxSTEM_DetectorInnerAngle
            // 
            resources.ApplyResources(numericBoxSTEM_DetectorInnerAngle, "numericBoxSTEM_DetectorInnerAngle");
            numericBoxSTEM_DetectorInnerAngle.BackColor = System.Drawing.SystemColors.Control;
            numericBoxSTEM_DetectorInnerAngle.DecimalPlaces = 1;
            numericBoxSTEM_DetectorInnerAngle.Maximum = 1570D;
            numericBoxSTEM_DetectorInnerAngle.Minimum = 0D;
            numericBoxSTEM_DetectorInnerAngle.Name = "numericBoxSTEM_DetectorInnerAngle";
            numericBoxSTEM_DetectorInnerAngle.ShowUpDown = true;
            numericBoxSTEM_DetectorInnerAngle.SmartIncrement = true;
            toolTip.SetToolTip(numericBoxSTEM_DetectorInnerAngle, resources.GetString("numericBoxSTEM_DetectorInnerAngle.ToolTip"));
            numericBoxSTEM_DetectorInnerAngle.UpDown_Increment = 0.5D;
            numericBoxSTEM_DetectorInnerAngle.Value = 80D; // 261222Cl 追加 (作者の判断 12-22): 既定の検出器を HAADF 80–250 mrad に (旧は 0)
            numericBoxSTEM_DetectorInnerAngle.ValueBoxWidth = 36;
            numericBoxSTEM_DetectorInnerAngle.ValueFontSize = 9F;
            numericBoxSTEM_DetectorInnerAngle.ValueChanged += numericBoxSTEM_ConvergenceAngle_ValueChanged;
            // 
            // textBoxInnerRadius
            // 
            resources.ApplyResources(textBoxInnerRadius, "textBoxInnerRadius");
            textBoxInnerRadius.BackColor = System.Drawing.SystemColors.InactiveCaption;
            textBoxInnerRadius.ForeColor = System.Drawing.Color.DimGray;
            textBoxInnerRadius.Name = "textBoxInnerRadius";
            textBoxInnerRadius.ReadOnly = true;
            toolTip.SetToolTip(textBoxInnerRadius, resources.GetString("textBoxInnerRadius.ToolTip"));
            // 
            // label37
            // 
            resources.ApplyResources(label37, "label37");
            label37.ForeColor = System.Drawing.Color.Black;
            label37.Name = "label37";
            toolTip.SetToolTip(label37, resources.GetString("label37.ToolTip"));
            // 
            // numericBoxSTEM_EffectiveSourceSize
            // 
            resources.ApplyResources(numericBoxSTEM_EffectiveSourceSize, "numericBoxSTEM_EffectiveSourceSize");
            numericBoxSTEM_EffectiveSourceSize.BackColor = System.Drawing.SystemColors.Control;
            numericBoxSTEM_EffectiveSourceSize.DecimalPlaces = 1;
            numericBoxSTEM_EffectiveSourceSize.Maximum = 1000D;
            numericBoxSTEM_EffectiveSourceSize.Minimum = 0D;
            numericBoxSTEM_EffectiveSourceSize.Name = "numericBoxSTEM_EffectiveSourceSize";
            numericBoxSTEM_EffectiveSourceSize.RestrictLimitValue = false;
            numericBoxSTEM_EffectiveSourceSize.ShowUpDown = true;
            numericBoxSTEM_EffectiveSourceSize.SmartIncrement = true;
            toolTip.SetToolTip(numericBoxSTEM_EffectiveSourceSize, resources.GetString("numericBoxSTEM_EffectiveSourceSize.ToolTip"));
            numericBoxSTEM_EffectiveSourceSize.UpDown_Increment = 0.1D;
            numericBoxSTEM_EffectiveSourceSize.Value = 20D;
            numericBoxSTEM_EffectiveSourceSize.ValueBoxWidth = 36;
            numericBoxSTEM_EffectiveSourceSize.ValueFontSize = 9F;
            numericBoxSTEM_EffectiveSourceSize.ValueChanged += NumericBoxTEMproperty_ValueChanged;
            // 
            // flowLayoutPanelConvergenceRadius
            // 
            resources.ApplyResources(flowLayoutPanelConvergenceRadius, "flowLayoutPanelConvergenceRadius");
            flowLayoutPanelConvergenceRadius.Controls.Add(numericBoxSTEM_ConvergenceAngle);
            flowLayoutPanelConvergenceRadius.Controls.Add(textBoxConvRadius);
            flowLayoutPanelConvergenceRadius.Controls.Add(label36);
            flowLayoutPanelConvergenceRadius.Name = "flowLayoutPanelConvergenceRadius";
            toolTip.SetToolTip(flowLayoutPanelConvergenceRadius, resources.GetString("flowLayoutPanelConvergenceRadius.ToolTip"));
            // 
            // numericBoxSTEM_ConvergenceAngle
            // 
            resources.ApplyResources(numericBoxSTEM_ConvergenceAngle, "numericBoxSTEM_ConvergenceAngle");
            numericBoxSTEM_ConvergenceAngle.BackColor = System.Drawing.SystemColors.Control;
            numericBoxSTEM_ConvergenceAngle.DecimalPlaces = 1;
            numericBoxSTEM_ConvergenceAngle.Maximum = 1570D;
            numericBoxSTEM_ConvergenceAngle.Minimum = 0.1D;
            numericBoxSTEM_ConvergenceAngle.Name = "numericBoxSTEM_ConvergenceAngle";
            numericBoxSTEM_ConvergenceAngle.ShowUpDown = true;
            numericBoxSTEM_ConvergenceAngle.SmartIncrement = true;
            toolTip.SetToolTip(numericBoxSTEM_ConvergenceAngle, resources.GetString("numericBoxSTEM_ConvergenceAngle.ToolTip"));
            numericBoxSTEM_ConvergenceAngle.UpDown_Increment = 0.5D;
            // numericBoxSTEM_ConvergenceAngle.Value = 25D; // 261222Cl 変更前
            numericBoxSTEM_ConvergenceAngle.Value = 10D; // 261222Cl 変更 (作者の判断 12-22): 既定の Cs 1 mm・Scherzer で 25 mrad だと、プローブが半径約 14 nm に広がり、刻み 0.4 mrad の周期 6 nm で折り返す
            numericBoxSTEM_ConvergenceAngle.ValueBoxWidth = 36;
            numericBoxSTEM_ConvergenceAngle.ValueFontSize = 9F;
            numericBoxSTEM_ConvergenceAngle.ValueChanged += numericBoxSTEM_ConvergenceAngle_ValueChanged;
            // 
            // textBoxConvRadius
            // 
            resources.ApplyResources(textBoxConvRadius, "textBoxConvRadius");
            textBoxConvRadius.BackColor = System.Drawing.SystemColors.InactiveCaption;
            textBoxConvRadius.ForeColor = System.Drawing.Color.DimGray;
            textBoxConvRadius.Name = "textBoxConvRadius";
            textBoxConvRadius.ReadOnly = true;
            toolTip.SetToolTip(textBoxConvRadius, resources.GetString("textBoxConvRadius.ToolTip"));
            // 
            // label36
            // 
            resources.ApplyResources(label36, "label36");
            label36.ForeColor = System.Drawing.Color.Black;
            label36.Name = "label36";
            toolTip.SetToolTip(label36, resources.GetString("label36.ToolTip"));
            // 
            // groupBoxHREMoption1
            // 
            resources.ApplyResources(groupBoxHREMoption1, "groupBoxHREMoption1");
            captureExtender.SetCapture(groupBoxHREMoption1, true);
            groupBoxHREMoption1.Controls.Add(flowLayoutPanelSpotCount);
            groupBoxHREMoption1.Controls.Add(flowLayoutPanel7);
            groupBoxHREMoption1.Controls.Add(flowLayoutPanel6);
            groupBoxHREMoption1.Name = "groupBoxHREMoption1";
            groupBoxHREMoption1.TabStop = false;
            toolTip.SetToolTip(groupBoxHREMoption1, resources.GetString("groupBoxHREMoption1.ToolTip"));
            // 
            // flowLayoutPanelSpotCount
            // 
            resources.ApplyResources(flowLayoutPanelSpotCount, "flowLayoutPanelSpotCount");
            flowLayoutPanelSpotCount.Controls.Add(buttonDetailsOfSpots);
            flowLayoutPanelSpotCount.Controls.Add(label8);
            flowLayoutPanelSpotCount.Name = "flowLayoutPanelSpotCount";
            toolTip.SetToolTip(flowLayoutPanelSpotCount, resources.GetString("flowLayoutPanelSpotCount.ToolTip"));
            // 
            // buttonDetailsOfSpots
            // 
            resources.ApplyResources(buttonDetailsOfSpots, "buttonDetailsOfSpots");
            buttonDetailsOfSpots.Name = "buttonDetailsOfSpots";
            toolTip.SetToolTip(buttonDetailsOfSpots, resources.GetString("buttonDetailsOfSpots.ToolTip"));
            buttonDetailsOfSpots.UseVisualStyleBackColor = true;
            buttonDetailsOfSpots.Click += ButtonDetailsOfSpots_Click;
            // 
            // label8
            // 
            resources.ApplyResources(label8, "label8");
            label8.ForeColor = System.Drawing.Color.DimGray;
            label8.Name = "label8";
            toolTip.SetToolTip(label8, resources.GetString("label8.ToolTip"));
            // 
            // flowLayoutPanel7
            // 
            resources.ApplyResources(flowLayoutPanel7, "flowLayoutPanel7");
            flowLayoutPanel7.Controls.Add(numericBoxHRTEM_ObjAperX);
            flowLayoutPanel7.Controls.Add(numericBoxHRTEM_ObjAperY);
            flowLayoutPanel7.Controls.Add(textBoxNumOfSpots);
            flowLayoutPanel7.Controls.Add(label9);
            flowLayoutPanel7.Name = "flowLayoutPanel7";
            toolTip.SetToolTip(flowLayoutPanel7, resources.GetString("flowLayoutPanel7.ToolTip"));
            // 
            // numericBoxHRTEM_ObjAperX
            // 
            resources.ApplyResources(numericBoxHRTEM_ObjAperX, "numericBoxHRTEM_ObjAperX");
            numericBoxHRTEM_ObjAperX.BackColor = System.Drawing.SystemColors.Control;
            numericBoxHRTEM_ObjAperX.DecimalPlaces = 1;
            numericBoxHRTEM_ObjAperX.Maximum = 100D;
            numericBoxHRTEM_ObjAperX.Minimum = -100D;
            numericBoxHRTEM_ObjAperX.Name = "numericBoxHRTEM_ObjAperX";
            numericBoxHRTEM_ObjAperX.ShowUpDown = true;
            numericBoxHRTEM_ObjAperX.SmartIncrement = true;
            toolTip.SetToolTip(numericBoxHRTEM_ObjAperX, resources.GetString("numericBoxHRTEM_ObjAperX.ToolTip"));
            numericBoxHRTEM_ObjAperX.UpDown_Increment = 0.5D;
            numericBoxHRTEM_ObjAperX.ValueBoxWidth = 32;
            numericBoxHRTEM_ObjAperX.ValueFontSize = 9F;
            numericBoxHRTEM_ObjAperX.ValueChanged += NumericBoxObjAperRadius_ValueChanged;
            // 
            // numericBoxHRTEM_ObjAperY
            // 
            resources.ApplyResources(numericBoxHRTEM_ObjAperY, "numericBoxHRTEM_ObjAperY");
            numericBoxHRTEM_ObjAperY.BackColor = System.Drawing.SystemColors.Control;
            numericBoxHRTEM_ObjAperY.DecimalPlaces = 1;
            numericBoxHRTEM_ObjAperY.Maximum = 100D;
            numericBoxHRTEM_ObjAperY.Minimum = -100D;
            numericBoxHRTEM_ObjAperY.Name = "numericBoxHRTEM_ObjAperY";
            numericBoxHRTEM_ObjAperY.ShowUpDown = true;
            numericBoxHRTEM_ObjAperY.SmartIncrement = true;
            toolTip.SetToolTip(numericBoxHRTEM_ObjAperY, resources.GetString("numericBoxHRTEM_ObjAperY.ToolTip"));
            numericBoxHRTEM_ObjAperY.UpDown_Increment = 0.5D;
            numericBoxHRTEM_ObjAperY.ValueBoxWidth = 32;
            numericBoxHRTEM_ObjAperY.ValueFontSize = 9F;
            numericBoxHRTEM_ObjAperY.ValueChanged += NumericBoxObjAperRadius_ValueChanged;
            // 
            // textBoxNumOfSpots
            // 
            resources.ApplyResources(textBoxNumOfSpots, "textBoxNumOfSpots");
            textBoxNumOfSpots.BackColor = System.Drawing.SystemColors.InactiveCaption;
            textBoxNumOfSpots.ForeColor = System.Drawing.Color.DimGray;
            textBoxNumOfSpots.Name = "textBoxNumOfSpots";
            textBoxNumOfSpots.ReadOnly = true;
            toolTip.SetToolTip(textBoxNumOfSpots, resources.GetString("textBoxNumOfSpots.ToolTip"));
            // 
            // label9
            // 
            resources.ApplyResources(label9, "label9");
            label9.ForeColor = System.Drawing.Color.Black;
            label9.Name = "label9";
            toolTip.SetToolTip(label9, resources.GetString("label9.ToolTip"));
            // 
            // flowLayoutPanel6
            // 
            resources.ApplyResources(flowLayoutPanel6, "flowLayoutPanel6");
            flowLayoutPanel6.Controls.Add(numericBoxObjAperRadius);
            flowLayoutPanel6.Controls.Add(checkBoxOpenAperture);
            flowLayoutPanel6.Controls.Add(flowLayoutPanelObjectiveAperture);
            flowLayoutPanel6.Name = "flowLayoutPanel6";
            toolTip.SetToolTip(flowLayoutPanel6, resources.GetString("flowLayoutPanel6.ToolTip"));
            // 
            // numericBoxObjAperRadius
            // 
            resources.ApplyResources(numericBoxObjAperRadius, "numericBoxObjAperRadius");
            numericBoxObjAperRadius.BackColor = System.Drawing.SystemColors.Control;
            numericBoxObjAperRadius.DecimalPlaces = 1;
            numericBoxObjAperRadius.Maximum = 500D;
            numericBoxObjAperRadius.Minimum = 0.5D;
            numericBoxObjAperRadius.Name = "numericBoxObjAperRadius";
            numericBoxObjAperRadius.ShowUpDown = true;
            numericBoxObjAperRadius.SmartIncrement = true;
            toolTip.SetToolTip(numericBoxObjAperRadius, resources.GetString("numericBoxObjAperRadius.ToolTip"));
            numericBoxObjAperRadius.UpDown_Increment = 0.5D;
            numericBoxObjAperRadius.Value = 12D;
            numericBoxObjAperRadius.ValueBoxWidth = 44;
            numericBoxObjAperRadius.ValueFontSize = 9F;
            numericBoxObjAperRadius.ValueChanged += NumericBoxObjAperRadius_ValueChanged;
            // 
            // checkBoxOpenAperture
            // 
            resources.ApplyResources(checkBoxOpenAperture, "checkBoxOpenAperture");
            checkBoxOpenAperture.Name = "checkBoxOpenAperture";
            toolTip.SetToolTip(checkBoxOpenAperture, resources.GetString("checkBoxOpenAperture.ToolTip"));
            checkBoxOpenAperture.UseVisualStyleBackColor = true;
            checkBoxOpenAperture.CheckedChanged += NumericBoxObjAperRadius_ValueChanged;
            // 
            // flowLayoutPanelObjectiveAperture
            // 
            resources.ApplyResources(flowLayoutPanelObjectiveAperture, "flowLayoutPanelObjectiveAperture");
            flowLayoutPanelObjectiveAperture.Controls.Add(textBoxObjAperRadius);
            flowLayoutPanelObjectiveAperture.Controls.Add(label7);
            flowLayoutPanelObjectiveAperture.Name = "flowLayoutPanelObjectiveAperture";
            toolTip.SetToolTip(flowLayoutPanelObjectiveAperture, resources.GetString("flowLayoutPanelObjectiveAperture.ToolTip"));
            // 
            // textBoxObjAperRadius
            // 
            resources.ApplyResources(textBoxObjAperRadius, "textBoxObjAperRadius");
            textBoxObjAperRadius.BackColor = System.Drawing.SystemColors.InactiveCaption;
            textBoxObjAperRadius.ForeColor = System.Drawing.Color.DimGray;
            textBoxObjAperRadius.Name = "textBoxObjAperRadius";
            textBoxObjAperRadius.ReadOnly = true;
            toolTip.SetToolTip(textBoxObjAperRadius, resources.GetString("textBoxObjAperRadius.ToolTip"));
            // 
            // label7
            // 
            resources.ApplyResources(label7, "label7");
            label7.ForeColor = System.Drawing.Color.Black;
            label7.Name = "label7";
            toolTip.SetToolTip(label7, resources.GetString("label7.ToolTip"));
            // 
            // groupBoxTEMConditions
            // 
            resources.ApplyResources(groupBoxTEMConditions, "groupBoxTEMConditions");
            captureExtender.SetCapture(groupBoxTEMConditions, true);
            groupBoxTEMConditions.ContextMenuStrip = contextMenuStripTEMcondition;
            groupBoxTEMConditions.Controls.Add(checkBoxCTF);
            groupBoxTEMConditions.Controls.Add(flowLayoutPanel5);
            groupBoxTEMConditions.Controls.Add(flowLayoutPanel4);
            groupBoxTEMConditions.Controls.Add(flowLayoutPanel3);
            groupBoxTEMConditions.Name = "groupBoxTEMConditions";
            groupBoxTEMConditions.TabStop = false;
            toolTip.SetToolTip(groupBoxTEMConditions, resources.GetString("groupBoxTEMConditions.ToolTip"));
            // 
            // contextMenuStripTEMcondition
            // 
            resources.ApplyResources(contextMenuStripTEMcondition, "contextMenuStripTEMcondition");
            contextMenuStripTEMcondition.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { setoZeroDefocusToolStripMenuItem, setoScherzerDefocusToolStripMenuItem, setAllAToolStripMenuItem, toolStripSeparator6, presets1ToolStripMenuItem, presets2ToolStripMenuItem, presets3ToolStripMenuItem, presets4ToolStripMenuItem });
            contextMenuStripTEMcondition.Name = "contextMenuStripInherentProperty";
            toolTip.SetToolTip(contextMenuStripTEMcondition, resources.GetString("contextMenuStripTEMcondition.ToolTip"));
            // 
            // setoZeroDefocusToolStripMenuItem
            // 
            resources.ApplyResources(setoZeroDefocusToolStripMenuItem, "setoZeroDefocusToolStripMenuItem");
            setoZeroDefocusToolStripMenuItem.Name = "setoZeroDefocusToolStripMenuItem";
            setoZeroDefocusToolStripMenuItem.Click += setZeroDefocusToolStripMenuItem_Click;
            // 
            // setoScherzerDefocusToolStripMenuItem
            // 
            resources.ApplyResources(setoScherzerDefocusToolStripMenuItem, "setoScherzerDefocusToolStripMenuItem");
            setoScherzerDefocusToolStripMenuItem.Name = "setoScherzerDefocusToolStripMenuItem";
            setoScherzerDefocusToolStripMenuItem.Click += setScherzerDefocusToolStripMenuItem_Click;
            // 
            // setAllAToolStripMenuItem
            // 
            resources.ApplyResources(setAllAToolStripMenuItem, "setAllAToolStripMenuItem");
            setAllAToolStripMenuItem.Name = "setAllAToolStripMenuItem";
            setAllAToolStripMenuItem.Click += zeroAllToolStripMenuItem_Click;
            // 
            // toolStripSeparator6
            // 
            resources.ApplyResources(toolStripSeparator6, "toolStripSeparator6");
            toolStripSeparator6.Name = "toolStripSeparator6";
            // 
            // presets1ToolStripMenuItem
            // 
            resources.ApplyResources(presets1ToolStripMenuItem, "presets1ToolStripMenuItem");
            presets1ToolStripMenuItem.Name = "presets1ToolStripMenuItem";
            presets1ToolStripMenuItem.Click += presets1ToolStripMenuItem_Click;
            // 
            // presets2ToolStripMenuItem
            // 
            resources.ApplyResources(presets2ToolStripMenuItem, "presets2ToolStripMenuItem");
            presets2ToolStripMenuItem.Name = "presets2ToolStripMenuItem";
            presets2ToolStripMenuItem.Click += presets2ToolStripMenuItem_Click;
            // 
            // presets3ToolStripMenuItem
            // 
            resources.ApplyResources(presets3ToolStripMenuItem, "presets3ToolStripMenuItem");
            presets3ToolStripMenuItem.Name = "presets3ToolStripMenuItem";
            presets3ToolStripMenuItem.Click += presets3ToolStripMenuItem_Click;
            // 
            // presets4ToolStripMenuItem
            // 
            resources.ApplyResources(presets4ToolStripMenuItem, "presets4ToolStripMenuItem");
            presets4ToolStripMenuItem.Name = "presets4ToolStripMenuItem";
            presets4ToolStripMenuItem.Click += presets4ToolStripMenuItem_Click;
            // 
            // checkBoxCTF
            // 
            resources.ApplyResources(checkBoxCTF, "checkBoxCTF");
            checkBoxCTF.Name = "checkBoxCTF";
            toolTip.SetToolTip(checkBoxCTF, resources.GetString("checkBoxCTF.ToolTip"));
            checkBoxCTF.UseVisualStyleBackColor = true;
            checkBoxCTF.CheckedChanged += checkBoxShowLensFunctionGraph_CheckedChanged;
            // 
            // flowLayoutPanel5
            // 
            resources.ApplyResources(flowLayoutPanel5, "flowLayoutPanel5");
            flowLayoutPanel5.Controls.Add(numericBoxCs);
            flowLayoutPanel5.Controls.Add(numericBoxCc);
            flowLayoutPanel5.Controls.Add(numericBoxHRTEM_BetaAgnle);
            flowLayoutPanel5.Name = "flowLayoutPanel5";
            toolTip.SetToolTip(flowLayoutPanel5, resources.GetString("flowLayoutPanel5.ToolTip"));
            // 
            // numericBoxCs
            // 
            resources.ApplyResources(numericBoxCs, "numericBoxCs");
            numericBoxCs.BackColor = System.Drawing.SystemColors.Control;
            numericBoxCs.DecimalPlaces = 2;
            numericBoxCs.Maximum = 20D;
            numericBoxCs.Minimum = -20D;
            numericBoxCs.Name = "numericBoxCs";
            numericBoxCs.ShowUpDown = true;
            numericBoxCs.SmartIncrement = true;
            toolTip.SetToolTip(numericBoxCs, resources.GetString("numericBoxCs.ToolTip"));
            numericBoxCs.UpDown_Increment = 0.1D;
            numericBoxCs.Value = 1D;
            numericBoxCs.ValueBoxWidth = 34;
            numericBoxCs.ValueFontSize = 9F;
            numericBoxCs.ValueChanged += NumericBoxCs_ValueChanged;
            // 
            // numericBoxCc
            // 
            resources.ApplyResources(numericBoxCc, "numericBoxCc");
            numericBoxCc.BackColor = System.Drawing.SystemColors.Control;
            numericBoxCc.DecimalPlaces = 2;
            numericBoxCc.Maximum = 10D;
            numericBoxCc.Minimum = 0D;
            numericBoxCc.Name = "numericBoxCc";
            numericBoxCc.RestrictLimitValue = false;
            numericBoxCc.ShowUpDown = true;
            numericBoxCc.SmartIncrement = true;
            toolTip.SetToolTip(numericBoxCc, resources.GetString("numericBoxCc.ToolTip"));
            numericBoxCc.UpDown_Increment = 0.1D;
            numericBoxCc.Value = 1.4D;
            numericBoxCc.ValueBoxWidth = 34;
            numericBoxCc.ValueFontSize = 9F;
            numericBoxCc.ValueChanged += NumericBoxTEMproperty_ValueChanged;
            // 
            // numericBoxHRTEM_BetaAgnle
            // 
            resources.ApplyResources(numericBoxHRTEM_BetaAgnle, "numericBoxHRTEM_BetaAgnle");
            numericBoxHRTEM_BetaAgnle.BackColor = System.Drawing.SystemColors.Control;
            numericBoxHRTEM_BetaAgnle.DecimalPlaces = 2;
            numericBoxHRTEM_BetaAgnle.Maximum = 100D;
            numericBoxHRTEM_BetaAgnle.Minimum = 0D;
            numericBoxHRTEM_BetaAgnle.Name = "numericBoxHRTEM_BetaAgnle";
            numericBoxHRTEM_BetaAgnle.ShowUpDown = true;
            numericBoxHRTEM_BetaAgnle.SmartIncrement = true;
            toolTip.SetToolTip(numericBoxHRTEM_BetaAgnle, resources.GetString("numericBoxHRTEM_BetaAgnle.ToolTip"));
            numericBoxHRTEM_BetaAgnle.UpDown_Increment = 0.05D;
            numericBoxHRTEM_BetaAgnle.ValueBoxWidth = 34;
            numericBoxHRTEM_BetaAgnle.ValueFontSize = 9F;
            numericBoxHRTEM_BetaAgnle.ValueChanged += NumericBoxTEMproperty_ValueChanged;
            // 
            // flowLayoutPanel4
            // 
            resources.ApplyResources(flowLayoutPanel4, "flowLayoutPanel4");
            flowLayoutPanel4.Controls.Add(numericBoxDefocus);
            flowLayoutPanel4.Controls.Add(flowLayoutPanelScherzer);
            flowLayoutPanel4.Name = "flowLayoutPanel4";
            toolTip.SetToolTip(flowLayoutPanel4, resources.GetString("flowLayoutPanel4.ToolTip"));
            // 
            // numericBoxDefocus
            // 
            resources.ApplyResources(numericBoxDefocus, "numericBoxDefocus");
            numericBoxDefocus.BackColor = System.Drawing.SystemColors.Control;
            numericBoxDefocus.DecimalPlaces = 2;
            numericBoxDefocus.Maximum = 1000D;
            numericBoxDefocus.Minimum = -1000D;
            numericBoxDefocus.Name = "numericBoxDefocus";
            numericBoxDefocus.ShowUpDown = true;
            numericBoxDefocus.SmartIncrement = true;
            toolTip.SetToolTip(numericBoxDefocus, resources.GetString("numericBoxDefocus.ToolTip"));
            numericBoxDefocus.Value = -57.8D;
            numericBoxDefocus.ValueBoxWidth = 50;
            numericBoxDefocus.ValueFontSize = 9F;
            numericBoxDefocus.ValueChanged += NumericBoxDefocus_ValueChanged;
            // 
            // flowLayoutPanelScherzer
            // 
            resources.ApplyResources(flowLayoutPanelScherzer, "flowLayoutPanelScherzer");
            flowLayoutPanelScherzer.Controls.Add(label3);
            flowLayoutPanelScherzer.Controls.Add(textBoxScherzer);
            flowLayoutPanelScherzer.Controls.Add(label4);
            flowLayoutPanelScherzer.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            flowLayoutPanelScherzer.Name = "flowLayoutPanelScherzer";
            toolTip.SetToolTip(flowLayoutPanelScherzer, resources.GetString("flowLayoutPanelScherzer.ToolTip"));
            // 
            // label3
            // 
            resources.ApplyResources(label3, "label3");
            label3.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            label3.Name = "label3";
            toolTip.SetToolTip(label3, resources.GetString("label3.ToolTip"));
            // 
            // textBoxScherzer
            // 
            resources.ApplyResources(textBoxScherzer, "textBoxScherzer");
            textBoxScherzer.BackColor = System.Drawing.SystemColors.InactiveCaption;
            textBoxScherzer.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            textBoxScherzer.Name = "textBoxScherzer";
            toolTip.SetToolTip(textBoxScherzer, resources.GetString("textBoxScherzer.ToolTip"));
            // 
            // label4
            // 
            resources.ApplyResources(label4, "label4");
            label4.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            label4.Name = "label4";
            toolTip.SetToolTip(label4, resources.GetString("label4.ToolTip"));
            // 
            // flowLayoutPanel3
            // 
            resources.ApplyResources(flowLayoutPanel3, "flowLayoutPanel3");
            flowLayoutPanel3.Controls.Add(numericBoxAccVol);
            flowLayoutPanel3.Controls.Add(numericBoxDeltaV);
            flowLayoutPanel3.Name = "flowLayoutPanel3";
            toolTip.SetToolTip(flowLayoutPanel3, resources.GetString("flowLayoutPanel3.ToolTip"));
            // 
            // numericBoxAccVol
            // 
            resources.ApplyResources(numericBoxAccVol, "numericBoxAccVol");
            numericBoxAccVol.BackColor = System.Drawing.SystemColors.Control;
            numericBoxAccVol.Maximum = 1000D;
            numericBoxAccVol.Minimum = 1D;
            numericBoxAccVol.Name = "numericBoxAccVol";
            numericBoxAccVol.ShowUpDown = true;
            numericBoxAccVol.SmartIncrement = true;
            toolTip.SetToolTip(numericBoxAccVol, resources.GetString("numericBoxAccVol.ToolTip"));
            numericBoxAccVol.Value = 200D;
            numericBoxAccVol.ValueBoxWidth = 38;
            numericBoxAccVol.ValueFontSize = 9F;
            numericBoxAccVol.ValueChanged += NumericBoxAccVol_ValueChanged;
            // 
            // numericBoxDeltaV
            // 
            resources.ApplyResources(numericBoxDeltaV, "numericBoxDeltaV");
            numericBoxDeltaV.BackColor = System.Drawing.SystemColors.Control;
            numericBoxDeltaV.DecimalPlaces = 2;
            numericBoxDeltaV.Maximum = 10D;
            numericBoxDeltaV.Minimum = 0D;
            numericBoxDeltaV.Name = "numericBoxDeltaV";
            numericBoxDeltaV.RestrictLimitValue = false;
            numericBoxDeltaV.ShowUpDown = true;
            numericBoxDeltaV.SmartIncrement = true;
            toolTip.SetToolTip(numericBoxDeltaV, resources.GetString("numericBoxDeltaV.ToolTip"));
            numericBoxDeltaV.UpDown_Increment = 0.1D;
            numericBoxDeltaV.Value = 0.8D;
            numericBoxDeltaV.ValueBoxWidth = 38;
            numericBoxDeltaV.ValueFontSize = 9F;
            numericBoxDeltaV.ValueChanged += NumericBoxTEMproperty_ValueChanged;
            // 
            // flowLayoutPanelModeSelection
            // 
            resources.ApplyResources(flowLayoutPanelModeSelection, "flowLayoutPanelModeSelection");
            flowLayoutPanelModeSelection.Controls.Add(groupBoxImageMode);
            flowLayoutPanelModeSelection.Controls.Add(groupBoxSampleProperty);
            flowLayoutPanelModeSelection.Name = "flowLayoutPanelModeSelection";
            toolTip.SetToolTip(flowLayoutPanelModeSelection, resources.GetString("flowLayoutPanelModeSelection.ToolTip"));
            // 
            // groupBoxImageMode
            // 
            resources.ApplyResources(groupBoxImageMode, "groupBoxImageMode");
            captureExtender.SetCapture(groupBoxImageMode, true);
            groupBoxImageMode.Controls.Add(flowLayoutPanelImageType);
            groupBoxImageMode.Name = "groupBoxImageMode";
            groupBoxImageMode.TabStop = false;
            toolTip.SetToolTip(groupBoxImageMode, resources.GetString("groupBoxImageMode.ToolTip"));
            // 
            // flowLayoutPanelImageType
            // 
            resources.ApplyResources(flowLayoutPanelImageType, "flowLayoutPanelImageType");
            flowLayoutPanelImageType.Controls.Add(radioButtonHRTEM);
            flowLayoutPanelImageType.Controls.Add(radioButtonSTEM);
            flowLayoutPanelImageType.Controls.Add(radioButtonProjectedPotential);
            flowLayoutPanelImageType.Name = "flowLayoutPanelImageType";
            toolTip.SetToolTip(flowLayoutPanelImageType, resources.GetString("flowLayoutPanelImageType.ToolTip"));
            // 
            // radioButtonHRTEM
            // 
            resources.ApplyResources(radioButtonHRTEM, "radioButtonHRTEM");
            radioButtonHRTEM.Checked = true;
            radioButtonHRTEM.Name = "radioButtonHRTEM";
            radioButtonHRTEM.TabStop = true;
            toolTip.SetToolTip(radioButtonHRTEM, resources.GetString("radioButtonHRTEM.ToolTip"));
            radioButtonHRTEM.UseVisualStyleBackColor = true;
            radioButtonHRTEM.CheckedChanged += RadioButtonHRTEM_CheckedChanged;
            // 
            // radioButtonSTEM
            // 
            resources.ApplyResources(radioButtonSTEM, "radioButtonSTEM");
            radioButtonSTEM.Name = "radioButtonSTEM";
            toolTip.SetToolTip(radioButtonSTEM, resources.GetString("radioButtonSTEM.ToolTip"));
            radioButtonSTEM.UseVisualStyleBackColor = true;
            radioButtonSTEM.CheckedChanged += RadioButtonHRTEM_CheckedChanged;
            // 
            // radioButtonProjectedPotential
            // 
            resources.ApplyResources(radioButtonProjectedPotential, "radioButtonProjectedPotential");
            radioButtonProjectedPotential.Name = "radioButtonProjectedPotential";
            toolTip.SetToolTip(radioButtonProjectedPotential, resources.GetString("radioButtonProjectedPotential.ToolTip"));
            radioButtonProjectedPotential.UseVisualStyleBackColor = true;
            radioButtonProjectedPotential.CheckedChanged += RadioButtonHRTEM_CheckedChanged;
            // 
            // groupBoxSampleProperty
            // 
            resources.ApplyResources(groupBoxSampleProperty, "groupBoxSampleProperty");
            captureExtender.SetCapture(groupBoxSampleProperty, true);
            groupBoxSampleProperty.Controls.Add(numericBoxThickness);
            groupBoxSampleProperty.Name = "groupBoxSampleProperty";
            groupBoxSampleProperty.TabStop = false;
            toolTip.SetToolTip(groupBoxSampleProperty, resources.GetString("groupBoxSampleProperty.ToolTip"));
            // 
            // numericBoxThickness
            // 
            resources.ApplyResources(numericBoxThickness, "numericBoxThickness");
            numericBoxThickness.BackColor = System.Drawing.SystemColors.Control;
            numericBoxThickness.DecimalPlaces = 2;
            numericBoxThickness.Maximum = 1000D;
            numericBoxThickness.Minimum = 0.001D;
            numericBoxThickness.Name = "numericBoxThickness";
            numericBoxThickness.ShowUpDown = true;
            numericBoxThickness.SmartIncrement = true;
            toolTip.SetToolTip(numericBoxThickness, resources.GetString("numericBoxThickness.ToolTip"));
            numericBoxThickness.Value = 20D;
            numericBoxThickness.ValueBoxWidth = 48;
            numericBoxThickness.ValueFontSize = 9F;
            numericBoxThickness.ValueChanged += NumericBoxThickness_ValueChanged;
            // 
            // panelSimulationActions
            // 
            resources.ApplyResources(panelSimulationActions, "panelSimulationActions");
            captureExtender.SetCapture(panelSimulationActions, true);
            panelSimulationActions.Controls.Add(checkBoxPreset);
            panelSimulationActions.Controls.Add(checkBoxRealTimeSimulation);
            panelSimulationActions.Controls.Add(buttonSimulate);
            panelSimulationActions.Name = "panelSimulationActions";
            toolTip.SetToolTip(panelSimulationActions, resources.GetString("panelSimulationActions.ToolTip"));
            // 
            // checkBoxPreset
            // 
            resources.ApplyResources(checkBoxPreset, "checkBoxPreset");
            checkBoxPreset.Name = "checkBoxPreset";
            toolTip.SetToolTip(checkBoxPreset, resources.GetString("checkBoxPreset.ToolTip"));
            checkBoxPreset.UseVisualStyleBackColor = true;
            checkBoxPreset.CheckedChanged += checkBoxPreset_CheckedChanged;
            // 
            // checkBoxRealTimeSimulation
            // 
            resources.ApplyResources(checkBoxRealTimeSimulation, "checkBoxRealTimeSimulation");
            checkBoxRealTimeSimulation.Name = "checkBoxRealTimeSimulation";
            toolTip.SetToolTip(checkBoxRealTimeSimulation, resources.GetString("checkBoxRealTimeSimulation.ToolTip"));
            checkBoxRealTimeSimulation.UseVisualStyleBackColor = true;
            // 
            // buttonSimulate
            // 
            resources.ApplyResources(buttonSimulate, "buttonSimulate");
            buttonSimulate.BackColor = System.Drawing.Color.SteelBlue;
            buttonSimulate.ForeColor = System.Drawing.Color.White;
            buttonSimulate.Name = "buttonSimulate";
            toolTip.SetToolTip(buttonSimulate, resources.GetString("buttonSimulate.ToolTip"));
            buttonSimulate.UseVisualStyleBackColor = false;
            buttonSimulate.Click += ButtonSimulate_Click;
            // 
            // menuStrip1
            // 
            resources.ApplyResources(menuStrip1, "menuStrip1");
            menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { fileToolStripMenuItem, shortcutHintsToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Name = "menuStrip1";
            menuStrip1.ShowItemToolTips = true;
            toolTip.SetToolTip(menuStrip1, resources.GetString("menuStrip1.ToolTip"));
            // 
            // shortcutHintsToolStripMenuItem
            // 
            shortcutHintsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { shortcutHint01ToolStripMenuItem, shortcutHint02ToolStripMenuItem, shortcutHint03ToolStripMenuItem, shortcutHint04ToolStripMenuItem, shortcutHint05ToolStripMenuItem, shortcutHint06ToolStripMenuItem, shortcutHint07ToolStripMenuItem, shortcutHint08ToolStripMenuItem });
            shortcutHintsToolStripMenuItem.Name = "shortcutHintsToolStripMenuItem";
            resources.ApplyResources(shortcutHintsToolStripMenuItem, "shortcutHintsToolStripMenuItem");
            captureExtender.SetCapture(shortcutHintsToolStripMenuItem, true);
            // 
            // shortcutHint01ToolStripMenuItem
            // 
            resources.ApplyResources(shortcutHint01ToolStripMenuItem, "shortcutHint01ToolStripMenuItem");
            shortcutHint01ToolStripMenuItem.Name = "shortcutHint01ToolStripMenuItem";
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
            // shortcutHint06ToolStripMenuItem
            // 
            resources.ApplyResources(shortcutHint06ToolStripMenuItem, "shortcutHint06ToolStripMenuItem");
            shortcutHint06ToolStripMenuItem.Name = "shortcutHint06ToolStripMenuItem";
            // 
            // shortcutHint07ToolStripMenuItem
            // 
            resources.ApplyResources(shortcutHint07ToolStripMenuItem, "shortcutHint07ToolStripMenuItem");
            shortcutHint07ToolStripMenuItem.Name = "shortcutHint07ToolStripMenuItem";
            // 
            // shortcutHint08ToolStripMenuItem
            // 
            resources.ApplyResources(shortcutHint08ToolStripMenuItem, "shortcutHint08ToolStripMenuItem");
            shortcutHint08ToolStripMenuItem.Name = "shortcutHint08ToolStripMenuItem";
            // 
            // fileToolStripMenuItem
            // 
            resources.ApplyResources(fileToolStripMenuItem, "fileToolStripMenuItem");
            captureExtender.SetCapture(fileToolStripMenuItem, true);
            fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { toolStripMenuItemSave, copyImageToolStripMenuItem, toolStripMenuItemOverprintSymbols, toolStripSeparator1, loadTEMParameterToolStripMenuItem, saveTEMParametersToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            // 
            // toolStripMenuItemSave
            // 
            resources.ApplyResources(toolStripMenuItemSave, "toolStripMenuItemSave");
            toolStripMenuItemSave.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { toolStripMenuItemSavePNG, toolStripMenuItemSaveTIFF, toolStripMenuItemSaveMetafile, toolStripMenuItemSaveIndividually });
            toolStripMenuItemSave.Name = "toolStripMenuItemSave";
            // 
            // toolStripMenuItemSavePNG
            // 
            resources.ApplyResources(toolStripMenuItemSavePNG, "toolStripMenuItemSavePNG");
            toolStripMenuItemSavePNG.Name = "toolStripMenuItemSavePNG";
            toolStripMenuItemSavePNG.Click += ToolStripMenuItemSavePNG_Click;
            // 
            // toolStripMenuItemSaveTIFF
            // 
            resources.ApplyResources(toolStripMenuItemSaveTIFF, "toolStripMenuItemSaveTIFF");
            toolStripMenuItemSaveTIFF.Name = "toolStripMenuItemSaveTIFF";
            toolStripMenuItemSaveTIFF.Click += ToolStripMenuItemSaveTIFF_Click;
            // 
            // toolStripMenuItemSaveMetafile
            // 
            resources.ApplyResources(toolStripMenuItemSaveMetafile, "toolStripMenuItemSaveMetafile");
            toolStripMenuItemSaveMetafile.Name = "toolStripMenuItemSaveMetafile";
            toolStripMenuItemSaveMetafile.Click += ToolStripMenuItemSaveMetafile_Click;
            // 
            // toolStripMenuItemSaveIndividually
            // 
            resources.ApplyResources(toolStripMenuItemSaveIndividually, "toolStripMenuItemSaveIndividually");
            toolStripMenuItemSaveIndividually.Checked = true;
            toolStripMenuItemSaveIndividually.CheckOnClick = true;
            toolStripMenuItemSaveIndividually.CheckState = System.Windows.Forms.CheckState.Checked;
            toolStripMenuItemSaveIndividually.Name = "toolStripMenuItemSaveIndividually";
            // 
            // copyImageToolStripMenuItem
            // 
            resources.ApplyResources(copyImageToolStripMenuItem, "copyImageToolStripMenuItem");
            copyImageToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { toolStripMenuItemCopyImage, toolStripMenuItemCopyMetafile });
            copyImageToolStripMenuItem.Name = "copyImageToolStripMenuItem";
            // 
            // toolStripMenuItemCopyImage
            // 
            resources.ApplyResources(toolStripMenuItemCopyImage, "toolStripMenuItemCopyImage");
            toolStripMenuItemCopyImage.Name = "toolStripMenuItemCopyImage";
            toolStripMenuItemCopyImage.Click += ToolStripMenuItemCopyImage_Click;
            // 
            // toolStripMenuItemCopyMetafile
            // 
            resources.ApplyResources(toolStripMenuItemCopyMetafile, "toolStripMenuItemCopyMetafile");
            toolStripMenuItemCopyMetafile.Name = "toolStripMenuItemCopyMetafile";
            toolStripMenuItemCopyMetafile.Click += ToolStripMenuItemCopyMetafile_Click;
            // 
            // toolStripMenuItemOverprintSymbols
            // 
            resources.ApplyResources(toolStripMenuItemOverprintSymbols, "toolStripMenuItemOverprintSymbols");
            toolStripMenuItemOverprintSymbols.Checked = true;
            toolStripMenuItemOverprintSymbols.CheckOnClick = true;
            toolStripMenuItemOverprintSymbols.CheckState = System.Windows.Forms.CheckState.Checked;
            toolStripMenuItemOverprintSymbols.Name = "toolStripMenuItemOverprintSymbols";
            // 
            // toolStripSeparator1
            // 
            resources.ApplyResources(toolStripSeparator1, "toolStripSeparator1");
            toolStripSeparator1.Name = "toolStripSeparator1";
            // 
            // loadTEMParameterToolStripMenuItem
            // 
            resources.ApplyResources(loadTEMParameterToolStripMenuItem, "loadTEMParameterToolStripMenuItem");
            loadTEMParameterToolStripMenuItem.Name = "loadTEMParameterToolStripMenuItem";
            loadTEMParameterToolStripMenuItem.Click += loadTEMParameterToolStripMenuItem_Click;
            // 
            // saveTEMParametersToolStripMenuItem
            // 
            resources.ApplyResources(saveTEMParametersToolStripMenuItem, "saveTEMParametersToolStripMenuItem");
            saveTEMParametersToolStripMenuItem.Name = "saveTEMParametersToolStripMenuItem";
            saveTEMParametersToolStripMenuItem.Click += saveTEMParametersToolStripMenuItem_Click;
            // 
            // helpToolStripMenuItem
            // 
            resources.ApplyResources(helpToolStripMenuItem, "helpToolStripMenuItem");
            captureExtender.SetCapture(helpToolStripMenuItem, true);
            helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { detailsOfHRTEMSimulationToolStripMenuItem, toolStripSeparator2, calculationLibraryToolStripMenuItem, toolStripComboBoxCaclulationLibrary });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            // 
            // detailsOfHRTEMSimulationToolStripMenuItem
            // 
            resources.ApplyResources(detailsOfHRTEMSimulationToolStripMenuItem, "detailsOfHRTEMSimulationToolStripMenuItem");
            detailsOfHRTEMSimulationToolStripMenuItem.Name = "detailsOfHRTEMSimulationToolStripMenuItem";
            detailsOfHRTEMSimulationToolStripMenuItem.Click += DetailsOfHRTEMSimulationToolStripMenuItem_Click;
            // 
            // toolStripSeparator2
            // 
            resources.ApplyResources(toolStripSeparator2, "toolStripSeparator2");
            toolStripSeparator2.Name = "toolStripSeparator2";
            // 
            // calculationLibraryToolStripMenuItem
            // 
            resources.ApplyResources(calculationLibraryToolStripMenuItem, "calculationLibraryToolStripMenuItem");
            calculationLibraryToolStripMenuItem.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            calculationLibraryToolStripMenuItem.Name = "calculationLibraryToolStripMenuItem";
            // 
            // toolStripComboBoxCaclulationLibrary
            // 
            resources.ApplyResources(toolStripComboBoxCaclulationLibrary, "toolStripComboBoxCaclulationLibrary");
            toolStripComboBoxCaclulationLibrary.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            toolStripComboBoxCaclulationLibrary.Items.AddRange(new object[] { resources.GetString("toolStripComboBoxCaclulationLibrary.Items"), resources.GetString("toolStripComboBoxCaclulationLibrary.Items1") });
            toolStripComboBoxCaclulationLibrary.Margin = new System.Windows.Forms.Padding(20, 2, 2, 2);
            toolStripComboBoxCaclulationLibrary.Name = "toolStripComboBoxCaclulationLibrary";
            // 
            // toolTip
            // 
            toolTip.AutoPopDelay = 10000;
            toolTip.InitialDelay = 500;
            toolTip.IsBalloon = true;
            toolTip.ReshowDelay = 100;
            // 
            // buttonStop
            // 
            resources.ApplyResources(buttonStop, "buttonStop");
            buttonStop.BackColor = System.Drawing.Color.IndianRed;
            buttonStop.ForeColor = System.Drawing.Color.White;
            buttonStop.Name = "buttonStop";
            toolTip.SetToolTip(buttonStop, resources.GetString("buttonStop.ToolTip"));
            buttonStop.UseVisualStyleBackColor = false;
            buttonStop.Click += buttonStop_Click;
            // 
            // statusStrip1
            // 
            resources.ApplyResources(statusStrip1, "statusStrip1");
            statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { toolStripProgressBar, toolStripStatusLabel1, toolStripStatusLabel2, toolStripStatusLabel3 });
            statusStrip1.Name = "statusStrip1";
            statusStrip1.ShowItemToolTips = true;
            toolTip.SetToolTip(statusStrip1, resources.GetString("statusStrip1.ToolTip"));
            // 
            // toolStripProgressBar
            // 
            resources.ApplyResources(toolStripProgressBar, "toolStripProgressBar");
            toolStripProgressBar.Name = "toolStripProgressBar";
            // 
            // toolStripStatusLabel1
            // 
            resources.ApplyResources(toolStripStatusLabel1, "toolStripStatusLabel1");
            toolStripStatusLabel1.AutoToolTip = true;
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Spring = true;
            // 
            // toolStripStatusLabel2
            // 
            resources.ApplyResources(toolStripStatusLabel2, "toolStripStatusLabel2");
            toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            // 
            // toolStripStatusLabel3
            // 
            resources.ApplyResources(toolStripStatusLabel3, "toolStripStatusLabel3");
            toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            // 
            // FormImageSimulator
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            captureExtender.SetCapture(this, true);
            Controls.Add(buttonStop);
            Controls.Add(splitContainer1);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            DoubleBuffered = true;
            KeyPreview = true;
            Name = "FormImageSimulator";
            toolTip.SetToolTip(this, resources.GetString("$this.ToolTip"));
            FormClosing += FormImageSimulator_FormClosing;
            Load += FormImageSimulator_Load;
            VisibleChanged += FormImageSimulator_VisibleChanged;
            KeyDown += FormImageSimulator_KeyDown;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            panelImageStatus.ResumeLayout(false);
            panelImageStatus.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxScaleOfIntensity).EndInit();
            panelDisplaySettings.ResumeLayout(false);
            groupBoxAdjust.ResumeLayout(false);
            groupBoxAdjust.PerformLayout();
            flowLayoutPanel2.ResumeLayout(false);
            flowLayoutPanel2.PerformLayout();
            groupBoxNormalization.ResumeLayout(false);
            groupBoxNormalization.PerformLayout();
            flowLayoutPanelIntensityRange.ResumeLayout(false);
            flowLayoutPanelIntensityRange.PerformLayout();
            groupBoxSTEMoption3.ResumeLayout(false);
            groupBoxSTEMoption3.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            groupBoxDisplay.ResumeLayout(false);
            groupBoxDisplay.PerformLayout();
            groupBoxSimulation.ResumeLayout(false);
            groupBoxSimulation.PerformLayout();
            panelModeOptions.ResumeLayout(false);
            panelModeOptions.PerformLayout();
            groupBoxSerialImage.ResumeLayout(false);
            groupBoxSerialImage.PerformLayout();
            panelSerial.ResumeLayout(false);
            panelSerial.PerformLayout();
            panelSerialDefocus.ResumeLayout(false);
            panelSerialDefocus.PerformLayout();
            panelSerialThickness.ResumeLayout(false);
            panelSerialThickness.PerformLayout();
            panelSerialSettings.ResumeLayout(false);
            panelSerialSettings.PerformLayout();
            flowLayoutPanelHorizontalDirection.ResumeLayout(false);
            flowLayoutPanelHorizontalDirection.PerformLayout();
            flowLayoutPanelSimulationMode.ResumeLayout(false);
            flowLayoutPanelSimulationMode.PerformLayout();
            groupBoxPotentialOption.ResumeLayout(false);
            groupBoxPotentialOption.PerformLayout();
            flowLayoutPanelPotentialMode.ResumeLayout(false);
            flowLayoutPanelPotentialMode.PerformLayout();
            flowLayoutPanelMagAndPhase.ResumeLayout(false);
            flowLayoutPanelMagAndPhase.PerformLayout();
            panelPhaseScale.ResumeLayout(false);
            panelPhaseScale.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxPhaseScale).EndInit();
            flowLayoutPanelRealAndImaiginary.ResumeLayout(false);
            flowLayoutPanelRealAndImaiginary.PerformLayout();
            groupBoxSTEMoption2.ResumeLayout(false);
            groupBoxSTEMoption2.PerformLayout();
            flowLayoutPanel11.ResumeLayout(false);
            flowLayoutPanel11.PerformLayout();
            flowLayoutPanelStemMethod.ResumeLayout(false);
            flowLayoutPanelStemMethod.PerformLayout();
            flowLayoutPanelStemElasticLimit.ResumeLayout(false);
            flowLayoutPanelStemElasticLimit.PerformLayout();
            groupBoxHREMoption2.ResumeLayout(false);
            groupBoxHREMoption2.PerformLayout();
            flowLayoutPanel10.ResumeLayout(false);
            flowLayoutPanel10.PerformLayout();
            panelImageProperties.ResumeLayout(false);
            panelImageProperties.PerformLayout();
            groupBoxImageProperty.ResumeLayout(false);
            groupBoxImageProperty.PerformLayout();
            groupBoxDiffractedWaves.ResumeLayout(false);
            groupBoxDiffractedWaves.PerformLayout();
            groupBoxOpticalProperty.ResumeLayout(false);
            groupBoxOpticalProperty.PerformLayout();
            groupBoxSTEMoption1.ResumeLayout(false);
            groupBoxSTEMoption1.PerformLayout();
            contextMenuStripSTEM.ResumeLayout(false);
            groupBoxSTEMoption4.ResumeLayout(false);
            groupBoxSTEMoption4.PerformLayout();
            flowLayoutPanelEdxDetector.ResumeLayout(false);
            flowLayoutPanelEdxDetector.PerformLayout();
            flowLayoutPanel9.ResumeLayout(false);
            flowLayoutPanel9.PerformLayout();
            flowLayoutPanel13.ResumeLayout(false);
            flowLayoutPanel13.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            flowLayoutPanelOuterRadius.ResumeLayout(false);
            flowLayoutPanelOuterRadius.PerformLayout();
            flowLayoutPanelInnerRadius.ResumeLayout(false);
            flowLayoutPanelInnerRadius.PerformLayout();
            flowLayoutPanelConvergenceRadius.ResumeLayout(false);
            flowLayoutPanelConvergenceRadius.PerformLayout();
            groupBoxHREMoption1.ResumeLayout(false);
            groupBoxHREMoption1.PerformLayout();
            flowLayoutPanelSpotCount.ResumeLayout(false);
            flowLayoutPanelSpotCount.PerformLayout();
            flowLayoutPanel7.ResumeLayout(false);
            flowLayoutPanel7.PerformLayout();
            flowLayoutPanel6.ResumeLayout(false);
            flowLayoutPanel6.PerformLayout();
            flowLayoutPanelObjectiveAperture.ResumeLayout(false);
            flowLayoutPanelObjectiveAperture.PerformLayout();
            groupBoxTEMConditions.ResumeLayout(false);
            groupBoxTEMConditions.PerformLayout();
            contextMenuStripTEMcondition.ResumeLayout(false);
            flowLayoutPanel5.ResumeLayout(false);
            flowLayoutPanel5.PerformLayout();
            flowLayoutPanel4.ResumeLayout(false);
            flowLayoutPanel4.PerformLayout();
            flowLayoutPanelScherzer.ResumeLayout(false);
            flowLayoutPanelScherzer.PerformLayout();
            flowLayoutPanel3.ResumeLayout(false);
            flowLayoutPanel3.PerformLayout();
            flowLayoutPanelModeSelection.ResumeLayout(false);
            groupBoxImageMode.ResumeLayout(false);
            groupBoxImageMode.PerformLayout();
            flowLayoutPanelImageType.ResumeLayout(false);
            flowLayoutPanelImageType.PerformLayout();
            groupBoxSampleProperty.ResumeLayout(false);
            panelSimulationActions.ResumeLayout(false);
            panelSimulationActions.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Crystallography.Controls.NumericBox numericBoxNumOfBlochWave;
        private Crystallography.Controls.NumericBox numericBoxObjAperRadius;
        private System.Windows.Forms.Button buttonSimulate;
        private Crystallography.Controls.NumericBox numericBoxAccVol;
        private Crystallography.Controls.NumericBox numericBoxDefocus;
        private Crystallography.Controls.NumericBox numericBoxCs;
        private Crystallography.Controls.NumericBox numericBoxHRTEM_BetaAgnle;
        private Crystallography.Controls.NumericBox numericBoxDeltaV;
        private Crystallography.Controls.NumericBox numericBoxCc;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox groupBoxOpticalProperty;
        private System.Windows.Forms.GroupBox groupBoxSimulation;
        private System.Windows.Forms.RadioButton radioButtonSingleMode;
        private System.Windows.Forms.RadioButton radioButtonSerialMode;
        private Crystallography.Controls.NumericBox numericBoxDefocusStart;
        private Crystallography.Controls.NumericBox numericBoxDefocusStep;
        private Crystallography.Controls.NumericBox numericBoxDefocusNum;
        private System.Windows.Forms.TextBox textBoxDefocusList;
        private Crystallography.Controls.NumericBox numericBoxThicknessStart;
        private Crystallography.Controls.NumericBox numericBoxThicknessNum;
        private Crystallography.Controls.NumericBox numericBoxThicknessStep;
        private System.Windows.Forms.CheckBox checkBoxSerialDefocus;
        private System.Windows.Forms.CheckBox checkBoxSerialThickness;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.GroupBox groupBoxHREMoption2;
        private System.Windows.Forms.RadioButton radioButtonModeTransmissionCrossCoefficient;
        private System.Windows.Forms.RadioButton radioButtonModeQuasiCoherent;
        private System.Windows.Forms.CheckBox checkBoxShowLabel;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem shortcutHintsToolStripMenuItem; // 261124Cl 追加: ショートカットヒント (Spot ID v2・構造ビューアと同じ書式)
        private System.Windows.Forms.ToolStripMenuItem shortcutHint01ToolStripMenuItem; // 261124Cl 追加
        private System.Windows.Forms.ToolStripMenuItem shortcutHint02ToolStripMenuItem; // 261124Cl 追加
        private System.Windows.Forms.ToolStripMenuItem shortcutHint03ToolStripMenuItem; // 261124Cl 追加
        private System.Windows.Forms.ToolStripMenuItem shortcutHint04ToolStripMenuItem; // 261124Cl 追加
        private System.Windows.Forms.ToolStripMenuItem shortcutHint05ToolStripMenuItem; // 261124Cl 追加
        private System.Windows.Forms.ToolStripMenuItem shortcutHint06ToolStripMenuItem; // 261124Cl 追加
        private System.Windows.Forms.ToolStripMenuItem shortcutHint07ToolStripMenuItem; // 261124Cl 追加
        private System.Windows.Forms.ToolStripMenuItem shortcutHint08ToolStripMenuItem; // 261124Cl 追加
        private System.Windows.Forms.StatusStrip statusStrip1;
        private Crystallography.Controls.NumericBox numericBoxHRTEM_ObjAperY;
        private Crystallography.Controls.NumericBox numericBoxHRTEM_ObjAperX;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelScherzer;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBoxScherzer;
        private System.Windows.Forms.GroupBox groupBoxHREMoption1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelObjectiveAperture;
        private System.Windows.Forms.TextBox textBoxObjAperRadius;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.CheckBox checkBoxShowUnitcell;
        private System.Windows.Forms.RadioButton radioButtonHorizontalThickness;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelHorizontalDirection;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.RadioButton radioButtonHorizontalDefocus;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel3;
        private System.Windows.Forms.ToolStripProgressBar toolStripProgressBar;
        private System.Windows.Forms.CheckBox checkBoxShowScale;
        private Crystallography.Controls.NumericBox numericBoxScaleLength;
        private System.Windows.Forms.TextBox textBoxThicknessList;
        private Crystallography.Controls.NumericBox numericBoxLabelFontSize;
        private Crystallography.Controls.ColorControl colorControlLabel;
        private Crystallography.Controls.ColorControl colorControlScale;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemSave;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemSavePNG;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemSaveTIFF;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemSaveMetafile;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemSaveIndividually;
        private System.Windows.Forms.ToolStripMenuItem copyImageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemCopyImage;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemCopyMetafile;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemOverprintSymbols;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem loadTEMParameterToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveTEMParametersToolStripMenuItem;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelSpotCount;
        private System.Windows.Forms.TextBox textBoxNumOfSpots;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button buttonDetailsOfSpots;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem detailsOfHRTEMSimulationToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem calculationLibraryToolStripMenuItem;
        private System.Windows.Forms.ToolStripComboBox toolStripComboBoxCaclulationLibrary;
        private System.Windows.Forms.CheckBox checkBoxOpenAperture;
        private System.Windows.Forms.GroupBox groupBoxImageProperty;
        private System.Windows.Forms.GroupBox groupBoxSerialImage;
        private System.Windows.Forms.Panel panelSerial;
        private System.Windows.Forms.Panel panelSerialDefocus;
        private System.Windows.Forms.Panel panelSerialThickness;
        private System.Windows.Forms.CheckBox checkBoxPotentialUg;
        private System.Windows.Forms.GroupBox groupBoxPotentialOption;
        private System.Windows.Forms.CheckBox checkBoxPotentialUgPrime;
        private System.Windows.Forms.RadioButton radioButtonPotentialModeRealAndImag;
        private System.Windows.Forms.RadioButton radioButtonPotentialModeMagAndPhase;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel;
        private System.Windows.Forms.CheckBox checkBoxEdxCommonScale;//260802Cl 追加
        private System.Windows.Forms.PictureBox pictureBoxPhaseScale;
        private System.Windows.Forms.Panel panelPhaseScale;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Panel panelDisplaySettings;
        private Crystallography.Controls.TrackBarAdvanced trackBarAdvancedMax;
        private Crystallography.Controls.TrackBarAdvanced trackBarAdvancedMin;
        private System.Windows.Forms.Label label25;
        public System.Windows.Forms.ComboBox comboBoxScaleColorScale;
        private System.Windows.Forms.CheckBox checkBoxGaussianBlur;
        private Crystallography.Controls.NumericBox numericBoxGaussianBlurRadius;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelPotentialMode;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelMagAndPhase;
        private System.Windows.Forms.RadioButton radioButtonPotentialShowMagAndPhase;
        private System.Windows.Forms.RadioButton radioButtonPotentialShowMag;
        private System.Windows.Forms.RadioButton radioButtonPotentialShowPhase;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelRealAndImaiginary;
        private System.Windows.Forms.RadioButton radioButtonPotentialShowRealAndImag;
        private System.Windows.Forms.RadioButton radioButtonPotentialShowReal;
        private System.Windows.Forms.RadioButton radioButtonPotentialShowImag;
        private System.Windows.Forms.Panel panelImageStatus;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.PictureBox pictureBoxScaleOfIntensity;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.Label labelMousePositionValue;
        private System.Windows.Forms.Label labelMousePositionY;
        private System.Windows.Forms.Label labelMousePositionX;
        private System.Windows.Forms.CheckBox checkBoxRealTimeSimulation;
        private System.Windows.Forms.GroupBox groupBoxTEMConditions;
        private System.Windows.Forms.GroupBox groupBoxDiffractedWaves;
        private NumericBox numericBoxIntensityMax;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelIntensityRange;
        private System.Windows.Forms.CheckBox checkBoxIntensityMin;
        private NumericBox numericBoxIntensityMin;
        private NumericBox numericBoxSTEM_ConvergenceAngle;
        private NumericBox numericBoxSTEM_DetectorOuterAngle;
        private NumericBox numericBoxSTEM_DetectorInnerAngle;
        private NumericBox numericBoxSTEM_AngleResolution;
        private System.Windows.Forms.GroupBox groupBoxSTEMoption2;
        private System.Windows.Forms.Button buttonStop;
        private System.Windows.Forms.CheckBox checkBoxCTF;
        private System.Windows.Forms.Label label4;
        private NumericBox numericBoxSTEM_SliceThicknessForInelastic;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelModeSelection;
        private System.Windows.Forms.GroupBox groupBoxImageMode;
        private System.Windows.Forms.RadioButton radioButtonProjectedPotential;
        private System.Windows.Forms.RadioButton radioButtonSTEM;
        private System.Windows.Forms.RadioButton radioButtonHRTEM;
        private System.Windows.Forms.GroupBox groupBoxSampleProperty;
        private NumericBox numericBoxThickness;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelSimulationMode;
        private System.Windows.Forms.Panel panelModeOptions;
        private System.Windows.Forms.GroupBox groupBoxSTEMoption1;
        private System.Windows.Forms.GroupBox groupBoxNormalization;
        private System.Windows.Forms.CheckBox checkBoxNormarizeIndividually;
        private System.Windows.Forms.ContextMenuStrip contextMenuStripTEMcondition;
        private System.Windows.Forms.ToolStripMenuItem setoZeroDefocusToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem setoScherzerDefocusToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip contextMenuStripSTEM;
        private System.Windows.Forms.ToolStripMenuItem typicalBF02MradToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem typicalABF1224MradToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem typicalLAADF2560MradToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem typicalHAADF80250MradToolStripMenuItem;
        private NumericBox numericBoxSTEM_EffectiveSourceSize;
        private System.Windows.Forms.ToolStripMenuItem setAllAToolStripMenuItem;
        private System.Windows.Forms.Panel panelSerialSettings;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripMenuItem presets1ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem presets2ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem presets3ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem presets4ToolStripMenuItem;
        private System.Windows.Forms.Panel panelSimulationActions;
        private System.Windows.Forms.CheckBox checkBoxIntensityMax;
        private System.Windows.Forms.GroupBox groupBoxSTEMoption3;
        private System.Windows.Forms.GroupBox groupBoxAdjust;
        private System.Windows.Forms.GroupBox groupBoxDisplay;
        private System.Windows.Forms.CheckBox checkBoxPreset;
        private System.Windows.Forms.RadioButton radioButtonSTEM_target_TDS;
        private System.Windows.Forms.RadioButton radioButtonSTEM_target_EDX;//260802Cl 追加
        private System.Windows.Forms.RadioButton radioButtonSTEM_target_elas;
        private System.Windows.Forms.RadioButton radioButtonSTEM_target_both;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelOuterRadius;
        private System.Windows.Forms.TextBox textBoxOuterRadius;
        private System.Windows.Forms.Label label38;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelInnerRadius;
        private System.Windows.Forms.TextBox textBoxInnerRadius;
        private System.Windows.Forms.Label label37;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelConvergenceRadius;
        private System.Windows.Forms.TextBox textBoxConvRadius;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelImageType;
        private System.Windows.Forms.Panel panelImageProperties;
        private NumericBox numericBoxResolution;
        // 260521Cl: numericBoxWidth/Height は sizeControl1 へ置換したため削除
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Panel panel9;
        //private System.Windows.Forms.RadioButton radioButtonStemEDX;//260801Cl 削除 (設計書 §5.9.1-2)
        //260801Cl 追加: STEM-EDX 要求 UI (設計書 §5.9.1-3)
        private System.Windows.Forms.GroupBox groupBoxSTEMoption4;
        private System.Windows.Forms.CheckBox checkBoxCalculateEdx;
        private System.Windows.Forms.Label labelEdxSummary;
        private System.Windows.Forms.Label labelEdxProbeGrid;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelStemMethod;//261219Cl 追加: STEM の計算の方法 (6 つ)
        private System.Windows.Forms.Label labelStemMethod;
        private System.Windows.Forms.ComboBox comboBoxStemMethod;
        private System.Windows.Forms.Label labelStemHolzLayers;
        private System.Windows.Forms.ComboBox comboBoxStemHolzLayers;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelStemElasticLimit;//261219Cl 追加 (作者の判断 12-19): 弾性散乱角の上限 (3 つ)
        private NumericBox numericBoxStemElasticLimit;
        private System.Windows.Forms.CheckBox checkBoxStemElasticLimitAuto;
        private System.Windows.Forms.Label labelStemForecast;
        private System.Windows.Forms.Label labelStemStaticLattice;//261220Cl 追加 (作者の決定 12-20): 有効な原子変位パラメータがない結晶の案内
        private System.Windows.Forms.Label labelStemBasis;//261210Cl 追加 (作者の判断 (1)): 使った基底の読み出し
        private System.Windows.Forms.Label labelStemRingBeams;//261210Cl 追加 (作者の判断 (1)): 検出の環へ届く弾性のビームの読み出し
        //260802Cl 追加: EDX 検出器ジオメトリ (現状は Enabled = false の場所取り)
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelEdxDetector;
        private System.Windows.Forms.CheckBox checkBoxEdxSelfAbsorption;
        private System.Windows.Forms.CheckBox checkBoxEdxLineSeries;
        private NumericBox numericBoxEdxTakeOffAngle;
        private System.Windows.Forms.Label labelEdxDetectorWindow;
        private System.Windows.Forms.ComboBox comboBoxEdxDetectorWindow;
        private System.Windows.Forms.ComboBox comboBoxEdxDisplay;//260801Cl 追加
        // 260521Cl: flowLayoutPanel2 は sizeControl1 へ置換したため削除
        private SizeControl sizeControl1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel5;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel4;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel3;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel7;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel6;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel10;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel11;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel13;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel9;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    }
}
