using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace GBE_Fork_Manager;

public static class AppIcon
{
    public static Icon LoadIcon()
    {
        try
        {
            using Stream? stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("GBE_Fork_Manager.app.ico");
            if (stream != null) return new Icon(stream);
        }
        catch { }
        return SystemIcons.Application;
    }

    public static Image LoadImage()
    {
        try
        {
            using var icon = LoadIcon();
            return icon.ToBitmap();
        }
        catch { return SystemIcons.Application.ToBitmap(); }
    }
}


