using System.IO;
using System.Windows.Forms;
using GBE_Fork_Manager.Controls;
using GBE_Fork_Manager.Models;
using GBE_Fork_Manager.Services;

namespace GBE_Fork_Manager.Forms;

public class GeneratorForm : Form
{
    private readonly TextBox _logBox = new();
    private readonly TextBox _inputBox = new();
    private readonly Label _outputLabel = new();
    private readonly ModernButton _genBtn = new() { Text = "Generate Configuration", Size = new Size(200, 40) };
    private readonly ModernButton _openBtn = new() { Text = "Open Output Folder", Size = new Size(160, 32), IsPrimary = false };
    private readonly ModernButton _copyBtn = new() { Text = "Copy Path", Size = new Size(90, 32), IsPrimary = false };
    private readonly ModernButton _copyTextBtn = new() { Text = "Copy Text", Size = new Size(90, 32), IsPrimary = false };
    private readonly ModernButton _sendBtn = new() { Text = "Enter", Size = new Size(80, 32), IsPrimary = false };
    private readonly ModernButton _cancelBtn = new() { Text = "Cancel", Size = new Size(90, 32), IsPrimary = false, Enabled = false };
    private CancellationTokenSource? _cts;

    public GeneratorForm()
    {
        BackColor = Theme.Background;
        Padding = new Padding(24);

        var title = new Label { Text = "Generator", Font = Theme.TitleFont, ForeColor = Theme.PrimaryText, AutoSize = true, Location = new Point(24, 20) };
        Controls.Add(title);

        var note = new Label
        {
            Text = "Runs generate_emu_config.exe using the configured generator path and the App ID from Game Configuration. Progress is shown below. Enter Steam Guard code and press Enter if required.",
            Font = Theme.SmallFont,
            ForeColor = Theme.SecondaryText,
            Location = new Point(24, 60),
            AutoSize = true,
            MaximumSize = new Size(900, 0)
        };
        Controls.Add(note);

        _genBtn.Location = new Point(24, 124);
        _genBtn.Click += async (s, e) => await GenerateAsync();
        Controls.Add(_genBtn);

        _cancelBtn.Location = new Point(230, 124);
        _cancelBtn.Click += (s, e) => { _cts?.Cancel(); };
        Controls.Add(_cancelBtn);

        var inputLabel = new Label { Text = "Steam Guard code:", Font = Theme.BodyFont, ForeColor = Theme.SecondaryText, Location = new Point(340, 134), AutoSize = true };
        _inputBox.Location = new Point(470, 130);
        _inputBox.Size = new Size(180, 24);
        _inputBox.BackColor = Theme.SecondaryPanel;
        _inputBox.ForeColor = Theme.PrimaryText;
        _sendBtn.Location = new Point(660, 126);
        _sendBtn.Click += (s, e) => { bool ok = GeneratorService.WriteInput(_inputBox.Text + "\r\n"); AppendLog("> " + _inputBox.Text + (ok ? "" : " [write failed]")); _inputBox.Clear(); };
        _inputBox.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { _sendBtn.PerformClick(); e.SuppressKeyPress = true; } };
        Controls.Add(inputLabel);
        Controls.Add(_inputBox);
        Controls.Add(_sendBtn);

        _logBox.Location = new Point(24, 176);
        _logBox.Size = new Size(900, 350);
        _logBox.Multiline = true;
        _logBox.ScrollBars = ScrollBars.Vertical;
        _logBox.BackColor = Theme.SecondaryPanel;
        _logBox.ForeColor = Theme.PrimaryText;
        _logBox.BorderStyle = BorderStyle.FixedSingle;
        _logBox.Font = new Font("Consolas", 9.5f);
        _logBox.ReadOnly = true;
        Controls.Add(_logBox);

        _outputLabel.Location = new Point(24, 536);
        _outputLabel.Size = new Size(470, 20);
        _outputLabel.ForeColor = Theme.SecondaryText;
        Controls.Add(_outputLabel);

        _openBtn.Location = new Point(504, 532);
        _openBtn.Click += (s, e) => OpenOutput();
        Controls.Add(_openBtn);

        _copyTextBtn.Location = new Point(706, 532);
        _copyTextBtn.Click += (s, e) => Clipboard.SetText(_logBox.Text);
        Controls.Add(_copyTextBtn);

        _copyBtn.Location = new Point(818, 532);
        _copyBtn.Click += (s, e) => CopyOutput();
        Controls.Add(_copyBtn);
    }

    private async Task GenerateAsync()
    {
        var game = AppState.CurrentGame;
        if (string.IsNullOrWhiteSpace(game.AppId))
        {
            MessageBox.Show(this, "Steam App ID is required. Select a game DLL first.", "Missing App ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            AppState.Navigate("Game Configuration");
            return;
        }
        if (!GeneratorService.Validate(AppState.GeneratorPath))
        {
            MessageBox.Show(this, "Generator executable not configured or missing. Set it in Settings.", "Missing Generator", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            AppState.Navigate("Settings");
            return;
        }
        _genBtn.Enabled = false;
        _cancelBtn.Enabled = true;
        _logBox.Clear();
        AppendLog($"Starting generation for {game.GameName} ({game.AppId})...");
        var cts = new CancellationTokenSource();
        try
        {
            int exit = await GeneratorService.RunAsync(AppState.GeneratorPath, game.AppId, AppendLog, l => AppendLog("[ERR] " + l), cts.Token);
            AppendLog($"Process exited with code {exit}.");
            var status = exit == 0 ? "Success" : "Failed";
            var outDir = Path.Combine(Path.GetDirectoryName(AppState.GeneratorPath) ?? "", "output", game.AppId);
            _outputLabel.Text = "Output: " + outDir;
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
            _cancelBtn.Enabled = false;
        }
    }

    private void AppendLog(string line)
    {
        if (InvokeRequired) { BeginInvoke(new Action<string>(AppendLog), line); return; }
        _logBox.AppendText(line + Environment.NewLine);
        _logBox.ScrollToCaret();
    }

    private void OpenOutput()
    {
        var genDir = Path.GetDirectoryName(AppState.GeneratorPath);
        if (string.IsNullOrEmpty(genDir)) return;
        var game = AppState.CurrentGame;
        var outDir = Path.Combine(genDir, "output", game.AppId);
        if (!Directory.Exists(outDir))
        {
            MessageBox.Show(this, "Output directory not found.", "Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = outDir, UseShellExecute = true });
    }

    private void CopyOutput()
    {
        var genDir = Path.GetDirectoryName(AppState.GeneratorPath);
        if (string.IsNullOrEmpty(genDir)) return;
        var game = AppState.CurrentGame;
        var outDir = Path.Combine(genDir, "output", game.AppId);
        Clipboard.SetText(outDir);
    }
}
