using DocumentFormat.OpenXml.Drawing.Charts;
using NTSoluções.Models.Freights;
using NTSoluções.Types;
using NTSoluções.UI.Base;
using NTSoluções.UI.Controls;
using NTSoluções.Utilitys;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;
using Size = System.Drawing.Size;

namespace NTSoluções.UserControls.Freights
{
    internal class AddExpenseForm : BaseForm
    {


        internal readonly TruckModel? _truck;
        internal readonly ExpenseModel? _editingExpense;

        public ExpenseModel Expense { get; private set; } = new();

        private TableLayoutPanel _layout = null!;

        private DateTimePicker dtDate = null!;
        private AppTextBox txtDescription = null!;
        private AppComboBox cbIsInstallment = null!;
        private AppTextBox txtExpenseValue = null!;
        private AppTextBox txtTotalExpenseValue = null!;
        private AppTextBox txtOrigin = null!;
        private AppTextBox txtDestiny = null!;


        private AppButtonSmall btnSave = null!;
        private AppButtonSmall btnCancel = null!;

        internal AddExpenseForm(TruckModel truck)
        {
            Text = "Adicionar Despesa";
            _truck = truck;
            _editingExpense = null;

            ConfigureForm();
            BuildLayout();
        }

        internal AddExpenseForm(TruckModel truck, ExpenseModel expense)
        {
            Text = "Editar Despesa";
            _editingExpense = expense;
            _truck = truck;

            ConfigureForm();
            BuildLayout();
            BindExpense(expense);
        }

        private void ConfigureForm()
        {
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(520, 400);
            Width = 820;
            Height = 600;
            BackColor = AppColors.Light.Primary;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            this.Padding = new Padding(30);
            AutoScroll = false;
        }

        private void BuildLayout()
        {
            var backgroundPanel = new RoundedPanel
            {
                Dock = DockStyle.Fill,
                CornerRadius = 30,
                BackColor = Color.White,
                BorderColor = Color.Gainsboro,
                BorderSize = 2,
            };

            _layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 9,
                Padding = new Padding(12),
                AutoScroll = true
            };

            _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 50));
            _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 50));


            _layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));

            for (int i = 0; i < 7; i++)
                _layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));

            _layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));

            var lblTitle = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = AppColors.LightGreen,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = AppFonts.TitleBold,
                Padding = Padding.Empty
            };

            lblTitle.Text = (_editingExpense == null) ? "Adicionar Despesa" : "Editar Despesa";

            dtDate = new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 0, 8, 0)
            };

            txtDescription = new AppTextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Discriminação",
                Margin = new Padding(4, 0, 8, 0)
            };

            cbIsInstallment = new AppComboBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Parcelamento",
                Margin = new Padding(4, 0, 0, 0),
                ForeColor = AppColors.Light.TextPrimary
            };

            cbIsInstallment.DataSource = new List<string>(["Sim", "Não"]);

            txtOrigin = new AppTextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Origem",
                Margin = new Padding(4, 0, 8, 0)
            };

            txtDestiny = new AppTextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Destino",
                Margin = new Padding(4, 0, 8, 0)
            };

            txtExpenseValue = new AppTextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Valor do da despesa",
                CurrencyOnly = true,
                Margin = new Padding(4, 0, 8, 0)
            };

            txtTotalExpenseValue = new AppTextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Valor total da despesa",
                CurrencyOnly = true,
                Margin = new Padding(4, 0, 8, 0)
            };

            _layout.Controls.Add(lblTitle, 1, 0);
            LayoutHelpers.AddRow(_layout, ["Data", "Discriminação"], [dtDate, txtDescription], 1, null, 1);
            LayoutHelpers.AddRow(_layout, ["Parcelamento", "Valor da despesa", "Valor total"], [cbIsInstallment, txtExpenseValue, txtTotalExpenseValue], 2, null, 1);
            LayoutHelpers.AddRow(_layout, ["Origem", "Destino"], [txtOrigin, txtDestiny], 3, null, 1);

            BuildActions();

            backgroundPanel.Controls.Add(_layout);
            Controls.Add(backgroundPanel);
        }

        private void BuildActions()
        {
            var panel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.RightToLeft,
                Anchor = AnchorStyles.Top,
                AutoSize = true,
                WrapContents = false,
                Padding = new Padding(0, 16, 0, 0)
            };

            btnSave = new AppButtonSmall
            {
                Text = "Salvar",
                Width = 150,
                Margin = new Padding(8, 0, 0, 0)
            };

            btnCancel = new AppButtonSmall
            {
                Text = "Cancelar",
                Width = 150,
                Margin = new Padding(0, 0, 0, 0)
            };

            btnSave.Click += BtnSave_Click;

            btnCancel.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            panel.Controls.Add(btnSave);
            panel.Controls.Add(btnCancel);

            _layout.Controls.Add(panel, 1, 8);
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                ValidateForm();

                bool inst = cbIsInstallment.Text == "Sim";

                Expense = new ExpenseModel
                {
                    TruckId = _truck.Id,
                    TruckPublicId = _truck.PublicId,
                    TruckPlate = _truck.Plate,
                    ExpenseNumber = _editingExpense?.ExpenseNumber ?? 1,
                    Id = _editingExpense?.Id ?? 0,
                    PublicId = _editingExpense?.PublicId ?? "",
                    ExpenseDate = dtDate.Value,
                    Description = txtDescription.Text.Trim(),
                    Origin = txtOrigin.Text.Trim(),
                    Destiny = txtDestiny.Text.Trim(),
                    ExpenseValue = txtExpenseValue.DecimalValue ?? 0,
                    TotalExpenseValue = txtTotalExpenseValue.DecimalValue ?? 0,
                    IsInstallment = inst,

                    CreatedAtUtc = _editingExpense?.CreatedAtUtc ?? DateTime.Now,
                    UpdatedAtUtc = DateTime.Now
                };

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Validação",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void BindExpense(ExpenseModel expense)
        {
            if (expense.ExpenseDate.HasValue)
                dtDate.Value = expense.ExpenseDate.Value;
            txtDescription.Text = expense.Description ?? "";
            txtOrigin.Text = expense.Origin ?? "";
            txtDestiny.Text = expense.Destiny ?? "";

            txtExpenseValue.Text = expense.ExpenseValue.ToString("C2");
            txtTotalExpenseValue.Text = expense.TotalExpenseValue.ToString("C2");

            cbIsInstallment.SelectedItem = expense.IsInstallment ? "Sim" : "Não";
        }

        private void ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtDescription.Text))
                throw new Exception("Discrimine a despesa.");

            if (string.IsNullOrWhiteSpace(txtOrigin.Text))
                throw new Exception("Informe a origem.");

            if (string.IsNullOrWhiteSpace(txtDestiny.Text))
                throw new Exception("Informe o destino.");

            if (string.IsNullOrWhiteSpace(txtExpenseValue.Text))
                throw new Exception("Informe o valor da despesa.");

            if (string.IsNullOrWhiteSpace(txtTotalExpenseValue.Text))
                throw new Exception("Informe o valor total da despesa.");
        }
    }
}
