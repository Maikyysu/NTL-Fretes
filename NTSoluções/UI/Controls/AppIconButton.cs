using NTSoluções;
using System.Drawing.Drawing2D;
using System.ComponentModel;

public enum IconShape
{
    None,
    Circle,
    RoundedSquare
}

public class AppIconButton : Control
{
    private bool _isHovered;
    private bool _isPressed;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Glyph { get; set; } = "\uE711";

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IconShape Shape { get; set; } = IconShape.Circle;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int CornerRadius { get; set; } = 12;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public float IconSize { get; set; } = 16f;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool BoldGlyph { get; set; } = false;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color BaseColor { get; set; } = AppColors.Light.Secondary;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color IconColor { get; set; } = AppColors.Light.TextPrimary;

    public AppIconButton()
    {
        Size = new Size(40, 40);
        Cursor = Cursors.Hand;

        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.UserPaint |
            ControlStyles.ResizeRedraw,
            true);
    }

    #region Mouse States

    protected override void OnMouseEnter(EventArgs e)
    {
        _isHovered = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _isHovered = false;
        _isPressed = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        _isPressed = true;
        Invalidate();
        base.OnMouseDown(e);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        _isPressed = false;
        Invalidate();
        base.OnMouseUp(e);
    }

    #endregion

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.Clear(Parent?.BackColor ?? BackColor);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        var rect = ClientRectangle;
        rect.Inflate(-1, -1);

        Color drawColor = BaseColor;

        if (_isPressed)
            drawColor = ControlPaint.Dark(drawColor);
        else if (_isHovered)
            drawColor = ControlPaint.Light(drawColor);

        if (Shape != IconShape.None)
        {
            using var path = GetShapePath(rect);
            using var brush = new SolidBrush(drawColor);
            using var borderPen = new Pen(Color.FromArgb(40, 0, 0, 0));

            e.Graphics.FillPath(brush, path);
            e.Graphics.DrawPath(borderPen, path);
        }

        DrawGlyph(e.Graphics, rect);
    }

    private void DrawGlyph(Graphics g, Rectangle rect)
    {
        using var font = new Font("Segoe MDL2 Assets", IconSize, FontStyle.Regular);

        var textRect = rect;

        Color glyphColor = IconColor;

        if (Shape == IconShape.None)
        {
            if (_isPressed)
                glyphColor = ControlPaint.Dark(glyphColor);
            else if (_isHovered)
                glyphColor = ControlPaint.Light(glyphColor);
        }

        if (BoldGlyph)
        {
            TextRenderer.DrawText(
                g,
                Glyph,
                font,
                new Rectangle(textRect.X + 1, textRect.Y, textRect.Width, textRect.Height),
                glyphColor,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPadding);
        }

        TextRenderer.DrawText(
            g,
            Glyph,
            font,
            textRect,
            glyphColor,
            TextFormatFlags.HorizontalCenter |
            TextFormatFlags.VerticalCenter |
            TextFormatFlags.NoPadding);
    }

    private GraphicsPath GetShapePath(Rectangle rect)
    {
        var path = new GraphicsPath();

        if (Shape == IconShape.Circle)
        {
            path.AddEllipse(rect);
            return path;
        }

        int maxRadius = Math.Min(rect.Width, rect.Height) / 2;
        int safeRadius = Math.Min(CornerRadius, maxRadius);
        int d = safeRadius * 2;

        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();

        return path;
    }
}