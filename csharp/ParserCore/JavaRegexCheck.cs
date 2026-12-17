using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace ParserCore;

/// <summary>A construct that compiles or behaves differently in java.util.regex and .NET.</summary>
/// <param name="Kind">"Java error", ".NET error", "Differs" or "Note".</param>
/// <param name="Position">Zero-based position in the pattern, or -1.</param>
public sealed record JavaRegexFinding(string Kind, string Message, int Position);

/// <summary>Whole-event match results for one sample: .NET, .NET with Java's default semantics, and (optionally) a real Java runtime.</summary>
public sealed record JavaRegexSample(int Line, string Text, bool DotNetMatched, IReadOnlyList<string?> DotNetGroups,
    bool? EmulatedMatched, IReadOnlyList<string?>? EmulatedGroups, bool? JavaMatched, IReadOnlyList<string?>? JavaGroups)
{
    public bool Differs =>
        (EmulatedMatched is bool e && (e != DotNetMatched || !SameGroups(DotNetGroups, EmulatedGroups))) ||
        (JavaMatched is bool j && (j != DotNetMatched || !SameGroups(DotNetGroups, JavaGroups)));

    private static bool SameGroups(IReadOnlyList<string?> a, IReadOnlyList<string?>? b) =>
        b is null || a.SequenceEqual(b, StringComparer.Ordinal);
}

public sealed record JavaRegexReport(IReadOnlyList<JavaRegexFinding> Findings, IReadOnlyList<JavaRegexSample> Samples,
    string? JavaRuntime, string? JavaStatus, string? EmulatedPattern)
{
    public bool HasDifferences => Findings.Any(f => f.Kind is "Java error" or ".NET error" or "Differs") || Samples.Any(s => s.Differs);
}

/// <summary>
/// Compares how a connector parser regex behaves in the connector (java.util.regex) and in this
/// application (.NET). Three layers: a syntax scan for constructs that only one engine accepts or that
/// mean different things; a .NET run of the pattern rewritten to Java's default semantics (ASCII
/// \d \w \s \b, and a dot that stops at \r, \u0085, \u2028 and \u2029); and, when a Java runtime is
/// available, the same samples matched by java.util.regex itself. None of this emulates the connector.
/// </summary>
public static class JavaRegexCheck
{
    public const int MaxSamples = 200;
    public const int MaxSampleLength = 64 * 1024;
    private const int CaseInsensitive = 2, Multiline = 8, DotAll = 32;
    private static readonly TimeSpan MatchTimeout = TimeSpan.FromMilliseconds(500);

    private static readonly HashSet<string> GeneralCategories = new(StringComparer.Ordinal)
    {
        "L", "Lu", "Ll", "Lt", "Lm", "Lo", "M", "Mn", "Mc", "Me", "N", "Nd", "Nl", "No",
        "P", "Pc", "Pd", "Ps", "Pe", "Pi", "Pf", "Po", "S", "Sm", "Sc", "Sk", "So",
        "Z", "Zs", "Zl", "Zp", "C", "Cc", "Cf", "Cs", "Co", "Cn"
    };

