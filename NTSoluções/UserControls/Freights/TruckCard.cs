using NTSoluções.Models.Freights;
using NTSoluções.UI.Base;

namespace NTSoluções.UserControls.Freights;

internal class TruckCard : CardBaseControl
{
    private readonly TruckModel _truck;

    public TruckModel Truck => _truck;

    public TruckCard(TruckModel truck)
        : base(CardLayoutType.Row)
    {
        _truck = truck;

        Height = 70;
        Margin = new Padding(0, 0, 0, 8);

        IsClickableCard = true;

        ShowEditIcon = false;
        ShowDeleteIcon = false;
    }

    protected override bool ShowAccentBar => true;

    protected override Color AccentBarColor =>
        CardAccentColor;

    protected override void DrawContent(Graphics g, Rectangle cardRect)
    {
        var plateRect = new Rectangle(
            cardRect.X + 12,
            cardRect.Y,
            cardRect.Width - 24,
            cardRect.Height);

        using var plateFont = new Font("Segoe UI", 13f, FontStyle.Bold);

        TextRenderer.DrawText(
            g,
            _truck.Plate,
            plateFont,
            plateRect,
            CardMainTextColor,
            TextFormatFlags.Left |
            TextFormatFlags.VerticalCenter |
            TextFormatFlags.EndEllipsis);
    }
}