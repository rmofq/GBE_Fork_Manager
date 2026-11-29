using System.Windows.Forms;
using GBE_Fork_Manager.Controls;

namespace GBE_Fork_Manager.Forms;

public class DashboardForm : Form
{
    public DashboardForm()
    {
        BackColor = Theme.Background;
        var title = new Label { Text = "Dashboard", Font = Theme.TitleFont, ForeColor = Theme.PrimaryText, AutoSize = true, Location = new Point(24, 20) };
        Controls.Add(title);
    }
}

public class HistoryForm : Form
{
    public HistoryForm()
    {
        BackColor = Theme.Background;
        var title = new Label { Text = "History", Font = Theme.TitleFont, ForeColor = Theme.PrimaryText, AutoSize = true, Location = new Point(24, 20) };
        Controls.Add(title);
    }
}

public class SettingsForm : Form
{
    public SettingsForm()
    {
        BackColor = Theme.Background;
        var title = new Label { Text = "Settings", Font = Theme.TitleFont, ForeColor = Theme.PrimaryText, AutoSize = true, Location = new Point(24, 20) };
        Controls.Add(title);
    }
}

public class AboutForm : Form
{
    public AboutForm()
    {
        BackColor = Theme.Background;
        var title = new Label { Text = "About", Font = Theme.TitleFont, ForeColor = Theme.PrimaryText, AutoSize = true, Location = new Point(24, 20) };
        Controls.Add(title);
    }
}

public class ApplyChangesForm : Form
{
    public ApplyChangesForm()
    {
        BackColor = Theme.Background;
        var title = new Label { Text = "Apply Changes", Font = Theme.TitleFont, ForeColor = Theme.PrimaryText, AutoSize = true, Location = new Point(24, 20) };
        Controls.Add(title);
    }
}
