using NTSoluções;
using System.Drawing.Drawing2D;
using System.ComponentModel;

public class HoverPictureBox : PictureBox
{
    private bool _targetHover;
    private float _hoverProgress = 0f; // 0 → 1
    private System.Windows.Forms.Timer _animationTimer;

    private bool _isFlashing;
    private System.Windows.Forms.Timer? _flashTimer;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color HighlightColor { get; set; } = AppColors.Light.Secondary;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int HighlightThickness { get; set; } = 2;


    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int AnimationDuration { get; set; } = 150; // ms

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int FlashDuration { get; set; } = 120;

    public HoverPictureBox()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.UserPaint, true);

        _animationTimer = new System.Windows.Forms.Timer { Interval = 15 }; // ~60fps
        _animationTimer.Tick += AnimateHover;
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _targetHover = true;
        _animationTimer.Start();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _targetHover = false;
        _animationTimer.Start();
        base.OnMouseLeave(e);
    }

    private void AnimateHover(object? sender, EventArgs e)
    {
        float step = _animationTimer.Interval / (float)AnimationDuration;

        if (_targetHover)
            _hoverProgress += step;
        else
            _hoverProgress -= step;

        _hoverProgress = Math.Clamp(_hoverProgress, 0f, 1f);

        if (_hoverProgress == 0f || _hoverProgress == 1f)
            _animationTimer.Stop();

        Invalidate();
    }

    protected override void OnClick(EventArgs e)
    {
        Flash();
        base.OnClick(e);
    }

    private void Flash()
    {
        _isFlashing = true;
        Invalidate();

        _flashTimer?.Stop();
        _flashTimer = new System.Windows.Forms.Timer { Interval = FlashDuration };
        _flashTimer.Tick += (s, e) =>
        {
            _isFlashing = false;
            _flashTimer.Stop();
            Invalidate();
        };
        _flashTimer.Start();
    }

    protected override void OnPaint(PaintEventArgs pe)
    {
        base.OnPaint(pe);

        float intensity = _isFlashing ? 1f : _hoverProgress;

        if (intensity <= 0f)
            return;

        pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        int alpha = (int)(intensity * 255);

        using var pen = new Pen(
            Color.FromArgb(alpha, HighlightColor),
            HighlightThickness);

        pen.Alignment = PenAlignment.Outset;

        var rect = new Rectangle(
            HighlightThickness / 2,
            HighlightThickness / 2,
            Width - HighlightThickness,
            Height - HighlightThickness);

        pe.Graphics.DrawRectangle(pen, rect);
    }
}