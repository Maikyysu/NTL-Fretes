using NTSoluções;
using NTSoluções.Utilitys;
using System.Drawing.Drawing2D;
using System.ComponentModel;

namespace NTSoluções.UI.Controls
{
    public class AppButton : Button
    {
        private bool _isHovered;
        private bool _isPressed;

        private int _cornerRadius = 16;

        // Progresso das animações
        private float _hoverProgress = 0f;   // 0 → 1
        private float _pressProgress = 0f;

        private System.Windows.Forms.Timer _animationTimer;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int CornerRadius
        {
            get => _cornerRadius;
            set
            {
                _cornerRadius = value;
                Invalidate();
            }
        }

        private AppButtonVariant _variant = AppButtonVariant.Primary;


        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public AppButtonVariant Variant
        {
            get => _variant;
            set
            {
                _variant = value;
                Invalidate();
            }
        }

        private float _borderSize = 1f;
        private Color _borderColor = Color.FromArgb(40, 0, 0, 0);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float BorderSize
        {
            get => _borderSize;
            set
            {
                _borderSize = Math.Max(0, value);
                Invalidate();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color BorderColor
        {
            get => _borderColor;
            set
            {
                _borderColor = value;
                Invalidate();
            }
        }

        public AppButton()
        {
            AutoSize = false;

            Height = 40;
            Width = 180;

            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;

            Font = new Font("Segoe UI", 10, FontStyle.Bold);
            Cursor = Cursors.Hand;

            ConfigureAnimation();

            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw,
                true);

            UseVisualStyleBackColor = false;

        }

        #region Mouse States

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _isHovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _isHovered = false;
            _isPressed = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);
            _isPressed = true;
            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            base.OnMouseUp(mevent);
            _isPressed = false;
            Invalidate();
        }

        #endregion

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent?.BackColor ?? BackColor);

            var rect = ClientRectangle;
            rect.Inflate(-1, -1);

            var colors = GetVariantColors();
            Color baseColor = colors.Back;
            Color textColor = colors.Text;

            baseColor = GraphicsExtensions.Lerp(
                baseColor,
                GraphicsExtensions.Adjust(baseColor, -0.20f),
                _hoverProgress);

            baseColor = GraphicsExtensions.Lerp(
                baseColor,
                GraphicsExtensions.Adjust(baseColor, 0.20f),
                _pressProgress);

            using var brush = new SolidBrush(baseColor);

            if (CornerRadius <= 0)
            {
                e.Graphics.SmoothingMode = SmoothingMode.None;

                e.Graphics.FillRectangle(brush, rect);

                if (BorderSize > 0)
                {
                    using var borderPen = new Pen(BorderColor, BorderSize);
                    e.Graphics.DrawRectangle(borderPen, rect);
                }

                DrawText(e.Graphics, rect, textColor);
                return;
            }

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using var path = GraphicsExtensions.RoundedRect(rect, CornerRadius);

            e.Graphics.FillPath(brush, path);

            if (BorderSize > 0)
            {
                using var borderPen = new Pen(BorderColor, BorderSize);
                e.Graphics.DrawPath(borderPen, path);
            }

            DrawText(e.Graphics, rect, textColor);
        }

        protected virtual void DrawText(Graphics g, Rectangle rect, Color textColor)
        {
            TextRenderer.DrawText(
                g,
                Text,
                Font,
                rect,
                textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        protected virtual (Color Back, Color Text) GetVariantColors()
        {
            return Variant switch
            {
                AppButtonVariant.Primary =>
                    (AppColors.LightGreen, AppColors.Light.TextPrimary),

                AppButtonVariant.Secondary =>
                    (Color.Gainsboro, Color.Black),

                AppButtonVariant.Danger =>
                    (AppColors.RedDebit, Color.White),

                _ =>
                    (AppColors.Light.Secondary, AppColors.Light.TextPrimary)
            };
        }

        private void ConfigureAnimation()
        {
            _animationTimer = new System.Windows.Forms.Timer();
            _animationTimer.Interval = 15; // ~60 FPS
            _animationTimer.Tick += AnimationTick;
            _animationTimer.Start();
        }

        private void AnimationTick(object? sender, EventArgs e)
        {
            float speed = 0.1f;
            float clickspeed = 0.3f;

            if (_isHovered)
                _hoverProgress = Math.Min(1f, _hoverProgress + speed);
            else
                _hoverProgress = Math.Max(0f, _hoverProgress - speed);

            if (_isPressed)
                _pressProgress = Math.Min(1f, _pressProgress + clickspeed);
            else
                _pressProgress = Math.Max(0f, _pressProgress - clickspeed);

            Invalidate();
        }

    }

    public class AppButtonSmall : AppButton
    {
        public AppButtonSmall()
        {
            Height = 25;
            Width = 140;
            Font = new Font("Segoe UI", 9, FontStyle.Bold);
            CornerRadius = 12;
        }
    }

    public class SideMenuButton : AppButton
    {
        public SideMenuButton()
        {
            TextAlign = ContentAlignment.MiddleLeft;
            Padding = new Padding(12, 0, 0, 0);
            Margin = new Padding(0, 0, 0, 6);

            Width = 200;
            Height = 40;

            TabStop = false;

            CornerRadius = 4;
        }

        protected override void DrawText(Graphics g, Rectangle rect, Color textColor)
        {
            TextRenderer.DrawText(
                g,
                Text,
                Font,
                rect,
                textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
        }

        public class SquareButton : AppButton
        {
            public SquareButton()
            {
                Dock = DockStyle.Fill;

                Margin = Padding.Empty;
                Padding = Padding.Empty;

                Height = 48;
                Width = 120;

                CornerRadius = 0;
                BorderSize = 0;

                TabStop = false;

                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                TextAlign = ContentAlignment.MiddleCenter;
            }

            protected override void DrawText(Graphics g, Rectangle rect, Color textColor)
            {
                TextRenderer.DrawText(
                    g,
                    Text,
                    Font,
                    rect,
                    textColor,
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter |
                    TextFormatFlags.EndEllipsis);
            }
        }
    }
}
