namespace MSearch.UI
{
    partial class AboutPage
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
            this.panelCard = new System.Windows.Forms.Panel();
            this.labelAppName = new System.Windows.Forms.Label();
            this.labelVersion = new System.Windows.Forms.Label();
            this.labelDeviceIdCaption = new System.Windows.Forms.Label();
            this.linkDeviceId = new System.Windows.Forms.LinkLabel();
            this.linkOfficial = new System.Windows.Forms.LinkLabel();
            this.labelDisclaimer = new System.Windows.Forms.Label();
            this.labelOfficialLinkCaption = new System.Windows.Forms.Label();
            this.rootLayout.SuspendLayout();
            this.panelCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // rootLayout
            // 
            this.rootLayout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.rootLayout.ColumnCount = 1;
            this.rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.Controls.Add(this.labelTitle, 0, 0);
            this.rootLayout.Controls.Add(this.panelCard, 0, 1);
            this.rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rootLayout.Location = new System.Drawing.Point(26, 20);
            this.rootLayout.Margin = new System.Windows.Forms.Padding(0);
            this.rootLayout.Name = "rootLayout";
            this.rootLayout.RowCount = 3;
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 340F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.Size = new System.Drawing.Size(842, 634);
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
            this.labelTitle.Size = new System.Drawing.Size(842, 54);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "labelTitle";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelCard
            // 
            this.panelCard.BackColor = System.Drawing.Color.White;
            this.panelCard.Controls.Add(this.labelOfficialLinkCaption);
            this.panelCard.Controls.Add(this.labelAppName);
            this.panelCard.Controls.Add(this.labelVersion);
            this.panelCard.Controls.Add(this.labelDeviceIdCaption);
            this.panelCard.Controls.Add(this.linkDeviceId);
            this.panelCard.Controls.Add(this.linkOfficial);
            this.panelCard.Controls.Add(this.labelDisclaimer);
            this.panelCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCard.Location = new System.Drawing.Point(0, 54);
            this.panelCard.Margin = new System.Windows.Forms.Padding(0);
            this.panelCard.Name = "panelCard";
            this.panelCard.Size = new System.Drawing.Size(842, 340);
            this.panelCard.TabIndex = 1;
            this.panelCard.Paint += new System.Windows.Forms.PaintEventHandler(this.panelCard_Paint);
            // 
            // labelAppName
            // 
            this.labelAppName.AutoSize = true;
            this.labelAppName.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.labelAppName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelAppName.Location = new System.Drawing.Point(24, 22);
            this.labelAppName.Name = "labelAppName";
            this.labelAppName.Size = new System.Drawing.Size(119, 25);
            this.labelAppName.TabIndex = 0;
            this.labelAppName.Text = "MinerSearch";
            // 
            // labelVersion
            // 
            this.labelVersion.AutoSize = true;
            this.labelVersion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelVersion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(120)))), ((int)(((byte)(132)))));
            this.labelVersion.Location = new System.Drawing.Point(25, 47);
            this.labelVersion.Name = "labelVersion";
            this.labelVersion.Size = new System.Drawing.Size(82, 19);
            this.labelVersion.TabIndex = 1;
            this.labelVersion.Text = "labelVersion";
            // 
            // labelDeviceIdCaption
            // 
            this.labelDeviceIdCaption.AutoSize = true;
            this.labelDeviceIdCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelDeviceIdCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(120)))), ((int)(((byte)(132)))));
            this.labelDeviceIdCaption.Location = new System.Drawing.Point(26, 191);
            this.labelDeviceIdCaption.Name = "labelDeviceIdCaption";
            this.labelDeviceIdCaption.Size = new System.Drawing.Size(119, 15);
            this.labelDeviceIdCaption.TabIndex = 2;
            this.labelDeviceIdCaption.Text = "labelDeviceIdCaption";
            // 
            // linkDeviceId
            // 
            this.linkDeviceId.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(108)))), ((int)(((byte)(223)))));
            this.linkDeviceId.AutoSize = true;
            this.linkDeviceId.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.linkDeviceId.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(108)))), ((int)(((byte)(223)))));
            this.linkDeviceId.Location = new System.Drawing.Point(25, 216);
            this.linkDeviceId.Name = "linkDeviceId";
            this.linkDeviceId.Size = new System.Drawing.Size(289, 19);
            this.linkDeviceId.TabIndex = 3;
            this.linkDeviceId.TabStop = true;
            this.linkDeviceId.Text = "00000000-0000-0000-0000-000000000000";
            this.linkDeviceId.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkDeviceId_LinkClicked);
            // 
            // linkOfficial
            // 
            this.linkOfficial.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(108)))), ((int)(((byte)(223)))));
            this.linkOfficial.AutoSize = true;
            this.linkOfficial.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.linkOfficial.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(108)))), ((int)(((byte)(223)))));
            this.linkOfficial.Location = new System.Drawing.Point(25, 122);
            this.linkOfficial.Name = "linkOfficial";
            this.linkOfficial.Size = new System.Drawing.Size(164, 19);
            this.linkOfficial.TabIndex = 4;
            this.linkOfficial.TabStop = true;
            this.linkOfficial.Text = "https://blendlog.github.io";
            this.linkOfficial.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkOfficial_LinkClicked);
            // 
            // labelDisclaimer
            // 
            this.labelDisclaimer.AutoSize = true;
            this.labelDisclaimer.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelDisclaimer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(120)))), ((int)(((byte)(132)))));
            this.labelDisclaimer.Location = new System.Drawing.Point(26, 296);
            this.labelDisclaimer.MaximumSize = new System.Drawing.Size(760, 0);
            this.labelDisclaimer.Name = "labelDisclaimer";
            this.labelDisclaimer.Size = new System.Drawing.Size(87, 15);
            this.labelDisclaimer.TabIndex = 6;
            this.labelDisclaimer.Text = "labelDisclaimer";
            // 
            // labelOfficialLinkCaption
            // 
            this.labelOfficialLinkCaption.AutoSize = true;
            this.labelOfficialLinkCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelOfficialLinkCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(36)))), ((int)(((byte)(45)))));
            this.labelOfficialLinkCaption.Location = new System.Drawing.Point(24, 97);
            this.labelOfficialLinkCaption.Name = "labelOfficialLinkCaption";
            this.labelOfficialLinkCaption.Size = new System.Drawing.Size(169, 19);
            this.labelOfficialLinkCaption.TabIndex = 7;
            this.labelOfficialLinkCaption.Text = "labelOfficialLinkCaption";
            // 
            // AboutPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.rootLayout);
            this.Name = "AboutPage";
            this.Padding = new System.Windows.Forms.Padding(26, 20, 26, 20);
            this.Size = new System.Drawing.Size(894, 674);
            this.rootLayout.ResumeLayout(false);
            this.panelCard.ResumeLayout(false);
            this.panelCard.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel rootLayout;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Panel panelCard;
        private System.Windows.Forms.Label labelAppName;
        private System.Windows.Forms.Label labelVersion;
        private System.Windows.Forms.Label labelDeviceIdCaption;
        private System.Windows.Forms.LinkLabel linkDeviceId;
        private System.Windows.Forms.LinkLabel linkOfficial;
        private System.Windows.Forms.Label labelDisclaimer;
        private System.Windows.Forms.Label labelOfficialLinkCaption;
    }
}
