using NTSoluções.Session;

namespace NTSoluções.UI.Base
{
    public class BaseUserControl : UserControl
    {
        private Panel? _loadingOverlay;
        private Label? _loadingMessage;
        private Label? _loadingDots;

        private System.Windows.Forms.Timer? _loadingTimer;
        private int _loadingFrame;

        public bool IsLoading =>
            _loadingOverlay != null && _loadingOverlay.Visible;

        public BaseUserControl()
        {
            Dock = DockStyle.Fill;
            DoubleBuffered = true;

            BuildLoadingOverlay();
            ApplyTheme();
        }

        protected virtual void ApplyTheme()
        {
            Font = new Font("Segoe UI", 10f);

            ThemeHelper.Apply(this);

            ApplyLoadingTheme();
        }

        public void RefreshTheme()
        {
            ApplyTheme();
        }

        protected void ShowLoading(string message = "Carregando...")
        {
            if (_loadingOverlay == null || _loadingMessage == null || _loadingDots == null)
                return;

            if (!Controls.Contains(_loadingOverlay))
                Controls.Add(_loadingOverlay);

            _loadingMessage.Text = message;

            _loadingFrame = 0;
            _loadingDots.Text = ".  ";

            _loadingOverlay.Visible = true;
            _loadingOverlay.BringToFront();

            UseWaitCursor = true;

            _loadingTimer?.Start();
        }

        protected void HideLoading()
        {
            if (_loadingOverlay == null)
                return;

            _loadingTimer?.Stop();

            _loadingOverlay.Visible = false;

            UseWaitCursor = false;
        }

        private void BuildLoadingOverlay()
        {
            _loadingOverlay = new Panel
            {
                Dock = DockStyle.Fill,
                Visible = false
            };

            var centerPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };

            centerPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            centerPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
            centerPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

            var box = new TableLayoutPanel
            {
                Width = 320,
                Height = 80,
                Anchor = AnchorStyles.None,
                ColumnCount = 1,
                RowCount = 2,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };

            box.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            box.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));

            _loadingMessage = new Label
            {
                Text = "Carregando...",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                TextAlign = ContentAlignment.BottomCenter,
                AutoEllipsis = true
            };

            _loadingDots = new Label
            {
                Text = ".  ",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                TextAlign = ContentAlignment.TopCenter
            };

            box.Controls.Add(_loadingMessage, 0, 0);
            box.Controls.Add(_loadingDots, 0, 1);

            centerPanel.Controls.Add(new Panel(), 0, 0);
            centerPanel.Controls.Add(box, 0, 1);
            centerPanel.Controls.Add(new Panel(), 0, 2);

            _loadingOverlay.Controls.Add(centerPanel);

            _loadingTimer = new System.Windows.Forms.Timer
            {
                Interval = 300
            };

            _loadingTimer.Tick += (_, _) =>
            {
                if (_loadingDots == null)
                    return;

                string[] frames =
                {
                    ".  ",
                    ".. ",
                    "...",
                    " ..",
                    "  .",
                    "   "
                };

                _loadingDots.Text = frames[_loadingFrame];
                _loadingFrame = (_loadingFrame + 1) % frames.Length;
            };

            Controls.Add(_loadingOverlay);
        }

        private void ApplyLoadingTheme()
        {
            if (_loadingOverlay == null)
                return;

            bool isDark = UserSession.CurrentUser?.Theme == ThemeMode.Dark;

            Color pageBack = isDark
                ? AppColors.Dark.Background
                : AppColors.Light.Primary;

            Color accent = isDark
                ? AppColors.Dark.Secondary
                : AppColors.Light.Secondary;

            Color text = isDark
                ? AppColors.Dark.TextPrimary
                : AppColors.Light.TextSecondary;

            _loadingOverlay.BackColor = pageBack;

            ApplyBackColorRecursive(_loadingOverlay, pageBack);

            if (_loadingMessage != null)
            {
                _loadingMessage.BackColor = pageBack;
                _loadingMessage.ForeColor = text;
            }

            if (_loadingDots != null)
            {
                _loadingDots.BackColor = pageBack;
                _loadingDots.ForeColor = accent;
            }
        }

        private void ApplyBackColorRecursive(Control parent, Color color)
        {
            foreach (Control control in parent.Controls)
            {
                control.BackColor = color;

                if (control.HasChildren)
                    ApplyBackColorRecursive(control, color);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _loadingTimer?.Stop();
                _loadingTimer?.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}