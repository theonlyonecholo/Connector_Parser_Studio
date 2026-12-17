using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;

namespace ParserCore;

/// <summary>
/// Connector operations implemented from the operation table of the connector parser developer guide (the same
/// table appears in the 26.4 "Create custom SmartConnectors" guide). Values follow the preview's conventions:
/// TimeStamps are epoch milliseconds, Booleans are "true"/"false", enumerations are their integer constants and
/// addresses are text. Binary database columns (byte arrays) are given in sample rows as hexadecimal text.
/// __getDeviceDirection, __getNormalizedOS and __getTimeZone depend on lists inside the connector; they are
/// approximated from what the guide documents and leave a note (<see cref="CollectNotes"/>) whenever the preview
/// had to guess. Operations the guide leaves ambiguous are not here.
/// </summary>
public static partial class EventExpressions
{
    private const string UnknownConstant = "-2147483648";

    private static readonly HashSet<string> GuideOperations = new(StringComparer.Ordinal)
    {
        // Strings and conditions
        "__concatenateDeleting", "__contains", "__containsFromList", "__length", "__replaceFirst",
        "__split", "__splitAsAddress", "__splitAsInteger", "__splitAsLong",
        "__regexTokenAsLong", "__regexTokenFindAndJoin",
        "__ifTrueThenElse", "__ifAorBThenElse", "__ifGreaterOrEqual", "__ifPositive", "__ifThenElseAddress",
        "__oneOfHostName", "__oneOfMac", "__oneOfNetBIOSName", "__oneOfDateTime", "__firstOfPositiveInteger",
        "__extractProtocol", "__convertMSDNSURL", "__getProtocolNameFromString", "__BASE64Decode", "__hexStringToString",
        "__foundScanHostName", "__getTrendMicroHostName", "__getTrendMicroUser", "__getTrendMircoUser",
        "__getXForceStringFor", "__getCVEStringFor", "__getVulnerabilityCategory",
        "__getOriginator", "__getOriginatorFromSourcePort", "__getTypeEnumeration",
        // Approximated: the connector uses its own lists
        "__getDeviceDirection", "__getNormalizedOS", "__getTimeZone",
        // Numbers
        "__hexStringToLong", "__longToString", "__longToInteger", "__integerToLong", "__safeToRoundedLong", "__parseSignedLong",
        "__divide", "__sum", "__subtract", "__product", "__toHex", "__hourMinuteSecondsToSeconds", "__getNotZeroPort",
        // Addresses
        "__longToDot4QuadAddress", "__doubleToAddress", "__noDot4QuadStringsToAddress", "__noDotStringFormatToAddress",
        "__hexStringToIPV6Address", "__byteArrayToIPv6", "__byteArrayToIPAddress", "__byteArrayToIPv6String",
        "__getIpV6AddressFromHighLow", "__getIPv4AddressEmbeddedInIPv6Address", "__reverseDottedDecimalAddressByteOrder",
        "__getLongMACAddressByString",
        // Time
        "__createTimeStamp", "__createTimeStampForOpsecStartTime", "__createTimeStampByStartTimeElapsed",
        "__createTimeStampByHexEncodedTime", "__createLocalTimeStampFromNTP", "__createLocalTimeStampFromNanoSeconds",
        "__createLocalTimeStampFromGMTSecondsMillis", "__createLocalTimeStampFromSecondsMicrosZone",
        "__toLongTimeStamp", "__setYearToCurrentYear", "__parseMutableTimeStamp", "__parseMutableTimeStampSilently",
    };

