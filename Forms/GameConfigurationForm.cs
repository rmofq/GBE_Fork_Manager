using System.IO;
using System.Windows.Forms;
using GBE_Fork_Manager.Controls;
using GBE_Fork_Manager.Models;
using GBE_Fork_Manager.Services;

namespace GBE_Fork_Manager.Forms;

public class GameConfigurationForm : Form
{
    private readonly Label _pathLabel;
    private readonly Label[] _infoLabels;
    private readonly ModernButton _browseBtn;
    private readonly RoundedPanel _selCard;
    private readonly RoundedPanel _infoCard;

    public GameConfigurationForm()
    {
        BackColor = Theme.Background;
        Padding = new Padding(24);

        var title = new Label { Text = "Game Configuration", Font = Theme.TitleFont, ForeColor = Theme.PrimaryText, AutoSize = true, Location = new Point(24, 20) };
        Controls.Add(title);

        _selCard = new RoundedPanel { Location = new Point(24, 100), Size = new Size(934, 170), FillColor = Theme.Card };
        var selTitle = new Label { Text = "Game DLL Selection", Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = Theme.PrimaryText, Location = new Point(16, 16), AutoSize = true };
        var selHint = new Label { Text = "Browse or drag and drop the DLL. The path and architecture are validated automatically.", Font = Theme.SmallFont, ForeColor = Theme.SecondaryText, Location = new Point(16, 48), AutoSize = true };
        _pathLabel = new Label { Text = "No file selected", Font = Theme.BodyFont, ForeColor = Theme.SecondaryText, Location = new Point(16, 74), AutoSize = false, Size = new Size(902, 40) };
        _browseBtn = new ModernButton { Text = "Browse...", Location = new Point(16, 122), Size = new Size(128, 32) };
        _browseBtn.Click += (s, e) => Browse();
        _selCard.Controls.Add(selTitle);
        _selCard.Controls.Add(selHint);
        _selCard.Controls.Add(_pathLabel);
        _selCard.Controls.Add(_browseBtn);
        Controls.Add(_selCard);

        _infoCard = new RoundedPanel { Location = new Point(24, 314), Size = new Size(934, 250), FillColor = Theme.Card };
        var infoTitle = new Label { Text = "Game Information", Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = Theme.PrimaryText, Location = new Point(16, 16), AutoSize = true };
        var infoNote = new Label { Text = "Review the detected details. Edit the App ID manually or search SteamDB if detection is wrong.", Font = Theme.SmallFont, ForeColor = Theme.SecondaryText, Location = new Point(16, 48), AutoSize = true };
        string[] rowLabels = { "Game Name", "Steam App ID", "DLL Architecture", "Game Directory" };
        _infoLabels = new Label[rowLabels.Length];
        int yy = 80;
        for (int i = 0; i < rowLabels.Length; i++)
        {
            var key = new Label { Text = rowLabels[i] + ":", Font = Theme.BodyFont, ForeColor = Theme.SecondaryText, Location = new Point(16, yy), AutoSize = true };
            var val = new Label { Text = "-", Font = Theme.BodyFont, ForeColor = Theme.PrimaryText, Location = new Point(200, yy), AutoSize = false, Size = new Size(702, 23) };
            _infoCard.Controls.Add(key);
            _infoCard.Controls.Add(val);
            _infoLabels[i] = val;
            yy += 28;
        }

        var manual = new ModernButton { Text = "Manual App ID", Location = new Point(16, 202), Size = new Size(144, 32), IsPrimary = false };
        var search = new ModernButton { Text = "Search SteamDB", Location = new Point(172, 202), Size = new Size(154, 32), IsPrimary = false };
        manual.Click += (s, e) => ManualAppId();
        search.Click += (s, e) => SearchSteamDb();
        _infoCard.Controls.Add(infoTitle);
        _infoCard.Controls.Add(infoNote);
        _infoCard.Controls.Add(manual);
        _infoCard.Controls.Add(search);
        Controls.Add(_infoCard);

        RefreshFromState();
    }

    private void Browse()
    {
        using var ofd = new OpenFileDialog
        {
            Filter = "Steam API DLL|steam_api.dll;steam_api64.dll|All files|*.*",
            Title = "Select Steam API DLL"
        };
        if (ofd.ShowDialog(this) == DialogResult.OK) HandleDll(ofd.FileName);
    }

    private async void HandleDll(string path)
    {
        if (!FileSystemService.IsValidDll(path))
        {
            MessageBox.Show(this, "Invalid or unsupported DLL. Select steam_api.dll or steam_api64.dll.", "Invalid DLL", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var game = AppState.CurrentGame;
        game.DllPath = path;
        game.Directory = Path.GetDirectoryName(path) ?? string.Empty;
        game.Architecture = FileSystemService.GetArchitecture(path);
        game.GameName = string.Empty;
        _pathLabel.Text = path;
        _pathLabel.ForeColor = Theme.PrimaryText;

        var (appId, name, conf) = GameDetectionService.Detect(game.Directory);
        if (!string.IsNullOrEmpty(appId)) game.AppId = appId;
        if (!string.IsNullOrEmpty(name)) game.GameName = name;
        game.DetectionConfidence = conf;
        if (!string.IsNullOrEmpty(game.AppId))
        {
            var lookup = await SteamDbSearchService.LookupAsync(game.AppId);
            var single = lookup ?? new SteamDbResult { Name = game.GameName, AppId = game.AppId };
            using (var dlg = new SteamDbSearchDialog(single))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.Selected != null)
                {
                    game.GameName = dlg.Selected.Name;
                    game.AppId = dlg.Selected.AppId;
                    RefreshFromState();
                    AppState.Navigate("Generator");
                    return;
                }
            }
            using (var dlg2 = new SteamDbSearchDialog(game.GameName))
            {
                if (dlg2.ShowDialog(this) == DialogResult.OK && dlg2.Selected != null)
                {
                    game.GameName = dlg2.Selected.Name;
                    game.AppId = dlg2.Selected.AppId;
                    RefreshFromState();
                    AppState.Navigate("Generator");
                    return;
                }
            }
        }
        RefreshFromState();
    }

    private void RefreshFromState()
    {
        var g = AppState.CurrentGame;
        _infoLabels[0].Text = string.IsNullOrEmpty(g.GameName) ? "-" : g.GameName;
        _infoLabels[1].Text = string.IsNullOrEmpty(g.AppId) ? "-" : g.AppId;
        _infoLabels[2].Text = string.IsNullOrEmpty(g.Architecture) ? "-" : g.Architecture;
        _infoLabels[3].Text = string.IsNullOrEmpty(g.Directory) ? "-" : g.Directory;
    }

    private void ManualAppId()
    {
        using var dlg = new ManualAppIdDialog(AppState.CurrentGame.AppId);
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            AppState.CurrentGame.AppId = dlg.AppId;
            RefreshFromState();
        }
    }

    private void SearchSteamDb()
    {
        using var dlg = new SteamDbSearchDialog(AppState.CurrentGame.GameName);
        if (dlg.ShowDialog(this) == DialogResult.OK && dlg.Selected != null)
        {
            AppState.CurrentGame.GameName = dlg.Selected.Name;
            AppState.CurrentGame.AppId = dlg.Selected.AppId;
            RefreshFromState();
        }
    }
}
