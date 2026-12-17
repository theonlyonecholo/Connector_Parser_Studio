namespace ParserCore;

public enum RecentKind
{
    Parser, Message
}

/// <summary>
/// Most-recently-used parser and message files, newest first, stored per user as "parser=path" / "message=path" lines.
/// Shared by the cross-platform and WinForms editions. Storage problems never interrupt work: a missing or unreadable list is empty and a failed save is ignored.
/// </summary>
public static class RecentFiles
{
    public const int MaxPerKind = 10;
    public static string SettingsPath { get; set; } = UserData.PathFor("recent-files.properties");
    private static readonly StringComparer PathComparer = OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;

    public static IReadOnlyList<string> Get(RecentKind kind) => Load().Where(e => e.Kind == kind).Select(e => e.Path).ToArray();

    /// <summary>Moves <paramref name="file"/> to the top of its list.</summary>
    public static void Add(RecentKind kind, string file)
    {
        if (string.IsNullOrWhiteSpace(file) || !Path.IsPathFullyQualified(file))
            return;
        var entries = Load().Where(e => !(e.Kind == kind && PathComparer.Equals(e.Path, file))).ToList();
        entries.Insert(0, (kind, file));
        Save(entries);
    }

    public static void Remove(RecentKind kind, string file) =>
        Save(Load().Where(e => !(e.Kind == kind && PathComparer.Equals(e.Path, file))).ToList());

    public static void Clear() => Save([]);

    private static List<(RecentKind Kind, string Path)> Load()
    {
        var entries = new List<(RecentKind, string)>();
        try
        {
            if (!File.Exists(SettingsPath) || new FileInfo(SettingsPath).Length > 64 * 1024)
                return entries;
            foreach (string raw in File.ReadAllLines(SettingsPath))
            {
                int equals = raw.IndexOf('=');
                if (equals <= 0 || !Enum.TryParse(raw[..equals].Trim(), true, out RecentKind kind) || !Enum.IsDefined(kind))
                    continue;
                string file = raw[(equals + 1)..].Trim();
                if (file.Length > 0 && entries.Count(e => e.Item1 == kind) < MaxPerKind)
                    entries.Add((kind, file));
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        return entries;
    }

    private static void Save(List<(RecentKind Kind, string Path)> entries)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
            var lines = Enum.GetValues<RecentKind>().SelectMany(kind => entries.Where(e => e.Kind == kind).Take(MaxPerKind))
                .Select(e => $"{e.Kind.ToString().ToLowerInvariant()}={e.Path}");
            string temp = SettingsPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
            File.WriteAllText(temp, string.Join("\n", lines) + "\n");
            File.Move(temp, SettingsPath, true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    }
}

/// <summary>The per-user settings folder shared by both editions: the local application-data directory / ConnectorParserStudio
/// (%LOCALAPPDATA% on Windows, ~/.local/share on Linux), falling back to the profile or temporary folder.</summary>
public static class UserData
{
    public static string PathFor(string fileName)
    {
        string baseDir = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if (string.IsNullOrWhiteSpace(baseDir))
            baseDir = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        if (string.IsNullOrWhiteSpace(baseDir))
            baseDir = Path.GetTempPath();
        return Path.Combine(baseDir, "ConnectorParserStudio", fileName);
    }
}
