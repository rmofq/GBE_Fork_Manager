using System.Windows.Forms;
using GBE_Fork_Manager.Controls;
using GBE_Fork_Manager.Models;
using GBE_Fork_Manager.Services;

namespace GBE_Fork_Manager.Forms;

public class SettingsForm : Form
{
    private readonly ComboBox _theme = new();
    private readonly TextBox _genPath = new();
    private readonly CheckBox _confirmClose = new();
    private readonly CheckBox _autoValidate = new();

    public SettingsForm()
    {
        BackColor = Theme.Background;
        Padding = new Padding(24);

        var title = new Label { Text = "Settings", Font = Theme.TitleFont, ForeColor = Theme.PrimaryText, AutoSize = true, Location = new Point(24, 20) };
        Controls.Add(title);

        var note = new Label { Text = "Configure application behavior and generator location.", Font = Theme.SmallFont, ForeColor = Theme.SecondaryText, Location = new Point(24, 72), AutoSize = true, MaximumSize = new Size(900, 0) };
        Controls.Add(note);

        var card = new RoundedPanel { Location = new Point(24, 112), Size = new Size(934, 218), FillColor = Theme.Card };
        var s = AppState.Settings;
        _theme.Items.AddRange(new object[] { "Dark", "Light", "System" });
        _theme.SelectedItem = s.Theme;
        _theme.Location = new Point(200, 16);
        _theme.Size = new Size(160, 24);
        _theme.BackColor = Theme.SecondaryPanel;
        _theme.ForeColor = Theme.PrimaryText;

        _genPath.Text = s.GeneratorPath;
        _genPath.Location = new Point(200, 58);
        _genPath.Size = new Size(626, 27);
        _genPath.BackColor = Theme.SecondaryPanel;
        _genPath.ForeColor = Theme.PrimaryText;

        _confirmClose.Text = "Confirm before closing during generation";
        _confirmClose.Checked = s.ConfirmBeforeClose;
        _confirmClose.ForeColor = Theme.PrimaryText;
        _confirmClose.Location = new Point(200, 98);
        _confirmClose.AutoSize = true;

        _autoValidate.Text = "Automatic generator validation";
        _autoValidate.Checked = s.AutoValidateGenerator;
        _autoValidate.ForeColor = Theme.PrimaryText;
        _autoValidate.Location = new Point(200, 128);
        _autoValidate.AutoSize = true;

        AddRow(card, "Theme", _theme, 16);
        AddRow(card, "Generator path", _genPath, 58);
        var genBrowse = new ModernButton { Text = "Browse", Location = new Point(834, 58), Size = new Size(84, 27), IsPrimary = false };
        genBrowse.Click += (x, y) => BrowseGen();
        card.Controls.Add(genBrowse);
        AddRow(card, "General", _confirmClose, 98);
        AddRow(card, "Generator", _autoValidate, 128);

        var saveBtn = new ModernButton { Text = "Save Settings", Location = new Point(16, 170), Size = new Size(140, 32) };
        saveBtn.Click += (x, y) => Save();
        card.Controls.Add(saveBtn);

        var clearHist = new ModernButton { Text = "Clear History", Location = new Point(168, 170), Size = new Size(140, 32), IsPrimary = false };
        clearHist.Click += (x, y) => { HistoryService.Clear(); MessageBox.Show(this, "History cleared.", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information); };
        card.Controls.Add(clearHist);

        var reset = new ModernButton { Text = "Reset Settings", Location = new Point(320, 170), Size = new Size(140, 32), IsPrimary = false };
        reset.Click += (x, y) => Reset();
        card.Controls.Add(reset);

        Controls.Add(card);
    }

    private void AddRow(Control parent, string label, Control ctrl, int y)
    {
        var lbl = new Label { Text = label, ForeColor = Theme.SecondaryText, Location = new Point(16, y + 4), AutoSize = true };
        parent.Controls.Add(lbl);
        parent.Controls.Add(ctrl);
    }

    private void BrowseGen()
    {
        using var ofd = new OpenFileDialog { Filter = "Executable|*.exe|All files|*.*" };
        if (ofd.ShowDialog(this) == DialogResult.OK) _genPath.Text = ofd.FileName;
    }

    private void Save()
    {
        var s = AppState.Settings;
        s.Theme = _theme.SelectedItem?.ToString() ?? "Dark";
        s.GeneratorPath = _genPath.Text;
        s.ConfirmBeforeClose = _confirmClose.Checked;
        s.AutoValidateGenerator = _autoValidate.Checked;
        AppState.Settings = s;
        SettingsService.Save(s);
        AppState.GeneratorPath = s.GeneratorPath;
        MessageBox.Show(this, "Settings saved.", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void Reset()
    {
        if (MessageBox.Show(this, "Reset all settings?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        AppState.Settings = new AppSettings();
        SettingsService.Save(AppState.Settings);
        MessageBox.Show(this, "Settings reset. Restart to apply.", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}

