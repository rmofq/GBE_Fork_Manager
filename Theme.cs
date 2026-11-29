using System.Drawing;

namespace GBE_Fork_Manager;

public static class Theme
{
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

    public static Font TitleFont = new("Segoe UI", 20f, FontStyle.Bold);
    public static Font SubtitleFont = new("Segoe UI", 11f, FontStyle.Regular);
    public static Font BodyFont = new("Segoe UI", 10f, FontStyle.Regular);
    public static Font SmallFont = new("Segoe UI", 9f, FontStyle.Regular);
    public static Font NavFont = new("Segoe UI", 11f, FontStyle.Regular);
}
