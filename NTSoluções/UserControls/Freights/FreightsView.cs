using NTSoluções.Models.FinancialSummary;
using NTSoluções.Models.Freights;
using NTSoluções.Models.Reports;
using NTSoluções.Reports.Freights;
using NTSoluções.Services.Expenses;
using NTSoluções.Services.FinancialSummary;
using NTSoluções.Services.Freights;
using NTSoluções.UI.Base;
using NTSoluções.UI.Controls;

namespace NTSoluções.UserControls.Freights;

internal class FreightsView : BaseUserControl
{
    private TableLayoutPanel? _layout;
    private TableLayoutPanel? _header;
    private TableLayoutPanel? _contentLayout;

    private FlowLayoutPanel? _gridActionsPanel;
    private FlowLayoutPanel? _tpActionsPanel;
    private FlowLayoutPanel? _summaryCardsPanel;

    private AppButtonSmall? _btnAddTruck;
    private AppButtonSmall? _btnAddFreightorExpense;
    private AppButtonSmall? _btnViewFreightorExpense;
    private AppButtonSmall? _btnGenerateFreightReport;
    private AppButtonSmall? _btnToggleSummary;

    private Label? lblTitle;

    private Panel? _trucksPanel;
    private Panel? _freightsPanel;
    private DataGridView? _expensesGrid;
    private DataGridView? _freightsGrid;

    private readonly List<TruckModel> _trucks = new();

    private List<FreightModel> _currentFreights = new();
    private List<ExpenseModel> _currentExpenses = new();

    private TruckFinancialSummaryModel? _currentTruckSummary;

    private TruckModel? _selectedTruck;

    private bool _summaryVisible = true;

    internal FreightsView()
    {
        BuildLayout();

        Load += async (_, _) => await LoadTrucksAsync();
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
            RowCount = 1,
        };

        _header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var headerBackPanel = new RoundedPanel
        {
            Dock = DockStyle.Fill,
            CornerRadius = 30,
            BackColor = Color.White,
            BorderColor = Color.Gainsboro,
            BorderSize = 2,
        };

        lblTitle = new Label
        {
            Text = "Fretes",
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
            RowCount = 3,
            ColumnCount = 2,
            Padding = new Padding(12,0,12,12),
            Margin = Padding.Empty
        };

