using System;
using System.IO;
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
        _pages["Apply Changes"] = new ApplyChangesForm();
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
        try { page.Show(); } catch (Exception ex) { MessageBox.Show(ex.ToString(), "Page Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        page.BringToFront();
        page.Refresh();
        _content.Refresh();
    }

    public void CaptureAll(string outDir)
    {
        Directory.CreateDirectory(outDir);
        Visible = true;
        WindowState = FormWindowState.Normal;
        Location = new Point(0, 0);
        TopMost = true;
        Activate();
        BringToFront();
        Application.DoEvents();
        Thread.Sleep(500);

        foreach (var key in _pages.Keys)
        {
            ShowPage(key);
            Application.DoEvents();
            Thread.Sleep(500);
            using var bmp = new Bitmap(Width, Height);
            using (var g = Graphics.FromImage(bmp)) g.CopyFromScreen(Location, Point.Empty, new Size(Width, Height));
            bmp.Save(Path.Combine(outDir, key.Replace(" ", "_") + ".png"));
        }
        try
        {
            var normal = new SteamDbSearchDialog("booster");
            normal.Show(this);
            normal.TopMost = true;
            normal.Activate();
            normal.BringToFront();
            Application.DoEvents();
            Thread.Sleep(5000);
            using (var bmp = new Bitmap(normal.Width, normal.Height))
            {
                using (var g = Graphics.FromImage(bmp)) g.CopyFromScreen(normal.Location, Point.Empty, new Size(normal.Width, normal.Height));
                bmp.Save(Path.Combine(outDir, "Search_Steam_Games_Normal.png"));
            }
            normal.Close();
        }
        catch { }
        try
        {
            var single = new SteamDbSearchDialog("Booster Pack Heroes");
            single.Show(this);
            single.TopMost = true;
            single.Activate();
            single.BringToFront();
            Application.DoEvents();
            Thread.Sleep(5000);
            using (var bmp = new Bitmap(single.Width, single.Height))
            {
                using (var g = Graphics.FromImage(bmp)) g.CopyFromScreen(single.Location, Point.Empty, new Size(single.Width, single.Height));
                bmp.Save(Path.Combine(outDir, "Search_Steam_Games_Single.png"));
            }
            single.Close();
        }
        catch { }
        try
        {
            var dbg = new DebugWindow();
            dbg.Show(this);
            dbg.TopMost = true;
            dbg.Activate();
            dbg.BringToFront();
            Application.DoEvents();
            Thread.Sleep(500);
            using (var bmp = new Bitmap(dbg.Width, dbg.Height))
            {
                using (var g = Graphics.FromImage(bmp)) g.CopyFromScreen(dbg.Location, Point.Empty, new Size(dbg.Width, dbg.Height));
                bmp.Save(Path.Combine(outDir, "Debug_Tools.png"));
            }
            dbg.Close();
        }
        catch { }
    }
}

