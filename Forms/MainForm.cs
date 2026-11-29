using System.Windows.Forms;
using GBE_Fork_Manager.Controls;
using GBE_Fork_Manager.Forms;

namespace GBE_Fork_Manager;

public class MainForm : Form
{
    private readonly Panel _content = new() { Dock = DockStyle.Fill, BackColor = Theme.Background };
    private readonly SidebarControl _sidebar;
    private readonly Dictionary<string, Form> _pages = new();
    private Form? _currentPage;

    public MainForm()
    {
        Text = "GBE_Fork Manager";
        Size = new Size(1280, 820);
        MinimumSize = new Size(1024, 700);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Theme.Background;
        ForeColor = Theme.PrimaryText;
        Font = Theme.BodyFont;

        var sidebarHost = new Panel { Dock = DockStyle.Left, Width = 280, BackColor = Theme.Sidebar };
        _sidebar = new SidebarControl { Dock = DockStyle.Fill };
        _sidebar.NavigationRequested += (s, key) => ShowPage(key);
        sidebarHost.Controls.Add(_sidebar);

        Controls.Add(_content);
        Controls.Add(sidebarHost);

        RegisterPages();
        ShowPage("Dashboard");
    }

    private void RegisterPages()
    {
        _pages["Dashboard"] = new DashboardForm();
        _pages["Game Configuration"] = new GameConfigurationForm();
        _pages["Generator"] = new GeneratorForm();
        _pages["History"] = new HistoryForm();
        _pages["Settings"] = new SettingsForm();
        _pages["About"] = new AboutForm();
        foreach (var p in _pages.Values)
        {
            p.TopLevel = false;
            p.FormBorderStyle = FormBorderStyle.None;
            p.Dock = DockStyle.Fill;
            p.BackColor = Theme.Background;
        }
    }

    private void ShowPage(string key)
    {
        if (!_pages.TryGetValue(key, out var page)) return;
        if (_currentPage == page) return;
        if (_currentPage != null)
        {
            _content.Controls.Remove(_currentPage);
            _currentPage.Hide();
        }
        _currentPage = page;
        _content.Controls.Add(page);
        page.Show();
        page.BringToFront();
    }
}
