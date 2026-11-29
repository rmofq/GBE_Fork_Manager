using System.Windows.Forms;
using GBE_Fork_Manager.Controls;
using GBE_Fork_Manager.Models;
using GBE_Fork_Manager.Services;

using GBE_Fork_Manager;

namespace GBE_Fork_Manager.Forms;

public class SteamDbSearchDialog : Form
{
    public SteamDbResult? Selected { get; private set; }
    private readonly TextBox _search = new();
    private readonly ListBox _list = new();
    private readonly List<SteamDbResult> _results = new();
    private readonly ModernButton _searchBtn = new() { Text = "Search", Size = new Size(90, 30) };

    public SteamDbSearchDialog(string initialTerm)
    {
        Text = "Search Steam Games";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(520, 420);
        BackColor = Theme.Background;

        var lbl = new Label { Text = "Search term", ForeColor = Theme.PrimaryText, Location = new Point(20, 16), AutoSize = true };
        _search.Location = new Point(20, 36);
        _search.Size = new Size(380, 24);
        _search.Text = initialTerm;
        _search.BackColor = Theme.SecondaryPanel;
        _search.ForeColor = Theme.PrimaryText;
        _searchBtn.Location = new Point(410, 34);
        _list.Location = new Point(20, 70);
        _list.Size = new Size(480, 280);
        _list.BackColor = Theme.SecondaryPanel;
        _list.ForeColor = Theme.PrimaryText;
        var selectBtn = new ModernButton { Text = "Select", Size = new Size(90, 30), Location = new Point(20, 360) };
        var cancel = new ModernButton { Text = "Cancel", Location = new Point(120, 360), Size = new Size(90, 30), IsPrimary = false };
        cancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
        _searchBtn.Click += async (s, e) => await DoSearch();
        selectBtn.Click += (s, e) => SelectCurrent();
        AcceptButton = (IButtonControl)_searchBtn;

        Controls.Add(lbl);
        Controls.Add(_search);
        Controls.Add(_searchBtn);
        Controls.Add(_list);
        Controls.Add(selectBtn);
        Controls.Add(cancel);
    }

    private async Task DoSearch()
    {
        _searchBtn.Enabled = false;
        _list.Items.Clear();
        _results.Clear();
        try
        {
            var res = await SteamDbSearchService.SearchAsync(_search.Text);
            foreach (var r in res)
            {
                _results.Add(r);
                _list.Items.Add($"{r.Name}  ({r.AppId})");
            }
            if (_results.Count == 0) _list.Items.Add("No results");
        }
        catch { _list.Items.Add("Search failed"); }
        _searchBtn.Enabled = true;
    }

    private void SelectCurrent()
    {
        if (_list.SelectedIndex < 0 || _list.SelectedIndex >= _results.Count) return;
        Selected = _results[_list.SelectedIndex];
        DialogResult = DialogResult.OK;
        Close();
    }
}


