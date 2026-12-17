using System.Globalization;

namespace ParserCore;

/// <summary>
/// Destination length check for extracted token values. A parser can extract a String value of any length, but
/// SmartConnector destinations such as ArcSight ESM and ArcSight Logger accept at most
/// <see cref="StringLimit"/> characters for a String value, so longer values are flagged.
/// Lengths are UTF-16 code units, the same count as Java's String.length(). Numbers use invariant formatting (<see cref="Count"/>), so messages do not depend on regional settings.
/// </summary>
public static class TokenLengthLimit
{
    /// <summary>Maximum characters of a String value accepted by the ArcSight ESM and ArcSight Logger destinations.</summary>
    public const int StringLimit = 4000;

    /// <summary>True for String tokens; a token without a type is read as String.</summary>
    public static bool AppliesTo(string? type) =>
        string.IsNullOrWhiteSpace(type) || type.Trim().Equals("String", StringComparison.OrdinalIgnoreCase);

    /// <summary>True when a String token value is longer than <see cref="StringLimit"/> characters.</summary>
    public static bool Exceeds(string? type, string? value) => value is not null && value.Length > StringLimit && AppliesTo(type);

    /// <summary>Number with invariant thousands separators, such as 4,001.</summary>
    public static string Count(int value) => value.ToString("N0", CultureInfo.InvariantCulture);

    /// <summary>Plain length label such as "5 chars", for values that are not destination fields.</summary>
    public static string Length(string? value) => value is null ? "" : $"{Count(value.Length)} chars";

    /// <summary>Short length label for token lists, flagged when the value exceeds the limit.</summary>
    public static string Label(string? type, string? value) => value is null ? "" :
        Exceeds(type, value) ? $"⚠ {Count(value.Length)} chars > {Count(StringLimit)} limit" : Length(value);

    /// <summary>Diagnostic text for a token whose value exceeds the limit.</summary>
    public static string Describe(string name, int length) =>
        $"{name}: {Count(length)} characters exceeds the {Count(StringLimit)}-character String limit of ArcSight ESM and ArcSight Logger destinations.";
}
