namespace MSearch.UI
{
    partial class ScanPage
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.rootLayout = new System.Windows.Forms.TableLayoutPanel();
            this.labelTitle = new System.Windows.Forms.Label();
            this.contentFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.cardsFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.cardQuick = new System.Windows.Forms.Panel();
            this.labelQuickTitle = new System.Windows.Forms.Label();
            this.labelQuickDesc = new System.Windows.Forms.Label();
            this.cardFull = new System.Windows.Forms.Panel();
            this.labelFullTitle = new System.Windows.Forms.Label();
            this.labelFullDesc = new System.Windows.Forms.Label();
            this.cardSelective = new System.Windows.Forms.Panel();
            this.labelSelectiveTitle = new System.Windows.Forms.Label();
            this.labelSelectiveDesc = new System.Windows.Forms.Label();
            this.selectivePanel = new System.Windows.Forms.Panel();
            this.labelSelectiveHeader = new System.Windows.Forms.Label();
            this.buttonClearSelection = new MSearch.UI.RoundButton();
            this.stagesTable = new System.Windows.Forms.TableLayoutPanel();
            this.stageProcessesPanel = new System.Windows.Forms.TableLayoutPanel();
            this.labelStageProcesses = new System.Windows.Forms.Label();
            this.toggleProcesses = new MSearch.ToggleSwitch();
            this.stageRegistryPanel = new System.Windows.Forms.TableLayoutPanel();
            this.labelStageRegistry = new System.Windows.Forms.Label();
            this.toggleRegistry = new MSearch.ToggleSwitch();
            this.stageServicesPanel = new System.Windows.Forms.TableLayoutPanel();
            this.labelStageServices = new System.Windows.Forms.Label();
            this.toggleServices = new MSearch.ToggleSwitch();
            this.stageTasksPanel = new System.Windows.Forms.TableLayoutPanel();
            this.labelStageTasks = new System.Windows.Forms.Label();
            this.toggleTasks = new MSearch.ToggleSwitch();
            this.stageFirewallPanel = new System.Windows.Forms.TableLayoutPanel();
            this.labelStageFirewall = new System.Windows.Forms.Label();
            this.toggleFirewall = new MSearch.ToggleSwitch();
            this.stageHostsPanel = new System.Windows.Forms.TableLayoutPanel();
            this.labelStageHosts = new System.Windows.Forms.Label();
            this.toggleHosts = new MSearch.ToggleSwitch();
            this.stageUserProfilesPanel = new System.Windows.Forms.TableLayoutPanel();
            this.labelStageUserProfiles = new System.Windows.Forms.Label();
            this.toggleUserProfiles = new MSearch.ToggleSwitch();
            this.stageWmiPanel = new System.Windows.Forms.TableLayoutPanel();
            this.labelStageWmi = new System.Windows.Forms.Label();
            this.toggleWmi = new MSearch.ToggleSwitch();
            this.stageRootkitsPanel = new System.Windows.Forms.TableLayoutPanel();
            this.labelStageRootkits = new System.Windows.Forms.Label();
            this.toggleRootkits = new MSearch.ToggleSwitch();
            this.stageSignaturesPanel = new System.Windows.Forms.TableLayoutPanel();
            this.labelStageSignatures = new System.Windows.Forms.Label();
            this.toggleSignatures = new MSearch.ToggleSwitch();
            this.stageFileSystemPanel = new System.Windows.Forms.TableLayoutPanel();
            this.labelStageFileSystem = new System.Windows.Forms.Label();
            this.toggleFileSystem = new MSearch.ToggleSwitch();
            this.stageShellStartupPanel = new System.Windows.Forms.TableLayoutPanel();
            this.labelStageShellStartup = new System.Windows.Forms.Label();
            this.toggleShellStartup = new MSearch.ToggleSwitch();
            this.labelDepth = new System.Windows.Forms.Label();
            this.numericDepth = new System.Windows.Forms.NumericUpDown();
            this.checkScanOnly = new System.Windows.Forms.CheckBox();
            this.checkRemoveEmptyTasks = new System.Windows.Forms.CheckBox();
            this.checkScanAllDrives = new System.Windows.Forms.CheckBox();
            this.checkVerboseLog = new System.Windows.Forms.CheckBox();
            this.selectiveBottom = new System.Windows.Forms.Panel();
            this.checkFolder = new System.Windows.Forms.CheckBox();
            this.textFolder = new System.Windows.Forms.TextBox();
            this.buttonBrowse = new MSearch.UI.RoundButton();
            this.buttonStartSelective = new MSearch.UI.RoundButton();
            this.labelHint = new System.Windows.Forms.Label();
            this.statusPanel = new System.Windows.Forms.Panel();
            this.labelStage = new System.Windows.Forms.Label();
            this.labelDetail = new System.Windows.Forms.Label();
            this.progressScan = new System.Windows.Forms.ProgressBar();
            this.buttonStop = new MSearch.UI.RoundButton();
            this.countersTable = new System.Windows.Forms.TableLayoutPanel();
            this.panelFound = new System.Windows.Forms.Panel();
            this.labelFoundValue = new System.Windows.Forms.Label();
            this.labelFoundCaption = new System.Windows.Forms.Label();
            this.panelNeutralized = new System.Windows.Forms.Panel();
            this.labelNeutralizedValue = new System.Windows.Forms.Label();
            this.labelNeutralizedCaption = new System.Windows.Forms.Label();
            this.panelSuspicious = new System.Windows.Forms.Panel();
            this.labelSuspiciousValue = new System.Windows.Forms.Label();
            this.labelSuspiciousCaption = new System.Windows.Forms.Label();
            this.panelSkipped = new System.Windows.Forms.Panel();
            this.labelSkippedValue = new System.Windows.Forms.Label();
            this.labelSkippedCaption = new System.Windows.Forms.Label();
            this.rootLayout.SuspendLayout();
            this.contentFlow.SuspendLayout();
            this.cardsFlow.SuspendLayout();
            this.cardQuick.SuspendLayout();
            this.cardFull.SuspendLayout();
            this.cardSelective.SuspendLayout();
            this.selectivePanel.SuspendLayout();
            this.stagesTable.SuspendLayout();
            this.stageProcessesPanel.SuspendLayout();
            this.stageRegistryPanel.SuspendLayout();
            this.stageServicesPanel.SuspendLayout();
            this.stageTasksPanel.SuspendLayout();
            this.stageFirewallPanel.SuspendLayout();
            this.stageHostsPanel.SuspendLayout();
            this.stageUserProfilesPanel.SuspendLayout();
            this.stageWmiPanel.SuspendLayout();
            this.stageRootkitsPanel.SuspendLayout();
            this.stageSignaturesPanel.SuspendLayout();
            this.stageFileSystemPanel.SuspendLayout();
            this.stageShellStartupPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericDepth)).BeginInit();
            this.selectiveBottom.SuspendLayout();
            this.statusPanel.SuspendLayout();
            this.countersTable.SuspendLayout();
            this.panelFound.SuspendLayout();
            this.panelNeutralized.SuspendLayout();
            this.panelSuspicious.SuspendLayout();
            this.panelSkipped.SuspendLayout();
            this.SuspendLayout();
            // 
            // rootLayout
            // 
            this.rootLayout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.rootLayout.ColumnCount = 1;
            this.rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.Controls.Add(this.labelTitle, 0, 0);
            this.rootLayout.Controls.Add(this.contentFlow, 0, 1);
            this.rootLayout.Controls.Add(this.statusPanel, 0, 2);
            this.rootLayout.Controls.Add(this.countersTable, 0, 3);
            this.rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rootLayout.Location = new System.Drawing.Point(26, 20);
            this.rootLayout.Margin = new System.Windows.Forms.Padding(0);
            this.rootLayout.Name = "rootLayout";
            this.rootLayout.RowCount = 4;
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 104F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 86F));
            this.rootLayout.Size = new System.Drawing.Size(928, 634);
            this.rootLayout.TabIndex = 0;
            // 
            // labelTitle
            // 
            this.labelTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelTitle.Location = new System.Drawing.Point(0, 0);
            this.labelTitle.Margin = new System.Windows.Forms.Padding(0);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(928, 54);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "labelTitle";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // contentFlow
            // 
            this.contentFlow.AutoScroll = true;
            this.contentFlow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.contentFlow.Controls.Add(this.cardsFlow);
            this.contentFlow.Controls.Add(this.selectivePanel);
            this.contentFlow.Controls.Add(this.labelHint);
            this.contentFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentFlow.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.contentFlow.Location = new System.Drawing.Point(0, 54);
            this.contentFlow.Margin = new System.Windows.Forms.Padding(0);
            this.contentFlow.Name = "contentFlow";
            this.contentFlow.Size = new System.Drawing.Size(928, 390);
            this.contentFlow.TabIndex = 1;
            this.contentFlow.WrapContents = false;
            this.contentFlow.SizeChanged += new System.EventHandler(this.contentFlow_SizeChanged);
            // 
            // cardsFlow
            // 
            this.cardsFlow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.cardsFlow.Controls.Add(this.cardQuick);
            this.cardsFlow.Controls.Add(this.cardFull);
            this.cardsFlow.Controls.Add(this.cardSelective);
            this.cardsFlow.Location = new System.Drawing.Point(0, 0);
            this.cardsFlow.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.cardsFlow.Name = "cardsFlow";
            this.cardsFlow.Size = new System.Drawing.Size(911, 108);
            this.cardsFlow.TabIndex = 0;
            this.cardsFlow.WrapContents = false;
            // 
            // cardQuick
            // 
            this.cardQuick.BackColor = System.Drawing.Color.White;
            this.cardQuick.Controls.Add(this.labelQuickTitle);
            this.cardQuick.Controls.Add(this.labelQuickDesc);
            this.cardQuick.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardQuick.Location = new System.Drawing.Point(0, 0);
            this.cardQuick.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.cardQuick.Name = "cardQuick";
            this.cardQuick.Size = new System.Drawing.Size(240, 108);
            this.cardQuick.TabIndex = 0;
            this.cardQuick.Click += new System.EventHandler(this.cardQuick_Click);
            this.cardQuick.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // labelQuickTitle
            // 
            this.labelQuickTitle.AutoSize = true;
            this.labelQuickTitle.BackColor = System.Drawing.Color.Transparent;
            this.labelQuickTitle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.labelQuickTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.labelQuickTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelQuickTitle.Location = new System.Drawing.Point(18, 16);
            this.labelQuickTitle.Name = "labelQuickTitle";
            this.labelQuickTitle.Size = new System.Drawing.Size(140, 25);
            this.labelQuickTitle.TabIndex = 0;
            this.labelQuickTitle.Text = "labelQuickTitle";
            this.labelQuickTitle.Click += new System.EventHandler(this.cardQuick_Click);
            // 
            // labelQuickDesc
            // 
            this.labelQuickDesc.BackColor = System.Drawing.Color.Transparent;
            this.labelQuickDesc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.labelQuickDesc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelQuickDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(120)))), ((int)(((byte)(132)))));
            this.labelQuickDesc.Location = new System.Drawing.Point(18, 46);
            this.labelQuickDesc.Name = "labelQuickDesc";
            this.labelQuickDesc.Size = new System.Drawing.Size(204, 44);
            this.labelQuickDesc.TabIndex = 1;
            this.labelQuickDesc.Text = "labelQuickDesc";
            this.labelQuickDesc.Click += new System.EventHandler(this.cardQuick_Click);
            // 
            // cardFull
            // 
            this.cardFull.BackColor = System.Drawing.Color.White;
            this.cardFull.Controls.Add(this.labelFullTitle);
            this.cardFull.Controls.Add(this.labelFullDesc);
            this.cardFull.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardFull.Location = new System.Drawing.Point(254, 0);
            this.cardFull.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.cardFull.Name = "cardFull";
            this.cardFull.Size = new System.Drawing.Size(240, 108);
            this.cardFull.TabIndex = 1;
            this.cardFull.Click += new System.EventHandler(this.cardFull_Click);
            this.cardFull.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // labelFullTitle
            // 
            this.labelFullTitle.AutoSize = true;
            this.labelFullTitle.BackColor = System.Drawing.Color.Transparent;
            this.labelFullTitle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.labelFullTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.labelFullTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelFullTitle.Location = new System.Drawing.Point(18, 16);
            this.labelFullTitle.Name = "labelFullTitle";
            this.labelFullTitle.Size = new System.Drawing.Size(121, 25);
            this.labelFullTitle.TabIndex = 0;
            this.labelFullTitle.Text = "labelFullTitle";
            this.labelFullTitle.Click += new System.EventHandler(this.cardFull_Click);
            // 
            // labelFullDesc
            // 
            this.labelFullDesc.BackColor = System.Drawing.Color.Transparent;
            this.labelFullDesc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.labelFullDesc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelFullDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(120)))), ((int)(((byte)(132)))));
            this.labelFullDesc.Location = new System.Drawing.Point(18, 46);
            this.labelFullDesc.Name = "labelFullDesc";
            this.labelFullDesc.Size = new System.Drawing.Size(204, 44);
            this.labelFullDesc.TabIndex = 1;
            this.labelFullDesc.Text = "labelFullDesc";
            this.labelFullDesc.Click += new System.EventHandler(this.cardFull_Click);
            // 
            // cardSelective
            // 
            this.cardSelective.BackColor = System.Drawing.Color.White;
            this.cardSelective.Controls.Add(this.labelSelectiveTitle);
            this.cardSelective.Controls.Add(this.labelSelectiveDesc);
            this.cardSelective.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardSelective.Location = new System.Drawing.Point(508, 0);
            this.cardSelective.Margin = new System.Windows.Forms.Padding(0);
            this.cardSelective.Name = "cardSelective";
            this.cardSelective.Size = new System.Drawing.Size(252, 108);
            this.cardSelective.TabIndex = 2;
            this.cardSelective.Click += new System.EventHandler(this.cardSelective_Click);
            this.cardSelective.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // labelSelectiveTitle
            // 
            this.labelSelectiveTitle.AutoSize = true;
            this.labelSelectiveTitle.BackColor = System.Drawing.Color.Transparent;
            this.labelSelectiveTitle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.labelSelectiveTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.labelSelectiveTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelSelectiveTitle.Location = new System.Drawing.Point(18, 16);
            this.labelSelectiveTitle.Name = "labelSelectiveTitle";
            this.labelSelectiveTitle.Size = new System.Drawing.Size(167, 25);
            this.labelSelectiveTitle.TabIndex = 0;
            this.labelSelectiveTitle.Text = "labelSelectiveTitle";
            this.labelSelectiveTitle.Click += new System.EventHandler(this.cardSelective_Click);
            // 
            // labelSelectiveDesc
            // 
            this.labelSelectiveDesc.BackColor = System.Drawing.Color.Transparent;
            this.labelSelectiveDesc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.labelSelectiveDesc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelSelectiveDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(120)))), ((int)(((byte)(132)))));
            this.labelSelectiveDesc.Location = new System.Drawing.Point(18, 46);
            this.labelSelectiveDesc.Name = "labelSelectiveDesc";
            this.labelSelectiveDesc.Size = new System.Drawing.Size(204, 44);
            this.labelSelectiveDesc.TabIndex = 1;
            this.labelSelectiveDesc.Text = "labelSelectiveDesc";
            this.labelSelectiveDesc.Click += new System.EventHandler(this.cardSelective_Click);
            // 
            // selectivePanel
            // 
            this.selectivePanel.BackColor = System.Drawing.Color.White;
            this.selectivePanel.Controls.Add(this.labelSelectiveHeader);
            this.selectivePanel.Controls.Add(this.buttonClearSelection);
            this.selectivePanel.Controls.Add(this.stagesTable);
            this.selectivePanel.Controls.Add(this.labelDepth);
            this.selectivePanel.Controls.Add(this.numericDepth);
            this.selectivePanel.Controls.Add(this.checkScanOnly);
            this.selectivePanel.Controls.Add(this.checkRemoveEmptyTasks);
            this.selectivePanel.Controls.Add(this.checkScanAllDrives);
            this.selectivePanel.Controls.Add(this.checkVerboseLog);
            this.selectivePanel.Controls.Add(this.selectiveBottom);
            this.selectivePanel.Location = new System.Drawing.Point(0, 120);
            this.selectivePanel.Margin = new System.Windows.Forms.Padding(0, 4, 0, 8);
            this.selectivePanel.Name = "selectivePanel";
            this.selectivePanel.Size = new System.Drawing.Size(911, 320);
            this.selectivePanel.TabIndex = 1;
            this.selectivePanel.Visible = false;
            this.selectivePanel.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // labelSelectiveHeader
            // 
            this.labelSelectiveHeader.AutoSize = true;
            this.labelSelectiveHeader.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.labelSelectiveHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelSelectiveHeader.Location = new System.Drawing.Point(18, 14);
            this.labelSelectiveHeader.Name = "labelSelectiveHeader";
            this.labelSelectiveHeader.Size = new System.Drawing.Size(191, 25);
            this.labelSelectiveHeader.TabIndex = 0;
            this.labelSelectiveHeader.Text = "labelSelectiveHeader";
            // 
            // buttonClearSelection
            // 
            this.buttonClearSelection.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonClearSelection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.buttonClearSelection.CornerRadius = 6;
            this.buttonClearSelection.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.buttonClearSelection.FlatAppearance.BorderSize = 0;
            this.buttonClearSelection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonClearSelection.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.buttonClearSelection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.buttonClearSelection.Location = new System.Drawing.Point(725, 9);
            this.buttonClearSelection.Name = "buttonClearSelection";
            this.buttonClearSelection.Size = new System.Drawing.Size(150, 30);
            this.buttonClearSelection.TabIndex = 2;
            this.buttonClearSelection.Text = "buttonClearSelection";
            this.buttonClearSelection.UseVisualStyleBackColor = false;
            this.buttonClearSelection.Click += new System.EventHandler(this.buttonClearSelection_Click);
            // 
            // stagesTable
            // 
            this.stagesTable.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.stagesTable.BackColor = System.Drawing.Color.White;
            this.stagesTable.ColumnCount = 2;
            this.stagesTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.stagesTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.stagesTable.Controls.Add(this.stageProcessesPanel, 0, 0);
            this.stagesTable.Controls.Add(this.stageRegistryPanel, 1, 0);
            this.stagesTable.Controls.Add(this.stageServicesPanel, 0, 1);
            this.stagesTable.Controls.Add(this.stageTasksPanel, 1, 1);
            this.stagesTable.Controls.Add(this.stageFirewallPanel, 0, 2);
            this.stagesTable.Controls.Add(this.stageHostsPanel, 1, 2);
            this.stagesTable.Controls.Add(this.stageUserProfilesPanel, 0, 3);
            this.stagesTable.Controls.Add(this.stageWmiPanel, 1, 3);
            this.stagesTable.Controls.Add(this.stageRootkitsPanel, 0, 4);
            this.stagesTable.Controls.Add(this.stageSignaturesPanel, 1, 4);
            this.stagesTable.Controls.Add(this.stageFileSystemPanel, 0, 5);
            this.stagesTable.Controls.Add(this.stageShellStartupPanel, 1, 5);
            this.stagesTable.Location = new System.Drawing.Point(18, 42);
            this.stagesTable.Name = "stagesTable";
            this.stagesTable.RowCount = 6;
            this.stagesTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.stagesTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.stagesTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.stagesTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.stagesTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.stagesTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.stagesTable.Size = new System.Drawing.Size(875, 180);
            this.stagesTable.TabIndex = 1;
            // 
            // stageProcessesPanel
            // 
            this.stageProcessesPanel.BackColor = System.Drawing.Color.White;
            this.stageProcessesPanel.ColumnCount = 2;
            this.stageProcessesPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageProcessesPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.stageProcessesPanel.Controls.Add(this.labelStageProcesses, 0, 0);
            this.stageProcessesPanel.Controls.Add(this.toggleProcesses, 1, 0);
            this.stageProcessesPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stageProcessesPanel.Location = new System.Drawing.Point(0, 0);
            this.stageProcessesPanel.Margin = new System.Windows.Forms.Padding(0, 0, 18, 0);
            this.stageProcessesPanel.Name = "stageProcessesPanel";
            this.stageProcessesPanel.RowCount = 1;
            this.stageProcessesPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageProcessesPanel.Size = new System.Drawing.Size(419, 30);
            this.stageProcessesPanel.TabIndex = 0;
            // 
            // labelStageProcesses
            // 
            this.labelStageProcesses.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelStageProcesses.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelStageProcesses.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelStageProcesses.Location = new System.Drawing.Point(0, 0);
            this.labelStageProcesses.Margin = new System.Windows.Forms.Padding(0);
            this.labelStageProcesses.Name = "labelStageProcesses";
            this.labelStageProcesses.Size = new System.Drawing.Size(357, 30);
            this.labelStageProcesses.TabIndex = 0;
            this.labelStageProcesses.Text = "labelStageProcesses";
            this.labelStageProcesses.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toggleProcesses
            // 
            this.toggleProcesses.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.toggleProcesses.Location = new System.Drawing.Point(371, 4);
            this.toggleProcesses.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.toggleProcesses.MinimumSize = new System.Drawing.Size(45, 22);
            this.toggleProcesses.Name = "toggleProcesses";
            this.toggleProcesses.OffBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.toggleProcesses.OffToggleColor = System.Drawing.Color.White;
            this.toggleProcesses.OnBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(108)))), ((int)(((byte)(223)))));
            this.toggleProcesses.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.toggleProcesses.Size = new System.Drawing.Size(48, 22);
            this.toggleProcesses.TabIndex = 1;
            this.toggleProcesses.UseVisualStyleBackColor = true;
            // 
            // stageRegistryPanel
            // 
            this.stageRegistryPanel.BackColor = System.Drawing.Color.White;
            this.stageRegistryPanel.ColumnCount = 2;
            this.stageRegistryPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageRegistryPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.stageRegistryPanel.Controls.Add(this.labelStageRegistry, 0, 0);
            this.stageRegistryPanel.Controls.Add(this.toggleRegistry, 1, 0);
            this.stageRegistryPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stageRegistryPanel.Location = new System.Drawing.Point(437, 0);
            this.stageRegistryPanel.Margin = new System.Windows.Forms.Padding(0, 0, 18, 0);
            this.stageRegistryPanel.Name = "stageRegistryPanel";
            this.stageRegistryPanel.RowCount = 1;
            this.stageRegistryPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageRegistryPanel.Size = new System.Drawing.Size(420, 30);
            this.stageRegistryPanel.TabIndex = 1;
            // 
            // labelStageRegistry
            // 
            this.labelStageRegistry.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelStageRegistry.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelStageRegistry.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelStageRegistry.Location = new System.Drawing.Point(0, 0);
            this.labelStageRegistry.Margin = new System.Windows.Forms.Padding(0);
            this.labelStageRegistry.Name = "labelStageRegistry";
            this.labelStageRegistry.Size = new System.Drawing.Size(358, 30);
            this.labelStageRegistry.TabIndex = 0;
            this.labelStageRegistry.Text = "labelStageRegistry";
            this.labelStageRegistry.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toggleRegistry
            // 
            this.toggleRegistry.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.toggleRegistry.Location = new System.Drawing.Point(372, 4);
            this.toggleRegistry.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.toggleRegistry.MinimumSize = new System.Drawing.Size(45, 22);
            this.toggleRegistry.Name = "toggleRegistry";
            this.toggleRegistry.OffBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.toggleRegistry.OffToggleColor = System.Drawing.Color.White;
            this.toggleRegistry.OnBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(108)))), ((int)(((byte)(223)))));
            this.toggleRegistry.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.toggleRegistry.Size = new System.Drawing.Size(48, 22);
            this.toggleRegistry.TabIndex = 1;
            this.toggleRegistry.UseVisualStyleBackColor = true;
            // 
            // stageServicesPanel
            // 
            this.stageServicesPanel.BackColor = System.Drawing.Color.White;
            this.stageServicesPanel.ColumnCount = 2;
            this.stageServicesPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageServicesPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.stageServicesPanel.Controls.Add(this.labelStageServices, 0, 0);
            this.stageServicesPanel.Controls.Add(this.toggleServices, 1, 0);
            this.stageServicesPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stageServicesPanel.Location = new System.Drawing.Point(0, 30);
            this.stageServicesPanel.Margin = new System.Windows.Forms.Padding(0, 0, 18, 0);
            this.stageServicesPanel.Name = "stageServicesPanel";
            this.stageServicesPanel.RowCount = 1;
            this.stageServicesPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageServicesPanel.Size = new System.Drawing.Size(419, 30);
            this.stageServicesPanel.TabIndex = 2;
            // 
            // labelStageServices
            // 
            this.labelStageServices.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelStageServices.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelStageServices.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelStageServices.Location = new System.Drawing.Point(0, 0);
            this.labelStageServices.Margin = new System.Windows.Forms.Padding(0);
            this.labelStageServices.Name = "labelStageServices";
            this.labelStageServices.Size = new System.Drawing.Size(357, 30);
            this.labelStageServices.TabIndex = 0;
            this.labelStageServices.Text = "labelStageServices";
            this.labelStageServices.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toggleServices
            // 
            this.toggleServices.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.toggleServices.Location = new System.Drawing.Point(371, 4);
            this.toggleServices.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.toggleServices.MinimumSize = new System.Drawing.Size(45, 22);
            this.toggleServices.Name = "toggleServices";
            this.toggleServices.OffBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.toggleServices.OffToggleColor = System.Drawing.Color.White;
            this.toggleServices.OnBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(108)))), ((int)(((byte)(223)))));
            this.toggleServices.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.toggleServices.Size = new System.Drawing.Size(48, 22);
            this.toggleServices.TabIndex = 1;
            this.toggleServices.UseVisualStyleBackColor = true;
            // 
            // stageTasksPanel
            // 
            this.stageTasksPanel.BackColor = System.Drawing.Color.White;
            this.stageTasksPanel.ColumnCount = 2;
            this.stageTasksPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageTasksPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.stageTasksPanel.Controls.Add(this.labelStageTasks, 0, 0);
            this.stageTasksPanel.Controls.Add(this.toggleTasks, 1, 0);
            this.stageTasksPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stageTasksPanel.Location = new System.Drawing.Point(437, 30);
            this.stageTasksPanel.Margin = new System.Windows.Forms.Padding(0, 0, 18, 0);
            this.stageTasksPanel.Name = "stageTasksPanel";
            this.stageTasksPanel.RowCount = 1;
            this.stageTasksPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageTasksPanel.Size = new System.Drawing.Size(420, 30);
            this.stageTasksPanel.TabIndex = 3;
            // 
            // labelStageTasks
            // 
            this.labelStageTasks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelStageTasks.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelStageTasks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelStageTasks.Location = new System.Drawing.Point(0, 0);
            this.labelStageTasks.Margin = new System.Windows.Forms.Padding(0);
            this.labelStageTasks.Name = "labelStageTasks";
            this.labelStageTasks.Size = new System.Drawing.Size(358, 30);
            this.labelStageTasks.TabIndex = 0;
            this.labelStageTasks.Text = "labelStageTasks";
            this.labelStageTasks.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toggleTasks
            // 
            this.toggleTasks.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.toggleTasks.Location = new System.Drawing.Point(372, 4);
            this.toggleTasks.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.toggleTasks.MinimumSize = new System.Drawing.Size(45, 22);
            this.toggleTasks.Name = "toggleTasks";
            this.toggleTasks.OffBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.toggleTasks.OffToggleColor = System.Drawing.Color.White;
            this.toggleTasks.OnBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(108)))), ((int)(((byte)(223)))));
            this.toggleTasks.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.toggleTasks.Size = new System.Drawing.Size(48, 22);
            this.toggleTasks.TabIndex = 1;
            this.toggleTasks.UseVisualStyleBackColor = true;
            // 
            // stageFirewallPanel
            // 
            this.stageFirewallPanel.BackColor = System.Drawing.Color.White;
            this.stageFirewallPanel.ColumnCount = 2;
            this.stageFirewallPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageFirewallPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.stageFirewallPanel.Controls.Add(this.labelStageFirewall, 0, 0);
            this.stageFirewallPanel.Controls.Add(this.toggleFirewall, 1, 0);
            this.stageFirewallPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stageFirewallPanel.Location = new System.Drawing.Point(0, 60);
            this.stageFirewallPanel.Margin = new System.Windows.Forms.Padding(0, 0, 18, 0);
            this.stageFirewallPanel.Name = "stageFirewallPanel";
            this.stageFirewallPanel.RowCount = 1;
            this.stageFirewallPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageFirewallPanel.Size = new System.Drawing.Size(419, 30);
            this.stageFirewallPanel.TabIndex = 4;
            // 
            // labelStageFirewall
            // 
            this.labelStageFirewall.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelStageFirewall.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelStageFirewall.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelStageFirewall.Location = new System.Drawing.Point(0, 0);
            this.labelStageFirewall.Margin = new System.Windows.Forms.Padding(0);
            this.labelStageFirewall.Name = "labelStageFirewall";
            this.labelStageFirewall.Size = new System.Drawing.Size(357, 30);
            this.labelStageFirewall.TabIndex = 0;
            this.labelStageFirewall.Text = "labelStageFirewall";
            this.labelStageFirewall.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toggleFirewall
            // 
            this.toggleFirewall.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.toggleFirewall.Location = new System.Drawing.Point(371, 4);
            this.toggleFirewall.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.toggleFirewall.MinimumSize = new System.Drawing.Size(45, 22);
            this.toggleFirewall.Name = "toggleFirewall";
            this.toggleFirewall.OffBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.toggleFirewall.OffToggleColor = System.Drawing.Color.White;
            this.toggleFirewall.OnBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(108)))), ((int)(((byte)(223)))));
            this.toggleFirewall.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.toggleFirewall.Size = new System.Drawing.Size(48, 22);
            this.toggleFirewall.TabIndex = 1;
            this.toggleFirewall.UseVisualStyleBackColor = true;
            // 
            // stageHostsPanel
            // 
            this.stageHostsPanel.BackColor = System.Drawing.Color.White;
            this.stageHostsPanel.ColumnCount = 2;
            this.stageHostsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageHostsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.stageHostsPanel.Controls.Add(this.labelStageHosts, 0, 0);
            this.stageHostsPanel.Controls.Add(this.toggleHosts, 1, 0);
            this.stageHostsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stageHostsPanel.Location = new System.Drawing.Point(437, 60);
            this.stageHostsPanel.Margin = new System.Windows.Forms.Padding(0, 0, 18, 0);
            this.stageHostsPanel.Name = "stageHostsPanel";
            this.stageHostsPanel.RowCount = 1;
            this.stageHostsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageHostsPanel.Size = new System.Drawing.Size(420, 30);
            this.stageHostsPanel.TabIndex = 5;
            // 
            // labelStageHosts
            // 
            this.labelStageHosts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelStageHosts.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelStageHosts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelStageHosts.Location = new System.Drawing.Point(0, 0);
            this.labelStageHosts.Margin = new System.Windows.Forms.Padding(0);
            this.labelStageHosts.Name = "labelStageHosts";
            this.labelStageHosts.Size = new System.Drawing.Size(358, 30);
            this.labelStageHosts.TabIndex = 0;
            this.labelStageHosts.Text = "labelStageHosts";
            this.labelStageHosts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toggleHosts
            // 
            this.toggleHosts.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.toggleHosts.Location = new System.Drawing.Point(372, 4);
            this.toggleHosts.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.toggleHosts.MinimumSize = new System.Drawing.Size(45, 22);
            this.toggleHosts.Name = "toggleHosts";
            this.toggleHosts.OffBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.toggleHosts.OffToggleColor = System.Drawing.Color.White;
            this.toggleHosts.OnBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(108)))), ((int)(((byte)(223)))));
            this.toggleHosts.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.toggleHosts.Size = new System.Drawing.Size(48, 22);
            this.toggleHosts.TabIndex = 1;
            this.toggleHosts.UseVisualStyleBackColor = true;
            // 
            // stageUserProfilesPanel
            // 
            this.stageUserProfilesPanel.BackColor = System.Drawing.Color.White;
            this.stageUserProfilesPanel.ColumnCount = 2;
            this.stageUserProfilesPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageUserProfilesPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.stageUserProfilesPanel.Controls.Add(this.labelStageUserProfiles, 0, 0);
            this.stageUserProfilesPanel.Controls.Add(this.toggleUserProfiles, 1, 0);
            this.stageUserProfilesPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stageUserProfilesPanel.Location = new System.Drawing.Point(0, 90);
            this.stageUserProfilesPanel.Margin = new System.Windows.Forms.Padding(0, 0, 18, 0);
            this.stageUserProfilesPanel.Name = "stageUserProfilesPanel";
            this.stageUserProfilesPanel.RowCount = 1;
            this.stageUserProfilesPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageUserProfilesPanel.Size = new System.Drawing.Size(419, 30);
            this.stageUserProfilesPanel.TabIndex = 6;
            // 
            // labelStageUserProfiles
            // 
            this.labelStageUserProfiles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelStageUserProfiles.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelStageUserProfiles.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelStageUserProfiles.Location = new System.Drawing.Point(0, 0);
            this.labelStageUserProfiles.Margin = new System.Windows.Forms.Padding(0);
            this.labelStageUserProfiles.Name = "labelStageUserProfiles";
            this.labelStageUserProfiles.Size = new System.Drawing.Size(357, 30);
            this.labelStageUserProfiles.TabIndex = 0;
            this.labelStageUserProfiles.Text = "labelStageUserProfiles";
            this.labelStageUserProfiles.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toggleUserProfiles
            // 
            this.toggleUserProfiles.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.toggleUserProfiles.Location = new System.Drawing.Point(371, 4);
            this.toggleUserProfiles.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.toggleUserProfiles.MinimumSize = new System.Drawing.Size(45, 22);
            this.toggleUserProfiles.Name = "toggleUserProfiles";
            this.toggleUserProfiles.OffBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.toggleUserProfiles.OffToggleColor = System.Drawing.Color.White;
            this.toggleUserProfiles.OnBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(108)))), ((int)(((byte)(223)))));
            this.toggleUserProfiles.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.toggleUserProfiles.Size = new System.Drawing.Size(48, 22);
            this.toggleUserProfiles.TabIndex = 1;
            this.toggleUserProfiles.UseVisualStyleBackColor = true;
            // 
            // stageWmiPanel
            // 
            this.stageWmiPanel.BackColor = System.Drawing.Color.White;
            this.stageWmiPanel.ColumnCount = 2;
            this.stageWmiPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageWmiPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.stageWmiPanel.Controls.Add(this.labelStageWmi, 0, 0);
            this.stageWmiPanel.Controls.Add(this.toggleWmi, 1, 0);
            this.stageWmiPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stageWmiPanel.Location = new System.Drawing.Point(437, 90);
            this.stageWmiPanel.Margin = new System.Windows.Forms.Padding(0, 0, 18, 0);
            this.stageWmiPanel.Name = "stageWmiPanel";
            this.stageWmiPanel.RowCount = 1;
            this.stageWmiPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageWmiPanel.Size = new System.Drawing.Size(420, 30);
            this.stageWmiPanel.TabIndex = 7;
            // 
            // labelStageWmi
            // 
            this.labelStageWmi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelStageWmi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelStageWmi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelStageWmi.Location = new System.Drawing.Point(0, 0);
            this.labelStageWmi.Margin = new System.Windows.Forms.Padding(0);
            this.labelStageWmi.Name = "labelStageWmi";
            this.labelStageWmi.Size = new System.Drawing.Size(358, 30);
            this.labelStageWmi.TabIndex = 0;
            this.labelStageWmi.Text = "labelStageWmi";
            this.labelStageWmi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toggleWmi
            // 
            this.toggleWmi.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.toggleWmi.Location = new System.Drawing.Point(372, 4);
            this.toggleWmi.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.toggleWmi.MinimumSize = new System.Drawing.Size(45, 22);
            this.toggleWmi.Name = "toggleWmi";
            this.toggleWmi.OffBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.toggleWmi.OffToggleColor = System.Drawing.Color.White;
            this.toggleWmi.OnBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(108)))), ((int)(((byte)(223)))));
            this.toggleWmi.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.toggleWmi.Size = new System.Drawing.Size(48, 22);
            this.toggleWmi.TabIndex = 1;
            this.toggleWmi.UseVisualStyleBackColor = true;
            // 
            // stageRootkitsPanel
            // 
            this.stageRootkitsPanel.BackColor = System.Drawing.Color.White;
            this.stageRootkitsPanel.ColumnCount = 2;
            this.stageRootkitsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageRootkitsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.stageRootkitsPanel.Controls.Add(this.labelStageRootkits, 0, 0);
            this.stageRootkitsPanel.Controls.Add(this.toggleRootkits, 1, 0);
            this.stageRootkitsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stageRootkitsPanel.Location = new System.Drawing.Point(0, 120);
            this.stageRootkitsPanel.Margin = new System.Windows.Forms.Padding(0, 0, 18, 0);
            this.stageRootkitsPanel.Name = "stageRootkitsPanel";
            this.stageRootkitsPanel.RowCount = 1;
            this.stageRootkitsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageRootkitsPanel.Size = new System.Drawing.Size(419, 30);
            this.stageRootkitsPanel.TabIndex = 8;
            // 
            // labelStageRootkits
            // 
            this.labelStageRootkits.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelStageRootkits.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelStageRootkits.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelStageRootkits.Location = new System.Drawing.Point(0, 0);
            this.labelStageRootkits.Margin = new System.Windows.Forms.Padding(0);
            this.labelStageRootkits.Name = "labelStageRootkits";
            this.labelStageRootkits.Size = new System.Drawing.Size(357, 30);
            this.labelStageRootkits.TabIndex = 0;
            this.labelStageRootkits.Text = "labelStageRootkits";
            this.labelStageRootkits.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toggleRootkits
            // 
            this.toggleRootkits.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.toggleRootkits.Location = new System.Drawing.Point(371, 4);
            this.toggleRootkits.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.toggleRootkits.MinimumSize = new System.Drawing.Size(45, 22);
            this.toggleRootkits.Name = "toggleRootkits";
            this.toggleRootkits.OffBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.toggleRootkits.OffToggleColor = System.Drawing.Color.White;
            this.toggleRootkits.OnBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(108)))), ((int)(((byte)(223)))));
            this.toggleRootkits.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.toggleRootkits.Size = new System.Drawing.Size(48, 22);
            this.toggleRootkits.TabIndex = 1;
            this.toggleRootkits.UseVisualStyleBackColor = true;
            // 
            // stageSignaturesPanel
            // 
            this.stageSignaturesPanel.BackColor = System.Drawing.Color.White;
            this.stageSignaturesPanel.ColumnCount = 2;
            this.stageSignaturesPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageSignaturesPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.stageSignaturesPanel.Controls.Add(this.labelStageSignatures, 0, 0);
            this.stageSignaturesPanel.Controls.Add(this.toggleSignatures, 1, 0);
            this.stageSignaturesPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stageSignaturesPanel.Location = new System.Drawing.Point(437, 120);
            this.stageSignaturesPanel.Margin = new System.Windows.Forms.Padding(0, 0, 18, 0);
            this.stageSignaturesPanel.Name = "stageSignaturesPanel";
            this.stageSignaturesPanel.RowCount = 1;
            this.stageSignaturesPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageSignaturesPanel.Size = new System.Drawing.Size(420, 30);
            this.stageSignaturesPanel.TabIndex = 9;
            // 
            // labelStageSignatures
            // 
            this.labelStageSignatures.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelStageSignatures.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelStageSignatures.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelStageSignatures.Location = new System.Drawing.Point(0, 0);
            this.labelStageSignatures.Margin = new System.Windows.Forms.Padding(0);
            this.labelStageSignatures.Name = "labelStageSignatures";
            this.labelStageSignatures.Size = new System.Drawing.Size(358, 30);
            this.labelStageSignatures.TabIndex = 0;
            this.labelStageSignatures.Text = "labelStageSignatures";
            this.labelStageSignatures.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toggleSignatures
            // 
            this.toggleSignatures.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.toggleSignatures.Location = new System.Drawing.Point(372, 4);
            this.toggleSignatures.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.toggleSignatures.MinimumSize = new System.Drawing.Size(45, 22);
            this.toggleSignatures.Name = "toggleSignatures";
            this.toggleSignatures.OffBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.toggleSignatures.OffToggleColor = System.Drawing.Color.White;
            this.toggleSignatures.OnBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(108)))), ((int)(((byte)(223)))));
            this.toggleSignatures.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.toggleSignatures.Size = new System.Drawing.Size(48, 22);
            this.toggleSignatures.TabIndex = 1;
            this.toggleSignatures.UseVisualStyleBackColor = true;
            // 
            // stageFileSystemPanel
            // 
            this.stageFileSystemPanel.BackColor = System.Drawing.Color.White;
            this.stageFileSystemPanel.ColumnCount = 2;
            this.stageFileSystemPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageFileSystemPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.stageFileSystemPanel.Controls.Add(this.labelStageFileSystem, 0, 0);
            this.stageFileSystemPanel.Controls.Add(this.toggleFileSystem, 1, 0);
            this.stageFileSystemPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stageFileSystemPanel.Location = new System.Drawing.Point(0, 150);
            this.stageFileSystemPanel.Margin = new System.Windows.Forms.Padding(0, 0, 18, 0);
            this.stageFileSystemPanel.Name = "stageFileSystemPanel";
            this.stageFileSystemPanel.RowCount = 1;
            this.stageFileSystemPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageFileSystemPanel.Size = new System.Drawing.Size(419, 30);
            this.stageFileSystemPanel.TabIndex = 10;
            // 
            // labelStageFileSystem
            // 
            this.labelStageFileSystem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelStageFileSystem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelStageFileSystem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelStageFileSystem.Location = new System.Drawing.Point(0, 0);
            this.labelStageFileSystem.Margin = new System.Windows.Forms.Padding(0);
            this.labelStageFileSystem.Name = "labelStageFileSystem";
            this.labelStageFileSystem.Size = new System.Drawing.Size(357, 30);
            this.labelStageFileSystem.TabIndex = 0;
            this.labelStageFileSystem.Text = "labelStageFileSystem";
            this.labelStageFileSystem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toggleFileSystem
            // 
            this.toggleFileSystem.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.toggleFileSystem.Location = new System.Drawing.Point(371, 4);
            this.toggleFileSystem.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.toggleFileSystem.MinimumSize = new System.Drawing.Size(45, 22);
            this.toggleFileSystem.Name = "toggleFileSystem";
            this.toggleFileSystem.OffBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.toggleFileSystem.OffToggleColor = System.Drawing.Color.White;
            this.toggleFileSystem.OnBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(108)))), ((int)(((byte)(223)))));
            this.toggleFileSystem.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.toggleFileSystem.Size = new System.Drawing.Size(48, 22);
            this.toggleFileSystem.TabIndex = 1;
            this.toggleFileSystem.UseVisualStyleBackColor = true;
            // 
            // stageShellStartupPanel
            // 
            this.stageShellStartupPanel.BackColor = System.Drawing.Color.White;
            this.stageShellStartupPanel.ColumnCount = 2;
            this.stageShellStartupPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageShellStartupPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.stageShellStartupPanel.Controls.Add(this.labelStageShellStartup, 0, 0);
            this.stageShellStartupPanel.Controls.Add(this.toggleShellStartup, 1, 0);
            this.stageShellStartupPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stageShellStartupPanel.Location = new System.Drawing.Point(437, 150);
            this.stageShellStartupPanel.Margin = new System.Windows.Forms.Padding(0, 0, 18, 0);
            this.stageShellStartupPanel.Name = "stageShellStartupPanel";
            this.stageShellStartupPanel.RowCount = 1;
            this.stageShellStartupPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageShellStartupPanel.Size = new System.Drawing.Size(420, 30);
            this.stageShellStartupPanel.TabIndex = 11;
            // 
            // labelStageShellStartup
            // 
            this.labelStageShellStartup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelStageShellStartup.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelStageShellStartup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelStageShellStartup.Location = new System.Drawing.Point(0, 0);
            this.labelStageShellStartup.Margin = new System.Windows.Forms.Padding(0);
            this.labelStageShellStartup.Name = "labelStageShellStartup";
            this.labelStageShellStartup.Size = new System.Drawing.Size(358, 30);
            this.labelStageShellStartup.TabIndex = 0;
            this.labelStageShellStartup.Text = "labelStageShellStartup";
            this.labelStageShellStartup.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toggleShellStartup
            // 
            this.toggleShellStartup.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.toggleShellStartup.Location = new System.Drawing.Point(372, 4);
            this.toggleShellStartup.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.toggleShellStartup.MinimumSize = new System.Drawing.Size(45, 22);
            this.toggleShellStartup.Name = "toggleShellStartup";
            this.toggleShellStartup.OffBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.toggleShellStartup.OffToggleColor = System.Drawing.Color.White;
            this.toggleShellStartup.OnBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(108)))), ((int)(((byte)(223)))));
            this.toggleShellStartup.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.toggleShellStartup.Size = new System.Drawing.Size(48, 22);
            this.toggleShellStartup.TabIndex = 1;
            this.toggleShellStartup.UseVisualStyleBackColor = true;
            // 
            // labelDepth
            // 
            this.labelDepth.AutoSize = true;
            this.labelDepth.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelDepth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelDepth.Location = new System.Drawing.Point(18, 232);
            this.labelDepth.Name = "labelDepth";
            this.labelDepth.Size = new System.Drawing.Size(75, 19);
            this.labelDepth.TabIndex = 3;
            this.labelDepth.Text = "labelDepth";
            // 
            // numericDepth
            // 
            this.numericDepth.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numericDepth.Location = new System.Drawing.Point(100, 229);
            this.numericDepth.Maximum = new decimal(new int[] {
            16,
            0,
            0,
            0});
            this.numericDepth.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericDepth.Name = "numericDepth";
            this.numericDepth.Size = new System.Drawing.Size(60, 25);
            this.numericDepth.TabIndex = 4;
            this.numericDepth.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numericDepth.Value = new decimal(new int[] {
            8,
            0,
            0,
            0});
            // 
            // checkScanOnly
            // 
            this.checkScanOnly.AutoSize = true;
            this.checkScanOnly.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.checkScanOnly.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.checkScanOnly.Location = new System.Drawing.Point(190, 232);
            this.checkScanOnly.Name = "checkScanOnly";
            this.checkScanOnly.Size = new System.Drawing.Size(119, 23);
            this.checkScanOnly.TabIndex = 5;
            this.checkScanOnly.Text = "checkScanOnly";
            this.checkScanOnly.UseVisualStyleBackColor = true;
            this.checkScanOnly.CheckedChanged += new System.EventHandler(this.checkScanOnly_CheckedChanged);
            // 
            // checkRemoveEmptyTasks
            // 
            this.checkRemoveEmptyTasks.AutoSize = true;
            this.checkRemoveEmptyTasks.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.checkRemoveEmptyTasks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.checkRemoveEmptyTasks.Location = new System.Drawing.Point(340, 232);
            this.checkRemoveEmptyTasks.Name = "checkRemoveEmptyTasks";
            this.checkRemoveEmptyTasks.Size = new System.Drawing.Size(181, 23);
            this.checkRemoveEmptyTasks.TabIndex = 6;
            this.checkRemoveEmptyTasks.Text = "checkRemoveEmptyTasks";
            this.checkRemoveEmptyTasks.UseVisualStyleBackColor = true;
            // 
            // checkScanAllDrives
            // 
            this.checkScanAllDrives.AutoSize = true;
            this.checkScanAllDrives.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.checkScanAllDrives.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.checkScanAllDrives.Location = new System.Drawing.Point(540, 232);
            this.checkScanAllDrives.Name = "checkScanAllDrives";
            this.checkScanAllDrives.Size = new System.Drawing.Size(143, 23);
            this.checkScanAllDrives.TabIndex = 7;
            this.checkScanAllDrives.Text = "checkScanAllDrives";
            this.checkScanAllDrives.UseVisualStyleBackColor = true;
            this.checkScanAllDrives.CheckedChanged += new System.EventHandler(this.checkScanAllDrives_CheckedChanged);
            // 
            // checkVerboseLog
            // 
            this.checkVerboseLog.AutoSize = true;
            this.checkVerboseLog.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.checkVerboseLog.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.checkVerboseLog.Location = new System.Drawing.Point(712, 232);
            this.checkVerboseLog.Name = "checkVerboseLog";
            this.checkVerboseLog.Size = new System.Drawing.Size(134, 23);
            this.checkVerboseLog.TabIndex = 8;
            this.checkVerboseLog.Text = "checkVerboseLog";
            this.checkVerboseLog.UseVisualStyleBackColor = true;
            // 
            // selectiveBottom
            // 
            this.selectiveBottom.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.selectiveBottom.BackColor = System.Drawing.Color.White;
            this.selectiveBottom.Controls.Add(this.checkFolder);
            this.selectiveBottom.Controls.Add(this.textFolder);
            this.selectiveBottom.Controls.Add(this.buttonBrowse);
            this.selectiveBottom.Controls.Add(this.buttonStartSelective);
            this.selectiveBottom.Location = new System.Drawing.Point(18, 268);
            this.selectiveBottom.Name = "selectiveBottom";
            this.selectiveBottom.Size = new System.Drawing.Size(875, 44);
            this.selectiveBottom.TabIndex = 2;
            // 
            // checkFolder
            // 
            this.checkFolder.AutoSize = true;
            this.checkFolder.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.checkFolder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.checkFolder.Location = new System.Drawing.Point(0, 12);
            this.checkFolder.Name = "checkFolder";
            this.checkFolder.Size = new System.Drawing.Size(100, 23);
            this.checkFolder.TabIndex = 0;
            this.checkFolder.Text = "checkFolder";
            this.checkFolder.UseVisualStyleBackColor = true;
            this.checkFolder.CheckedChanged += new System.EventHandler(this.checkFolder_CheckedChanged);
            // 
            // textFolder
            // 
            this.textFolder.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textFolder.Enabled = false;
            this.textFolder.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.textFolder.Location = new System.Drawing.Point(200, 9);
            this.textFolder.Name = "textFolder";
            this.textFolder.ReadOnly = true;
            this.textFolder.Size = new System.Drawing.Size(375, 25);
            this.textFolder.TabIndex = 1;
            // 
            // buttonBrowse
            // 
            this.buttonBrowse.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonBrowse.BackColor = System.Drawing.Color.White;
            this.buttonBrowse.CornerRadius = 6;
            this.buttonBrowse.Enabled = false;
            this.buttonBrowse.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.buttonBrowse.FlatAppearance.BorderSize = 0;
            this.buttonBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonBrowse.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.buttonBrowse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.buttonBrowse.Location = new System.Drawing.Point(585, 6);
            this.buttonBrowse.Name = "buttonBrowse";
            this.buttonBrowse.Size = new System.Drawing.Size(110, 32);
            this.buttonBrowse.TabIndex = 2;
            this.buttonBrowse.Text = "buttonBrowse";
            this.buttonBrowse.UseVisualStyleBackColor = false;
            this.buttonBrowse.Click += new System.EventHandler(this.buttonBrowse_Click);
            // 
            // buttonStartSelective
            // 
            this.buttonStartSelective.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonStartSelective.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(108)))), ((int)(((byte)(223)))));
            this.buttonStartSelective.CornerRadius = 6;
            this.buttonStartSelective.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(108)))), ((int)(((byte)(223)))));
            this.buttonStartSelective.FlatAppearance.BorderSize = 0;
            this.buttonStartSelective.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonStartSelective.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.buttonStartSelective.ForeColor = System.Drawing.Color.White;
            this.buttonStartSelective.Location = new System.Drawing.Point(705, 2);
            this.buttonStartSelective.Name = "buttonStartSelective";
            this.buttonStartSelective.Size = new System.Drawing.Size(170, 40);
            this.buttonStartSelective.TabIndex = 3;
            this.buttonStartSelective.Text = "buttonStartSelective";
            this.buttonStartSelective.UseVisualStyleBackColor = false;
            this.buttonStartSelective.Click += new System.EventHandler(this.buttonStartSelective_Click);
            // 
            // labelHint
            // 
            this.labelHint.AutoSize = true;
            this.labelHint.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(120)))), ((int)(((byte)(132)))));
            this.labelHint.Location = new System.Drawing.Point(0, 462);
            this.labelHint.Margin = new System.Windows.Forms.Padding(0, 14, 0, 0);
            this.labelHint.Name = "labelHint";
            this.labelHint.Size = new System.Drawing.Size(63, 19);
            this.labelHint.TabIndex = 2;
            this.labelHint.Text = "labelHint";
            // 
            // statusPanel
            // 
            this.statusPanel.BackColor = System.Drawing.Color.White;
            this.statusPanel.Controls.Add(this.labelStage);
            this.statusPanel.Controls.Add(this.labelDetail);
            this.statusPanel.Controls.Add(this.progressScan);
            this.statusPanel.Controls.Add(this.buttonStop);
            this.statusPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusPanel.Location = new System.Drawing.Point(0, 452);
            this.statusPanel.Margin = new System.Windows.Forms.Padding(0, 8, 0, 8);
            this.statusPanel.Name = "statusPanel";
            this.statusPanel.Size = new System.Drawing.Size(928, 88);
            this.statusPanel.TabIndex = 2;
            this.statusPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // labelStage
            // 
            this.labelStage.AutoSize = true;
            this.labelStage.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelStage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelStage.Location = new System.Drawing.Point(18, 14);
            this.labelStage.Name = "labelStage";
            this.labelStage.Size = new System.Drawing.Size(80, 19);
            this.labelStage.TabIndex = 0;
            this.labelStage.Text = "labelStage";
            // 
            // labelDetail
            // 
            this.labelDetail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelDetail.AutoEllipsis = true;
            this.labelDetail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelDetail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(120)))), ((int)(((byte)(132)))));
            this.labelDetail.Location = new System.Drawing.Point(18, 40);
            this.labelDetail.Name = "labelDetail";
            this.labelDetail.Size = new System.Drawing.Size(677, 20);
            this.labelDetail.TabIndex = 1;
            // 
            // progressScan
            // 
            this.progressScan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.progressScan.Location = new System.Drawing.Point(18, 68);
            this.progressScan.Name = "progressScan";
            this.progressScan.Size = new System.Drawing.Size(883, 10);
            this.progressScan.TabIndex = 2;
            // 
            // buttonStop
            // 
            this.buttonStop.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonStop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.buttonStop.CornerRadius = 6;
            this.buttonStop.Enabled = false;
            this.buttonStop.Visible = false;
            this.buttonStop.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.buttonStop.FlatAppearance.BorderSize = 0;
            this.buttonStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonStop.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.buttonStop.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.buttonStop.Location = new System.Drawing.Point(771, 18);
            this.buttonStop.Name = "buttonStop";
            this.buttonStop.Size = new System.Drawing.Size(130, 40);
            this.buttonStop.TabIndex = 3;
            this.buttonStop.Text = "buttonStop";
            this.buttonStop.UseVisualStyleBackColor = false;
            this.buttonStop.Click += new System.EventHandler(this.buttonStop_Click);
            // 
            // countersTable
            // 
            this.countersTable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.countersTable.ColumnCount = 4;
            this.countersTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.countersTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.countersTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.countersTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.countersTable.Controls.Add(this.panelFound, 0, 0);
            this.countersTable.Controls.Add(this.panelNeutralized, 1, 0);
            this.countersTable.Controls.Add(this.panelSuspicious, 2, 0);
            this.countersTable.Controls.Add(this.panelSkipped, 3, 0);
            this.countersTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.countersTable.Location = new System.Drawing.Point(0, 548);
            this.countersTable.Margin = new System.Windows.Forms.Padding(0);
            this.countersTable.Name = "countersTable";
            this.countersTable.RowCount = 1;
            this.countersTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.countersTable.Size = new System.Drawing.Size(928, 86);
            this.countersTable.TabIndex = 3;
            // 
            // panelFound
            // 
            this.panelFound.BackColor = System.Drawing.Color.White;
            this.panelFound.Controls.Add(this.labelFoundValue);
            this.panelFound.Controls.Add(this.labelFoundCaption);
            this.panelFound.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFound.Location = new System.Drawing.Point(0, 0);
            this.panelFound.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.panelFound.Name = "panelFound";
            this.panelFound.Size = new System.Drawing.Size(220, 86);
            this.panelFound.TabIndex = 0;
            this.panelFound.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // labelFoundValue
            // 
            this.labelFoundValue.AutoSize = true;
            this.labelFoundValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.labelFoundValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelFoundValue.Location = new System.Drawing.Point(18, 12);
            this.labelFoundValue.Name = "labelFoundValue";
            this.labelFoundValue.Size = new System.Drawing.Size(33, 37);
            this.labelFoundValue.TabIndex = 0;
            this.labelFoundValue.Text = "0";
            // 
            // labelFoundCaption
            // 
            this.labelFoundCaption.AutoSize = true;
            this.labelFoundCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelFoundCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(120)))), ((int)(((byte)(132)))));
            this.labelFoundCaption.Location = new System.Drawing.Point(18, 52);
            this.labelFoundCaption.Name = "labelFoundCaption";
            this.labelFoundCaption.Size = new System.Drawing.Size(108, 15);
            this.labelFoundCaption.TabIndex = 1;
            this.labelFoundCaption.Text = "labelFoundCaption";
            // 
            // panelNeutralized
            // 
            this.panelNeutralized.BackColor = System.Drawing.Color.White;
            this.panelNeutralized.Controls.Add(this.labelNeutralizedValue);
            this.panelNeutralized.Controls.Add(this.labelNeutralizedCaption);
            this.panelNeutralized.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelNeutralized.Location = new System.Drawing.Point(232, 0);
            this.panelNeutralized.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.panelNeutralized.Name = "panelNeutralized";
            this.panelNeutralized.Size = new System.Drawing.Size(220, 86);
            this.panelNeutralized.TabIndex = 1;
            this.panelNeutralized.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // labelNeutralizedValue
            // 
            this.labelNeutralizedValue.AutoSize = true;
            this.labelNeutralizedValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.labelNeutralizedValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelNeutralizedValue.Location = new System.Drawing.Point(18, 12);
            this.labelNeutralizedValue.Name = "labelNeutralizedValue";
            this.labelNeutralizedValue.Size = new System.Drawing.Size(33, 37);
            this.labelNeutralizedValue.TabIndex = 0;
            this.labelNeutralizedValue.Text = "0";
            // 
            // labelNeutralizedCaption
            // 
            this.labelNeutralizedCaption.AutoSize = true;
            this.labelNeutralizedCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelNeutralizedCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(120)))), ((int)(((byte)(132)))));
            this.labelNeutralizedCaption.Location = new System.Drawing.Point(18, 52);
            this.labelNeutralizedCaption.Name = "labelNeutralizedCaption";
            this.labelNeutralizedCaption.Size = new System.Drawing.Size(134, 15);
            this.labelNeutralizedCaption.TabIndex = 1;
            this.labelNeutralizedCaption.Text = "labelNeutralizedCaption";
            // 
            // panelSuspicious
            // 
            this.panelSuspicious.BackColor = System.Drawing.Color.White;
            this.panelSuspicious.Controls.Add(this.labelSuspiciousValue);
            this.panelSuspicious.Controls.Add(this.labelSuspiciousCaption);
            this.panelSuspicious.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSuspicious.Location = new System.Drawing.Point(464, 0);
            this.panelSuspicious.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.panelSuspicious.Name = "panelSuspicious";
            this.panelSuspicious.Size = new System.Drawing.Size(220, 86);
            this.panelSuspicious.TabIndex = 2;
            this.panelSuspicious.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // labelSuspiciousValue
            // 
            this.labelSuspiciousValue.AutoSize = true;
            this.labelSuspiciousValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.labelSuspiciousValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelSuspiciousValue.Location = new System.Drawing.Point(18, 12);
            this.labelSuspiciousValue.Name = "labelSuspiciousValue";
            this.labelSuspiciousValue.Size = new System.Drawing.Size(33, 37);
            this.labelSuspiciousValue.TabIndex = 0;
            this.labelSuspiciousValue.Text = "0";
            // 
            // labelSuspiciousCaption
            // 
            this.labelSuspiciousCaption.AutoSize = true;
            this.labelSuspiciousCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelSuspiciousCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(120)))), ((int)(((byte)(132)))));
            this.labelSuspiciousCaption.Location = new System.Drawing.Point(18, 52);
            this.labelSuspiciousCaption.Name = "labelSuspiciousCaption";
            this.labelSuspiciousCaption.Size = new System.Drawing.Size(130, 15);
            this.labelSuspiciousCaption.TabIndex = 1;
            this.labelSuspiciousCaption.Text = "labelSuspiciousCaption";
            // 
            // panelSkipped
            // 
            this.panelSkipped.BackColor = System.Drawing.Color.White;
            this.panelSkipped.Controls.Add(this.labelSkippedValue);
            this.panelSkipped.Controls.Add(this.labelSkippedCaption);
            this.panelSkipped.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSkipped.Location = new System.Drawing.Point(696, 0);
            this.panelSkipped.Margin = new System.Windows.Forms.Padding(0);
            this.panelSkipped.Name = "panelSkipped";
            this.panelSkipped.Size = new System.Drawing.Size(232, 86);
            this.panelSkipped.TabIndex = 3;
            this.panelSkipped.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // labelSkippedValue
            // 
            this.labelSkippedValue.AutoSize = true;
            this.labelSkippedValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.labelSkippedValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelSkippedValue.Location = new System.Drawing.Point(18, 12);
            this.labelSkippedValue.Name = "labelSkippedValue";
            this.labelSkippedValue.Size = new System.Drawing.Size(33, 37);
            this.labelSkippedValue.TabIndex = 0;
            this.labelSkippedValue.Text = "0";
            // 
            // labelSkippedCaption
            // 
            this.labelSkippedCaption.AutoSize = true;
            this.labelSkippedCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelSkippedCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(120)))), ((int)(((byte)(132)))));
            this.labelSkippedCaption.Location = new System.Drawing.Point(18, 52);
            this.labelSkippedCaption.Name = "labelSkippedCaption";
            this.labelSkippedCaption.Size = new System.Drawing.Size(116, 15);
            this.labelSkippedCaption.TabIndex = 1;
            this.labelSkippedCaption.Text = "labelSkippedCaption";
            // 
            // ScanPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.rootLayout);
            this.Name = "ScanPage";
            this.Padding = new System.Windows.Forms.Padding(26, 20, 26, 20);
            this.Size = new System.Drawing.Size(980, 674);
            this.rootLayout.ResumeLayout(false);
            this.contentFlow.ResumeLayout(false);
            this.contentFlow.PerformLayout();
            this.cardsFlow.ResumeLayout(false);
            this.cardQuick.ResumeLayout(false);
            this.cardQuick.PerformLayout();
            this.cardFull.ResumeLayout(false);
            this.cardFull.PerformLayout();
            this.cardSelective.ResumeLayout(false);
            this.cardSelective.PerformLayout();
            this.selectivePanel.ResumeLayout(false);
            this.selectivePanel.PerformLayout();
            this.stagesTable.ResumeLayout(false);
            this.stageProcessesPanel.ResumeLayout(false);
            this.stageRegistryPanel.ResumeLayout(false);
            this.stageServicesPanel.ResumeLayout(false);
            this.stageTasksPanel.ResumeLayout(false);
            this.stageFirewallPanel.ResumeLayout(false);
            this.stageHostsPanel.ResumeLayout(false);
            this.stageUserProfilesPanel.ResumeLayout(false);
            this.stageWmiPanel.ResumeLayout(false);
            this.stageRootkitsPanel.ResumeLayout(false);
            this.stageSignaturesPanel.ResumeLayout(false);
            this.stageFileSystemPanel.ResumeLayout(false);
            this.stageShellStartupPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numericDepth)).EndInit();
            this.selectiveBottom.ResumeLayout(false);
            this.selectiveBottom.PerformLayout();
            this.statusPanel.ResumeLayout(false);
            this.statusPanel.PerformLayout();
            this.countersTable.ResumeLayout(false);
            this.panelFound.ResumeLayout(false);
            this.panelFound.PerformLayout();
            this.panelNeutralized.ResumeLayout(false);
            this.panelNeutralized.PerformLayout();
            this.panelSuspicious.ResumeLayout(false);
            this.panelSuspicious.PerformLayout();
            this.panelSkipped.ResumeLayout(false);
            this.panelSkipped.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel rootLayout;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.FlowLayoutPanel contentFlow;
        private System.Windows.Forms.FlowLayoutPanel cardsFlow;
        private System.Windows.Forms.Panel cardQuick;
        private System.Windows.Forms.Label labelQuickTitle;
        private System.Windows.Forms.Label labelQuickDesc;
        private System.Windows.Forms.Panel cardFull;
        private System.Windows.Forms.Label labelFullTitle;
        private System.Windows.Forms.Label labelFullDesc;
        private System.Windows.Forms.Panel cardSelective;
        private System.Windows.Forms.Label labelSelectiveTitle;
        private System.Windows.Forms.Label labelSelectiveDesc;
        private System.Windows.Forms.Panel selectivePanel;
        private System.Windows.Forms.Label labelSelectiveHeader;
        private System.Windows.Forms.TableLayoutPanel stagesTable;
        private System.Windows.Forms.TableLayoutPanel stageProcessesPanel;
        private System.Windows.Forms.Label labelStageProcesses;
        private MSearch.ToggleSwitch toggleProcesses;
        private System.Windows.Forms.TableLayoutPanel stageRegistryPanel;
        private System.Windows.Forms.Label labelStageRegistry;
        private MSearch.ToggleSwitch toggleRegistry;
        private System.Windows.Forms.TableLayoutPanel stageServicesPanel;
        private System.Windows.Forms.Label labelStageServices;
        private MSearch.ToggleSwitch toggleServices;
        private System.Windows.Forms.TableLayoutPanel stageTasksPanel;
        private System.Windows.Forms.Label labelStageTasks;
        private MSearch.ToggleSwitch toggleTasks;
        private System.Windows.Forms.TableLayoutPanel stageFirewallPanel;
        private System.Windows.Forms.Label labelStageFirewall;
        private MSearch.ToggleSwitch toggleFirewall;
        private System.Windows.Forms.TableLayoutPanel stageHostsPanel;
        private System.Windows.Forms.Label labelStageHosts;
        private MSearch.ToggleSwitch toggleHosts;
        private System.Windows.Forms.TableLayoutPanel stageUserProfilesPanel;
        private System.Windows.Forms.Label labelStageUserProfiles;
        private MSearch.ToggleSwitch toggleUserProfiles;
        private System.Windows.Forms.TableLayoutPanel stageWmiPanel;
        private System.Windows.Forms.Label labelStageWmi;
        private MSearch.ToggleSwitch toggleWmi;
        private System.Windows.Forms.TableLayoutPanel stageRootkitsPanel;
        private System.Windows.Forms.Label labelStageRootkits;
        private MSearch.ToggleSwitch toggleRootkits;
        private System.Windows.Forms.TableLayoutPanel stageSignaturesPanel;
        private System.Windows.Forms.Label labelStageSignatures;
        private MSearch.ToggleSwitch toggleSignatures;
        private System.Windows.Forms.TableLayoutPanel stageFileSystemPanel;
        private System.Windows.Forms.Label labelStageFileSystem;
        private MSearch.ToggleSwitch toggleFileSystem;
        private System.Windows.Forms.TableLayoutPanel stageShellStartupPanel;
        private System.Windows.Forms.Label labelStageShellStartup;
        private MSearch.ToggleSwitch toggleShellStartup;
        private System.Windows.Forms.Label labelDepth;
        private System.Windows.Forms.NumericUpDown numericDepth;
        private System.Windows.Forms.CheckBox checkScanOnly;
        private System.Windows.Forms.CheckBox checkRemoveEmptyTasks;
        private System.Windows.Forms.CheckBox checkScanAllDrives;
        private System.Windows.Forms.CheckBox checkVerboseLog;
        private System.Windows.Forms.Panel selectiveBottom;
        private System.Windows.Forms.CheckBox checkFolder;
        private System.Windows.Forms.TextBox textFolder;
        private MSearch.UI.RoundButton buttonBrowse;
        private MSearch.UI.RoundButton buttonStartSelective;
        private MSearch.UI.RoundButton buttonClearSelection;
        private System.Windows.Forms.Label labelHint;
        private System.Windows.Forms.Panel statusPanel;
        private System.Windows.Forms.Label labelStage;
        private System.Windows.Forms.Label labelDetail;
        private System.Windows.Forms.ProgressBar progressScan;
        private MSearch.UI.RoundButton buttonStop;
        private System.Windows.Forms.TableLayoutPanel countersTable;
        private System.Windows.Forms.Panel panelFound;
        private System.Windows.Forms.Label labelFoundValue;
        private System.Windows.Forms.Label labelFoundCaption;
        private System.Windows.Forms.Panel panelNeutralized;
        private System.Windows.Forms.Label labelNeutralizedValue;
        private System.Windows.Forms.Label labelNeutralizedCaption;
        private System.Windows.Forms.Panel panelSuspicious;
        private System.Windows.Forms.Label labelSuspiciousValue;
        private System.Windows.Forms.Label labelSuspiciousCaption;
        private System.Windows.Forms.Panel panelSkipped;
        private System.Windows.Forms.Label labelSkippedValue;
        private System.Windows.Forms.Label labelSkippedCaption;
    }
}
