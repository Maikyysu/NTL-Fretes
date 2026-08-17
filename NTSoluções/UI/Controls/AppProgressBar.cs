using NTSoluções;
using NTSoluções.Utilitys;
using System.Drawing.Drawing2D;
using System.ComponentModel;

namespace NTSoluções.UI.Controls
{
    public class AppProgressBar : Control
    {
        private int _targetValue = 0;
        private float _animatedValue = 0;

        private System.Windows.Forms.Timer _animationTimer;
        private float _shineOffset = -0.3f;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Value
        {
            get => _targetValue;
            set
            {
                _targetValue = Math.Clamp(value, 0, 100);
                _animationTimer.Start();
            }
        }


        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color ProgressColor { get; set; } = AppColors.Light.Secondary;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]

        public Color BackgroundBarColor { get; set; } = Color.FromArgb(230, 230, 230); // fundo mais escuro


        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color BorderColor { get; set; } = Color.FromArgb(210, 210, 210);


        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int BorderRadius { get; set; } = 8;

        public AppProgressBar()
        {
            DoubleBuffered = true;
            Height = 24;

            _animationTimer = new System.Windows.Forms.Timer
            {
                Interval = 15
            };

            _animationTimer.Tick += Animate;
        }

        private void Animate(object? sender, EventArgs e)
        {
            float diff = _targetValue - _animatedValue;

            if (Math.Abs(diff) > 0.1f)
                _animatedValue += diff * 0.15f;
            else
                _animatedValue = _targetValue;

            _shineOffset += 0.015f;

            if (_shineOffset > 1.5f)
                _shineOffset = -0.5f;

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);

            using var backBrush =
                new SolidBrush(BackgroundBarColor);

            using var borderPen =
                new Pen(BorderColor);

            DrawRoundedRect(g, backBrush, rect);
            DrawRoundedBorder(g, borderPen, rect);

            int progressWidth =
                (int)(rect.Width * (_animatedValue / 100f));

            if (progressWidth <= 0)
                return;

            var progressRect =
                new Rectangle(0, 0, progressWidth, rect.Height);

            using var progBrush =
                new SolidBrush(ProgressColor);

            DrawRoundedRect(g, progBrush, progressRect);

            DrawShine(g, progressRect);
        }

        private void DrawShine(Graphics g, Rectangle bounds)
        {
            if (bounds.Width <= 0 || bounds.Height <= 0)
                return;

            using var clipPath =
                GraphicsExtensions.RoundedRect(bounds, BorderRadius);

            var state = g.Save();

            g.SetClip(clipPath);

            float shineWidth = bounds.Width * 0.4f;
            float x = bounds.Width * _shineOffset;

            var shineRect = new RectangleF(
                x,
                bounds.Y,
                shineWidth,
                bounds.Height
            );

            using var brush = new LinearGradientBrush(
                shineRect,
                Color.Transparent,
                Color.Transparent,
                LinearGradientMode.Horizontal);

            var blend = new ColorBlend
            {
                Colors = new[]
                {
                    Color.FromArgb(0, Color.White),
                    Color.FromArgb(160, Color.White),
                    Color.FromArgb(0, Color.White)
                },

                Positions = new[]
                {
                    0f,
                    0.5f,
                    1f
                }
            };

            brush.InterpolationColors = blend;

            g.FillRectangle(brush, shineRect);

            g.Restore(state);
        }

        private void DrawRoundedRect(Graphics g, Brush brush, Rectangle bounds)
        {
            using var path = GraphicsExtensions.RoundedRect(bounds, BorderRadius);
            g.FillPath(brush, path);
        }

        private void DrawRoundedBorder(Graphics g, Pen pen, Rectangle bounds)
        {
            using var path = GraphicsExtensions.RoundedRect(bounds, BorderRadius);
            g.DrawPath(pen, path);
        }
    }
}