        _contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 230));
        _contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        _contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42)); // Actions Panel
        _contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 110)); // Summary Card
        _contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Grid

        _trucksPanel = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            Padding = new Padding(0, 0, 16, 0),
            Margin = Padding.Empty
        };

        _tpActionsPanel = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Anchor = AnchorStyles.None,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(0, 0, 8, 0),
            Margin = Padding.Empty
        };

        _gridActionsPanel = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Anchor = AnchorStyles.None,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = Padding.Empty,
            Margin = Padding.Empty
        };

        _summaryCardsPanel = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Anchor = AnchorStyles.Top,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            AutoScroll = true,
            Padding = new Padding(0, 0, 0, 4),
            Margin = Padding.Empty
        };

        _freightsPanel = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            Padding = Padding.Empty,
            Margin = Padding.Empty
        };

        _freightsGrid = new DataGridView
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
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
            ColumnHeadersHeight = 30
        };

        _expensesGrid = new DataGridView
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
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
            ColumnHeadersHeight = 30,
            Visible = false
        };

        _btnAddTruck = new AppButtonSmall
        {
            Width = 200,
            Height = 30,
            Text = "Adicionar caminhão",
            Margin = new Padding(0, 0, 8, 0),
        };

        _btnAddFreightorExpense = new AppButtonSmall
        {
            Width = 200,
            Height = 30,
            Text = "Adicionar Frete",
            Margin = new Padding(0, 0, 8, 0),
        };

        _btnViewFreightorExpense = new AppButtonSmall
        {
            Width = 200,
            Height = 30,
            Text = "Ver Despesas",
            Margin = new Padding(0, 0, 8, 0),
        };

        _btnGenerateFreightReport = new AppButtonSmall
        {
            Width = 200,
            Height = 30,
            Text = "Gerar relatório",
            Margin = new Padding(0, 0, 8, 0),
        };

        _btnToggleSummary = new AppButtonSmall
        {
            Width = 200,
            Height = 30,
            Text = "Esconder Resumo",
            Margin = new Padding(0, 0, 8, 0)
        };

        _btnAddTruck.Click += AddTruck_Click;
        _btnAddFreightorExpense.Click += AddFreight_Click;
        _btnViewFreightorExpense.Click += ChangePanel;
        _btnGenerateFreightReport.Click += BtnGenerateFreightReport_Click;
        _btnToggleSummary.Click += ToggleSummary_Click;

        ConfigureGrid();

        _tpActionsPanel.Controls.Add(_btnAddTruck);

        _gridActionsPanel.Controls.Add(_btnAddFreightorExpense);
        _gridActionsPanel.Controls.Add(_btnViewFreightorExpense);
        _gridActionsPanel.Controls.Add(_btnGenerateFreightReport);
        _gridActionsPanel.Controls.Add(_btnToggleSummary);

        _contentLayout.Controls.Add(_tpActionsPanel, 0, 0);

        _contentLayout.Controls.Add(_trucksPanel, 0, 1);
        _contentLayout.SetRowSpan(_trucksPanel, 2);

        _contentLayout.Controls.Add(_gridActionsPanel, 1, 0);
        _contentLayout.Controls.Add(_summaryCardsPanel, 1, 1);

        _freightsPanel.Controls.Add(_freightsGrid);
        _freightsPanel.Controls.Add(_expensesGrid);

        _contentLayout.Controls.Add(_freightsPanel, 1, 2);

        ApplySummaryVisibility();

        _layout!.Controls.Add(_contentLayout, 0, 1);
    }

    private void ToggleSummary_Click(object? sender, EventArgs e)
    {
        _summaryVisible = !_summaryVisible;
        ApplySummaryVisibility();
    }

    private void ApplySummaryVisibility()
    {
        if (_contentLayout == null || _summaryCardsPanel == null || _btnToggleSummary == null)
            return;

        _summaryCardsPanel.Visible = _summaryVisible;

        _contentLayout.RowStyles[1].SizeType = SizeType.Absolute;
        _contentLayout.RowStyles[1].Height = _summaryVisible ? 110 : 0;

        _btnToggleSummary.Text = _summaryVisible
            ? "Esconder Resumo"
            : "Mostrar Resumo";

        _contentLayout.PerformLayout();
    }

    private async void ChangePanel(object? sender = null, EventArgs? e = null)
    {
        if (_freightsGrid == null || _expensesGrid == null)
            return;

        if (_freightsGrid.Visible)
        {
            await ShowExpensesPanelAsync();
            return;
        }

        await ShowFreightsPanelAsync();
    }

    private async Task ShowFreightsPanelAsync()
    {
        if (_freightsGrid == null ||
            _expensesGrid == null ||
            _btnViewFreightorExpense == null ||
            _btnAddFreightorExpense == null)
            return;

        _expensesGrid.Visible = false;
        _freightsGrid.Visible = true;
        _freightsGrid.BringToFront();

        _btnViewFreightorExpense.Text = "Ver Despesas";
        _btnAddFreightorExpense.Text = "Adicionar Frete";

        if (lblTitle != null)
            lblTitle.Text = $"Fretes - {_selectedTruck?.Plate ?? ""}";

        _btnAddFreightorExpense.Click -= AddExpense_Click;
        _btnAddFreightorExpense.Click -= AddFreight_Click;
        _btnAddFreightorExpense.Click += AddFreight_Click;

        await LoadFreightsAsync();
    }

    private async Task ShowExpensesPanelAsync()
    {
        if (_freightsGrid == null ||
            _expensesGrid == null ||
            _btnViewFreightorExpense == null ||
            _btnAddFreightorExpense == null)
            return;

        _freightsGrid.Visible = false;
        _expensesGrid.Visible = true;
        _expensesGrid.BringToFront();

        _btnViewFreightorExpense.Text = "Ver Fretes";
        _btnAddFreightorExpense.Text = "Adicionar Despesa";

        if (lblTitle != null)
            lblTitle.Text = $"Despesas - {_selectedTruck?.Plate ?? ""}";

        _btnAddFreightorExpense.Click -= AddFreight_Click;
        _btnAddFreightorExpense.Click -= AddExpense_Click;
        _btnAddFreightorExpense.Click += AddExpense_Click;

        await LoadExpensesAsync();
    }

    private async void BtnGenerateFreightReport_Click(object? sender, EventArgs e)
    {
        if (_selectedTruck == null)
        {
            MessageBox.Show("Selecione um caminhão primeiro.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_currentFreights == null || !_currentFreights.Any())
        {
            MessageBox.Show("Não há fretes para gerar relatório.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var sfd = new SaveFileDialog
        {
            Filter = "Planilha Excel (*.xlsx)|*.xlsx",
            FileName = $"Relatorio_Fretes_{_selectedTruck.Plate}_{DateTime.Now:yyyyMMdd}.xlsx",
            Title = "Salvar Relatório de Fretes"
        };

        if (sfd.ShowDialog() == DialogResult.OK)
        {
            try
            {
                _currentExpenses = await ExpenseService.GetByTruckAsync(_selectedTruck.PublicId);

                var reportData = new FreightReportModel
                {
                    TruckPlate = _selectedTruck.Plate,
                    Freights = _currentFreights,
                    Expenses = _currentExpenses
                };

                FreightReportService.Generate(reportData, sfd.FileName);

                MessageBox.Show(
                    "Relatório gerado com sucesso!",
                    "Sucesso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erro ao gerar relatório: {ex.Message}",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }

    private async void AddTruck_Click(object? sender, EventArgs e)
    {
        var form = new AddTruckForm();

        if (form.ShowDialog() == DialogResult.OK)
        {
            await TruckService.CreateAsync(form.Truck);
            await LoadTrucksAsync();
        }
    }

    private async void AddFreight_Click(object? sender, EventArgs e)
    {
        if (_selectedTruck == null)
        {
            MessageBox.Show(
                "Selecione um caminhão primeiro.",
                "Fretes",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        var form = new AddFreightForm(_selectedTruck);

        if (form.ShowDialog() == DialogResult.OK)
        {
            await FreightService.CreateAsync(form.Freight);
            await LoadFreightsAsync();
            await LoadTruckFinancialSummaryAsync();
        }
    }

    private async void AddExpense_Click(object? sender, EventArgs e)
    {
        if (_selectedTruck == null)
        {
            MessageBox.Show(
                "Selecione um caminhão primeiro.",
                "Fretes",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        var form = new AddExpenseForm(_selectedTruck);

        if (form.ShowDialog() == DialogResult.OK)
        {
            await ExpenseService.CreateAsync(form.Expense);
            await LoadExpensesAsync();
            await LoadTruckFinancialSummaryAsync();
        }
    }

    private void ConfigureGrid()
    {
        ConfigureFreightsGrid();
        ConfigureExpensesGrid();
    }

    private void ConfigureFreightsGrid()
    {
        if (_freightsGrid == null)
            return;

        _freightsGrid.Columns.Clear();

        AddTextColumn(_freightsGrid, "TripNumber", "Nº Viagem", 100);
        AddTextColumn(_freightsGrid, "DriverName", "Motorista", 130);
        AddTextColumn(_freightsGrid, "Cargo", "Carga", 120);
        AddTextColumn(_freightsGrid, "Origin", "Origem", 140);
        AddTextColumn(_freightsGrid, "Destiny", "Destino", 140);
        AddTextColumn(_freightsGrid, "QuantityText", "Quantidade", 100);
        AddTextColumn(_freightsGrid, "LoadDateText", "Data Carga", 105);
        AddTextColumn(_freightsGrid, "UnloadDateText", "Data Descarga", 115);
        AddTextColumn(_freightsGrid, "FreightValueText", "Valor Frete", 110);
        AddTextColumn(_freightsGrid, "DriverCommissionText", "Comissão", 105);
        AddTextColumn(_freightsGrid, "ScreeningValueText", "Triagem", 95);
        AddTextColumn(_freightsGrid, "ArlaValueText", "Arla", 85);
        AddTextColumn(_freightsGrid, "DieselValueText", "Diesel", 95);
        AddTextColumn(_freightsGrid, "DieselLitersText", "Litros", 80);
        AddTextColumn(_freightsGrid, "InitialKmText", "KM Inicial", 95);
        AddTextColumn(_freightsGrid, "FinalKmText", "KM Final", 95);
        AddTextColumn(_freightsGrid, "KmDrivenText", "KM Rodado", 100);
        AddTextColumn(_freightsGrid, "KmPerLiterText", "Média Km/L", 105);
        AddTextColumn(_freightsGrid, "TotalProfitText", "Lucro", 110);

        _freightsGrid.CellMouseDown -= FreightsGrid_CellMouseDown;
        _freightsGrid.CellMouseDown += FreightsGrid_CellMouseDown;
    }

    private void ConfigureExpensesGrid()
    {
        if (_expensesGrid == null)
            return;

        _expensesGrid.Columns.Clear();

        AddTextColumn(_expensesGrid, "ExpenseNumber", "Nº Despesa", 100);
        AddTextColumn(_expensesGrid, "Date", "Data", 130);
        AddTextColumn(_expensesGrid, "Description", "Discriminação", 160);
        AddTextColumn(_expensesGrid, "Installment", "Parcelamento", 140);
        AddTextColumn(_expensesGrid, "Value", "Valor", 100);
        AddTextColumn(_expensesGrid, "TotalValue", "Valor total", 100);
        AddTextColumn(_expensesGrid, "Origin", "Origem", 100);
        AddTextColumn(_expensesGrid, "Destiny", "Destino", 100);
    }

    private void AddTextColumn(
        DataGridView grid,
        string propertyName,
        string header,
        int width)
    {
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = propertyName,
            HeaderText = header,
            Width = width,
            SortMode = DataGridViewColumnSortMode.Automatic
        });
    }

    private void FreightsGrid_CellMouseDown(
        object? sender,
        DataGridViewCellMouseEventArgs e)
    {
        if (e.Button != MouseButtons.Right || e.RowIndex < 0)
            return;

        _freightsGrid!.ClearSelection();
        _freightsGrid.Rows[e.RowIndex].Selected = true;

        var row = (FreightGridRow)_freightsGrid.Rows[e.RowIndex].DataBoundItem!;

        ShowFreightContextMenu(row, Cursor.Position);
    }

    private void ShowFreightContextMenu(
        FreightGridRow row,
        Point location)
    {
        var menu = new ContextMenuStrip();

        var editItem = new ToolStripMenuItem("Editar");
        var deleteItem = new ToolStripMenuItem("Excluir");

        editItem.Click += async (_, _) =>
        {
            await EditFreightAsync(row.PublicId);
        };

        deleteItem.Click += async (_, _) =>
        {
            await DeleteFreightAsync(row.PublicId);
        };

        menu.Items.Add(editItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(deleteItem);

        menu.Show(location);
    }

    private async Task LoadFreightsAsync()
    {
        if (_selectedTruck == null)
        {
            ClearFreights();
            return;
        }

        ShowLoading("Carregando fretes...");

        try
        {
            var freights = await FreightService.GetByTruckAsync(
                _selectedTruck.PublicId);

            _currentFreights = freights;

            RenderFreights(freights);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Erro ao carregar fretes",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            HideLoading();
        }
    }

    private async Task LoadExpensesAsync()
    {
        if (_selectedTruck == null)
        {
            ClearExpenses();
            return;
        }

        ShowLoading("Carregando despesas...");

        try
        {
            var expenses = await ExpenseService.GetByTruckAsync(
                _selectedTruck.PublicId);

            _currentExpenses = expenses;

            RenderExpenses(expenses);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Erro ao carregar despesas",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            HideLoading();
        }
    }

    private async Task LoadTruckFinancialSummaryAsync()
    {
        if (_selectedTruck == null)
        {
            ClearSummaryCards();
            return;
        }

        try
        {
            var summary = await FinancialSummaryService.GetTruckSummaryAsync(
                _selectedTruck.PublicId);

            _currentTruckSummary = summary;

            if (summary == null)
            {
                ClearSummaryCards();
                return;
            }

            RenderTruckSummaryCards(summary);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Erro ao carregar resumo financeiro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void RenderTruckSummaryCards(
        TruckFinancialSummaryModel summary)
    {
        if (_summaryCardsPanel == null)
            return;

        _summaryCardsPanel.SuspendLayout();
        _summaryCardsPanel.Controls.Clear();

        _summaryCardsPanel.Controls.Add(new SummaryCard
        {
            TitleText = "Lucro bruto dos fretes",
            ValueText = summary.GrossFreightTotal.ToString("C2"),
            SubtitleText = $"{summary.FreightCount} frete(s)",
            ValueColor = Color.ForestGreen
        });

        _summaryCardsPanel.Controls.Add(new SummaryCard
        {
            TitleText = "Lucro líquido dos fretes",
            ValueText = summary.NetFreightTotal.ToString("C2"),
            SubtitleText = "Frete - comissão - triagem - arla - diesel",
            ValueColor = Color.DarkGreen
        });

        _summaryCardsPanel.Controls.Add(new SummaryCard
        {
            TitleText = "Total de despesas",
            ValueText = summary.ExpenseTotal.ToString("C2"),
            SubtitleText = $"{summary.ExpenseCount} despesa(s)",
            ValueColor = Color.Firebrick
        });

        _summaryCardsPanel.Controls.Add(new SummaryCard
        {
            TitleText = "Lucro líquido do caminhão",
            ValueText = summary.TruckNetProfit.ToString("C2"),
            SubtitleText = "Lucro líquido dos fretes - despesas",
            ValueColor = summary.TruckNetProfit >= 0
                ? Color.DarkGreen
                : Color.Firebrick
        });

        _summaryCardsPanel.ResumeLayout();
    }

    private void ClearSummaryCards()
    {
        _currentTruckSummary = null;

        if (_summaryCardsPanel != null)
            _summaryCardsPanel.Controls.Clear();
    }

    private void RenderExpenses(List<ExpenseModel> expenses)
    {
        if (_expensesGrid == null)
            return;

        var rows = expenses
            .OrderBy(x => x.ExpenseNumber)
            .Select(ExpenseGridRow.FromModel)
            .ToList();

        _expensesGrid.DataSource = rows;
    }

    private void ClearExpenses()
    {
        _currentExpenses.Clear();

        if (_expensesGrid != null)
            _expensesGrid.DataSource = new List<ExpenseGridRow>();
    }

    private async Task EditFreightAsync(string publicId)
    {
        var freight = _currentFreights
            .FirstOrDefault(x => x.PublicId == publicId);

        if (freight == null)
            return;

        var form = new AddFreightForm(
            _selectedTruck!,
            freight);

        if (form.ShowDialog() == DialogResult.OK)
        {
            await FreightService.UpdateAsync(form.Freight);

            await LoadFreightsAsync();
            await LoadTruckFinancialSummaryAsync();
        }
    }

    private async Task DeleteFreightAsync(string publicId)
    {
        var result = MessageBox.Show(
            "Deseja excluir este frete?",
            "Confirmação",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result != DialogResult.Yes)
            return;

        await FreightService.DeleteAsync(publicId);

        await LoadFreightsAsync();
        await LoadTruckFinancialSummaryAsync();
    }

    private async Task LoadTrucksAsync()
    {
        ShowLoading("Carregando caminhões...");

        try
        {
            _trucks.Clear();

            var trucks = await TruckService.GetAllAsync();

            _trucks.AddRange(trucks);

            RenderTruckCards();

            if (_trucks.Count > 0)
            {
                await SelectTruckAsync(_trucks[0]);
            }
            else
            {
                ClearFreights();
                ClearExpenses();
                ClearSummaryCards();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Erro ao carregar caminhões",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            HideLoading();
        }
    }

    private void RenderTruckCards()
    {
        if (_trucksPanel == null)
            return;

        _trucksPanel.SuspendLayout();
        _trucksPanel.Controls.Clear();

        foreach (var truck in _trucks)
        {
            var card = new TruckCard(truck);

            card.OnOpen += async () =>
                await SelectTruckAsync(truck);

            ConfigureTruckContextMenu(card);

            _trucksPanel.Controls.Add(card);

            card.BringToFront();
        }

        _trucksPanel.ResumeLayout();
    }

    private void ConfigureTruckContextMenu(TruckCard card)
    {
        var menu = new ContextMenuStrip();

        var editItem = new ToolStripMenuItem("Editar");
        var deleteItem = new ToolStripMenuItem("Excluir");

        editItem.Click += async (_, _) =>
        {
            var form = new AddTruckForm(card.Truck);

            if (form.ShowDialog() == DialogResult.OK)
            {
                await TruckService.UpdateAsync(form.Truck);
                await LoadTrucksAsync();
            }
        };

        deleteItem.Click += async (_, _) =>
        {
            var result = MessageBox.Show(
                $"Deseja excluir o caminhão {card.Truck.Plate}?",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            await TruckService.DeleteAsync(card.Truck.PublicId);

            await LoadTrucksAsync();
        };

        menu.Items.Add(editItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(deleteItem);

        card.ContextMenuStrip = menu;
    }

    private async Task SelectTruckAsync(TruckModel truck)
    {
        _selectedTruck = truck;

        await ShowFreightsPanelAsync();
        await LoadTruckFinancialSummaryAsync();
    }

    private void RenderFreights(List<FreightModel> freights)
    {
        if (_freightsGrid == null)
            return;

        var rows = freights
            .OrderBy(x => x.TripNumber)
            .Select(FreightGridRow.FromModel)
            .ToList();

        _freightsGrid.DataSource = rows;
    }

    private void ClearFreights()
    {
        _currentFreights.Clear();

        if (lblTitle != null)
            lblTitle.Text = "Fretes";

        if (_freightsGrid != null)
            _freightsGrid.DataSource = new List<FreightGridRow>();
    }

    private sealed class ExpenseGridRow
    {
        public string PublicId { get; set; } = "";

        public int ExpenseNumber { get; set; }

        public string Date { get; set; } = "";
        public string Description { get; set; } = "";
        public string Installment { get; set; } = "";
        public string Value { get; set; } = "";
        public string TotalValue { get; set; } = "";
        public string Origin { get; set; } = "";
        public string Destiny { get; set; } = "";

        public static ExpenseGridRow FromModel(ExpenseModel model)
        {
            return new ExpenseGridRow
            {
                PublicId = model.PublicId,

                ExpenseNumber = model.ExpenseNumber,

                Date = FormatDate(model.ExpenseDate),
                Description = model.Description,
                Installment = model.IsInstallment ? "Sim" : "Não",
                Value = model.ExpenseValue.ToString("C2"),
                TotalValue = model.TotalExpenseValue.ToString("C2"),
                Origin = model.Origin,
                Destiny = model.Destiny
            };
        }

        private static string FormatDate(DateTime? date)
        {
            return date.HasValue
                ? date.Value.ToString("dd/MM/yyyy")
                : "-";
        }
    }

    private sealed class FreightGridRow
    {
        public string PublicId { get; set; } = "";

        public int TripNumber { get; set; }
        public string DriverName { get; set; } = "";
        public string Cargo { get; set; } = "";
        public string Origin { get; set; } = "";
        public string Destiny { get; set; } = "";

        public string QuantityText { get; set; } = "";
        public string LoadDateText { get; set; } = "";
        public string UnloadDateText { get; set; } = "";

        public string FreightValueText { get; set; } = "";
        public string DriverCommissionText { get; set; } = "";
        public string ScreeningValueText { get; set; } = "";
        public string ArlaValueText { get; set; } = "";
        public string DieselValueText { get; set; } = "";
        public string DieselLitersText { get; set; } = "";

        public string InitialKmText { get; set; } = "";
        public string FinalKmText { get; set; } = "";
        public string KmDrivenText { get; set; } = "";
        public string KmPerLiterText { get; set; } = "";

        public string TotalProfitText { get; set; } = "";

        public static FreightGridRow FromModel(FreightModel model)
        {
            return new FreightGridRow
            {
                PublicId = model.PublicId,

                TripNumber = model.TripNumber,
                DriverName = model.DriverName,
                Cargo = model.Cargo,
                Origin = model.Origin,
                Destiny = model.Destiny,

                QuantityText = $"{model.Quantity:N2} {model.QuantityUnit.GetDescription()}",
                LoadDateText = FormatDate(model.LoadDate),
                UnloadDateText = FormatDate(model.UnloadDate),

                FreightValueText = model.FreightValue.ToString("C2"),
                DriverCommissionText = model.DriverCommission.ToString("C2"),
                ScreeningValueText = model.ScreeningValue.ToString("C2"),
                ArlaValueText = model.ArlaValue.ToString("C2"),
                DieselValueText = model.DieselValue.ToString("C2"),
                DieselLitersText = model.DieselLiters.ToString("N2"),

                InitialKmText = model.InitialKm.ToString("N0"),
                FinalKmText = model.FinalKm.ToString("N0"),
                KmDrivenText = model.KmDriven.ToString("N0"),
                KmPerLiterText = model.KmPerLiter.ToString("N2"),

                TotalProfitText = model.TotalProfit.ToString("C2")
            };
        }

        private static string FormatDate(DateTime? date)
        {
            return date.HasValue
                ? date.Value.ToString("dd/MM/yyyy")
                : "-";
        }
    }
}