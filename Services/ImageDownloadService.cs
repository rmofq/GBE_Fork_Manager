using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Windows.Forms;
using GBE_Fork_Manager;

namespace GBE_Fork_Manager.Services;

public static class ImageDownloadService
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(15) };

    public static async Task LoadIntoAsync(PictureBox pic, string url)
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
}