    /// <summary>Scans <paramref name="pattern"/> (decoded, as stored in the regex property) for engine differences.</summary>
    /// <param name="ignoreCase">True when the regex runs with CASE_INSENSITIVE set outside the pattern.</param>
    public static IReadOnlyList<JavaRegexFinding> Analyze(string pattern, string? sample = null, bool ignoreCase = false)
    {
        ArgumentNullException.ThrowIfNull(pattern);
        var findings = new List<JavaRegexFinding>();
        void Add(string kind, string message, int pos)
        {
            if (findings.Count < 200 && !findings.Any(f => f.Kind == kind && f.Message == message))
                findings.Add(new(kind, message, pos));
        }

        bool usesShorthand = false, usesDot = false, usesIgnoreCase = ignoreCase, unicodeCase = false;
        bool inClass = false;
        int classStart = -1;
        for (int i = 0; i < pattern.Length; i++)
        {
            char c = pattern[i];
            if (c == '\\' && i + 1 < pattern.Length)
            {
                char e = pattern[i + 1];
                switch (e)
                {
                    case 'h' or 'H':
                        Add(".NET error", $@"\{e} (horizontal whitespace) exists only in Java; .NET rejects it.", i);
                        break;
                    case 'R':
                        Add(".NET error", @"\R (any line break) exists only in Java; .NET rejects it.", i);
                        break;
                    case 'X':
                        Add(".NET error", @"\X (grapheme cluster) exists only in Java; .NET rejects it.", i);
                        break;
                    case 'Q':
                        Add(".NET error", @"\Q...\E quoting exists only in Java; .NET rejects \Q.", i);
                        int end = pattern.IndexOf(@"\E", i + 2, StringComparison.Ordinal);
                        i = end < 0 ? pattern.Length : end + 1;
                        continue;
                    case 'v' or 'V':
                        Add("Differs", $@"\{e}: Java (8+) matches any vertical whitespace; .NET \v is only the vertical tab character.", i);
                        break;
                    case 'x' when i + 2 < pattern.Length && pattern[i + 2] == '{':
                        Add(".NET error", @"\x{...} code points exist only in Java; use \uXXXX in both.", i);
                        break;
                    case 'k' when i + 2 < pattern.Length && pattern[i + 2] == '\'':
                        Add("Java error", @"\k'name' back-references exist only in .NET; Java uses \k<name>.", i);
                        break;
                    case 'p' or 'P' when i + 2 < pattern.Length && pattern[i + 2] == '{':
                        int close = pattern.IndexOf('}', i + 3);
                        string name = close < 0 ? "" : pattern[(i + 3)..close];
                        if (GeneralCategories.Contains(name))
                            break;
                        if (name.StartsWith("Is", StringComparison.Ordinal))
                            Add("Differs", $@"\{e}{{{name}}}: .NET reads Is... as a Unicode block (IsBasicLatin); Java reads it as a script or property (IsLatin) and needs In... for blocks.", i);
                        else if (name.StartsWith("In", StringComparison.Ordinal))
                            Add(".NET error", $@"\{e}{{{name}}}: Java block syntax; .NET writes blocks as Is{name[2..]}.", i);
                        else
                            Add(".NET error", $@"\{e}{{{name}}}: Java POSIX or java.lang.Character class; .NET does not know it.", i);
                        break;
                    case 'd' or 'D' or 'w' or 'W' or 's' or 'S' or 'b' or 'B':
                        usesShorthand = true;
                        break;
                    case '0':
                        int digits = JavaOctalDigits(pattern, i + 2);
                        if (digits == 0)
                            Add("Java error", @"\0 must be followed by an octal digit in Java (\00 is NUL); .NET reads \0 alone as NUL.", i);
                        else if (digits == 3)
                            Add("Differs", $@"\{pattern.Substring(i + 1, 4)}: Java reads three octal digits after \0; .NET reads at most two and takes the last digit literally. Use \uXXXX in both.", i);
                        i += 1 + digits;
                        continue;
                }
                i++;
                continue;
            }
            if (inClass)
            {
                if (c == '&' && i + 1 < pattern.Length && pattern[i + 1] == '&')
                    Add("Differs", "&& inside [...] is Java class intersection; .NET reads it as literal ampersands.", i);
                else if (c == '-' && i + 1 < pattern.Length && pattern[i + 1] == '[')
                    Add("Differs", "-[...] inside [...] is .NET class subtraction; Java reads a nested class as a union.", i);
                else if (c == '[' && i > classStart + 1)
                    Add("Differs", "A nested [...] inside a class is a Java union; .NET reads '[' literally.", i);
                else if (c == ']' && i > classStart + 1 && !(i == classStart + 2 && pattern[classStart + 1] == '^'))
                    inClass = false;
                continue;
            }
            if (c == '[')
            {
                inClass = true;
                classStart = i;
                continue;
            }
            if (c == '.')
            {
                usesDot = true;
                continue;
            }
            if (c != '(' || i + 1 >= pattern.Length || pattern[i + 1] != '?')
                continue;
            string rest = pattern[(i + 2)..];
            if (rest.StartsWith('\''))
                Add("Java error", "(?'name'...) groups exist only in .NET; Java uses (?<name>...).", i);
            else if (rest.StartsWith("<-", StringComparison.Ordinal) || Regex.IsMatch(rest, @"\A<\w*-\w+>", RegexOptions.None, MatchTimeout))
                Add("Java error", "Balancing groups (?<a-b>...) exist only in .NET.", i);
            else if (rest.StartsWith('('))
                Add("Java error", "Conditional groups (?(...)yes|no) exist only in .NET.", i);
            else if (rest.StartsWith('#'))
                Add("Java error", "(?#comment) exists only in .NET; Java fails to compile it.", i);
            else if (rest.StartsWith("<=", StringComparison.Ordinal) || rest.StartsWith("<!", StringComparison.Ordinal))
            {
                string body = GroupBody(pattern, i);
                if (Regex.IsMatch(body, @"(?<!\\)(?:[*+]|\{\d+,\})", RegexOptions.None, MatchTimeout))
                    Add("Java error", "Lookbehind with * , + or {n,} has no maximum length; Java rejects it, .NET allows it.", i);
            }
            else if (Regex.Match(rest, @"\A<([^>]*)>", RegexOptions.None, MatchTimeout) is { Success: true } named &&
                !Regex.IsMatch(named.Groups[1].Value, @"\A[A-Za-z][A-Za-z0-9]*\z", RegexOptions.None, MatchTimeout))
                Add("Java error", $"Group name '{named.Groups[1].Value}': Java names use only letters and digits and start with a letter.", i);
            else if (Regex.Match(rest, @"\A([a-zA-Z]*)(?:-([a-zA-Z]*))?[:)]", RegexOptions.None, MatchTimeout) is { Success: true } flags &&
                flags.Length > 1)
            {
                string all = flags.Groups[1].Value + flags.Groups[2].Value;
                if (all.Contains('i'))
                    usesIgnoreCase = true;
                if (flags.Groups[1].Value.Contains('u'))
                    unicodeCase = true;
                foreach (char f in all.Distinct())
                {
                    if (f is 'd' or 'u' or 'U' or 'c')
                        Add(".NET error", $"Inline flag ({f}) exists only in Java.", i);
                    else if (f == 'n')
                        Add("Java error", "Inline flag (n) (explicit capture) exists only in .NET.", i);
                }
            }
        }

        bool nonAscii = sample is not null && sample.Any(ch => ch > 127);
        bool hasCarriageReturn = sample is not null && sample.AsSpan().IndexOfAny('\r', '\u0085') >= 0;
        if (usesShorthand)
            Add(nonAscii ? "Differs" : "Note",
                @"\d \w \s use ASCII by default in Java. The default \b boundary also uses ASCII since Java 19; earlier versions recognize Unicode letters and digits" +
                (nonAscii ? "; the sample contains non-ASCII text." : "."), -1);
        if (usesDot)
            Add(hasCarriageReturn ? "Differs" : "Note",
                @"Without DOTALL, Java's dot also stops at \r, \u0085, \u2028 and \u2029; .NET's stops only at \n" +
                (hasCarriageReturn ? "; the sample contains carriage returns." : "."), -1);
        if (usesIgnoreCase && !unicodeCase && (nonAscii || pattern.Any(ch => ch > 127 && char.IsLetter(ch))))
            Add("Differs", "Case-insensitive matching ((?i) or the ignore-case option) is ASCII-only in Java unless (?u) is also set; .NET ignores case for all letters.", -1);
        try
        {
            _ = new Regex(JavaRegexCompat.RewritePossessiveQuantifiers(pattern), RegexOptions.CultureInvariant, MatchTimeout);
        }
        catch (ArgumentException ex)
        {
            Add(".NET error", ".NET cannot compile the pattern: " + ex.Message, -1);
        }
        return findings;
    }

