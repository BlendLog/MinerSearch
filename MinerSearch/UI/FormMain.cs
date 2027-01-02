using MSearch.Core;
using MSearch.Core.ThreatDecisions;
using MSearch.Properties;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Win32Wrapper;

namespace MSearch.UI
{
    /// <summary>
    /// Main window: side navigation and content area.
    /// </summary>
    public partial class FormMain : FormShadow
    {
        private const int WM_NCHITTEST = 0x84;
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 2;
        private const int HTCLIENT = 1;
        private const int HTLEFT = 10;
        private const int HTRIGHT = 11;
        private const int HTTOP = 12;
        private const int HTTOPLEFT = 13;
        private const int HTTOPRIGHT = 14;
        private const int HTBOTTOM = 15;
        private const int HTBOTTOMLEFT = 16;
        private const int HTBOTTOMRIGHT = 17;
        private const int ResizeBorder = 6;

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        private readonly ScanPage _scanPage;
        private readonly ResultsPage _resultsPage;
        private readonly SettingsPage _settingsPage;
        private readonly AboutPage _aboutPage;
        private readonly QuarantinePage _quarantinePage;
        private readonly ThreatReviewPage _threatReviewPage;
        private readonly Font _closeButtonFont;
        private readonly Font _closeButtonFontRegular;

        private readonly Dictionary<string, Button> _navButtons = new Dictionary<string, Button>();
        private readonly Dictionary<string, Image> _scaledNavIcons = new Dictionary<string, Image>();
        private string _activePageKey;
        private bool _navigationEnabled = true;
        private int _scaledNavIconDpi;

        private bool _scanning;
        private bool _environmentPrepared;
        private bool _closeAfterScan;
        private CancellationTokenSource _cts;

        private Task _statisticsTask;
        private bool _waitingForStatistics;
        private bool _statisticsWaitExpired;

        private bool _reviewActive;
        private ManualResetEventSlim _reviewGate;
        private bool _donateCtaActive;
        private bool _donateOpenedManually;

        private readonly object _countersLock = new object();
        private bool _countersScheduled;
        private int _pendingFound;
        private int _pendingNeutralized;
        private int _pendingSuspicious;
        private int _pendingSkipped;

        private readonly object _itemLock = new object();
        private bool _itemScheduled;
        private string _pendingItem;
        private int _pendingDone;
        private int _pendingTotal;

        public FormMain()
        {
            InitializeComponent();

            _closeButtonFont = buttonClose.Font;
            _closeButtonFontRegular = new Font(buttonClose.Font, FontStyle.Regular);

            ApplyAdaptiveWindowSize();

            Text = Utils.GetRndString();

            buttonDonateSidebar.BringToFront();
            labelLogo.BringToFront();
            buttonDonateSidebar.Text = AppConfig.GetInstance.LL.GetLocalizedString("_DonateBtn");

            _scanPage = new ScanPage();
            _resultsPage = new ResultsPage();
            _settingsPage = new SettingsPage();
            _aboutPage = new AboutPage();
            _quarantinePage = new QuarantinePage();
            _threatReviewPage = new ThreatReviewPage();

            _navButtons["scan"] = buttonNavScan;
            _navButtons["results"] = buttonNavResults;
            _navButtons["quarantine"] = buttonNavQuarantine;
            _navButtons["settings"] = buttonNavSettings;
            _navButtons["about"] = buttonNavAbout;

            InitializeNavigation();
            WirePageEvents();
            ShowPage(LaunchOptions.GetInstance.QuarantineMode ? "quarantine" : "scan");
            ApplyLanguage();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            Theme.Apply(this);
            // Only the active page is attached to panelContent.
            foreach (Control page in new Control[] { _scanPage, _resultsPage, _settingsPage,
                _aboutPage, _quarantinePage, _threatReviewPage })
            {
                if (page.Parent == null)
                    Theme.Apply(page);
            }
            _resultsPage.RefreshRowColors();
            _scanPage.ApplyTheme();
            _threatReviewPage.RefreshRowColors();
            ApplyDonateCta(_donateCtaActive);
        }