    // Direction words the guide names; the connector's lists are longer.
    private static readonly string[] InboundWords = ["in", "incoming"];
    private static readonly string[] OutboundWords = ["outbound", "=>"];
    private static readonly Regex Rfc822Offset = new(@"\A([+-])(\d{2}):?(\d{2})\z", RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100));

    [ThreadStatic]
    private static List<string>? notes;

    /// <summary>
    /// Collects the notes that approximated operations leave while expressions are evaluated on this thread,
    /// until the returned scope is disposed.
    /// </summary>
    public static IDisposable CollectNotes(List<string> target)
    {
        var previous = notes;
        notes = target;
        return new NoteScope(previous);
    }

    private sealed class NoteScope(List<string>? previous) : IDisposable
    {
        public void Dispose() => notes = previous;
    }

    private static void Note(string text)
    {
        if (notes is not null && notes.Count < 100 && !notes.Contains(text))
            notes.Add(text);
    }

    /// <summary>The operations this class implements, for documentation and tests.</summary>
    public static IReadOnlyCollection<string> GuideOperationNames => GuideOperations;

    private static readonly string[] MutableTimeStampFormats =
    [
        "MMM dd HH:mm:ss", "MMM dd HH:mm:ss.SSS zzz", "MMM dd HH:mm:ss.SSS", "MMM dd HH:mm:ss zzz",
        "MMM dd yyyy HH:mm:ss", "MMM dd yyyy HH:mm:ss.SSS zzz", "MMM dd yyyy HH:mm:ss.SSS", "MMM dd yyyy HH:mm:ss zzz",
    ];

    private static readonly string[] VulnerabilityCategories =
        ["/scanner/device/vulnerability", "/scanner/device/openport", "/scanner/device/user", "/scanner/device/banner", "/scanner/device/uri"];

    private static readonly Regex DottedQuad = new(@"\A\s*\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3}\s*\z", RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100));
    private static readonly Regex MacText = new(@"\A[0-9A-Fa-f]{1,2}([:-])(?:[0-9A-Fa-f]{1,2}\1){4}[0-9A-Fa-f]{1,2}\z", RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100));
    private static readonly Regex DnsLabelLength = new(@"\(\d+\)", RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100));

    private static string? EvaluateGuideOperation(string operation, string?[] v, IReadOnlyList<string> rawArgs, TimeZoneInfo? timeZone)
    {
        void Arity(int min, int max = -1)
        {
            if (v.Length < min || v.Length > (max < 0 ? min : max))
                throw new FormatException(max < 0 || max == min
                    ? $"{operation} expects {min} argument{(min == 1 ? "" : "s")}."
                    : $"{operation} expects {min} to {max} arguments.");
        }
        string? first = v.FirstOrDefault();
        var zone = timeZone ?? TimeZoneInfo.Utc;
        switch (operation)
        {
            // ---- Strings and conditions ----
            case "__concatenateDeleting":
                {
                    // The last argument lists characters to delete from the non-literal arguments.
                    if (v.Length < 2)
                        throw new FormatException("__concatenateDeleting expects values followed by the characters to delete.");
                    string delete = v[^1] ?? "";
                    var result = new StringBuilder();
                    for (int i = 0; i < v.Length - 1; i++)
                    {
                        string part = v[i] ?? "";
                        result.Append(IsLiteral(rawArgs[i]) ? part : new string(part.Where(c => !delete.Contains(c)).ToArray()));
                        if (result.Length > 250000)
                            throw new FormatException("Output length limit exceeded.");
                    }
                    return result.ToString();
                }
            case "__contains":
                Arity(2);
                return Bool(first is not null && v[1] is not null && first.Contains(v[1]!, StringComparison.Ordinal));
            case "__containsFromList":
                Arity(2, 1000);
                return Bool(first is not null && v.Skip(1).Any(s => s is not null && first.Contains(s, StringComparison.Ordinal)));
            case "__length":
                Arity(1);
                return first?.Length.ToString(CultureInfo.InvariantCulture);
            case "__replaceFirst":
                {
                    Arity(3);
                    if (first is null)
                        return null;
                    string pattern = v[1] ?? "";
                    if (pattern.Length > 16000)
                        throw new FormatException("Regex pattern exceeds length limit.");
                    var rx = new Regex(JavaRegexCompat.RewritePossessiveQuantifiers(pattern), RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(250));
                    return rx.Replace(first, v[2] ?? "", 1);
                }
            case "__split":
                Arity(3);
                return Split(first, v[1], v[2]);
            case "__splitAsAddress":
                Arity(3);
                return TryParseValidIp(Split(first, v[1], v[2]), out string? splitIp) ? splitIp : null;
            case "__splitAsInteger":
                Arity(3);
                return SafeNumber(Split(first, v[1], v[2])?.Trim(), true);
            case "__splitAsLong":
                Arity(3);
                return SafeNumber(Split(first, v[1], v[2])?.Trim(), false);
            case "__regexTokenAsLong":
                Arity(2);
                return SafeNumber(ApplyRegexToken(first, v[1] ?? "", null)?.Trim(), false);
            case "__regexTokenFindAndJoin":
                Arity(2, 5);
                return FindAndJoin(first, v[1] ?? "", v.Length > 2 ? v[2] : null, v.Length > 3 ? v[3] : null, v.Length > 4 ? v[4] : null);
            case "__ifTrueThenElse":
                Arity(3);
                return string.Equals(first?.Trim(), "true", StringComparison.OrdinalIgnoreCase) ? v[1] : v[2];
            case "__ifAorBThenElse":
                Arity(5);
                return string.Equals(first, v[1], StringComparison.Ordinal) || string.Equals(first, v[2], StringComparison.Ordinal) ? v[3] : v[4];
            case "__ifGreaterOrEqual":
                // The guide's text says "larger", the name says "or equal"; shipped parsers test a status
                // of 0 with (status,"0","Success","Failure"), so equal values take the third argument.
                Arity(4);
                if (first is null || v[1] is null)
                    return null;
                return LenientLong(first) >= LenientLong(v[1]) ? v[2] : v[3];
            case "__ifPositive":
                Arity(3);
                return LenientLong(first) > 0 ? v[1] : v[2];
            case "__ifThenElseAddress":
                {
                    Arity(4);
                    string? chosen = string.Equals(first, v[1], StringComparison.Ordinal) ? v[2] : v[3];
                    return TryParseValidIp(chosen, out string? chosenIp) ? chosenIp : null;
                }
            case "__oneOfHostName":
                // Parameters that look like an IP address are skipped.
                return v.FirstOrDefault(s => !string.IsNullOrEmpty(s) && !DottedQuad.IsMatch(s) &&
                    !(s.Contains(':') && IPAddress.TryParse(s.Trim(), out var a) && a.AddressFamily == AddressFamily.InterNetworkV6));
            case "__oneOfMac":
                {
                    string? candidate = v.FirstOrDefault(s => !string.IsNullOrEmpty(s));
                    return candidate is not null && MacText.IsMatch(candidate.Trim()) ? candidate.Trim() : null;
                }
            case "__oneOfNetBIOSName":
                {
                    string? candidate = v.FirstOrDefault(s => !string.IsNullOrEmpty(s));
                    if (candidate is null)
                        return null;
                    for (int i = 0; i < 2 && candidate.StartsWith('\\'); i++)
                        candidate = candidate[1..];
                    return candidate;
                }
            case "__oneOfDateTime":
                return v.FirstOrDefault(s => !string.IsNullOrEmpty(s));
            case "__firstOfPositiveInteger":
                return v.Select(s => SafeNumber(s?.Trim(), true)).FirstOrDefault(s => s is not null && long.Parse(s, CultureInfo.InvariantCulture) > 0);
            case "__extractProtocol":
                {
                    Arity(1);
                    if (first is null)
                        return null;
                    string? found = null;
                    int at = int.MaxValue;
                    foreach (string protocol in new[] { "TCP", "ICMP", "UDP", "IGMP", "RTSP" })
                    {
                        int index = first.IndexOf(protocol, StringComparison.OrdinalIgnoreCase);
                        if (index >= 0 && index < at)
                            (found, at) = (protocol, index);
                    }
                    return found ?? first;
                }
            case "__convertMSDNSURL":
                Arity(1);
                return first is null ? null
                    : string.Join('.', DnsLabelLength.Split(first).Where(p => p.Length > 0));
            case "__getProtocolNameFromString":
                Arity(1);
                if (first is null)
                    return null;
                return int.TryParse(first.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out _)
                    ? ProtocolNames.GetValueOrDefault(first.Trim(), first.Trim())
                    : first;
            case "__BASE64Decode":
                Arity(1);
                if (first is null)
                    return null;
                try
                {
                    return Encoding.UTF8.GetString(System.Convert.FromBase64String(first.Trim()));
                }
                catch (FormatException)
                {
                    throw new FormatException("Not a Base-64 string.");
                }
            case "__hexStringToString":
                Arity(1);
                return first is null ? null : Encoding.UTF8.GetString(HexBytes(first));
            case "__foundScanHostName":
                Arity(1);
                return first == "[Unknown]" ? null : first;
            case "__getTrendMicroHostName":
                {
                    Arity(1);
                    if (first is null)
                        return null;
                    int slash = first.IndexOf('\\');
                    if (slash >= 0)
                        return first[..slash];
                    return first.Contains('@') || first.Contains('.') ? null : first;
                }
            case "__getTrendMicroUser":
            case "__getTrendMircoUser": // the spelling shipped parsers use
                {
                    Arity(1, 2);
                    if (first is null)
                        return null;
                    int slash = first.IndexOf('\\');
                    if (slash >= 0 && slash < first.Length - 1)
                        return first[(slash + 1)..];
                    if (first.Contains('@') || first.Contains('.'))
                        return null;
                    return v.Length == 2 ? v[1] : null;
                }
            case "__getXForceStringFor":
                Arity(1);
                return first is null ? null : "X-Force|" + first;
            case "__getCVEStringFor":
                Arity(1);
                return first is null ? null : "CVE|" + first;
            case "__getVulnerabilityCategory":
                Arity(1);
                return int.TryParse(first?.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out int category) && category < VulnerabilityCategories.Length
                    ? VulnerabilityCategories[category]
                    : null;
            case "__getOriginator":
                Arity(1);
                return first switch
                {
                    "Source" => "0",
                    "Destination" => "1",
                    _ => UnknownConstant
                };
            case "__getOriginatorFromSourcePort":
                Arity(2);
                return long.TryParse(first?.Trim(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out long port) &&
                    long.TryParse(v[1]?.Trim(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out long limit) && port < limit ? "1" : "0";
            case "__getDeviceDirection":
                {
                    Arity(1);
                    string word = first?.Trim() ?? "";
                    if (InboundWords.Contains(word, StringComparer.OrdinalIgnoreCase))
                        return "0";
                    if (OutboundWords.Contains(word, StringComparer.OrdinalIgnoreCase))
                        return "1";
                    Note($"__getDeviceDirection(\"{Short(word)}\"): approximated as unknown. The preview knows only the direction words the guide names " +
                        "(in, incoming → 0; outbound, => → 1); the connector's own lists are longer and may recognise this one.");
                    return UnknownConstant;
                }
            case "__getNormalizedOS":
                {
                    Arity(1);
                    if (first is null)
                        return null;
                    string fallback = "/Operating System/" + first.Replace('/', '-');
                    Note($"__getNormalizedOS(\"{Short(first)}\"): approximated as {fallback}. The connector first looks the name up in its OS mappings " +
                        "table (os.mappings.csv) and may return a different category; the preview has only the documented fallback form.");
                    return fallback;
                }
            case "__getTimeZone":
                {
                    Arity(1);
                    string zoneText = first?.Trim() ?? "";
                    if (zoneText.Length == 0)
                        return null;
                    if (Rfc822Offset.Match(zoneText) is { Success: true } offset)
                    {
                        string gmt = $"GMT{offset.Groups[1].Value}{offset.Groups[2].Value}:{offset.Groups[3].Value}";
                        Note($"__getTimeZone(\"{Short(zoneText)}\"): approximated as {gmt}. For an offset the connector returns a zone name from the " +
                            "timezones list in its agent.properties, which depends on the installation.");
                        return gmt;
                    }
                    if (TryResolveTimeZone(zoneText, out _))
                        return zoneText;
                    Note($"__getTimeZone(\"{Short(zoneText)}\"): the preview does not recognise this time zone and returns null; the connector may know it.");
                    return null;
                }
            case "__getTypeEnumeration":
                Arity(1);
                return first?.Trim().ToLowerInvariant() switch
                {
                    "correlation" or "correlated" => "2",
                    "aggregated" => "1",
                    _ => "0"
                };

            // ---- Numbers ----
            case "__hexStringToLong":
                {
                    Arity(1);
                    if (first is null)
                        return null;
                    string hex = first.Trim();
                    if (hex.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                        hex = hex[2..];
                    else if (hex.StartsWith('$'))
                        hex = hex[1..];
                    if (!ulong.TryParse(hex, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out ulong parsed) || parsed > long.MaxValue)
                        throw new FormatException("Not a hexadecimal long: " + first);
                    return parsed.ToString(CultureInfo.InvariantCulture);
                }
            case "__longToString":
                {
                    Arity(1, 3);
                    if (!TryLong(first, out long number))
                        return null;
                    int radix = v.Length > 1 && int.TryParse(v[1]?.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out int r) && r is >= 2 and <= 36 ? r : 10;
                    int minimum = v.Length > 2 && int.TryParse(v[2]?.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out int m) ? Math.Min(m, 64) : 0;
                    return ToRadix(number, radix).PadLeft(minimum, '0');
                }
            case "__longToInteger":
                Arity(1);
                return TryLong(first, out long wide) ? unchecked((int)wide).ToString(CultureInfo.InvariantCulture) : null;
            case "__integerToLong":
                Arity(1);
                return SafeNumber(first?.Trim(), false);
            case "__safeToRoundedLong":
                Arity(1);
                return TryDouble(first, out double rounded) && Math.Abs(rounded) < 9.2e18 ? JavaRound(rounded).ToString(CultureInfo.InvariantCulture) : null;
            case "__parseSignedLong":
                Arity(1);
                return SafeNumber(first?.Trim(), false);
            case "__divide":
                {
                    Arity(2);
                    if (!TryDouble(first, out double numerator) || !TryDouble(v[1], out double denominator))
                        return null;
                    if (denominator == 0)
                        throw new FormatException("Division by zero.");
                    return IntegerResult(numerator / denominator);
                }
            case "__sum":
            case "__product":
                {
                    if (v.Length == 0)
                        throw new FormatException($"{operation} expects at least one argument.");
                    double total = operation == "__sum" ? 0 : 1;
                    foreach (string? item in v)
                    {
                        if (!TryDouble(item, out double term))
                            return null;
                        total = operation == "__sum" ? total + term : total * term;
                    }
                    return IntegerResult(total);
                }
            case "__subtract":
                Arity(2);
                return TryDouble(first, out double minuend) && TryDouble(v[1], out double subtrahend) ? IntegerResult(minuend - subtrahend) : null;
            case "__toHex":
                {
                    Arity(2);
                    if (!TryLong(first, out long number))
                        return null;
                    int digits = int.TryParse(v[1]?.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out int d) ? Math.Min(d / 2 * 2, 16) : 0;
                    ulong masked = digits >= 16 ? unchecked((ulong)number) : unchecked((ulong)number) & ((1UL << (digits * 4)) - 1);
                    return "0x" + (digits == 0 ? "" : masked.ToString("X" + digits.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture));
                }
            case "__hourMinuteSecondsToSeconds":
                {
                    Arity(1);
                    if (first is null)
                        return null;
                    return TryDuration(first, out long seconds) ? seconds.ToString(CultureInfo.InvariantCulture) : throw new FormatException("Expected HH:mm:ss: " + first);
                }
            case "__getNotZeroPort":
                Arity(1);
                return SafeNumber(first?.Trim(), true) is string nonZero && nonZero != "0" ? nonZero : null;

            // ---- Addresses ----
            case "__longToDot4QuadAddress":
                Arity(1);
                return NumberToAddress(first);
            case "__doubleToAddress":
                Arity(1);
                return TryDouble(first, out double asDouble) && asDouble is >= 0 and <= uint.MaxValue
                    ? NumberToAddress(((long)Math.Truncate(asDouble)).ToString(CultureInfo.InvariantCulture))
                    : null;
            case "__noDot4QuadStringsToAddress":
                {
                    Arity(4);
                    var parts = new byte[4];
                    for (int i = 0; i < 4; i++)
                        if (!byte.TryParse(v[i]?.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out parts[i]))
                            return null;
                    return new IPAddress(parts).ToString();
                }
            case "__noDotStringFormatToAddress":
                {
                    Arity(1);
                    string? digits = first?.Trim();
                    if (digits is null || digits.Length != 12 || !digits.All(char.IsAsciiDigit))
                        return null;
                    var parts = new byte[4];
                    for (int i = 0; i < 4; i++)
                        if (!byte.TryParse(digits.AsSpan(i * 3, 3), NumberStyles.None, CultureInfo.InvariantCulture, out parts[i]))
                            return null;
                    return new IPAddress(parts).ToString();
                }
            case "__hexStringToIPV6Address":
                {
                    Arity(1);
                    if (first is null)
                        return null;
                    string hex = first.Trim();
                    if (hex.Length == 8)
                        return null;
                    if (hex.Length != 32)
                        throw new FormatException("__hexStringToIPV6Address expects 32 hexadecimal digits.");
                    return new IPAddress(HexBytes(hex)).ToString();
                }
            case "__byteArrayToIPv6":
            case "__byteArrayToIPAddress":
            case "__byteArrayToIPv6String":
                Arity(1);
                return ByteArrayAddress(first, operation != "__byteArrayToIPAddress");
            case "__getIpV6AddressFromHighLow":
                {
                    Arity(2);
                    if (!TryUInt64(first, out ulong high) || !TryUInt64(v[1], out ulong low))
                        return null;
                    var bytes = new byte[16];
                    for (int i = 0; i < 8; i++)
                    {
                        bytes[i] = (byte)(high >> (56 - i * 8));
                        bytes[8 + i] = (byte)(low >> (56 - i * 8));
                    }
                    return new IPAddress(bytes).ToString();
                }
            case "__getIPv4AddressEmbeddedInIPv6Address":
                {
                    Arity(1);
                    string? text = ByteArrayAddress(first, true);
                    return text is not null && IPAddress.TryParse(text, out var v6) && v6.AddressFamily == AddressFamily.InterNetworkV6
                        ? new IPAddress(v6.GetAddressBytes()[12..]).ToString()
                        : null;
                }
            case "__reverseDottedDecimalAddressByteOrder":
                {
                    Arity(1);
                    if (first is null)
                        return null;
                    string[] parts = first.Trim().Split('.');
                    if (parts.Length != 4)
                        throw new FormatException("Expected an address with exactly 3 dots: " + first);
                    return string.Join('.', parts.Reverse());
                }
            case "__getLongMACAddressByString":
                Arity(1);
                if (first is null)
                    return null;
                return MacText.IsMatch(first.Trim()) ? first.Trim() : throw new FormatException("Invalid MAC address.");

            // ---- Time (epoch milliseconds) ----
            case "__createTimeStamp":
                {
                    // A Date token and a Time token, combined in local time.
                    Arity(2);
                    if (!TryLong(first, out long dateMs) || !TryLong(v[1], out long timeMs))
                        return null;
                    var date = TimeZoneInfo.ConvertTime(DateTimeOffset.FromUnixTimeMilliseconds(dateMs), zone).DateTime.Date;
                    var time = TimeZoneInfo.ConvertTime(DateTimeOffset.FromUnixTimeMilliseconds(timeMs), zone).DateTime.TimeOfDay;
                    return LocalMilliseconds(date + time, zone);
                }
            case "__createTimeStampForOpsecStartTime":
                Arity(1);
                return first is null ? null : LocalMilliseconds(ParseOpsecTime(first), zone);
            case "__createTimeStampByStartTimeElapsed":
                {
                    Arity(2);
                    if (first is null || v[1] is null)
                        return null;
                    if (!TryDuration(v[1]!, out long elapsed))
                        throw new FormatException("Expected an elapsed time in hh:mm:ss: " + v[1]);
                    return LocalMilliseconds(ParseOpsecTime(first).AddSeconds(elapsed), zone);
                }
            case "__createTimeStampByHexEncodedTime":
                {
                    // Two hex digits each: years since 1970, month (0-11), day, hour, minute, second; local time.
                    Arity(1);
                    if (first is null)
                        return null;
                    byte[] b = HexBytes(first.Trim());
                    if (b.Length != 6)
                        throw new FormatException("__createTimeStampByHexEncodedTime expects 12 hexadecimal digits.");
                    try
                    {
                        return LocalMilliseconds(new DateTime(1970 + b[0], b[1] + 1, b[2], b[3], b[4], b[5], DateTimeKind.Unspecified), zone);
                    }
                    catch (ArgumentOutOfRangeException)
                    {
                        throw new FormatException("Invalid encoded time: " + first);
                    }
                }
            case "__createLocalTimeStampFromNTP":
                {
                    // "seconds.microseconds" since 1970-01-01 GMT.
                    Arity(1);
                    if (first is null)
                        return null;
                    string[] parts = first.Trim().Split('.');
                    if (parts.Length is < 1 or > 2 || !long.TryParse(parts[0], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out long seconds))
                        throw new FormatException("Expected seconds.microseconds: " + first);
                    long micros = parts.Length == 2 && parts[1].Length > 0
                        ? long.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out long m) ? m : throw new FormatException("Expected seconds.microseconds: " + first)
                        : 0;
                    return checked(seconds * 1000 + micros / 1000).ToString(CultureInfo.InvariantCulture);
                }
            case "__createLocalTimeStampFromNanoSeconds":
                Arity(1);
                return TryLong(first, out long nanos) ? (nanos / 1_000_000).ToString(CultureInfo.InvariantCulture) : null;
            case "__createLocalTimeStampFromGMTSecondsMillis":
                Arity(2);
                return TryLong(first, out long gmtSeconds) && TryLong(v[1], out long millis)
                    ? checked(gmtSeconds * 1000 + millis).ToString(CultureInfo.InvariantCulture)
                    : null;
            case "__createLocalTimeStampFromSecondsMicrosZone":
                {
                    // Seconds since 1970-01-01 in the named zone (GMT when the name is not a zone) plus microseconds.
                    Arity(3);
                    if (!TryLong(first, out long seconds) || !TryLong(v[1], out long micros))
                        return null;
                    long utcMs = checked(seconds * 1000 + micros / 1000);
                    if (string.IsNullOrWhiteSpace(v[2]) || !TryResolveTimeZone(v[2]!, out var named) || named is null || named == TimeZoneInfo.Utc)
                        return utcMs.ToString(CultureInfo.InvariantCulture);
                    var wall = DateTime.UnixEpoch.AddMilliseconds(utcMs);
                    return LocalMilliseconds(DateTime.SpecifyKind(wall, DateTimeKind.Unspecified), named);
                }
            case "__toLongTimeStamp":
                Arity(1);
                return first is null ? null : Convert(first, "TimeStamp", "yyyy-MM-dd HH:mm:ss", timeZone);
            case "__setYearToCurrentYear":
                Arity(1);
                return ApplyCurrentYear(first, timeZone);
            case "__parseMutableTimeStamp":
            case "__parseMutableTimeStampSilently":
                Arity(1);
                if (string.IsNullOrWhiteSpace(first))
                    return null;
                foreach (string format in MutableTimeStampFormats)
                {
                    try
                    {
                        string? parsed = Convert(first, "TimeStamp", format, timeZone);
                        return format.Contains("yyyy", StringComparison.Ordinal) ? parsed : ApplyCurrentYear(parsed, timeZone);
                    }
                    catch (Exception ex) when (ex is FormatException or NotSupportedException) { }
                }
                return null;
            default:
                throw new NotSupportedException(operation);
        }
    }

    private static string Short(string value) => value.Length > 60 ? value[..60] + "…" : value;

    private static bool IsLiteral(string raw) => raw.TrimStart().StartsWith('"');

    private static string Bool(bool value) => value ? "true" : "false";

    private static bool TryLong(string? value, out long number) =>
        long.TryParse(value?.Trim(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out number);

    private static bool TryUInt64(string? value, out ulong number)
    {
        number = 0;
        if (TryLong(value, out long signed))
        {
            number = unchecked((ulong)signed);
            return true;
        }
        return ulong.TryParse(value?.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out number);
    }

    private static bool TryDouble(string? value, out double number) =>
        double.TryParse(value?.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out number) && double.IsFinite(number);

    /// <summary>Parses an integer for a comparison; text that is not a number counts as zero.</summary>
    private static long LenientLong(string? value) => TryLong(value, out long number) ? number : 0;

    /// <summary>Java's Math.round: halves round up.</summary>
    private static long JavaRound(double value) => (long)Math.Floor(value + 0.5);

    private static string? IntegerResult(double value) =>
        double.IsFinite(value) && JavaRound(value) is long rounded && rounded is >= int.MinValue and <= int.MaxValue
            ? rounded.ToString(CultureInfo.InvariantCulture)
            : null;

    /// <summary>The index'th part (counted from 1) of the value split at the delimiter; blank delimiter or index keeps the value.</summary>
    private static string? Split(string? value, string? delimiter, string? index)
    {
        if (value is null)
            return null;
        if (string.IsNullOrEmpty(delimiter) || string.IsNullOrWhiteSpace(index) ||
            !int.TryParse(index.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out int position))
            return value;
        string[] parts = value.Split(delimiter, StringSplitOptions.None);
        return position >= 1 && position <= parts.Length ? parts[position - 1] : null;
    }

    private static string? FindAndJoin(string? value, string pattern, string? join, string? prepend, string? append)
    {
        if (value is null)
            return null;
        if (pattern.Length > 16000)
            throw new FormatException("Regex pattern exceeds length limit.");
        var rx = new Regex(JavaRegexCompat.RewritePossessiveQuantifiers(pattern), RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(250));
        var groups = new List<string>();
        foreach (Match match in rx.Matches(value))
        {
            for (int g = 1; g < match.Groups.Count; g++)
                groups.Add(match.Groups[g].Success ? match.Groups[g].Value : "");
            if (groups.Count > 10000)
                throw new FormatException("Output length limit exceeded.");
            if (match.Length == 0 && match.Index >= value.Length)
                break;
        }
        if (groups.Count == 0)
            return null;
        string joined = (prepend ?? "") + string.Join(join ?? "", groups) + (append ?? "");
        return joined.Length > 250000 ? throw new FormatException("Output length limit exceeded.") : joined;
    }

    private static string ToRadix(long value, int radix)
    {
        if (radix == 10)
            return value.ToString(CultureInfo.InvariantCulture);
        const string digits = "0123456789abcdefghijklmnopqrstuvwxyz";
        bool negative = value < 0;
        ulong magnitude = negative ? (ulong)(-(value + 1)) + 1 : (ulong)value;
        var text = new StringBuilder();
        do
        {
            text.Insert(0, digits[(int)(magnitude % (ulong)radix)]);
            magnitude /= (ulong)radix;
        }
        while (magnitude > 0);
        return negative ? "-" + text : text.ToString();
    }

    private static byte[] HexBytes(string hex)
    {
        string digits = hex.Trim();
        if (digits.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            digits = digits[2..];
        if (digits.Length % 2 != 0)
            throw new FormatException("Odd number of hexadecimal digits: " + hex);
        try
        {
            return System.Convert.FromHexString(digits);
        }
        catch (FormatException)
        {
            throw new FormatException("Not a hexadecimal string: " + hex);
        }
    }

    /// <summary>A byte-array address from a sample row: hexadecimal bytes (4 or 16), or an address already written as text.</summary>
    private static string? ByteArrayAddress(string? value, bool ipv6Only)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;
        string text = value.Trim();
        if ((text.Contains(':') || text.Count(c => c == '.') == 3) && IPAddress.TryParse(text, out var written))
            return !ipv6Only || written.AddressFamily == AddressFamily.InterNetworkV6 ? written.ToString() : null;
        byte[] bytes = HexBytes(text);
        if (bytes.Length == 16 || (!ipv6Only && bytes.Length == 4))
            return new IPAddress(bytes).ToString();
        throw new FormatException($"Expected {(ipv6Only ? "16" : "4 or 16")} address bytes as hexadecimal: {value}");
    }

    private static bool TryDuration(string value, out long seconds)
    {
        seconds = 0;
        string[] parts = value.Trim().Split(':');
        if (parts.Length != 3 || !long.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out long h) ||
            !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out int m) || m > 59 ||
            !int.TryParse(parts[2], NumberStyles.None, CultureInfo.InvariantCulture, out int s) || s > 59 || h > 100_000_000)
            return false;
        seconds = h * 3600 + m * 60 + s;
        return true;
    }

    /// <summary>Check Point OPSEC times: ddMMMyyyy HH:mm:ss.</summary>
    private static DateTime ParseOpsecTime(string value) =>
        DateTime.TryParseExact(value.Trim(), ["ddMMMyyyy HH:mm:ss", "dMMMyyyy H:mm:ss", "ddMMMyyyy H:mm:ss"], CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed)
            ? parsed
            : throw new FormatException("Expected ddMMMyyyy HH:mm:ss: " + value);

    private static string LocalMilliseconds(DateTime local, TimeZoneInfo zone)
    {
        var unspecified = DateTime.SpecifyKind(local, DateTimeKind.Unspecified);
        return new DateTimeOffset(unspecified, zone.GetUtcOffset(unspecified)).ToUnixTimeMilliseconds().ToString(CultureInfo.InvariantCulture);
    }
}
