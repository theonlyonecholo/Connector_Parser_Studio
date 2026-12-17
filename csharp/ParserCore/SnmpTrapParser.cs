using System.Globalization;
using System.Text.RegularExpressions;

namespace ParserCore;

/// <summary>One variable binding of a trap: its OID, the value as text and where the value sits in the input.</summary>
public sealed record SnmpVarBind(int Index, string Oid, string Value, string AsnType, int ValueIndex, int ValueLength);

/// <summary>A trap read from the input: header lines (Generating Agent, Trap Type, …) and the variable bindings in order.</summary>
public sealed record SnmpTrap(int Start, int Length, IReadOnlyDictionary<string, string> Header, IReadOnlyList<SnmpVarBind> VarBinds)
{
    /// <summary>The generic trap type from a "Trap Type : n" header line, or null when the input does not name it.</summary>
    public int? TrapType => Header.TryGetValue("trap type", out var t) &&
        int.TryParse(t, NumberStyles.Integer, CultureInfo.InvariantCulture, out int n) ? n : null;
}

/// <summary>
/// Offline evaluator for SNMP trap parsers (sdksnmp.N.snmptrap.properties: tokens in varbind order;
/// sdksnmp.N.sdksnmptrap.properties: trap.types and token[n].oid). Traps are read from text: the trap dump the
/// connector logs for traps it is not configured for ("Received SNMPv1 trap", "VarBind #0", "StringValue: …"),
/// or one "OID = value" line per varbind (snmptrapd style, "= STRING: …" type prefixes allowed). A line starting
/// "Received SNMP" or an empty line after varbinds starts the next trap.
/// </summary>
public sealed class SnmpTrapParserEvaluator
{
    public const string TrapTypesKey = "trap.types";
    private static readonly TimeSpan Timeout = TimeSpan.FromMilliseconds(250);
    private static readonly Regex OidPattern = new(@"\A\.?(?:iso\.|[0-9]+\.)(?:[0-9]+\.)*[0-9]+\z", RegexOptions.CultureInvariant, Timeout);
    private static readonly Regex AssignmentPattern = new(@"\A\s*(\S+)\s+=\s?(.*)\z", RegexOptions.CultureInvariant, Timeout);
    private static readonly Regex HeaderPattern = new(@"\A\s*([A-Za-z][A-Za-z ]*?)\s*:\s*(.*?)\s*\z", RegexOptions.CultureInvariant, Timeout);
    private static readonly Regex TypePrefix = new(@"\A([A-Za-z][A-Za-z0-9-]*):\s?", RegexOptions.CultureInvariant, Timeout);

    private readonly StructuredTokenDefinition[] tokens;
    private readonly HashSet<int>? trapTypes;
    private readonly List<string> warnings = [];

    /// <summary>True when tokens are matched by token[n].oid; false when the varbinds fill the tokens in order.</summary>
    public bool ByOid
    {
        get;
    }
    public IReadOnlyList<StructuredTokenDefinition> Tokens => tokens;
    public IReadOnlyList<string> Warnings => warnings;
    /// <summary>The trap.types value as written, for the working setting.</summary>
    public string TrapTypes
    {
        get;
    }
    /// <summary>The trap type N of a file named sdksnmp.N.snmptrap.properties, which receives only traps of that type.</summary>
    public int? FileTrapType
    {
        get;
    }