        /// <summary>
        /// Picks the startup window size for the monitor under the cursor,
        /// taking display scaling into account. The app is DPI-unaware, so the
        /// monitor work area is converted to its logical units.
        /// </summary>
        private void ApplyAdaptiveWindowSize()
        {
            Screen screen = Screen.FromPoint(Cursor.Position) ?? Screen.PrimaryScreen;
            Rectangle work = screen.WorkingArea;
            float scale = GetMonitorScale(screen);

            int margin = (int)Math.Round(80 * scale);
            int minWidth = Math.Max(MinimumSize.Width, (int)Math.Round(980 * scale));
            int minHeight = Math.Max(MinimumSize.Height, (int)Math.Round(640 * scale));
            int maxWidth = (int)Math.Round(1400 * scale);
            int maxHeight = (int)Math.Round(900 * scale);

            int width = Math.Max(minWidth, Math.Min(maxWidth, work.Width - margin));
            int height = Math.Max(minHeight, Math.Min(maxHeight, work.Height - margin));

            ClientSize = new Size(width, height);

            StartPosition = FormStartPosition.Manual;
            Location = new Point(
                work.Left + Math.Max(0, (work.Width - width) / 2),
                work.Top + Math.Max(0, (work.Height - height) / 2));
        }

        private static float GetMonitorScale(Screen screen)
        {
            try
            {
                Native.MONITOR_POINT point = new Native.MONITOR_POINT
                {
                    X = screen.Bounds.Left + screen.Bounds.Width / 2,
                    Y = screen.Bounds.Top + screen.Bounds.Height / 2
                };

                IntPtr monitor = Native.MonitorFromPoint(point, Native.MONITOR_DEFAULTTONEAREST);
                uint dpiX;
                uint dpiY;

                if (monitor != IntPtr.Zero &&
                    Native.GetDpiForMonitor(monitor, Native.MDT_EFFECTIVE_DPI, out dpiX, out dpiY) == 0 &&
                    dpiX > 0)
                {
                    return dpiX / 96f;
                }
            }
            catch (DllNotFoundException) { }
            catch (EntryPointNotFoundException) { }

            return 1f;
        }

        private void buttonNavScan_Click(object sender, EventArgs e)
        {
            ShowPage("scan");
        }

        private void buttonNavResults_Click(object sender, EventArgs e)
        {
            ShowPage("results");
        }

        private void buttonNavQuarantine_Click(object sender, EventArgs e)
        {
            ShowPage("quarantine");
        }

        private void buttonNavSettings_Click(object sender, EventArgs e)
        {
            ShowPage("settings");
        }

        private void buttonNavAbout_Click(object sender, EventArgs e)
        {
            ShowPage("about");
        }

        private void buttonDonateSidebar_Click(object sender, EventArgs e)
        {
            _donateOpenedManually = true;
            Utils.OpenUrlInBrowser(DonateCtaPolicy.DonateUrl);
        }

