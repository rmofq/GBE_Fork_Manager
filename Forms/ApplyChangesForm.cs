using System.IO;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using GBE_Fork_Manager.Controls;

using GBE_Fork_Manager;

namespace GBE_Fork_Manager.Forms;

public class ApplyChangesForm : Form
{
    private readonly TextBox _steamSettingsBox;
    private readonly TextBox _dllBox;
    private readonly TextBox _targetDllBox;
    private readonly ModernButton _browseSsBtn;
    private readonly ModernButton _browseDllBtn;
    private readonly ModernButton _browseTargetBtn;
    private readonly ModernButton _applyBtn;
    private readonly ModernButton _undoBtn;
    private string _steamSettingsPath = string.Empty;
    private string _dllPath = string.Empty;
    private string _targetDllPath = string.Empty;

    public ApplyChangesForm()
    {
        BackColor = Theme.Background;
        Padding = new Padding(24);

        var title = new Label { Text = "Apply Changes", Font = Theme.TitleFont, ForeColor = Theme.PrimaryText, AutoSize = true, Location = new Point(24, 20), Anchor = AnchorStyles.Top | AnchorStyles.Left };
        Controls.Add(title);

        var note = new Label
        {
            Text = "Copy the generated steam_settings folder and selected emulator DLL to the target game directory. A backup of the original game DLL is kept.",
            Font = Theme.SmallFont,
            ForeColor = Theme.SecondaryText,
            Location = new Point(24, 72),
            AutoSize = true,
            MaximumSize = new Size(900, 0),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        Controls.Add(note);

        var leftCard = new RoundedPanel { Location = new Point(24, 124), Size = new Size(391, 176), FillColor = Theme.Card, Anchor = AnchorStyles.Top | AnchorStyles.Left };
        var leftTitle = new Label { Text = "Needed Files", Font = new Font(Theme.BodyFont.FontFamily, 12f, FontStyle.Bold), ForeColor = Theme.PrimaryText, Location = new Point(16, 16), AutoSize = true };
        var lblSs = new Label { Text = "steam_settings folder:", Font = Theme.SmallFont, ForeColor = Theme.SecondaryText, Location = new Point(16, 48), AutoSize = true };
        _steamSettingsBox = new TextBox { Location = new Point(16, 70), Size = new Size(255, 27), BackColor = Theme.SecondaryPanel, ForeColor = Theme.PrimaryText, BorderStyle = BorderStyle.FixedSingle, ReadOnly = true };
        _browseSsBtn = new ModernButton { Text = "Browse", Location = new Point(279, 70), Size = new Size(96, 27), IsPrimary = false };
        _browseSsBtn.Click += (s, e) => BrowseSteamSettings();
        var lblDll = new Label { Text = "Emulator DLL:", Font = Theme.SmallFont, ForeColor = Theme.SecondaryText, Location = new Point(16, 108), AutoSize = true };
        _dllBox = new TextBox { Location = new Point(16, 130), Size = new Size(255, 27), BackColor = Theme.SecondaryPanel, ForeColor = Theme.PrimaryText, BorderStyle = BorderStyle.FixedSingle };
        _browseDllBtn = new ModernButton { Text = "Browse", Location = new Point(279, 130), Size = new Size(96, 27), IsPrimary = false };
        _browseDllBtn.Click += (s, e) => BrowseDll();
        leftCard.Controls.Add(leftTitle);
        leftCard.Controls.Add(lblSs);
        leftCard.Controls.Add(_steamSettingsBox);
        leftCard.Controls.Add(_browseSsBtn);
        leftCard.Controls.Add(lblDll);
        leftCard.Controls.Add(_dllBox);
        leftCard.Controls.Add(_browseDllBtn);
        Controls.Add(leftCard);

        var rightCard = new RoundedPanel { Location = new Point(567, 124), Size = new Size(391, 176), FillColor = Theme.Card, Anchor = AnchorStyles.Top | AnchorStyles.Left };
        var rightTitle = new Label { Text = "Target Directory", Font = new Font(Theme.BodyFont.FontFamily, 12f, FontStyle.Bold), ForeColor = Theme.PrimaryText, Location = new Point(16, 16), AutoSize = true };
        var lblDll2 = new Label { Text = "Original game DLL:", Font = Theme.SmallFont, ForeColor = Theme.SecondaryText, Location = new Point(16, 48), AutoSize = true };
        _targetDllBox = new TextBox { Location = new Point(16, 70), Size = new Size(255, 27), BackColor = Theme.SecondaryPanel, ForeColor = Theme.PrimaryText, BorderStyle = BorderStyle.FixedSingle, ReadOnly = true };
        _browseTargetBtn = new ModernButton { Text = "Browse", Location = new Point(279, 70), Size = new Size(96, 27), IsPrimary = false };
        _browseTargetBtn.Click += (s, e) => BrowseTargetDll();
        rightCard.Controls.Add(rightTitle);
        rightCard.Controls.Add(lblDll2);
        rightCard.Controls.Add(_targetDllBox);
        rightCard.Controls.Add(_browseTargetBtn);
        Controls.Add(rightCard);

        _applyBtn = new ModernButton { Text = "Copy", Location = new Point(431, 162), Size = new Size(120, 44), IsPrimary = false, ButtonImage = LoadImage("GBE_Fork_Manager.copy_icon.png"), ImageSize = 28, Anchor = AnchorStyles.Top | AnchorStyles.Left };
        _applyBtn.Click += (s, e) => Apply();
        Controls.Add(_applyBtn);

        _undoBtn = new ModernButton { Text = "Undo", Location = new Point(431, 218), Size = new Size(120, 44), IsPrimary = false, ButtonImage = LoadImage("GBE_Fork_Manager.undo_icon.png"), ImageSize = 28, Anchor = AnchorStyles.Top | AnchorStyles.Left, Enabled = false };
        _undoBtn.Click += (s, e) => Undo();
        Controls.Add(_undoBtn);

        _applyBtn.BringToFront();
        _undoBtn.BringToFront();

        RefreshPaths();
        VisibleChanged += (s, e) => { if (Visible) RefreshPaths(); };
    }

    private void RefreshPaths()
    {
        var game = AppState.CurrentGame;
        _targetDllPath = game.DllPath;
        _targetDllBox.Text = string.IsNullOrEmpty(game.DllPath) ? string.Empty : Path.GetFileName(game.DllPath);
        var genDir = Path.GetDirectoryName(AppState.GeneratorPath) ?? string.Empty;
        var outDir = Path.Combine(genDir, "output", game.AppId, "steam_settings");
        _steamSettingsPath = Directory.Exists(outDir) ? outDir : string.Empty;
        _steamSettingsBox.Text = string.IsNullOrEmpty(_steamSettingsPath) ? string.Empty : Path.GetFileName(_steamSettingsPath);
    }

    private void BrowseSteamSettings()
    {
        using var fbd = new FolderBrowserDialog { Description = "Select steam_settings folder", SelectedPath = Directory.Exists(_steamSettingsPath) ? _steamSettingsPath : null };
        if (fbd.ShowDialog(this) == DialogResult.OK) { _steamSettingsPath = fbd.SelectedPath; _steamSettingsBox.Text = Path.GetFileName(fbd.SelectedPath); }
    }

    private void BrowseDll()
    {
        var initial = @"C:\Users\Acer\Downloads\Compressed\emu-win-release-vs26\release\experimental";
        using var ofd = new OpenFileDialog { Filter = "DLL files|*.dll|All files|*.*", Title = "Select emulator DLL", InitialDirectory = Directory.Exists(initial) ? initial : null };
        if (ofd.ShowDialog(this) == DialogResult.OK) { _dllPath = ofd.FileName; _dllBox.Text = Path.GetFileName(ofd.FileName); }
    }

    private void BrowseTargetDll()
    {
        using var ofd = new OpenFileDialog { Filter = "DLL files|*.dll|All files|*.*", Title = "Select original game DLL" };
        if (ofd.ShowDialog(this) == DialogResult.OK) { _targetDllPath = ofd.FileName; _targetDllBox.Text = Path.GetFileName(ofd.FileName); AppState.CurrentGame.DllPath = ofd.FileName; AppState.CurrentGame.Directory = Path.GetDirectoryName(ofd.FileName) ?? string.Empty; RefreshPaths(); }
    }

    private void Apply()
    {
        var game = AppState.CurrentGame;
        if (string.IsNullOrWhiteSpace(_targetDllPath) || !File.Exists(_targetDllPath))
        {
            MessageBox.Show(this, "Original game DLL is missing. Select it in Game Configuration.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            AppState.Navigate("Game Configuration");
            return;
        }
        if (string.IsNullOrWhiteSpace(_dllPath) || !File.Exists(_dllPath))
        {
            MessageBox.Show(this, "Select a valid emulator DLL matching the game DLL. Use Browse.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _dllBox.Focus();
            _dllBox.BackColor = Theme.Warning;
            return;
        }
        if (!string.Equals(Path.GetFileName(_dllPath), Path.GetFileName(_targetDllPath), StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show(this, "Selected DLL name must match the game DLL name (" + Path.GetFileName(_targetDllPath) + ").", "Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _dllBox.Focus();
            _dllBox.BackColor = Theme.Warning;
            return;
        }
        var ss = _steamSettingsPath;
        if (string.IsNullOrWhiteSpace(ss) || !Directory.Exists(ss))
        {
            MessageBox.Show(this, "steam_settings folder not found. Run Generator first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            AppState.Navigate("Generator");
            return;
        }

        if (File.Exists(_targetDllPath))
        {
            var backup = _targetDllPath + ".bak";
            if (!File.Exists(backup))
            {
                try { File.Copy(_targetDllPath, backup); }
                catch { MessageBox.Show(this, "Failed to back up original DLL.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            }
            if (!File.Exists(backup)) { MessageBox.Show(this, "Backup missing; aborting.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
        }

        CopyDirectory(ss, Path.Combine(game.Directory, "steam_settings"));
        var targetDll = Path.Combine(game.Directory, Path.GetFileName(_dllPath));
        File.Copy(_dllPath, targetDll, true);

        _applyBtn.Enabled = false;
        _undoBtn.Enabled = true;
        MessageBox.Show(this, "Changes applied successfully.", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void Undo()
    {
        var game = AppState.CurrentGame;
        if (string.IsNullOrWhiteSpace(game.Directory) || !Directory.Exists(game.Directory)) return;
        var backup = _targetDllPath + ".bak";
        if (File.Exists(backup))
        {
            File.Copy(backup, _targetDllPath, true);
        }
        var ssTarget = Path.Combine(game.Directory, "steam_settings");
        if (Directory.Exists(ssTarget))
        {
            Directory.Delete(ssTarget, true);
        }
        _applyBtn.Enabled = true;
        _undoBtn.Enabled = false;
        MessageBox.Show(this, "Undo completed.", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private static void CopyDirectory(string source, string target)
    {
        Directory.CreateDirectory(target);
        foreach (var file in Directory.GetFiles(source))
            File.Copy(file, Path.Combine(target, Path.GetFileName(file)), true);
        foreach (var dir in Directory.GetDirectories(source))
            CopyDirectory(dir, Path.Combine(target, Path.GetFileName(dir)));
    }

    private static Image LoadImage(string name)
    {
        try
        {
            using Stream? stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
            if (stream != null) return Image.FromStream(stream);
        }
        catch { }
        return SystemIcons.Application.ToBitmap();
    }
}


