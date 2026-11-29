using System.Windows.Forms;
using GBE_Fork_Manager.Controls;

namespace GBE_Fork_Manager.Forms;

public class DashboardForm : Form
{
    public DashboardForm()
    {
        BackColor = Theme.Background;
        Padding = new Padding(24);

        var title = new Label { Text = "GBE_Fork Manager", Font = Theme.TitleFont, ForeColor = Theme.PrimaryText, AutoSize = true, Location = new Point(24, 20) };
        var subtitle = new Label { Text = "Manage and generate game configurations effortlessly.", Font = Theme.SubtitleFont, ForeColor = Theme.SecondaryText, AutoSize = true, Location = new Point(24, 60) };
        Controls.Add(title);
        Controls.Add(subtitle);

        var qaLabel = new Label { Text = "Quick Actions", Font = new Font(Theme.BodyFont.FontFamily, 12f, FontStyle.Bold), ForeColor = Theme.PrimaryText, Location = new Point(24, 102), AutoSize = true };
        Controls.Add(qaLabel);

        var actions = new[] { ("Select Game DLL", "Choose a steam_api.dll or steam_api64.dll", "Game Configuration"), ("Configure Generator", "Set generator executable path", "Generator"), ("View Recent Operations", "Browse previous runs", "History") };
        int x = 24, y = 134;
        foreach (var (a, d, target) in actions)
        {
            var card = new RoundedPanel { Location = new Point(x, y), Size = new Size(298, 114), FillColor = Theme.Card, Cursor = Cursors.Hand };
            var t = new Label { Text = a, Font = new Font(Theme.BodyFont.FontFamily, 11f, FontStyle.Bold), ForeColor = Theme.PrimaryText, Location = new Point(16, 16), AutoSize = true };
            var dd = new Label { Text = d, Font = Theme.SmallFont, ForeColor = Theme.SecondaryText, Location = new Point(16, 44), AutoSize = true, MaximumSize = new Size(266, 0) };
            card.Controls.Add(t);
            card.Controls.Add(dd);
            card.Click += (s, e) => AppState.Navigate(target);
            foreach (Control cc in card.Controls) cc.Click += (s, e) => AppState.Navigate(target);
            Controls.Add(card);
            x += 318;
        }
    }
}
