using System.Drawing;

namespace MSearch.UI
{
    /// <summary>
    /// GUI palette and base style elements.
    /// </summary>
    internal static class Theme
    {
        public static readonly Color Background = Color.FromArgb(244, 246, 249);
        public static readonly Color Sidebar = Color.FromArgb(26, 32, 44);
        public static readonly Color SidebarActive = Color.FromArgb(45, 108, 223);
        public static readonly Color SidebarHover = Color.FromArgb(38, 46, 61);
        public static readonly Color SidebarText = Color.FromArgb(198, 204, 214);
        public static readonly Color DisabledSidebarText = Color.FromArgb(124, 134, 150);

        public static readonly Color DisabledText = Color.FromArgb(112, 120, 132);
        public static readonly Color DisabledSurface = Color.FromArgb(224, 228, 234);
        public static readonly Color Border = Color.FromArgb(224, 228, 234);
        public static readonly Color Text = Color.FromArgb(31, 36, 45);
        public static readonly Color Muted = Color.FromArgb(112, 120, 132);
        public static readonly Color Accent = Color.FromArgb(45, 108, 223);
        public static readonly Color AccentHover = Color.FromArgb(36, 92, 194);
        public static readonly Color Success = Color.FromArgb(24, 128, 76);
        public static readonly Color Warning = Color.FromArgb(176, 118, 8);
        public static readonly Color Danger = Color.FromArgb(192, 48, 48);
        public static readonly Color Track = Color.FromArgb(230, 234, 240);

        public static readonly Font Body = new Font("Segoe UI", 10F);
        public static readonly Font BodyBold = new Font("Segoe UI", 10F, FontStyle.Bold);
    }
}
