using NTSoluções.Models.Freights;
using NTSoluções.UI.Base;
using NTSoluções.UI.Controls;
using NTSoluções.Utilitys;

namespace NTSoluções.UserControls.Freights
{
    internal class AddTruckForm : BaseForm
    {

        internal readonly TruckModel? _editingTruck;

        public TruckModel Truck { get; private set; } = new();

        private TableLayoutPanel _layout = null!;

        private TextBox txtPlate = null!;
        private TextBox txtBrand = null!;
        private TextBox txtModel = null!;
        private TextBox txtColor = null!;

        private AppButtonSmall btnSave = null!;
        private AppButtonSmall btnCancel = null!;

        internal AddTruckForm()
        {
            Text = "Adicionar Veículo";
            _editingTruck = null;

            ConfigureForm();
            BuildLayout();
        }

        internal AddTruckForm(TruckModel truck)
        {
            Text = "Editar Veículo";
            _editingTruck = truck;

            ConfigureForm();
            BuildLayout();
            BindTruck(truck);
        }

        private void ConfigureForm()
        {
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(520, 400);
            Width = 520;
            Height = 400;
            BackColor = AppColors.Light.Primary;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
        }

        private void BuildLayout()
        {
            _layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 3,
                Padding = new Padding(24),
                AutoScroll = true
            };

            _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 50));
            _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 50));

            for (int i = 0; i < 2; i++)
                _layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));

            _layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));

            txtPlate = new AppTextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Placa",
                Margin = new Padding(4, 0, 8, 0)
            };

            txtBrand = new AppTextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Marca",
                Margin = new Padding(4, 0, 0, 0)
            };

            txtColor = new AppTextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Cor",
                Margin = new Padding(4, 0, 0, 0)
            };

            txtModel = new AppTextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Modelo",
                Margin = new Padding(4, 0, 8, 0)
            };


            LayoutHelpers.AddRow(_layout, ["Placa", "Marca"], [txtPlate, txtBrand], 0, null, 1);
            LayoutHelpers.AddRow(_layout, ["Modelo", "Cor"], [txtModel, txtColor], 1, null, 1);

            BuildActions();

            Controls.Add(_layout);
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

            _layout.Controls.Add(panel, 1, 2);
        }

        
        private void BtnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                ValidateForm();

                Truck = new TruckModel
                {
                    Id = _editingTruck?.Id ?? 0,
                    PublicId = _editingTruck?.PublicId ?? "",
                    Brand = txtBrand.Text.Trim(),
                    Model = txtModel.Text.Trim(),
                    Color = txtColor.Text.Trim(),
                    Plate = txtPlate.Text.Trim(),

                    CreatedAtUtc = _editingTruck?.CreatedAtUtc ?? DateTime.Now,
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

        private void BindTruck(TruckModel truck)
        {
            txtBrand.Text = truck.Brand ?? "";
            txtModel.Text = truck.Model ?? "";
            txtPlate.Text = truck.Plate ?? "";
            txtColor.Text = truck.Color ?? "";
        }


        private void ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtBrand.Text))
                throw new Exception("Informe a marca do Veículo.");

            if (string.IsNullOrWhiteSpace(txtPlate.Text))
                throw new Exception("Informe a placa do Veículo.");

            if (string.IsNullOrWhiteSpace(txtModel.Text))
                throw new Exception("Informe o modelo do Veículo.");

            if (string.IsNullOrWhiteSpace(txtColor.Text))
                throw new Exception("Informe a cor do Veículo");
        }
    }
}
