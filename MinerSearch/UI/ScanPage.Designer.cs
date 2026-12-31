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
            this.rootLayout.Location = new System.Drawing.Point(32, 25);
            this.rootLayout.Margin = new System.Windows.Forms.Padding(0);
            this.rootLayout.Name = "rootLayout";
            this.rootLayout.RowCount = 4;
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 108F));
            this.rootLayout.Size = new System.Drawing.Size(1161, 792);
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
            this.labelTitle.Size = new System.Drawing.Size(1161, 68);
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
            this.contentFlow.Location = new System.Drawing.Point(0, 68);
            this.contentFlow.Margin = new System.Windows.Forms.Padding(0);
            this.contentFlow.Name = "contentFlow";
            this.contentFlow.Size = new System.Drawing.Size(1161, 486);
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
            this.cardsFlow.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.cardsFlow.Name = "cardsFlow";
            this.cardsFlow.Size = new System.Drawing.Size(1139, 125);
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
            this.cardQuick.Margin = new System.Windows.Forms.Padding(0, 0, 18, 0);
            this.cardQuick.Name = "cardQuick";
            this.cardQuick.Size = new System.Drawing.Size(300, 125);
            this.cardQuick.TabIndex = 0;
            this.cardQuick.Click += new System.EventHandler(this.cardQuick_Click);
            this.cardQuick.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            this.cardQuick.MouseEnter += new System.EventHandler(this.CardHover_MouseEnter);
            this.cardQuick.MouseLeave += new System.EventHandler(this.CardHover_MouseLeave);
            // 
            // labelQuickTitle
            // 
            this.labelQuickTitle.AutoSize = true;
            this.labelQuickTitle.BackColor = System.Drawing.Color.Transparent;
            this.labelQuickTitle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.labelQuickTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.labelQuickTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelQuickTitle.Location = new System.Drawing.Point(22, 20);
            this.labelQuickTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelQuickTitle.Name = "labelQuickTitle";
            this.labelQuickTitle.Size = new System.Drawing.Size(168, 30);
            this.labelQuickTitle.TabIndex = 0;
            this.labelQuickTitle.Text = "labelQuickTitle";
            this.labelQuickTitle.Click += new System.EventHandler(this.cardQuick_Click);
            this.labelQuickTitle.MouseEnter += new System.EventHandler(this.CardHover_MouseEnter);
            this.labelQuickTitle.MouseLeave += new System.EventHandler(this.CardHover_MouseLeave);
            // 
            // labelQuickDesc
            // 
            this.labelQuickDesc.BackColor = System.Drawing.Color.Transparent;
            this.labelQuickDesc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.labelQuickDesc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelQuickDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(120)))), ((int)(((byte)(132)))));
            this.labelQuickDesc.Location = new System.Drawing.Point(22, 58);
            this.labelQuickDesc.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelQuickDesc.Name = "labelQuickDesc";
            this.labelQuickDesc.Size = new System.Drawing.Size(255, 55);
            this.labelQuickDesc.TabIndex = 1;
            this.labelQuickDesc.Text = "labelQuickDesc";
            this.labelQuickDesc.Click += new System.EventHandler(this.cardQuick_Click);
            this.labelQuickDesc.MouseEnter += new System.EventHandler(this.CardHover_MouseEnter);
            this.labelQuickDesc.MouseLeave += new System.EventHandler(this.CardHover_MouseLeave);
            // 
            // cardFull
            // 
            this.cardFull.BackColor = System.Drawing.Color.White;
            this.cardFull.Controls.Add(this.labelFullTitle);
            this.cardFull.Controls.Add(this.labelFullDesc);
            this.cardFull.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardFull.Location = new System.Drawing.Point(318, 0);
            this.cardFull.Margin = new System.Windows.Forms.Padding(0, 0, 18, 0);
            this.cardFull.Name = "cardFull";
            this.cardFull.Size = new System.Drawing.Size(300, 125);
            this.cardFull.TabIndex = 1;
            this.cardFull.Click += new System.EventHandler(this.cardFull_Click);
            this.cardFull.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            this.cardFull.MouseEnter += new System.EventHandler(this.CardHover_MouseEnter);
            this.cardFull.MouseLeave += new System.EventHandler(this.CardHover_MouseLeave);
            // 
            // labelFullTitle
            // 
            this.labelFullTitle.AutoSize = true;
            this.labelFullTitle.BackColor = System.Drawing.Color.Transparent;
            this.labelFullTitle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.labelFullTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.labelFullTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelFullTitle.Location = new System.Drawing.Point(22, 20);
            this.labelFullTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelFullTitle.Name = "labelFullTitle";
            this.labelFullTitle.Size = new System.Drawing.Size(145, 30);
            this.labelFullTitle.TabIndex = 0;
            this.labelFullTitle.Text = "labelFullTitle";
            this.labelFullTitle.Click += new System.EventHandler(this.cardFull_Click);
            this.labelFullTitle.MouseEnter += new System.EventHandler(this.CardHover_MouseEnter);
            this.labelFullTitle.MouseLeave += new System.EventHandler(this.CardHover_MouseLeave);
            // 
            // labelFullDesc
            // 
            this.labelFullDesc.BackColor = System.Drawing.Color.Transparent;
            this.labelFullDesc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.labelFullDesc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelFullDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(120)))), ((int)(((byte)(132)))));
            this.labelFullDesc.Location = new System.Drawing.Point(22, 58);
            this.labelFullDesc.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelFullDesc.Name = "labelFullDesc";
            this.labelFullDesc.Size = new System.Drawing.Size(255, 55);
            this.labelFullDesc.TabIndex = 1;
            this.labelFullDesc.Text = "labelFullDesc";
            this.labelFullDesc.Click += new System.EventHandler(this.cardFull_Click);
            this.labelFullDesc.MouseEnter += new System.EventHandler(this.CardHover_MouseEnter);
            this.labelFullDesc.MouseLeave += new System.EventHandler(this.CardHover_MouseLeave);
            // 
            // cardSelective
            // 
            this.cardSelective.BackColor = System.Drawing.Color.White;
            this.cardSelective.Controls.Add(this.labelSelectiveTitle);
            this.cardSelective.Controls.Add(this.labelSelectiveDesc);
            this.cardSelective.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardSelective.Location = new System.Drawing.Point(636, 0);
            this.cardSelective.Margin = new System.Windows.Forms.Padding(0);
            this.cardSelective.Name = "cardSelective";
            this.cardSelective.Size = new System.Drawing.Size(315, 125);
            this.cardSelective.TabIndex = 2;
            this.cardSelective.Click += new System.EventHandler(this.cardSelective_Click);
            this.cardSelective.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            this.cardSelective.MouseEnter += new System.EventHandler(this.CardHover_MouseEnter);
            this.cardSelective.MouseLeave += new System.EventHandler(this.CardHover_MouseLeave);
            // 
            // labelSelectiveTitle
            // 
            this.labelSelectiveTitle.AutoSize = true;
            this.labelSelectiveTitle.BackColor = System.Drawing.Color.Transparent;
            this.labelSelectiveTitle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.labelSelectiveTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.labelSelectiveTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelSelectiveTitle.Location = new System.Drawing.Point(22, 20);
            this.labelSelectiveTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelSelectiveTitle.Name = "labelSelectiveTitle";
            this.labelSelectiveTitle.Size = new System.Drawing.Size(201, 30);
            this.labelSelectiveTitle.TabIndex = 0;
            this.labelSelectiveTitle.Text = "labelSelectiveTitle";
            this.labelSelectiveTitle.Click += new System.EventHandler(this.cardSelective_Click);
            this.labelSelectiveTitle.MouseEnter += new System.EventHandler(this.CardHover_MouseEnter);
            this.labelSelectiveTitle.MouseLeave += new System.EventHandler(this.CardHover_MouseLeave);
            // 
            // labelSelectiveDesc
            // 
            this.labelSelectiveDesc.BackColor = System.Drawing.Color.Transparent;
            this.labelSelectiveDesc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.labelSelectiveDesc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelSelectiveDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(120)))), ((int)(((byte)(132)))));
            this.labelSelectiveDesc.Location = new System.Drawing.Point(22, 58);
            this.labelSelectiveDesc.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelSelectiveDesc.Name = "labelSelectiveDesc";
            this.labelSelectiveDesc.Size = new System.Drawing.Size(255, 55);
            this.labelSelectiveDesc.TabIndex = 1;
            this.labelSelectiveDesc.Text = "labelSelectiveDesc";
            this.labelSelectiveDesc.Click += new System.EventHandler(this.cardSelective_Click);
            this.labelSelectiveDesc.MouseEnter += new System.EventHandler(this.CardHover_MouseEnter);
            this.labelSelectiveDesc.MouseLeave += new System.EventHandler(this.CardHover_MouseLeave);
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
            this.selectivePanel.Location = new System.Drawing.Point(0, 135);
            this.selectivePanel.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.selectivePanel.Name = "selectivePanel";
            this.selectivePanel.Size = new System.Drawing.Size(1139, 360);
            this.selectivePanel.TabIndex = 1;
            this.selectivePanel.Visible = false;
            this.selectivePanel.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // labelSelectiveHeader
            // 
            this.labelSelectiveHeader.AutoSize = true;
            this.labelSelectiveHeader.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.labelSelectiveHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelSelectiveHeader.Location = new System.Drawing.Point(22, 12);
            this.labelSelectiveHeader.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelSelectiveHeader.Name = "labelSelectiveHeader";
            this.labelSelectiveHeader.Size = new System.Drawing.Size(231, 30);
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
            this.buttonClearSelection.Location = new System.Drawing.Point(906, 6);
            this.buttonClearSelection.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonClearSelection.Name = "buttonClearSelection";
            this.buttonClearSelection.Size = new System.Drawing.Size(188, 38);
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
            this.stagesTable.Location = new System.Drawing.Point(22, 45);
            this.stagesTable.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.stagesTable.Name = "stagesTable";
            this.stagesTable.RowCount = 6;
            this.stagesTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.stagesTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.stagesTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.stagesTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.stagesTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.stagesTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.stagesTable.Size = new System.Drawing.Size(1094, 195);
            this.stagesTable.TabIndex = 1;
            // 
            // stageProcessesPanel
            // 
            this.stageProcessesPanel.BackColor = System.Drawing.Color.White;
            this.stageProcessesPanel.ColumnCount = 2;
            this.stageProcessesPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageProcessesPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.stageProcessesPanel.Controls.Add(this.labelStageProcesses, 0, 0);
            this.stageProcessesPanel.Controls.Add(this.toggleProcesses, 1, 0);
            this.stageProcessesPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stageProcessesPanel.Location = new System.Drawing.Point(0, 0);
            this.stageProcessesPanel.Margin = new System.Windows.Forms.Padding(0, 0, 22, 0);
            this.stageProcessesPanel.Name = "stageProcessesPanel";
            this.stageProcessesPanel.RowCount = 1;
            this.stageProcessesPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageProcessesPanel.Size = new System.Drawing.Size(525, 32);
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
            this.labelStageProcesses.Size = new System.Drawing.Size(447, 32);
            this.labelStageProcesses.TabIndex = 0;
            this.labelStageProcesses.Text = "labelStageProcesses";
            this.labelStageProcesses.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toggleProcesses
            // 
            this.toggleProcesses.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.toggleProcesses.Location = new System.Drawing.Point(465, 2);
            this.toggleProcesses.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.toggleProcesses.MinimumSize = new System.Drawing.Size(56, 28);
            this.toggleProcesses.Name = "toggleProcesses";
            this.toggleProcesses.OffBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.toggleProcesses.OffToggleColor = System.Drawing.Color.White;
            this.toggleProcesses.OnBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(108)))), ((int)(((byte)(223)))));
            this.toggleProcesses.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.toggleProcesses.Size = new System.Drawing.Size(60, 28);
            this.toggleProcesses.TabIndex = 1;
            this.toggleProcesses.UseVisualStyleBackColor = true;
            // 
            // stageRegistryPanel
            // 
            this.stageRegistryPanel.BackColor = System.Drawing.Color.White;
            this.stageRegistryPanel.ColumnCount = 2;
            this.stageRegistryPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageRegistryPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.stageRegistryPanel.Controls.Add(this.labelStageRegistry, 0, 0);
            this.stageRegistryPanel.Controls.Add(this.toggleRegistry, 1, 0);
            this.stageRegistryPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stageRegistryPanel.Location = new System.Drawing.Point(547, 0);
            this.stageRegistryPanel.Margin = new System.Windows.Forms.Padding(0, 0, 22, 0);
            this.stageRegistryPanel.Name = "stageRegistryPanel";
            this.stageRegistryPanel.RowCount = 1;
            this.stageRegistryPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageRegistryPanel.Size = new System.Drawing.Size(525, 32);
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
            this.labelStageRegistry.Size = new System.Drawing.Size(447, 32);
            this.labelStageRegistry.TabIndex = 0;
            this.labelStageRegistry.Text = "labelStageRegistry";
            this.labelStageRegistry.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toggleRegistry
            // 
            this.toggleRegistry.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.toggleRegistry.Location = new System.Drawing.Point(465, 2);
            this.toggleRegistry.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.toggleRegistry.MinimumSize = new System.Drawing.Size(56, 28);
            this.toggleRegistry.Name = "toggleRegistry";
            this.toggleRegistry.OffBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.toggleRegistry.OffToggleColor = System.Drawing.Color.White;
            this.toggleRegistry.OnBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(108)))), ((int)(((byte)(223)))));
            this.toggleRegistry.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.toggleRegistry.Size = new System.Drawing.Size(60, 28);
            this.toggleRegistry.TabIndex = 1;
            this.toggleRegistry.UseVisualStyleBackColor = true;
            // 
            // stageServicesPanel
            // 
            this.stageServicesPanel.BackColor = System.Drawing.Color.White;
            this.stageServicesPanel.ColumnCount = 2;
            this.stageServicesPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageServicesPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.stageServicesPanel.Controls.Add(this.labelStageServices, 0, 0);
            this.stageServicesPanel.Controls.Add(this.toggleServices, 1, 0);
            this.stageServicesPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stageServicesPanel.Location = new System.Drawing.Point(0, 32);
            this.stageServicesPanel.Margin = new System.Windows.Forms.Padding(0, 0, 22, 0);
            this.stageServicesPanel.Name = "stageServicesPanel";
            this.stageServicesPanel.RowCount = 1;
            this.stageServicesPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageServicesPanel.Size = new System.Drawing.Size(525, 32);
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
            this.labelStageServices.Size = new System.Drawing.Size(447, 32);
            this.labelStageServices.TabIndex = 0;
            this.labelStageServices.Text = "labelStageServices";
            this.labelStageServices.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toggleServices
            // 
            this.toggleServices.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.toggleServices.Location = new System.Drawing.Point(465, 2);
            this.toggleServices.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.toggleServices.MinimumSize = new System.Drawing.Size(56, 28);
            this.toggleServices.Name = "toggleServices";
            this.toggleServices.OffBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.toggleServices.OffToggleColor = System.Drawing.Color.White;
            this.toggleServices.OnBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(108)))), ((int)(((byte)(223)))));
            this.toggleServices.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.toggleServices.Size = new System.Drawing.Size(60, 28);
            this.toggleServices.TabIndex = 1;
            this.toggleServices.UseVisualStyleBackColor = true;
            // 
            // stageTasksPanel
            // 
            this.stageTasksPanel.BackColor = System.Drawing.Color.White;
            this.stageTasksPanel.ColumnCount = 2;
            this.stageTasksPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageTasksPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.stageTasksPanel.Controls.Add(this.labelStageTasks, 0, 0);
            this.stageTasksPanel.Controls.Add(this.toggleTasks, 1, 0);
            this.stageTasksPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stageTasksPanel.Location = new System.Drawing.Point(547, 32);
            this.stageTasksPanel.Margin = new System.Windows.Forms.Padding(0, 0, 22, 0);
            this.stageTasksPanel.Name = "stageTasksPanel";
            this.stageTasksPanel.RowCount = 1;
            this.stageTasksPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageTasksPanel.Size = new System.Drawing.Size(525, 32);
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
            this.labelStageTasks.Size = new System.Drawing.Size(447, 32);
            this.labelStageTasks.TabIndex = 0;
            this.labelStageTasks.Text = "labelStageTasks";
            this.labelStageTasks.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toggleTasks
            // 
            this.toggleTasks.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.toggleTasks.Location = new System.Drawing.Point(465, 2);
            this.toggleTasks.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.toggleTasks.MinimumSize = new System.Drawing.Size(56, 28);
            this.toggleTasks.Name = "toggleTasks";
            this.toggleTasks.OffBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.toggleTasks.OffToggleColor = System.Drawing.Color.White;
            this.toggleTasks.OnBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(108)))), ((int)(((byte)(223)))));
            this.toggleTasks.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.toggleTasks.Size = new System.Drawing.Size(60, 28);
            this.toggleTasks.TabIndex = 1;
            this.toggleTasks.UseVisualStyleBackColor = true;
            // 
            // stageFirewallPanel
            // 
            this.stageFirewallPanel.BackColor = System.Drawing.Color.White;
            this.stageFirewallPanel.ColumnCount = 2;
            this.stageFirewallPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageFirewallPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.stageFirewallPanel.Controls.Add(this.labelStageFirewall, 0, 0);
            this.stageFirewallPanel.Controls.Add(this.toggleFirewall, 1, 0);
            this.stageFirewallPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stageFirewallPanel.Location = new System.Drawing.Point(0, 64);
            this.stageFirewallPanel.Margin = new System.Windows.Forms.Padding(0, 0, 22, 0);
            this.stageFirewallPanel.Name = "stageFirewallPanel";
            this.stageFirewallPanel.RowCount = 1;
            this.stageFirewallPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageFirewallPanel.Size = new System.Drawing.Size(525, 32);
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
            this.labelStageFirewall.Size = new System.Drawing.Size(447, 32);
            this.labelStageFirewall.TabIndex = 0;
            this.labelStageFirewall.Text = "labelStageFirewall";
            this.labelStageFirewall.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toggleFirewall
            // 
            this.toggleFirewall.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.toggleFirewall.Location = new System.Drawing.Point(465, 2);
            this.toggleFirewall.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.toggleFirewall.MinimumSize = new System.Drawing.Size(56, 28);
            this.toggleFirewall.Name = "toggleFirewall";
            this.toggleFirewall.OffBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.toggleFirewall.OffToggleColor = System.Drawing.Color.White;
            this.toggleFirewall.OnBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(108)))), ((int)(((byte)(223)))));
            this.toggleFirewall.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.toggleFirewall.Size = new System.Drawing.Size(60, 28);
            this.toggleFirewall.TabIndex = 1;
            this.toggleFirewall.UseVisualStyleBackColor = true;
            // 
            // stageHostsPanel
            // 
            this.stageHostsPanel.BackColor = System.Drawing.Color.White;
            this.stageHostsPanel.ColumnCount = 2;
            this.stageHostsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageHostsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.stageHostsPanel.Controls.Add(this.labelStageHosts, 0, 0);
            this.stageHostsPanel.Controls.Add(this.toggleHosts, 1, 0);
            this.stageHostsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stageHostsPanel.Location = new System.Drawing.Point(547, 64);
            this.stageHostsPanel.Margin = new System.Windows.Forms.Padding(0, 0, 22, 0);
            this.stageHostsPanel.Name = "stageHostsPanel";
            this.stageHostsPanel.RowCount = 1;
            this.stageHostsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageHostsPanel.Size = new System.Drawing.Size(525, 32);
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
            this.labelStageHosts.Size = new System.Drawing.Size(447, 32);
            this.labelStageHosts.TabIndex = 0;
            this.labelStageHosts.Text = "labelStageHosts";
            this.labelStageHosts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toggleHosts
            // 
            this.toggleHosts.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.toggleHosts.Location = new System.Drawing.Point(465, 2);
            this.toggleHosts.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.toggleHosts.MinimumSize = new System.Drawing.Size(56, 28);
            this.toggleHosts.Name = "toggleHosts";
            this.toggleHosts.OffBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.toggleHosts.OffToggleColor = System.Drawing.Color.White;
            this.toggleHosts.OnBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(108)))), ((int)(((byte)(223)))));
            this.toggleHosts.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.toggleHosts.Size = new System.Drawing.Size(60, 28);
            this.toggleHosts.TabIndex = 1;
            this.toggleHosts.UseVisualStyleBackColor = true;
            // 
            // stageUserProfilesPanel
            // 
            this.stageUserProfilesPanel.BackColor = System.Drawing.Color.White;
            this.stageUserProfilesPanel.ColumnCount = 2;
            this.stageUserProfilesPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageUserProfilesPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.stageUserProfilesPanel.Controls.Add(this.labelStageUserProfiles, 0, 0);
            this.stageUserProfilesPanel.Controls.Add(this.toggleUserProfiles, 1, 0);
            this.stageUserProfilesPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stageUserProfilesPanel.Location = new System.Drawing.Point(0, 96);
            this.stageUserProfilesPanel.Margin = new System.Windows.Forms.Padding(0, 0, 22, 0);
            this.stageUserProfilesPanel.Name = "stageUserProfilesPanel";
            this.stageUserProfilesPanel.RowCount = 1;
            this.stageUserProfilesPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageUserProfilesPanel.Size = new System.Drawing.Size(525, 32);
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
            this.labelStageUserProfiles.Size = new System.Drawing.Size(447, 32);
            this.labelStageUserProfiles.TabIndex = 0;
            this.labelStageUserProfiles.Text = "labelStageUserProfiles";
            this.labelStageUserProfiles.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toggleUserProfiles
            // 
            this.toggleUserProfiles.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.toggleUserProfiles.Location = new System.Drawing.Point(465, 2);
            this.toggleUserProfiles.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.toggleUserProfiles.MinimumSize = new System.Drawing.Size(56, 28);
            this.toggleUserProfiles.Name = "toggleUserProfiles";
            this.toggleUserProfiles.OffBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.toggleUserProfiles.OffToggleColor = System.Drawing.Color.White;
            this.toggleUserProfiles.OnBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(108)))), ((int)(((byte)(223)))));
            this.toggleUserProfiles.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.toggleUserProfiles.Size = new System.Drawing.Size(60, 28);
            this.toggleUserProfiles.TabIndex = 1;
            this.toggleUserProfiles.UseVisualStyleBackColor = true;
            // 
            // stageWmiPanel
            // 
            this.stageWmiPanel.BackColor = System.Drawing.Color.White;
            this.stageWmiPanel.ColumnCount = 2;
            this.stageWmiPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageWmiPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.stageWmiPanel.Controls.Add(this.labelStageWmi, 0, 0);
            this.stageWmiPanel.Controls.Add(this.toggleWmi, 1, 0);
            this.stageWmiPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stageWmiPanel.Location = new System.Drawing.Point(547, 96);
            this.stageWmiPanel.Margin = new System.Windows.Forms.Padding(0, 0, 22, 0);
            this.stageWmiPanel.Name = "stageWmiPanel";
            this.stageWmiPanel.RowCount = 1;
            this.stageWmiPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageWmiPanel.Size = new System.Drawing.Size(525, 32);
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
            this.labelStageWmi.Size = new System.Drawing.Size(447, 32);
            this.labelStageWmi.TabIndex = 0;
            this.labelStageWmi.Text = "labelStageWmi";
            this.labelStageWmi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toggleWmi
            // 
            this.toggleWmi.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.toggleWmi.Location = new System.Drawing.Point(465, 2);
            this.toggleWmi.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.toggleWmi.MinimumSize = new System.Drawing.Size(56, 28);
            this.toggleWmi.Name = "toggleWmi";
            this.toggleWmi.OffBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.toggleWmi.OffToggleColor = System.Drawing.Color.White;
            this.toggleWmi.OnBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(108)))), ((int)(((byte)(223)))));
            this.toggleWmi.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.toggleWmi.Size = new System.Drawing.Size(60, 28);
            this.toggleWmi.TabIndex = 1;
            this.toggleWmi.UseVisualStyleBackColor = true;
            // 
            // stageRootkitsPanel
            // 
            this.stageRootkitsPanel.BackColor = System.Drawing.Color.White;
            this.stageRootkitsPanel.ColumnCount = 2;
            this.stageRootkitsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageRootkitsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.stageRootkitsPanel.Controls.Add(this.labelStageRootkits, 0, 0);
            this.stageRootkitsPanel.Controls.Add(this.toggleRootkits, 1, 0);
            this.stageRootkitsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stageRootkitsPanel.Location = new System.Drawing.Point(0, 128);
            this.stageRootkitsPanel.Margin = new System.Windows.Forms.Padding(0, 0, 22, 0);
            this.stageRootkitsPanel.Name = "stageRootkitsPanel";
            this.stageRootkitsPanel.RowCount = 1;
            this.stageRootkitsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageRootkitsPanel.Size = new System.Drawing.Size(525, 32);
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
            this.labelStageRootkits.Size = new System.Drawing.Size(447, 32);
            this.labelStageRootkits.TabIndex = 0;
            this.labelStageRootkits.Text = "labelStageRootkits";
            this.labelStageRootkits.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toggleRootkits
            // 
            this.toggleRootkits.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.toggleRootkits.Location = new System.Drawing.Point(465, 2);
            this.toggleRootkits.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.toggleRootkits.MinimumSize = new System.Drawing.Size(56, 28);
            this.toggleRootkits.Name = "toggleRootkits";
            this.toggleRootkits.OffBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.toggleRootkits.OffToggleColor = System.Drawing.Color.White;
            this.toggleRootkits.OnBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(108)))), ((int)(((byte)(223)))));
            this.toggleRootkits.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.toggleRootkits.Size = new System.Drawing.Size(60, 28);
            this.toggleRootkits.TabIndex = 1;
            this.toggleRootkits.UseVisualStyleBackColor = true;
            // 
            // stageSignaturesPanel
            // 
            this.stageSignaturesPanel.BackColor = System.Drawing.Color.White;
            this.stageSignaturesPanel.ColumnCount = 2;
            this.stageSignaturesPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageSignaturesPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.stageSignaturesPanel.Controls.Add(this.labelStageSignatures, 0, 0);
            this.stageSignaturesPanel.Controls.Add(this.toggleSignatures, 1, 0);
            this.stageSignaturesPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stageSignaturesPanel.Location = new System.Drawing.Point(547, 128);
            this.stageSignaturesPanel.Margin = new System.Windows.Forms.Padding(0, 0, 22, 0);
            this.stageSignaturesPanel.Name = "stageSignaturesPanel";
            this.stageSignaturesPanel.RowCount = 1;
            this.stageSignaturesPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageSignaturesPanel.Size = new System.Drawing.Size(525, 32);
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
            this.labelStageSignatures.Size = new System.Drawing.Size(447, 32);
            this.labelStageSignatures.TabIndex = 0;
            this.labelStageSignatures.Text = "labelStageSignatures";
            this.labelStageSignatures.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toggleSignatures
            // 
            this.toggleSignatures.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.toggleSignatures.Location = new System.Drawing.Point(465, 2);
            this.toggleSignatures.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.toggleSignatures.MinimumSize = new System.Drawing.Size(56, 28);
            this.toggleSignatures.Name = "toggleSignatures";
            this.toggleSignatures.OffBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.toggleSignatures.OffToggleColor = System.Drawing.Color.White;
            this.toggleSignatures.OnBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(108)))), ((int)(((byte)(223)))));
            this.toggleSignatures.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.toggleSignatures.Size = new System.Drawing.Size(60, 28);
            this.toggleSignatures.TabIndex = 1;
            this.toggleSignatures.UseVisualStyleBackColor = true;
            // 
            // stageFileSystemPanel
            // 
            this.stageFileSystemPanel.BackColor = System.Drawing.Color.White;
            this.stageFileSystemPanel.ColumnCount = 2;
            this.stageFileSystemPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageFileSystemPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.stageFileSystemPanel.Controls.Add(this.labelStageFileSystem, 0, 0);
            this.stageFileSystemPanel.Controls.Add(this.toggleFileSystem, 1, 0);
            this.stageFileSystemPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stageFileSystemPanel.Location = new System.Drawing.Point(0, 160);
            this.stageFileSystemPanel.Margin = new System.Windows.Forms.Padding(0, 0, 22, 0);
            this.stageFileSystemPanel.Name = "stageFileSystemPanel";
            this.stageFileSystemPanel.RowCount = 1;
            this.stageFileSystemPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageFileSystemPanel.Size = new System.Drawing.Size(525, 35);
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
            this.labelStageFileSystem.Size = new System.Drawing.Size(447, 35);
            this.labelStageFileSystem.TabIndex = 0;
            this.labelStageFileSystem.Text = "labelStageFileSystem";
            this.labelStageFileSystem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toggleFileSystem
            // 
            this.toggleFileSystem.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.toggleFileSystem.Location = new System.Drawing.Point(465, 3);
            this.toggleFileSystem.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.toggleFileSystem.MinimumSize = new System.Drawing.Size(56, 28);
            this.toggleFileSystem.Name = "toggleFileSystem";
            this.toggleFileSystem.OffBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.toggleFileSystem.OffToggleColor = System.Drawing.Color.White;
            this.toggleFileSystem.OnBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(108)))), ((int)(((byte)(223)))));
            this.toggleFileSystem.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.toggleFileSystem.Size = new System.Drawing.Size(60, 28);
            this.toggleFileSystem.TabIndex = 1;
            this.toggleFileSystem.UseVisualStyleBackColor = true;
            // 
            // stageShellStartupPanel
            // 
            this.stageShellStartupPanel.BackColor = System.Drawing.Color.White;
            this.stageShellStartupPanel.ColumnCount = 2;
            this.stageShellStartupPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageShellStartupPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.stageShellStartupPanel.Controls.Add(this.labelStageShellStartup, 0, 0);
            this.stageShellStartupPanel.Controls.Add(this.toggleShellStartup, 1, 0);
            this.stageShellStartupPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stageShellStartupPanel.Location = new System.Drawing.Point(547, 160);
            this.stageShellStartupPanel.Margin = new System.Windows.Forms.Padding(0, 0, 22, 0);
            this.stageShellStartupPanel.Name = "stageShellStartupPanel";
            this.stageShellStartupPanel.RowCount = 1;
            this.stageShellStartupPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stageShellStartupPanel.Size = new System.Drawing.Size(525, 35);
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
            this.labelStageShellStartup.Size = new System.Drawing.Size(447, 35);
            this.labelStageShellStartup.TabIndex = 0;
            this.labelStageShellStartup.Text = "labelStageShellStartup";
            this.labelStageShellStartup.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toggleShellStartup
            // 
            this.toggleShellStartup.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.toggleShellStartup.Location = new System.Drawing.Point(465, 3);
            this.toggleShellStartup.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.toggleShellStartup.MinimumSize = new System.Drawing.Size(56, 28);
            this.toggleShellStartup.Name = "toggleShellStartup";
            this.toggleShellStartup.OffBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(32)))), ((int)(((byte)(44)))));
            this.toggleShellStartup.OffToggleColor = System.Drawing.Color.White;
            this.toggleShellStartup.OnBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(108)))), ((int)(((byte)(223)))));
            this.toggleShellStartup.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.toggleShellStartup.Size = new System.Drawing.Size(60, 28);
            this.toggleShellStartup.TabIndex = 1;
            this.toggleShellStartup.UseVisualStyleBackColor = true;
            // 
            // labelDepth
            // 
            this.labelDepth.AutoSize = true;
            this.labelDepth.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelDepth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelDepth.Location = new System.Drawing.Point(22, 250);
            this.labelDepth.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelDepth.Name = "labelDepth";
            this.labelDepth.Size = new System.Drawing.Size(93, 23);
            this.labelDepth.TabIndex = 3;
            this.labelDepth.Text = "labelDepth";
            // 
            // numericDepth
            // 
            this.numericDepth.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numericDepth.Location = new System.Drawing.Point(125, 246);
            this.numericDepth.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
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
            this.numericDepth.Size = new System.Drawing.Size(75, 30);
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
            this.checkScanOnly.Location = new System.Drawing.Point(238, 250);
            this.checkScanOnly.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.checkScanOnly.Name = "checkScanOnly";
            this.checkScanOnly.Size = new System.Drawing.Size(146, 27);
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
            this.checkRemoveEmptyTasks.Location = new System.Drawing.Point(425, 250);
            this.checkRemoveEmptyTasks.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.checkRemoveEmptyTasks.Name = "checkRemoveEmptyTasks";
            this.checkRemoveEmptyTasks.Size = new System.Drawing.Size(222, 27);
            this.checkRemoveEmptyTasks.TabIndex = 6;
            this.checkRemoveEmptyTasks.Text = "checkRemoveEmptyTasks";
            this.checkRemoveEmptyTasks.UseVisualStyleBackColor = true;
            // 
            // checkScanAllDrives
            // 
            this.checkScanAllDrives.AutoSize = true;
            this.checkScanAllDrives.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.checkScanAllDrives.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.checkScanAllDrives.Location = new System.Drawing.Point(675, 250);
            this.checkScanAllDrives.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.checkScanAllDrives.Name = "checkScanAllDrives";
            this.checkScanAllDrives.Size = new System.Drawing.Size(176, 27);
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
            this.checkVerboseLog.Location = new System.Drawing.Point(890, 250);
            this.checkVerboseLog.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.checkVerboseLog.Name = "checkVerboseLog";
            this.checkVerboseLog.Size = new System.Drawing.Size(164, 27);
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
            this.selectiveBottom.Location = new System.Drawing.Point(22, 295);
            this.selectiveBottom.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.selectiveBottom.Name = "selectiveBottom";
            this.selectiveBottom.Size = new System.Drawing.Size(1094, 55);
            this.selectiveBottom.TabIndex = 2;
            // 
            // checkFolder
            // 
            this.checkFolder.AutoSize = true;
            this.checkFolder.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.checkFolder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.checkFolder.Location = new System.Drawing.Point(0, 15);
            this.checkFolder.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.checkFolder.Name = "checkFolder";
            this.checkFolder.Size = new System.Drawing.Size(122, 27);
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
            this.textFolder.Location = new System.Drawing.Point(250, 11);
            this.textFolder.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textFolder.Name = "textFolder";
            this.textFolder.ReadOnly = true;
            this.textFolder.Size = new System.Drawing.Size(468, 30);
            this.textFolder.TabIndex = 1;
            // 
            // buttonBrowse
            // 
            this.buttonBrowse.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonBrowse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(228)))), ((int)(((byte)(234)))));
            this.buttonBrowse.CornerRadius = 6;
            this.buttonBrowse.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(228)))), ((int)(((byte)(234)))));
            this.buttonBrowse.FlatAppearance.BorderSize = 0;
            this.buttonBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonBrowse.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.buttonBrowse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.buttonBrowse.Location = new System.Drawing.Point(731, 8);
            this.buttonBrowse.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonBrowse.Name = "buttonBrowse";
            this.buttonBrowse.Size = new System.Drawing.Size(138, 40);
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
            this.buttonStartSelective.Location = new System.Drawing.Point(881, 2);
            this.buttonStartSelective.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonStartSelective.Name = "buttonStartSelective";
            this.buttonStartSelective.Size = new System.Drawing.Size(212, 50);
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
            this.labelHint.Location = new System.Drawing.Point(0, 518);
            this.labelHint.Margin = new System.Windows.Forms.Padding(0, 18, 0, 0);
            this.labelHint.Name = "labelHint";
            this.labelHint.Size = new System.Drawing.Size(78, 23);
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
            this.statusPanel.Location = new System.Drawing.Point(0, 564);
            this.statusPanel.Margin = new System.Windows.Forms.Padding(0, 10, 0, 10);
            this.statusPanel.Name = "statusPanel";
            this.statusPanel.Size = new System.Drawing.Size(1161, 110);
            this.statusPanel.TabIndex = 2;
            this.statusPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // labelStage
            // 
            this.labelStage.AutoSize = true;
            this.labelStage.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelStage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelStage.Location = new System.Drawing.Point(22, 18);
            this.labelStage.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelStage.Name = "labelStage";
            this.labelStage.Size = new System.Drawing.Size(95, 23);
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
            this.labelDetail.Location = new System.Drawing.Point(22, 50);
            this.labelDetail.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelDetail.Name = "labelDetail";
            this.labelDetail.Size = new System.Drawing.Size(847, 25);
            this.labelDetail.TabIndex = 1;
            // 
            // progressScan
            // 
            this.progressScan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.progressScan.Location = new System.Drawing.Point(22, 85);
            this.progressScan.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.progressScan.Name = "progressScan";
            this.progressScan.Size = new System.Drawing.Size(1105, 12);
            this.progressScan.TabIndex = 2;
            // 
            // buttonStop
            // 
            this.buttonStop.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonStop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.buttonStop.CornerRadius = 6;
            this.buttonStop.Enabled = false;
            this.buttonStop.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.buttonStop.FlatAppearance.BorderSize = 0;
            this.buttonStop.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(196)))), ((int)(((byte)(196)))));
            this.buttonStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonStop.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.buttonStop.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.buttonStop.Location = new System.Drawing.Point(965, 22);
            this.buttonStop.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonStop.Name = "buttonStop";
            this.buttonStop.Size = new System.Drawing.Size(162, 50);
            this.buttonStop.TabIndex = 3;
            this.buttonStop.Text = "buttonStop";
            this.buttonStop.UseVisualStyleBackColor = false;
            this.buttonStop.Visible = false;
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
            this.countersTable.Location = new System.Drawing.Point(0, 684);
            this.countersTable.Margin = new System.Windows.Forms.Padding(0);
            this.countersTable.Name = "countersTable";
            this.countersTable.RowCount = 1;
            this.countersTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.countersTable.Size = new System.Drawing.Size(1161, 108);
            this.countersTable.TabIndex = 3;
            // 
            // panelFound
            // 
            this.panelFound.BackColor = System.Drawing.Color.White;
            this.panelFound.Controls.Add(this.labelFoundValue);
            this.panelFound.Controls.Add(this.labelFoundCaption);
            this.panelFound.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFound.Location = new System.Drawing.Point(0, 0);
            this.panelFound.Margin = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.panelFound.Name = "panelFound";
            this.panelFound.Size = new System.Drawing.Size(275, 108);
            this.panelFound.TabIndex = 0;
            this.panelFound.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // labelFoundValue
            // 
            this.labelFoundValue.AutoSize = true;
            this.labelFoundValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.labelFoundValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelFoundValue.Location = new System.Drawing.Point(22, 15);
            this.labelFoundValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelFoundValue.Name = "labelFoundValue";
            this.labelFoundValue.Size = new System.Drawing.Size(40, 46);
            this.labelFoundValue.TabIndex = 0;
            this.labelFoundValue.Text = "0";
            // 
            // labelFoundCaption
            // 
            this.labelFoundCaption.AutoSize = true;
            this.labelFoundCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelFoundCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(120)))), ((int)(((byte)(132)))));
            this.labelFoundCaption.Location = new System.Drawing.Point(22, 65);
            this.labelFoundCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelFoundCaption.Name = "labelFoundCaption";
            this.labelFoundCaption.Size = new System.Drawing.Size(135, 20);
            this.labelFoundCaption.TabIndex = 1;
            this.labelFoundCaption.Text = "labelFoundCaption";
            // 
            // panelNeutralized
            // 
            this.panelNeutralized.BackColor = System.Drawing.Color.White;
            this.panelNeutralized.Controls.Add(this.labelNeutralizedValue);
            this.panelNeutralized.Controls.Add(this.labelNeutralizedCaption);
            this.panelNeutralized.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelNeutralized.Location = new System.Drawing.Point(290, 0);
            this.panelNeutralized.Margin = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.panelNeutralized.Name = "panelNeutralized";
            this.panelNeutralized.Size = new System.Drawing.Size(275, 108);
            this.panelNeutralized.TabIndex = 1;
            this.panelNeutralized.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // labelNeutralizedValue
            // 
            this.labelNeutralizedValue.AutoSize = true;
            this.labelNeutralizedValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.labelNeutralizedValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelNeutralizedValue.Location = new System.Drawing.Point(22, 15);
            this.labelNeutralizedValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelNeutralizedValue.Name = "labelNeutralizedValue";
            this.labelNeutralizedValue.Size = new System.Drawing.Size(40, 46);
            this.labelNeutralizedValue.TabIndex = 0;
            this.labelNeutralizedValue.Text = "0";
            // 
            // labelNeutralizedCaption
            // 
            this.labelNeutralizedCaption.AutoSize = true;
            this.labelNeutralizedCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelNeutralizedCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(120)))), ((int)(((byte)(132)))));
            this.labelNeutralizedCaption.Location = new System.Drawing.Point(22, 65);
            this.labelNeutralizedCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelNeutralizedCaption.Name = "labelNeutralizedCaption";
            this.labelNeutralizedCaption.Size = new System.Drawing.Size(171, 20);
            this.labelNeutralizedCaption.TabIndex = 1;
            this.labelNeutralizedCaption.Text = "labelNeutralizedCaption";
            // 
            // panelSuspicious
            // 
            this.panelSuspicious.BackColor = System.Drawing.Color.White;
            this.panelSuspicious.Controls.Add(this.labelSuspiciousValue);
            this.panelSuspicious.Controls.Add(this.labelSuspiciousCaption);
            this.panelSuspicious.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSuspicious.Location = new System.Drawing.Point(580, 0);
            this.panelSuspicious.Margin = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.panelSuspicious.Name = "panelSuspicious";
            this.panelSuspicious.Size = new System.Drawing.Size(275, 108);
            this.panelSuspicious.TabIndex = 2;
            this.panelSuspicious.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // labelSuspiciousValue
            // 
            this.labelSuspiciousValue.AutoSize = true;
            this.labelSuspiciousValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.labelSuspiciousValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelSuspiciousValue.Location = new System.Drawing.Point(22, 15);
            this.labelSuspiciousValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelSuspiciousValue.Name = "labelSuspiciousValue";
            this.labelSuspiciousValue.Size = new System.Drawing.Size(40, 46);
            this.labelSuspiciousValue.TabIndex = 0;
            this.labelSuspiciousValue.Text = "0";
            // 
            // labelSuspiciousCaption
            // 
            this.labelSuspiciousCaption.AutoSize = true;
            this.labelSuspiciousCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelSuspiciousCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(120)))), ((int)(((byte)(132)))));
            this.labelSuspiciousCaption.Location = new System.Drawing.Point(22, 65);
            this.labelSuspiciousCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelSuspiciousCaption.Name = "labelSuspiciousCaption";
            this.labelSuspiciousCaption.Size = new System.Drawing.Size(163, 20);
            this.labelSuspiciousCaption.TabIndex = 1;
            this.labelSuspiciousCaption.Text = "labelSuspiciousCaption";
            // 
            // panelSkipped
            // 
            this.panelSkipped.BackColor = System.Drawing.Color.White;
            this.panelSkipped.Controls.Add(this.labelSkippedValue);
            this.panelSkipped.Controls.Add(this.labelSkippedCaption);
            this.panelSkipped.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSkipped.Location = new System.Drawing.Point(870, 0);
            this.panelSkipped.Margin = new System.Windows.Forms.Padding(0);
            this.panelSkipped.Name = "panelSkipped";
            this.panelSkipped.Size = new System.Drawing.Size(291, 108);
            this.panelSkipped.TabIndex = 3;
            this.panelSkipped.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // labelSkippedValue
            // 
            this.labelSkippedValue.AutoSize = true;
            this.labelSkippedValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.labelSkippedValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelSkippedValue.Location = new System.Drawing.Point(22, 15);
            this.labelSkippedValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelSkippedValue.Name = "labelSkippedValue";
            this.labelSkippedValue.Size = new System.Drawing.Size(40, 46);
            this.labelSkippedValue.TabIndex = 0;
            this.labelSkippedValue.Text = "0";
            // 
            // labelSkippedCaption
            // 
            this.labelSkippedCaption.AutoSize = true;
            this.labelSkippedCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelSkippedCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(120)))), ((int)(((byte)(132)))));
            this.labelSkippedCaption.Location = new System.Drawing.Point(22, 65);
            this.labelSkippedCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelSkippedCaption.Name = "labelSkippedCaption";
            this.labelSkippedCaption.Size = new System.Drawing.Size(148, 20);
            this.labelSkippedCaption.TabIndex = 1;
            this.labelSkippedCaption.Text = "labelSkippedCaption";
            // 
            // ScanPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.rootLayout);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "ScanPage";
            this.Padding = new System.Windows.Forms.Padding(32, 25, 32, 25);
            this.Size = new System.Drawing.Size(1225, 842);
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
