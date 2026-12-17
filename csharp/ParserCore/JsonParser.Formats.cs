using System.Text;
using System.Text.Json;

namespace ParserCore;

/// <summary>
/// JSON token formats of the "Create custom SmartConnectors" guide (26.4): <c>__uri()</c> writes a node as one
/// "path:value" string, <c>__collection(keyField, withPrefix, withPostfix, keyFieldMapFileName)</c> turns an array of
/// objects into named tokens, and <c>__subParse(mapFileName)</c> names a sub-parser for the token's value (run by
/// <see cref="EventPipelineSession"/>, because it produces a whole event).
/// </summary>
public sealed partial class JsonParserEvaluator
{
    /// <summary>Separator between the parts of a generated collection token name (the guide's examples show "->").</summary>
    public const string CollectionDelimiter = "->";

    private const int MaxFormattedLength = 250_000;

    /// <summary>Folder that map files named by __collection resolve from (with the folders above it).</summary>
    public string? DependencyRoot
    {
        get; init;
    }

    /// <summary>The parser file's folder: __collection map files are looked for there first.</summary>
    public string? ParserFolder
    {
        get; init;
    }

    /// <summary>Tokens with a __subParse(mapFileName) format: the token name and the map file.</summary>
    public IReadOnlyList<(string TokenName, string MapFile)> SubParseTokens => tokens
        .Select(t => (t.Name, Format: ReadFormat(t.Format)))
        .Where(t => t.Format.Name == "__subParse" && t.Format.Args.Length > 0 && t.Format.Args[0].Length > 0)
        .Select(t => (t.Name, t.Format.Args[0]))
        .ToArray();

    /// <summary>Splits a token format such as __collection(Name,false,false) into its name and trimmed, unquoted arguments.</summary>
    internal static (string Name, string[] Args) ReadFormat(string format)
    {
        string text = format.Trim();
        int open = text.IndexOf('(');
        if (!text.StartsWith("__", StringComparison.Ordinal) || open < 0 || !text.EndsWith(')'))
            return ("", []);
        string inner = text[(open + 1)..^1];
        string[] args = inner.Length == 0 ? [] : inner.Split(',').Select(a => a.Trim().Trim('"')).ToArray();
        return (text[..open].Trim(), args);
    }

    /// <summary>
    /// __uri(): every leaf below the node as path:value, joined with "|/". The path starts with the node's own name
    /// and adds each object key (array items add nothing); values are JSON text, so strings keep their quotes.
    /// Shipped parsers read it with expressions such as target/id:"?([^|"]+).
    /// </summary>
    internal static string UriText(JsonElement node, string nodeName)
    {
        var parts = new List<string>();
        int length = 0;
        void Walk(JsonElement element, string path)
        {
            switch (element.ValueKind)
            {
                case JsonValueKind.Object:
                    foreach (var property in element.EnumerateObject())
                        Walk(property.Value, path.Length == 0 ? property.Name : path + "/" + property.Name);
                    break;
                case JsonValueKind.Array:
                    foreach (var item in element.EnumerateArray())
                        Walk(item, path);
                    break;
                default:
                    string part = path + ":" + element.GetRawText();
                    length += part.Length + 2;
                    if (length > MaxFormattedLength)
                        throw new FormatException("__uri() output exceeds the preview limit.");
                    parts.Add(part);
                    break;
            }
        }
        Walk(node, nodeName);
        return string.Join("|/", parts);
    }

    /// <summary>
    /// __collection(keyField, withPrefix, withPostfix, keyFieldMapFileName) on an array of objects: each object's
    /// keyField value names the tokens made from its other members, as [parent->]key[->member]. withPrefix and
    /// withPostfix default to true; the optional map file (key,name lines) gives a more meaningful key.
    /// String values are the text; other values their JSON text.
    /// </summary>
    internal List<(string Name, string? Value)> CollectionTokens(JsonElement array, string parentName, string[] args, List<string> warnings)
    {
        var result = new List<(string, string?)>();
        string keyField = args.Length > 0 ? args[0] : "";
        if (keyField.Length == 0)
        {
            warnings.Add("__collection needs a key field, for example __collection(Name).");
            return result;
        }
        bool withPrefix = args.Length < 2 || args[1].Length == 0 || !args[1].Equals("false", StringComparison.OrdinalIgnoreCase);
        bool withPostfix = args.Length < 3 || args[2].Length == 0 || !args[2].Equals("false", StringComparison.OrdinalIgnoreCase);
        var keyNames = args.Length > 3 && args[3].Length > 0 ? LoadKeyMap(args[3], warnings) : null;
        foreach (var item in array.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Object || !item.TryGetProperty(keyField, out var keyElement))
                continue;
            string key = ExtractValue(keyElement, false) ?? "";
            if (keyNames is not null && keyNames.TryGetValue(key, out string? mapped))
                key = mapped;
            string baseName = withPrefix && parentName.Length > 0 ? parentName + CollectionDelimiter + key : key;
            foreach (var member in item.EnumerateObject())
            {
                if (member.NameEquals(keyField))
                    continue;
                string name = withPostfix ? baseName + CollectionDelimiter + member.Name : baseName;
                result.Add((name, ExtractValue(member.Value, false)));
                if (result.Count > MaxLeaves)
                    return result;
            }
        }
        return result;
    }

    private Dictionary<string, string>? LoadKeyMap(string mapFile, List<string> warnings)
    {
        string? path = ParserFolder is not null && !mapFile.Contains("..", StringComparison.Ordinal) && !Path.IsPathRooted(mapFile) &&
            File.Exists(Path.Combine(ParserFolder, mapFile)) ? Path.Combine(ParserFolder, mapFile) : null;
        if (path is null && DependencyRoot is null)
        {
            warnings.Add($"__collection map {mapFile} is not read: open the parser from a folder (dependency root).");
            return null;
        }
        path ??= PropertiesIncludes.ResolveFromParserRoot(DependencyRoot!, mapFile);
        if (path is null)
        {
            warnings.Add($"__collection map {mapFile} was not found under the dependency root.");
            return null;
        }
        return ReadKeyMap(path);
    }

    /// <summary>Reads key,value lines (the first comma separates them); blank lines and # comments are skipped.</summary>
    public static Dictionary<string, string> ReadKeyMap(string path)
    {
        var map = new Dictionary<string, string>(StringComparer.Ordinal);
        if (new FileInfo(path).Length > 4 * 1024 * 1024)
            throw new FormatException(Path.GetFileName(path) + " exceeds 4 MB.");
        foreach (string line in File.ReadLines(path, Encoding.UTF8))
        {
            string text = line.Trim();
            int comma = text.IndexOf(',');
            if (text.Length == 0 || text.StartsWith('#') || comma <= 0)
                continue;
            map.TryAdd(text[..comma].Trim(), text[(comma + 1)..].Trim());
        }
        return map;
    }

    private static string LastSegment(string location)
    {
        string trimmed = location.TrimEnd('/');
        int slash = trimmed.LastIndexOf('/');
        return slash >= 0 ? trimmed[(slash + 1)..] : trimmed;
    }
}
