using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Reflection;

namespace GBE_Fork_Manager;

public static class Theme
{
    private static readonly PrivateFontCollection FontCollection = new();
    private static FontFamily? _family;

    private static FontFamily GetFamily()
    {
        if (_family is not null) return _family;
        try
        {
            string tempPath = Path.Combine(Path.GetTempPath(), "GBE_Fork_Manager.JetBrainsMono-Regular.ttf");
            if (!File.Exists(tempPath))
            {
                using Stream? stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("GBE_Fork_Manager.JetBrainsMono-Regular.ttf");
                if (stream is not null)
                {
                    using FileStream output = File.Create(tempPath);
                    stream.CopyTo(output);
                }
            }
            if (File.Exists(tempPath))
            {
                FontCollection.AddFontFile(tempPath);
                _family = FontCollection.Families.FirstOrDefault();
            }
        }
        catch { }
        _family ??= new FontFamily("Consolas");
        return _family;
    }

    public static readonly Color Background = ColorTranslator.FromHtml("#111318");
    public static readonly Color Sidebar = ColorTranslator.FromHtml("#171A21");
    public static readonly Color Card = ColorTranslator.FromHtml("#1C2029");
    public static readonly Color SecondaryPanel = ColorTranslator.FromHtml("#232834");
    public static readonly Color Accent = ColorTranslator.FromHtml("#4C8DFF");
    public static readonly Color PrimaryText = ColorTranslator.FromHtml("#F1F3F5");
    public static readonly Color SecondaryText = ColorTranslator.FromHtml("#929AA8");
    public static readonly Color Border = ColorTranslator.FromHtml("#303642");
    public static readonly Color Success = ColorTranslator.FromHtml("#35C98A");
    public static readonly Color Warning = ColorTranslator.FromHtml("#E8B65A");
    public static readonly Color Error = ColorTranslator.FromHtml("#EF6262");

    public static FontFamily FontFamily => GetFamily();

    public static Font TitleFont = new(GetFamily(), 19f, FontStyle.Bold);
    public static Font SubtitleFont = new(GetFamily(), 10f, FontStyle.Regular);
    public static Font BodyFont = new(GetFamily(), 9f, FontStyle.Regular);
    public static Font SmallFont = new(GetFamily(), 8f, FontStyle.Regular);
    public static Font NavFont = new(GetFamily(), 10f, FontStyle.Regular);
}
