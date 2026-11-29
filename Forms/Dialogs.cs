using GBE_Fork_Manager.Models;
using GBE_Fork_Manager.Controls;

namespace GBE_Fork_Manager.Forms;

public class ManualAppIdDialog : Form
{
    public string AppId { get; private set; } = string.Empty;
    public ManualAppIdDialog(string current) { Text = "Enter App ID"; }
}

public class SteamDbSearchDialog : Form
{
    public SteamDbResult? Selected { get; private set; }
    public SteamDbSearchDialog(string initialTerm) { Text = "Search Steam Games"; }
}

