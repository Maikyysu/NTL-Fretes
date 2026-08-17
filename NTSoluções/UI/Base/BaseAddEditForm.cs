using NTSoluções.UI.Controls;

namespace NTSoluções.UI.Base
{
    public abstract class BaseAddEditForm<TModel> : BaseForm
    {
        protected Panel headerPanel;
        protected Panel contentPanel;
        protected TableLayoutPanel footerContainer;
        protected Panel footerPanel;

        protected Label lblTitle;
        protected AppButtonSmall btnSave;
        protected AppButtonSmall btnCancel;

        protected bool IsEditMode;
        protected TModel? EditingModel;

        protected BaseAddEditForm(string title, TModel? model = default)
        {
            IsEditMode = model != null;
            EditingModel = model;

            BuildLayout(title);

            if (IsEditMode)
                LoadModelData(model!);
        }

        private void BuildLayout(string title)
        {
            SuspendLayout();

            var _layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                ColumnCount = 1,
                RowCount = 3,
                Margin = new Padding(0),
            };

            _layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            _layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
            _layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            _layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));

            headerPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
            };

            lblTitle = new Label
            {
                Text = title,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(0)
            };

            headerPanel.Controls.Add(lblTitle);

            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                Margin = new Padding(0),
                AutoScroll = true
            };

            footerContainer = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                ColumnCount = 3,
                RowCount = 1,
                Margin = new Padding(0),
            };

            footerContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            footerContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            footerContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));

            footerContainer.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            footerPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                Dock = DockStyle.Fill,
                Anchor = AnchorStyles.None,
                AutoSize = true,
                WrapContents = false,
                Padding = new Padding(0, 0, 0, 8),
            };

            btnSave = new AppButtonSmall
            {
                Text = "Salvar",
                Width = 180,
                Height = 50,
                CornerRadius = 20,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Margin = new Padding(8, 0, 0, 0),
            };

            btnCancel = new AppButtonSmall
            {
                Text = "Cancelar",
                Width = 180,
                Height = 50,
                Variant = AppButtonVariant.Danger,
                CornerRadius = 20,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Margin = new Padding(0),
            };

            btnSave.Click += Save_Click;
            btnCancel.Click += (s, e) => Close();

            footerPanel.Controls.Add(btnCancel);
            footerPanel.Controls.Add(btnSave);

            footerContainer.Controls.Add(footerPanel, 1, 0);

            _layout.Controls.Add(headerPanel, 0, 0);
            _layout.Controls.Add(contentPanel, 0, 1);
            _layout.Controls.Add(footerContainer, 0, 2);

            Controls.Add(_layout);

            ResumeLayout();
        }

        private async void Save_Click(object? sender, EventArgs e)
        {
            btnSave.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                if (!await ValidateFormAsync())
                    return;

                var model = BuildModel();

                OnBeforeSave(model);

                await SaveModelAsync(model);

                OnAfterSave(model);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Erro ao salvar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    Cursor = Cursors.Default;
                    btnSave.Enabled = true;
                }
            }
        }

        protected abstract void LoadModelData(TModel model);
        protected abstract TModel BuildModel();
        protected virtual void SaveModel(TModel model)
        {
        }

        protected virtual Task SaveModelAsync(TModel model)
        {
            SaveModel(model);
            return Task.CompletedTask;
        }

        protected virtual bool ValidateForm()
        {
            return true;
        }

        protected virtual Task<bool> ValidateFormAsync()
        {
            return Task.FromResult(ValidateForm());
        }

        protected virtual void OnBeforeSave(TModel model) { }
        protected virtual void OnAfterSave(TModel model) { }
    }
}
