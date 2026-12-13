using Microsoft.Win32;
using MSearch.Core;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace MSearch.UI
{
    internal enum ThemeMode { System = 0, Light = 1, Dark = 2 }

    /// <summary>
    /// GUI palette and base style elements.
    /// </summary>
    internal static class Theme
    {
        private const string ModeValue = "ThemeMode";
        public static ThemeMode Mode { get; private set; } = LoadMode();
        public static bool IsDark { get; private set; } = ResolveDark();

        private static ThemeMode LoadMode()
        {
            int value = AppConfig.ReadDword(Registry.CurrentUser, AppConfig.GetInstance.RegistryPathMain, ModeValue);
            return value == 1 || value == 2 ? (ThemeMode)value : ThemeMode.System;
        }

        public static void SetMode(ThemeMode mode)
        {
            Mode = mode;
            IsDark = ResolveDark();
            AppConfig.WriteDword(Registry.CurrentUser, AppConfig.GetInstance.RegistryPathMain, ModeValue, (int)mode);
        }

        private static bool ResolveDark()
        {
            if (Mode != ThemeMode.System)
                return Mode == ThemeMode.Dark;

            return AppConfig.ReadDword(Registry.CurrentUser,
                @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "AppsUseLightTheme") == 0;
        }

        public static bool RefreshSystemTheme()
        {
            bool dark = ResolveDark();
            if (IsDark == dark)
                return false;
            IsDark = dark;
            return true;
        }

        // The designer stores the light palette. Keep each pair reversible so
        // switching themes preserves control state and custom status colors.
        private struct ColorPair
        {
            public readonly Color Light;
            public readonly Color Dark;
            public Color Current => IsDark ? Dark : Light;

            public ColorPair(Color light, Color dark)
            {
                Light = light;
                Dark = dark;
            }
        }

        private static readonly ColorPair Canvas = new ColorPair(Color.FromArgb(244, 246, 249), Color.FromArgb(17, 22, 31));
        private static readonly ColorPair Surface = new ColorPair(Color.White, Color.FromArgb(34, 41, 54));
        private static readonly ColorPair PrimaryText = new ColorPair(Color.FromArgb(31, 36, 45), Color.FromArgb(240, 243, 249));
        private static readonly ColorPair Hint = new ColorPair(Color.FromArgb(112, 120, 132), Color.FromArgb(177, 188, 206));
        private static readonly ColorPair Error = new ColorPair(Color.FromArgb(192, 48, 48), Color.FromArgb(255, 131, 131));
        private static readonly ColorPair Positive = new ColorPair(Color.FromArgb(24, 128, 76), Color.FromArgb(113, 219, 164));
        private static readonly ColorPair Caution = new ColorPair(Color.FromArgb(176, 118, 8), Color.FromArgb(255, 202, 105));
        private static readonly ColorPair Line = new ColorPair(Color.FromArgb(224, 228, 234), Color.FromArgb(65, 77, 95));
        private static readonly ColorPair Header = new ColorPair(Color.FromArgb(248, 249, 251), Color.FromArgb(42, 51, 67));
        public static Color Background => Canvas.Current;
        public static readonly Color Sidebar = Color.FromArgb(26, 32, 44);
        public static readonly Color SidebarActive = Color.FromArgb(45, 108, 223);
        public static readonly Color SidebarHover = Color.FromArgb(38, 46, 61);
        public static readonly Color SidebarText = Color.FromArgb(198, 204, 214);

        public static Color Card => Surface.Current;
        public static Color Border => Line.Current;
        public static Color DialogBorder => IsDark ? Border : Color.FromArgb(160, 167, 178);
        public static Color Text => PrimaryText.Current;
        public static Color Muted => Hint.Current;
        public static readonly Color Accent = Color.FromArgb(45, 108, 223);
        public static readonly Color AccentHover = Color.FromArgb(36, 92, 194);
        public static Color Success => Positive.Current;
        public static Color Warning => Caution.Current;
        public static Color Danger => Error.Current;
        public static Color DisabledBackground => IsDark ? Color.FromArgb(53, 63, 81) : Color.Gray;
        public static Color DisabledText => IsDark ? Muted : Color.DarkGray;
        public static Color Track => IsDark ? Color.FromArgb(51, 62, 80) : Color.FromArgb(230, 234, 240);

        private static readonly ColorPair[] Backgrounds = {
            Canvas, Surface, Line, Header,
            new ColorPair(Color.FromArgb(228, 232, 238), Color.FromArgb(55, 66, 83)),
            new ColorPair(Color.FromArgb(240, 242, 246), Color.FromArgb(49, 59, 76)),
            new ColorPair(Color.FromArgb(235, 239, 245), Color.FromArgb(57, 69, 89)),
            new ColorPair(Color.FromArgb(226, 231, 239), Color.FromArgb(74, 88, 110)),
            new ColorPair(Color.FromArgb(214, 221, 231), Color.FromArgb(45, 54, 72))
        };
        private static readonly ColorPair[] Foregrounds = {
            PrimaryText, Hint, Error, Positive, Caution, new ColorPair(Sidebar, Color.FromArgb(230, 235, 245))
        };

        private static Color Map(Color value, ColorPair[] palette)
        {
            foreach (ColorPair pair in palette)
                if (value == pair.Light || value == pair.Dark)
                    return pair.Current;
            return value;
        }

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
        private static extern int SetWindowTheme(System.IntPtr handle, string appName, string subIdList);

        private static void StyleScrollBar(object sender, System.EventArgs e)
        {
            // Windows versions without a dark Explorer style keep the native fallback.
            SetWindowTheme(((Control)sender).Handle, IsDark ? "DarkMode_Explorer" : null, null);
        }

        private static void ApplyScrollBars(Control control)
        {
            control.HandleCreated -= StyleScrollBar;
            control.HandleCreated += StyleScrollBar;
            if (control.IsHandleCreated)
                StyleScrollBar(control, System.EventArgs.Empty);
        }

        public static void Apply(Control control)
        {
            if (control is RichTextBox || control is ScrollableControl scrollable && scrollable.AutoScroll)
                ApplyScrollBars(control);

            if (control is DataGridView grid)
            {
                // Native header rendering ignores ColumnHeadersDefaultCellStyle.
                grid.EnableHeadersVisualStyles = !IsDark;
                grid.ColumnHeadersBorderStyle = IsDark
                    ? DataGridViewHeaderBorderStyle.Single : DataGridViewHeaderBorderStyle.Raised;
                grid.BackgroundColor = grid.DefaultCellStyle.BackColor = Card;
                grid.DefaultCellStyle.ForeColor = Text;
                grid.DefaultCellStyle.SelectionBackColor = IsDark ? Color.FromArgb(49, 78, 124) : Color.FromArgb(232, 240, 254);
                grid.DefaultCellStyle.SelectionForeColor = Text;
                grid.GridColor = IsDark ? Border : Color.FromArgb(236, 239, 243);
                var header = grid.ColumnHeadersDefaultCellStyle;
                header.SelectionBackColor = header.BackColor = Header.Current;
                header.SelectionForeColor = header.ForeColor = IsDark ? Text : Muted;
                foreach (Control child in grid.Controls)
                    if (child is ScrollBar)
                        ApplyScrollBars(child);
                grid.Invalidate();
                return;
            }

            if (control is TextBoxBase || control is NumericUpDown || control is ComboBox)
            {
                control.BackColor = Card;
                control.ForeColor = Text;
                if (control is ThemeComboBox themed)
                    themed.ApplyTheme();
                else if (control is ComboBox combo)
                    combo.FlatStyle = IsDark ? FlatStyle.Flat : FlatStyle.Standard;
                return;
            }

            Color back = Map(control.BackColor, Backgrounds);
            Color fore = Map(control.ForeColor, Foregrounds);
            if (control.BackColor != back) control.BackColor = back;
            if (control.ForeColor != fore) control.ForeColor = fore;

            if (control is ToggleSwitch toggle)
                toggle.OffBackColor = IsDark ? Color.FromArgb(102, 116, 139) : Sidebar;
            if (control is LinkLabel link)
                link.VisitedLinkColor = link.ActiveLinkColor = link.LinkColor =
                    IsDark ? Color.FromArgb(130, 184, 255) : Accent;
            if (control is Button button)
            {
                var flat = button.FlatAppearance;
                flat.MouseOverBackColor = Map(flat.MouseOverBackColor, Backgrounds);
                flat.MouseDownBackColor = Map(flat.MouseDownBackColor, Backgrounds);
                flat.BorderColor = Map(flat.BorderColor, Backgrounds);
            }

            foreach (Control child in control.Controls)
                Apply(child);
            control.Invalidate();
        }

        public static readonly Font H1 = new Font("Segoe UI", 18F, FontStyle.Bold);
        public static readonly Font H2 = new Font("Segoe UI", 13F, FontStyle.Bold);
        public static readonly Font Body = new Font("Segoe UI", 10F);
        public static readonly Font BodyBold = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static readonly Font Small = new Font("Segoe UI", 9F);
        public static readonly Font Metric = new Font("Segoe UI", 20F, FontStyle.Bold);

        public static Label Label(string text, Font font, Color color)
        {
            return new Label
            {
                Text = text,
                Font = font,
                ForeColor = color,
                AutoSize = true,
                BackColor = Color.Transparent
            };
        }

        public static RoundButton PrimaryButton(string text)
        {
            RoundButton button = new RoundButton
            {
                Text = text,
                Font = BodyBold,
                ForeColor = Color.White,
                BackColor = Accent,
                Height = 38,
                Width = 160,
                Cursor = Cursors.Hand,
                CornerRadius = 6
            };
            return button;
        }

        public static RoundButton SecondaryButton(string text)
        {
            RoundButton button = new RoundButton
            {
                Text = text,
                Font = Body,
                ForeColor = Text,
                BackColor = Card,
                Height = 38,
                Width = 160,
                Cursor = Cursors.Hand,
                CornerRadius = 6,
                FlatStyle = FlatStyle.Flat
            };
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = Border;
            return button;
        }

        /// <summary>
        /// White card with a one-pixel border.
        /// </summary>
        public static Panel CardPanel()
        {
            Panel panel = new Panel
            {
                BackColor = Card,
                Padding = new Padding(18)
            };
            panel.Paint += delegate (object sender, PaintEventArgs e)
            {
                using (Pen pen = new Pen(Border))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
                }
            };
            return panel;
        }
    }
}
