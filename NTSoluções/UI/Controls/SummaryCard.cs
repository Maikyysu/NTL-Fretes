using System.ComponentModel;

namespace NTSoluções.UI.Controls;

public class SummaryCard : RoundedPanel
{
    private readonly TableLayoutPanel _layout;
    private readonly Label _lblTitle;
    private readonly Label _lblValue;
    private readonly Label _lblSubtitle;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string TitleText
    {
        get => _lblTitle.Text;
        set => _lblTitle.Text = value;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string ValueText
    {
        get => _lblValue.Text;
        set => _lblValue.Text = value;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string SubtitleText
    {
        get => _lblSubtitle.Text;
        set
        {
            _lblSubtitle.Text = value;
            _lblSubtitle.Visible = !string.IsNullOrWhiteSpace(value);
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color TitleColor
    {
        get => _lblTitle.ForeColor;
        set => _lblTitle.ForeColor = value;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color ValueColor
    {
        get => _lblValue.ForeColor;
        set => _lblValue.ForeColor = value;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color SubtitleColor
    {
        get => _lblSubtitle.ForeColor;
        set => _lblSubtitle.ForeColor = value;
    }

    public SummaryCard()
    {
        Width = 200;
        Height = 100;

        CornerRadius = 18;
        BorderColor = Color.Black;
        BorderSize = 1.5f;
        BackColor = Color.White;

        Margin = new Padding(0, 0, 8, 0);

        _layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(12, 10, 12, 10),
            Margin = Padding.Empty,
            BackColor = Color.Transparent
        };

        _layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        _layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        _layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));

        _lblTitle = new Label
        {
            Dock = DockStyle.Fill,
            Text = "Título",
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            ForeColor = Color.DimGray,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true,
            BackColor = Color.Transparent
        };

        _lblValue = new Label
        {
            Dock = DockStyle.Fill,
            Text = "Valor",
            Font = new Font("Segoe UI", 16f, FontStyle.Bold),
            ForeColor = Color.Black,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true,
            BackColor = Color.Transparent
        };

        _lblSubtitle = new Label
        {
            Dock = DockStyle.Fill,
            Text = "",
            Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
            ForeColor = Color.Gray,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true,
            BackColor = Color.Transparent,
            Visible = false
        };

        _layout.Controls.Add(_lblTitle, 0, 0);
        _layout.Controls.Add(_lblValue, 0, 1);
        _layout.Controls.Add(_lblSubtitle, 0, 2);

        Controls.Add(_layout);
    }

    public SummaryCard(
        string title,
        string value,
        string subtitle = "",
        Color? titleColor = null,
        Color? valueColor = null,
        Color? subtitleColor = null) : this()
    {
        TitleText = title;
        ValueText = value;
        SubtitleText = subtitle;

        TitleColor = titleColor ?? Color.DimGray;
        ValueColor = valueColor ?? Color.Black;
        SubtitleColor = subtitleColor ?? Color.Gray;
    }
}