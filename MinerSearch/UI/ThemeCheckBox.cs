using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MSearch.UI
{
    internal sealed class ThemeCheckBox : CheckBox
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            if (!Theme.IsDark)
            {
                base.OnPaint(e);
                return;
            }

            var g = e.Graphics;
            // ButtonBase reuses an opaque buffer. Paint the entire background,
            // including the caption, before drawing any transparent text.
            Color background = Parent?.BackColor ?? Theme.Card;
            using (var brush = new SolidBrush(background))
                g.FillRectangle(brush, ClientRectangle);

            int top = (Height - 13) / 2;
            Color fill = !Enabled ? Theme.DisabledBackground : Checked ? Theme.Accent : Theme.Background;
            using (var brush = new SolidBrush(fill))
                g.FillRectangle(brush, 1, top, 13, 13);
            using (var pen = new Pen(Enabled ? Theme.Muted : Theme.Border))
                g.DrawRectangle(pen, 1, top, 12, 12);
            if (Checked)
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(Enabled ? Color.White : Theme.Muted, 1.8f))
                    g.DrawLines(pen, new[] { new Point(3, top + 6), new Point(6, top + 9), new Point(11, top + 3) });
            }

            var bounds = new Rectangle(17, 0, Width - 17, Height);
            TextRenderer.DrawText(g, Text, Font, bounds, Enabled ? ForeColor : Theme.Muted,
                TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            if (Focused && ShowFocusCues)
                ControlPaint.DrawFocusRectangle(g, bounds, ForeColor, background);
        }
    }
}