    /// <summary>How many digits Java reads as the octal escape \0n, \0nn or \0mnn (m at most 3) starting at <paramref name="start"/>.</summary>
    private static int JavaOctalDigits(string pattern, int start)
    {
        static bool Octal(char ch) => ch is >= '0' and <= '7';
        int n = 0;
        while (n < 3 && start + n < pattern.Length && Octal(pattern[start + n]))
            n++;
        return n == 3 && pattern[start] > '3' ? 2 : n;
    }

    private static string GroupBody(string pattern, int open)
    {
        int depth = 0;
        for (int j = open; j < pattern.Length; j++)
        {
            if (pattern[j] == '\\')
            {
                j++;
                continue;
            }
            if (pattern[j] == '(')
                depth++;
            else if (pattern[j] == ')' && --depth == 0)
                return pattern[(open + 1)..j];
        }
        return pattern[(open + 1)..];
    }

    /// <summary>
    /// Rewrites <paramref name="pattern"/> so that .NET applies Java's default semantics to \d \w \s \b
    /// (ASCII only) and, unless <paramref name="dotAll"/>, to the dot. Returns null when the pattern uses
    /// a negated shorthand inside a character class, which this rewrite does not express. Java's \0 octal
    /// escapes become \uXXXX and, when case is ignored (<paramref name="ignoreCase"/> or an inline (?i)) without
    /// (?u), non-ASCII letters outside classes are matched case-sensitively as Java does. Java-only syntax is
    /// translated too: POSIX classes (\p{Alpha}, \p{Punct}, …), \h, \R, \x{…}, class intersection [a-z&amp;&amp;[^aeiou]]
    /// (as lookaheads) and nested class unions [a-c[x-z]].
    /// </summary>
    public static string? EmulateJavaDefaults(string pattern, bool dotAll = false, bool ignoreCase = false, bool legacyBoundary = false)
    {
        if (RewriteClassOperations(pattern) is not { } rewritten)
            return null;
        pattern = rewritten;
        bool asciiCase = (ignoreCase || Regex.IsMatch(pattern, @"\(\?[a-zA-Z]*i", RegexOptions.None, MatchTimeout)) &&
            !Regex.IsMatch(pattern, @"\(\?[a-zA-Z]*u", RegexOptions.None, MatchTimeout);
        const string word = "a-zA-Z0-9_";
        // Earlier Java runtimes used Unicode letters and digits for boundaries even with ASCII \w.
        string boundary = legacyBoundary ? @"\p{L}\p{Nd}_" : word;
        const string space = @" \t\n\x0B\f\r";
        var sb = new StringBuilder(pattern.Length + 32);
        bool inClass = false;
        int classStart = -1;
        for (int i = 0; i < pattern.Length; i++)
        {
            char c = pattern[i];
            if (c == '\\' && i + 1 < pattern.Length)
            {
                char e = pattern[i + 1];
                if (e == 'Q')
                {
                    int end = pattern.IndexOf(@"\E", i + 2, StringComparison.Ordinal);
                    string literal = end < 0 ? pattern[(i + 2)..] : pattern[(i + 2)..end];
                    sb.Append(Regex.Escape(literal));
                    i = end < 0 ? pattern.Length : end + 1;
                    continue;
                }
                if (e is 'p' or 'P' && i + 2 < pattern.Length && pattern[i + 2] == '{' && pattern.IndexOf('}', i + 3) is int close and > 0 &&
                    PosixClasses.TryGetValue(pattern[(i + 3)..close], out string? posix))
                {
                    if (inClass && e == 'P')
                        return null;
                    sb.Append(inClass ? posix : e == 'p' ? $"[{posix}]" : $"[^{posix}]");
                    i = close;
                    continue;
                }
                if (e == 'x' && i + 2 < pattern.Length && pattern[i + 2] == '{' && pattern.IndexOf('}', i + 3) is int hexEnd and > 0 &&
                    int.TryParse(pattern.AsSpan(i + 3, hexEnd - i - 3), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out int codePoint) &&
                    codePoint is >= 0 and <= 0x10FFFF)
                {
                    if (!Rune.IsValid(codePoint))
                        return null;
                    string text = char.ConvertFromUtf32(codePoint);
                    sb.Append(string.Concat(text.Select(ch => $@"\u{(int)ch:X4}")));
                    i = hexEnd;
                    continue;
                }
                if (e == '0' && JavaOctalDigits(pattern, i + 2) is int digits and > 0)
                {
                    sb.Append(@"\u").Append(Convert.ToInt32(pattern.Substring(i + 2, digits), 8).ToString("X4", CultureInfo.InvariantCulture));
                    i += 1 + digits;
                    continue;
                }
                string? replacement = (inClass, e) switch
                {
                    (false, 'd') => "[0-9]",
                    (false, 'D') => "[^0-9]",
                    (false, 'w') => $"[{word}]",
                    (false, 'W') => $"[^{word}]",
                    (false, 's') => $"[{space}]",
                    (false, 'S') => $"[^{space}]",
                    (false, 'b') => $"(?:(?<=[{boundary}])(?![{boundary}])|(?<![{boundary}])(?=[{boundary}]))",
                    (false, 'B') => $"(?:(?<=[{boundary}])(?=[{boundary}])|(?<![{boundary}])(?![{boundary}]))",
                    (false, 'h') => $"[{HorizontalSpace}]",
                    (false, 'H') => $"[^{HorizontalSpace}]",
                    (false, 'R') => @"(?:\r\n|[\n\x0B\f\r\u0085\u2028\u2029])",
                    (true, 'd') => "0-9",
                    (true, 'w') => word,
                    (true, 's') => space,
                    (true, 'h') => HorizontalSpace,
                    _ => null
                };
                if (inClass && e is 'D' or 'W' or 'S' or 'H' or 'R')
                    return null;
                sb.Append(replacement ?? pattern.Substring(i, 2));
                i++;
                continue;
            }
            if (inClass)
            {
                if (c == ']' && i > classStart + 1 && !(i == classStart + 2 && pattern[classStart + 1] == '^'))
                    inClass = false;
                sb.Append(c);
                continue;
            }
            if (c == '[')
            {
                inClass = true;
                classStart = i;
                sb.Append(c);
                continue;
            }
            if (c == '.' && !dotAll)
            {
                sb.Append(@"[^\n\r\u0085\u2028\u2029]");
                continue;
            }
            if (asciiCase && c > 127 && char.IsLetter(c))
            {
                sb.Append("(?-i:").Append(c).Append(')');
                continue;
            }
            sb.Append(c);
        }
        return sb.ToString();
    }

