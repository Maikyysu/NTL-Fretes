using NTSoluções;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel;

namespace NTSoluções.UI.Controls
{
    public class AppComboBox : ComboBox
    {
        private const int DefaultHeight = 25;

        private string _placeholderText = string.Empty;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string PlaceholderText
        {
            get => _placeholderText;
            set
            {
                _placeholderText = value;
                Invalidate();
            }
        }

        public AppComboBox()
        {
            DrawMode = DrawMode.OwnerDrawFixed;
            DropDownStyle = ComboBoxStyle.DropDownList;

            Font = new Font("Segoe UI", 10);
            ItemHeight = DefaultHeight - 6;

            BackColor = AppColors.Light.Primary;
            ForeColor = AppColors.Light.TextSecondary;
            Margin = new Padding(0, 0, 0, 0);

            IntegralHeight = false;
            Height = DefaultHeight;
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            e.DrawBackground();

            if (e.Index < 0)
                return;

            bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            Color backgroundColor = isSelected
                ? AppColors.LightGreen
                : BackColor;

            Color textColor = isSelected
                ? AppColors.Light.TextSecondary
                : ForeColor;

            using var bgBrush = new SolidBrush(backgroundColor);
            using var textBrush = new SolidBrush(textColor);

            e.Graphics.FillRectangle(bgBrush, e.Bounds);

            string text = GetItemText(Items[e.Index]);

            e.Graphics.DrawString(
                text,
                Font,
                textBrush,
                e.Bounds.X + 6,
                e.Bounds.Y + (e.Bounds.Height - Font.Height) / 2
            );

            e.DrawFocusRectangle();
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            const int WM_PAINT = 0x000F;

            if (m.Msg == WM_PAINT && SelectedIndex == -1 && !string.IsNullOrEmpty(PlaceholderText))
            {
                using var g = CreateGraphics();
                using var textBrush = new SolidBrush(Color.Gray);

                var rect = ClientRectangle;
                rect.Inflate(-6, 0);

                if (SelectedIndex < 0)
                {
                    g.DrawString(
                        PlaceholderText,
                        Font,
                        textBrush,
                        rect,
                        new StringFormat
                        {
                            LineAlignment = StringAlignment.Center,
                            Alignment = StringAlignment.Near
                        }
                    );
                }
            }
        }

        protected override void OnMeasureItem(MeasureItemEventArgs e)
        {
            e.ItemHeight = ItemHeight;
        }

        public class ComboIdItem
        {
            public int? Value { get; set; }
            public string Text { get; set; } = "";

            public override string ToString() => Text;
        }

        public int? GetSelectedId()
        {
            if (SelectedItem is ComboIdItem item)
                return item.Value;

            return null;
        }
    }
}

