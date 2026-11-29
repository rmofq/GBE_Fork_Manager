using System.IO;
using System.Reflection;
using System.Windows.Forms;
using GBE_Fork_Manager.Controls;

namespace GBE_Fork_Manager.Forms;

public class ChangelogForm : Form
{
    public ChangelogForm()
    {
        Text = "Changelog";
        Size = new Size(760, 600);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Theme.Background;
        var title = new Label { Text = "Changelog", Font = Theme.TitleFont, ForeColor = Theme.PrimaryText, AutoSize = true, Location = new Point(24, 20) };
        Controls.Add(title);
    }
}
