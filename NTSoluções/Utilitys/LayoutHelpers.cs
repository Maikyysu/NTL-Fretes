using NTSoluções;

namespace NTSoluções.Utilitys
{
    public class LayoutHelpers
    {
        private static readonly Font DefaultFont = AppFonts.Default;

        public class LayoutRowHandle
        {
            public TableLayoutPanel Layout { get; }
            public List<Label> Labels { get; }
            public List<Control> Controls { get; }

            private readonly List<ColumnStyle> _originalColumnStyles;

            public LayoutRowHandle(
                TableLayoutPanel layout,
                List<Label> labels,
                List<Control> controls)
            {
                Layout = layout;
                Labels = labels;
                Controls = controls;

                _originalColumnStyles = layout.ColumnStyles
                    .Cast<ColumnStyle>()
                    .Select(c => new ColumnStyle(c.SizeType, c.Width))
                    .ToList();
            }

            public Label GetLabel(int index)
            {
                return Labels[index];
            }

            public Control GetControl(int index)
            {
                return Controls[index];
            }

            public void SetItemVisible(int index, bool visible, bool collapseColumn = true)
            {
                if (index < 0 || index >= Controls.Count)
                    return;

                Labels[index].Visible = visible;
                Controls[index].Visible = visible;

                if (collapseColumn)
                    RecalculateColumns();
            }

            public void SetAllVisible(bool visible)
            {
                for (int i = 0; i < Controls.Count; i++)
                {
                    Labels[i].Visible = visible;
                    Controls[i].Visible = visible;
                }

                RecalculateColumns();
            }

            private void RecalculateColumns()
            {
                int visibleCount = Controls.Count(c => c.Visible);

                Layout.SuspendLayout();

                if (visibleCount <= 0)
                {
                    for (int i = 0; i < Layout.ColumnStyles.Count; i++)
                        Layout.ColumnStyles[i].Width = 0;

                    Layout.ResumeLayout();
                    return;
                }

                float width = 100f / visibleCount;

                for (int i = 0; i < Layout.ColumnStyles.Count; i++)
                {
                    Layout.ColumnStyles[i].SizeType = SizeType.Percent;
                    Layout.ColumnStyles[i].Width = Controls[i].Visible ? width : 0;
                }

                Layout.ResumeLayout();
            }

            public void RestoreColumns()
            {
                Layout.SuspendLayout();

                for (int i = 0; i < Layout.ColumnStyles.Count && i < _originalColumnStyles.Count; i++)
                {
                    Layout.ColumnStyles[i].SizeType = _originalColumnStyles[i].SizeType;
                    Layout.ColumnStyles[i].Width = _originalColumnStyles[i].Width;
                }

                Layout.ResumeLayout();
            }
        }

        public class LayoutHorizontalRowHandle
        {
            public TableLayoutPanel Layout { get; }
            public List<Label> Labels { get; }
            public List<Control> Controls { get; }

            public LayoutHorizontalRowHandle(
                TableLayoutPanel layout,
                List<Label> labels,
                List<Control> controls)
            {
                Layout = layout;
                Labels = labels;
                Controls = controls;
            }

            public Label GetLabel(int index)
            {
                return Labels[index];
            }

            public Control GetControl(int index)
            {
                return Controls[index];
            }

            public void SetItemVisible(int index, bool visible, bool collapseColumns = true)
            {
                if (index < 0 || index >= Controls.Count)
                    return;

                Labels[index].Visible = visible;
                Controls[index].Visible = visible;

                if (collapseColumns)
                    RecalculateColumns();
            }

            private void RecalculateColumns()
            {
                int visibleCount = Controls.Count(c => c.Visible);

                Layout.SuspendLayout();

                if (visibleCount <= 0)
                {
                    for (int i = 0; i < Layout.ColumnStyles.Count; i++)
                        Layout.ColumnStyles[i].Width = 0;

                    Layout.ResumeLayout();
                    return;
                }

                float groupWidth = 100f / visibleCount;

                for (int i = 0; i < Controls.Count; i++)
                {
                    int labelCol = i * 2;
                    int controlCol = labelCol + 1;

                    if (Controls[i].Visible)
                    {
                        Layout.ColumnStyles[labelCol].SizeType = SizeType.Percent;
                        Layout.ColumnStyles[labelCol].Width = groupWidth / 3f;

                        Layout.ColumnStyles[controlCol].SizeType = SizeType.Percent;
                        Layout.ColumnStyles[controlCol].Width = groupWidth * 2f / 3f;
                    }
                    else
                    {
                        Layout.ColumnStyles[labelCol].SizeType = SizeType.Percent;
                        Layout.ColumnStyles[labelCol].Width = 0;

                        Layout.ColumnStyles[controlCol].SizeType = SizeType.Percent;
                        Layout.ColumnStyles[controlCol].Width = 0;
                    }
                }

                Layout.ResumeLayout();
            }
        }

        public static LayoutRowHandle AddRow(
            TableLayoutPanel table,
            List<string> labels,
            List<Control> controls,
            int row,
            Font? font = null,
            int col = 1)
        {
            font ??= DefaultFont;
            
            if (labels.Count != controls.Count)
                throw new ArgumentException("A quantidade de labels deve ser igual à quantidade de controles.");

            int columns = labels.Count;
            float width = 100f / columns;

            var tempLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = columns,
                RowCount = 2,
                Margin = new Padding(0),
                Padding = new Padding(0),
                ForeColor = Color.Black,
            };

            tempLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tempLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var createdLabels = new List<Label>();

            for (int i = 0; i < columns; i++)
            {
                tempLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width));

                var lbl = new Label
                {
                    Text = labels[i],
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Margin = new Padding(0, 0, 0, 1),
                    Font = new Font(font, FontStyle.Bold)
                };

                createdLabels.Add(lbl);

                tempLayout.Controls.Add(lbl, i, 0);
                tempLayout.Controls.Add(controls[i], i, 1);
            }

            table.Controls.Add(tempLayout, col, row);

            return new LayoutRowHandle(tempLayout, createdLabels, controls);
        }

        public static LayoutHorizontalRowHandle AddRowHorizontal(
            TableLayoutPanel table,
            List<string> labels,
            List<Control> controls,
            int row,
            Font? font = null, int col = 0)
        {
            font ??= DefaultFont;

            if (labels.Count != controls.Count)
                throw new ArgumentException("A quantidade de labels deve ser igual à quantidade de controles.");

            int columns = labels.Count;
            float width = 100f / columns;

            var tempLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = columns * 2,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            tempLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var createdLabels = new List<Label>();

            for (int i = 0; i < columns; i++)
            {
                tempLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width / 3f));
                tempLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 2f * width / 3f));

                var lbl = new Label
                {
                    Text = labels[i],
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Margin = new Padding(0, 0, 0, 1),
                    Font = new Font(font, FontStyle.Bold)
                };

                createdLabels.Add(lbl);

                tempLayout.Controls.Add(lbl, i * 2, 0);
                tempLayout.Controls.Add(controls[i], (i * 2) + 1, 0);
            }

            table.Controls.Add(tempLayout, col, row);

            return new LayoutHorizontalRowHandle(tempLayout, createdLabels, controls);
        }
    }
}