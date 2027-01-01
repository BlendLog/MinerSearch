using System;
using System.Drawing;
using System.Windows.Forms;

namespace MSearch.UI
{
    internal sealed class AccentProgressBar : Control
    {
        private ProgressBarStyle _style = ProgressBarStyle.Blocks;
        private int _value;
        private int _marqueeAnimationSpeed = 30;
        private int _marqueeOffset;
        private readonly Timer _marqueeTimer;

        public AccentProgressBar()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            TabStop = false;
            _marqueeTimer = new Timer { Interval = 30 };
            _marqueeTimer.Tick += MarqueeTimer_Tick;
        }

        public int Value
        {
            get { return _value; }
            set
            {
                int clamped = Math.Max(0, Math.Min(100, value));
                if (_value == clamped)
                    return;

                _value = clamped;
                Invalidate();
            }
        }

        public ProgressBarStyle Style
        {
            get { return _style; }
            set
            {
                if (_style == value)
                    return;

                _style = value;
                UpdateMarqueeTimer();
                Invalidate();
            }
        }

        public int MarqueeAnimationSpeed
        {
            get { return _marqueeAnimationSpeed; }
            set
            {
                _marqueeAnimationSpeed = Math.Max(0, value);
                _marqueeTimer.Interval = Math.Max(10, _marqueeAnimationSpeed);
                UpdateMarqueeTimer();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Rectangle track = ClientRectangle;
            if (track.Width <= 0 || track.Height <= 0)
                return;

            using (var brush = new SolidBrush(Theme.Track))
                e.Graphics.FillRectangle(brush, track);

            using (var brush = new SolidBrush(Theme.Accent))
            {
                if (_style == ProgressBarStyle.Marquee)
                {
                    if (_marqueeAnimationSpeed <= 0)
                        return;

                    int segment = Math.Max(LogicalToDeviceUnits(40), track.Width / 4);
                    int span = track.Width + segment;
                    int x = (_marqueeOffset % span) - segment;
                    e.Graphics.FillRectangle(brush, x, 0, segment, track.Height);
                }
                else if (_value > 0)
                {
                    int width = (int)Math.Round(track.Width * (_value / 100.0));
                    e.Graphics.FillRectangle(brush, 0, 0, width, track.Height);
                }
            }
        }

        private void MarqueeTimer_Tick(object sender, EventArgs e)
        {
            if (_style != ProgressBarStyle.Marquee || _marqueeAnimationSpeed <= 0 || !Visible)
            {
                UpdateMarqueeTimer();
                return;
            }

            _marqueeOffset += Math.Max(4, LogicalToDeviceUnits(6));
            Invalidate();
        }

        private void UpdateMarqueeTimer()
        {
            bool run = _style == ProgressBarStyle.Marquee &&
                       _marqueeAnimationSpeed > 0 &&
                       Visible && Enabled;

            if (run)
            {
                if (!_marqueeTimer.Enabled)
                {
                    _marqueeOffset = 0;
                    _marqueeTimer.Start();
                }
            }
            else if (_marqueeTimer.Enabled)
            {
                _marqueeTimer.Stop();
            }
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            UpdateMarqueeTimer();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            UpdateMarqueeTimer();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _marqueeTimer.Dispose();
            base.Dispose(disposing);
        }
    }
}
