using System.IO;
using System.Windows.Forms;
using GBE_Fork_Manager.Controls;
using GBE_Fork_Manager.Models;
using GBE_Fork_Manager.Services;

namespace GBE_Fork_Manager.Forms;

public class GeneratorForm : Form
{
    private readonly TextBox _logBox = new();
    private readonly TextBox _pathBox = new();
    private readonly ModernButton _genBtn = new() { Text = "Generate Configuration", Size = new Size(200, 40) };

    public GeneratorForm()
    {
        BackColor = Theme.Background;
        Padding = new Padding(24);

        var title = new Label { Text = "Generator", Font = Theme.TitleFont, ForeColor = Theme.PrimaryText, AutoSize = true, Location = new Point(24, 20) };
        Controls.Add(title);

        var pathLabel = new Label { Text = "Generator executable path:", Font = Theme.BodyFont, ForeColor = Theme.SecondaryText, Location = new Point(24, 70), AutoSize = true };
        _pathBox.Location = new Point(24, 95);
        _pathBox.Size = new Size(600, 24);
        _pathBox.BackColor = Theme.SecondaryPanel;
        _pathBox.ForeColor = Theme.PrimaryText;
        _pathBox.Text = AppState.GeneratorPath;
        Controls.Add(pathLabel);
        Controls.Add(_pathBox);

        _genBtn.Location = new Point(24, 135);
        _genBtn.Click += async (s, e) => await GenerateAsync();
        Controls.Add(_genBtn);

        _logBox.Location = new Point(24, 190);
        _logBox.Size = new Size(900, 400);
        _logBox.Multiline = true;
        _logBox.ScrollBars = ScrollBars.Vertical;
        _logBox.BackColor = Theme.SecondaryPanel;
        _logBox.ForeColor = Theme.PrimaryText;
        _logBox.BorderStyle = BorderStyle.FixedSingle;
        _logBox.Font = new Font("Consolas", 9.5f);
        _logBox.ReadOnly = true;
        Controls.Add(_logBox);
    }

    private async Task GenerateAsync()
    {
        var game = AppState.CurrentGame;
        if (string.IsNullOrWhiteSpace(game.AppId))
        {
            MessageBox.Show(this, "Steam App ID is required.", "Missing App ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!GeneratorService.Validate(_pathBox.Text))
        {
            MessageBox.Show(this, "Generator executable not configured.", "Missing Generator", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        AppState.GeneratorPath = _pathBox.Text;
        _genBtn.Enabled = false;
        _logBox.Clear();
        AppendLog($"Starting generation for {game.GameName} ({game.AppId})...");
        try
        {
            int exit = await GeneratorService.RunAsync(_pathBox.Text, game.AppId, AppendLog, l => AppendLog("[ERR] " + l));
            AppendLog($"Process exited with code {exit}.");
            var status = exit == 0 ? "Success" : "Failed";
            var outDir = Path.Combine(Path.GetDirectoryName(_pathBox.Text) ?? "", "output", game.AppId);
            HistoryService.Add(new OperationHistory { GameName = game.GameName, AppId = game.AppId, Date = DateTime.Now, Status = status, OutputDirectory = outDir, Log = _logBox.Text });
            if (exit == 0)
            {
                MessageBox.Show(this, "Configuration Successful", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AppState.Navigate("Apply Changes");
            }
        }
        catch (Exception ex)
        {
            AppendLog("Exception: " + ex.Message);
        }
        finally
        {
            _genBtn.Enabled = true;
        }
    }

    private void AppendLog(string line)
    {
        if (InvokeRequired) { BeginInvoke(new Action<string>(AppendLog), line); return; }
        _logBox.AppendText(line + Environment.NewLine);
        _logBox.ScrollToCaret();
    }
}