        private void ApplyDonateCta(bool active)
        {
            _donateCtaActive = active;
            buttonDonateSidebar.BackColor = active ? Theme.DonateAccent : Theme.Accent;
            buttonDonateSidebar.ForeColor = Color.White;
            buttonDonateSidebar.FlatAppearance.MouseOverBackColor = active ? Theme.DonateAccentHover : Theme.AccentHover;
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonMinimize_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void WindowButton_MouseEnter(object sender, EventArgs e)
        {
            Control control = sender as Control;

            if (control != null && !(_reviewActive && control == buttonClose))
                control.BackColor = Theme.Track;
        }

        private void WindowButton_MouseLeave(object sender, EventArgs e)
        {
            Control control = sender as Control;
            if (control != null)
                control.BackColor = Theme.Background;
        }

        private void WirePageEvents()
        {
            _scanPage.ScanRequested += OnScanRequested;
            _scanPage.StopRequested += delegate
            {
                if (_cts != null && !_cts.IsCancellationRequested)
                    _cts.Cancel();
            };
            _resultsPage.OpenQuarantineRequested += delegate { ShowPage("quarantine"); };
            _quarantinePage.RefreshRequested += delegate { RefreshQuarantine(); };
            _settingsPage.LanguageChanged += delegate { ApplyLanguage(); };
            _settingsPage.ThemeChanged += delegate { ApplyTheme(); };

            _threatReviewPage.Applied += delegate { CompleteThreatReview(); };
            _threatReviewPage.ContinueRequested += delegate { CompleteThreatReview(); };
            _threatReviewPage.SkipAllRequested += delegate { CompleteThreatReview(); };
        }

        private void ShowPage(string key)
        {
            if (_reviewActive && key != "review")
                return;

            if (_activePageKey == key)
            {
                if (key == "quarantine" && IsHandleCreated)
                    RefreshQuarantine();
                return;
            }

            _activePageKey = key;
            panelContent.SuspendLayout();
            panelContent.Controls.Clear();

            Control page;
            switch (key)
            {
                case "results":
                    page = _resultsPage;
                    break;
                case "review":
                    page = _threatReviewPage;
                    break;
                case "quarantine":
                    page = _quarantinePage;
                    break;
                case "settings":
                    page = _settingsPage;
                    break;
                case "about":
                    page = _aboutPage;
                    break;
                default:
                    page = _scanPage;
                    break;
            }

            // Страницы должны растягиваться вместе с рабочей областью,
            // иначе их содержимое обрезается при уменьшении окна.
            page.Dock = DockStyle.Fill;
            panelContent.Controls.Add(page);
            panelContent.ResumeLayout();

            if (key == "quarantine" && IsHandleCreated)
                RefreshQuarantine();

            foreach (string navKey in _navButtons.Keys)
                UpdateNavigationButton(navKey, _navigationEnabled);
        }

        private void InitializeNavigation()
        {
            foreach (Button button in _navButtons.Values)
            {
                button.TextImageRelation = TextImageRelation.ImageBeforeText;
                button.ImageAlign = ContentAlignment.MiddleLeft;
                button.TextAlign = ContentAlignment.MiddleLeft;
            }
        }

        private void UpdateNavigationButton(string key, bool enabled)
        {
            Button button;
            if (!_navButtons.TryGetValue(key, out button))
                return;

            bool active = key == _activePageKey;
            button.BackColor = active ? Theme.SidebarActive : Theme.Sidebar;
            button.ForeColor = enabled
                ? (active ? Color.White : Theme.SidebarText)
                : Theme.DisabledSidebarText;
            button.FlatAppearance.MouseOverBackColor = enabled
                ? (active ? Theme.SidebarActive : Theme.SidebarHover)
                : Theme.Sidebar;
            button.Image = enabled ? GetNavigationIcon(key, active) : null;
        }

        private static Image GetNavigationIconSource(string key, bool active)
        {
            switch (key)
            {
                case "scan": return active ? Resources.IconScanActive : Resources.IconScan;
                case "results": return active ? Resources.IconResultsActive : Resources.IconResults;
                case "quarantine": return active ? Resources.IconQuarantineActive : Resources.IconQuarantine;
                case "settings": return active ? Resources.IconSettingsActive : Resources.IconSettings;
                case "about": return active ? Resources.IconAboutActive : Resources.IconAbout;
                default: return null;
            }
        }

        private Image GetNavigationIcon(string key, bool active)
        {
            Image source = GetNavigationIconSource(key, active);
            if (source == null)
                return null;

            int dpi = DeviceDpi;
            if (dpi == 96)
                return source;

            if (_scaledNavIconDpi != dpi)
            {
                ClearNavIconCache();
                _scaledNavIconDpi = dpi;
            }

            string cacheKey = key + (active ? "_active" : "_normal");
            Image scaled;
            if (!_scaledNavIcons.TryGetValue(cacheKey, out scaled))
            {
                int size = LogicalToDeviceUnits(20);
                scaled = new Bitmap(source, new Size(size, size));
                _scaledNavIcons[cacheKey] = scaled;
            }

            return scaled;
        }

        private void ClearNavIconCache()
        {
            foreach (Image image in _scaledNavIcons.Values)
                image.Dispose();
            _scaledNavIcons.Clear();
        }

        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            base.OnDpiChanged(e);
            ClearNavIconCache();
            _scaledNavIconDpi = DeviceDpi;
            foreach (string navKey in _navButtons.Keys)
                UpdateNavigationButton(navKey, _navigationEnabled);
        }

        private void SetNavigationEnabled(bool enabled)
        {
            _navigationEnabled = enabled;

            foreach (string navKey in _navButtons.Keys)
                UpdateNavigationButton(navKey, enabled);

            buttonDonateSidebar.Enabled = enabled;
        }

