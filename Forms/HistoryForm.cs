using System.IO;
using System.Windows.Forms;
using GBE_Fork_Manager.Controls;
using GBE_Fork_Manager.Models;
using GBE_Fork_Manager.Services;

namespace GBE_Fork_Manager.Forms;

public class HistoryForm : Form
{
    private readonly DataGridView _grid = new();
    private readonly List<OperationHistory> _items = new();

    public HistoryForm()
    {
        BackColor = Theme.Background;
        Padding = new Padding(24);

        var title = new Label { Text = "History", Font = Theme.TitleFont, ForeColor = Theme.PrimaryText, AutoSize = true, Location = new Point(24, 20) };
        Controls.Add(title);

        var note = new Label { Text = "Previous generation operations.", Font = Theme.SmallFont, ForeColor = Theme.SecondaryText, Location = new Point(24, 72), AutoSize = true, MaximumSize = new Size(900, 0) };
        Controls.Add(note);

        _grid.Location = new Point(24, 112);
        _grid.Size = new Size(934, 591);
        _grid.BackgroundColor = Theme.Card;
        _grid.ForeColor = Theme.PrimaryText;
        _grid.GridColor = Theme.Border;
        _grid.EnableHeadersVisualStyles = false;
        _grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.SecondaryPanel;
        _grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.PrimaryText;
        _grid.DefaultCellStyle.BackColor = Theme.Card;
        _grid.DefaultCellStyle.ForeColor = Theme.PrimaryText;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.MultiSelect = false;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.RowHeadersVisible = false;
        _grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _grid.Columns.Add("Game", "Game Name");
        _grid.Columns.Add("AppId", "App ID");
        _grid.Columns.Add("Date", "Date");
        _grid.Columns.Add("Status", "Status");
        _grid.Columns.Add("Output", "Output Directory");
        _grid.Columns["Game"]!.Width = 240;
        _grid.Columns["AppId"]!.Width = 90;
        _grid.Columns["Date"]!.Width = 232;
        _grid.Columns["Status"]!.Width = 90;
        _grid.Columns["Output"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        _grid.Columns["Output"]!.MinimumWidth = 280;
        Controls.Add(_grid);

        var openBtn = new ModernButton { Text = "Open Folder", Location = new Point(24, 715), Size = new Size(120, 32), IsPrimary = false };
        var viewBtn = new ModernButton { Text = "View Log", Location = new Point(156, 715), Size = new Size(120, 32), IsPrimary = false };
        var clearBtn = new ModernButton { Text = "Clear History", Location = new Point(288, 715), Size = new Size(130, 32), IsPrimary = false };
        openBtn.Click += (s, e) => OpenSelected();
        viewBtn.Click += (s, e) => ViewSelected();
        clearBtn.Click += (s, e) => Clear();
        Controls.Add(openBtn);
        Controls.Add(viewBtn);
        Controls.Add(clearBtn);

        LoadData();
        VisibleChanged += (s, e) => { if (Visible) LoadData(); };
    }

    private void LoadData()
    {
        _items.Clear();
        _items.AddRange(HistoryService.Load());
        _grid.Rows.Clear();
        foreach (var h in _items)
        {
            _grid.Rows.Add(h.GameName, h.AppId, h.Date.ToString("g"), h.Status, h.OutputDirectory);
        }
    }

    private OperationHistory? SelectedItem()
    {
        if (_grid.CurrentRow == null) return null;
        int idx = _grid.CurrentRow.Index;
        if (idx < 0 || idx >= _items.Count) return null;
        return _items[idx];
    }

    private void OpenSelected()
    {
        var h = SelectedItem();
        if (h == null) return;
        if (!Directory.Exists(h.OutputDirectory))
        {
            MessageBox.Show(this, "Output directory not found.", "Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = h.OutputDirectory, UseShellExecute = true });
    }

    private void ViewSelected()
    {
        var h = SelectedItem();
        if (h == null) return;
        MessageBox.Show(this, string.IsNullOrWhiteSpace(h.Log) ? "No log stored." : h.Log, "Log", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void Clear()
    {
        if (MessageBox.Show(this, "Clear all history?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        HistoryService.Clear();
        LoadData();
    }
}
