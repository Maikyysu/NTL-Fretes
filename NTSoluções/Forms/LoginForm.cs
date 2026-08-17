using NTSoluções.Services.Auth;
using NTSoluções.Session;
using NTSoluções.Types;
using NTSoluções.Utilitys;
using NTSoluções.UI.Base;
using NTSoluções.UI.Controls;

using Font = System.Drawing.Font;

namespace NTSoluções
{
    public class LoginForm : BaseForm
    {
        public event Action? OnLoginSuccess;
        public event Action? OnRegistration;

        private TableLayoutPanel _rootLayout = null!;
        private RoundedSurfacePanel _card = null!;
        private TableLayoutPanel _cardLayout = null!;

        private PictureBox LogoPictureBox = null!;

        private RoundedSurfacePanel _enterpriseHost = null!;
        private RoundedSurfacePanel _usernameHost = null!;
        private RoundedSurfacePanel _passwordHost = null!;

        private TableLayoutPanel _enterpriseLayout = null!;
        private TableLayoutPanel _usernameLayout = null!;
        private TableLayoutPanel _passwordLayout = null!;

        private Label _enterpriseGlyph = null!;
        private Label _usernameGlyph = null!;
        private Label _passwordGlyph = null!;

        private TextBox EnterpriseTxtBox = null!;
        private TextBox UsernameTxtBox = null!;
        private TextBox PasswordTxtBox = null!;

        private AppButtonSmall LoginBtn = null!;
        private LinkLabel RegisterBtn = null!;

        private Label StatusLbl = null!;
        private Label LoadingDotsLbl = null!;
        private System.Windows.Forms.Timer LoadingTimer = null!;

        private bool _isBusy;
        private int _loadingFrame = 0;

        public LoginForm()
        {
            BuildLayout();
            ApplyTheme();

            AcceptButton = LoginBtn;

            Text = "NT Soluções";
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void BuildLayout()
        {
            _rootLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 1,
                Padding = new Padding(20),
                Margin = Padding.Empty
            };

            _rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Controls.Add(_rootLayout);

            _card = new RoundedSurfacePanel
            {
                Dock = DockStyle.Fill,
                CornerRadius = 22,
                Padding = new Padding(26),
                Margin = Padding.Empty
            };

            _cardLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 8,
                Margin = Padding.Empty,
                Padding = new Padding(360, 0, 360, 0)
            };

