using System.Globalization;
using ParserCore;

namespace ParserDesigner;

/// <summary>
/// Remembered splitter positions of the main window, as proportions in layout-windows.properties (per user, beside
/// appearance-windows.properties): Message against the rest, the regex against the lower area, and the debug grid
/// against Diagnostics. Missing or invalid values give null, and the window uses its defaults.
/// </summary>
internal static class PaneLayout
{
    public static readonly string[] Keys = ["message", "pattern", "debug"];
    public static string SettingsPath { get; set; } = UserData.PathFor("layout-windows.properties");

    public static Dictionary<string, double> Load()
    {
        var shares = new Dictionary<string, double>(StringComparer.Ordinal);
        try
        {
            if (!File.Exists(SettingsPath) || new FileInfo(SettingsPath).Length > 4096)
                return shares;
            foreach (string raw in File.ReadAllLines(SettingsPath))
            {
                int equals = raw.IndexOf('=');
                if (equals <= 0)
                    continue;
                string key = raw[..equals].Trim();
                if (Keys.Contains(key) && double.TryParse(raw[(equals + 1)..].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double share) &&
                    double.IsFinite(share) && share is > 0.05 and < 0.95)
                    shares[key] = share;
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        return shares;
    }

    public static void Save(IReadOnlyDictionary<string, double> shares)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
            string temp = SettingsPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
            File.WriteAllText(temp, string.Concat(shares.Where(s => Keys.Contains(s.Key) && double.IsFinite(s.Value) && s.Value is > 0.05 and < 0.95)
                .Select(s => s.Key + "=" + s.Value.ToString("0.###", CultureInfo.InvariantCulture) + "\n")));
            File.Move(temp, SettingsPath, true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    }

    /// <summary>The splitter position as a share of the space it divides.</summary>
    public static double Share(SplitContainer split)
    {
        int size = split.Orientation == Orientation.Horizontal ? split.Height : split.Width;
        return size <= split.SplitterWidth ? 0 : (double)split.SplitterDistance / (size - split.SplitterWidth);
    }

    /// <summary>
    /// Sets both panels' minimum sizes when the splitter has room for them. The splitter is first moved inside the new
    /// limits: a SplitContainer throws when a minimum would put its current position out of range.
    /// </summary>
    public static void SetMinimums(SplitContainer split, int panel1, int panel2)
    {
        int size = (split.Orientation == Orientation.Horizontal ? split.Height : split.Width) - split.SplitterWidth;
        if (size < panel1 + panel2)
            return;
        split.Panel1MinSize = 0;
        split.Panel2MinSize = 0;
        split.SplitterDistance = Math.Clamp(split.SplitterDistance, panel1, size - panel2);
        split.Panel1MinSize = panel1;
        split.Panel2MinSize = panel2;
    }

    /// <summary>Moves the splitter to a share of the space, within both panels' minimum sizes.</summary>
    public static void Apply(SplitContainer split, double share)
    {
        int size = (split.Orientation == Orientation.Horizontal ? split.Height : split.Width) - split.SplitterWidth;
        if (size <= split.Panel1MinSize + split.Panel2MinSize)
            return;
        split.SplitterDistance = Math.Clamp((int)Math.Round(size * share), split.Panel1MinSize, size - split.Panel2MinSize);
    }
}
