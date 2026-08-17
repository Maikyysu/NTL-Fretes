using NTSoluções.Models.Freights;
using NTSoluções.Services.Freights;
using NTSoluções.UI.Base;
using NTSoluções.UI.Controls;

namespace NTSoluções.UserControls.Overview
{
    internal class SettingsView : BaseUserControl
    {
        private TableLayoutPanel? _layout;
        private TableLayoutPanel? _header;
        private TableLayoutPanel? _contentLayout;

        private Label? lblTitle;

        internal SettingsView()
        {
            BuildLayout();

        }

        private void BuildLayout()
        {
            _layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1,
                Padding = Padding.Empty,
                Margin = Padding.Empty
            };

            _layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
            _layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            BuildHeader();
            BuildContent();

            Controls.Add(_layout);
        }

        private void BuildHeader()
        {
            _header = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                ColumnCount = 1,
                RowCount = 1
            };

            _header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            var headerBackPanel = new RoundedPanel
            {
                Dock = DockStyle.Fill,
                CornerRadius = 30,
                BackColor = Color.White,
                BorderColor = Color.Gainsboro,
                BorderSize = 2
            };

            lblTitle = new Label
            {
                Text = "Configurações",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };

            headerBackPanel.Controls.Add(lblTitle);

            _header.Controls.Add(headerBackPanel, 0, 0);

            _layout!.Controls.Add(_header, 0, 0);
        }

        private void BuildContent()
        {
            _contentLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 2,
                Padding = new Padding(12),
                Margin = Padding.Empty
            };

            _contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 230));
            _contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            _contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            _contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            _layout!.Controls.Add(_contentLayout, 0, 1);
        }
    }
}