            _cardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            _cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 128)); // Logo
            _cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));  // Empresa
            _cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));  // Usuário
            _cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));  // Senha
            _cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));  // Entrar
            _cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));  // Criar conta
            _cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));  // Status
            _cardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // Loading

            BuildLogo();
            BuildInputs();
            BuildButton();
            BuildRegisterLink();
            BuildStatus();

            _card.Controls.Add(_cardLayout);
            _rootLayout.Controls.Add(_card, 0, 0);

            BuildLoadingTimer();
        }

        private void BuildLogo()
        {
            LogoPictureBox = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                //Image = Properties.Resources.Logo,
                Margin = new Padding(0, 0, 0, 8)
            };

            _cardLayout.Controls.Add(LogoPictureBox, 0, 0);
        }

        private void BuildInputs()
        {
            _enterpriseHost = CreateInputHost(
                glyph: "\uE8D4",
                placeholder: "Empresa",
                isPassword: false,
                out _enterpriseLayout,
                out _enterpriseGlyph,
                out EnterpriseTxtBox);

            _usernameHost = CreateInputHost(
                glyph: "\uE77B",
                placeholder: "Usuário",
                isPassword: false,
                out _usernameLayout,
                out _usernameGlyph,
                out UsernameTxtBox);

            _passwordHost = CreateInputHost(
                glyph: "\uE72E",
                placeholder: "Senha",
                isPassword: true,
                out _passwordLayout,
                out _passwordGlyph,
                out PasswordTxtBox);

            _cardLayout.Controls.Add(_enterpriseHost, 0, 1);
            _cardLayout.Controls.Add(_usernameHost, 0, 2);
            _cardLayout.Controls.Add(_passwordHost, 0, 3);
        }

        private RoundedSurfacePanel CreateInputHost(
            string glyph,
            string placeholder,
            bool isPassword,
            out TableLayoutPanel inputLayout,
            out Label glyphLabel,
            out TextBox textBox)
        {
            var host = new RoundedSurfacePanel
            {
                Dock = DockStyle.Fill,
                CornerRadius = 12,
                Padding = new Padding(12, 0, 12, 0),
                Margin = new Padding(0, 5, 0, 5),
                BorderSize = 1f
            };

            inputLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };

            inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 30));
            inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            inputLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            glyphLabel = new Label
            {
                Text = glyph,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe MDL2 Assets", 11f),
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = Padding.Empty
            };

            var textHost = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };

            var createdTextBox = new AppTextBox
            {
                PlaceholderText = placeholder,
                UseSystemPasswordChar = isPassword,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 10f),
                Height = 24,
                Width = 220,
                Anchor = AnchorStyles.Left
            };

            textBox = createdTextBox;

            textHost.Controls.Add(createdTextBox);

            textHost.Resize += (_, _) =>
            {
                createdTextBox.Left = 0;
                createdTextBox.Top = Math.Max(
                    0,
                    (textHost.ClientSize.Height - createdTextBox.Height) / 2);

                createdTextBox.Width = textHost.ClientSize.Width;
            };

            inputLayout.Controls.Add(glyphLabel, 0, 0);
            inputLayout.Controls.Add(textHost, 1, 0);

            host.Controls.Add(inputLayout);

            return host;
        }

        private void BuildButton()
        {
            LoginBtn = new AppButtonSmall
            {
                Text = "Entrar",
                Dock = DockStyle.Fill,
                Height = 42,
                Margin = new Padding(0, 6, 0, 4)
            };

            LoginBtn.Click += LoginBtn_Click;

            _cardLayout.Controls.Add(LoginBtn, 0, 4);
        }

        private void BuildRegisterLink()
        {
            RegisterBtn = new LinkLabel
            {
                Text = "Criar conta",
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Margin = Padding.Empty
            };

            RegisterBtn.LinkClicked += (_, _) =>
            {
                if (!_isBusy)
                    OnRegistration?.Invoke();
            };

            _cardLayout.Controls.Add(RegisterBtn, 0, 5);
        }

        private void BuildStatus()
        {
            StatusLbl = new Label
            {
                Text = "",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Visible = false,
                AutoEllipsis = true,
                Margin = Padding.Empty
            };

            LoadingDotsLbl = new Label
            {
                Text = "",
                Dock = DockStyle.Top,
                Height = 24,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Visible = false,
                Margin = Padding.Empty
            };

            _cardLayout.Controls.Add(StatusLbl, 0, 6);
            _cardLayout.Controls.Add(LoadingDotsLbl, 0, 7);
        }

        private void BuildLoadingTimer()
        {
            LoadingTimer = new System.Windows.Forms.Timer
            {
                Interval = 300
            };

            LoadingTimer.Tick += (_, _) =>
            {
                string[] frames =
                {
                    ".  ",
                    ".. ",
                    "...",
                    " ..",
                    "  .",
                    "   "
                };

                LoadingDotsLbl.Text = frames[_loadingFrame];
                _loadingFrame = (_loadingFrame + 1) % frames.Length;
            };
        }

        protected override void ApplyTheme()
        {
            base.ApplyTheme();

            if (_rootLayout == null)
                return;

            bool isDark = UserSession.CurrentUser?.Theme == ThemeMode.Dark;

            Color pageBack = isDark
                ? AppColors.Dark.Background
                : AppColors.Light.Primary;

            Color cardBack = isDark
                ? AppColors.Dark.BackgroundWhite
                : AppColors.Light.BackgroundWhite;

            Color inputBack = GraphicsExtensions.Adjust(
                cardBack,
                isDark ? 0.08f : -0.02f);

            Color border = isDark
                ? Color.FromArgb(75, 75, 75)
                : Color.FromArgb(210, 210, 210);

            Color accent = isDark
                ? AppColors.Dark.Secondary
                : AppColors.Light.Secondary;

            Color mainText = isDark
                ? AppColors.Dark.TextPrimary
                : AppColors.Light.TextPrimary;

            Color mutedText = isDark
                ? Color.Gainsboro
                : Color.DimGray;

            BackColor = pageBack;

            _rootLayout.BackColor = pageBack;

            _card.BackColor = pageBack;
            _card.SurfaceColor = cardBack;
            _card.BorderColor = border;
            _card.Invalidate();

            _cardLayout.BackColor = cardBack;

            LogoPictureBox.BackColor = cardBack;

            ApplyInputTheme(
                _enterpriseHost,
                _enterpriseLayout,
                _enterpriseGlyph,
                EnterpriseTxtBox,
                cardBack,
                inputBack,
                border,
                accent,
                mainText);

            ApplyInputTheme(
                _usernameHost,
                _usernameLayout,
                _usernameGlyph,
                UsernameTxtBox,
                cardBack,
                inputBack,
                border,
                accent,
                mainText);

            ApplyInputTheme(
                _passwordHost,
                _passwordLayout,
                _passwordGlyph,
                PasswordTxtBox,
                cardBack,
                inputBack,
                border,
                accent,
                mainText);

            LoginBtn.BackColor = cardBack;

            RegisterBtn.BackColor = cardBack;
            RegisterBtn.LinkColor = AppColors.LightGreen;
            RegisterBtn.ActiveLinkColor = GraphicsExtensions.Adjust(accent, -0.15f);
            RegisterBtn.VisitedLinkColor = accent;

            StatusLbl.BackColor = cardBack;
            LoadingDotsLbl.BackColor = cardBack;

            LoadingDotsLbl.ForeColor = accent;

            if (!StatusLbl.Visible || string.IsNullOrWhiteSpace(StatusLbl.Text))
                StatusLbl.ForeColor = mutedText;
        }

        private void ApplyInputTheme(
            RoundedSurfacePanel host,
            TableLayoutPanel inputLayout,
            Label glyphLabel,
            TextBox textBox,
            Color cardBack,
            Color inputBack,
            Color border,
            Color accent,
            Color mainText)
        {
            host.BackColor = cardBack;
            host.SurfaceColor = inputBack;
            host.BorderColor = border;
            host.Invalidate();

            inputLayout.BackColor = inputBack;

            foreach (Control control in inputLayout.Controls)
            {
                control.BackColor = inputBack;

                foreach (Control child in control.Controls)
                {
                    child.BackColor = inputBack;
                }
            }

            glyphLabel.BackColor = inputBack;
            glyphLabel.ForeColor = AppColors.Light.TextPrimary;

            textBox.BackColor = inputBack;
            textBox.ForeColor = mainText;
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);

            if (!_isBusy)
                EnterpriseTxtBox.Focus();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            LoadingTimer?.Stop();
            LoadingTimer?.Dispose();

            base.OnFormClosed(e);
        }

        private async void LoginBtn_Click(object? sender, EventArgs e)
        {
            if (_isBusy)
                return;

            string enterprise = EnterpriseTxtBox.Text.Trim();
            string username = UsernameTxtBox.Text.Trim();
            string password = PasswordTxtBox.Text;

            if (string.IsNullOrWhiteSpace(enterprise))
            {
                ShowStatus("Informe a empresa.", isError: true);
                EnterpriseTxtBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(username))
            {
                ShowStatus("Informe o usuário.", isError: true);
                UsernameTxtBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ShowStatus("Informe a senha.", isError: true);
                PasswordTxtBox.Focus();
                return;
            }

            try
            {
                SetLoading(true, "Conectando à API...");

                var user = await AuthService.LoginAsync(
                    enterprise,
                    username,
                    password);

                if (user == null)
                {
                    SetLoading(false);
                    ShowStatus("Empresa, usuário ou senha inválidos.", isError: true);

                    PasswordTxtBox.Clear();
                    PasswordTxtBox.Focus();
                    return;
                }

                UserSession.Login(user);
                OnLoginSuccess?.Invoke();
            }
            catch (InvalidOperationException)
            {
                await ShowConnectionFallbackAsync(
                    "Não foi possível preparar a conexão com a API.");
            }
            catch (HttpRequestException ex)
            {
                await ShowConnectionFallbackAsync(
                    $"Não foi possível conectar com a API: {ex.Message}");
            }
            catch (Exception ex)
            {
                await ShowConnectionFallbackAsync(
                    $"Erro inesperado ao fazer login: {ex.Message}");
            }
            finally
            {
                if (!IsDisposed && Visible)
                    SetLoading(false);
            }
        }

        public void PrepareAutoLogin()
        {
            ResetForm(clearEnterprise: true, clearUsername: true);
            SetLoading(true, "Restaurando sessão...");
        }

        public async Task ShowAutoLoginFailureAsync(string message)
        {
            ShowStatus(message, isError: true);
            StopLoadingAnimation();

            await Task.Delay(3000);

            if (IsDisposed)
                return;

            ResetForm(clearEnterprise: true, clearUsername: true);
            SetLoading(false);
            ShowStatus("Faça login manualmente.", isError: false);
        }

        private async Task ShowConnectionFallbackAsync(string message)
        {
            ShowStatus($"{message} Voltando ao login em alguns segundos...", isError: true);
            StopLoadingAnimation();

            await Task.Delay(3000);

            if (IsDisposed)
                return;

            PasswordTxtBox.Clear();
            SetLoading(false);
            EnterpriseTxtBox.Focus();
        }

        private void SetLoading(bool loading, string message = "")
        {
            _isBusy = loading;

            EnterpriseTxtBox.Enabled = !loading;
            UsernameTxtBox.Enabled = !loading;
            PasswordTxtBox.Enabled = !loading;
            LoginBtn.Enabled = !loading;
            RegisterBtn.Enabled = !loading;

            if (loading)
                StartLoadingAnimation();
            else
                StopLoadingAnimation();

            Cursor = loading
                ? Cursors.WaitCursor
                : Cursors.Default;

            if (!string.IsNullOrWhiteSpace(message))
                ShowStatus(message, isError: false);

            if (!loading && string.IsNullOrWhiteSpace(StatusLbl.Text))
                StatusLbl.Visible = false;
        }

        private void StartLoadingAnimation()
        {
            if (LoadingTimer == null || LoadingDotsLbl == null)
                return;

            _loadingFrame = 0;
            LoadingDotsLbl.Text = ".  ";
            LoadingDotsLbl.Visible = true;
            LoadingTimer.Start();
        }

        private void StopLoadingAnimation()
        {
            LoadingTimer?.Stop();

            if (LoadingDotsLbl != null)
            {
                LoadingDotsLbl.Visible = false;
                LoadingDotsLbl.Text = "";
            }
        }

        private void ShowStatus(string message, bool isError)
        {
            bool isDark = UserSession.CurrentUser?.Theme == ThemeMode.Dark;

            StatusLbl.Text = message;
            StatusLbl.ForeColor = isError
                ? AppColors.RedDebit
                : isDark
                    ? Color.Gainsboro
                    : Color.DimGray;

            StatusLbl.Visible = true;
        }

        public void ResetForm(
            bool clearEnterprise = true,
            bool clearUsername = true)
        {
            if (clearEnterprise)
                EnterpriseTxtBox.Clear();

            if (clearUsername)
                UsernameTxtBox.Clear();

            PasswordTxtBox.Clear();

            StatusLbl.Text = "";
            StatusLbl.Visible = false;

            StopLoadingAnimation();

            EnterpriseTxtBox.Enabled = true;
            UsernameTxtBox.Enabled = true;
            PasswordTxtBox.Enabled = true;
            LoginBtn.Enabled = true;
            RegisterBtn.Enabled = true;

            _isBusy = false;
            Cursor = Cursors.Default;

            EnterpriseTxtBox.Focus();
        }
    }
}