using NTSoluções.Session;

namespace NTSoluções.UI.Base
{
    public abstract class BaseForm : Form
    {
        protected ThemeMode Theme { get; private set; } = ThemeMode.Light;
        protected BaseForm()
        {
            ConfigureWindow();
            ConfigureScrolling();

            Theme = UserSession.CurrentUser?.Theme ?? ThemeMode.Light;

            ApplyTheme();
        }

        public void SetTheme(ThemeMode theme)
        {
            Theme = theme;
            ApplyTheme();
        }

        private void ConfigureWindow()
        {
            StartPosition = FormStartPosition.CenterScreen;

            MinimumSize = new Size(900, 600);
            Size = new Size(1200, 700);

            FormBorderStyle = FormBorderStyle.Sizable;
            DoubleBuffered = true;
            KeyPreview = true;
        }

        protected virtual void ApplyTheme()
        {
            Font = AppFonts.Default;

            ThemeHelper.Apply(this);
        }
        public void RefreshTheme()
        {
            ApplyTheme();
        }

        protected virtual void ConfigureScrolling()
        {
            AutoScroll = true;
        }
        protected void DisableHorizontalScroll()
        {
            HorizontalScroll.Enabled = false;
            HorizontalScroll.Visible = false;
        }

        protected void EnableHorizontalScroll()
        {
            HorizontalScroll.Enabled = true;
            HorizontalScroll.Visible = true;
        }

        protected void DisableVerticalScroll()
        {
            VerticalScroll.Enabled = false;
            VerticalScroll.Visible = false;
        }

        protected void EnableVerticalScroll()
        {
            VerticalScroll.Enabled = true;
            VerticalScroll.Visible = true;
        }
    }
}
