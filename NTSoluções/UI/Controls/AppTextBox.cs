using NTSoluções;
using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.ComponentModel;

namespace NTSoluções.UI.Controls
{
    public class AppTextBox : TextBox
    {
        private bool _hasError;
        private bool _isApplyingMask;

        private readonly ToolTip _errorToolTip = new();
        private PictureBox? _errorIcon;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IntegersOnly { get; set; } = false;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool CurrencyOnly { get; set; } = false;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsCPF { get; set; } = false;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsPhoneNumber { get; set; } = false;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsCREA { get; set; } = false;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsART { get; set; } = false;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsPercentage { get; set; } = false;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Func<AppTextBox, bool>? Validator { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ErrorMessage { get; set; } = "Valor inválido";

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsCurrency { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Value
        {
            get => Text;
            set => Text = value ?? string.Empty;
        }

        public string DigitsOnlyValue =>
            new string(Text.Where(char.IsDigit).ToArray());

        public string CleanValue =>
            new string(Text.Where(char.IsLetterOrDigit).ToArray());

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal? DecimalValue
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Text)) return null;

                string cleanText = Text.Replace("%", "").Replace("R$", "").Trim();

                if (decimal.TryParse(
                    cleanText,
                    NumberStyles.Any,
                    CultureInfo.GetCultureInfo("pt-BR"),
                    out var v))
                    return v;

