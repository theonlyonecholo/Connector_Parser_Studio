namespace ParserCore.Tests;

public static partial class CoreSuite
{
    private static void RegisterFileFingerprint()
    {
        Test("File fingerprint: content changes are noticed, timestamps and deleted files are not", () =>
        {
            string file = Path.Combine(Path.GetTempPath(), "pd-fingerprint-" + Guid.NewGuid().ToString("N") + ".properties");
            try
            {
                File.WriteAllText(file, "regex=(.*)\n");
                var known = FileFingerprint.Read(file);
                Check(known is { Length: 11 } && known.Sha256.Length == 64);
                Check(!FileFingerprint.ChangedSince(file, known), "unchanged");
                File.SetLastWriteTimeUtc(file, DateTime.UtcNow.AddHours(1));
                Check(!FileFingerprint.ChangedSince(file, known), "a new timestamp with the same content is not a change");
                File.WriteAllText(file, "regex=(.+)\n");
                Check(FileFingerprint.ChangedSince(file, known), "same length, different content");
                Check(!FileFingerprint.ChangedSince(file, null), "nothing to compare without a known fingerprint");
                File.Delete(file);
                Check(FileFingerprint.Read(file) is null && !FileFingerprint.ChangedSince(file, known), "a deleted file is simply recreated by Save");
            }
            finally
            {
                File.Delete(file);
            }
        });
    }
}
