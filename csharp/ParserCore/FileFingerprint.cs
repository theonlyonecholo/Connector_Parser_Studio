using System.Security.Cryptography;

namespace ParserCore;

/// <summary>
/// The content of a file as last opened or saved (length and SHA-256), so that Save can notice when another
/// instance or another editor changed the file in the meantime. The timestamp is not used: copying or
/// touching a file changes it without changing the content.
/// </summary>
public sealed record FileFingerprint(long Length, string Sha256)
{
    /// <summary>Reads the fingerprint of <paramref name="path"/>, or null when the file does not exist or cannot be read.</summary>
    public static FileFingerprint? Read(string path)
    {
        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            byte[] hash = SHA256.HashData(stream);
            return new(stream.Length, Convert.ToHexString(hash));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            return null;
        }
    }

    /// <summary>
    /// True when <paramref name="path"/> now holds something other than <paramref name="known"/>. A file that has
    /// been deleted counts as unchanged: saving simply recreates it. Without a known fingerprint nothing is compared.
    /// </summary>
    public static bool ChangedSince(string path, FileFingerprint? known) =>
        known is not null && Read(path) is { } current && current != known;
}