                return null;
            }
            set
            {
                if (value == null)
                {
                    Text = string.Empty;
                    return;
                }

                if (IsCurrency)
                    Text = value.Value.ToString("C2", CultureInfo.GetCultureInfo("pt-BR"));
                else if (IsPercentage)
                    Text = $"{value.Value.ToString("0.##", CultureInfo.GetCultureInfo("pt-BR"))}%";
                else
                    Text = value.Value.ToString("F2", CultureInfo.GetCultureInfo("pt-BR"));
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int? IntValue
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Text))
                    return null;

                if (int.TryParse(Text, out int value))
                    return value;

                return null;
            }
            set
            {
                Text = value?.ToString() ?? string.Empty;
            }
        }

        public AppTextBox()
        {
            Width = 300;
            Height = 35;

            Font = new Font("Segoe UI", 10);

            BorderStyle = BorderStyle.FixedSingle;

            Margin = Padding.Empty;
            Anchor = AnchorStyles.Left;

            GotFocus += (_, _) => ClearError();
            LostFocus += HandleLostFocus;
            KeyPress += HandleKeyPress;
            TextChanged += HandleTextChanged;
        }

        protected override void OnCreateControl()
        {
            base.OnCreateControl();

            if (CurrencyOnly)
                IsCurrency = true;
        }

        private void HandleTextChanged(object? sender, EventArgs e)
        {
            if (_isApplyingMask)
                return;

            if (IsCPF)
                ApplyCpfMask();
            else if (IsPhoneNumber)
                ApplyPhoneMask();
            else if (IsCREA)
                ApplyCreaMask();
            else if (IsART)
                ApplyArtMask();
        }

        private void ApplyCpfMask()
        {
            string digits = OnlyDigits(Text, 11);

            string formatted = digits;

            if (digits.Length > 3)
                formatted = digits.Insert(3, ".");

            if (digits.Length > 6)
                formatted = formatted.Insert(7, ".");

            if (digits.Length > 9)
                formatted = formatted.Insert(11, "-");

            SetMaskedText(formatted);
        }

        private void ApplyPhoneMask()
        {
            string digits = OnlyDigits(Text, 11);

            string formatted = "";

            if (digits.Length >= 1)
                formatted = "(" + digits;

            if (digits.Length >= 2)
                formatted = "(" + digits[..2] + ") ";

            if (digits.Length > 2)
            {
                if (digits.Length <= 10)
                {
                    if (digits.Length > 6)
                        formatted = $"({digits[..2]}) {digits[2..6]}-{digits[6..]}";
                    else
                        formatted = $"({digits[..2]}) {digits[2..]}";
                }
                else
                {
                    if (digits.Length > 7)
                        formatted = $"({digits[..2]}) {digits[2..7]}-{digits[7..]}";
                    else
                        formatted = $"({digits[..2]}) {digits[2..]}";
                }
            }

            SetMaskedText(formatted);
        }

        private void ApplyCreaMask()
        {
            string raw = new string(
                Text
                    .ToUpperInvariant()
                    .Where(c => char.IsLetterOrDigit(c))
                    .ToArray()
            );

            if (raw.Length > 12)
                raw = raw[..12];

            string formatted = raw;

            if (raw.Length > 6)
            {
                string numberPart = raw[..6];
                string rest = raw[6..];

                formatted = $"{numberPart}/{rest}";

                if (rest.Length > 1)
                {
                    string typePart = rest[..1];
                    string ufPart = rest[1..];

                    formatted = $"{numberPart}/{typePart}";

                    if (ufPart.Length > 0)
                    {
                        if (ufPart.Length > 2)
                            ufPart = ufPart[..2];

                        formatted += $"-{ufPart}";
                    }
                }
            }

            SetMaskedText(formatted);
        }

        private void ApplyArtMask()
        {
            string digits = OnlyDigits(Text, 13);

            string formatted = digits;

            if (digits.Length > 10)
            {
                string main = digits[..10];
                string rest = digits[10..];

                formatted = $"{main}-{rest}";
            }

            SetMaskedText(formatted);
        }

        private static string OnlyDigits(string text, int maxLength)
        {
            string digits = new string(text.Where(char.IsDigit).ToArray());

            if (digits.Length > maxLength)
                digits = digits[..maxLength];

            return digits;
        }

        private void SetMaskedText(string formatted)
        {
            _isApplyingMask = true;

            Text = formatted;
            SelectionStart = Text.Length;

            _isApplyingMask = false;
        }

        private void HandleKeyPress(object? sender, KeyPressEventArgs e)
        {
            if (IntegersOnly)
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;

                return;
            }

            if (CurrencyOnly || IsCurrency)
            {
                if (char.IsControl(e.KeyChar))
                    return;

                if (char.IsDigit(e.KeyChar))
                    return;

                var separator = CultureInfo
                    .GetCultureInfo("pt-BR")
                    .NumberFormat
                    .NumberDecimalSeparator;

                if (e.KeyChar.ToString() == separator && !Text.Contains(separator))
                    return;

                e.Handled = true;
                return;
            }

            if (IsPercentage)
            {
                if (char.IsControl(e.KeyChar)) return;
                if (char.IsDigit(e.KeyChar)) return;
                if (e.KeyChar == '%' && !Text.Contains('%')) return;

                var separator = CultureInfo
                    .GetCultureInfo("pt-BR")
                    .NumberFormat
                    .NumberDecimalSeparator;

                if (e.KeyChar.ToString() == separator && !Text.Contains(separator))
                    return;

                e.Handled = true;
                return;
            }

            if (IsCPF || IsPhoneNumber || IsART)
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;

                return;
            }

            if (IsCREA)
            {
                if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar))
                    e.Handled = true;

                return;
            }
        }

        private void HandleLostFocus(object? sender, EventArgs e)
        {
            if (IsCurrency && DecimalValue is > 0)
            {
                Text = DecimalValue.Value.ToString("C2", CultureInfo.GetCultureInfo("pt-BR"));
            }

            if (IsPercentage && DecimalValue.HasValue)
            {
                Text = $"{DecimalValue.Value.ToString("0.##", CultureInfo.GetCultureInfo("pt-BR"))}%";
            }

            if (Validator != null && !Validator(this))
            {
                SetError(ErrorMessage);
            }
        }

        public void SetError(string message)
        {
            _hasError = true;
            BackColor = Color.MistyRose;

            EnsureErrorIcon();
            _errorToolTip.Show(message, this, Width / 2, Height, 3000);
        }

        public void ClearError()
        {
            if (!_hasError)
                return;

            _hasError = false;
            BackColor = AppColors.Light.Primary;

            if (_errorIcon != null)
                _errorIcon.Visible = false;

            _errorToolTip.Hide(this);
        }

        public bool HasError => _hasError;

        private void EnsureErrorIcon()
        {
            if (Parent == null)
                return;

            if (_errorIcon != null)
            {
                _errorIcon.Visible = true;
                return;
            }

            _errorIcon = new PictureBox
            {
                Image = SystemIcons.Warning.ToBitmap(),
                SizeMode = PictureBoxSizeMode.StretchImage,
                Size = new Size(16, 16),
                BackColor = Color.Transparent
            };

            Parent.Controls.Add(_errorIcon);
            Parent.Controls.SetChildIndex(_errorIcon, 0);

            PositionErrorIcon();
            Parent.Layout += (_, _) => PositionErrorIcon();

            _errorIcon.Visible = true;
        }

        private void PositionErrorIcon()
        {
            if (_errorIcon == null || Parent == null)
                return;

            var location = Parent.PointToClient(PointToScreen(Point.Empty));

            _errorIcon.Location = new Point(
                location.X + Width - 20,
                location.Y + (Height - 16) / 2
            );
        }

        public void ApplyCurrencyMask()
        {
            if (!IsCurrency)
                return;

            if (DecimalValue.HasValue)
            {
                Text = DecimalValue.Value.ToString("C2", CultureInfo.GetCultureInfo("pt-BR"));
            }
        }
    }
}