    public SnmpTrapParserEvaluator(string source, string? fileName = null)
    {
        var doc = new PropertiesDocument(source);
        TrapTypes = doc.Get(TrapTypesKey).Trim();
        string name = string.IsNullOrWhiteSpace(fileName) ? "" : Path.GetFileName(fileName).ToLowerInvariant();
        if (Regex.Match(name, @"\Asdksnmp\.([0-9]+)\.snmptrap\.properties\z", RegexOptions.CultureInvariant, Timeout) is { Success: true } typed &&
            int.TryParse(typed.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture, out int fileType))
            FileTrapType = fileType;
        int count = EventPipeline.Count(doc, "token.count", 5000);
        var list = new List<StructuredTokenDefinition>(count);
        for (int i = 0; i < count; i++)
        {
            string prefix = $"token[{i}].";
            string tokenName = doc.Get(prefix + "name");
            if (string.IsNullOrWhiteSpace(tokenName))
                throw new FormatException($"token[{i}].name is required.");
            string type = doc.Get(prefix + "type");
            list.Add(new(i, tokenName, NormalizeOid(doc.Get(prefix + "oid")), type.Length > 0 ? type : "String", doc.Get(prefix + "format")));
        }
        if (StructuredParserHelpers.DescribeDuplicateTokens(list.Select(t => (t.Index, t.Name))) is string duplicates)
            throw new FormatException(duplicates);
        tokens = list.ToArray();
        ByOid = TrapTypes.Length > 0 || name.EndsWith(".sdksnmptrap.properties", StringComparison.Ordinal) || tokens.Any(t => t.Selector.Length > 0);
        if (ByOid && tokens.FirstOrDefault(t => t.Selector.Length == 0) is { } missing)
            throw new FormatException($"token[{missing.Index}].oid is required: tokens are matched by OID when trap.types or any token[n].oid is set.");
        if (TrapTypes.Length > 0)
        {
            trapTypes = [];
            foreach (string part in TrapTypes.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            {
                if (!int.TryParse(part, NumberStyles.None, CultureInfo.InvariantCulture, out int t))
                    throw new FormatException($"trap.types must list trap type numbers separated by commas, for example 0,1,2 (found '{part}').");
                trapTypes.Add(t);
            }
            var declared = doc.Declarations();
            int typesLine = declared.LastOrDefault(d => d.Key == TrapTypesKey)?.Line ?? 0;
            int countLine = declared.FirstOrDefault(d => d.Key == "token.count")?.Line ?? int.MaxValue;
            if (typesLine > countLine)
                warnings.Add($"trap.types (line {typesLine}) must come before token.count (line {countLine}); the connector reads it only there.");
        }
        else if (ByOid)
            warnings.Add("Tokens are matched by token[n].oid but trap.types is not set: list the trap types to capture, for example trap.types=0,1,2, before token.count.");
    }

    public StructuredEvaluationResult Evaluate(string input, CancellationToken cancellation = default)
    {
        cancellation.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(input))
            return new(false, "Paste one or more traps into Message: the connector's trap dump or one OID = value line per varbind.", [], "SNMP trap input is empty.");
        if (input.Length > StructuredParserHelpers.MaxInputLength)
            return new(false, "Input exceeds the 4 MB preview limit.", [], "Input exceeds the 4 MB preview limit.");
        var traps = ReadTraps(input, cancellation);
        if (traps.Count == 0)
            return new(false, "No varbinds found. Expected the connector's trap dump (VarBind #n, then the OID and StringValue lines) or OID = value lines.", [],
                "No SNMP varbinds found.");
        var events = new List<StructuredEventResult>(traps.Count);
        var skipped = new List<string>();
        int unmatched = 0;
        foreach (var trap in traps)
        {
            cancellation.ThrowIfCancellationRequested();
            if (trap.TrapType is int type && (trapTypes is not null ? !trapTypes.Contains(type) : !ByOid && FileTrapType is int only && type != only))
            {
                skipped.Add(type.ToString(CultureInfo.InvariantCulture));
                continue;
            }
            var extracted = new List<StructuredExtractedToken>(tokens.Length);
            var used = new HashSet<int>();
            foreach (var token in tokens)
            {
                var bind = ByOid ? FindByOid(trap.VarBinds, token.Selector) : token.Index < trap.VarBinds.Count ? trap.VarBinds[token.Index] : null;
                if (bind is not null)
                    used.Add(bind.Index);
                string selector = ByOid ? token.Selector : $"varbind #{token.Index}";
                extracted.Add(bind is null
                    ? new(token.Index, token.Name, selector, false, null, -1, 0)
                    : new(token.Index, token.Name, selector, true, bind.Value, bind.ValueIndex, bind.ValueLength));
            }
            unmatched += trap.VarBinds.Count - used.Count;
            string route = (trap.TrapType is int t ? $"trap type {t.ToString(CultureInfo.InvariantCulture)}" : "trap") +
                $" · {trap.VarBinds.Count} varbind{(trap.VarBinds.Count == 1 ? "" : "s")}" +
                (trap.Header.TryGetValue("generating agent", out var agent) && agent.Length > 0 ? $" · agent {agent}" : "");
            events.Add(new(events.Count, route, extracted, new Dictionary<string, string?>(StringComparer.Ordinal)));
        }
        string filter = trapTypes is not null ? $"not in trap.types={TrapTypes}" : $"this file (sdksnmp.{FileTrapType}) receives trap type {FileTrapType} only";
        string skippedText = skipped.Count == 0 ? "" : $" Skipped {skipped.Count} trap{(skipped.Count == 1 ? "" : "s")} of type {string.Join(", ", skipped.Distinct())}: {filter}.";
        if (events.Count == 0)
            return new(false, "No trap of a type this parser receives." + skippedText, [], "No trap of a type this parser receives." + skippedText);
        string status = $"SNMP: {events.Count} trap{(events.Count == 1 ? "" : "s")}, tokens matched {(ByOid ? "by token[n].oid" : "in varbind order")}." + skippedText +
            (unmatched > 0 ? $" {unmatched} varbind{(unmatched == 1 ? " has" : "s have")} no token." : "");
        return new(true, status, events);
    }

