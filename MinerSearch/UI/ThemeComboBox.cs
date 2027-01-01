using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MSearch.UI
{
    internal sealed class ThemeComboBox : ComboBox
    {
        private bool _hovered;

        internal void ApplyTheme()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer, Theme.IsDark);
            Invalidate();
        }

        protected override void OnSelectedIndexChanged(EventArgs e)
        {
            base.OnSelectedIndexChanged(e);
            Invalidate();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _hovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hovered = false;
            Invalidate();
        }

        protected override void OnDropDownClosed(EventArgs e)
        {
            base.OnDropDownClosed(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (!GetStyle(ControlStyles.UserPaint))
            {
                base.OnPaint(e);
                return;
            }

            int width = SystemInformation.VerticalScrollBarWidth + 2;
            int x = ClientSize.Width - width;
            int y = ClientSize.Height / 2;
            if (x < 6 || y < 3)
                return;

            // WinForms owns the paint context, including during handle recreation.
            Graphics g = e.Graphics;
            g.Clear(BackColor);
            Color text = Enabled ? ForeColor : Theme.Muted;
            TextRenderer.DrawText(g, GetItemText(SelectedItem), Font,
                new Rectangle(4, 0, x - 5, ClientSize.Height), text,
                TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);

            bool active = Enabled && (_hovered || DroppedDown);
            if (active)
                using (var fill = new SolidBrush(Theme.Track))
                    g.FillRectangle(fill, x, 0, width, ClientSize.Height);

            using (var frame = new Pen(Focused || active ? Theme.Accent : Theme.Border))
                g.DrawRectangle(frame, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);

            g.SmoothingMode = SmoothingMode.AntiAlias;
            int center = x + width / 2;
            using (var arrow = new Pen(text, 1.5f))
                g.DrawLines(arrow, new[] {
                    new Point(center - 4, y - 2),
                    new Point(center, y + 2),
                    new Point(center + 4, y - 2)
                });
        }
    }
}
