using NTSoluções;
using NTSoluções.Session;
using System.Drawing;
using System.Windows.Forms;

namespace NTSoluções.UI
{
    public static class ThemeHelper
    {
        public static ThemeMode GetTheme()
        {
            return UserSession.CurrentUser?.Theme ?? ThemeMode.Light;
        }

        public static void Apply(Control root)
        {
            var theme = GetTheme();

            ApplyToControl(root, theme);
            ApplyToChildren(root, theme);
        }

        private static void ApplyToChildren(Control parent, ThemeMode theme)
        {
            foreach (Control ctrl in parent.Controls)
            {
                ApplyToControl(ctrl, theme);

                if (ctrl.HasChildren)
                    ApplyToChildren(ctrl, theme);
            }
        }

        private static void ApplyToControl(Control ctrl, ThemeMode theme)
        {
            if (theme == ThemeMode.Light)
            {
                ctrl.BackColor = AppColors.Light.Primary;
                ctrl.ForeColor = AppColors.Light.TextPrimary;
            }
            else
            {
                ctrl.BackColor = AppColors.Dark.Background;
                ctrl.ForeColor = AppColors.Dark.TextSecondary;
            }

            if (ctrl is Button btn)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.BackColor = theme == ThemeMode.Light
                    ? AppColors.Light.Primary
                    : AppColors.Dark.Primary;

                btn.ForeColor = Color.White;
            }

            if (ctrl is Panel panel)
            {
                panel.BackColor = theme == ThemeMode.Light
                    ? AppColors.Light.Background
                    : AppColors.Dark.Background;
            }

            if (ctrl is PictureBox pictureBox)
            {
                pictureBox.BackColor = Color.Transparent;
            }

            if (ctrl is TextBox txt)
            {
                txt.BackColor = theme == ThemeMode.Light
                    ? Color.White
                    : Color.FromArgb(30, 30, 30);

                txt.ForeColor = theme == ThemeMode.Light
                    ? Color.Black
                    : Color.White;
            }
        }
    }
}