    private const string HorizontalSpace = @" \t\xA0\u1680\u180E\u2000-\u200A\u202F\u205F\u3000";

    /// <summary>Java's POSIX character classes (US-ASCII by default) as .NET class contents.</summary>
    private static readonly Dictionary<string, string> PosixClasses = new(StringComparer.Ordinal)
    {
        ["Lower"] = "a-z",
        ["Upper"] = "A-Z",
        ["ASCII"] = @"\x00-\x7F",
        ["Alpha"] = "a-zA-Z",
        ["Digit"] = "0-9",
        ["Alnum"] = "a-zA-Z0-9",
        ["Punct"] = @"!-/:-@\[-`{-~",
        ["Graph"] = @"!-~",
        ["Print"] = @" -~",
        ["Blank"] = @" \t",
        ["Cntrl"] = @"\x00-\x1F\x7F",
        ["XDigit"] = "0-9a-fA-F",
        ["Space"] = @" \t\n\x0B\f\r",
    };

    /// <summary>
    /// Rewrites Java character classes that use intersection (&amp;&amp;) or nested unions into .NET: each part of an
    /// intersection becomes a lookahead on the same character, and nested classes become alternatives. Classes
    /// without these operations are copied unchanged. Returns null for constructs this cannot express, such as a
    /// negated class with an intersection.
    /// </summary>
    internal static string? RewriteClassOperations(string pattern)
    {
        var sb = new StringBuilder(pattern.Length + 16);
        for (int i = 0; i < pattern.Length; i++)
        {
            char c = pattern[i];
            if (c == '\\' && i + 1 < pattern.Length)
            {
                if (pattern[i + 1] == 'Q')
                {
                    int end = pattern.IndexOf(@"\E", i + 2, StringComparison.Ordinal);
                    int stop = end < 0 ? pattern.Length : end + 2;
                    sb.Append(pattern, i, stop - i);
                    i = stop - 1;
                    continue;
                }
                sb.Append(c).Append(pattern[i + 1]);
                i++;
                continue;
            }
            if (c != '[')
            {
                sb.Append(c);
                continue;
            }
            int close = ClassEnd(pattern, i);
            if (close < 0)
                return null;
            string body = pattern[(i + 1)..close];
            if (!HasClassOperation(body))
                sb.Append(pattern, i, close - i + 1);
            else if (ClassExpression(body) is { } expression)
                sb.Append(expression);
            else
                return null;
            i = close;
        }
        return sb.ToString();
    }

