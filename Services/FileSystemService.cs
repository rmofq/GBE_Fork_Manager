namespace GBE_Fork_Manager.Services;

public static class FileSystemService
{
    public static bool IsValidDll(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) return false;
        var name = Path.GetFileName(path).ToLowerInvariant();
        return name == "steam_api.dll" || name == "steam_api64.dll";
    }

    public static string GetArchitecture(string path)
    {
        try
        {
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read);
            using var br = new BinaryReader(fs);
            if (br.ReadUInt16() != 0x5A4D) return "Unknown";
            fs.Seek(0x3C, SeekOrigin.Begin);
            int peOffset = br.ReadInt32();
            fs.Seek(peOffset, SeekOrigin.Begin);
            if (br.ReadUInt32() != 0x00004550) return "Unknown";
            ushort machine = br.ReadUInt16();
            return machine switch { 0x014C => "x86", 0x8664 => "x64", _ => "Unknown" };
        }
        catch { return "Unknown"; }
    }
}