    private static SnmpVarBind? FindByOid(IReadOnlyList<SnmpVarBind> binds, string oid) =>
        binds.FirstOrDefault(b => b.Oid == oid) ??
        binds.FirstOrDefault(b => b.Oid.StartsWith(oid + ".", StringComparison.Ordinal));

    /// <summary>Numeric OID without a leading dot; "iso." becomes "1.". Other text is returned trimmed.</summary>
    public static string NormalizeOid(string oid)
    {
        string text = oid.Trim().TrimStart('.');
        return text.StartsWith("iso.", StringComparison.OrdinalIgnoreCase) ? "1." + text[4..] : text;
    }

    /// <summary>Reads the traps in <paramref name="input"/>, in order.</summary>
    public static IReadOnlyList<SnmpTrap> ReadTraps(string input, CancellationToken cancellation = default)
    {
        var traps = new List<SnmpTrap>();
        var header = new Dictionary<string, string>(StringComparer.Ordinal);
        var binds = new List<SnmpVarBind>();
        int trapStart = -1, trapEnd = 0;
        // The varbind being read from a dump: its OID line and the StringValue / Value / Type lines below it.
        string? dumpOid = null, dumpType = null;
        (string Text, int Index)? stringValue = null, rawValue = null;
        bool inDump = false;

        void FlushDumpBind()
        {
            if (!inDump)
                return;
            var value = stringValue ?? (rawValue is { } raw && !raw.Text.StartsWith("[B@", StringComparison.Ordinal) ? raw : null);
            if (dumpOid is not null)
                binds.Add(new(binds.Count, dumpOid, value?.Text ?? "", dumpType ?? "", value?.Index ?? -1, value?.Text.Length ?? 0));
            inDump = false;
            dumpOid = dumpType = null;
            stringValue = rawValue = null;
        }
        void FlushTrap()
        {
            FlushDumpBind();
            if (binds.Count > 0)
                traps.Add(new(trapStart, trapEnd - trapStart, new Dictionary<string, string>(header, StringComparer.Ordinal), binds.ToArray()));
            header.Clear();
            binds.Clear();
            trapStart = -1;
        }

        int position = 0;
        foreach (string rawLine in input.Split('\n'))
        {
            cancellation.ThrowIfCancellationRequested();
            int lineStart = position;
            position += rawLine.Length + 1;
            string line = rawLine.TrimEnd('\r');
            string trimmed = line.Trim();
            if (trimmed.Length == 0)
            {
                if (binds.Count > 0 || inDump)
                    FlushTrap();
                continue;
            }
            if (trimmed.StartsWith("Received SNMP", StringComparison.OrdinalIgnoreCase))
            {
                FlushTrap();
                trapStart = lineStart;
                trapEnd = lineStart + line.Length;
                header["version"] = trimmed["Received ".Length..].Split(' ')[0];
                continue;
            }
            if (trimmed.StartsWith("VarBind #", StringComparison.OrdinalIgnoreCase))
            {
                FlushDumpBind();
                inDump = true;
                Mark(lineStart, line.Length);
                continue;
            }
            if (inDump)
            {
                if (dumpOid is null && OidPattern.IsMatch(trimmed))
                    dumpOid = NormalizeOid(trimmed);
                else if (HeaderPattern.Match(line) is { Success: true } sub)
                {
                    string key = sub.Groups[1].Value.ToLowerInvariant();
                    var value = (sub.Groups[2].Value, lineStart + sub.Groups[2].Index);
                    if (key == "stringvalue")
                        stringValue = value;
                    else if (key == "value")
                        rawValue = value;
                    else if (key == "type")
                        dumpType = value.Item1;
                }
                Mark(lineStart, line.Length);
                continue;
            }
            if (AssignmentPattern.Match(line) is { Success: true } assignment && OidPattern.IsMatch(assignment.Groups[1].Value))
            {
                var valueGroup = assignment.Groups[2];
                string value = valueGroup.Value.TrimEnd();
                int valueIndex = lineStart + valueGroup.Index;
                string asnType = "";
                if (TypePrefix.Match(value) is { Success: true } prefix)
                {
                    asnType = prefix.Groups[1].Value;
                    value = value[prefix.Length..];
                    valueIndex += prefix.Length;
                }
                if (value.Length >= 2 && value[0] == '"' && value[^1] == '"')
                {
                    value = value[1..^1];
                    valueIndex++;
                }
                if (trapStart < 0)
                    trapStart = lineStart;
                binds.Add(new(binds.Count, NormalizeOid(assignment.Groups[1].Value), value, asnType, valueIndex, value.Length));
                Mark(lineStart, line.Length);
                continue;
            }
            if (HeaderPattern.Match(line) is { Success: true } headerLine && binds.Count == 0)
            {
                header[headerLine.Groups[1].Value.ToLowerInvariant()] = headerLine.Groups[2].Value;
                Mark(lineStart, line.Length);
            }
        }
        FlushTrap();
        return traps;

        void Mark(int start, int length)
        {
            if (trapStart < 0)
                trapStart = start;
            trapEnd = start + length;
        }
    }

