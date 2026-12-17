// Packs each app/<rid> folder of a release (GitHub-Ready/Connector-Parser-Studio-<version>) into
// Connector-Parser-Studio-<version>-<rid>.zip (Windows) or .tar.gz (Linux and macOS) next to it, and writes
// SHA256SUMS-<version>.txt. Every archive has one top folder. Tar entries belong to root:root; folders, the
// application binary and the launcher get mode 755, other files 644, so the Linux package runs after extraction.
// Usage: dotnet run scripts/make-archives.cs -- <release folder>
#:property PublishAot=false

using System.Formats.Tar;
using System.IO.Compression;
using System.Security.Cryptography;

if (args.Length != 1 || !Directory.Exists(Path.Combine(args[0], "app")))
{
    Console.Error.WriteLine("Usage: dotnet run scripts/make-archives.cs -- <release folder containing app/<rid>>");
    return 2;
}
string release = Path.GetFullPath(args[0]).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
string name = Path.GetFileName(release);                       // Connector-Parser-Studio-<version>
string version = name[(name.LastIndexOf('-') + 1)..];
string output = Path.GetDirectoryName(release)!;
string[] executables = ["ConnectorParserStudio.CrossPlatform", "connector-parser-studio.sh", "createdump"];
const UnixFileMode Executable = UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute |
    UnixFileMode.GroupRead | UnixFileMode.GroupExecute | UnixFileMode.OtherRead | UnixFileMode.OtherExecute;
const UnixFileMode Regular = UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.GroupRead | UnixFileMode.OtherRead;

var sums = new List<string>();
foreach (string appDirectory in Directory.GetDirectories(Path.Combine(release, "app")).Order(StringComparer.Ordinal))
{
    string rid = Path.GetFileName(appDirectory);
    string top = $"{name}-{rid}";
    string prefix = $"{top}/app/{rid}/";
    string Relative(string path) => Path.GetRelativePath(appDirectory, path).Replace('\\', '/');
    var files = Directory.GetFiles(appDirectory, "*", SearchOption.AllDirectories).Order(StringComparer.Ordinal).ToArray();
    string archive;
    if (rid.StartsWith("win", StringComparison.Ordinal))
    {
        archive = Path.Combine(output, top + ".zip");
        File.Delete(archive);
        using var zip = ZipFile.Open(archive, ZipArchiveMode.Create);
        foreach (string file in files)
            zip.CreateEntryFromFile(file, prefix + Relative(file), CompressionLevel.SmallestSize);
    }
    else
    {
        archive = Path.Combine(output, top + ".tar.gz");
        using var stream = File.Create(archive);
        using var gzip = new GZipStream(stream, CompressionLevel.SmallestSize);
        using var tar = new TarWriter(gzip, TarEntryFormat.Pax);
        void Add(PaxTarEntry entry, UnixFileMode mode, DateTimeOffset time)
        {
            entry.Mode = mode;
            entry.Uid = entry.Gid = 0;
            entry.UserName = entry.GroupName = "root";
            entry.ModificationTime = time;
            tar.WriteEntry(entry);
        }
        var now = DateTimeOffset.UtcNow;
        foreach (string folder in new[] { top, $"{top}/app", $"{top}/app/{rid}" })
            Add(new PaxTarEntry(TarEntryType.Directory, folder + "/"), Executable, now);
        foreach (string folder in Directory.GetDirectories(appDirectory, "*", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
            Add(new PaxTarEntry(TarEntryType.Directory, prefix + Relative(folder) + "/"), Executable, Directory.GetLastWriteTimeUtc(folder));
        foreach (string file in files)
        {
            using var data = File.OpenRead(file);
            var entry = new PaxTarEntry(TarEntryType.RegularFile, prefix + Relative(file)) { DataStream = data };
            Add(entry, executables.Contains(Path.GetFileName(file)) ? Executable : Regular, File.GetLastWriteTimeUtc(file));
        }
    }
    using (var read = File.OpenRead(archive))
        sums.Add($"{Convert.ToHexStringLower(SHA256.HashData(read))}  {Path.GetFileName(archive)}\n");
    Console.WriteLine($"Created {archive}");
}
string sumsFile = Path.Combine(output, $"SHA256SUMS-{version}.txt");
File.WriteAllText(sumsFile, string.Concat(sums));
Console.Write(string.Concat(sums));
return 0;
