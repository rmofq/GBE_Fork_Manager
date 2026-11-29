using System.Drawing;
using System.Windows.Forms;
using GBE_Fork_Manager.Controls;

namespace GBE_Fork_Manager.Controls;

public class SidebarControl : UserControl
{
    public event EventHandler<string>? NavigationRequested;

    private readonly List<(string Key, string Label, ModernButton Btn)> _items = new();
    private string _activeKey = "Dashboard";

    public SidebarControl()
    {
        BackColor = Theme.Sidebar;
        Dock = DockStyle.Fill;
        Width = 280;

        var logo = new Label
        {
            Text = "\u2699",
            Font = new Font("Segoe UI", 22f, FontStyle.Bold),
            ForeColor = Theme.Accent,
            Location = new Point(16, 12),
            AutoSize = true
        };
        Controls.Add(logo);

        var title = new Label
        {
            Text = "GBE_Fork Manager",
            Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
            ForeColor = Theme.PrimaryText,
            Location = new Point(56, 16),
            AutoSize = true
        };
        Controls.Add(title);

        var subtitle = new Label
        {
            Text = "Configuration Manager",
            Font = Theme.SmallFont,
            ForeColor = Theme.SecondaryText,
            Location = new Point(56, 38),
            AutoSize = true
        };
        Controls.Add(subtitle);

        string[] nav = { "Dashboard", "Game Configuration", "Generator", "Apply Changes", "History", "Settings", "About" };
        int y = 84;
        foreach (var n in nav)
        {
            var key = n;
            var btn = new ModernButton
            {
                Text = n,
                Location = new Point(16, y),
                Size = new Size(248, 40),
                IsPrimary = n == _activeKey,
                FillColor = Theme.Accent,
                HoverColor = Color.FromArgb(90, 150, 255),
                TextAlign = ContentAlignment.MiddleLeft,
                PaddingLeft = 12
            };
            btn.Click += (s, e) => SetActive(key);
            Controls.Add(btn);
            _items.Add((key, n, btn));
            y += 46;
        }

        var version = new Label
        {
            Text = "v1.0.0  \u2022  .NET 8",
            Font = Theme.SmallFont,
            ForeColor = Theme.SecondaryText,
            Dock = DockStyle.Bottom,
            Height = 32,
            TextAlign = ContentAlignment.MiddleCenter
        };
        Controls.Add(version);

        SetActive(_activeKey);
    }

    private void SetActive(string key)
    {
        _activeKey = key;
        foreach (var (k, _, btn) in _items)
        {
            btn.IsPrimary = k == key;
            btn.Invalidate();
        }
        NavigationRequested?.Invoke(this, key);
    }

    public void SetActiveSilent(string key)
    {
        _activeKey = key;
        foreach (var (k, _, btn) in _items)
        {
            btn.IsPrimary = k == key;
            btn.Invalidate();
        }
    }

    public void Select(string key) => SetActive(key);
}

