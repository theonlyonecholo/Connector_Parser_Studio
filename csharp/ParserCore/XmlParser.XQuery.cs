using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace ParserCore;

/// <summary>A named hop node of an XQuery parser: hop.node[n].name and hop.node[n].expression.</summary>
public sealed record XQueryHop(int Index, string Name, string Expression);

/// <summary>An extraevent[n] entry: another XQuery parser file run on the same XML document.</summary>
public sealed record XQueryExtraEvent(int Index, string Name, string FileName);

/// <summary>
/// The XQuery parser mode (*.xqueryparser.properties). The connector evaluates XQuery; this preview evaluates the
/// same expressions as XPath 1.0 with variables, after a few XQuery-to-XPath rewrites (value comparisons such as
/// eq and ne, the fn: prefix, comma sequences as unions) and a small set of XQuery functions. FLWOR (for, let),
/// if/then/else and sequence constructors are not evaluated: they are reported instead.
/// </summary>
public sealed partial class XmlParserEvaluator
{
    /// <summary>The trigger key of XQuery parsers.</summary>
    public const string XQueryTriggerKey = "trigger.node.expression";

    private readonly XQuerySettings? xquery;

    /// <summary>True for XQuery parsers (trigger.node.expression with token[n].expression).</summary>
    public bool UsesXQuery
    {
        get;
    }

    /// <summary>Hop nodes of an XQuery parser, in declaration order.</summary>
    public IReadOnlyList<XQueryHop> Hops => xquery?.Hops ?? [];

    /// <summary>extraevent[n] entries of an XQuery parser.</summary>
    public IReadOnlyList<XQueryExtraEvent> ExtraEvents => xquery?.ExtraEvents ?? [];

    private sealed record XQuerySettings(XQueryHop[] Hops, string[] RootNames, string TriggerVariable, string?[] TokenNodes,
        XQueryExtraEvent[] ExtraEvents, HashSet<int> TriggerChain);

    /// <summary>True when <paramref name="document"/> is an XQuery parser (it has trigger.node.expression).</summary>
    public static bool IsXQuery(PropertiesDocument document) =>
        document.Get(XQueryTriggerKey).Trim().Length > 0;

    private static XQuerySettings ReadXQuery(PropertiesDocument document, StructuredTokenDefinition[] tokens, List<string> warnings)
    {
        int hopCount = EventPipeline.Count(document, "hop.node.count", 200);
        var hops = new List<XQueryHop>();
        for (int i = 0; i < Math.Max(hopCount, 200); i++)
        {
            string name = document.Get($"hop.node[{i}].name").Trim();
            string expression = document.Get($"hop.node[{i}].expression").Trim();
            if (i >= hopCount && name.Length == 0 && expression.Length == 0)
                break;
            if (name.Length == 0 || expression.Length == 0)
            {
                warnings.Add($"hop.node[{i}] needs both a name and an expression; it is ignored.");
                continue;
            }
            hops.Add(new(i, name, expression));
        }
        if (hopCount > 0 && hops.Count != hopCount)
            warnings.Add($"hop.node.count is {hopCount}, but {hops.Count} hop node(s) are defined.");

        string[] rootNames = document.Get("root.nodes").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (rootNames.Length > 1)
            warnings.Add($"root.nodes names {rootNames.Length} documents ({string.Join(", ", rootNames)}); the preview has one XML document and binds it to ${rootNames[0]}. ${string.Join(", $", rootNames[1..])} stay empty.");

        string trigger = ReadTrigger(document);
        string triggerVariable = document.Get("trigger.node.name").Trim();
        if (triggerVariable.Length == 0)
            triggerVariable = LastStepName(trigger);

        var extra = new List<XQueryExtraEvent>();
        int extraCount = EventPipeline.Count(document, "extraevent.count", 50);
        for (int i = 0; i < Math.Max(extraCount, 50); i++)
        {
            string file = document.Get($"extraevent[{i}].filename").Trim();
            if (file.Length == 0)
            {
                if (i >= extraCount)
                    break;
                continue;
            }
            extra.Add(new(i, document.Get($"extraevent[{i}].name").Trim(), file));
        }

        var known = new HashSet<string>(hops.Select(h => h.Name), StringComparer.Ordinal) { "root" };
        known.UnionWith(rootNames);
        if (triggerVariable.Length > 0)
            known.Add(triggerVariable);
        var nodes = new string?[tokens.Length];
        for (int t = 0; t < tokens.Length; t++)
        {
            string node = document.Get($"token[{tokens[t].Index}].node").Trim();
            nodes[t] = node.Length == 0 || node == "." ? null : node;
            if (nodes[t] is { } n && !known.Contains(n))
                warnings.Add($"token[{tokens[t].Index}].node '{n}' is not a hop node, root node or the trigger node; the token is not extracted.");
        }

        // Hops the trigger depends on (directly or through other hops) are iterated like nested loops;
        // the others are resolved per event.
        var byName = hops.ToDictionary(h => h.Name, h => h.Index, StringComparer.Ordinal);
        var chain = new HashSet<int>();
        var pending = new Stack<string>(Variables(trigger));
        while (pending.Count > 0)
        {
            if (byName.TryGetValue(pending.Pop(), out int index) && chain.Add(index))
                foreach (string v in Variables(hops.First(h => h.Index == index).Expression))
                    pending.Push(v);
        }
        return new(hops.ToArray(), rootNames, triggerVariable, nodes, extra.ToArray(), chain);
    }

