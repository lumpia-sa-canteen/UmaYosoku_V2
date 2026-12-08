using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using System.ComponentModel;

namespace UmaYosoku_V2.HOMESCREEN
{
    public class MenuButton : Control
    {
        private bool _hover;
        private float _scale = 1f;
        private readonly System.Windows.Forms.Timer _timer = new() { Interval = 15 };
        private readonly Stopwatch _watch = new();
        private const int PopDuration = 220; // ms

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color NormalColor { get; set; } = Color.FromArgb(30, 30, 30);

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color HoverColor { get; set; } = Color.FromArgb(214, 51, 132);

        // fires when the pop animation is done (use this for Exit)
        public event EventHandler? PopFinished;

        public MenuButton()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            _timer.Tick += OnTimerTick;
        }

        private static StringFormat MakeFormat() => new(StringFormat.GenericTypographic)
        {
            Alignment = StringAlignment.Near,
            LineAlignment = StringAlignment.Center,
            FormatFlags = StringFormatFlags.NoWrap | StringFormatFlags.MeasureTrailingSpaces
        };

        private void UpdateSize()
        {
            if (string.IsNullOrEmpty(Text)) return;
            using var g = CreateGraphics();
            using var sf = MakeFormat();
            SizeF s = g.MeasureString(Text, Font, int.MaxValue, sf);
            // extra room so the pop animation doesn't get clipped
            Size = new Size((int)(s.Width * 1.3f) + 10, (int)(s.Height * 1.4f));
        }

        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); UpdateSize(); }
        protected override void OnFontChanged(EventArgs e) { base.OnFontChanged(e); UpdateSize(); }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            _watch.Restart();
            _timer.Start();
        }

        private void OnTimerTick(object? sender, EventArgs e)
        {
            float t = Math.Min(1f, _watch.ElapsedMilliseconds / (float)PopDuration);
            _scale = 1f + 0.25f * (float)Math.Sin(Math.PI * t); // grows then returns
            Invalidate();
            if (t >= 1f)
            {
                _timer.Stop();
                _scale = 1f;
                Invalidate();
                PopFinished?.Invoke(this, EventArgs.Empty);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            // scale from the left-middle so it pops outward without moving
            g.TranslateTransform(0, Height / 2f);
            g.ScaleTransform(_scale, _scale);
            g.TranslateTransform(0, -Height / 2f);

            using var brush = new SolidBrush(_hover ? HoverColor : NormalColor);
            using var sf = MakeFormat();
            g.DrawString(Text, Font, brush, new RectangleF(0, 0, Width, Height), sf);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _timer.Dispose();
            base.Dispose(disposing);
        }
    }
}