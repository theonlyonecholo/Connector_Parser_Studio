using System.Diagnostics;

namespace ParserCore;

/// <summary>
/// The family's main setting shown in the working field of both editions: the regex, the JSON or XML event location,
/// the delimiter, the key-value delimiters ("key.delimiter | key.value.delimiter"), the SQL query or SNMP trap.types.
/// </summary>
public static class WorkingSetting
{
    public static string Read(PropertiesDocument doc, string family) => family switch
    {
        "JSON" => JsonParserEvaluator.NormalizePath(doc.Get("trigger.node.location")),
        "Delimited" => (doc.Get("delimiter") is { Length: > 0 } d ? d : doc.Get("delimited.delimiter") is { Length: > 0 } d2 ? d2 : ",") switch
        {
            "\t" => @"\t",
            var other => other
        },
        "Key-value" => FormatKeyValue(doc),
        "XML" => XmlParserEvaluator.ReadTrigger(doc),
        "Database" => doc.Get("query"),
        "SNMP" => doc.Get(SnmpTrapParserEvaluator.TrapTypesKey),
        _ => doc.Get("regex")
    };

    private static string FormatKeyValue(PropertiesDocument doc)
    {
        string kd = doc.Get("key.delimiter") is { Length: > 0 } k ? k : " ";
        if (kd == "\t")
            kd = @"\t";
        string kvd = doc.Get("key.value.delimiter") is { Length: > 0 } kv ? kv : "=";
        return kvd == "=" ? kd : $"{kd} | {kvd}";
    }

    public static void Write(PropertiesDocument doc, string family, string pattern)
    {
        switch (family)
        {
            case "JSON":
                doc.Set("trigger.node.location", JsonParserEvaluator.NormalizePath(pattern));
                break;
            case "Delimited":
                doc.Set("delimiter", pattern == @"\t" ? "\t" : (pattern.Length == 0 ? "," : pattern));
                break;
            case "Key-value":
                int pipe = pattern.IndexOf(" | ", StringComparison.Ordinal);
                if (pipe > 0)
                {
                    string kd = pattern[..pipe];
                    doc.Set("key.delimiter", kd == @"\t" ? "\t" : kd);
                    doc.Set("key.value.delimiter", pattern[(pipe + 3)..]);
                }
                else
                    doc.Set("key.delimiter", pattern == @"\t" ? "\t" : (pattern.Length == 0 ? " " : pattern));
                break;
            case "XML":
                XmlParserEvaluator.WriteTrigger(doc, pattern);
                break;
            case "Database":
                doc.Set("query", pattern.Trim());
                break;
            case "SNMP":
                if (pattern.Trim().Length > 0 || doc.Values.ContainsKey(SnmpTrapParserEvaluator.TrapTypesKey))
                    doc.Set(SnmpTrapParserEvaluator.TrapTypesKey, pattern.Trim().Length > 0 ? pattern.Trim() : null);
                break;
            default:
                doc.Set("regex", pattern);
                break;
        }
    }

    /// <summary>True when the working field holds the value the configuration has.</summary>
    public static bool InSync(PropertiesDocument doc, string family, string pattern)
    {
        string configured = Read(doc, family);
        return family == "JSON"
            ? JsonParserEvaluator.NormalizePath(configured) == JsonParserEvaluator.NormalizePath(pattern)
            : configured == pattern;
    }

    /// <summary>A file name with the suffix the connector expects for the family, for Save as.</summary>
    public static string SuggestedFileName(string family) => family switch
    {
        "JSON" => "parser.jsonparser.properties",
        "Delimited" => "parser.sdkfilereader.properties",
        "Key-value" => "parser.sdkkeyvaluefilereader.properties",
        "XML" => "parser.xmlparser.properties",
        "Database" => "parser.sdkdatabase.properties",
        "SNMP" => "sdksnmp.6.sdksnmptrap.properties",
        _ => "parser.sdkrfilereader.properties"
    };

    /// <summary>The property the working field edits, for messages ("trigger.node.location", "query", …).</summary>
    public static string PropertyName(PropertiesDocument doc, string family) => family switch
    {
        "JSON" => "trigger.node.location",
        "Delimited" => "delimiter",
        "Key-value" => "key.delimiter",
        "XML" => XmlParserEvaluator.IsXQuery(doc) ? XmlParserEvaluator.XQueryTriggerKey
            : doc.Values.ContainsKey(XmlParserEvaluator.UniqueElementPathKey) ? XmlParserEvaluator.UniqueElementPathKey : "trigger.node.location",
        "Database" => "query",
        "SNMP" => SnmpTrapParserEvaluator.TrapTypesKey,
        _ => "regex"
    };
}

/// <summary>
/// Runs a structured parser family on a sample and reports it in the regex debugger's shape: each event is a match and
/// each token a group, with the value's position in the input, so regex-oriented views (a capture grid, highlights,
/// capture stepping) can show any family.
/// </summary>
public static class StructuredDebug
{
    public static DebugResult Analyze(string source, string family, string setting, string text, string? fileName = null, CancellationToken cancellation = default)
    {
        var watch = Stopwatch.StartNew();
        var draft = new PropertiesDocument(source);
        WorkingSetting.Write(draft, family, setting);
        try
        {
            if (family == "JSON")
            {
                var json = new JsonParserEvaluator(draft.Source).Evaluate(text, cancellation);
                var jsonRows = json.Events.SelectMany(e => e.Tokens.Select(t =>
                    new DebugRow(e.EventIndex + 1, t.Index + 1, t.Name, 0, t.Found, Math.Max(0, t.ValueIndex), t.Found ? Math.Max(0, t.ValueLength) : 0, t.Value ?? ""))).ToArray();
                return new([], jsonRows, Describe(json.Status, json.Events.Count), watch.Elapsed.TotalMilliseconds, json.Error);
            }
            StructuredEvaluationResult result = family switch
            {
                "Delimited" => new DelimitedParserEvaluator(draft.Source).Evaluate(text, cancellation),
                "Key-value" => new KeyValueParserEvaluator(draft.Source).Evaluate(text, cancellation),
                "XML" => new XmlParserEvaluator(draft.Source).Evaluate(text, cancellation),
                "Database" => new DatabaseParserEvaluator(draft.Source).Evaluate(text, cancellation),
                "SNMP" => new SnmpTrapParserEvaluator(draft.Source, fileName).Evaluate(text, cancellation),
                _ => throw new FormatException($"{family} is not a structured parser family.")
            };
            var rows = result.Events.SelectMany(e => e.Tokens.Select(t =>
                new DebugRow(e.EventIndex + 1, t.Index + 1, t.Name, 0, t.Found, Math.Max(0, t.ValueIndex), t.Found ? Math.Max(0, t.ValueLength) : 0, t.Value ?? ""))).ToArray();
            return new([], rows, Describe(result.Status, result.Events.Count), watch.Elapsed.TotalMilliseconds, result.Error);
        }
        catch (Exception ex) when (ex is FormatException or ArgumentException or System.Xml.XmlException or System.Xml.XPath.XPathException)
        {
            return new([], [], ex.Message, watch.Elapsed.TotalMilliseconds, ex.Message);
        }
    }

    private static string Describe(string status, int events) =>
        events > 1 ? $"{status} {events} events: each event is a match, each token a group." : status;
}