    private static IEnumerable<string> Variables(string expression) =>
        Regex.Matches(expression, @"\$([A-Za-z_][\w.-]*)", RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100))
            .Select(m => m.Groups[1].Value).Distinct(StringComparer.Ordinal);

    /// <summary>The element name of the last step of a path (//sd:evIdsAlert gives evIdsAlert), or "".</summary>
    private static string LastStepName(string expression)
    {
        string last = TopLevelSplit(expression, ',').Last();
        var m = Regex.Match(last, @"(?:^|/)(?:[A-Za-z_][\w.-]*:)?([A-Za-z_][\w.-]*)\s*(?:\[.*\])?\s*$", RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100));
        return m.Success && !last.TrimEnd().EndsWith(')') ? m.Groups[1].Value : "";
    }

    private StructuredEvaluationResult EvaluateXQuery(XQuerySettings settings, XDocument doc, string input, int[] lineOffsets,
        CancellationToken cancellation)
    {
        var context = new XQueryContext(namespaces.Where(n => n.Key != "default"));
        var problems = new List<string>();
        var compiled = new Dictionary<string, XPathExpression?>(StringComparer.Ordinal);
        XPathExpression? Compile(string expression, string where)
        {
            if (compiled.TryGetValue(expression, out var cached))
                return cached;
            XPathExpression? result = null;
            try
            {
                result = XPathExpression.Compile(TranslateXQuery(expression));
                result.SetContext(context);
            }
            catch (XPathException ex)
            {
                problems.Add($"{where}: not evaluated in the preview (XQuery-only syntax or invalid path: {ex.Message.Split('\n')[0].Trim()})");
            }
            compiled[expression] = result;
            return result;
        }
        List<XObject> Select(string expression, string where, XObject contextNode, Dictionary<string, XObject?> variables)
        {
            var expr = Compile(expression, where);
            if (expr is null)
                return [];
            context.Variables = variables;
            try
            {
                return Nodes(Navigator(contextNode).Evaluate(expr)).Take(StructuredParserHelpers.MaxEventsPerDocument).ToList();
            }
            catch (XPathException ex)
            {
                problems.Add($"{where}: {ex.Message.Split('\n')[0].Trim()}");
                return [];
            }
        }

        var roots = new Dictionary<string, XObject?>(StringComparer.Ordinal) { ["root"] = doc };
        for (int i = 0; i < settings.RootNames.Length; i++)
            roots[settings.RootNames[i]] = i == 0 ? doc : null;

        // Hops the trigger depends on: nested iteration, in declaration order.
        var bindings = new List<Dictionary<string, XObject?>> { roots };
        foreach (var hop in settings.Hops.Where(h => settings.TriggerChain.Contains(h.Index)))
        {
            cancellation.ThrowIfCancellationRequested();
            var next = new List<Dictionary<string, XObject?>>();
            foreach (var binding in bindings)
                foreach (var node in Select(hop.Expression, $"hop.node[{hop.Index}]", doc, binding))
                {
                    if (next.Count >= StructuredParserHelpers.MaxEventsPerDocument)
                        break;
                    next.Add(new(binding, StringComparer.Ordinal)
                    {
                        [hop.Name] = node
                    });
                }
            bindings = next;
        }

        string trigger = triggerLocation;
        bool relativeTrigger = !trigger.StartsWith('/') && !trigger.StartsWith('$') && !trigger.StartsWith('.');
        var events = new List<(XObject Node, Dictionary<string, XObject?> Binding)>();
        var seen = new HashSet<XObject>();
        foreach (var binding in bindings)
        {
            cancellation.ThrowIfCancellationRequested();
            var found = Select(trigger, XQueryTriggerKey, doc, binding);
            // A relative trigger (Event, Events/Event) is read from the document node; when the
            // document element is a wrapper, it is also tried from the document element.
            if (found.Count == 0 && relativeTrigger && doc.Root is not null)
                found = Select(trigger, XQueryTriggerKey, doc.Root, binding);
            foreach (var node in found)
                if (events.Count < StructuredParserHelpers.MaxEventsPerDocument && seen.Add(node))
                    events.Add((node, binding));
        }

        if (events.Count == 0)
        {
            string hint = problems.Count > 0 ? " " + problems[0] + "."
                : doc.Root!.GetDefaultNamespace() != XNamespace.None && !namespaces.ContainsKey("default")
                    ? $" The XML declares the default namespace {doc.Root.GetDefaultNamespace().NamespaceName}; add namespace[n].prefix=default with that URI."
                    : "";
            string message = $"XQuery trigger '{trigger}' matched no nodes.{hint}";
            return new(false, message, [], message);
        }

        var results = new List<StructuredEventResult>(events.Count);
        for (int e = 0; e < events.Count; e++)
        {
            cancellation.ThrowIfCancellationRequested();
            var (eventNode, binding) = events[e];
            var variables = new Dictionary<string, XObject?>(binding, StringComparer.Ordinal);
            if (settings.TriggerVariable.Length > 0)
                variables[settings.TriggerVariable] = eventNode;
            if (eventNode is XElement named && !variables.ContainsKey(named.Name.LocalName))
                variables[named.Name.LocalName] = eventNode;
            // Hops the trigger does not depend on: the match that contains the event, else the first match.
            foreach (var hop in settings.Hops.Where(h => !settings.TriggerChain.Contains(h.Index)))
            {
                var matches = Select(hop.Expression, $"hop.node[{hop.Index}]", doc, variables);
                variables[hop.Name] = matches.FirstOrDefault(m => m is XNode n && (n == eventNode || (eventNode is XNode en && en.Ancestors().Contains(n))))
                    ?? matches.FirstOrDefault();
            }

            var extracted = new List<StructuredExtractedToken>(tokens.Length);
            var mappedKeys = new HashSet<string>(StringComparer.Ordinal);
            for (int t = 0; t < tokens.Length; t++)
            {
                var token = tokens[t];
                XObject? contextNode = settings.TokenNodes[t] is { } nodeName ? variables.GetValueOrDefault(nodeName) : eventNode;
                if (contextNode is null || Compile(token.Selector, $"token[{token.Index}].expression") is not { } expr)
                {
                    extracted.Add(new(token.Index, token.Name, token.Selector, false, null, -1, 0));
                    continue;
                }
                context.Variables = variables;
                object result;
                try
                {
                    result = Navigator(contextNode).Evaluate(expr);
                }
                catch (XPathException ex)
                {
                    problems.Add($"token[{token.Index}].expression: {ex.Message.Split('\n')[0].Trim()}");
                    extracted.Add(new(token.Index, token.Name, token.Selector, false, null, -1, 0));
                    continue;
                }
                if (TryXQueryValue(result, input, lineOffsets, out string? value, out int index, out int length, out string? key))
                {
                    if (key is not null && settings.TokenNodes[t] is null)
                        mappedKeys.Add(key);
                    extracted.Add(new(token.Index, token.Name, token.Selector, true, value, index, length));
                }
                else
                {
                    extracted.Add(new(token.Index, token.Name, token.Selector, false, null, -1, 0));
                }
            }
            var additional = new Dictionary<string, string?>(StringComparer.Ordinal);
            if (additionalDataEnabled && eventNode is XElement element)
                CollectAdditional(element, "", mappedKeys, additional, cancellation);
            string route = events.Count == 1 ? trigger : $"{trigger}[{e + 1}]";
            results.Add(new(e, route, extracted, additional));
        }

        int matched = results[0].Tokens.Count(t => t.Found);
        string status = results.Count == 1
            ? $"XQuery matched · {matched}/{tokens.Length} tokens extracted at {trigger}."
            : $"XQuery matched · {results.Count} triggered events at {trigger}; event 1 extracted {matched}/{tokens.Length} tokens.";
        var notes = problems.Distinct(StringComparer.Ordinal).Take(5).ToArray();
        if (notes.Length > 0)
            status += " " + string.Join(" ", notes.Select(n => n.EndsWith('.') ? n : n + "."));
        return new(true, status, results);
    }

    /// <summary>
    /// Leaves under the first event of an XQuery parser, with paths relative to the trigger node (as token[n].expression
    /// expects). Empty when the trigger matches nothing.
    /// </summary>
    public IReadOnlyList<StructuredLeaf> InspectEventLeaves(string xml, CancellationToken cancellation = default)
    {
        if (!UsesXQuery)
            return InspectLeaves(xml, triggerLocation, cancellation);
        if (string.IsNullOrWhiteSpace(xml) || xml.Length > StructuredParserHelpers.MaxInputLength)
            return [];
        var doc = ParseSecureXml(xml);
        if (doc.Root is null)
            return [];
        RemoveDefaultNamespace(doc, namespaces);
        var context = new XQueryContext(namespaces.Where(n => n.Key != "default"))
        {
            Variables = new(StringComparer.Ordinal) { ["root"] = doc }
        };
        foreach (string root in xquery!.RootNames.Take(1))
            context.Variables[root] = doc;
        // Bind every hop to its first match so that $hop triggers resolve.
        foreach (var hop in xquery.Hops)
        {
            try
            {
                var expr = XPathExpression.Compile(TranslateXQuery(hop.Expression));
                expr.SetContext(context);
                context.Variables[hop.Name] = Nodes(doc.CreateNavigator().Evaluate(expr)).FirstOrDefault();
            }
            catch (XPathException)
            {
                context.Variables[hop.Name] = null;
            }
        }
        XElement? target;
        try
        {
            var trigger = XPathExpression.Compile(TranslateXQuery(triggerLocation));
            trigger.SetContext(context);
            target = Nodes(doc.CreateNavigator().Evaluate(trigger)).OfType<XElement>().FirstOrDefault();
            if (target is null && doc.Root is not null)
                target = Nodes(doc.Root.CreateNavigator().Evaluate(trigger)).OfType<XElement>().FirstOrDefault();
        }
        catch (XPathException)
        {
            return [];
        }
        if (target is null)
            return [];
        var leaves = new List<StructuredLeaf>();
        CollectLeaves(target, "", xml, BuildLineOffsets(xml), leaves, cancellation);
        return leaves.Select(l => l with { Selector = l.Selector.TrimStart('/') }).ToArray();
    }

    /// <summary>
    /// Applies namespace[n].prefix=default: elements in that namespace are matched by unprefixed names, as the
    /// connector does when it declares the namespace as the default element namespace.
    /// </summary>
    private static void RemoveDefaultNamespace(XDocument doc, Dictionary<string, string> configured)
    {
        if (!configured.TryGetValue("default", out string? uri) || doc.Root is null)
            return;
        XNamespace ns = uri;
        foreach (var element in doc.Root.DescendantsAndSelf().Where(e => e.Name.Namespace == ns).ToList())
            element.Name = XNamespace.None + element.Name.LocalName;
    }

    private static XPathNavigator Navigator(XObject node)
    {
        if (node is XNode n)
            return n.CreateNavigator();
        if (node is XAttribute { Parent: { } parent } attribute)
        {
            var nav = parent.CreateNavigator();
            nav.MoveToAttribute(attribute.Name.LocalName, attribute.Name.NamespaceName);
            return nav;
        }
        throw new XPathException("Unsupported context node.");
    }

    private static IEnumerable<XObject> Nodes(object result)
    {
        if (result is not XPathNodeIterator iterator)
            yield break;
        while (iterator.MoveNext())
            if (iterator.Current?.UnderlyingObject is XObject node)
                yield return node;
    }

    private static bool TryXQueryValue(object result, string rawXml, int[] lineOffsets, out string? value, out int index, out int length, out string? key)
    {
        value = null;
        index = -1;
        length = 0;
        key = null;
        switch (result)
        {
            case XPathNodeIterator iterator:
                if (!iterator.MoveNext() || iterator.Current is null)
                    return false;
                value = iterator.Current.Value;
                if (iterator.Current.UnderlyingObject is XObject node)
                {
                    (index, length) = FindNodeSpan(node, value, rawXml, lineOffsets);
                    key = node switch
                    {
                        XAttribute a => "@" + a.Name.LocalName,
                        XElement el => el.Name.LocalName,
                        _ => null
                    };
                }
                return true;
            case string s:
                value = s;
                return true;
            case double d:
                value = double.IsNaN(d) ? "" : d.ToString(CultureInfo.InvariantCulture);
                return value.Length > 0;
            case bool b:
                value = b ? "true" : "false";
                return true;
            default:
                return false;
        }
    }

    /// <summary>
    /// Rewrites the XQuery that connector parsers commonly use into XPath 1.0: value comparisons (eq ne lt le gt ge)
    /// become general comparisons, the fn: prefix is dropped, and top-level commas (sequences) become unions.
    /// </summary>
    internal static string TranslateXQuery(string expression)
    {
        string text = Regex.Replace(expression.Trim(), @"\bfn:(?=[A-Za-z-]+\s*\()", "", RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100));
        var sb = new StringBuilder(text.Length + 8);
        char quote = '\0';
        int depth = 0;
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (quote != '\0')
            {
                if (c == quote)
                    quote = '\0';
                sb.Append(c);
                continue;
            }
            switch (c)
            {
                case '"' or '\'':
                    quote = c;
                    break;
                case '(' or '[':
                    depth++;
                    break;
                case ')' or ']':
                    depth--;
                    break;
                case ',' when depth == 0:
                    sb.Append(" | ");
                    continue;
                case ' ' when i + 3 < text.Length && text[i + 3] == ' ':
                    string op = text.Substring(i + 1, 2) switch
                    {
                        "eq" => "=",
                        "ne" => "!=",
                        "lt" => "<",
                        "le" => "<=",
                        "gt" => ">",
                        "ge" => ">=",
                        _ => ""
                    };
                    if (op.Length > 0)
                    {
                        sb.Append(' ').Append(op);
                        i += 2;
                        continue;
                    }
                    break;
            }
            sb.Append(c);
        }
        return sb.ToString();
    }

    private static IEnumerable<string> TopLevelSplit(string text, char separator)
    {
        int depth = 0, start = 0;
        char quote = '\0';
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (quote != '\0')
            {
                if (c == quote)
                    quote = '\0';
            }
            else if (c is '"' or '\'')
                quote = c;
            else if (c is '(' or '[')
                depth++;
            else if (c is ')' or ']')
                depth--;
            else if (c == separator && depth == 0)
            {
                yield return text[start..i].Trim();
                start = i + 1;
            }
        }
        yield return text[start..].Trim();
    }

    /// <summary>Variables ($root, root.nodes, hop and trigger names) and the XQuery functions the preview evaluates.</summary>
    private sealed class XQueryContext : XsltContext
    {
        private static readonly XPathNodeIterator Empty = new XDocument().CreateNavigator().Select("/*");

        public XQueryContext(IEnumerable<KeyValuePair<string, string>> namespaces) : base(new NameTable())
        {
            foreach (var (prefix, uri) in namespaces)
                AddNamespace(prefix, uri);
        }

        public Dictionary<string, XObject?> Variables { get; set; } = new(StringComparer.Ordinal);

        public override bool Whitespace => true;

        public override bool PreserveWhitespace(XPathNavigator node) => true;

        public override int CompareDocument(string baseUri, string nextbaseUri) => string.CompareOrdinal(baseUri, nextbaseUri);

        public override IXsltContextVariable ResolveVariable(string prefix, string name) => new Variable(name);

        public override IXsltContextFunction ResolveFunction(string prefix, string name, XPathResultType[] argTypes) => name switch
        {
            "exists" => new Function(1, 1, XPathResultType.Boolean, a => Nodes(a[0]).Any()),
            "empty" => new Function(1, 1, XPathResultType.Boolean, a => !Nodes(a[0]).Any()),
            "lower-case" => new Function(1, 1, XPathResultType.String, a => Text(a[0]).ToLowerInvariant()),
            "upper-case" => new Function(1, 1, XPathResultType.String, a => Text(a[0]).ToUpperInvariant()),
            "ends-with" => new Function(2, 2, XPathResultType.Boolean, a => Text(a[0]).EndsWith(Text(a[1]), StringComparison.Ordinal)),
            "string-join" => new Function(1, 2, XPathResultType.String, a => string.Join(a.Length > 1 ? Text(a[1]) : "", Strings(a[0]))),
            "matches" => new Function(2, 3, XPathResultType.Boolean, a => Regex.IsMatch(Text(a[0]), Text(a[1]), Flags(a, 2), TimeSpan.FromMilliseconds(250))),
            "replace" => new Function(3, 4, XPathResultType.String, a => Regex.Replace(Text(a[0]), Text(a[1]), Text(a[2]), Flags(a, 3), TimeSpan.FromMilliseconds(250))),
            "data" or "string" => new Function(1, 1, XPathResultType.String, a => Text(a[0])),
            _ => throw new XPathException($"Function {(prefix.Length > 0 ? prefix + ":" : "")}{name}() is not evaluated in the preview.")
        };

        private static RegexOptions Flags(object[] args, int index) =>
            RegexOptions.CultureInvariant | (args.Length > index && Text(args[index]).Contains('i') ? RegexOptions.IgnoreCase : 0);

        private static IEnumerable<XPathNavigator> Nodes(object value)
        {
            if (value is not XPathNodeIterator iterator)
                yield break;
            var clone = iterator.Clone();
            while (clone.MoveNext())
                yield return clone.Current!;
        }

        private static IEnumerable<string> Strings(object value) =>
            value is XPathNodeIterator ? Nodes(value).Select(n => n.Value) : [Text(value)];

        private static string Text(object value) => value switch
        {
            XPathNodeIterator => Nodes(value).Select(n => n.Value).FirstOrDefault() ?? "",
            XPathNavigator nav => nav.Value,
            double d => d.ToString(CultureInfo.InvariantCulture),
            bool b => b ? "true" : "false",
            _ => value?.ToString() ?? ""
        };

        private sealed class Variable(string name) : IXsltContextVariable
        {
            public bool IsLocal => false;
            public bool IsParam => false;
            public XPathResultType VariableType => XPathResultType.NodeSet;

            public object Evaluate(XsltContext xsltContext)
            {
                var variables = ((XQueryContext)xsltContext).Variables;
                if (!variables.TryGetValue(name, out var node) || node is null)
                    return Empty.Clone();
                return Navigator(node).Select(".");
            }
        }

        private sealed class Function(int min, int max, XPathResultType returns, Func<object[], object> body) : IXsltContextFunction
        {
            public int Minargs => min;
            public int Maxargs => max;
            public XPathResultType ReturnType => returns;
            public XPathResultType[] ArgTypes => Enumerable.Repeat(XPathResultType.Any, max).ToArray();
            public object Invoke(XsltContext xsltContext, object[] args, XPathNavigator docContext) => body(args);
        }
    }
}
