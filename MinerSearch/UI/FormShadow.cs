using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace MSearch
{
    public class FormShadow : Form
    {
        private const int WM_NCLBUTTONDBLCLK = 0x0083;

        // DWM properties
        private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
        private const int DWMWA_BORDER_COLOR = 34;
        private const int DWMWA_CAPTION_COLOR = 35;
        private const int DWMWCP_ROUND = 2;
        private const int DWMWA_COLOR_NONE = unchecked((int)0xFFFFFFFE);

        [DllImport("dwmapi.dll")]
        public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
        [DllImport("dwmapi.dll")]
        public static extern int DwmIsCompositionEnabled(ref int pfEnabled);

        public struct MARGINS
        {
            public int leftWidth;
            public int rightWidth;
            public int topHeight;
            public int bottomHeight;
        }

        private const int SHADOW_SIZE = 8;
        private const int SHADOW_EXTRA = 16; // запас для размытия верхней тени
        private const int CORNER_RADIUS = 8;

        private readonly static int[] _captionColors = { 45, 85, 205 }; // RoyalBlue

        private readonly static Color _shadowTopStart = Color.FromArgb(50, 0, 0, 0);
        private readonly static Color _shadowTopEnd = Color.FromArgb(0, 0, 0, 0);
        private readonly static Color _shadowBottomStart = Color.FromArgb(50, 0, 0, 0);
        private readonly static Color _shadowBottomEnd = Color.FromArgb(0, 0, 0, 0);
        private readonly static Color _shadowLeftStart = Color.FromArgb(50, 0, 0, 0);
        private readonly static Color _shadowLeftEnd = Color.FromArgb(0, 0, 0, 0);
        private readonly static Color _shadowRightStart = Color.FromArgb(50, 0, 0, 0);
        private readonly static Color _shadowRightEnd = Color.FromArgb(0, 0, 0, 0);
        private readonly static Color _cornerShadowStart = Color.FromArgb(45, 0, 0, 0);
        private readonly static Color _cornerShadowEnd = Color.FromArgb(0, 0, 0, 0);

        private bool _isCompositionEnabled = false;

        private Bitmap _cachedBitmap;
        private int _cachedW;
        private int _cachedH;

        private GraphicsPath _cachedPath;
        private int _cachedPathW;
        private int _cachedPathH;
        private int _cachedPathRadius;

        public FormShadow()
        {
            FormBorderStyle = FormBorderStyle.None;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            ResizeRedraw = true;
        }

        ~FormShadow()
        {
            _cachedBitmap?.Dispose();
            _cachedPath?.Dispose();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            _isCompositionEnabled = IsCompositionEnabled();

            if (_isCompositionEnabled)
            {
                int preference = DWMWCP_ROUND;
                DwmSetWindowAttribute(Handle, DWMWA_WINDOW_CORNER_PREFERENCE, ref preference, sizeof(int));

                int captionColor = ColorTranslator.ToWin32(Color.FromArgb(_captionColors[0], _captionColors[1], _captionColors[2]));
                DwmSetWindowAttribute(Handle, DWMWA_CAPTION_COLOR, ref captionColor, sizeof(int));

                // Рамку DWM не рисуем: системная тень окна от этого не зависит.
                int borderColor = DWMWA_COLOR_NONE;
                DwmSetWindowAttribute(Handle, DWMWA_BORDER_COLOR, ref borderColor, sizeof(int));
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            InvalidateCache();
        }

        protected override void OnBackColorChanged(EventArgs e)
        {
            base.OnBackColorChanged(e);
            _cachedW = 0;
            InvalidateCache();
        }

        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            base.OnDpiChanged(e);
            InvalidateCache();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (_isCompositionEnabled && _cachedBitmap != null)
                e.Graphics.DrawImageUnscaled(_cachedBitmap, 0, 0);

            base.OnPaint(e);
        }

        private void InvalidateCache()
        {
            int w = ClientSize.Width;
            int h = ClientSize.Height;

            if (w <= 0 || h <= 0) return;

            if (_cachedBitmap != null && _cachedW == w && _cachedH == h)
                return;

            _cachedBitmap?.Dispose();

            _cachedBitmap = new Bitmap(w, h, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);

            using (var g = Graphics.FromImage(_cachedBitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBilinear;

                DrawShadow(g, w, h);
                DrawBackground(g, w, h);
            }

            _cachedW = w;
            _cachedH = h;
        }

        private void DrawShadow(Graphics g, int w, int h)
        {
            int shadowSize = LogicalToDeviceUnits(SHADOW_SIZE);
            int shadowExtra = LogicalToDeviceUnits(SHADOW_EXTRA);
            int cornerRadius = LogicalToDeviceUnits(CORNER_RADIUS);

            using (var brush = new LinearGradientBrush(new Point(0, 0), new Point(0, shadowSize + shadowExtra),
                _shadowTopStart, _shadowTopEnd))
                g.FillRectangle(brush, 0, 0, w, shadowSize + shadowExtra);

            using (var brush = new LinearGradientBrush(new Point(0, h - shadowSize), new Point(0, h),
                _shadowBottomEnd, _shadowBottomStart))
                g.FillRectangle(brush, 0, h - shadowSize, w, shadowSize);

            using (var brush = new LinearGradientBrush(new Point(0, 0), new Point(shadowSize, 0),
                _shadowLeftStart, _shadowLeftEnd))
                g.FillRectangle(brush, 0, 0, shadowSize, h);

            using (var brush = new LinearGradientBrush(new Point(w - shadowSize, 0), new Point(w, 0),
                _shadowRightEnd, _shadowRightStart))
                g.FillRectangle(brush, w - shadowSize, 0, shadowSize, h);

            int cr2 = cornerRadius * 2;
            using (var brush = new LinearGradientBrush(new Point(0, 0), new Point(cornerRadius, cornerRadius),
                _cornerShadowStart, _cornerShadowEnd))
            {
                g.FillEllipse(brush, 0, 0, cr2, cr2);
                g.FillEllipse(brush, w - cr2, 0, cr2, cr2);
                g.FillEllipse(brush, 0, h - cr2, cr2, cr2);
                g.FillEllipse(brush, w - cr2, h - cr2, cr2, cr2);
            }
        }

        private void DrawBackground(Graphics g, int w, int h)
        {
            var path = GetRoundedRectPath(w, h);
            using (var brush = new SolidBrush(BackColor))
                g.FillPath(brush, path);
        }

        private GraphicsPath GetRoundedRectPath(int w, int h)
        {
            int radius = LogicalToDeviceUnits(CORNER_RADIUS);
            if (_cachedPath != null && _cachedPathW == w && _cachedPathH == h && _cachedPathRadius == radius)
                return _cachedPath;

            _cachedPath?.Dispose();
            _cachedPath = CreateRoundedRectPath(0, 0, w, h, radius);
            _cachedPathW = w;
            _cachedPathH = h;
            _cachedPathRadius = radius;
            return _cachedPath;
        }

        static GraphicsPath CreateRoundedRectPath(int x, int y, int width, int height, int radius)
        {
            var path = new GraphicsPath();
            path.AddArc(x, y, radius * 2, radius * 2, 180, 90);
            path.AddArc(x + width - radius * 2, y, radius * 2, radius * 2, 270, 90);
            path.AddArc(x + width - radius * 2, y + height - radius * 2, radius * 2, radius * 2, 0, 90);
            path.AddArc(x, y + height - radius * 2, radius * 2, radius * 2, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_NCLBUTTONDBLCLK)
            {
                m.Result = IntPtr.Zero;
                return;
            }

            base.WndProc(ref m);
        }

        private bool IsCompositionEnabled()
        {
            if (Environment.OSVersion.Version.Major < 6) return false;
            int enabled = 0;
            try
            {
                DwmIsCompositionEnabled(ref enabled);
            }
            catch
            {
                return false;
            }
            return enabled == 1;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _cachedBitmap?.Dispose();
                _cachedPath?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