    /// <summary>The index of the ']' that closes the class opened at <paramref name="open"/>, counting nested classes.</summary>
    private static int ClassEnd(string pattern, int open)
    {
        int depth = 0;
        for (int j = open; j < pattern.Length; j++)
        {
            char c = pattern[j];
            if (c == '\\')
            {
                j++;
                continue;
            }
            if (c == '[')
            {
                depth++;
                // A ']' right after '[' or '[^' is a literal.
                if (j + 1 < pattern.Length && pattern[j + 1] == '^')
                    j++;
                if (j + 1 < pattern.Length && pattern[j + 1] == ']')
                    j++;
            }
            else if (c == ']' && --depth == 0)
            {
                return j;
            }
        }
        return -1;
    }

    private static bool HasClassOperation(string body)
    {
        for (int j = 0; j < body.Length; j++)
        {
            if (body[j] == '\\')
            {
                j++;
                continue;
            }
            if (body[j] == '[' || (body[j] == '&' && j + 1 < body.Length && body[j + 1] == '&'))
                return true;
        }
        return false;
    }

    /// <summary>A .NET expression for one Java class body with &amp;&amp; or nested classes, or null.</summary>
    private static string? ClassExpression(string body)
    {
        var parts = new List<string>();
        int depth = 0, start = 0;
        for (int j = 0; j < body.Length; j++)
        {
            char c = body[j];
            if (c == '\\')
            {
                j++;
                continue;
            }
            if (c == '[')
                depth++;
            else if (c == ']')
                depth--;
            else if (depth == 0 && c == '&' && j + 1 < body.Length && body[j + 1] == '&')
            {
                parts.Add(body[start..j]);
                start = j + 2;
                j++;
            }
        }
        parts.Add(body[start..]);
        if (parts.Count > 1 && body.StartsWith('^'))
            return null; // Java negates the first operand only; not rewritten.
        var expressions = new List<string>();
        foreach (string part in parts)
        {
            if (UnionExpression(part) is not { } expression)
                return null;
            expressions.Add(expression);
        }
        return expressions.Count == 1 ? expressions[0]
            : "(?:" + string.Concat(expressions.Skip(1).Select(e => $"(?={e})")) + expressions[0] + ")";
    }

