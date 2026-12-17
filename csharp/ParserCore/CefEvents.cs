using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace ParserCore;

/// <summary>
/// Reads CEF events (CEF:Version|Device Vendor|Device Product|Device Version|Device Event Class ID|Name|Severity|Extension),
/// as the connector's native CEF parsing does, into event fields: the header fields, extension keys by their short or
/// full names, timestamps in CEF date formats converted to milliseconds, and unknown keys as additional data. Any text
/// before "CEF:" (a syslog prefix) is ignored. Escaping is checked: \| and \\ in the header; \=, \\, \n and \r in
/// extension values. This is an offline preview for checking CEF that a device sends, not the connector.
/// </summary>
public static class CefEvents
{
    /// <summary>The family name used in previews.</summary>
    public const string Family = "CEF";

    private static readonly string[] HeaderFields =
        ["event.deviceVendor", "event.deviceProduct", "event.deviceVersion", "event.deviceEventClassId", "event.name", "event.deviceSeverity"];

    private static readonly string[] SeverityNames = ["Unknown", "Low", "Medium", "High", "Very-High"];

    /// <summary>CEF dates (CEF implementation standard, Appendix A); milliseconds since the epoch are accepted as well.</summary>
    private static readonly string[] DateFormats =
    [
        "MMM dd yyyy HH:mm:ss.SSS zzz", "MMM dd yyyy HH:mm:ss.SSS", "MMM dd yyyy HH:mm:ss zzz", "MMM dd yyyy HH:mm:ss",
        "MMM dd HH:mm:ss.SSS zzz", "MMM dd HH:mm:ss.SSS", "MMM dd HH:mm:ss zzz",
    ];

    /// <summary>Extension key (short name) to event field. Full field names are accepted as keys too.</summary>
    public static readonly IReadOnlyDictionary<string, string> Keys = BuildKeys();

    private static readonly HashSet<string> TimestampFields = new(StringComparer.Ordinal)
    {
        "deviceReceiptTime", "startTime", "endTime", "agentReceiptTime", "deviceCustomDate1", "deviceCustomDate2",
        "fileCreateTime", "fileModificationTime", "oldFileCreateTime", "oldFileModificationTime", "flexDate1",
    };

