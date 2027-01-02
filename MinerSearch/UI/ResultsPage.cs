using DBase;
using MSearch.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace MSearch.UI
{
    /// <summary>
    /// Results page of the last scan.
    /// </summary>
    public partial class ResultsPage : UserControl
    {
        public event EventHandler OpenQuarantineRequested;

        private ScanStatistics _statistics;
        private bool _canceled;
        private ScanMode? _scanMode;
        private int _summaryGap;
        private float _summaryMinHeight;

        private DataGridViewTextBoxColumn _colType;
        private DataGridViewTextBoxColumn _colPath;
        private DataGridViewTextBoxColumn _colClass;
        private DataGridViewTextBoxColumn _colAction;
        private DataGridViewTextBoxColumn _colNote;

        public ResultsPage()
        {
            InitializeComponent();
            ConfigureGrid();

            _summaryGap = Math.Max(LogicalToDeviceUnits(4), labelDetails.Location.Y - labelSummary.Bottom);
            _summaryMinHeight = rootLayout.RowStyles[1].Height;
            panelSummary.Resize += delegate { UpdateSummaryLayout(); };

            if (!IsInDesignMode)
            {
                ApplyLanguage();
                Clear();
            }
        }

        private static bool IsInDesignMode
        {
            get { return LicenseManager.UsageMode == LicenseUsageMode.Designtime; }
        }

        private void ConfigureGrid()
        {
            // Колонки создаются кодом: дизайнер не должен быть единственным источником истины.
            dataGridResults.AutoGenerateColumns = false;
            dataGridResults.Columns.Clear();

            // Минимальные ширины дают горизонтальную прокрутку, когда колонки
            // перестают помещаться в окно; на широком окне Fill растягивает их.
            _colType = CreateColumn("colType", "Type", 13F, 160);
            _colPath = CreateColumn("colPath", "Path", 44F, 500);
            _colClass = CreateColumn("colClass", "Class", 13F, 130);
            _colAction = CreateColumn("colAction", "Action", 15F, 190);
            _colNote = CreateColumn("colNote", "Note", 15F, 150);

            // Путь должен тянуться мышью: в Fill-режиме колонка не может стать
            // шире окна, поэтому полный путь было не увидеть.
            _colPath.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            _colPath.Resizable = DataGridViewTriState.True;

            // Примечание тоже должно читаться целиком — фиксированная ширина и перетаскивание.
            _colNote.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            _colNote.Resizable = DataGridViewTriState.True;

            dataGridResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            dataGridResults.Columns.AddRange(new DataGridViewColumn[]
            {
                _colType, _colPath, _colClass, _colAction, _colNote
            });

            dataGridResults.ScrollBars = ScrollBars.Both;

            dataGridResults.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 249, 251),
                ForeColor = Theme.Muted,
                Font = Theme.BodyBold,
                Alignment = DataGridViewContentAlignment.MiddleLeft
            };

            dataGridResults.Leave += dataGridResults_Leave;
            ApplyGridMetrics();
        }

        private void ApplyGridMetrics()
        {
            _colType.MinimumWidth = LogicalToDeviceUnits(160);
            _colPath.MinimumWidth = LogicalToDeviceUnits(300);
            _colPath.Width = LogicalToDeviceUnits(500);
            _colClass.MinimumWidth = LogicalToDeviceUnits(130);
            _colAction.MinimumWidth = LogicalToDeviceUnits(190);
            _colNote.MinimumWidth = LogicalToDeviceUnits(120);
            _colNote.Width = LogicalToDeviceUnits(300);
            dataGridResults.ColumnHeadersHeight = LogicalToDeviceUnits(36);
            dataGridResults.RowTemplate.Height = LogicalToDeviceUnits(30);
        }

        protected override void OnDpiChangedAfterParent(EventArgs e)
        {
            base.OnDpiChangedAfterParent(e);
            ApplyGridMetrics();
            UpdateSummaryLayout();
        }

        private void UpdateSummaryLayout()
        {
            int width = panelSummary.ClientSize.Width;
            if (width <= 0)
                return;

            labelSummary.MaximumSize = new Size(width, 0);
            labelDetails.Location = new Point(0, labelSummary.Bottom + _summaryGap);

            int bottomMargin = LogicalToDeviceUnits(8);
            float needed = labelDetails.Bottom + bottomMargin;
            float minHeight = _summaryMinHeight > 0 ? _summaryMinHeight : LogicalToDeviceUnits(76);
            float height = Math.Max(minHeight, needed);
            if (Math.Abs(rootLayout.RowStyles[1].Height - height) > 0.5f)
                rootLayout.RowStyles[1].Height = height;
        }

        private void dataGridResults_Leave(object sender, EventArgs e)
        {
            dataGridResults.ClearSelection();
            dataGridResults.CurrentCell = null;
        }

        private DataGridViewTextBoxColumn CreateColumn(string name, string property, float weight, int minimumWidth)
        {
            return new DataGridViewTextBoxColumn
            {
                Name = name,
                DataPropertyName = property,
                ReadOnly = true,
                FillWeight = weight,
                MinimumWidth = LogicalToDeviceUnits(minimumWidth),
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
        }

        private void panelGridHost_Paint(object sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(Theme.Border))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, panelGridHost.Width - 1, panelGridHost.Height - 1);
            }
        }

        private void buttonOpenLog_Click(object sender, EventArgs e)
        {
            OpenLogFile();
        }

        private void buttonLogsFolder_Click(object sender, EventArgs e)
        {
            OpenLogsFolder();
        }

        private void buttonQuarantine_Click(object sender, EventArgs e)
        {
            EventHandler handler = OpenQuarantineRequested;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        private void buttonReboot_Click(object sender, EventArgs e)
        {
            PromptReboot();
        }

        private void Grid_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            int end = Math.Min(e.RowIndex + e.RowCount, dataGridResults.Rows.Count);
            for (int index = Math.Max(0, e.RowIndex); index < end; index++)
                StyleRow(dataGridResults.Rows[index]);
        }

        internal void RefreshRowColors()
        {
            foreach (DataGridViewRow row in dataGridResults.Rows)
                StyleRow(row);
        }

        private void StyleRow(DataGridViewRow row)
        {
            if (row == null)
                return;

            row.Cells[0].Style.Font = Theme.BodyBold;
            row.Cells[0].Style.Alignment = DataGridViewContentAlignment.MiddleRight;

            ScanResult result = row.DataBoundItem as ScanResult;
            if (result == null)
                return;

            // Полный путь по наведению независимо от ширины колонки.
            if (_colPath != null && _colPath.Index >= 0 && _colPath.Index < row.Cells.Count)
                row.Cells[_colPath.Index].ToolTipText = result.Path ?? string.Empty;

            // Примечание может не влезть в ячейку — показываем его целиком в подсказке.
            if (!string.IsNullOrEmpty(result.Note) && _colNote != null &&
                _colNote.Index >= 0 && _colNote.Index < row.Cells.Count)
                row.Cells[_colNote.Index].ToolTipText = result.Note;

            switch (result.RawType)
            {
                case ScanObjectType.Malware:
                    row.Cells[0].Style.ForeColor = Theme.Danger;
                    break;
                case ScanObjectType.Infected:
                case ScanObjectType.Unsafe:
                    row.Cells[0].Style.ForeColor = Theme.IsDark ? Theme.Danger : Color.Red;
                    break;
                case ScanObjectType.Suspicious:
                    row.Cells[0].Style.ForeColor = Color.Orange;
                    break;
                case ScanObjectType.Rootkit:
                    row.Cells[0].Style.ForeColor = Theme.IsDark ? Theme.Danger : Color.DarkRed;
                    break;
                default:
                    row.Cells[0].Style.ForeColor = Theme.Text;
                    break;
            }

            DataGridViewCell actionCell = row.Cells[row.Cells.Count - 2];
            actionCell.Style.ForeColor = Theme.Text;
            switch (result.RawAction)
            {
                case ScanActionType.Cured:
                case ScanActionType.Deleted:
                case ScanActionType.Quarantine:
                case ScanActionType.Terminated:
                case ScanActionType.Disabled:
                    actionCell.Style.BackColor = Theme.IsDark ? Color.FromArgb(30, 75, 58) : Color.PaleGreen;
                    break;
                case ScanActionType.Error:
                case ScanActionType.Active:
                    actionCell.Style.BackColor = Theme.IsDark ? Color.FromArgb(99, 46, 52) : Color.LightSalmon;
                    break;
                case ScanActionType.Inaccessible:
                    actionCell.Style.BackColor = Theme.IsDark ? Color.FromArgb(85, 46, 82) : Color.FromArgb(248, 140, 248);
                    break;
                case ScanActionType.LockedByAntivirus:
                    actionCell.Style.BackColor = Theme.IsDark ? Color.FromArgb(65, 53, 98) : Color.FromArgb(206, 190, 250);
                    break;
                case ScanActionType.RebootPending:
                    actionCell.Style.BackColor = Theme.IsDark ? Color.FromArgb(88, 70, 32) : Color.Khaki;
                    break;
                default:
                    actionCell.Style.BackColor = Theme.Card;
                    break;
            }
        }

        public void Clear()
        {
            _statistics = null;
            _canceled = false;
            dataGridResults.DataSource = null;
            labelSummary.Text = L("_Results_Empty");
            labelSummary.ForeColor = Theme.Text;
            labelDetails.Text = string.Empty;
            labelEmpty.Text = L("_Results_EmptyHint");
            labelEmpty.Visible = true;
            dataGridResults.Visible = false;
            buttonReboot.Visible = false;
            SetOpenLogEnabled(Logger.HasScanLog);
            UpdateSummaryLayout();
        }

        private void SetOpenLogEnabled(bool enabled)
        {
            buttonOpenLog.Enabled = enabled;
            buttonOpenLog.Text = L(LaunchOptions.GetInstance.no_logs ? "_Results_LogDisabled" : "_Results_OpenLog");
            buttonOpenLog.BackColor = enabled ? Theme.DisabledSurface : Theme.Background;
            buttonOpenLog.ForeColor = enabled ? Theme.Text : Theme.DisabledText;
            buttonOpenLog.FlatAppearance.MouseOverBackColor = enabled ? Color.Empty : Theme.Background;
        }

        private DonateCtaOutcome _donateOutcome;

        public void ShowResults(ScanWorkflowResult result, ScanMode mode, DonateCtaOutcome donateOutcome = DonateCtaOutcome.NoFindings)
        {
            _donateOutcome = donateOutcome;
            if (result == null || result.Statistics == null)
                return;

            _scanMode = mode;
            labelTitle.Text = BuildTitle();

            _statistics = result.Statistics;
            _canceled = result.Canceled;

            List<ScanResult> items = new List<ScanResult>();
            if (result.Results != null)
            {
                foreach (ScanResult item in result.Results)
                {
                    if (item != null)
                        items.Add(item);
                }
            }

            dataGridResults.DataSource = null;
            dataGridResults.DataSource = items;
            dataGridResults.Visible = items.Count > 0;

            dataGridResults.ClearSelection();
            dataGridResults.CurrentCell = null;

            labelEmpty.Visible = items.Count == 0;
            labelEmpty.Text = L("_NoThreats");

            UpdateSummary();
            SetOpenLogEnabled(Logger.HasScanLog);
        }

        private void UpdateSummary()
        {
            ScanStatistics stats = _statistics;
            int notNeutralized = stats.Found - stats.Neutralized - stats.Skipped;

            if (_canceled)
            {
                labelSummary.Text = L("_ScanCanceled");
                labelSummary.ForeColor = Theme.Warning;
            }
            else if (LaunchOptions.GetInstance.ScanOnly)
            {
                labelSummary.Text = L("_ScanOnlyMode");
                labelSummary.ForeColor = Theme.Text;
            }
            else if (_donateOutcome == DonateCtaOutcome.RepeatedHash)
            {
                labelSummary.Text = L("_RepeatFindingsRecommendation");
                labelSummary.ForeColor = Theme.Warning;
            }
            else if (stats.Found > 0)
            {
                if (stats.Neutralized == stats.Found)
                {
                    if (stats.RebootPending > 0)
                    {
                        labelSummary.Text = L("_RebootRequired");
                        labelSummary.ForeColor = Theme.Warning;
                    }
                    else if (stats.LockedByAv > 0)
                    {
                        labelSummary.Text = L("_FinishThreatsBlockedByAV").Replace("#COUNT#", stats.LockedByAv.ToString());
                        labelSummary.ForeColor = Theme.Success;
                    }
                    else
                    {
                        labelSummary.Text = L("_FinishAllThreatsNeutralized");
                        labelSummary.ForeColor = Theme.Success;
                    }
                }
                else if (stats.Skipped > 0 && notNeutralized <= 0)
                {
                    labelSummary.Text = L("_FinishSomeThreatsSkipped").Replace("#COUNT#", stats.Skipped.ToString());
                    labelSummary.ForeColor = Theme.Warning;
                }
                else
                {
                    labelSummary.Text = L("_FinishNotAllThreatsNeutralized");
                    labelSummary.ForeColor = Theme.Danger;
                }
            }
            else
            {
                labelSummary.Text = L("_NoThreats");
                labelSummary.ForeColor = Theme.Success;
            }

            labelDetails.Text = L("_Counter_Found") + ": " + stats.Found
                + "   ·   " + L("_Counter_Neutralized") + ": " + stats.Neutralized
                + "   ·   " + L("_Counter_Suspicious") + ": " + stats.Suspicious
                + "   ·   " + L("_Elapse") + " " + stats.ElapsedTime;

            buttonReboot.Visible = !_canceled && !LaunchOptions.GetInstance.ScanOnly
                && (notNeutralized > 0 || stats.RebootPending > 0);
            UpdateSummaryLayout();
        }

        private void OpenLogFile()
        {
            string path = Logger.LogFilePath;

            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                MessageBoxCustom.Show(
                    L("_LogFileNotFound"),
                    AppConfig.GetInstance._title,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                OpenLogsFolder();
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = MSData.GetInstance.consts[MSKeys.ExplorerExe],
                    Arguments = "\"" + path + "\""
                });
            }
            catch (Exception ex)
            {
                AppConfig.GetInstance.LL.LogErrorMessage("_Error", ex);
                OpenLogsFolder();
            }
        }

        private void OpenLogsFolder()
        {
            try
            {
                string path = Logger.LogFilePath;
                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                    Process.Start(MSData.GetInstance.consts[MSKeys.ExplorerExe], "/select, \"" + path + "\"");
                else if (Directory.Exists(Logger.LogsFolder))
                    Process.Start(MSData.GetInstance.consts[MSKeys.ExplorerExe], Logger.LogsFolder);
            }
            catch (Exception ex)
            {
                AppConfig.GetInstance.LL.LogErrorMessage("_Error", ex);
            }
        }

        private void PromptReboot()
        {
            DialogResult result = MessageBoxCustom.Show(
                L("_RebootPCNowDialog"),
                AppConfig.GetInstance._title,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "shutdown",
                    Arguments = "/r /t 0",
                    UseShellExecute = false,
                    CreateNoWindow = true
                });
            }
            catch (Exception ex)
            {
                AppConfig.GetInstance.LL.LogErrorMessage("_Error", ex);
            }
        }

        public void ApplyLanguage()
        {
            labelTitle.Text = BuildTitle();

            if (_colType != null) _colType.HeaderText = L("_DataGridHeader_ObjectType");
            if (_colPath != null) _colPath.HeaderText = L("_DataGridHeader_Path");
            if (_colClass != null) _colClass.HeaderText = L("_DataGridHeader_Class");
            if (_colAction != null) _colAction.HeaderText = L("_DataGridHeader_Action");
            if (_colNote != null) _colNote.HeaderText = L("_DataGridHeader_Note");

            SetOpenLogEnabled(Logger.HasScanLog);
            buttonLogsFolder.Text = L("_ShowFolderLogs");
            buttonQuarantine.Text = L("_OpenQuarantine");
            buttonReboot.Text = L("_Results_Reboot");

            if (_statistics == null)
            {
                labelSummary.Text = L("_Results_Empty");
                labelEmpty.Text = L("_Results_EmptyHint");
                UpdateSummaryLayout();
            }
            else
            {
                UpdateSummary();
            }
        }

        private string BuildTitle()
        {
            string title = L("_Results");
            if (_scanMode.HasValue)
                title += " | " + LocalizedLogger.GetScanModeTitle(_scanMode.Value);
            return title;
        }

        private static string L(string key)
        {
            return AppConfig.GetInstance.LL.GetLocalizedString(key);
        }
    }
}