    /// <summary>The varbinds of the first trap as leaves: OID selector, value and a suggested token type.</summary>
    public static IReadOnlyList<StructuredLeaf> InspectLeaves(string input, CancellationToken cancellation = default)
    {
        if (string.IsNullOrWhiteSpace(input))
            return [];
        var trap = ReadTraps(input, cancellation).FirstOrDefault();
        return trap is null ? [] : trap.VarBinds.Select(b => new StructuredLeaf(b.Oid, b.Value, SuggestType(b), b.ValueIndex, b.ValueLength)).ToArray();
    }

    private static string SuggestType(SnmpVarBind bind)
    {
        string type = bind.AsnType.ToUpperInvariant();
        if (type.Contains("IPADDR", StringComparison.Ordinal))
            return "IPAddress";
        if (type is "INTEGER" or "INTEGER32" || type.Contains("ASN_INTEGER", StringComparison.Ordinal))
            return "Integer";
        if (type is "COUNTER32" or "GAUGE32" or "UNSIGNED32" or "COUNTER64" or "TIMETICKS" || type.Contains("COUNTER", StringComparison.Ordinal))
            return "Long";
        return StructuredParserHelpers.InferType(bind.Value);
    }

    /// <summary>One entry per trap, for the Log workbench.</summary>
    public static IReadOnlyList<LogEntry> SplitBatchEntries(string text, CancellationToken cancellation = default)
    {
        var lineStarts = new List<int> { 0 };
        for (int i = 0; i < text.Length; i++)
            if (text[i] == '\n')
                lineStarts.Add(i + 1);
        return ReadTraps(text, cancellation).Select(t =>
        {
            int line = lineStarts.BinarySearch(t.Start);
            return new LogEntry((line < 0 ? ~line : line + 1), text.Substring(t.Start, Math.Min(t.Length, text.Length - t.Start)));
        }).ToArray();
    }

    /// <summary>Writes trap.types (before token.count, as the connector requires) and the tokens; a token's selector is its OID, or empty for varbind order.</summary>
    public static string Apply(string source, string trapTypes, IReadOnlyList<StructuredTokenDefinition> tokens)
    {
        if (tokens.Count > 5000)
            throw new FormatException("The generator limit is 5,000 tokens.");
        if (tokens.Any(t => string.IsNullOrWhiteSpace(t.Name) || string.IsNullOrWhiteSpace(t.Type)))
            throw new FormatException("Every SNMP token requires a name and type.");
        if (tokens.Select(t => t.Name.Trim()).Distinct(StringComparer.Ordinal).Count() != tokens.Count)
            throw new FormatException("Token names must be unique.");
        bool byOid = trapTypes.Trim().Length > 0 || tokens.Any(t => IsOid(t.Selector));
        if (byOid && tokens.FirstOrDefault(t => !IsOid(t.Selector)) is { } missing)
            throw new FormatException($"Token '{missing.Name}' needs an OID: tokens are matched by OID when trap.types or any OID is set.");
        var doc = new PropertiesDocument(source);
        doc.RemoveWhere(key => key is TrapTypesKey or "token.count" || key.StartsWith("token[", StringComparison.Ordinal));
        if (trapTypes.Trim().Length > 0)
            doc.Set(TrapTypesKey, trapTypes.Trim());
        doc.Set("token.count", tokens.Count.ToString(CultureInfo.InvariantCulture));
        for (int i = 0; i < tokens.Count; i++)
        {
            var token = tokens[i];
            string prefix = $"token[{i}].";
            doc.Set(prefix + "name", token.Name.Trim());
            if (byOid)
                doc.Set(prefix + "oid", NormalizeOid(token.Selector));
            doc.Set(prefix + "type", token.Type.Trim());
            if (token.Format.Trim().Length > 0)
                doc.Set(prefix + "format", token.Format.Trim());
        }
        return doc.Source;
    }

    private static bool IsOid(string selector) => OidPattern.IsMatch(selector.Trim());
}
