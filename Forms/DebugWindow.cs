using System.IO;
using System.Linq;
using System.Windows.Forms;
using GBE_Fork_Manager.Controls;

using GBE_Fork_Manager;
using System.Linq;

namespace GBE_Fork_Manager.Forms;

public class DebugWindow : Form
{
    public DebugWindow()
    {
        Text = "Debug";
        Size = new Size(400, 200);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Theme.Background;
        ForeColor = Theme.PrimaryText;

        var title = new Label { Text = "Debug Tools", Font = Theme.TitleFont, ForeColor = Theme.PrimaryText, AutoSize = true, Location = new Point(16, 16) };
        Controls.Add(title);

        var note = new Label { Text = "Generate screenshots for UI review.", Font = Theme.SmallFont, ForeColor = Theme.SecondaryText, Location = new Point(16, 56), AutoSize = true };
        Controls.Add(note);

        var genBtn = new ModernButton { Text = "Generate Screenshots", Location = new Point(16, 90), Size = new Size(200, 32) };
        genBtn.Click += (s, e) =>
        {
            var m = Application.OpenForms.OfType<MainForm>().FirstOrDefault();
            if (m != null) m.CaptureAll("screenshots");
            var folder = Path.Combine(AppContext.BaseDirectory, "screenshots");
            if (Directory.Exists(folder)) System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = folder, UseShellExecute = true });
            Clipboard.SetText("Review these WinForms screenshots and the layout.txt bounds. Identify visually inconsistent, overlapping, clipped, or misaligned elements. Suggest exact coordinate/size adjustments per control. Keep the existing dark theme and spacing.");
            MessageBox.Show(this, "Screenshots saved to screenshots folder. AI prompt copied to clipboard.", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
        };
        Controls.Add(genBtn);

    }
}

