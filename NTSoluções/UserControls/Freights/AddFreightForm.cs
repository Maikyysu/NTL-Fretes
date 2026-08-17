using NTSoluções.Models.Freights;
using NTSoluções.Types;
using NTSoluções.UI.Base;
using NTSoluções.UI.Controls;
using NTSoluções.Utilitys;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace NTSoluções.UserControls.Freights
{
    internal class AddFreightForm : BaseForm
    {


        internal readonly TruckModel? _truck;
        internal readonly FreightModel? _editingFreight;

        public FreightModel Freight { get; private set; } = new();

        private TableLayoutPanel _layout = null!;

        private AppTextBox txtDriver = null!;
        private AppTextBox txtLoad = null!;
        private AppTextBox txtOrigin = null!;
        private AppTextBox txtDestiny = null!;
        private AppTextBox txtQuantity = null!;
        private AppComboBox cbUnity = null!;

        private DateTimePicker dtLoadingDate = null!;
        private DateTimePicker dtUnLoadingDate = null!;

        private AppTextBox txtFreightValue = null!;
        private AppTextBox txtPercentComission = null!;
        private AppTextBox lblComissionValue = null!;

        private AppTextBox txtScreening = null!;
        private AppTextBox txtArla = null!;
        private AppTextBox txtDieselValue = null!;
        private AppTextBox txtDieselLitters = null!;

        private AppTextBox txtInitialKm = null!;
        private AppTextBox txtFinalKm = null!;
        private AppTextBox lblKmRoamed = null!;


        private AppButtonSmall btnSave = null!;
        private AppButtonSmall btnCancel = null!;

        internal AddFreightForm(TruckModel truck)
        {
            Text = "Adicionar Frete";
            _truck = truck;
            _editingFreight = null;

            ConfigureForm();
            BuildLayout();
        }

        internal AddFreightForm(TruckModel truck, FreightModel freight)
        {
            Text = "Editar Frete";
            _editingFreight = freight;
            _truck = truck;

            ConfigureForm();
            BuildLayout();
            BindFreight(freight);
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

            lblTitle.Text = (_editingFreight == null) ? "Adicionar Frete" : "Editar Frete";

            txtDriver = new AppTextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Motorista",
                Margin = new Padding(4, 0, 8, 0)
            };

            txtLoad = new AppTextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Carga",
                Margin = new Padding(4, 0, 0, 0)
            };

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

            txtQuantity = new AppTextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Quantidade",
                Margin = new Padding(4, 0, 8, 0)
            };

            cbUnity = new AppComboBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Unidade",
                Margin = new Padding(4, 0, 0, 0),
                ForeColor = AppColors.Light.TextPrimary
            };

            cbUnity.DataSource = EnumExtensions.ToComboBoxList<FreightQuantityUnit>();

            dtLoadingDate = new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 0, 8, 0)
            };

            dtUnLoadingDate = new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 0, 0, 0)
            };

            txtFreightValue = new AppTextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Valor do Frete",
                CurrencyOnly = true,
                Margin = new Padding(4, 0, 8, 0)
            };

            txtPercentComission= new AppTextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Porcentagem da comissão",
                IsPercentage = true,
                Margin = new Padding(4, 0, 8, 0)
            };

            lblComissionValue = new AppTextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "R$ 0,00",
                ReadOnly = true,
                Margin = new Padding(4, 0, 0, 0)
            };

            txtScreening = new AppTextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Triagem",
                Margin = new Padding(4, 0, 8, 0)
            };

            txtArla = new AppTextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Arla",
                Margin = new Padding(4, 0, 0, 0)
            };

            txtDieselValue = new AppTextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Valor gasto com Diesel",
                CurrencyOnly = true,
                Margin = new Padding(4, 0, 8, 0)
            };

            txtDieselLitters = new AppTextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Diesel em litros",
                Margin = new Padding(4, 0, 0, 0)
            };

            txtInitialKm = new AppTextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Kilometragem Inicial",
                Margin = new Padding(4, 0, 8, 0)
            };

            txtFinalKm = new AppTextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Kilometragem Final",
                Margin = new Padding(4, 0, 8, 0)
            };

            lblKmRoamed = new AppTextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "0,0",
                ReadOnly = true,
                Margin = new Padding(4, 0, 0, 0),
            };

            txtFreightValue.TextChanged += (_, _) => UpdateCommissionValue();
            txtPercentComission.TextChanged += (_, _) => UpdateCommissionValue();

            txtInitialKm.TextChanged += (_, _) => UpdateKmRoamed();
            txtFinalKm.TextChanged += (_, _) => UpdateKmRoamed();

            _layout.Controls.Add(lblTitle, 1, 0);
            LayoutHelpers.AddRow(_layout, ["Motorista", "Carga"], [txtDriver, txtLoad], 1, null, 1);
            LayoutHelpers.AddRow(_layout, ["Origem", "Destino", "Quantidade", "Unidade de medida"], [txtOrigin, txtDestiny, txtQuantity, cbUnity], 2, null, 1);
            LayoutHelpers.AddRow(_layout, ["Data de carregamento", "Data de descarregamento"], [dtLoadingDate, dtUnLoadingDate], 3, null, 1);
            LayoutHelpers.AddRow(_layout, ["Valor do frete", "Porcentagem da comissão", "Valor da comissão"], [txtFreightValue, txtPercentComission, lblComissionValue], 4, null, 1);
            LayoutHelpers.AddRow(_layout, ["Triagem", "Arla"], [txtScreening, txtArla], 5, null, 1);
            LayoutHelpers.AddRow(_layout, ["Valor gasto com diesel", "Litros de Diesel"], [txtDieselValue, txtDieselLitters], 6, null, 1);
            LayoutHelpers.AddRow(_layout, ["Kilometragem Inicial", "Kilometragem Final", "Kilometros Rodados"], [txtInitialKm, txtFinalKm, lblKmRoamed], 7, null, 1);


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

                Freight = new FreightModel
                {
                    TruckId = _truck.Id,
                    TruckPublicId = _truck.PublicId,
                    TruckPlate = _truck.Plate,
                    TripNumber = _editingFreight?.TripNumber ?? 1,
                    Id = _editingFreight?.Id ?? 0,
                    PublicId = _editingFreight?.PublicId ?? "",
                    DriverName = txtDriver.Text.Trim(),
                    Cargo = txtLoad.Text.Trim(),
                    Origin = txtOrigin.Text.Trim(),
                    Destiny = txtDestiny.Text.Trim(),
                    Quantity = txtQuantity.DecimalValue ?? 0,
                    QuantityUnit = cbUnity.GetSelectedValue<FreightQuantityUnit>() ?? FreightQuantityUnit.Tons,

                    FreightValue = txtFreightValue.DecimalValue ?? 0,
                    DriverCommission = lblComissionValue.DecimalValue ?? 0,
                    ScreeningValue = txtScreening.DecimalValue ?? 0,
                    ArlaValue = txtArla.DecimalValue ?? 0,
                    DieselValue = txtDieselValue.DecimalValue ?? 0,
                    DieselLiters = txtDieselLitters.DecimalValue ?? 0,
                    InitialKm = txtInitialKm.DecimalValue ?? 0,
                    FinalKm = txtFinalKm.DecimalValue ?? 0,
                    KmDriven = lblKmRoamed.DecimalValue ?? 0,
                    LoadDate = dtLoadingDate.Value,
                    UnloadDate = dtUnLoadingDate.Value,

                    CreatedAtUtc = _editingFreight?.CreatedAtUtc ?? DateTime.Now,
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

        private void UpdateCommissionValue()
        {
            decimal freightValue = txtFreightValue.DecimalValue ?? 0;
            decimal commissionPercent = txtPercentComission.DecimalValue ?? 0;

            decimal commissionValue = freightValue * (commissionPercent / 100m);

            lblComissionValue.Text = commissionValue.ToString("C2");
        }

        private void FreightFields_TextChanged(object? sender, EventArgs e)
        {
            UpdateCommissionValue();
        }

        private void KmFields_TextChanged(object? sender, EventArgs e)
        {
            UpdateKmRoamed();
        }

        private void UpdateKmRoamed()
        {
            decimal initialKm = txtInitialKm.DecimalValue ?? 0;
            decimal finalKm = txtFinalKm.DecimalValue ?? 0;

            decimal kmRoamed = finalKm - initialKm;

            if (kmRoamed < 0)
                kmRoamed = 0;

            lblKmRoamed.Text = kmRoamed.ToString("N0");
        }

        private void BindFreight(FreightModel freight)
        {
            txtDriver.Text = freight.DriverName ?? "";
            txtLoad.Text = freight.Cargo ?? "";
            txtOrigin.Text = freight.Origin ?? "";
            txtDestiny.Text = freight.Destiny ?? "";
            txtQuantity.Text = (freight.Quantity).ToString() ?? "";

            if (freight.LoadDate.HasValue)
                dtLoadingDate.Value = freight.LoadDate.Value;

            if (freight.UnloadDate.HasValue)
                dtUnLoadingDate.Value = freight.UnloadDate.Value;

            txtFreightValue.Text = freight.FreightValue.ToString("C2");
            // Proteção extra caso o FreightValue seja 0 (evita erro de divisão por zero)
            if (freight.FreightValue > 0)
                txtPercentComission.Text = ((freight.DriverCommission / freight.FreightValue)).ToString("0.##%");
            else
                txtPercentComission.Text = "0%";

            txtScreening.Text = freight.ScreeningValue.ToString("C2");
            txtArla.Text = freight.ArlaValue.ToString("C2");
            txtDieselValue.Text = freight.DieselValue.ToString("C2");
            txtDieselLitters.Text = freight.DieselLiters.ToString("0.####");
            txtInitialKm.Text = freight.InitialKm.ToString("0.##");
            txtFinalKm.Text = freight.FinalKm.ToString("0.##");

            foreach (var item in cbUnity.Items)
            {
                if (item is EnumExtensions.ComboItem<FreightQuantityUnit> comboItem)
                {
                    if (comboItem.Value.HasValue && comboItem.Value.Value == freight.QuantityUnit)
                    {
                        cbUnity.SelectedItem = comboItem;
                        break;
                    }
                }
            }

            UpdateCommissionValue();
            UpdateKmRoamed();
        }

        private void ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtDriver.Text))
                throw new Exception("Informe o motorista.");

            if (string.IsNullOrWhiteSpace(txtLoad.Text))
                throw new Exception("Informe a carga.");

            if (string.IsNullOrWhiteSpace(txtOrigin.Text))
                throw new Exception("Informe a origem.");

            if (string.IsNullOrWhiteSpace(txtDestiny.Text))
                throw new Exception("Informe o destino.");

            if (string.IsNullOrWhiteSpace(txtQuantity.Text))
                throw new Exception("Informe a quantidade.");
        }
    }
}