    /// <summary>A class operand: plain members plus nested classes, as one class or an alternation of classes.</summary>
    private static string? UnionExpression(string part)
    {
        bool negated = part.StartsWith('^');
        string members = negated ? part[1..] : part;
        var plain = new StringBuilder();
        var nested = new List<string>();
        for (int j = 0; j < members.Length; j++)
        {
            char c = members[j];
            if (c == '\\' && j + 1 < members.Length)
            {
                plain.Append(c).Append(members[j + 1]);
                j++;
                continue;
            }
            if (c == '[')
            {
                int close = ClassEnd(members, j);
                if (close < 0)
                    return null;
                string inner = members[(j + 1)..close];
                string? expression = HasClassOperation(inner) ? ClassExpression(inner) : "[" + inner + "]";
                if (expression is null)
                    return null;
                nested.Add(expression);
                j = close;
                continue;
            }
            plain.Append(c);
        }
        if (nested.Count == 0)
            return plain.Length == 0 ? null : $"[{(negated ? "^" : "")}{plain}]";
        if (negated)
            return null; // [^a[b]]: Java's reading differs between versions; not rewritten.
        var alternatives = new List<string>();
        if (plain.Length > 0)
            alternatives.Add($"[{plain}]");
        alternatives.AddRange(nested);
        return alternatives.Count == 1 ? alternatives[0] : "(?:" + string.Join("|", alternatives) + ")";
    }

    /// <summary>
    /// Matches each sample as a whole event with .NET, with .NET using Java's defaults and, when
    /// <paramref name="javaExecutable"/> is given, with java.util.regex.
    /// </summary>
    public static JavaRegexReport Compare(string pattern, IReadOnlyList<string> samples, bool ignoreCase = false,
        bool multiline = false, bool dotAll = false, string? javaExecutable = null, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(pattern);
        ArgumentNullException.ThrowIfNull(samples);
        var used = samples.Take(MaxSamples).Select(s => s.Length > MaxSampleLength ? s[..MaxSampleLength] : s).ToArray();
        var findings = Analyze(pattern, string.Concat(used.Take(20)), ignoreCase);
        var options = RegexOptions.CultureInvariant |
            (ignoreCase ? RegexOptions.IgnoreCase : 0) | (multiline ? RegexOptions.Multiline : 0) | (dotAll ? RegexOptions.Singleline : 0);
        Regex? dotnet = TryCompile(JavaRegexCompat.RewritePossessiveQuantifiers(pattern), options);
        bool legacyBoundary = false;
        IReadOnlyList<(bool Matched, string?[] Groups)>? java = null;
        string? javaStatus = null;
        if (javaExecutable is not null)
        {
            int flags = (ignoreCase ? CaseInsensitive : 0) | (multiline ? Multiline : 0) | (dotAll ? DotAll : 0);
            (java, javaStatus) = RunJava(javaExecutable, pattern, flags, used, cancellation, out legacyBoundary);
        }
        else
        {
            javaStatus = "No Java runtime found (set JAVA_HOME or add java to PATH) — compared against .NET with Java's default semantics only.";
        }

        string? emulatedText = EmulateJavaDefaults(JavaRegexCompat.RewritePossessiveQuantifiers(pattern), dotAll, ignoreCase, legacyBoundary);
        Regex? emulated = emulatedText is null ? null : TryCompile(emulatedText, options);
        if (emulatedText is null)
            findings = [.. findings, new("Note", "Java emulation skipped because the pattern cannot be expressed safely in .NET.", -1)];

        var results = new List<JavaRegexSample>(used.Length);
        for (int i = 0; i < used.Length; i++)
        {
            cancellation.ThrowIfCancellationRequested();
            var (dm, dg) = MatchWhole(dotnet, used[i]);
            (bool, string?[])? em = emulated is null ? null : MatchWhole(emulated, used[i]);
            var jr = java is not null && i < java.Count ? java[i] : ((bool, string?[])?)null;
            results.Add(new(i + 1, used[i], dm, dg, em?.Item1, em?.Item2, jr?.Item1, jr?.Item2));
        }
        return new(findings, results, javaExecutable, javaStatus, emulatedText);
    }

