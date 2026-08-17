using NTSoluções.Utilitys;
using System.Drawing.Drawing2D;
using System.ComponentModel;

namespace NTSoluções.UI.Controls
{
    public class RoundedSurfacePanel : Panel
    {

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int CornerRadius { get; set; } = 18;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color SurfaceColor { get; set; } = Color.White;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color BorderColor { get; set; } = Color.Gainsboro;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float BorderSize { get; set; } = 1f;


        public RoundedSurfacePanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;

            Margin = Padding.Empty;
            Padding = Padding.Empty;

            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw,
                true);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Color parentBack = Parent?.BackColor ?? BackColor;

            using var brush = new SolidBrush(parentBack);
            e.Graphics.FillRectangle(brush, ClientRectangle);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);

            using var path = GraphicsExtensions.RoundedRect(rect, CornerRadius);
            using var fillBrush = new SolidBrush(SurfaceColor);
            using var borderPen = new Pen(BorderColor, BorderSize);

            e.Graphics.FillPath(fillBrush, path);

            if (BorderSize > 0)
                e.Graphics.DrawPath(borderPen, path);
        }
    }
}