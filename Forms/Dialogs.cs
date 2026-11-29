using System.Windows.Forms;
using GBE_Fork_Manager.Controls;
using GBE_Fork_Manager.Models;

namespace GBE_Fork_Manager.Forms;

public class ManualAppIdDialog : Form
{
    public string AppId { get; private set; } = string.Empty;
    private readonly TextBox _txt = new() { Width = 260 };

    public ManualAppIdDialog(string current)
    {
        Text = "Enter Steam App ID";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(320, 120);
        BackColor = Theme.Background;
        var lbl = new Label { Text = "Steam App ID:", ForeColor = Theme.PrimaryText, Location = new Point(20, 20), AutoSize = true };
        _txt.Location = new Point(20, 44);
        _txt.Text = current;
        _txt.BackColor = Theme.SecondaryPanel;
        _txt.ForeColor = Theme.PrimaryText;
        var ok = new ModernButton { Text = "OK", Location = new Point(20, 76), Size = new Size(80, 30) };
        var cancel = new ModernButton { Text = "Cancel", Location = new Point(110, 76), Size = new Size(80, 30), IsPrimary = false };
        ok.Click += (s, e) => { AppId = _txt.Text.Trim(); DialogResult = DialogResult.OK; Close(); };
        cancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
        Controls.Add(lbl); Controls.Add(_txt); Controls.Add(ok); Controls.Add(cancel);
    }
}