    private static Regex? TryCompile(string pattern, RegexOptions options)
    {
        try
        {
            return new Regex(RegexDebugger.WrapFullEvent(pattern, options), options, MatchTimeout);
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    private static (bool, string?[]) MatchWhole(Regex? regex, string input)
    {
        if (regex is null)
            return (false, []);
        try
        {
            var m = regex.Match(input);
            if (!m.Success)
                return (false, []);
            int[] numbers = regex.GetGroupNumbers().Where(n => n > 0).ToArray();
            return (true, numbers.Select(n => m.Groups[n].Success ? m.Groups[n].Value : null).ToArray());
        }
        catch (RegexMatchTimeoutException)
        {
            return (false, []);
        }
    }

    /// <summary>Plain-text report: findings first, then one line per sample (details for samples that differ).</summary>
    public static string Describe(JavaRegexReport report)
    {
        var sb = new StringBuilder();
        sb.AppendLine(report.HasDifferences
            ? "Differences found between java.util.regex (connector) and .NET (this preview)."
            : "No differences found for this pattern and these samples.");
        if (report.JavaStatus is not null)
            sb.AppendLine(report.JavaStatus);
        sb.AppendLine();
        sb.AppendLine("PATTERN");
        if (report.Findings.Count == 0)
            sb.AppendLine("  No engine-specific constructs.");
        foreach (var f in report.Findings.OrderBy(f => f.Kind switch { "Java error" => 0, ".NET error" => 1, "Differs" => 2, _ => 3 }))
            sb.Append("  [").Append(f.Kind).Append("] ").Append(f.Message)
                .AppendLine(f.Position >= 0 ? $" (position {f.Position + 1})" : "");
        sb.AppendLine();
        sb.AppendLine("SAMPLES · whole-event match, as the connector applies the main regex");
        if (report.Samples.Count == 0)
            sb.AppendLine("  Paste one event per line in Message to compare matches.");
        static string State(bool? matched) => matched switch
        {
            true => "match",
            false => "no match",
            null => "—"
        };
        static string Show(string? v) => v is null ? "(unset)" : "\"" + (v.Length > 80 ? v[..80] + "…" : v) + "\"";
        foreach (var s in report.Samples)
        {
            string head = $"  Line {s.Line}: {(s.Differs ? "DIFFERS" : "same")} · .NET {State(s.DotNetMatched)}";
            if (s.EmulatedMatched is not null)
                head += $" · .NET with Java defaults {State(s.EmulatedMatched)}";
            if (s.JavaMatched is not null)
                head += $" · Java {State(s.JavaMatched)}";
            sb.AppendLine(head);
            var other = s.JavaGroups ?? s.EmulatedGroups;
            bool? otherMatched = s.JavaGroups is not null ? s.JavaMatched : s.EmulatedMatched;
            // Group values only differ meaningfully when both engines matched the event.
            if (!s.Differs || !s.DotNetMatched || otherMatched != true)
                continue;
            string otherName = s.JavaGroups is not null ? "Java" : "Java defaults";
            int count = Math.Max(s.DotNetGroups.Count, other?.Count ?? 0);
            for (int g = 0; g < count; g++)
            {
                string? a = g < s.DotNetGroups.Count ? s.DotNetGroups[g] : null;
                string? b = other is not null && g < other.Count ? other[g] : null;
                if (!string.Equals(a, b, StringComparison.Ordinal))
                    sb.AppendLine($"      group {g + 1}: .NET {Show(a)} · {otherName} {Show(b)}");
            }
        }
        return sb.ToString();
    }

    /// <summary>The java executable from JAVA_HOME, then PATH, or null.</summary>
    public static string? FindJava()
    {
        string exe = OperatingSystem.IsWindows() ? "java.exe" : "java";
        string? home = Environment.GetEnvironmentVariable("JAVA_HOME");
        if (!string.IsNullOrWhiteSpace(home))
        {
            string candidate = Path.Combine(home.Trim('"'), "bin", exe);
            if (File.Exists(candidate))
                return candidate;
        }
        foreach (string dir in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            try
            {
                string candidate = Path.Combine(dir.Trim('"'), exe);
                if (File.Exists(candidate))
                    return candidate;
            }
            catch (ArgumentException) { }
        }
        return null;
    }

    internal const string ProbeSource = """
        import java.io.*;
        import java.nio.charset.StandardCharsets;
        import java.util.Base64;
        import java.util.regex.*;

        public class RegexProbe {
            public static void main(String[] args) throws Exception {
                BufferedReader in = new BufferedReader(new InputStreamReader(System.in, StandardCharsets.UTF_8));
                PrintStream out = new PrintStream(new FileOutputStream(FileDescriptor.out), true, "UTF-8");
                Base64.Decoder dec = Base64.getDecoder();
                Base64.Encoder enc = Base64.getEncoder();
                String pattern = new String(dec.decode(in.readLine()), StandardCharsets.UTF_8);
                int flags = Integer.parseInt(in.readLine().trim());
                Pattern p;
                try {
                    p = Pattern.compile(pattern, flags);
                } catch (PatternSyntaxException ex) {
                    out.println("ERROR\t" + enc.encodeToString(ex.getMessage().getBytes(StandardCharsets.UTF_8)));
                    return;
                }
                // Detect the runtime's boundary behavior, including backports.
                out.println(Pattern.matches("a\\b.", "a\u00e9") ? "OK" : "OK_LEGACY");
                String line;
                while ((line = in.readLine()) != null) {
                    Matcher m = p.matcher(new String(dec.decode(line), StandardCharsets.UTF_8));
                    StringBuilder sb = new StringBuilder();
                    if (m.matches()) {
                        sb.append('M');
                        for (int g = 1; g <= m.groupCount(); g++) {
                            String v = m.group(g);
                            sb.append('\t').append(v == null ? "-" : "+" + enc.encodeToString(v.getBytes(StandardCharsets.UTF_8)));
                        }
                    } else {
                        sb.append('N');
                    }
                    out.println(sb);
                }
            }
        }
        """;

    /// <summary>Runs <see cref="ProbeSource"/> with java (source-file mode, Java 11+) and parses its line protocol.</summary>
    internal static (IReadOnlyList<(bool Matched, string?[] Groups)>? Results, string Status) RunJava(string javaExecutable,
        string pattern, int flags, IReadOnlyList<string> samples, CancellationToken cancellation, out bool legacyBoundary)
    {
        legacyBoundary = false;
        string dir = Path.Combine(Path.GetTempPath(), "parser-designer-java-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(dir);
            string probe = Path.Combine(dir, "RegexProbe.java");
            File.WriteAllText(probe, ProbeSource, new UTF8Encoding(false));
            var start = new ProcessStartInfo(javaExecutable)
            {
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8,
                WorkingDirectory = dir
            };
            start.ArgumentList.Add("-Dfile.encoding=UTF-8");
            start.ArgumentList.Add(probe);
            using var process = Process.Start(start) ?? throw new InvalidOperationException("java did not start.");
            using var registration = cancellation.Register(() =>
            {
                try
                {
                    process.Kill(entireProcessTree: true);
                }
                catch (InvalidOperationException) { }
            });
            var stdout = process.StandardOutput.ReadToEndAsync(cancellation);
            var stderr = process.StandardError.ReadToEndAsync(cancellation);
            var input = new StringBuilder();
            input.Append(Convert.ToBase64String(Encoding.UTF8.GetBytes(pattern))).Append('\n').Append(flags).Append('\n');
            foreach (string sample in samples)
                input.Append(Convert.ToBase64String(Encoding.UTF8.GetBytes(sample))).Append('\n');
            process.StandardInput.Write(input.ToString());
            process.StandardInput.Close();
            if (!process.WaitForExit(30_000))
            {
                process.Kill(entireProcessTree: true);
                return (null, "Java did not finish within 30 seconds.");
            }
            cancellation.ThrowIfCancellationRequested();
            string[] lines = stdout.GetAwaiter().GetResult().Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(l => l.TrimEnd('\r')).ToArray();
            if (lines.Length == 0)
            {
                string error = stderr.GetAwaiter().GetResult().Trim();
                return (null, "Java produced no result" + (error.Length > 0 ? ": " + error.Split('\n')[0].Trim() : ". Java 11 or later is required."));
            }
            if (lines[0].StartsWith("ERROR\t", StringComparison.Ordinal))
                return ([], "Java cannot compile the pattern: " + Encoding.UTF8.GetString(Convert.FromBase64String(lines[0][6..])));
            if (lines[0] is not ("OK" or "OK_LEGACY") || lines.Length != samples.Count + 1)
                return (null, "Java returned an incomplete or invalid comparison.");
            legacyBoundary = lines[0] == "OK_LEGACY";
            var results = new List<(bool, string?[])>(samples.Count);
            foreach (string line in lines.Skip(1))
            {
                string[] parts = line.Split('\t');
                results.Add(parts[0] == "M"
                    ? (true, parts.Skip(1).Select(p => p == "-" ? null : Encoding.UTF8.GetString(Convert.FromBase64String(p[1..]))).ToArray())
                    : (false, []));
            }
            return (results, $"Compared with java.util.regex ({javaExecutable}).");
        }
        catch (Exception ex) when (ex is IOException or InvalidOperationException or System.ComponentModel.Win32Exception or FormatException or UnauthorizedAccessException)
        {
            return (null, "Java comparison failed: " + ex.Message);
        }
        finally
        {
            try
            {
                Directory.Delete(dir, true);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}
