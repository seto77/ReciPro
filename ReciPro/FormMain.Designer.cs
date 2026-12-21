namespace ReciPro
{
    partial class FormMain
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
            //if (contextAxes != null)
            //    contextAxes.Dispose();
            base.Dispose(disposing);
        }

        #region Windows フォーム デザイナで生成されたコード

        /// <summary>
        /// デザイナ サポートに必要なメソッドです。このメソッドの内容を
        /// コード エディタで変更しないでください。
        /// </summary>
        // (260323Ch) renamed numeric container controls:
        // groupBox2 -> groupBoxArrows
        // groupBox5 -> groupBoxProjectAlong
        // groupBox6 -> groupBoxCrystalInformation
        // flowLayoutPanel1 -> flowLayoutPanelSetAxis
        // flowLayoutPanel2 -> flowLayoutPanelSetPlane
        // flowLayoutPanel3 -> flowLayoutPanelCrystalEdit
        // flowLayoutPanel4 -> flowLayoutPanelCrystalOrder
        // panel4 -> panelArrowStep
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            toolStripContainer1 = new System.Windows.Forms.ToolStripContainer();
            statusStrip1 = new System.Windows.Forms.StatusStrip();
            toolStripProgressBar = new System.Windows.Forms.ToolStripProgressBar();
            toolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            splitContainer = new System.Windows.Forms.SplitContainer();
            groupBoxCrystalList = new System.Windows.Forms.GroupBox();
            listBox = new System.Windows.Forms.ListBox();
            flowLayoutPanelCrystalOrder = new System.Windows.Forms.FlowLayoutPanel();
            buttonClearAllCrystals = new System.Windows.Forms.Button();
            buttonDelete = new System.Windows.Forms.Button();
            buttonDuplicate = new System.Windows.Forms.Button();
            buttonDown = new System.Windows.Forms.Button();
            buttonUp = new System.Windows.Forms.Button();
            groupBoxCrystalInformation = new System.Windows.Forms.GroupBox();
            crystalControl = new CrystalControl();
            flowLayoutPanelCrystalEdit = new System.Windows.Forms.FlowLayoutPanel();
            buttonAdd = new System.Windows.Forms.Button();
            buttonReplace = new System.Windows.Forms.Button();
            panel1 = new System.Windows.Forms.Panel();
            groupBoxProjectAlong = new System.Windows.Forms.GroupBox();
            indexControlPlane = new IndexControl();
            flowLayoutPanelSetPlane = new System.Windows.Forms.FlowLayoutPanel();
            buttonSetPlane = new System.Windows.Forms.Button();
            checkBoxFixePlane = new System.Windows.Forms.CheckBox();
            indexControlAxis = new IndexControl();
            flowLayoutPanelSetAxis = new System.Windows.Forms.FlowLayoutPanel();
            buttonSetAxis = new System.Windows.Forms.Button();
            checkBoxFixAxis = new System.Windows.Forms.CheckBox();
            panel3 = new System.Windows.Forms.Panel();
            groupBoxArrows = new System.Windows.Forms.GroupBox();
            tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            buttonAntiClock = new System.Windows.Forms.Button();
            buttonClock = new System.Windows.Forms.Button();
            buttonTopLeft = new System.Windows.Forms.Button();
            buttonLeft = new System.Windows.Forms.Button();
            buttonBottomLeft = new System.Windows.Forms.Button();
            buttonBottom = new System.Windows.Forms.Button();
            buttonBottomRight = new System.Windows.Forms.Button();
            buttonTop = new System.Windows.Forms.Button();
            buttonTopRight = new System.Windows.Forms.Button();
            buttonRight = new System.Windows.Forms.Button();
            panelArrowStep = new System.Windows.Forms.Panel();
            numericBoxStep = new NumericBox();
            checkBoxAnimation = new System.Windows.Forms.CheckBox();
            panel2 = new System.Windows.Forms.Panel();
            groupBoxCurrentDirection = new System.Windows.Forms.GroupBox();
            panelCrystalDirection = new System.Windows.Forms.Panel();
            tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            label6 = new System.Windows.Forms.Label();
            numericBoxEulerPsi = new NumericBox();
            label2 = new System.Windows.Forms.Label();
            numericBoxEulerTheta = new NumericBox();
            numericBoxEulerPhi = new NumericBox();
            label5 = new System.Windows.Forms.Label();
            labelLaTex1 = new LabelLaTeX();
            labelLaTex2 = new LabelLaTeX();
            labelLaTex3 = new LabelLaTeX();
            label7 = new System.Windows.Forms.Label();
            buttonReset = new System.Windows.Forms.Button();
            numericBoxMaxUVW = new NumericBox();
            labelCurrentIndex = new System.Windows.Forms.Label();
            label8 = new System.Windows.Forms.Label();
            toolStrip1 = new System.Windows.Forms.ToolStrip();
            toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            toolStripSeparator15 = new System.Windows.Forms.ToolStripSeparator();
            toolStripButtonDatabase = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator14 = new System.Windows.Forms.ToolStripSeparator();
            toolStripButtonSymmetryInformation = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator9 = new System.Windows.Forms.ToolStripSeparator();
            toolStripButtonBeamInteraction = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator12 = new System.Windows.Forms.ToolStripSeparator();
            toolStripButtonRotation = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            toolStripButtonStructureViewer = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            toolStripButtonStereonet = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            toolStripButtonDiffractionSingle = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            toolStripButtonTrajectorySimulator = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator10 = new System.Windows.Forms.ToolStripSeparator();
            toolStripButtonImageSimulator = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator13 = new System.Windows.Forms.ToolStripSeparator();
            toolStripButtonSpotIDv1 = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            toolStripButtonSpotIDv2 = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator24 = new System.Windows.Forms.ToolStripSeparator();
            toolStripButtonEBSD = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator19 = new System.Windows.Forms.ToolStripSeparator();
            toolStripButtonDiffractionPoly = new System.Windows.Forms.ToolStripButton();
            menuStrip1 = new System.Windows.Forms.MenuStrip();
            fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            readCrystalDataToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            readCrystalDataAndAddToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolStripMenuItemReadInitialCrystalList = new System.Windows.Forms.ToolStripMenuItem();
            toolStripSeparator21 = new System.Windows.Forms.ToolStripSeparator();
            readCrystalFromCIFOrAMCFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            saveCrystalDataToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolStripMenuItemExportCIF = new System.Windows.Forms.ToolStripMenuItem();
            toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            optionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolTipToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolStripMenuItemDarkMode = new System.Windows.Forms.ToolStripMenuItem();
            toolStripSeparator11 = new System.Windows.Forms.ToolStripSeparator();
            toolStripMenuItemUseMillerBravais = new System.Windows.Forms.ToolStripMenuItem();
            toolStripMenuItemIonicScattering = new System.Windows.Forms.ToolStripMenuItem();
            toolStripMenuItemTensorAbsorption = new System.Windows.Forms.ToolStripMenuItem();
            toolStripMenuItemMacroPipeListener = new System.Windows.Forms.ToolStripMenuItem();
            toolStripMenuItemMcpSetup = new System.Windows.Forms.ToolStripMenuItem(); // 261213Ch 追加
            toolStripSeparatorCapture = new System.Windows.Forms.ToolStripSeparator();
            resetRegistryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolStripMenuItemDisableNative = new System.Windows.Forms.ToolStripMenuItem();
            disableOpneGLToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolStripMenuItemDisableTextRendering = new System.Windows.Forms.ToolStripMenuItem();
            toolStripSeparator23 = new System.Windows.Forms.ToolStripSeparator();
            captureGUIToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            powderDiffractionFunctionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            checkUpdatesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolStripSeparator16 = new System.Windows.Forms.ToolStripSeparator();
            hintToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            versionHistoryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            licenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolStripSeparator18 = new System.Windows.Forms.ToolStripSeparator();
            githubPageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            reportBugsRequestsOrCommentsToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            toolStripSeparator17 = new System.Windows.Forms.ToolStripSeparator();
            helpwebToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            languageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            macroToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            editorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolStripSeparator22 = new System.Windows.Forms.ToolStripSeparator();
            contextMenuStripListBox = new System.Windows.Forms.ContextMenuStrip(components);
            renameToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            exportAsCIFFormatToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            duplicateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolTip = new System.Windows.Forms.ToolTip(components);
            timer = new System.Windows.Forms.Timer(components);
            toolStripContainer1.BottomToolStripPanel.SuspendLayout();
            toolStripContainer1.ContentPanel.SuspendLayout();
            toolStripContainer1.RightToolStripPanel.SuspendLayout();
            toolStripContainer1.TopToolStripPanel.SuspendLayout();
            toolStripContainer1.SuspendLayout();
            statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            groupBoxCrystalList.SuspendLayout();
            flowLayoutPanelCrystalOrder.SuspendLayout();
            groupBoxCrystalInformation.SuspendLayout();
            flowLayoutPanelCrystalEdit.SuspendLayout();
            panel1.SuspendLayout();
            groupBoxProjectAlong.SuspendLayout();
            flowLayoutPanelSetPlane.SuspendLayout();
            flowLayoutPanelSetAxis.SuspendLayout();
            groupBoxArrows.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            panelArrowStep.SuspendLayout();
            groupBoxCurrentDirection.SuspendLayout();
            panelCrystalDirection.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            toolStrip1.SuspendLayout();
            menuStrip1.SuspendLayout();
            contextMenuStripListBox.SuspendLayout();
            SuspendLayout();
            // 
            // toolStripContainer1
            // 
            // 
            // toolStripContainer1.BottomToolStripPanel
            // 
            toolStripContainer1.BottomToolStripPanel.Controls.Add(statusStrip1);
            // 
            // toolStripContainer1.ContentPanel
            // 
            toolStripContainer1.ContentPanel.Controls.Add(splitContainer);
            toolStripContainer1.ContentPanel.Controls.Add(panel1);
            resources.ApplyResources(toolStripContainer1.ContentPanel, "toolStripContainer1.ContentPanel");
            resources.ApplyResources(toolStripContainer1, "toolStripContainer1");
            toolStripContainer1.Name = "toolStripContainer1";
            // 
            // toolStripContainer1.RightToolStripPanel
            // 
            toolStripContainer1.RightToolStripPanel.Controls.Add(toolStrip1);
            toolStripContainer1.RightToolStripPanel.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            // 
            // toolStripContainer1.TopToolStripPanel
            // 
            toolStripContainer1.TopToolStripPanel.Controls.Add(menuStrip1);
            resources.ApplyResources(toolStripContainer1.TopToolStripPanel, "toolStripContainer1.TopToolStripPanel");
            // 
            // statusStrip1
            // 
            resources.ApplyResources(statusStrip1, "statusStrip1");
            statusStrip1.GripMargin = new System.Windows.Forms.Padding(0);
            statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 16);
            statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { toolStripProgressBar, toolStripStatusLabel });
            statusStrip1.Name = "statusStrip1";
            // 
            // toolStripProgressBar
            // 
            resources.ApplyResources(toolStripProgressBar, "toolStripProgressBar");
            toolStripProgressBar.Name = "toolStripProgressBar";
            toolStripProgressBar.Value = 100;
            // 
            // toolStripStatusLabel
            // 
            resources.ApplyResources(toolStripStatusLabel, "toolStripStatusLabel");
            toolStripStatusLabel.Margin = new System.Windows.Forms.Padding(0);
            toolStripStatusLabel.Name = "toolStripStatusLabel";
            // 
            // splitContainer
            // 
            splitContainer.BackColor = System.Drawing.SystemColors.ControlLightLight;
            resources.ApplyResources(splitContainer, "splitContainer");
            splitContainer.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            splitContainer.Panel1.BackColor = System.Drawing.SystemColors.Control;
            splitContainer.Panel1.Controls.Add(groupBoxCrystalList);
            resources.ApplyResources(splitContainer.Panel1, "splitContainer.Panel1");
            // 
            // splitContainer.Panel2
            // 
            splitContainer.Panel2.BackColor = System.Drawing.SystemColors.Control;
            splitContainer.Panel2.Controls.Add(groupBoxCrystalInformation);
            splitContainer.Panel2.Controls.Add(flowLayoutPanelCrystalEdit);
            resources.ApplyResources(splitContainer.Panel2, "splitContainer.Panel2");
            // 
            // groupBoxCrystalList
            // 
            groupBoxCrystalList.BackColor = System.Drawing.SystemColors.Control;
            captureExtender.SetCapture(groupBoxCrystalList, true);
            groupBoxCrystalList.Controls.Add(listBox);
            groupBoxCrystalList.Controls.Add(flowLayoutPanelCrystalOrder);
            resources.ApplyResources(groupBoxCrystalList, "groupBoxCrystalList");
            groupBoxCrystalList.Name = "groupBoxCrystalList";
            groupBoxCrystalList.TabStop = false;
            // 
            // listBox
            // 
            resources.ApplyResources(listBox, "listBox");
            listBox.FormattingEnabled = true;
            listBox.MultiColumn = true;
            listBox.Name = "listBox";
            toolTip.SetToolTip(listBox, resources.GetString("listBox.ToolTip"));
            listBox.SelectedIndexChanged += ListBox_SelectedIndexChanged;
            listBox.MouseDown += listBox_MouseDown;
            // 
            // flowLayoutPanelCrystalOrder
            // 
            resources.ApplyResources(flowLayoutPanelCrystalOrder, "flowLayoutPanelCrystalOrder");
            flowLayoutPanelCrystalOrder.Controls.Add(buttonClearAllCrystals);
            flowLayoutPanelCrystalOrder.Controls.Add(buttonDelete);
            flowLayoutPanelCrystalOrder.Controls.Add(buttonDuplicate);
            flowLayoutPanelCrystalOrder.Controls.Add(buttonDown);
            flowLayoutPanelCrystalOrder.Controls.Add(buttonUp);
            flowLayoutPanelCrystalOrder.Name = "flowLayoutPanelCrystalOrder";
            // 
            // buttonClearAllCrystals
            // 
            resources.ApplyResources(buttonClearAllCrystals, "buttonClearAllCrystals");
            buttonClearAllCrystals.BackColor = System.Drawing.Color.IndianRed;
            buttonClearAllCrystals.ForeColor = System.Drawing.Color.White;
            buttonClearAllCrystals.Name = "buttonClearAllCrystals";
            toolTip.SetToolTip(buttonClearAllCrystals, resources.GetString("buttonClearAllCrystals.ToolTip"));
            buttonClearAllCrystals.UseVisualStyleBackColor = false;
            buttonClearAllCrystals.Click += ButtonAllClear_Click;
            // 
            // buttonDelete
            // 
            resources.ApplyResources(buttonDelete, "buttonDelete");
            buttonDelete.BackColor = System.Drawing.Color.IndianRed;
            buttonDelete.ForeColor = System.Drawing.Color.White;
            buttonDelete.Name = "buttonDelete";
            toolTip.SetToolTip(buttonDelete, resources.GetString("buttonDelete.ToolTip"));
            buttonDelete.UseVisualStyleBackColor = false;
            buttonDelete.Click += ButtonDelete_Click;
            // 
            // buttonDuplicate
            // 
            resources.ApplyResources(buttonDuplicate, "buttonDuplicate");
            buttonDuplicate.BackColor = System.Drawing.Color.SteelBlue;
            buttonDuplicate.ForeColor = System.Drawing.Color.White;
            buttonDuplicate.Name = "buttonDuplicate";
            toolTip.SetToolTip(buttonDuplicate, resources.GetString("buttonDuplicate.ToolTip"));
            buttonDuplicate.UseVisualStyleBackColor = false;
            buttonDuplicate.Click += buttonDuplicate_Click;
            // 
            // buttonDown
            // 
            resources.ApplyResources(buttonDown, "buttonDown");
            buttonDown.Name = "buttonDown";
            toolTip.SetToolTip(buttonDown, resources.GetString("buttonDown.ToolTip"));
            buttonDown.UseVisualStyleBackColor = false;
            buttonDown.Click += ButtonDown_Click;
            // 
            // buttonUp
            // 
            resources.ApplyResources(buttonUp, "buttonUp");
            buttonUp.Name = "buttonUp";
            toolTip.SetToolTip(buttonUp, resources.GetString("buttonUp.ToolTip"));
            buttonUp.UseVisualStyleBackColor = false;
            buttonUp.Click += ButtonUp_Click;
            // 
            // groupBoxCrystalInformation
            // 
            captureExtender.SetCapture(groupBoxCrystalInformation, true);
            groupBoxCrystalInformation.Controls.Add(crystalControl);
            resources.ApplyResources(groupBoxCrystalInformation, "groupBoxCrystalInformation");
            groupBoxCrystalInformation.ForeColor = System.Drawing.SystemColors.ControlText;
            groupBoxCrystalInformation.Name = "groupBoxCrystalInformation";
            groupBoxCrystalInformation.TabStop = false;
            // 
            // crystalControl
            // 
            crystalControl.AllowDrop = true;
            resources.ApplyResources(crystalControl, "crystalControl");
            crystalControl.Name = "crystalControl";
            crystalControl.VisibleBondsPolyhedraTab = false;
            crystalControl.VisibleElasticityTab = false;
            crystalControl.VisibleEOSTab = false;
            crystalControl.CrystalChanged += crystalControl_CrystalChanged;
            crystalControl.BeamInteraction_VisibleChanged += crystalControl_BeamInteraction_VisibleChanged;
            crystalControl.SymmetryInformation_VisibleChanged += CrystalControl_SymmetryInformation_VisibleChanged;
            // 
            // flowLayoutPanelCrystalEdit
            // 
            resources.ApplyResources(flowLayoutPanelCrystalEdit, "flowLayoutPanelCrystalEdit");
            captureExtender.SetCapture(flowLayoutPanelCrystalEdit, true);
            flowLayoutPanelCrystalEdit.Controls.Add(buttonAdd);
            flowLayoutPanelCrystalEdit.Controls.Add(buttonReplace);
            flowLayoutPanelCrystalEdit.Name = "flowLayoutPanelCrystalEdit";
            // 
            // buttonAdd
            // 
            resources.ApplyResources(buttonAdd, "buttonAdd");
            buttonAdd.BackColor = System.Drawing.Color.SteelBlue;
            buttonAdd.ForeColor = System.Drawing.SystemColors.HighlightText;
            buttonAdd.Name = "buttonAdd";
            toolTip.SetToolTip(buttonAdd, resources.GetString("buttonAdd.ToolTip"));
            buttonAdd.UseVisualStyleBackColor = false;
            buttonAdd.Click += ButtonAdd_Click;
            // 
            // buttonReplace
            // 
            resources.ApplyResources(buttonReplace, "buttonReplace");
            buttonReplace.BackColor = System.Drawing.Color.SteelBlue;
            buttonReplace.ForeColor = System.Drawing.SystemColors.HighlightText;
            buttonReplace.Name = "buttonReplace";
            toolTip.SetToolTip(buttonReplace, resources.GetString("buttonReplace.ToolTip"));
            buttonReplace.UseVisualStyleBackColor = false;
            buttonReplace.Click += ButtonReplace_Click;
            // 
            // panel1
            // 
            captureExtender.SetCapture(panel1, true);
            panel1.Controls.Add(groupBoxProjectAlong);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(groupBoxArrows);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(groupBoxCurrentDirection);
            panel1.Controls.Add(label8);
            resources.ApplyResources(panel1, "panel1");
            panel1.Name = "panel1";
            // 
            // groupBoxProjectAlong
            // 
            resources.ApplyResources(groupBoxProjectAlong, "groupBoxProjectAlong");
            captureExtender.SetCapture(groupBoxProjectAlong, true);
            groupBoxProjectAlong.Controls.Add(indexControlPlane);
            groupBoxProjectAlong.Controls.Add(flowLayoutPanelSetPlane);
            groupBoxProjectAlong.Controls.Add(indexControlAxis);
            groupBoxProjectAlong.Controls.Add(flowLayoutPanelSetAxis);
            groupBoxProjectAlong.Name = "groupBoxProjectAlong";
            groupBoxProjectAlong.TabStop = false;
            // 
            // indexControlPlane
            // 
            resources.ApplyResources(indexControlPlane, "indexControlPlane");
            indexControlPlane.BoxWidth = 40;
            indexControlPlane.BoxWidthEnabled = false;
            indexControlPlane.Name = "indexControlPlane";
            toolTip.SetToolTip(indexControlPlane, resources.GetString("indexControlPlane.ToolTip"));
            // 
            // flowLayoutPanelSetPlane
            // 
            resources.ApplyResources(flowLayoutPanelSetPlane, "flowLayoutPanelSetPlane");
            flowLayoutPanelSetPlane.Controls.Add(buttonSetPlane);
            flowLayoutPanelSetPlane.Controls.Add(checkBoxFixePlane);
            flowLayoutPanelSetPlane.Name = "flowLayoutPanelSetPlane";
            // 
            // buttonSetPlane
            // 
            resources.ApplyResources(buttonSetPlane, "buttonSetPlane");
            buttonSetPlane.Name = "buttonSetPlane";
            toolTip.SetToolTip(buttonSetPlane, resources.GetString("buttonSetPlane.ToolTip"));
            buttonSetPlane.UseVisualStyleBackColor = true;
            buttonSetPlane.Click += buttonSetVector_Click;
            // 
            // checkBoxFixePlane
            // 
            resources.ApplyResources(checkBoxFixePlane, "checkBoxFixePlane");
            checkBoxFixePlane.Name = "checkBoxFixePlane";
            toolTip.SetToolTip(checkBoxFixePlane, resources.GetString("checkBoxFixePlane.ToolTip"));
            checkBoxFixePlane.UseVisualStyleBackColor = true;
            checkBoxFixePlane.CheckedChanged += checkBoxFixPlane_CheckedChanged;
            // 
            // indexControlAxis
            // 
            resources.ApplyResources(indexControlAxis, "indexControlAxis");
            indexControlAxis.BoxWidth = 40;
            indexControlAxis.BoxWidthEnabled = false;
            indexControlAxis.Mode = IndexControl.ModeEnum.Axis;
            indexControlAxis.Name = "indexControlAxis";
            toolTip.SetToolTip(indexControlAxis, resources.GetString("indexControlAxis.ToolTip"));
            // 
            // flowLayoutPanelSetAxis
            // 
            resources.ApplyResources(flowLayoutPanelSetAxis, "flowLayoutPanelSetAxis");
            flowLayoutPanelSetAxis.Controls.Add(buttonSetAxis);
            flowLayoutPanelSetAxis.Controls.Add(checkBoxFixAxis);
            flowLayoutPanelSetAxis.Name = "flowLayoutPanelSetAxis";
            // 
            // buttonSetAxis
            // 
            resources.ApplyResources(buttonSetAxis, "buttonSetAxis");
            buttonSetAxis.Name = "buttonSetAxis";
            toolTip.SetToolTip(buttonSetAxis, resources.GetString("buttonSetAxis.ToolTip"));
            buttonSetAxis.UseVisualStyleBackColor = true;
            buttonSetAxis.Click += buttonSetVector_Click;
            // 
            // checkBoxFixAxis
            // 
            resources.ApplyResources(checkBoxFixAxis, "checkBoxFixAxis");
            checkBoxFixAxis.Name = "checkBoxFixAxis";
            toolTip.SetToolTip(checkBoxFixAxis, resources.GetString("checkBoxFixAxis.ToolTip"));
            checkBoxFixAxis.UseVisualStyleBackColor = true;
            checkBoxFixAxis.CheckedChanged += checkBoxFixAxis_CheckedChanged;
            // 
            // panel3
            // 
            resources.ApplyResources(panel3, "panel3");
            panel3.Name = "panel3";
            // 
            // groupBoxArrows
            // 
            captureExtender.SetCapture(groupBoxArrows, true);
            groupBoxArrows.Controls.Add(tableLayoutPanel1);
            groupBoxArrows.Controls.Add(panelArrowStep);
            groupBoxArrows.Controls.Add(checkBoxAnimation);
            resources.ApplyResources(groupBoxArrows, "groupBoxArrows");
            groupBoxArrows.Name = "groupBoxArrows";
            groupBoxArrows.TabStop = false;
            // 
            // tableLayoutPanel1
            // 
            resources.ApplyResources(tableLayoutPanel1, "tableLayoutPanel1");
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 1, 1);
            tableLayoutPanel1.Controls.Add(buttonTopLeft, 0, 0);
            tableLayoutPanel1.Controls.Add(buttonLeft, 0, 1);
            tableLayoutPanel1.Controls.Add(buttonBottomLeft, 0, 2);
            tableLayoutPanel1.Controls.Add(buttonBottom, 1, 2);
            tableLayoutPanel1.Controls.Add(buttonBottomRight, 2, 2);
            tableLayoutPanel1.Controls.Add(buttonTop, 1, 0);
            tableLayoutPanel1.Controls.Add(buttonTopRight, 2, 0);
            tableLayoutPanel1.Controls.Add(buttonRight, 2, 1);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            // 
            // tableLayoutPanel2
            // 
            resources.ApplyResources(tableLayoutPanel2, "tableLayoutPanel2");
            tableLayoutPanel2.Controls.Add(buttonAntiClock, 1, 0);
            tableLayoutPanel2.Controls.Add(buttonClock, 0, 0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            // 
            // buttonAntiClock
            // 
            resources.ApplyResources(buttonAntiClock, "buttonAntiClock");
            buttonAntiClock.Name = "buttonAntiClock";
            toolTip.SetToolTip(buttonAntiClock, resources.GetString("buttonAntiClock.ToolTip"));
            buttonAntiClock.UseVisualStyleBackColor = true;
            buttonAntiClock.Click += ButtonDirection_Click;
            // 
            // buttonClock
            // 
            resources.ApplyResources(buttonClock, "buttonClock");
            buttonClock.Name = "buttonClock";
            toolTip.SetToolTip(buttonClock, resources.GetString("buttonClock.ToolTip"));
            buttonClock.UseVisualStyleBackColor = true;
            buttonClock.Click += ButtonDirection_Click;
            // 
            // buttonTopLeft
            // 
            resources.ApplyResources(buttonTopLeft, "buttonTopLeft");
            buttonTopLeft.Name = "buttonTopLeft";
            toolTip.SetToolTip(buttonTopLeft, resources.GetString("buttonTopLeft.ToolTip"));
            buttonTopLeft.UseVisualStyleBackColor = true;
            buttonTopLeft.Click += ButtonDirection_Click;
            // 
            // buttonLeft
            // 
            resources.ApplyResources(buttonLeft, "buttonLeft");
            buttonLeft.Name = "buttonLeft";
            toolTip.SetToolTip(buttonLeft, resources.GetString("buttonLeft.ToolTip"));
            buttonLeft.UseVisualStyleBackColor = true;
            buttonLeft.Click += ButtonDirection_Click;
            // 
            // buttonBottomLeft
            // 
            resources.ApplyResources(buttonBottomLeft, "buttonBottomLeft");
            buttonBottomLeft.Name = "buttonBottomLeft";
            toolTip.SetToolTip(buttonBottomLeft, resources.GetString("buttonBottomLeft.ToolTip"));
            buttonBottomLeft.UseVisualStyleBackColor = false;
            buttonBottomLeft.Click += ButtonDirection_Click;
            // 
            // buttonBottom
            // 
            resources.ApplyResources(buttonBottom, "buttonBottom");
            buttonBottom.Name = "buttonBottom";
            toolTip.SetToolTip(buttonBottom, resources.GetString("buttonBottom.ToolTip"));
            buttonBottom.UseVisualStyleBackColor = true;
            buttonBottom.Click += ButtonDirection_Click;
            // 
            // buttonBottomRight
            // 
            resources.ApplyResources(buttonBottomRight, "buttonBottomRight");
            buttonBottomRight.Name = "buttonBottomRight";
            toolTip.SetToolTip(buttonBottomRight, resources.GetString("buttonBottomRight.ToolTip"));
            buttonBottomRight.UseVisualStyleBackColor = true;
            buttonBottomRight.Click += ButtonDirection_Click;
            // 
            // buttonTop
            // 
            resources.ApplyResources(buttonTop, "buttonTop");
            buttonTop.Name = "buttonTop";
            toolTip.SetToolTip(buttonTop, resources.GetString("buttonTop.ToolTip"));
            buttonTop.UseVisualStyleBackColor = false;
            buttonTop.Click += ButtonDirection_Click;
            // 
            // buttonTopRight
            // 
            resources.ApplyResources(buttonTopRight, "buttonTopRight");
            buttonTopRight.Name = "buttonTopRight";
            toolTip.SetToolTip(buttonTopRight, resources.GetString("buttonTopRight.ToolTip"));
            buttonTopRight.UseVisualStyleBackColor = false;
            buttonTopRight.Click += ButtonDirection_Click;
            // 
            // buttonRight
            // 
            resources.ApplyResources(buttonRight, "buttonRight");
            buttonRight.Name = "buttonRight";
            toolTip.SetToolTip(buttonRight, resources.GetString("buttonRight.ToolTip"));
            buttonRight.UseVisualStyleBackColor = false;
            buttonRight.Click += ButtonDirection_Click;
            // 
            // panelArrowStep
            // 
            resources.ApplyResources(panelArrowStep, "panelArrowStep");
            panelArrowStep.Controls.Add(numericBoxStep);
            panelArrowStep.Name = "panelArrowStep";
            // 
            // numericBoxStep
            // 
            numericBoxStep.BackColor = System.Drawing.SystemColors.Control;
            resources.ApplyResources(numericBoxStep, "numericBoxStep");
            numericBoxStep.Maximum = 360D;
            numericBoxStep.Minimum = 0.001D;
            numericBoxStep.Name = "numericBoxStep";
            numericBoxStep.ShowUpDown = true;
            numericBoxStep.SmartIncrement = true;
            toolTip.SetToolTip(numericBoxStep, resources.GetString("numericBoxStep.ToolTip"));
            numericBoxStep.Value = 10D;
            // 
            // checkBoxAnimation
            // 
            resources.ApplyResources(checkBoxAnimation, "checkBoxAnimation");
            checkBoxAnimation.Name = "checkBoxAnimation";
            toolTip.SetToolTip(checkBoxAnimation, resources.GetString("checkBoxAnimation.ToolTip"));
            checkBoxAnimation.UseVisualStyleBackColor = true;
            checkBoxAnimation.CheckedChanged += CheckBoxAnimation_CheckedChanged;
            // 
            // panel2
            // 
            resources.ApplyResources(panel2, "panel2");
            panel2.Name = "panel2";
            // 
            // groupBoxCurrentDirection
            // 
            resources.ApplyResources(groupBoxCurrentDirection, "groupBoxCurrentDirection");
            captureExtender.SetCapture(groupBoxCurrentDirection, true);
            groupBoxCurrentDirection.Controls.Add(panelCrystalDirection);
            groupBoxCurrentDirection.Controls.Add(labelCurrentIndex);
            groupBoxCurrentDirection.Name = "groupBoxCurrentDirection";
            groupBoxCurrentDirection.TabStop = false;
            toolTip.SetToolTip(groupBoxCurrentDirection, resources.GetString("groupBoxCurrentDirection.ToolTip"));
            // 
            // panelCrystalDirection
            // 
            resources.ApplyResources(panelCrystalDirection, "panelCrystalDirection");
            panelCrystalDirection.Controls.Add(tableLayoutPanel3);
            panelCrystalDirection.Controls.Add(label7);
            panelCrystalDirection.Controls.Add(buttonReset);
            panelCrystalDirection.Controls.Add(numericBoxMaxUVW);
            panelCrystalDirection.Name = "panelCrystalDirection";
            // 
            // tableLayoutPanel3
            // 
            resources.ApplyResources(tableLayoutPanel3, "tableLayoutPanel3");
            tableLayoutPanel3.Controls.Add(label6, 2, 2);
            tableLayoutPanel3.Controls.Add(numericBoxEulerPsi, 1, 2);
            tableLayoutPanel3.Controls.Add(label2, 2, 0);
            tableLayoutPanel3.Controls.Add(numericBoxEulerTheta, 1, 1);
            tableLayoutPanel3.Controls.Add(numericBoxEulerPhi, 1, 0);
            tableLayoutPanel3.Controls.Add(label5, 2, 1);
            tableLayoutPanel3.Controls.Add(labelLaTex1, 0, 1);
            tableLayoutPanel3.Controls.Add(labelLaTex2, 0, 2);
            tableLayoutPanel3.Controls.Add(labelLaTex3, 0, 0);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            // 
            // label6
            // 
            resources.ApplyResources(label6, "label6");
            label6.Name = "label6";
            toolTip.SetToolTip(label6, resources.GetString("label6.ToolTip"));
            // 
            // numericBoxEulerPsi
            // 
            numericBoxEulerPsi.BackColor = System.Drawing.SystemColors.Control;
            numericBoxEulerPsi.DecimalPlaces = 3;
            resources.ApplyResources(numericBoxEulerPsi, "numericBoxEulerPsi");
            numericBoxEulerPsi.Maximum = 360D;
            numericBoxEulerPsi.Minimum = -360D;
            numericBoxEulerPsi.Name = "numericBoxEulerPsi";
            numericBoxEulerPsi.ShowUpDown = true;
            toolTip.SetToolTip(numericBoxEulerPsi, resources.GetString("numericBoxEulerPsi.ToolTip"));
            numericBoxEulerPsi.ValueChanged += numericBoxEulerAngle_ValueChanged;
            // 
            // label2
            // 
            resources.ApplyResources(label2, "label2");
            label2.Name = "label2";
            toolTip.SetToolTip(label2, resources.GetString("label2.ToolTip"));
            // 
            // numericBoxEulerTheta
            // 
            numericBoxEulerTheta.BackColor = System.Drawing.SystemColors.Control;
            numericBoxEulerTheta.DecimalPlaces = 3;
            resources.ApplyResources(numericBoxEulerTheta, "numericBoxEulerTheta");
            numericBoxEulerTheta.Maximum = 360D;
            numericBoxEulerTheta.Minimum = -360D;
            numericBoxEulerTheta.Name = "numericBoxEulerTheta";
            numericBoxEulerTheta.ShowUpDown = true;
            toolTip.SetToolTip(numericBoxEulerTheta, resources.GetString("numericBoxEulerTheta.ToolTip"));
            numericBoxEulerTheta.ValueChanged += numericBoxEulerAngle_ValueChanged;
            // 
            // numericBoxEulerPhi
            // 
            numericBoxEulerPhi.BackColor = System.Drawing.SystemColors.Control;
            numericBoxEulerPhi.DecimalPlaces = 3;
            resources.ApplyResources(numericBoxEulerPhi, "numericBoxEulerPhi");
            numericBoxEulerPhi.Maximum = 360D;
            numericBoxEulerPhi.Minimum = -360D;
            numericBoxEulerPhi.Name = "numericBoxEulerPhi";
            numericBoxEulerPhi.ShowUpDown = true;
            toolTip.SetToolTip(numericBoxEulerPhi, resources.GetString("numericBoxEulerPhi.ToolTip"));
            numericBoxEulerPhi.ValueChanged += numericBoxEulerAngle_ValueChanged;
            // 
            // label5
            // 
            resources.ApplyResources(label5, "label5");
            label5.Name = "label5";
            toolTip.SetToolTip(label5, resources.GetString("label5.ToolTip"));
            // 
            // labelLaTex1
            // 
            resources.ApplyResources(labelLaTex1, "labelLaTex1");
            labelLaTex1.Name = "labelLaTex1";
            labelLaTex1.Thickness = 0.5D;
            // 
            // labelLaTex2
            // 
            resources.ApplyResources(labelLaTex2, "labelLaTex2");
            labelLaTex2.Name = "labelLaTex2";
            labelLaTex2.Thickness = 0.5D;
            // 
            // labelLaTex3
            // 
            resources.ApplyResources(labelLaTex3, "labelLaTex3");
            labelLaTex3.Name = "labelLaTex3";
            labelLaTex3.Thickness = 0.5D;
            // 
            // label7
            // 
            resources.ApplyResources(label7, "label7");
            label7.Name = "label7";
            toolTip.SetToolTip(label7, resources.GetString("label7.ToolTip"));
            // 
            // buttonReset
            // 
            resources.ApplyResources(buttonReset, "buttonReset");
            buttonReset.Name = "buttonReset";
            toolTip.SetToolTip(buttonReset, resources.GetString("buttonReset.ToolTip"));
            buttonReset.UseVisualStyleBackColor = true;
            buttonReset.Click += ButtonReset_Click;
            // 
            // numericBoxMaxUVW
            // 
            numericBoxMaxUVW.BackColor = System.Drawing.SystemColors.Control;
            numericBoxMaxUVW.DecimalPlaces = 0;
            resources.ApplyResources(numericBoxMaxUVW, "numericBoxMaxUVW");
            numericBoxMaxUVW.Maximum = 100D;
            numericBoxMaxUVW.Minimum = 1D;
            numericBoxMaxUVW.Name = "numericBoxMaxUVW";
            numericBoxMaxUVW.ShowUpDown = true;
            numericBoxMaxUVW.SkipEventDuringInput = false;
            toolTip.SetToolTip(numericBoxMaxUVW, resources.GetString("numericBoxMaxUVW.ToolTip"));
            numericBoxMaxUVW.Value = 30D;
            numericBoxMaxUVW.ValueChanged += numericBoxMaxUVW_ValueChanged;
            // 
            // labelCurrentIndex
            // 
            resources.ApplyResources(labelCurrentIndex, "labelCurrentIndex");
            labelCurrentIndex.BackColor = System.Drawing.Color.Transparent;
            labelCurrentIndex.Name = "labelCurrentIndex";
            toolTip.SetToolTip(labelCurrentIndex, resources.GetString("labelCurrentIndex.ToolTip"));
            labelCurrentIndex.DoubleClick += labelCurrentIndex_DoubleClick;
            // 
            // label8
            // 
            resources.ApplyResources(label8, "label8");
            label8.Name = "label8";
            // 
            // toolStrip1
            // 
            captureExtender.SetCapture(toolStrip1, true);
            resources.ApplyResources(toolStrip1, "toolStrip1");
            toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { toolStripLabel1, toolStripSeparator15, toolStripButtonDatabase, toolStripSeparator14, toolStripButtonSymmetryInformation, toolStripSeparator9, toolStripButtonBeamInteraction, toolStripSeparator12, toolStripButtonRotation, toolStripSeparator8, toolStripButtonStructureViewer, toolStripSeparator1, toolStripButtonStereonet, toolStripSeparator7, toolStripButtonDiffractionSingle, toolStripSeparator4, toolStripButtonTrajectorySimulator, toolStripSeparator10, toolStripButtonImageSimulator, toolStripSeparator13, toolStripButtonSpotIDv1, toolStripSeparator2, toolStripButtonSpotIDv2, toolStripSeparator24, toolStripButtonEBSD, toolStripSeparator19, toolStripButtonDiffractionPoly });
            toolStrip1.Name = "toolStrip1";
            toolStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            // 
            // toolStripLabel1
            // 
            resources.ApplyResources(toolStripLabel1, "toolStripLabel1");
            toolStripLabel1.Name = "toolStripLabel1";
            // 
            // toolStripSeparator15
            // 
            toolStripSeparator15.Name = "toolStripSeparator15";
            resources.ApplyResources(toolStripSeparator15, "toolStripSeparator15");
            // 
            // toolStripButtonDatabase
            // 
            resources.ApplyResources(toolStripButtonDatabase, "toolStripButtonDatabase");
            toolStripButtonDatabase.DoubleClickEnabled = true; // 260801Cl 追加: false だとダブルクリックが 2 回のシングルクリック扱いになり、開いて即閉じるだけになる
            toolStripButtonDatabase.Name = "toolStripButtonDatabase";
            toolStripButtonDatabase.MouseDown += toolStripButtons_MouseDown;
            // 
            // toolStripSeparator14
            // 
            toolStripSeparator14.ForeColor = System.Drawing.SystemColors.ActiveBorder;
            toolStripSeparator14.Name = "toolStripSeparator14";
            resources.ApplyResources(toolStripSeparator14, "toolStripSeparator14");
            // 
            // toolStripButtonSymmetryInformation
            // 
            resources.ApplyResources(toolStripButtonSymmetryInformation, "toolStripButtonSymmetryInformation");
            toolStripButtonSymmetryInformation.DoubleClickEnabled = true; // 260801Cl 追加: false だとダブルクリックが 2 回のシングルクリック扱いになり、開いて即閉じるだけになる
            toolStripButtonSymmetryInformation.Name = "toolStripButtonSymmetryInformation";
            toolStripButtonSymmetryInformation.MouseDown += toolStripButtons_MouseDown;
            // 
            // toolStripSeparator9
            // 
            toolStripSeparator9.Name = "toolStripSeparator9";
            resources.ApplyResources(toolStripSeparator9, "toolStripSeparator9");
            // 
            // toolStripButtonBeamInteraction
            // 
            resources.ApplyResources(toolStripButtonBeamInteraction, "toolStripButtonBeamInteraction");
            toolStripButtonBeamInteraction.DoubleClickEnabled = true; // 260801Cl 追加: false だとダブルクリックが 2 回のシングルクリック扱いになり、開いて即閉じるだけになる
            toolStripButtonBeamInteraction.Name = "toolStripButtonBeamInteraction";
            toolStripButtonBeamInteraction.MouseDown += toolStripButtons_MouseDown;
            // 
            // toolStripSeparator12
            // 
            toolStripSeparator12.Name = "toolStripSeparator12";
            resources.ApplyResources(toolStripSeparator12, "toolStripSeparator12");
            // 
            // toolStripButtonRotation
            // 
            resources.ApplyResources(toolStripButtonRotation, "toolStripButtonRotation");
            toolStripButtonRotation.DoubleClickEnabled = true; // 260801Cl 追加: false だとダブルクリックが 2 回のシングルクリック扱いになり、開いて即閉じるだけになる
            toolStripButtonRotation.Name = "toolStripButtonRotation";
            toolStripButtonRotation.MouseDown += toolStripButtons_MouseDown;
            // 
            // toolStripSeparator8
            // 
            toolStripSeparator8.Name = "toolStripSeparator8";
            resources.ApplyResources(toolStripSeparator8, "toolStripSeparator8");
            // 
            // toolStripButtonStructureViewer
            // 
            toolStripButtonStructureViewer.DoubleClickEnabled = true;
            resources.ApplyResources(toolStripButtonStructureViewer, "toolStripButtonStructureViewer");
            toolStripButtonStructureViewer.Name = "toolStripButtonStructureViewer";
            toolStripButtonStructureViewer.Overflow = System.Windows.Forms.ToolStripItemOverflow.Never;
            toolStripButtonStructureViewer.MouseDown += toolStripButtons_MouseDown;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            resources.ApplyResources(toolStripSeparator1, "toolStripSeparator1");
            // 
            // toolStripButtonStereonet
            // 
            resources.ApplyResources(toolStripButtonStereonet, "toolStripButtonStereonet");
            toolStripButtonStereonet.DoubleClickEnabled = true; // 260801Cl 追加: false だとダブルクリックが 2 回のシングルクリック扱いになり、開いて即閉じるだけになる
            toolStripButtonStereonet.Name = "toolStripButtonStereonet";
            toolStripButtonStereonet.MouseDown += toolStripButtons_MouseDown;
            // 
            // toolStripSeparator7
            // 
            toolStripSeparator7.Name = "toolStripSeparator7";
            resources.ApplyResources(toolStripSeparator7, "toolStripSeparator7");
            // 
            // toolStripButtonDiffractionSingle
            // 
            resources.ApplyResources(toolStripButtonDiffractionSingle, "toolStripButtonDiffractionSingle");
            toolStripButtonDiffractionSingle.DoubleClickEnabled = true; // 260801Cl 追加: false だとダブルクリックが 2 回のシングルクリック扱いになり、開いて即閉じるだけになる
            toolStripButtonDiffractionSingle.Name = "toolStripButtonDiffractionSingle";
            toolStripButtonDiffractionSingle.MouseDown += toolStripButtons_MouseDown;
            // 
            // toolStripSeparator4
            // 
            toolStripSeparator4.Name = "toolStripSeparator4";
            resources.ApplyResources(toolStripSeparator4, "toolStripSeparator4");
            // 
            // toolStripButtonTrajectorySimulator
            // 
            resources.ApplyResources(toolStripButtonTrajectorySimulator, "toolStripButtonTrajectorySimulator");
            toolStripButtonTrajectorySimulator.DoubleClickEnabled = true; // 260801Cl 追加: false だとダブルクリックが 2 回のシングルクリック扱いになり、開いて即閉じるだけになる
            toolStripButtonTrajectorySimulator.Name = "toolStripButtonTrajectorySimulator";
            toolStripButtonTrajectorySimulator.MouseDown += toolStripButtons_MouseDown;
            // 
            // toolStripSeparator10
            // 
            toolStripSeparator10.Name = "toolStripSeparator10";
            resources.ApplyResources(toolStripSeparator10, "toolStripSeparator10");
            // 
            // toolStripButtonImageSimulator
            // 
            resources.ApplyResources(toolStripButtonImageSimulator, "toolStripButtonImageSimulator");
            toolStripButtonImageSimulator.DoubleClickEnabled = true; // 260801Cl 追加: false だとダブルクリックが 2 回のシングルクリック扱いになり、開いて即閉じるだけになる
            toolStripButtonImageSimulator.Name = "toolStripButtonImageSimulator";
            toolStripButtonImageSimulator.MouseDown += toolStripButtons_MouseDown;
            // 
            // toolStripSeparator13
            // 
            toolStripSeparator13.Name = "toolStripSeparator13";
            resources.ApplyResources(toolStripSeparator13, "toolStripSeparator13");
            // 
            // toolStripButtonSpotIDv1
            // 
            resources.ApplyResources(toolStripButtonSpotIDv1, "toolStripButtonSpotIDv1");
            toolStripButtonSpotIDv1.DoubleClickEnabled = true; // 260801Cl 追加: false だとダブルクリックが 2 回のシングルクリック扱いになり、開いて即閉じるだけになる
            toolStripButtonSpotIDv1.Name = "toolStripButtonSpotIDv1";
            toolStripButtonSpotIDv1.MouseDown += toolStripButtons_MouseDown;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            resources.ApplyResources(toolStripSeparator2, "toolStripSeparator2");
            // 
            // toolStripButtonSpotIDv2
            // 
            resources.ApplyResources(toolStripButtonSpotIDv2, "toolStripButtonSpotIDv2");
            toolStripButtonSpotIDv2.DoubleClickEnabled = true; // 260801Cl 追加: false だとダブルクリックが 2 回のシングルクリック扱いになり、開いて即閉じるだけになる
            toolStripButtonSpotIDv2.Name = "toolStripButtonSpotIDv2";
            toolStripButtonSpotIDv2.MouseDown += toolStripButtons_MouseDown;
            // 
            // toolStripSeparator24
            // 
            toolStripSeparator24.Name = "toolStripSeparator24";
            resources.ApplyResources(toolStripSeparator24, "toolStripSeparator24");
            // 
            // toolStripButtonEBSD
            // 
            resources.ApplyResources(toolStripButtonEBSD, "toolStripButtonEBSD");
            toolStripButtonEBSD.DoubleClickEnabled = true; // 260801Cl 追加: false だとダブルクリックが 2 回のシングルクリック扱いになり、開いて即閉じるだけになる
            toolStripButtonEBSD.Name = "toolStripButtonEBSD";
            toolStripButtonEBSD.MouseDown += toolStripButtons_MouseDown;
            // 
            // toolStripSeparator19
            // 
            toolStripSeparator19.Name = "toolStripSeparator19";
            resources.ApplyResources(toolStripSeparator19, "toolStripSeparator19");
            // 
            // toolStripButtonDiffractionPoly
            // 
            resources.ApplyResources(toolStripButtonDiffractionPoly, "toolStripButtonDiffractionPoly");
            toolStripButtonDiffractionPoly.DoubleClickEnabled = true; // 260801Cl 追加: false だとダブルクリックが 2 回のシングルクリック扱いになり、開いて即閉じるだけになる
            toolStripButtonDiffractionPoly.Name = "toolStripButtonDiffractionPoly";
            toolStripButtonDiffractionPoly.CheckedChanged += toolStripButtonPolycrystallineDiffraction_CheckedChanged;
            toolStripButtonDiffractionPoly.MouseDown += toolStripButtons_MouseDown;
            // 
            // menuStrip1
            // 
            resources.ApplyResources(menuStrip1, "menuStrip1");
            menuStrip1.GripMargin = new System.Windows.Forms.Padding(3, 3, 0, 3);
            menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { fileToolStripMenuItem, optionToolStripMenuItem, helpToolStripMenuItem, languageToolStripMenuItem, macroToolStripMenuItem });
            menuStrip1.Name = "menuStrip1";
            menuStrip1.ShowItemToolTips = true;
            // 
            // fileToolStripMenuItem
            // 
            captureExtender.SetCapture(fileToolStripMenuItem, true);
            fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { readCrystalDataToolStripMenuItem, readCrystalDataAndAddToolStripMenuItem, toolStripMenuItemReadInitialCrystalList, toolStripSeparator21, readCrystalFromCIFOrAMCFileToolStripMenuItem, toolStripSeparator6, saveCrystalDataToolStripMenuItem, toolStripMenuItemExportCIF, toolStripSeparator5, toolStripMenuItem1, toolStripSeparator3, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            resources.ApplyResources(fileToolStripMenuItem, "fileToolStripMenuItem");
            // 
            // readCrystalDataToolStripMenuItem
            // 
            readCrystalDataToolStripMenuItem.Name = "readCrystalDataToolStripMenuItem";
            resources.ApplyResources(readCrystalDataToolStripMenuItem, "readCrystalDataToolStripMenuItem");
            readCrystalDataToolStripMenuItem.Click += readCrystalDataToolStripMenuItem_Click;
            // 
            // readCrystalDataAndAddToolStripMenuItem
            // 
            readCrystalDataAndAddToolStripMenuItem.Name = "readCrystalDataAndAddToolStripMenuItem";
            resources.ApplyResources(readCrystalDataAndAddToolStripMenuItem, "readCrystalDataAndAddToolStripMenuItem");
            readCrystalDataAndAddToolStripMenuItem.Click += readCrystalDataAndAddtoolStripMenuItem_Click;
            // 
            // toolStripMenuItemReadInitialCrystalList
            // 
            toolStripMenuItemReadInitialCrystalList.Name = "toolStripMenuItemReadInitialCrystalList";
            resources.ApplyResources(toolStripMenuItemReadInitialCrystalList, "toolStripMenuItemReadInitialCrystalList");
            toolStripMenuItemReadInitialCrystalList.Click += ToolStripMenuItemReadInitialCrystalList_Click;
            // 
            // toolStripSeparator21
            // 
            toolStripSeparator21.Name = "toolStripSeparator21";
            resources.ApplyResources(toolStripSeparator21, "toolStripSeparator21");
            // 
            // readCrystalFromCIFOrAMCFileToolStripMenuItem
            // 
            readCrystalFromCIFOrAMCFileToolStripMenuItem.Name = "readCrystalFromCIFOrAMCFileToolStripMenuItem";
            resources.ApplyResources(readCrystalFromCIFOrAMCFileToolStripMenuItem, "readCrystalFromCIFOrAMCFileToolStripMenuItem");
            readCrystalFromCIFOrAMCFileToolStripMenuItem.Click += readCrystalFromCIFOrAMCFileToolStripMenuItem_Click;
            // 
            // toolStripSeparator6
            // 
            toolStripSeparator6.Name = "toolStripSeparator6";
            resources.ApplyResources(toolStripSeparator6, "toolStripSeparator6");
            // 
            // saveCrystalDataToolStripMenuItem
            // 
            saveCrystalDataToolStripMenuItem.Name = "saveCrystalDataToolStripMenuItem";
            resources.ApplyResources(saveCrystalDataToolStripMenuItem, "saveCrystalDataToolStripMenuItem");
            saveCrystalDataToolStripMenuItem.Click += SaveCrystalDataToolStripMenuItem_Click;
            // 
            // toolStripMenuItemExportCIF
            // 
            toolStripMenuItemExportCIF.Name = "toolStripMenuItemExportCIF";
            resources.ApplyResources(toolStripMenuItemExportCIF, "toolStripMenuItemExportCIF");
            toolStripMenuItemExportCIF.Click += toolStripMenuItemExportCIF_Click;
            // 
            // toolStripSeparator5
            // 
            toolStripSeparator5.Name = "toolStripSeparator5";
            resources.ApplyResources(toolStripSeparator5, "toolStripSeparator5");
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            resources.ApplyResources(toolStripMenuItem1, "toolStripMenuItem1");
            toolStripMenuItem1.Click += toolStripMenuItem1_Click;
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            resources.ApplyResources(toolStripSeparator3, "toolStripSeparator3");
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            resources.ApplyResources(exitToolStripMenuItem, "exitToolStripMenuItem");
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // optionToolStripMenuItem
            // 
            captureExtender.SetCapture(optionToolStripMenuItem, true);
            // 261213Ch 変更前: optionToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { toolTipToolStripMenuItem, toolStripMenuItemDarkMode, toolStripSeparator11, toolStripMenuItemUseMillerBravais, toolStripMenuItemIonicScattering, toolStripMenuItemTensorAbsorption, toolStripMenuItemMacroPipeListener, toolStripSeparatorCapture, resetRegistryToolStripMenuItem, toolStripMenuItemDisableNative, disableOpneGLToolStripMenuItem, toolStripMenuItemDisableTextRendering, toolStripSeparator23, captureGUIToolStripMenuItem, powderDiffractionFunctionToolStripMenuItem });
            optionToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { toolTipToolStripMenuItem, toolStripMenuItemDarkMode, toolStripSeparator11, toolStripMenuItemUseMillerBravais, toolStripMenuItemIonicScattering, toolStripMenuItemTensorAbsorption, toolStripMenuItemMacroPipeListener, toolStripMenuItemMcpSetup, toolStripSeparatorCapture, resetRegistryToolStripMenuItem, toolStripMenuItemDisableNative, disableOpneGLToolStripMenuItem, toolStripMenuItemDisableTextRendering, toolStripSeparator23, captureGUIToolStripMenuItem, powderDiffractionFunctionToolStripMenuItem });
            optionToolStripMenuItem.Name = "optionToolStripMenuItem";
            resources.ApplyResources(optionToolStripMenuItem, "optionToolStripMenuItem");
            // 
            // toolTipToolStripMenuItem
            // 
            toolTipToolStripMenuItem.Checked = true;
            toolTipToolStripMenuItem.CheckOnClick = true;
            toolTipToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            toolTipToolStripMenuItem.Name = "toolTipToolStripMenuItem";
            resources.ApplyResources(toolTipToolStripMenuItem, "toolTipToolStripMenuItem");
            toolTipToolStripMenuItem.CheckedChanged += toolTipToolStripMenuItem_CheckedChanged;
            // 
            // toolStripMenuItemDarkMode
            // 
            toolStripMenuItemDarkMode.CheckOnClick = true;
            toolStripMenuItemDarkMode.Name = "toolStripMenuItemDarkMode";
            resources.ApplyResources(toolStripMenuItemDarkMode, "toolStripMenuItemDarkMode");
            toolStripMenuItemDarkMode.CheckedChanged += toolStripMenuItemDarkMode_CheckedChanged;
            // 
            // toolStripSeparator11
            // 
            toolStripSeparator11.Name = "toolStripSeparator11";
            resources.ApplyResources(toolStripSeparator11, "toolStripSeparator11");
            // 
            // toolStripMenuItemUseMillerBravais
            // 
            toolStripMenuItemUseMillerBravais.CheckOnClick = true;
            toolStripMenuItemUseMillerBravais.Name = "toolStripMenuItemUseMillerBravais";
            resources.ApplyResources(toolStripMenuItemUseMillerBravais, "toolStripMenuItemUseMillerBravais");
            toolStripMenuItemUseMillerBravais.CheckedChanged += toolStripMenuItemUseMillerBravais_CheckedChanged;
            // 
            // toolStripMenuItemIonicScattering
            // 
            toolStripMenuItemIonicScattering.CheckOnClick = true;
            toolStripMenuItemIonicScattering.Name = "toolStripMenuItemIonicScattering";
            resources.ApplyResources(toolStripMenuItemIonicScattering, "toolStripMenuItemIonicScattering");
            toolStripMenuItemIonicScattering.CheckedChanged += toolStripMenuItemIonicScattering_CheckedChanged;
            // 
            // toolStripMenuItemTensorAbsorption
            // 
            toolStripMenuItemTensorAbsorption.Checked = true;
            toolStripMenuItemTensorAbsorption.CheckOnClick = true;
            toolStripMenuItemTensorAbsorption.CheckState = System.Windows.Forms.CheckState.Checked;
            toolStripMenuItemTensorAbsorption.Name = "toolStripMenuItemTensorAbsorption";
            resources.ApplyResources(toolStripMenuItemTensorAbsorption, "toolStripMenuItemTensorAbsorption");
            toolStripMenuItemTensorAbsorption.CheckedChanged += toolStripMenuItemTensorAbsorption_CheckedChanged;
            // 
            // toolStripMenuItemMacroPipeListener
            // 
            toolStripMenuItemMacroPipeListener.CheckOnClick = true;
            toolStripMenuItemMacroPipeListener.Name = "toolStripMenuItemMacroPipeListener";
            resources.ApplyResources(toolStripMenuItemMacroPipeListener, "toolStripMenuItemMacroPipeListener");
            toolStripMenuItemMacroPipeListener.CheckedChanged += toolStripMenuItemMacroPipeListener_CheckedChanged;
            //
            // toolStripMenuItemMcpSetup (261213Ch 追加)
            //
            toolStripMenuItemMcpSetup.Name = "toolStripMenuItemMcpSetup";
            resources.ApplyResources(toolStripMenuItemMcpSetup, "toolStripMenuItemMcpSetup");
            toolStripMenuItemMcpSetup.Click += toolStripMenuItemMcpSetup_Click;
            // 
            // toolStripSeparatorCapture
            // 
            toolStripSeparatorCapture.Name = "toolStripSeparatorCapture";
            resources.ApplyResources(toolStripSeparatorCapture, "toolStripSeparatorCapture");
            // 
            // resetRegistryToolStripMenuItem
            // 
            resetRegistryToolStripMenuItem.CheckOnClick = true;
            resetRegistryToolStripMenuItem.Name = "resetRegistryToolStripMenuItem";
            resources.ApplyResources(resetRegistryToolStripMenuItem, "resetRegistryToolStripMenuItem");
            // 
            // toolStripMenuItemDisableNative
            // 
            toolStripMenuItemDisableNative.CheckOnClick = true;
            toolStripMenuItemDisableNative.Name = "toolStripMenuItemDisableNative";
            resources.ApplyResources(toolStripMenuItemDisableNative, "toolStripMenuItemDisableNative");
            // 
            // disableOpneGLToolStripMenuItem
            // 
            disableOpneGLToolStripMenuItem.CheckOnClick = true;
            disableOpneGLToolStripMenuItem.Name = "disableOpneGLToolStripMenuItem";
            resources.ApplyResources(disableOpneGLToolStripMenuItem, "disableOpneGLToolStripMenuItem");
            // 
            // toolStripMenuItemDisableTextRendering
            // 
            toolStripMenuItemDisableTextRendering.CheckOnClick = true;
            toolStripMenuItemDisableTextRendering.Name = "toolStripMenuItemDisableTextRendering";
            resources.ApplyResources(toolStripMenuItemDisableTextRendering, "toolStripMenuItemDisableTextRendering");
            // 
            // toolStripSeparator23
            // 
            toolStripSeparator23.Name = "toolStripSeparator23";
            resources.ApplyResources(toolStripSeparator23, "toolStripSeparator23");
            // 
            // captureGUIToolStripMenuItem
            // 
            captureGUIToolStripMenuItem.Name = "captureGUIToolStripMenuItem";
            resources.ApplyResources(captureGUIToolStripMenuItem, "captureGUIToolStripMenuItem");
            captureGUIToolStripMenuItem.Click += captureGUIToolStripMenuItem_Click;
            // 
            // powderDiffractionFunctionToolStripMenuItem
            // 
            powderDiffractionFunctionToolStripMenuItem.CheckOnClick = true;
            powderDiffractionFunctionToolStripMenuItem.Name = "powderDiffractionFunctionToolStripMenuItem";
            resources.ApplyResources(powderDiffractionFunctionToolStripMenuItem, "powderDiffractionFunctionToolStripMenuItem");
            powderDiffractionFunctionToolStripMenuItem.CheckedChanged += powderDiffractionFunctionsToolStripMenuItem_CheckedChanged;
            powderDiffractionFunctionToolStripMenuItem.Visible = false; // 261221Cl 追加: 粉末回折は ReciPro から外し、PDIndexer の機能にする (作者 12-21)。今回はメニューを隠すだけ
            // 
            // helpToolStripMenuItem
            // 
            captureExtender.SetCapture(helpToolStripMenuItem, true);
            helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { checkUpdatesToolStripMenuItem, toolStripSeparator16, hintToolStripMenuItem, versionHistoryToolStripMenuItem, licenseToolStripMenuItem, toolStripSeparator18, githubPageToolStripMenuItem, reportBugsRequestsOrCommentsToolStripMenuItem1, toolStripSeparator17, helpwebToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            resources.ApplyResources(helpToolStripMenuItem, "helpToolStripMenuItem");
            // 
            // checkUpdatesToolStripMenuItem
            // 
            checkUpdatesToolStripMenuItem.Name = "checkUpdatesToolStripMenuItem";
            resources.ApplyResources(checkUpdatesToolStripMenuItem, "checkUpdatesToolStripMenuItem");
            checkUpdatesToolStripMenuItem.Click += checkUpdatesToolStripMenuItem_Click;
            // 
            // toolStripSeparator16
            // 
            toolStripSeparator16.Name = "toolStripSeparator16";
            resources.ApplyResources(toolStripSeparator16, "toolStripSeparator16");
            // 
            // hintToolStripMenuItem
            // 
            hintToolStripMenuItem.Name = "hintToolStripMenuItem";
            resources.ApplyResources(hintToolStripMenuItem, "hintToolStripMenuItem");
            hintToolStripMenuItem.Click += hintToolStripMenuItem_Click;
            // 
            // versionHistoryToolStripMenuItem
            // 
            versionHistoryToolStripMenuItem.Name = "versionHistoryToolStripMenuItem";
            resources.ApplyResources(versionHistoryToolStripMenuItem, "versionHistoryToolStripMenuItem");
            versionHistoryToolStripMenuItem.Click += versionHistoryToolStripMenuItem_Click;
            // 
            // licenseToolStripMenuItem
            // 
            licenseToolStripMenuItem.Name = "licenseToolStripMenuItem";
            resources.ApplyResources(licenseToolStripMenuItem, "licenseToolStripMenuItem");
            licenseToolStripMenuItem.Click += licenseToolStripMenuItem_Click;
            // 
            // toolStripSeparator18
            // 
            toolStripSeparator18.Name = "toolStripSeparator18";
            resources.ApplyResources(toolStripSeparator18, "toolStripSeparator18");
            // 
            // githubPageToolStripMenuItem
            // 
            githubPageToolStripMenuItem.Name = "githubPageToolStripMenuItem";
            resources.ApplyResources(githubPageToolStripMenuItem, "githubPageToolStripMenuItem");
            githubPageToolStripMenuItem.Click += githubPageToolStripMenuItem_Click;
            // 
            // reportBugsRequestsOrCommentsToolStripMenuItem1
            // 
            reportBugsRequestsOrCommentsToolStripMenuItem1.Name = "reportBugsRequestsOrCommentsToolStripMenuItem1";
            resources.ApplyResources(reportBugsRequestsOrCommentsToolStripMenuItem1, "reportBugsRequestsOrCommentsToolStripMenuItem1");
            reportBugsRequestsOrCommentsToolStripMenuItem1.Click += reportBugsRequestsOrCommentsToolStripMenuItem1_Click;
            // 
            // toolStripSeparator17
            // 
            toolStripSeparator17.Name = "toolStripSeparator17";
            resources.ApplyResources(toolStripSeparator17, "toolStripSeparator17");
            // 
            // helpwebToolStripMenuItem
            // 
            helpwebToolStripMenuItem.Name = "helpwebToolStripMenuItem";
            resources.ApplyResources(helpwebToolStripMenuItem, "helpwebToolStripMenuItem");
            helpwebToolStripMenuItem.Click += helpwebToolStripMenuItem_Click;
            // 
            // languageToolStripMenuItem
            // 
            languageToolStripMenuItem.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            captureExtender.SetCapture(languageToolStripMenuItem, true);
            languageToolStripMenuItem.Name = "languageToolStripMenuItem";
            resources.ApplyResources(languageToolStripMenuItem, "languageToolStripMenuItem");
            // 
            // macroToolStripMenuItem
            // 
            captureExtender.SetCapture(macroToolStripMenuItem, true);
            macroToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { editorToolStripMenuItem, toolStripSeparator22 });
            resources.ApplyResources(macroToolStripMenuItem, "macroToolStripMenuItem");
            macroToolStripMenuItem.ForeColor = System.Drawing.SystemColors.ControlText;
            macroToolStripMenuItem.Name = "macroToolStripMenuItem";
            // 
            // editorToolStripMenuItem
            // 
            editorToolStripMenuItem.Name = "editorToolStripMenuItem";
            resources.ApplyResources(editorToolStripMenuItem, "editorToolStripMenuItem");
            editorToolStripMenuItem.Click += editorToolStripMenuItem_Click;
            // 
            // toolStripSeparator22
            // 
            toolStripSeparator22.Name = "toolStripSeparator22";
            resources.ApplyResources(toolStripSeparator22, "toolStripSeparator22");
            // 
            // contextMenuStripListBox
            // 
            resources.ApplyResources(contextMenuStripListBox, "contextMenuStripListBox");
            contextMenuStripListBox.ImageScalingSize = new System.Drawing.Size(0, 0);
            contextMenuStripListBox.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { renameToolStripMenuItem, exportAsCIFFormatToolStripMenuItem, duplicateToolStripMenuItem, deleteToolStripMenuItem });
            contextMenuStripListBox.Name = "contextMenuStrip1";
            contextMenuStripListBox.ShowImageMargin = false;
            // 
            // renameToolStripMenuItem
            // 
            renameToolStripMenuItem.Name = "renameToolStripMenuItem";
            resources.ApplyResources(renameToolStripMenuItem, "renameToolStripMenuItem");
            renameToolStripMenuItem.Click += renameToolStripMenuItem_Click;
            // 
            // exportAsCIFFormatToolStripMenuItem
            // 
            exportAsCIFFormatToolStripMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            exportAsCIFFormatToolStripMenuItem.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            exportAsCIFFormatToolStripMenuItem.Name = "exportAsCIFFormatToolStripMenuItem";
            exportAsCIFFormatToolStripMenuItem.Padding = new System.Windows.Forms.Padding(0);
            resources.ApplyResources(exportAsCIFFormatToolStripMenuItem, "exportAsCIFFormatToolStripMenuItem");
            exportAsCIFFormatToolStripMenuItem.Click += exportAsCIFFormatToolStripMenuItem_Click;
            // 
            // duplicateToolStripMenuItem
            // 
            duplicateToolStripMenuItem.BackColor = System.Drawing.Color.SteelBlue;
            duplicateToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            duplicateToolStripMenuItem.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            duplicateToolStripMenuItem.Name = "duplicateToolStripMenuItem";
            resources.ApplyResources(duplicateToolStripMenuItem, "duplicateToolStripMenuItem");
            duplicateToolStripMenuItem.Click += duplicateToolStripMenuItem_Click;
            // 
            // deleteToolStripMenuItem
            // 
            deleteToolStripMenuItem.BackColor = System.Drawing.Color.IndianRed;
            deleteToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            deleteToolStripMenuItem.Margin = new System.Windows.Forms.Padding(0, 0, 0, 3);
            deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            resources.ApplyResources(deleteToolStripMenuItem, "deleteToolStripMenuItem");
            deleteToolStripMenuItem.Click += deleteToolStripMenuItem_Click;
            // 
            // toolTip
            // 
            toolTip.AutoPopDelay = 10000;
            toolTip.InitialDelay = 500;
            toolTip.IsBalloon = true;
            toolTip.ReshowDelay = 100;
            // 
            // timer
            // 
            timer.Interval = 2;
            timer.Tick += Timer_Tick;
            // 
            // FormMain
            // 
            AllowDrop = true;
            resources.ApplyResources(this, "$this");
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            captureExtender.SetCapture(this, true);
            Controls.Add(toolStripContainer1);
            ForeColor = System.Drawing.SystemColors.ControlText;
            KeyPreview = true;
            MainMenuStrip = menuStrip1;
            Name = "FormMain";
            FormClosing += FormMain_FormClosing;
            Load += FormMain_Load;
            DragDrop += FormMain_DragDrop;
            DragEnter += FormMain_DragEnter;
            KeyDown += FormMain_KeyDown;
            toolStripContainer1.BottomToolStripPanel.ResumeLayout(false);
            toolStripContainer1.BottomToolStripPanel.PerformLayout();
            toolStripContainer1.ContentPanel.ResumeLayout(false);
            toolStripContainer1.RightToolStripPanel.ResumeLayout(false);
            toolStripContainer1.RightToolStripPanel.PerformLayout();
            toolStripContainer1.TopToolStripPanel.ResumeLayout(false);
            toolStripContainer1.TopToolStripPanel.PerformLayout();
            toolStripContainer1.ResumeLayout(false);
            toolStripContainer1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel2.ResumeLayout(false);
            splitContainer.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            groupBoxCrystalList.ResumeLayout(false);
            groupBoxCrystalList.PerformLayout();
            flowLayoutPanelCrystalOrder.ResumeLayout(false);
            flowLayoutPanelCrystalOrder.PerformLayout();
            groupBoxCrystalInformation.ResumeLayout(false);
            flowLayoutPanelCrystalEdit.ResumeLayout(false);
            flowLayoutPanelCrystalEdit.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBoxProjectAlong.ResumeLayout(false);
            groupBoxProjectAlong.PerformLayout();
            flowLayoutPanelSetPlane.ResumeLayout(false);
            flowLayoutPanelSetPlane.PerformLayout();
            flowLayoutPanelSetAxis.ResumeLayout(false);
            flowLayoutPanelSetAxis.PerformLayout();
            groupBoxArrows.ResumeLayout(false);
            groupBoxArrows.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            panelArrowStep.ResumeLayout(false);
            groupBoxCurrentDirection.ResumeLayout(false);
            groupBoxCurrentDirection.PerformLayout();
            panelCrystalDirection.ResumeLayout(false);
            panelCrystalDirection.PerformLayout();
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            contextMenuStripListBox.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem optionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem readCrystalDataToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveCrystalDataToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        public System.Windows.Forms.ToolStripButton toolStripButtonStructureViewer;
        public System.Windows.Forms.ToolStripButton toolStripButtonStereonet;
        public System.Windows.Forms.ToolStripButton toolStripButtonDiffractionSingle;
        public System.Windows.Forms.ToolStripButton toolStripButtonSpotIDv2;
        private System.Windows.Forms.GroupBox groupBoxProjectAlong;
        private System.Windows.Forms.Button buttonSetAxis;
        private System.Windows.Forms.GroupBox groupBoxArrows;
        private System.Windows.Forms.Button buttonClock;
        private System.Windows.Forms.Button buttonAntiClock;
        private System.Windows.Forms.Button buttonReset;
        private System.Windows.Forms.Button buttonBottomRight;
        private System.Windows.Forms.Button buttonBottomLeft;
        private System.Windows.Forms.Button buttonTopRight;
        private System.Windows.Forms.Button buttonTopLeft;
        private System.Windows.Forms.Button buttonBottom;
        private System.Windows.Forms.Button buttonTop;
        private System.Windows.Forms.Button buttonLeft;
        private System.Windows.Forms.Button buttonRight;
        private System.Windows.Forms.GroupBox groupBoxCrystalList;
        private System.Windows.Forms.Button buttonUp;
        private System.Windows.Forms.Button buttonDown;
        public System.Windows.Forms.Button buttonAdd;
        public System.Windows.Forms.Button buttonDelete;
        public System.Windows.Forms.Button buttonReplace;
        private System.Windows.Forms.ToolStripMenuItem helpwebToolStripMenuItem;
        public CrystalControl crystalControl;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.ToolStripMenuItem toolTipToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        public System.Windows.Forms.Timer timer;
        private System.Windows.Forms.GroupBox groupBoxCrystalInformation;
        private System.Windows.Forms.Button buttonSetPlane;
        private System.Windows.Forms.SplitContainer splitContainer;
        public System.Windows.Forms.Button buttonClearAllCrystals;
        private System.Windows.Forms.ToolStripContainer toolStripContainer1;
        private System.Windows.Forms.ToolStripMenuItem hintToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem readCrystalDataAndAddToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.StatusStrip statusStrip1;
        internal System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel; // 261105Cl private → internal (FormRotation が Link を外したことを知らせるため)
        public System.Windows.Forms.ToolStripButton toolStripButtonDiffractionPoly;
        public System.Windows.Forms.ToolStripButton toolStripButtonBeamInteraction;
        public System.Windows.Forms.ToolStripButton toolStripButtonSymmetryInformation;
        private System.Windows.Forms.ToolStripMenuItem resetRegistryToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemExportCIF;
        private System.Windows.Forms.ToolStripMenuItem checkUpdatesToolStripMenuItem;
        public System.Windows.Forms.ListBox listBox;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Label label6;
        private NumericBox numericBoxEulerPsi;                                                                                                      // 260519Cl 変更: NumericUpDown → NumericBox
        private System.Windows.Forms.Label label2;
        private NumericBox numericBoxEulerTheta;                                                                                                    // 260519Cl 変更: NumericUpDown → NumericBox
        private NumericBox numericBoxEulerPhi;                                                                                                      // 260519Cl 変更: NumericUpDown → NumericBox
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBoxCurrentDirection;
        private System.Windows.Forms.Panel panelArrowStep;
        private System.Windows.Forms.ToolStripMenuItem languageToolStripMenuItem;
        // 260618Cl: english/japanese/german の各フィールドは廃止 (言語メニューは FormMain.PopulateLanguageMenu で動的生成)。
        public System.Windows.Forms.ToolStripButton toolStripButtonSpotIDv1;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.Label labelCurrentIndex;
        private NumericBox numericBoxMaxUVW;
        private NumericBox numericBoxStep;
        private System.Windows.Forms.CheckBox checkBoxAnimation;

        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelSetAxis;
        private System.Windows.Forms.CheckBox checkBoxFixAxis;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelSetPlane;
        private System.Windows.Forms.CheckBox checkBoxFixePlane;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator11;
        private System.Windows.Forms.ToolStripMenuItem disableOpneGLToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemReadInitialCrystalList;
        public System.Windows.Forms.ToolStripButton toolStripButtonRotation;
        public System.Windows.Forms.ToolStripButton toolStripButtonImageSimulator;
        private System.Windows.Forms.ToolStripProgressBar toolStripProgressBar;
        private System.Windows.Forms.ToolStripMenuItem versionHistoryToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem licenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator14;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator9;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator12;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator13;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator10;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator15;
        public System.Windows.Forms.ToolStripButton toolStripButtonDatabase;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator16;
        private System.Windows.Forms.ToolStripMenuItem githubPageToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator17;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator18;
        private System.Windows.Forms.ToolStripMenuItem reportBugsRequestsOrCommentsToolStripMenuItem1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelCrystalOrder;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelCrystalEdit;
        private System.Windows.Forms.ToolStripMenuItem powderDiffractionFunctionToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator21;
        private System.Windows.Forms.ToolStripMenuItem readCrystalFromCIFOrAMCFileToolStripMenuItem;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ToolStripMenuItem macroToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editorToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator22;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemDisableTextRendering;
        public System.Windows.Forms.ToolStripButton toolStripButtonTrajectorySimulator;
        private System.Windows.Forms.Panel panelCrystalDirection;
        public System.Windows.Forms.ToolStripButton toolStripButtonEBSD;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator24;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator19;
        private System.Windows.Forms.ContextMenuStrip contextMenuStripListBox;
        private System.Windows.Forms.ToolStripMenuItem exportAsCIFFormatToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem duplicateToolStripMenuItem;
        public System.Windows.Forms.Button buttonDuplicate;
        private System.Windows.Forms.ToolStripMenuItem renameToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemDisableNative;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemMcpSetup; // 261213Ch 追加
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemMacroPipeListener; // 260723Cl 追加
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemIonicScattering; // 260613Cl 追加
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemTensorAbsorption; // 261201Cl 追加 (B1)
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemDarkMode; // 260428Cl 追加
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemUseMillerBravais;                                                                 // 260421Cl 追加
        private System.Windows.Forms.ToolStripSeparator toolStripSeparatorCapture; // 260323Cl 追加
        private System.Windows.Forms.ToolStripMenuItem captureGUIToolStripMenuItem; // 260323Cl 追加
        private LabelLaTeX labelLaTex1;
        private LabelLaTeX labelLaTex2;
        private LabelLaTeX labelLaTex3;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private IndexControl indexControlAxis;
        private IndexControl indexControlPlane;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator23;
    }
}
