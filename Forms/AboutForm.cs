using System.Reflection;
using System.Windows.Forms;
using GBE_Fork_Manager.Controls;

using GBE_Fork_Manager;

namespace GBE_Fork_Manager.Forms;

public class AboutForm : Form
{
    private int _clickCount;
    private System.Windows.Forms.Timer? _clickTimer;

    public AboutForm()
    {
        BackColor = Theme.Background;
        Padding = new Padding(24);

        var title = new Label { Text = "About", Font = Theme.TitleFont, ForeColor = Theme.PrimaryText, AutoSize = true, Location = new Point(24, 20) };
        Controls.Add(title);

        var card = new RoundedPanel { Location = new Point(24, 100), Size = new Size(934, 310), FillColor = Theme.Card };
        var iconBox = new PictureBox
        {
            Image = AppIcon.LoadImage(),
            SizeMode = PictureBoxSizeMode.Zoom,
            Location = new Point(24, 12),
            Size = new Size(64, 64),
            Cursor = Cursors.Hand
        };
        iconBox.MouseDown += IconBox_MouseDown;
        var nameLabel = new Label { Text = "GBE_Fork Manager", Font = new Font("Segoe UI", 16f, FontStyle.Bold), ForeColor = Theme.PrimaryText, Location = new Point(100, 16), AutoSize = true };
        var versionLabel = new Label { Text = "Version " + (Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "1.0.0"), Font = Theme.BodyFont, ForeColor = Theme.Accent, Location = new Point(100, 56), AutoSize = true, Cursor = Cursors.Hand };
        versionLabel.Click += (s, e) => new ChangelogForm().ShowDialog(this);
        var desc = new Label { Text = "A modern Windows desktop utility for managing GBE_Fork configuration generation.", Font = Theme.BodyFont, ForeColor = Theme.SecondaryText, Location = new Point(24, 90), AutoSize = false, Size = new Size(886, 48) };
        var featuresTitle = new Label { Text = "Key Features", Font = new Font("Segoe UI", 11f, FontStyle.Bold), ForeColor = Theme.PrimaryText, Location = new Point(24, 162), AutoSize = true };
        string[] features = { "\u2022  Drag-and-drop Steam API DLL selection", "\u2022  Automatic game and App ID detection", "\u2022  Integrated generator execution", "\u2022  Operation history and settings" };
        int yy = 196;
        foreach (var f in features)
        {
            var bullet = new Label { Text = f, Font = Theme.BodyFont, ForeColor = Theme.SecondaryText, Location = new Point(32, yy), AutoSize = true, MaximumSize = new Size(860, 0) };
            card.Controls.Add(bullet);
            yy += 24;
        }
        card.Controls.Add(iconBox);
        card.Controls.Add(nameLabel);
        card.Controls.Add(versionLabel);
        card.Controls.Add(desc);
        card.Controls.Add(featuresTitle);
        Controls.Add(card);
    }

    private void IconBox_MouseDown(object? sender, MouseEventArgs e)
    {
        _clickCount++;
        if (_clickTimer == null)
        {
            _clickTimer = new System.Windows.Forms.Timer { Interval = 400 };
            _clickTimer.Tick += (s, ev) => { _clickCount = 0; _clickTimer.Stop(); };
        }
        _clickTimer.Stop();
        _clickTimer.Start();
        if (_clickCount >= 3)
        {
            _clickCount = 0;
            _clickTimer.Stop();
            using var dlg = new DebugPasswordDialog();
            if (dlg.ShowDialog(this) == DialogResult.OK && dlg.Password == "admin_hacg")
            {
                new DebugWindow().ShowDialog(this);
            }
        }
    }
}