        private void SetCloseButtonEnabled(bool enabled)
        {
            // Enabled = false тоже рисует текст своим цветом, поэтому блокируем
            // логически: закрытие отменяет OnFormClosing при _reviewActive.
            buttonClose.Font = enabled ? _closeButtonFont : _closeButtonFontRegular;
            buttonClose.ForeColor = enabled ? (Theme.IsDark ? Theme.Text : Theme.Sidebar) : Theme.DisabledText;
            // Сброс hover-подсветки: у недоступной кнопки она не нужна.
            buttonClose.BackColor = Theme.Background;
        }

        private async void RefreshQuarantine()
        {
            await _quarantinePage.RefreshItemsAsync();
        }

        private void Header_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            ReleaseCapture();
            Native.SendMessage(Handle, WM_NCLBUTTONDOWN, (IntPtr)HTCAPTION, IntPtr.Zero);
        }

        private async void OnScanRequested(ScanRequest request)
        {
            if (_scanning || request == null)
                return;

            if (_quarantinePage.IsBusy)
            {
                MessageBoxCustom.Show(
                    AppConfig.GetInstance.LL.GetLocalizedString("_PleaseWaitMessage"),
                    AppConfig.GetInstance._title,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            _scanning = true;
            _cts = new CancellationTokenSource();
            CancellationToken token = _cts.Token;
            ApplyDonateCta(false);

            ShowPage("scan");
            _scanPage.SetScanning(true);
            _quarantinePage.SetScanRunning(true);

            try
            {
                if (!_environmentPrepared)
                {
                    await Task.Run(delegate { ScanFactory.PrepareEnvironment(LaunchOptions.GetInstance); });
                    _environmentPrepared = true;
                }

                ScanWorkflowResult result = await Task.Run(delegate
                {
                    ScanInfrastructure infrastructure = ScanFactory.CreateInfrastructure();
                    ScanWorkflow workflow = new ScanWorkflow(infrastructure, request, new GuiScanInteraction(this));
                    workflow.StageChanged += Workflow_StageChanged;
                    workflow.CountersChanged += Workflow_CountersChanged;
                    workflow.ItemProgress += Workflow_ItemProgress;
                    return workflow.Run(token);
                });

                DonateCtaOutcome donateOutcome = DonateCtaPolicy.Evaluate(result.Results);
                ApplyDonateCta(donateOutcome == DonateCtaOutcome.Show);
                _resultsPage.ShowResults(result, request.Mode, donateOutcome);
                ShowPage("results");
                PromptStatistics(result.Statistics);
            }
            catch (Exception ex)
            {
                AppConfig.GetInstance.LL.LogErrorMessage("_Error", ex);
                DialogDispatcher.Show(ex.Message, AppConfig.GetInstance._title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _scanning = false;

                if (_cts != null)
                {
                    _cts.Dispose();
                    _cts = null;
                }

                _quarantinePage.SetScanRunning(false);
                _scanPage.SetScanning(false);

                if (_closeAfterScan)
                    Close();
            }
        }

        private void Workflow_StageChanged(object sender, ScanStageEventArgs e)
        {
            RunOnUi(delegate { _scanPage.UpdateStage(e.Stage, e.ScannerId); });
        }

        private void Workflow_ItemProgress(object sender, ScanProgressEventArgs e)
        {
            // Не таймер-троттлинг: не даём очереди BeginInvoke расти,
            // пока предыдущее обновление ещё не обработано.
            lock (_itemLock)
            {
                _pendingItem = e.CurrentItem;
                _pendingDone = e.Done;
                _pendingTotal = e.Total;

                if (_itemScheduled)
                    return;

                _itemScheduled = true;
            }

            RunOnUi(delegate
            {
                string item;
                int done;
                int total;

                lock (_itemLock)
                {
                    _itemScheduled = false;
                    item = _pendingItem;
                    done = _pendingDone;
                    total = _pendingTotal;
                }

                _scanPage.UpdateProgress(item, done, total);
            });
        }

        private void Workflow_CountersChanged(object sender, ScanCountersEventArgs e)
        {
            lock (_countersLock)
            {
                _pendingFound = e.Found;
                _pendingNeutralized = e.Neutralized;
                _pendingSuspicious = e.Suspicious;
                _pendingSkipped = e.Skipped;

                if (_countersScheduled)
                    return;

                _countersScheduled = true;
            }

            RunOnUi(delegate
            {
                lock (_countersLock)
                {
                    _countersScheduled = false;
                }

                _scanPage.UpdateCounters(_pendingFound, _pendingNeutralized, _pendingSuspicious, _pendingSkipped);
            });
        }

        private void RunOnUi(Action action)
        {
            if (IsDisposed || Disposing)
                return;

            try
            {
                if (InvokeRequired)
                    BeginInvoke(action);
                else
                    action();
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
        }

        /// <summary>Called from the scan engine (background thread).</summary>
        public bool ConfirmAutoAcceptUnknown()
        {
            DialogResult result = DialogDispatcher.Show(
                AppConfig.GetInstance.LL.GetLocalizedString("_ReviewAutoAccept_Question"),
                AppConfig.GetInstance.LL.GetLocalizedString("_ReviewAutoAccept_Title"),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            return result == DialogResult.Yes;
        }

        /// <summary>Shows the intermediate threat review page (UI thread).</summary>
        public void BeginThreatReview(List<ThreatDecision> decisions, ManualResetEventSlim gate)
        {
            _reviewGate = gate;
            _reviewActive = true;

            _threatReviewPage.InitializeReview(decisions);

            // Сначала страница, потом недоступность: ShowPage перекрашивает вкладки.
            ShowPage("review");
            SetNavigationEnabled(false);
            SetCloseButtonEnabled(false);
            buttonDonateSidebar.Visible = false;
        }

        private void CompleteThreatReview()
        {
            if (!_reviewActive)
                return;

            _reviewActive = false;
            SetNavigationEnabled(true);
            SetCloseButtonEnabled(true);
            buttonDonateSidebar.Visible = true;
            ShowPage("scan");

            ManualResetEventSlim gate = _reviewGate;
            _reviewGate = null;
            if (gate != null)
                gate.Set();
        }

        /// <summary>Called from the scan engine (background thread).</summary>
        public void WaitBeforeCleanup()
        {
            MessageBoxCustom.Show(
                AppConfig.GetInstance.LL.GetLocalizedString("_PleaseWaitMessage"),
                AppConfig.GetInstance._title,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void PromptStatistics(ScanStatistics statistics)
        {
            if (statistics == null || LaunchOptions.GetInstance.no_logs)
                return;

            const int ask = 2;
            int value = AppConfig.ReadDword(Registry.CurrentUser, AppConfig.GetInstance.RegistryPathMain, AppConfig.GetInstance.StatisticsValueName);

            if (value == -1)
            {
                AppConfig.WriteDword(Registry.CurrentUser, AppConfig.GetInstance.RegistryPathMain, AppConfig.GetInstance.StatisticsValueName, ask);
                value = ask;
            }

            if (value == 1)
            {
                SendStatistics(statistics);
                return;
            }

            if (value != ask)
                return;

            DialogResult result = MessageBoxCustom.Show(
                AppConfig.GetInstance.LL.GetLocalizedString("_AllowSentStatistics"),
                AppConfig.GetInstance._title,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            AppConfig.WriteDword(Registry.CurrentUser, AppConfig.GetInstance.RegistryPathMain,
                AppConfig.GetInstance.StatisticsValueName, result == DialogResult.Yes ? 1 : 0);

            if (result == DialogResult.Yes)
                SendStatistics(statistics);
        }

        private Task SendStatistics(ScanStatistics statistics)
        {
            string logPath = Logger.LogFilePath;

            _statisticsTask = Task.Run(async delegate
            {
                try
                {
                    await MinerSearch.SentLogAsync(statistics.Found, statistics.Neutralized, statistics.Skipped, logPath);
                }
                catch (Exception ex)
                {
                    AppConfig.GetInstance.LL.LogErrorMessage("_Error", ex);
                }
            });

            return _statisticsTask;
        }

        private async void WaitForStatisticsAndClose()
        {
            // Не держим окно дольше нескольких секунд: LogSender может ретраить до минуты.
            await Task.WhenAny(_statisticsTask, Task.Delay(5000));

            _waitingForStatistics = false;
            _statisticsWaitExpired = !_statisticsTask.IsCompleted;

            if (!IsDisposed && IsHandleCreated)
                Close();
        }

        private void ApplyLanguage()
        {
            buttonDonateSidebar.Text = AppConfig.GetInstance.LL.GetLocalizedString("_DonateBtn");

            foreach (KeyValuePair<string, Button> pair in _navButtons)
            {
                string key = pair.Value.Tag as string;
                if (!string.IsNullOrEmpty(key))
                    pair.Value.Text = AppConfig.GetInstance.LL.GetLocalizedString(key);
            }

            _scanPage.ApplyLanguage();
            _resultsPage.ApplyLanguage();
            _settingsPage.ApplyLanguage();
            _aboutPage.ApplyLanguage();
            _quarantinePage.ApplyLanguage();
            _threatReviewPage.ApplyLanguage();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            DialogDispatcher.SetUiContext(SynchronizationContext.Current);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            if (_activePageKey == "quarantine")
                RefreshQuarantine();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);

            if (_donateCtaActive && !_donateOpenedManually)
                Utils.OpenUrlInBrowser(DonateCtaPolicy.DonateUrl);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_quarantinePage.IsBusy)
            {
                MessageBoxCustom.Show(
                    AppConfig.GetInstance.LL.GetLocalizedString("_PleaseWaitMessage"),
                    AppConfig.GetInstance._title,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                e.Cancel = true;
                return;
            }

            if (_reviewActive)
            {
                e.Cancel = true;
                return;
            }

            if (_scanning && !_closeAfterScan)
            {
                DialogResult result = MessageBoxCustom.Show(
                    AppConfig.GetInstance.LL.GetLocalizedString("_ExitDuringScan"),
                    AppConfig.GetInstance._title,
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                {
                    e.Cancel = true;
                    return;
                }

                _closeAfterScan = true;
                if (_cts != null && !_cts.IsCancellationRequested)
                    _cts.Cancel();

                e.Cancel = true;
                return;
            }

            if (!_statisticsWaitExpired && _statisticsTask != null && !_statisticsTask.IsCompleted)
            {
                e.Cancel = true;

                if (!_waitingForStatistics)
                {
                    _waitingForStatistics = true;
                    SetCloseButtonEnabled(false);
                    WaitForStatisticsAndClose();
                }

                return;
            }

            Logger.DisposeLogger();
            DialogDispatcher.SetUiContext(null);
            base.OnFormClosing(e);
        }

        protected override void WndProc(ref Message m)
        {
            const int WM_SETTINGCHANGE = 0x001A;
            if (m.Msg == WM_SETTINGCHANGE && _threatReviewPage != null && Theme.RefreshSystemTheme())
                ApplyTheme();

            if (m.Msg == WM_NCHITTEST && WindowState == FormWindowState.Normal)
            {
                base.WndProc(ref m);

                if ((int)m.Result == HTCLIENT)
                {
                    int screenX = (short)(m.LParam.ToInt32() & 0xFFFF);
                    int screenY = (short)((m.LParam.ToInt32() >> 16) & 0xFFFF);
                    Point point = PointToClient(new Point(screenX, screenY));
                    int resizeBorder = LogicalToDeviceUnits(ResizeBorder);

                    bool left = point.X <= resizeBorder;
                    bool right = point.X >= ClientSize.Width - resizeBorder;
                    bool top = point.Y <= resizeBorder;
                    bool bottom = point.Y >= ClientSize.Height - resizeBorder;

                    if (left && top) m.Result = (IntPtr)HTTOPLEFT;
                    else if (right && top) m.Result = (IntPtr)HTTOPRIGHT;
                    else if (left && bottom) m.Result = (IntPtr)HTBOTTOMLEFT;
                    else if (right && bottom) m.Result = (IntPtr)HTBOTTOMRIGHT;
                    else if (left) m.Result = (IntPtr)HTLEFT;
                    else if (right) m.Result = (IntPtr)HTRIGHT;
                    else if (top) m.Result = (IntPtr)HTTOP;
                    else if (bottom) m.Result = (IntPtr)HTBOTTOM;
                }

                return;
            }

            base.WndProc(ref m);
        }
    }
}
