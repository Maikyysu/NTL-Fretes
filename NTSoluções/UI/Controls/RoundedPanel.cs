using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.ComponentModel;
using NTSoluções.Utilitys;

namespace NTSoluções.UI.Controls;

public class RoundedPanel : Control
{
    private int _cornerRadius = 16;
    private float _borderSize = 1f;
    private Color _borderColor = Color.FromArgb(40, 0, 0, 0);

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

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public float BorderSize
    {
        get => _borderSize;
        set
        {
            _borderSize = value;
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

    public RoundedPanel()
    {
        DoubleBuffered = true;

        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint |
            ControlStyles.ResizeRedraw |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.SupportsTransparentBackColor,
            true);

        BackColor = Color.White;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.Clear(Parent?.BackColor ?? BackColor);

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        var fillRect = new Rectangle(0, 0, Width - 1, Height - 1);

        using var fillPath = GraphicsExtensions.RoundedRect(fillRect, CornerRadius);
        using var brush = new SolidBrush(BackColor);
        e.Graphics.FillPath(brush, fillPath);

        if (BorderSize > 0)
        {
            float half = BorderSize / 2f;

            var borderRect = new RectangleF(
                half,
                half,
                Width - BorderSize - 1,
                Height - BorderSize - 1);

            using var borderPath = GraphicsExtensions.RoundedRect(Rectangle.Round(borderRect), CornerRadius);
            using var pen = new Pen(BorderColor, BorderSize);

            e.Graphics.DrawPath(pen, borderPath);
        }
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);

        var rect = new Rectangle(0, 0, Width, Height);

        using var path = GraphicsExtensions.RoundedRect(rect, CornerRadius);
        Region = new Region(path);

        Invalidate();
    }
}