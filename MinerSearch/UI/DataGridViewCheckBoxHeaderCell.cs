using System;
using System.Drawing;
using System.Windows.Forms;

namespace MSearch.UI
{
    public class DataGridViewCheckBoxHeaderCell : DataGridViewColumnHeaderCell
    {
        public event EventHandler CheckBoxClicked;
        private Point _location;
        private Size _size;
        private CheckState _checkState = CheckState.Unchecked;

        public CheckState CheckState
        {
            get => _checkState;
            set
            {
                if (_checkState != value)
                {
                    _checkState = value;
                    this.DataGridView?.InvalidateCell(this);
                }
            }
        }

        public void SetState(CheckState state)
        {
            _checkState = state;
            this.DataGridView?.InvalidateCell(this);
        }


        protected override void Paint(Graphics graphics, Rectangle clipBounds, Rectangle cellBounds,
                                      int rowIndex, DataGridViewElementStates dataGridViewElementState,
                                      object value, object formattedValue, string errorText,
                                      DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle,
                                      DataGridViewPaintParts paintParts)
        {
            if ((paintParts & DataGridViewPaintParts.Background) == DataGridViewPaintParts.Background)
                using (var backBrush = new SolidBrush(cellStyle.BackColor))
                    graphics.FillRectangle(backBrush, cellBounds);

            if ((paintParts & DataGridViewPaintParts.Border) == DataGridViewPaintParts.Border)
                PaintBorder(graphics, clipBounds, cellBounds, cellStyle, advancedBorderStyle);

            int checkboxSize = DataGridView != null ? DataGridView.LogicalToDeviceUnits(14) : 14;
            int checkboxOffset = DataGridView != null ? DataGridView.LogicalToDeviceUnits(4) : 4;
            _size = new Size(checkboxSize, checkboxSize);
            _location = new Point(
                cellBounds.X + checkboxOffset,
                cellBounds.Y + (cellBounds.Height / 2) - (_size.Height / 2)
            );
            Rectangle checkboxRect = new Rectangle(_location, _size);

            ButtonState state = ButtonState.Normal;
            if (_checkState == CheckState.Checked)
                state |= ButtonState.Checked;
            else if (_checkState == CheckState.Indeterminate)
                state |= ButtonState.Inactive;

            if (Theme.IsDark)
            {
                using (var fill = new SolidBrush(_checkState == CheckState.Unchecked ? Theme.Card : Theme.Accent))
                using (var outline = new Pen(Theme.Muted))
                {
                    graphics.FillRectangle(fill, checkboxRect);
                    graphics.DrawRectangle(outline, checkboxRect);
                }
                if (_checkState == CheckState.Checked)
                {
                    using (var pen = new Pen(Color.White, Math.Max(2f, _size.Width / 7f)))
                        graphics.DrawLines(pen, new[] {
                            new Point(_location.X + _size.Width * 3 / 14, _location.Y + _size.Height * 7 / 14),
                            new Point(_location.X + _size.Width * 6 / 14, _location.Y + _size.Height * 10 / 14),
                            new Point(_location.X + _size.Width * 11 / 14, _location.Y + _size.Height * 4 / 14)
                        });
                }
            }
            else
                ControlPaint.DrawCheckBox(graphics, checkboxRect, state);

            if (_checkState == CheckState.Indeterminate)
            {
                int innerInset = DataGridView != null ? DataGridView.LogicalToDeviceUnits(4) : 4;
                Rectangle inner = Rectangle.Inflate(checkboxRect, -innerInset, -innerInset);
                graphics.FillRectangle(Theme.IsDark ? Brushes.White : Brushes.Gray, inner);
            }

            // Draw text manually to avoid overlap
            if ((paintParts & DataGridViewPaintParts.ContentForeground) == DataGridViewPaintParts.ContentForeground)
            {
                string headerText = this.Value?.ToString() ?? string.Empty;
                int spacing = DataGridView != null ? DataGridView.LogicalToDeviceUnits(4) : 4;
                using (Brush textBrush = new SolidBrush(cellStyle.ForeColor))
                {
                    Rectangle textRect = new Rectangle(
                        _location.X + _size.Width + spacing,
                        cellBounds.Y,
                        cellBounds.Width - (_size.Width + spacing * 2),
                        cellBounds.Height
                    );

                    using (StringFormat sf = new StringFormat
                    {
                        LineAlignment = StringAlignment.Center,
                        Alignment = StringAlignment.Near
                    })
                        graphics.DrawString(headerText, cellStyle.Font, textBrush, textRect, sf);
                }
            }
        }

        protected override void OnMouseClick(DataGridViewCellMouseEventArgs e)
        {
            Rectangle checkBoxRect = new Rectangle(_location, _size);

            if (checkBoxRect.Contains(e.Location))
            {
                if (_checkState == CheckState.Unchecked)
                    _checkState = CheckState.Checked;
                else if (_checkState == CheckState.Checked)
                    _checkState = CheckState.Unchecked;
                else if (_checkState == CheckState.Indeterminate)
                    _checkState = CheckState.Checked;

                CheckBoxClicked?.Invoke(this, EventArgs.Empty);
                this.DataGridView?.InvalidateCell(this);
            }

            base.OnMouseClick(e);
        }
    }

}
