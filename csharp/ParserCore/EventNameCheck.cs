using System.Text.RegularExpressions;

namespace ParserCore;

/// <summary>
/// Heuristic for the CEF guideline that the event name describes the kind of event and does not repeat values that
/// have their own fields: "Login failed", not "Login failed for alice from 192.0.2.7". A name that contains the
/// value of an address, host, user, file or URL field is reported. Short values (under 3 characters) and numbers
/// such as ports are ignored, because they appear in names by coincidence.
/// </summary>
public static class EventNameCheck
{
    /// <summary>The fields whose values should not appear in event.name.</summary>
    public static readonly IReadOnlyList<string> VariableFields =
    [
        "event.sourceAddress", "event.destinationAddress", "event.deviceAddress",
        "event.sourceHostName", "event.destinationHostName", "event.deviceHostName",
        "event.sourceUserName", "event.destinationUserName", "event.sourceUserId", "event.destinationUserId",
        "event.sourceMacAddress", "event.destinationMacAddress",
        "event.fileName", "event.filePath", "event.oldFileName", "event.oldFilePath", "event.requestUrl",
        "event.sourceProcessName", "event.destinationProcessName",
    ];

    /// <summary>The fields from <see cref="VariableFields"/> whose value appears as a whole word in event.name.</summary>
    public static IReadOnlyList<string> RepeatedFields(IReadOnlyDictionary<string, string?> fields)
    {
        ArgumentNullException.ThrowIfNull(fields);
        if (fields.GetValueOrDefault("event.name") is not { Length: > 0 } name)
            return [];
        var repeated = new List<string>();
        foreach (string field in VariableFields)
        {
            if (fields.GetValueOrDefault(field) is not { } value)
                continue;
            value = value.Trim();
            if (value.Length < 3 || value.All(char.IsAsciiDigit) || value.Length > name.Length)
                continue;
            // Whole word: not part of a longer word or number ("ad" in "admin", "10.0.0.1" in "10.0.0.15").
            if (Regex.IsMatch(name, $@"(?<![\w.]){Regex.Escape(value)}(?![\w]|\.\w)",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100)))
                repeated.Add(field);
        }
        return repeated;
    }

    /// <summary>One hint line for a single event, or null when event.name repeats nothing.</summary>
    public static string? Hint(IReadOnlyDictionary<string, string?> fields)
    {
        var repeated = RepeatedFields(fields);
        return repeated.Count == 0 ? null
            : $"Hint: event.name repeats {string.Join(", ", repeated)}. The CEF standard asks for a name that describes the kind of event; keep variable values such as addresses and user names in their own fields.";
    }
}
