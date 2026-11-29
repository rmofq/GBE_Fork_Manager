using System.IO;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using GBE_Fork_Manager.Controls;

using GBE_Fork_Manager;

namespace GBE_Fork_Manager.Forms;

public class ApplyChangesForm : Form
{
    private readonly TextBox _steamSettingsBox = new();
    private readonly TextBox _dllBox = new();
    private readonly TextBox _targetDllBox = new();
    private readonly ModernButton _browseSsBtn = new() { Text = "Browse", Size = new Size(90, 27), IsPrimary = false };
    private readonly ModernButton _browseDllBtn = new() { Text = "Browse", Size = new Size(90, 27), IsPrimary = false };
    private readonly ModernButton _browseTargetBtn = new() { Text = "Browse", Size = new Size(90, 27), IsPrimary = false };
    private readonly ModernButton _applyBtn = new() { Text = "Copy", Size = new Size(120, 44), IsPrimary = false, ButtonImage = LoadImage("GBE_Fork_Manager.copy.png"), ImageSize = 28 };
    private readonly ModernButton _undoBtn = new() { Text = "Undo", Size = new Size(120, 44), IsPrimary = false, Enabled = false, ButtonImage = LoadImage("GBE_Fork_Manager.undo.png"), ImageSize = 28 };
    private string _steamSettingsPath = string.Empty;
    private string _dllPath = string.Empty;
    private string _targetDllPath = string.Empty;

    public ApplyChangesForm()
    {
        BackColor = Theme.Background;
        Padding = new Padding(24);

        var title = new Label { Text = "Apply Changes", Font = Theme.TitleFont, ForeColor = Theme.PrimaryText, AutoSize = true, Location = new Point(24, 20) };
        Controls.Add(title);

        var note = new Label { Text = "Copy generated steam_settings and emulator DLL to game directory.", Font = Theme.SmallFont, ForeColor = Theme.SecondaryText, Location = new Point(24, 72), AutoSize = true, MaximumSize = new Size(900, 0) };
        Controls.Add(note);

        var leftCard = new RoundedPanel { Location = new Point(24, 124), Size = new Size(391, 176), FillColor = Theme.Card };
        var leftTitle = new Label { Text = "Needed Files", Font = new Font(Theme.BodyFont.FontFamily, 12f, FontStyle.Bold), ForeColor = Theme.PrimaryText, Location = new Point(16, 16), AutoSize = true };
        var lblSs = new Label { Text = "steam_settings folder:", Font = Theme.SmallFont, ForeColor = Theme.SecondaryText, Location = new Point(16, 48), AutoSize = true };
        _steamSettingsBox.Location = new Point(16, 70);
        _steamSettingsBox.Size = new Size(255, 27);
        _steamSettingsBox.BackColor = Theme.SecondaryPanel;
        _steamSettingsBox.ForeColor = Theme.PrimaryText;
        _steamSettingsBox.BorderStyle = BorderStyle.FixedSingle;
        _steamSettingsBox.ReadOnly = true;
        _browseSsBtn.Location = new Point(279, 70);
        _browseSsBtn.Click += (s, e) => BrowseSteamSettings();
        var lblDll = new Label { Text = "Emulator DLL:", Font = Theme.SmallFont, ForeColor = Theme.SecondaryText, Location = new Point(16, 108), AutoSize = true };
        _dllBox.Location = new Point(16, 130);
        _dllBox.Size = new Size(255, 27);
        _dllBox.BackColor = Theme.SecondaryPanel;
        _dllBox.ForeColor = Theme.PrimaryText;
        _dllBox.BorderStyle = BorderStyle.FixedSingle;
        _browseDllBtn.Location = new Point(279, 130);
        _browseDllBtn.Click += (s, e) => BrowseDll();
        leftCard.Controls.Add(leftTitle);
        leftCard.Controls.Add(lblSs);
        leftCard.Controls.Add(_steamSettingsBox);
        leftCard.Controls.Add(_browseSsBtn);
        leftCard.Controls.Add(lblDll);
        leftCard.Controls.Add(_dllBox);
        leftCard.Controls.Add(_browseDllBtn);
        Controls.Add(leftCard);

        var rightCard = new RoundedPanel { Location = new Point(567, 124), Size = new Size(391, 176), FillColor = Theme.Card };
        var rightTitle = new Label { Text = "Target Directory", Font = new Font(Theme.BodyFont.FontFamily, 12f, FontStyle.Bold), ForeColor = Theme.PrimaryText, Location = new Point(16, 16), AutoSize = true };
        var lblDll2 = new Label { Text = "Original game DLL:", Font = Theme.SmallFont, ForeColor = Theme.SecondaryText, Location = new Point(16, 48), AutoSize = true };
        _targetDllBox.Location = new Point(16, 70);
        _targetDllBox.Size = new Size(255, 27);
        _targetDllBox.BackColor = Theme.SecondaryPanel;
        _targetDllBox.ForeColor = Theme.PrimaryText;
        _targetDllBox.BorderStyle = BorderStyle.FixedSingle;
        _targetDllBox.ReadOnly = true;
        _browseTargetBtn.Location = new Point(279, 70);
        _browseTargetBtn.Click += (s, e) => BrowseTargetDll();
        rightCard.Controls.Add(rightTitle);
        rightCard.Controls.Add(lblDll2);
        rightCard.Controls.Add(_targetDllBox);
        rightCard.Controls.Add(_browseTargetBtn);
        Controls.Add(rightCard);

        _applyBtn.Location = new Point(431, 162);
        _applyBtn.Click += (s, e) => Apply();
        Controls.Add(_applyBtn);

        _undoBtn.Location = new Point(431, 218);
        _undoBtn.Enabled = false;
        _undoBtn.Click += (s, e) => Undo();
        Controls.Add(_undoBtn);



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
            return;
        }
        if (!string.Equals(Path.GetFileName(_dllPath), Path.GetFileName(_targetDllPath), StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show(this, "Selected DLL name must match the game DLL name.", "Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _dllBox.Focus();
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
            if (!File.Exists(backup)) File.Copy(_targetDllPath, backup);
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
        if (File.Exists(backup)) File.Copy(backup, _targetDllPath, true);
        var ssTarget = Path.Combine(game.Directory, "steam_settings");
        if (Directory.Exists(ssTarget)) Directory.Delete(ssTarget, true);
        _applyBtn.Enabled = true;
        _undoBtn.Enabled = false;
        MessageBox.Show(this, "Undo completed.", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private static Image LoadImage(string name)
    {
        try { using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name); if (stream != null) { using var img = Image.FromStream(stream); return new Bitmap(img); } } catch { }
        return SystemIcons.Application.ToBitmap();
    }

    private static void CopyDirectory(string source, string target)
    {
        Directory.CreateDirectory(target);
        foreach (var file in Directory.GetFiles(source))
            File.Copy(file, Path.Combine(target, Path.GetFileName(file)), true);
        foreach (var dir in Directory.GetDirectories(source))
            CopyDirectory(dir, Path.Combine(target, Path.GetFileName(dir)));
    }
}














