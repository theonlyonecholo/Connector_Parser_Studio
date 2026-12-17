namespace ParserDesigner.CrossPlatform;

/// <summary>Remembered heights of the main window's Message, pattern and lower panes, stored per user as proportions.</summary>
internal static class PaneLayout
{
    public static string SettingsPath { get; set; } = Ui.LocalDataPath("layout.properties");

    /// <summary>The saved proportions, or null when none are saved or the file is invalid.</summary>
    public static double[]? Load()
    {
        try
        {
            if (!File.Exists(SettingsPath) || new FileInfo(SettingsPath).Length > 4096)
                return null;
            foreach (string raw in File.ReadAllLines(SettingsPath))
            {
                if (!raw.StartsWith("panes=", StringComparison.Ordinal))
                    continue;
                var parts = raw["panes=".Length..].Split(',');
                var weights = new double[parts.Length];
                for (int i = 0; i < parts.Length; i++)
                    if (!double.TryParse(parts[i], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out weights[i]))
                        return null;
                return weights.Length == 3 && weights.All(w => double.IsFinite(w) && w > 0) ? weights : null;
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        return null;
    }

    public static void Save(IReadOnlyList<double> weights)
    {
        if (weights.Count != 3 || !weights.All(w => double.IsFinite(w) && w > 0))
            return;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
            string temp = SettingsPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
            File.WriteAllText(temp, "panes=" + string.Join(",", weights.Select(w => w.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture))) + "\n");
            File.Move(temp, SettingsPath, true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    }
}
