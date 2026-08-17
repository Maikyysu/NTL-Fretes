using NTSoluções.Models.FinancialSummary;
using NTSoluções.Services.FinancialSummary;
using NTSoluções.UI.Base;
using NTSoluções.UI.Controls;

namespace NTSoluções.UserControls.Overview
{
    internal class OverviewView : BaseUserControl
    {
        private TableLayoutPanel? _layout;
        private TableLayoutPanel? _header;
        private TableLayoutPanel? _contentLayout;

        private FlowLayoutPanel? _actionsPanel;
        private FlowLayoutPanel? _summaryCardsPanel;

        private DataGridView? _trucksSummaryGrid;

        private AppButtonSmall? _btnRefresh;

        private Label? lblTitle;
        private Label? lblGridTitle;

        private CompanyFinancialSummaryModel? _companySummary;
        private List<TruckFinancialSummaryModel> _truckSummaries = new();

        internal OverviewView()
        {
            BuildLayout();

            Load += async (_, _) => await LoadOverviewAsync();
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
                Text = "Visão Geral",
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
                RowCount = 4,
                ColumnCount = 1,
                Padding = new Padding(12, 0, 12, 12),
                Margin = Padding.Empty
            };

            _contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            _contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));  // ações
            _contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 110)); // cards
            _contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));  // título da grid
            _contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // grid

            _actionsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Padding = Padding.Empty,
                Margin = Padding.Empty
            };

            _btnRefresh = new AppButtonSmall
            {
                Width = 160,
                Height = 30,
                Text = "Atualizar",
                Margin = new Padding(0, 0, 0, 0)
            };

            _btnRefresh.Click += async (_, _) => await LoadOverviewAsync();

            _actionsPanel.Controls.Add(_btnRefresh);

            _summaryCardsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(0, 0, 0, 4),
                Margin = Padding.Empty
            };

            lblGridTitle = new Label
            {
                Text = "Resumo por caminhão",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 35, 35),
                BackColor = Color.Transparent,
                Padding = new Padding(4, 0, 0, 0)
            };

            _trucksSummaryGrid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoGenerateColumns = false,
                RowHeadersVisible = false,
                BorderStyle = BorderStyle.FixedSingle,
                BackgroundColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeight = 30
            };

            ConfigureGrid();

            _contentLayout.Controls.Add(_actionsPanel, 0, 0);
            _contentLayout.Controls.Add(_summaryCardsPanel, 0, 1);
            _contentLayout.Controls.Add(lblGridTitle, 0, 2);
            _contentLayout.Controls.Add(_trucksSummaryGrid, 0, 3);

            _layout!.Controls.Add(_contentLayout, 0, 1);
        }

        private void ConfigureGrid()
        {
            if (_trucksSummaryGrid == null)
                return;

            _trucksSummaryGrid.Columns.Clear();

            AddTextColumn(_trucksSummaryGrid, "TruckPlate", "Caminhão", 120);
            AddTextColumn(_trucksSummaryGrid, "FreightCount", "Fretes", 80);
            AddTextColumn(_trucksSummaryGrid, "ExpenseCount", "Despesas", 90);
            AddTextColumn(_trucksSummaryGrid, "GrossFreightTotalText", "Lucro Bruto", 140);
            AddTextColumn(_trucksSummaryGrid, "NetFreightTotalText", "Lucro Líq. Fretes", 150);
            AddTextColumn(_trucksSummaryGrid, "ExpenseTotalText", "Total Despesas", 140);
            AddTextColumn(_trucksSummaryGrid, "TruckNetProfitText", "Lucro Líq. Caminhão", 170);

            _trucksSummaryGrid.CellFormatting -= TrucksSummaryGrid_CellFormatting;
            _trucksSummaryGrid.CellFormatting += TrucksSummaryGrid_CellFormatting;
        }

        private void AddTextColumn(
            DataGridView grid,
            string propertyName,
            string header,
            float fillWeight,
            int minimumWidth = 70)
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = propertyName,
                HeaderText = header,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = fillWeight,
                MinimumWidth = minimumWidth,
                SortMode = DataGridViewColumnSortMode.Automatic
            });
        }

        private async Task LoadOverviewAsync()
        {
            ShowLoading("Carregando visão geral...");

            try
            {
                var companySummaryTask = FinancialSummaryService.GetCompanySummaryAsync();
                var truckSummariesTask = FinancialSummaryService.GetTruckSummariesAsync();

                await Task.WhenAll(companySummaryTask, truckSummariesTask);

                _companySummary = companySummaryTask.Result;
                _truckSummaries = truckSummariesTask.Result;

                RenderCompanySummaryCards(_companySummary);
                RenderTruckSummaries(_truckSummaries);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Erro ao carregar visão geral",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                HideLoading();
            }
        }

        private void RenderCompanySummaryCards(
            CompanyFinancialSummaryModel summary)
        {
            if (_summaryCardsPanel == null)
                return;

            _summaryCardsPanel.SuspendLayout();
            _summaryCardsPanel.Controls.Clear();

            _summaryCardsPanel.Controls.Add(new SummaryCard
            {
                Width = 260,
                Height = 95,
                TitleText = "Lucro bruto geral",
                ValueText = summary.GrossFreightTotal.ToString("C2"),
                SubtitleText = $"{summary.FreightCount} frete(s)",
                ValueColor = Color.ForestGreen
            });

            _summaryCardsPanel.Controls.Add(new SummaryCard
            {
                Width = 260,
                Height = 95,
                TitleText = "Lucro líquido dos fretes",
                ValueText = summary.NetFreightTotal.ToString("C2"),
                SubtitleText = "Fretes - custos internos",
                ValueColor = Color.DarkGreen
            });

            _summaryCardsPanel.Controls.Add(new SummaryCard
            {
                Width = 260,
                Height = 95,
                TitleText = "Total de despesas",
                ValueText = summary.ExpenseTotal.ToString("C2"),
                SubtitleText = $"{summary.ExpenseCount} despesa(s)",
                ValueColor = Color.Firebrick
            });

            _summaryCardsPanel.Controls.Add(new SummaryCard
            {
                Width = 260,
                Height = 95,
                TitleText = "Lucro líquido geral",
                ValueText = summary.CompanyNetProfit.ToString("C2"),
                SubtitleText = $"{summary.TruckCount} caminhão(ões)",
                ValueColor = summary.CompanyNetProfit >= 0
                    ? Color.DarkGreen
                    : Color.Firebrick
            });

            _summaryCardsPanel.ResumeLayout();
        }

        private void RenderTruckSummaries(
            List<TruckFinancialSummaryModel> summaries)
        {
            if (_trucksSummaryGrid == null)
                return;

            var rows = summaries
                .OrderBy(x => x.TruckPlate)
                .Select(TruckSummaryGridRow.FromModel)
                .ToList();

            _trucksSummaryGrid.DataSource = rows;
        }

        private void TrucksSummaryGrid_CellFormatting(
            object? sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (_trucksSummaryGrid == null || e.RowIndex < 0)
                return;

            if (_trucksSummaryGrid.Rows[e.RowIndex].DataBoundItem is not TruckSummaryGridRow row)
                return;

            string columnName = _trucksSummaryGrid.Columns[e.ColumnIndex].DataPropertyName;

            if (columnName == "TruckNetProfitText")
            {
                e.CellStyle.ForeColor = row.TruckNetProfit >= 0
                    ? Color.DarkGreen
                    : Color.Firebrick;

                e.CellStyle.Font = new Font(
                    _trucksSummaryGrid.Font,
                    FontStyle.Bold);
            }

            if (columnName == "ExpenseTotalText")
            {
                e.CellStyle.ForeColor = Color.Firebrick;
            }

            if (columnName == "GrossFreightTotalText" ||
                columnName == "NetFreightTotalText")
            {
                e.CellStyle.ForeColor = Color.DarkGreen;
            }
        }

        private sealed class TruckSummaryGridRow
        {
            public string TruckPublicId { get; set; } = "";
            public string TruckPlate { get; set; } = "";

            public int FreightCount { get; set; }
            public int ExpenseCount { get; set; }

            public decimal GrossFreightTotal { get; set; }
            public decimal NetFreightTotal { get; set; }
            public decimal ExpenseTotal { get; set; }
            public decimal TruckNetProfit { get; set; }

            public string GrossFreightTotalText { get; set; } = "";
            public string NetFreightTotalText { get; set; } = "";
            public string ExpenseTotalText { get; set; } = "";
            public string TruckNetProfitText { get; set; } = "";

            public static TruckSummaryGridRow FromModel(
                TruckFinancialSummaryModel model)
            {
                return new TruckSummaryGridRow
                {
                    TruckPublicId = model.TruckPublicId,
                    TruckPlate = model.TruckPlate,

                    FreightCount = model.FreightCount,
                    ExpenseCount = model.ExpenseCount,

                    GrossFreightTotal = model.GrossFreightTotal,
                    NetFreightTotal = model.NetFreightTotal,
                    ExpenseTotal = model.ExpenseTotal,
                    TruckNetProfit = model.TruckNetProfit,

                    GrossFreightTotalText = model.GrossFreightTotal.ToString("C2"),
                    NetFreightTotalText = model.NetFreightTotal.ToString("C2"),
                    ExpenseTotalText = model.ExpenseTotal.ToString("C2"),
                    TruckNetProfitText = model.TruckNetProfit.ToString("C2")
                };
            }
        }
    }
}