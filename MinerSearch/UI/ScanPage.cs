using MSearch.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MSearch.UI
{
    /// <summary>
    /// Scan launch page: three modes and the stage panel.
    /// </summary>
    public partial class ScanPage : UserControl
    {
        public event Action<ScanRequest> ScanRequested;
        public event EventHandler StopRequested;

        private readonly Dictionary<string, ToggleSwitch> _stageToggles = new Dictionary<string, ToggleSwitch>();
        private readonly Dictionary<string, Label> _stageLabels = new Dictionary<string, Label>();

        private bool _scanning;
        private bool _canStartSelective;
        private readonly Rectangle _depthBounds;
        private Panel _hoveredCard;

        public ScanPage()
        {
            InitializeComponent();
            _depthBounds = numericDepth.Bounds;
            foreach (Control child in numericDepth.Controls)
                if (!(child is TextBoxBase))
                    child.Paint += PaintDepthArrows;
            selectiveBottom.Paint += PaintFolderFrame;
            textFolder.GotFocus += delegate { selectiveBottom.Invalidate(); };
            textFolder.LostFocus += delegate { selectiveBottom.Invalidate(); };
            InitializeStageToggles();

            if (!IsInDesignMode)
                ApplyLanguage();
        }

        private static bool IsInDesignMode
        {
            get { return LicenseManager.UsageMode == LicenseUsageMode.Designtime; }
        }

        private void cardQuick_Click(object sender, EventArgs e)
        {
            OnModeCardClicked(ScanMode.Quick);
        }

        private void cardFull_Click(object sender, EventArgs e)
        {
            OnModeCardClicked(ScanMode.Full);
        }

        private void cardSelective_Click(object sender, EventArgs e)
        {
            OnModeCardClicked(ScanMode.Selective);
        }

        private void CardHover_MouseEnter(object sender, EventArgs e)
        {
            Control source = sender as Control;
            Panel card = source as Panel ?? (source != null ? source.Parent as Panel : null);
            if (card == null || !card.Enabled || _hoveredCard == card)
                return;

            Panel previous = _hoveredCard;
            _hoveredCard = card;
            if (previous != null)
                previous.Invalidate();
            card.Invalidate();
        }

        private void CardHover_MouseLeave(object sender, EventArgs e)
        {
            Control source = sender as Control;
            Panel card = source as Panel ?? (source != null ? source.Parent as Panel : null);
            if (card == null || _hoveredCard != card)
                return;

            if (card.ClientRectangle.Contains(card.PointToClient(Cursor.Position)))
                return;

            _hoveredCard = null;
            card.Invalidate();
        }

        private void checkFolder_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOptionDependencies();
        }

        private void checkScanAllDrives_CheckedChanged(object sender, EventArgs e)
        {
            if (checkScanAllDrives.Checked && checkFolder.Checked)
            {
                checkScanAllDrives.Checked = false;
                return;
            }

            UpdateOptionDependencies();
        }

        private void buttonBrowse_Click(object sender, EventArgs e)
        {
            if (_scanning || checkScanAllDrives.Checked)
                return;

            if (!checkFolder.Checked)
                checkFolder.Checked = true;

            BrowseFolder();
        }

        private void buttonStartSelective_Click(object sender, EventArgs e)
        {
            if (!_canStartSelective)
                return;

            StartSelectiveScan();
        }

        private void buttonClearSelection_Click(object sender, EventArgs e)
        {
            if (_scanning)
                return;

            bool selectAll = !AnyStageSelected();
            foreach (KeyValuePair<string, ToggleSwitch> pair in _stageToggles)
            {
                if (selectAll)
                {
                    if (pair.Value.Enabled)
                        pair.Value.Checked = true;
                }
                else if (!(checkScanAllDrives.Checked && pair.Key == "Signatures"))
                {
                    pair.Value.Checked = false;
                }
            }

            UpdateOptionDependencies();
        }

        private bool AnyStageSelected()
        {
            foreach (ToggleSwitch toggle in _stageToggles.Values)
            {
                if (toggle.Checked)
                    return true;
            }

            return false;
        }

        private void UpdateClearSelectionButton()
        {
            buttonClearSelection.Text = L(AnyStageSelected() ? "_Selective_ClearAll" : "_Selective_SelectAll");
        }

        private void StageToggle_CheckedChanged(object sender, EventArgs e)
        {
            if (checkScanAllDrives.Checked && !GetToggle("Signatures"))
            {
                toggleSignatures.Checked = true;
                return;
            }

            UpdateOptionDependencies();
        }

        private void checkScanOnly_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOptionDependencies();
        }

        private void buttonStop_Click(object sender, EventArgs e)
        {
            OnStopClicked();
        }

        private void contentFlow_SizeChanged(object sender, EventArgs e)
        {
            LayoutContent();
        }

        private void InitializeStageToggles()
        {
            _stageToggles["Processes"] = toggleProcesses;
            _stageToggles["Registry"] = toggleRegistry;
            _stageToggles["Services"] = toggleServices;
            _stageToggles["Tasks"] = toggleTasks;
            _stageToggles["Firewall"] = toggleFirewall;
            _stageToggles["Hosts"] = toggleHosts;
            _stageToggles["UserProfiles"] = toggleUserProfiles;
            _stageToggles["Wmi"] = toggleWmi;
            _stageToggles["Rootkits"] = toggleRootkits;
            _stageToggles["Signatures"] = toggleSignatures;
            _stageToggles["FileSystem"] = toggleFileSystem;
            _stageToggles["ShellStartup"] = toggleShellStartup;

            _stageLabels["_Stage_Processes"] = labelStageProcesses;
            _stageLabels["_Stage_Registry"] = labelStageRegistry;
            _stageLabels["_Stage_Services"] = labelStageServices;
            _stageLabels["_Stage_Tasks"] = labelStageTasks;
            _stageLabels["_Stage_Firewall"] = labelStageFirewall;
            _stageLabels["_Stage_Hosts"] = labelStageHosts;
            _stageLabels["_Stage_UserProfiles"] = labelStageUserProfiles;
            _stageLabels["_Stage_Wmi"] = labelStageWmi;
            _stageLabels["_Stage_Rootkits"] = labelStageRootkits;
            _stageLabels["_Stage_Signatures"] = labelStageSignatures;
            _stageLabels["_Stage_FileSystem"] = labelStageFileSystem;
            _stageLabels["_Stage_ShellStartup"] = labelStageShellStartup;

            // По умолчанию все этапы включены
            foreach (KeyValuePair<string, ToggleSwitch> pair in _stageToggles)
                pair.Value.Checked = true;

            // Подписка после инициализации: иначе каждый Checked = true дёргал бы зависимости.
            foreach (KeyValuePair<string, ToggleSwitch> pair in _stageToggles)
                pair.Value.CheckedChanged += StageToggle_CheckedChanged;

            UpdateOptionDependencies();
        }

        private void CardPanel_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            if (panel == null)
                return;

            bool isModeCard = panel == cardQuick || panel == cardFull || panel == cardSelective;
            bool hovered = isModeCard && panel.Enabled && panel == _hoveredCard;
            int borderWidth = LogicalToDeviceUnits(1);

            using (Pen pen = hovered
                ? new Pen(Theme.Accent, Math.Max(2, LogicalToDeviceUnits(2)))
                : new Pen(Theme.Border, Math.Max(1, borderWidth)))
            {
                int inset = hovered ? Math.Max(1, (int)Math.Ceiling(pen.Width / 2f)) : 0;
                e.Graphics.DrawRectangle(pen, inset, inset,
                    panel.Width - 1 - inset * 2, panel.Height - 1 - inset * 2);

                if (panel == selectivePanel && Theme.IsDark)
                {
                    Rectangle depth = Rectangle.Inflate(numericDepth.Bounds, 3, 3);
                    using (var fill = new SolidBrush(numericDepth.BackColor))
                        e.Graphics.FillRectangle(fill, depth);
                    e.Graphics.DrawRectangle(pen, depth);
                }
            }
        }

        internal void ApplyTheme()
        {
            BorderStyle border = Theme.IsDark ? BorderStyle.None : BorderStyle.Fixed3D;
            numericDepth.BorderStyle = textFolder.BorderStyle = border;
            numericDepth.Top = _depthBounds.Top + (_depthBounds.Height - numericDepth.Height) / 2;
            selectivePanel.Invalidate();
            textFolder.Top = (selectiveBottom.Height - textFolder.Height) / 2;
            numericDepth.BackColor = Theme.IsDark ? Theme.Background : Theme.Card;
            numericDepth.Invalidate(true);
            LayoutFolderRow();
            UpdateFolderColors();
            UpdateStartSelectiveState();

            if (Theme.IsDark)
            {
                buttonStop.BackColor = Color.FromArgb(99, 46, 52);
                buttonStop.ForeColor = Color.FromArgb(255, 196, 196);
                buttonStop.FlatAppearance.MouseOverBackColor = Color.FromArgb(125, 58, 64);
            }
            else
            {
                buttonStop.BackColor = Color.FromArgb(255, 240, 240);
                buttonStop.ForeColor = Color.FromArgb(192, 48, 48);
                buttonStop.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 196, 196);
            }
            buttonStop.FlatAppearance.BorderColor = buttonStop.BackColor;
        }

        private void UpdateFolderColors()
        {
            textFolder.BackColor = Theme.IsDark && textFolder.Enabled ? Theme.Background : Theme.Card;
            buttonBrowse.BackColor = Theme.IsDark ? Theme.Track : Theme.Card;
            selectiveBottom.Invalidate();
        }

        private void PaintFolderFrame(object sender, PaintEventArgs e)
        {
            if (!Theme.IsDark)
                return;

            Rectangle bounds = Rectangle.Inflate(textFolder.Bounds, 4, 3);
            using (var fill = new SolidBrush(textFolder.BackColor))
                e.Graphics.FillRectangle(fill, bounds);
            using (var pen = new Pen(textFolder.Focused ? Theme.Accent : Theme.Border))
                e.Graphics.DrawRectangle(pen, bounds);
        }

        private void PaintDepthArrows(object sender, PaintEventArgs e)
        {
            if (!Theme.IsDark)
                return;

            var buttons = (Control)sender;
            int x = buttons.Width / 2;
            int half = buttons.Height / 2;
            e.Graphics.Clear(Theme.Track);
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var pen = new Pen(buttons.Enabled ? Theme.Text : Theme.Muted, 1.4f))
            {
                int y = half / 2;
                e.Graphics.DrawLines(pen, new[] { new Point(x - 3, y + 1), new Point(x, y - 2), new Point(x + 3, y + 1) });
                y += half;
                e.Graphics.DrawLines(pen, new[] { new Point(x - 3, y - 1), new Point(x, y + 2), new Point(x + 3, y - 1) });
            }
        }

        private void LayoutContent()
        {
            // ClientSize уже учитывает вертикальный скроллбар, поэтому берём
            // полную ширину: правые края карточек и панелей статуса совпадают.
            int width = contentFlow.ClientSize.Width;
            if (width <= 0)
                return;

            cardsFlow.Width = width;

            // Между карточками два отступа по 14 px: у последней карточки
            // правого отступа нет, остаток ширины отдаём ей.
            int totalGap = LogicalToDeviceUnits(28);
            int textInset = LogicalToDeviceUnits(36);
            int cardWidth = Math.Max(LogicalToDeviceUnits(200), (width - totalGap) / 3);
            cardQuick.Width = cardWidth;
            cardFull.Width = cardWidth;
            cardSelective.Width = cardWidth + Math.Max(0, width - totalGap - cardWidth * 3);
            labelQuickDesc.Width = Math.Max(0, cardWidth - textInset);
            labelFullDesc.Width = Math.Max(0, cardWidth - textInset);
            labelSelectiveDesc.Width = Math.Max(0, cardWidth - textInset);

            int sideInset = LogicalToDeviceUnits(18);
            int panelContentWidth = Math.Max(0, width - sideInset * 2);

            selectivePanel.Width = width;
            stagesTable.Width = panelContentWidth;
            selectiveBottom.Width = panelContentWidth;
            buttonClearSelection.Left = Math.Max(sideInset, width - sideInset - buttonClearSelection.Width);
            buttonStartSelective.Left = Math.Max(0, selectiveBottom.ClientSize.Width - buttonStartSelective.Width);
            buttonBrowse.Left = Math.Max(0,
                buttonStartSelective.Left - LogicalToDeviceUnits(10) - buttonBrowse.Width);
            selectiveBottom.PerformLayout();
            stagesTable.PerformLayout();
            LayoutFolderRow();
        }

        /// <summary>
        /// Places the path field right after the checkbox: its caption changes
        /// with the language, so a fixed coordinate causes overlap.
        /// </summary>
        private void LayoutFolderRow()
        {
            int left = checkFolder.Right + LogicalToDeviceUnits(12);
            int right = buttonBrowse.Left - LogicalToDeviceUnits(10);
            if (right <= left)
                return;

            int inset = Theme.IsDark ? 4 : 0;
            textFolder.Left = left + inset;
            textFolder.Width = Math.Max(1, right - left - 2 * inset);
        }

        protected override void OnDpiChangedAfterParent(EventArgs e)
        {
            base.OnDpiChangedAfterParent(e);
            LayoutContent();
        }

        private void OnModeCardClicked(ScanMode mode)
        {
            if (_scanning)
                return;

            if (mode == ScanMode.Selective)
            {
                bool showSelective = !selectivePanel.Visible;
                contentFlow.SuspendLayout();
                try
                {
                    // Сначала скрываем подсказку, потом показываем панель:
                    // иначе на один layout-проход обе оказываются видимыми
                    // и на короткое время появляется вертикальный скроллбар.
                    labelHint.Visible = !showSelective;
                    selectivePanel.Visible = showSelective;
                    contentFlow.AutoScrollPosition = new Point(0, 0);
                    LayoutContent();
                }
                finally
                {
                    contentFlow.ResumeLayout(true);
                }
                return;
            }

            RaiseScanRequested(mode == ScanMode.Full ? ScanRequest.CreateFull() : ScanRequest.CreateQuick());
        }

        private void StartSelectiveScan()
        {
            if (_scanning)
                return;

            ScanRequest request = ScanRequest.CreateSelective();
            request.ScanProcesses = GetToggle("Processes");
            request.ScanRegistry = GetToggle("Registry");
            request.ScanServices = GetToggle("Services");
            request.ScanTasks = GetToggle("Tasks");
            request.ScanFirewall = GetToggle("Firewall");
            request.ScanHosts = GetToggle("Hosts");
            request.ScanUserProfiles = GetToggle("UserProfiles");
            request.ScanWmi = GetToggle("Wmi");
            request.ScanRootkits = GetToggle("Rootkits");
            request.ScanSignatures = GetToggle("Signatures");
            request.ScanFileSystem = GetToggle("FileSystem");
            request.ScanShellStartup = GetToggle("ShellStartup");
            request.FullScan = checkScanAllDrives.Checked;

            request.MaxDepth = (int)numericDepth.Value;
            request.ScanOnly = checkScanOnly.Checked;
            request.RemoveEmptyTasks = checkRemoveEmptyTasks.Checked;
            request.Verbose = checkVerboseLog.Checked;

            if (checkFolder.Checked && !string.IsNullOrEmpty(textFolder.Text))
                request.SelectedPath = textFolder.Text;

            RaiseScanRequested(request);
        }

        private void RaiseScanRequested(ScanRequest request)
        {
            Action<ScanRequest> handler = ScanRequested;
            if (handler != null)
                handler(request);
        }

        private void OnStopClicked()
        {
            buttonStop.Enabled = false;
            buttonStop.Text = L("_ScanStopping");

            EventHandler handler = StopRequested;
            if (handler != null)
                handler(this, EventArgs.Empty);
        }

        private bool GetToggle(string key)
        {
            ToggleSwitch toggle;
            return _stageToggles.TryGetValue(key, out toggle) && toggle.Checked;
        }

        /// <summary>
        /// Keeps dependent options consistent: ScanOnly disables rootkits and empty-task removal;
        /// empty-task removal is available only when task scanning is enabled; all-drives is
        /// mutually exclusive with a folder and forces signature scanning on.
        /// </summary>
        private void UpdateOptionDependencies()
        {
            bool scanOnly = checkScanOnly.Checked;
            bool tasks = GetToggle("Tasks");
            bool scanAllDrives = checkScanAllDrives.Checked;

            if (scanAllDrives && !GetToggle("Signatures"))
                toggleSignatures.Checked = true;

            if (scanAllDrives)
                checkFolder.Checked = false;

            if (scanOnly && toggleRootkits.Checked)
                toggleRootkits.Checked = false;

            toggleRootkits.Enabled = !_scanning && !scanOnly;
            if (scanOnly || !tasks)
                checkRemoveEmptyTasks.Checked = false;

            checkRemoveEmptyTasks.Enabled = !_scanning && tasks && !scanOnly;

            checkFolder.Enabled = !_scanning && !scanAllDrives;
            checkScanAllDrives.Enabled = !_scanning && !checkFolder.Checked;
            toggleSignatures.Enabled = !scanAllDrives;

            UpdateFolderControls();
            UpdateStartSelectiveState();
        }

        private void UpdateStartSelectiveState()
        {
            bool anyStage = AnyStageSelected();
            UpdateClearSelectionButton();

            bool enabled = anyStage && !_scanning;
            _canStartSelective = enabled;

            // Enabled = false рисует текст собственным цветом WinForms (ForeColor
            // игнорируется), поэтому блокируем логически и задаём цвета сами.
            buttonStartSelective.BackColor = enabled ? Theme.Accent : Theme.DisabledSurface;
            buttonStartSelective.ForeColor = enabled ? Color.White : Theme.DisabledText;
            buttonStartSelective.FlatAppearance.MouseOverBackColor = enabled ? Color.Empty : Theme.DisabledSurface;
        }

        private void UpdateFolderControls()
        {
            bool folderAllowed = !checkScanAllDrives.Checked;
            bool enabled = checkFolder.Checked && folderAllowed;
            textFolder.Enabled = enabled;
            buttonBrowse.Enabled = !_scanning && folderAllowed;
            UpdateFolderColors();
            if (!enabled)
                textFolder.Text = string.Empty;
        }

        private void BrowseFolder()
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = L("_SelectFolderDialog");
                dialog.ShowNewFolderButton = false;
                dialog.RootFolder = Environment.SpecialFolder.MyComputer;

                if (dialog.ShowDialog(this) == DialogResult.OK)
                    textFolder.Text = dialog.SelectedPath;
                else if (string.IsNullOrEmpty(textFolder.Text))
                    checkFolder.Checked = false;
            }
        }

        public void SetScanning(bool scanning)
        {
            _scanning = scanning;

            cardQuick.Enabled = !scanning;
            cardFull.Enabled = !scanning;
            cardSelective.Enabled = !scanning;
            buttonClearSelection.Enabled = !scanning;
            buttonStop.Enabled = scanning;
            buttonStop.Visible = scanning;

            numericDepth.Enabled = !scanning;
            checkScanOnly.Enabled = !scanning;
            checkVerboseLog.Enabled = !scanning;
            UpdateOptionDependencies();

            SetIndeterminate(false);

            if (scanning)
            {
                if (_hoveredCard != null)
                {
                    Panel hovered = _hoveredCard;
                    _hoveredCard = null;
                    hovered.Invalidate();
                }

                selectivePanel.Visible = false;
                labelHint.Visible = false;
                labelStage.Text = L("_ScanInProgress");
                labelDetail.Text = string.Empty;
                progressScan.Value = 0;
                buttonStop.Text = L("_ScanStop");
            }
            else
            {
                labelDetail.Text = string.Empty;
                buttonStop.Text = L("_ScanStop");
                buttonStop.Enabled = false;
                labelHint.Visible = !selectivePanel.Visible;
            }
        }

        public void SetStopping()
        {
            buttonStop.Enabled = false;
            buttonStop.Text = L("_ScanStopping");
            labelStage.Text = L("_ScanStopping");
        }

        /// <summary>
        /// Switches the indicator to marquee mode: the cleanup stage can
        /// take minutes to stop services and retry deletions.
        /// </summary>
        public void SetIndeterminate(bool indeterminate)
        {
            ProgressBarStyle style = indeterminate ? ProgressBarStyle.Marquee : ProgressBarStyle.Blocks;
            if (progressScan.Style == style)
                return;

            progressScan.Style = style;
            progressScan.MarqueeAnimationSpeed = indeterminate ? 30 : 0;
        }

        public void UpdateStage(ScanStage stage, string scannerId = null)
        {
            if (stage == ScanStage.General && !string.IsNullOrEmpty(scannerId))
                labelStage.Text = GetScannerText(scannerId);
            else
                labelStage.Text = GetStageText(stage);

            if (stage == ScanStage.Completed)
            {
                SetIndeterminate(false);
                progressScan.Value = 100;
            }
            else if (stage == ScanStage.Idle)
            {
                SetIndeterminate(false);
                progressScan.Value = 0;
            }
            else if (stage == ScanStage.Cleanup)
            {
                // Дальше прогресс идёт по количеству обработанных решений.
                SetIndeterminate(false);
            }
            else if (stage == ScanStage.Review)
            {
                // Обзор перекрывает страницу скана: бар не трогаем.
            }
            else
            {
                // Во время сканирования конечное число объектов неизвестно.
                SetIndeterminate(true);
            }
        }

        public void UpdateProgress(string item, int done, int total)
        {
            string display = string.IsNullOrEmpty(item) ? null : NormalizeItem(item);

            if (total > 0 && progressScan.Style != ProgressBarStyle.Marquee)
            {
                int percent = (int)(done * 100L / total);
                if (percent >= 0 && percent <= 100)
                    progressScan.Value = percent;

                string counter = L("_ScanProcessingProgress")
                    .Replace("#DONE#", done.ToString())
                    .Replace("#TOTAL#", total.ToString());

                labelDetail.Text = display == null ? counter : counter + " · " + display;
                return;
            }

            labelDetail.Text = display == null
                ? string.Empty
                : L("_ScanStage_CurrentObject").Replace("#VALUE#", display);
        }

        /// <summary>
        /// Strips service path prefixes for readable display.
        /// </summary>
        private static string NormalizeItem(string item)
        {
            if (string.IsNullOrEmpty(item))
                return item;

            if (item.StartsWith(@"\\?\UNC\", StringComparison.OrdinalIgnoreCase))
                return @"\\" + item.Substring(8);

            if (item.StartsWith(@"\\?\", StringComparison.Ordinal) ||
                item.StartsWith(@"\??\", StringComparison.Ordinal) ||
                item.StartsWith(@"\\.\", StringComparison.Ordinal))
            {
                return item.Substring(4);
            }

            return item;
        }

        public void UpdateCounters(int found, int neutralized, int suspicious, int skipped)
        {
            labelFoundValue.Text = found.ToString();
            labelNeutralizedValue.Text = neutralized.ToString();
            labelSuspiciousValue.Text = suspicious.ToString();
            labelSkippedValue.Text = skipped.ToString();
        }

        private string GetStageText(ScanStage stage)
        {
            switch (stage)
            {
                case ScanStage.Rootkit: return L("_ScanStage_Rootkit");
                case ScanStage.Processes: return L("_ScanStage_Processes");
                case ScanStage.General: return L("_ScanStage_General");
                case ScanStage.Signatures: return L("_ScanStage_Signatures");
                case ScanStage.Review: return L("_ScanStage_Review");
                case ScanStage.Cleanup: return L("_ScanStage_Cleanup");
                case ScanStage.Completed: return L("_ScanStage_Completed");
                default: return L("_ScanReady");
            }
        }

        private string GetScannerText(string scannerId)
        {
            switch (scannerId)
            {
                case "FileSystemThreatScanner": return L("_ScanStage_FileSystem");
                case "ShellStartupScanner": return L("_ScanStage_ShellStartup");
                case "RegistryScanner": return L("_ScanStage_Registry");
                case "ServiceScanner": return L("_ScanStage_Services");
                case "TaskScanner": return L("_ScanStage_Tasks");
                case "FirewallScanner": return L("_ScanStage_Firewall");
                case "WmiScanner": return L("_ScanStage_Wmi");
                case "HostsThreatScanner": return L("_ScanStage_Hosts");
                case "UserProfileScanner": return L("_ScanStage_UserProfiles");
                default: return L("_ScanStage_General");
            }
        }

        public void ApplyLanguage()
        {
            labelTitle.Text = L("_Nav_Scan");

            labelQuickTitle.Text = L("_ScanMode_Quick");
            labelQuickDesc.Text = L("_ScanMode_Quick_Desc");
            labelFullTitle.Text = L("_ScanMode_Full");
            labelFullDesc.Text = L("_ScanMode_Full_Desc");
            labelSelectiveTitle.Text = L("_ScanMode_Selective");
            labelSelectiveDesc.Text = L("_ScanMode_Selective_Desc");

            labelSelectiveHeader.Text = L("_ScanSelective_Title");
            labelHint.Text = L("_ScanHint");
            buttonStartSelective.Text = L("_ScanStart");
            UpdateClearSelectionButton();
            checkFolder.Text = L("_Selective_Folder");
            buttonBrowse.Text = L("_Selective_Browse");
            labelDepth.Text = L("_Selective_Depth");
            checkScanOnly.Text = L("_Selective_ScanOnly");
            checkVerboseLog.Text = L("_Selective_VerboseLog");
            checkRemoveEmptyTasks.Text = L("_Selective_RemoveEmptyTasks");
            checkScanAllDrives.Text = L("_Selective_ScanAllDrives");

            foreach (KeyValuePair<string, Label> pair in _stageLabels)
                pair.Value.Text = L(pair.Key);

            labelFoundCaption.Text = L("_Counter_Found");
            labelNeutralizedCaption.Text = L("_Counter_Neutralized");
            labelSuspiciousCaption.Text = L("_Counter_Suspicious");
            labelSkippedCaption.Text = L("_Counter_Skipped");

            buttonStop.Text = L("_ScanStop");
            if (!_scanning)
                labelStage.Text = L("_ScanReady");

            LayoutFolderRow();
        }

        private static string L(string key)
        {
            return AppConfig.GetInstance.LL.GetLocalizedString(key);
        }
    }
}
