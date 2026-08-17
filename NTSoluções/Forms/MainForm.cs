using NTSoluções.Properties;
using NTSoluções.Session;
using NTSoluções.Types;
using NTSoluções.UI.Base;
using NTSoluções.UserControls.Freights;
using NTSoluções.UserControls.Overview;
using static NTSoluções.UI.Controls.SideMenuButton;

namespace NTSoluções.Forms
{
    internal class MainForm : BaseForm 
    {

        private TableLayoutPanel? _layout = null;
        private TableLayoutPanel? _header = null;
        private TableLayoutPanel? _content = null;


        private SquareButton _btnOverview;
        private SquareButton _btnFreights;
        private SquareButton _btnBills;
        private SquareButton _btnConfig;
        private SquareButton _btnLogout;

        private PanelNavigator _navigator;

        private Label? lblTitle = null;
        private PictureBox? _pictureBox = null;

        private Panel? _menuPanel = null;
        private Panel MainPanel;

        public event Action? OnLogout;
        internal MainForm()
        {
            Text = "NT Soluções";

            BuildLayout();
            RegisterNavigation();

            _navigator.Show(new OverviewView());
        }

        private void BuildLayout()
        {
            _layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                ColumnCount = 1,
                Padding = Padding.Empty,
                Margin = Padding.Empty
            };

            _layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72)); // Header
            _layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48)); // Menu
            _layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // MainPanel

            _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            BuildHeader();
            BuildPanels();

            Controls.Add(_layout);
        }

        private void BuildHeader()
        {
            _header = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Height = 72,
                Margin = new Padding(16, 0, 16, 0),
                Padding = Padding.Empty,
                ColumnCount = 2,
                RowCount = 1
            };

            _header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            _header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            lblTitle = new Label
            {
                Text = "NT Soluções",
                AutoSize = true,
                Font = AppFonts.TitleBold,
                Anchor = AnchorStyles.Left,
                ForeColor = AppColors.LightGreen
            };

            _pictureBox = new PictureBox
            {
                Image = Resources.NTsoluções_Logo,
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(90, 90),
                Margin = new Padding(0, 0, 0, 16),
                Dock = DockStyle.None,
                BackColor = Color.Transparent,
            };

            _header.Controls.Add(lblTitle, 0, 0);
            _header.Controls.Add(_pictureBox, 1, 0);

            _layout.Controls.Add(_header, 0, 0);
        }

        private void BuildPanels()
        {
            _menuPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppColors.Light.Background,
                Padding = Padding.Empty,
                Margin = Padding.Empty
            };

            MainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppColors.Light.Primary
            };

            _layout.Controls.Add(_menuPanel, 0, 1);
            _layout.Controls.Add(MainPanel, 0, 2);

            _navigator = new PanelNavigator(MainPanel);

            InitializeMenu();
        }

        private void InitializeMenu()
        {
            _btnOverview = new SquareButton { Text = "Visão Geral" };
            _btnFreights = new SquareButton { Text = "Fretes" };
            _btnBills = new SquareButton { Text = "Contas" };
            _btnConfig = new SquareButton { Text = "Configurações" };
            _btnLogout = new SquareButton { Text = "Sair" };

            bool canSeeConfig =
                UserSession.IsAuthenticated &&
                UserSession.CurrentUser!.Role >= UserRole.Admin;

            var buttons = new List<SquareButton>
                {
                    _btnOverview,
                    _btnFreights,
                    _btnBills
                };

            if (canSeeConfig)
                buttons.Add(_btnConfig);

            buttons.Add(_btnLogout);

            var menuLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = buttons.Count,
                RowCount = 1,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                BackColor = AppColors.Light.Background
            };

            menuLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            float percent = 100f / buttons.Count;

            for (int i = 0; i < buttons.Count; i++)
            {
                menuLayout.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, percent));

                buttons[i].Dock = DockStyle.Fill;
                buttons[i].Margin = Padding.Empty;

                menuLayout.Controls.Add(buttons[i], i, 0);
            }

            _menuPanel!.Controls.Add(menuLayout);
        }

        private void RegisterNavigation()
        {
            _btnOverview.Click += (_, _) => _navigator.Show(new OverviewView());

            _btnFreights.Click += (_, _) => _navigator.Show(new FreightsView());

            _btnBills.Click += (_, _) => _navigator.Show(new BillsView());

            _btnConfig.Click += (_, _) => _navigator.Show(new SettingsView());

            _btnLogout.Click += (_, _) => OnLogout?.Invoke();
        }
    }
}
