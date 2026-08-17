public class PanelNavigator
{
    private readonly Panel _host;

    public PanelNavigator(Panel host)
    {
        _host = host;
    }

    public void Show(Control view)
    {
        _host.SuspendLayout();
        _host.Controls.Clear();

        view.Dock = DockStyle.Fill;
        _host.Controls.Add(view);

        _host.ResumeLayout();
    }
}
