using System.IO;
using System.Net.Http;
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
    private readonly FlowLayoutPanel _flow = new();
    private readonly ModernButton _searchBtn = new() { Text = "Search", Size = new Size(90, 30) };
    private readonly List<SteamDbResult> _results = new();
    private SteamDbResult? _selected;
    private SteamDbResult? _singleResult;
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(15) };

    public SteamDbSearchDialog(SteamDbResult? singleResult, string initialTerm = "") : this(initialTerm)
    {
        _singleResult = singleResult;
        if (singleResult != null)
        {
            Text = "Confirm Game";
            ClientSize = new Size(560, 404);
            _search.Visible = false;
            _searchBtn.Visible = false;
            _flow.Location = new Point(20, 20);
            _flow.Size = new Size(520, 296);
            _flow.Controls.Clear();
            var card = new RoundedPanel { Size = new Size(494, 292), FillColor = Theme.Card, Cursor = Cursors.Hand, Location = new Point(20, 20) };
            var pic = new PictureBox { Size = new Size(462, 206), Location = new Point(16, 16), SizeMode = PictureBoxSizeMode.StretchImage, BackColor = Theme.SecondaryPanel };
            var lbl = new Label { Text = $"{singleResult.Name}\n{singleResult.AppId}", Font = Theme.BodyFont, ForeColor = Theme.PrimaryText, Location = new Point(16, 232), Size = new Size(462, 44), AutoSize = false };
            card.Controls.Add(pic);
            card.Controls.Add(lbl);
            _flow.Controls.Add(card);
            _ = LoadImageAsync(pic, singleResult.ImageUrl);
            var msg = new Label { Text = "Is this the correct game?", Font = Theme.BodyFont, ForeColor = Theme.PrimaryText, Location = new Point(20, 322), AutoSize = true };
            var yes = new ModernButton { Text = "Yes", Location = new Point(20, 352), Size = new Size(90, 32) };
            var no = new ModernButton { Text = "No", Location = new Point(120, 352), Size = new Size(90, 32), IsPrimary = false };
            yes.Click += (s, e) => { Selected = singleResult; DialogResult = DialogResult.OK; Close(); };
            no.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(msg);
            Controls.Add(yes);
            Controls.Add(no);
        }
    }

    public SteamDbSearchDialog(string initialTerm)
    {
        Text = "Search Steam Games";
        FormBorderStyle = FormBorderStyle.Sizable;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(860, 600);
        BackColor = Theme.Background;
        MinimumSize = new Size(700, 500);

        var lbl = new Label { Text = "Search term", ForeColor = Theme.PrimaryText, Location = new Point(20, 16), AutoSize = true };
        _search.Location = new Point(20, 36);
        _search.Size = new Size(722, 27);
        _search.Text = initialTerm;
        _search.BackColor = Theme.SecondaryPanel;
        _search.ForeColor = Theme.PrimaryText;
        _searchBtn.Location = new Point(750, 35);
        _flow.Location = new Point(20, 70);
        _flow.Size = new Size(820, 510);
        _flow.AutoScroll = true;
        _flow.BackColor = Theme.SecondaryPanel;
        _flow.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        var cancel = new ModernButton { Text = "Cancel", Location = new Point(120, 550), Size = new Size(90, 30), IsPrimary = false, Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
        cancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
        _searchBtn.Click += async (s, e) => await DoSearch();
        AcceptButton = (IButtonControl)_searchBtn;

        Controls.Add(lbl);
        Controls.Add(_search);
        Controls.Add(_searchBtn);
        Controls.Add(_flow);
        Controls.Add(cancel);

        Resize += (s, e) => { _flow.Width = ClientSize.Width - 40; _flow.Height = ClientSize.Height - 130; };
        if (!string.IsNullOrWhiteSpace(initialTerm)) _ = DoSearch();
    }

    private async Task DoSearch()
    {
        _searchBtn.Enabled = false;
        _flow.Controls.Clear();
        _results.Clear();
        try
        {
            var res = await SteamDbSearchService.SearchAsync(_search.Text);
            foreach (var r in res)
            {
                _results.Add(r);
                var card = CreateCard(r);
                _flow.Controls.Add(card);
                var pic = card.Controls.OfType<PictureBox>().FirstOrDefault();
                if (pic != null) _ = LoadImageAsync(pic, r.ImageUrl);
            }
            if (_results.Count == 0)
            {
                _flow.Controls.Add(new Label { Text = "No results", ForeColor = Theme.SecondaryText, AutoSize = true });
            }
        }
        catch { _flow.Controls.Add(new Label { Text = "Search failed", ForeColor = Theme.Error, AutoSize = true }); }
        _searchBtn.Enabled = true;
    }

    private Control CreateCard(SteamDbResult r)
    {
        var card = new RoundedPanel { Size = new Size(251, 188), FillColor = Theme.Card, Margin = new Padding(8), Cursor = Cursors.Hand };
        var pic = new PictureBox { Size = new Size(235, 84), Location = new Point(8, 8), SizeMode = PictureBoxSizeMode.Zoom, BackColor = Theme.SecondaryPanel };
        var lbl = new Label { Text = $"{r.Name}\n{r.AppId}", Font = new Font(Theme.SmallFont.FontFamily, 8f), ForeColor = Theme.PrimaryText, Location = new Point(8, 98), Size = new Size(235, 78), AutoSize = false };
        card.Controls.Add(pic);
        card.Controls.Add(lbl);
        card.Click += (s, e) => SelectCard(r);
        foreach (Control cc in card.Controls) cc.Click += (s, e) => SelectCard(r);
        return card;
    }

    private async Task LoadImageAsync(PictureBox pic, string url)
    {
        if (string.IsNullOrWhiteSpace(url)) return;
        try
        {
            var bytes = await Http.GetByteArrayAsync(url);
            using var ms = new MemoryStream(bytes);
            var img = Image.FromStream(ms);
            pic.Image = new Bitmap(img);
        }
        catch { pic.BackColor = Theme.Accent; }
    }

    private void SelectCard(SteamDbResult r)
    {
        _selected = r;
        Selected = r;
        if (MessageBox.Show(this, $"Use {r.Name} ({r.AppId})?", "Confirm Selection", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}