    private static Dictionary<string, string> BuildKeys()
    {
        var keys = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["act"] = "deviceAction",
            ["app"] = "applicationProtocol",
            ["cat"] = "deviceEventCategory",
            ["cnt"] = "baseEventCount",
            ["dhost"] = "destinationHostName",
            ["dmac"] = "destinationMacAddress",
            ["dntdom"] = "destinationNtDomain",
            ["dpid"] = "destinationProcessId",
            ["dpriv"] = "destinationUserPrivileges",
            ["dproc"] = "destinationProcessName",
            ["dpt"] = "destinationPort",
            ["dst"] = "destinationAddress",
            ["dtz"] = "deviceTimeZone",
            ["duid"] = "destinationUserId",
            ["duser"] = "destinationUserName",
            ["dvc"] = "deviceAddress",
            ["dvchost"] = "deviceHostName",
            ["dvcmac"] = "deviceMacAddress",
            ["dvcpid"] = "deviceProcessId",
            ["end"] = "endTime",
            ["fname"] = "fileName",
            ["fsize"] = "fileSize",
            ["in"] = "bytesIn",
            ["msg"] = "message",
            ["out"] = "bytesOut",
            ["outcome"] = "eventOutcome",
            ["proto"] = "transportProtocol",
            ["request"] = "requestUrl",
            ["rt"] = "deviceReceiptTime",
            ["shost"] = "sourceHostName",
            ["smac"] = "sourceMacAddress",
            ["sntdom"] = "sourceNtDomain",
            ["spid"] = "sourceProcessId",
            ["spriv"] = "sourceUserPrivileges",
            ["sproc"] = "sourceProcessName",
            ["spt"] = "sourcePort",
            ["src"] = "sourceAddress",
            ["start"] = "startTime",
            ["suid"] = "sourceUserId",
            ["suser"] = "sourceUserName",
            ["agt"] = "agentAddress",
            ["ahost"] = "agentHostName",
            ["aid"] = "agentId",
            ["amac"] = "agentMacAddress",
            ["art"] = "agentReceiptTime",
            ["at"] = "agentType",
            ["atz"] = "agentTimeZone",
            ["av"] = "agentVersion",
            ["dlat"] = "destinationGeoLatitude",
            ["dlong"] = "destinationGeoLongitude",
            ["slat"] = "sourceGeoLatitude",
            ["slong"] = "sourceGeoLongitude",
        };
        for (int i = 1; i <= 6; i++)
        {
            keys[$"cs{i}"] = $"deviceCustomString{i}";
            keys[$"cs{i}Label"] = $"deviceCustomString{i}Label";
        }
        for (int i = 1; i <= 3; i++)
        {
            keys[$"cn{i}"] = $"deviceCustomNumber{i}";
            keys[$"cn{i}Label"] = $"deviceCustomNumber{i}Label";
        }
        for (int i = 1; i <= 4; i++)
        {
            keys[$"cfp{i}"] = $"deviceCustomFloatingPoint{i}";
            keys[$"cfp{i}Label"] = $"deviceCustomFloatingPoint{i}Label";
            keys[$"c6a{i}"] = $"deviceCustomIPv6Address{i}";
            keys[$"c6a{i}Label"] = $"deviceCustomIPv6Address{i}Label";
        }
        string[] fullNames =
        [
            "deviceCustomDate1", "deviceCustomDate1Label", "deviceCustomDate2", "deviceCustomDate2Label", "deviceDirection",
            "deviceDnsDomain", "deviceExternalId", "deviceFacility", "deviceInboundInterface", "deviceNtDomain", "deviceOutboundInterface",
            "devicePayloadId", "deviceProcessName", "deviceTranslatedAddress", "destinationDnsDomain", "destinationServiceName",
            "destinationTranslatedAddress", "destinationTranslatedPort", "externalId", "fileCreateTime", "fileHash", "fileId",
            "fileModificationTime", "filePath", "filePermission", "fileType", "flexDate1", "flexDate1Label", "flexString1",
            "flexString1Label", "flexString2", "flexString2Label", "oldFileCreateTime", "oldFileHash", "oldFileId",
            "oldFileModificationTime", "oldFileName", "oldFilePath", "oldFilePermission", "oldFileSize", "oldFileType", "reason",
            "requestClientApplication", "requestContext", "requestCookies", "requestMethod", "sourceDnsDomain", "sourceServiceName",
            "sourceTranslatedAddress", "sourceTranslatedPort", "type", "eventId", "rawEvent", "agentDnsDomain", "agentNtDomain",
            "agentTranslatedAddress", "customerExternalID", "customerURI",
        ];
        foreach (string name in fullNames)
            keys[name] = name;
        return keys;
    }

    /// <summary>One preview per non-empty line of <paramref name="text"/> (at most 50,000).</summary>
    public static IReadOnlyList<EventPreview> Evaluate(string text, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(text);
        var results = new List<EventPreview>();
        foreach (string line in text.Replace("\r\n", "\n").Split('\n'))
        {
            cancellation.ThrowIfCancellationRequested();
            if (line.Trim().Length == 0)
                continue;
            if (results.Count >= 50_000)
                break;
            results.Add(Parse(line));
        }
        return results.Count > 0 ? results : [Parse("")];
    }

    /// <summary>Reads one CEF event. Problems are diagnostics; a preview with errors is not Complete.</summary>
    public static EventPreview Parse(string line)
    {
        ArgumentNullException.ThrowIfNull(line);
        var fields = new Dictionary<string, string?>(StringComparer.Ordinal);
        var trace = new List<EventWrite>();
        var diagnostics = new List<string>();
        bool complete = true;
        void Error(string message)
        {
            complete = false;
            diagnostics.Add(message);
        }
        EventPreview Result(string state) => new(Family, state, "CEF", complete, fields, trace, diagnostics, []);

        int start = line.IndexOf("CEF:", StringComparison.Ordinal);
        if (start < 0)
        {
            Error("No CEF header: a CEF event starts with CEF:Version| (text before it, such as a syslog header, is ignored).");
            return Result("Not CEF");
        }
        if (start > 0)
            diagnostics.Add($"Ignored the text before CEF: ({line[..start].Trim()}).");

        // Header: seven unescaped pipes; \| and \\ are the only escapes.
        var header = new List<string>(8);
        var current = new StringBuilder();
        int i = start + 4;
        for (; i < line.Length && header.Count < 7; i++)
        {
            char c = line[i];
            if (c == '\\' && i + 1 < line.Length && line[i + 1] is '|' or '\\')
            {
                current.Append(line[++i]);
                continue;
            }
            if (c == '\\')
                diagnostics.Add($"Header field {header.Count + 1}: a backslash is escaped as \\\\ in the CEF header.");
            if (c == '|')
            {
                header.Add(current.ToString());
                current.Clear();
                continue;
            }
            current.Append(c);
        }
        if (header.Count < 7)
        {
            Error($"The CEF header has {header.Count + 1} of the 8 parts (Version|Device Vendor|Device Product|Device Version|Device Event Class ID|Name|Severity|Extension); a literal | in a header field is escaped as \\|.");
            return Result("Malformed header");
        }
        if (header[0] is not ("0" or "1"))
            diagnostics.Add($"CEF version '{header[0]}': the standard defines versions 0 and 1.");
        for (int h = 1; h < 7; h++)
        {
            string value = header[h];
            if (value.Length == 0)
                continue;
            fields[HeaderFields[h - 1]] = value;
            trace.Add(new("CEF header", HeaderFields[h - 1], value, value, "Header field " + (h + 1).ToString(CultureInfo.InvariantCulture)));
        }
        string severity = header[6].Trim();
        if (severity.Length > 0 && !(int.TryParse(severity, NumberStyles.None, CultureInfo.InvariantCulture, out int level) && level <= 10) &&
            !SeverityNames.Contains(severity, StringComparer.OrdinalIgnoreCase))
            diagnostics.Add($"Severity '{severity}': CEF expects 0–10 or Unknown, Low, Medium, High, Very-High.");
        foreach (var (key, value) in Extension(line[i..], diagnostics))
            SetExtension(key, value, fields, trace, diagnostics, Error);
        return Result(complete ? "Parsed" : "Parsed with errors");
    }

    /// <summary>Splits an extension into key=value pairs: a key starts after a space and ends at an unescaped '='.</summary>
    private static IEnumerable<(string Key, string Value)> Extension(string extension, List<string> diagnostics)
    {
        var starts = new List<(int KeyStart, int ValueStart, string Key)>();
        foreach (Match m in Regex.Matches(extension, @"(?:^|(?<=\s))([A-Za-z0-9_.\[\]-]+)=", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1)))
        {
            if (m.Index > 0 && CountBackslashes(extension, m.Index + m.Length - 1) % 2 == 1)
                continue;
            starts.Add((m.Index, m.Index + m.Length, m.Groups[1].Value));
        }
        if (starts.Count == 0)
        {
            if (extension.Trim().Length > 0)
                diagnostics.Add("The extension has no key=value pairs.");
            yield break;
        }
        if (extension[..starts[0].KeyStart].Trim().Length > 0)
            diagnostics.Add($"Text before the first extension key is ignored: {extension[..starts[0].KeyStart].Trim()}");
        for (int k = 0; k < starts.Count; k++)
        {
            int end = k + 1 < starts.Count ? starts[k + 1].KeyStart : extension.Length;
            string raw = extension[starts[k].ValueStart..end];
            if (k + 1 < starts.Count)
                raw = raw.TrimEnd(' ');
            yield return (starts[k].Key, Unescape(starts[k].Key, raw, diagnostics));
        }
    }

    private static int CountBackslashes(string text, int before)
    {
        int count = 0;
        for (int j = before - 1; j >= 0 && text[j] == '\\'; j--)
            count++;
        return count;
    }

    private static string Unescape(string key, string raw, List<string> diagnostics)
    {
        var sb = new StringBuilder(raw.Length);
        bool unescapedEquals = false;
        for (int j = 0; j < raw.Length; j++)
        {
            char c = raw[j];
            if (c == '\\' && j + 1 < raw.Length)
            {
                char e = raw[++j];
                sb.Append(e switch
                {
                    'n' => '\n',
                    'r' => '\r',
                    _ => e
                });
                if (e is not ('=' or '\\' or 'n' or 'r'))
                    diagnostics.Add($"{key}: \\{e} is not a CEF escape (only \\=, \\\\, \\n and \\r are).");
                continue;
            }
            if (c == '=')
                unescapedEquals = true;
            sb.Append(c);
        }
        if (unescapedEquals)
            diagnostics.Add($"{key}: an equals sign in a value is escaped as \\= in CEF.");
        return sb.ToString();
    }

    private static void SetExtension(string key, string value, Dictionary<string, string?> fields, List<EventWrite> trace,
        List<string> diagnostics, Action<string> error)
    {
        if (!Keys.TryGetValue(key, out string? name))
        {
            string additional = "additionaldata." + StructuredParserHelpers.SanitizeAdditionalKey(key);
            fields[additional] = value;
            trace.Add(new("CEF additional data", additional, value, value, $"Unknown key '{key}'"));
            diagnostics.Add($"Unknown extension key '{key}' kept as additional data (use a CEF key or a custom field such as cs1 with cs1Label).");
            return;
        }
        string field = "event." + name;
        string? stored = value;
        string status = key == name ? "Extension key" : $"Extension key {key}";
        if (TimestampFields.Contains(name) && value.Length > 0)
        {
            stored = CefTimestamp(value);
            if (stored is null)
            {
                error($"{key}={value}: not a CEF date (milliseconds since the epoch or a format such as MMM dd yyyy HH:mm:ss).");
                stored = value;
            }
            else if (stored != value)
            {
                status += " · converted to milliseconds";
            }
        }
        if (fields.ContainsKey(field))
            diagnostics.Add($"{key}: {field} is set twice; the later value wins.");
        fields[field] = stored;
        trace.Add(new("CEF extension", field, value, stored, status));
    }

    private static string? CefTimestamp(string value)
    {
        string trimmed = value.Trim();
        if (trimmed.Length > 0 && trimmed.All(char.IsAsciiDigit))
            return trimmed;
        foreach (string format in DateFormats)
        {
            try
            {
                if (EventExpressions.Convert(trimmed, "TimeStamp", format) is { } converted)
                    return converted;
            }
            catch (FormatException) { }
        }
        return null;
    }
}
