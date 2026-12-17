namespace ParserCore;

/// <summary>
/// Aggregates event previews from a batch run into parser quality hints: declared tokens that never
/// receive a value, how many unmapped additional-data fields each event carries, and String token values longer
/// than the destination limit (<see cref="TokenLengthLimit"/>).
/// Not thread-safe: call <see cref="Add"/> from one thread.
/// </summary>
public sealed class ParserCoverage
{
    private readonly string[] declared;
    private readonly HashSet<string> filled = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> additionalKeys = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> types = new(StringComparer.Ordinal);
    private readonly Dictionary<string, (int Events, int Longest)> oversized = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> nameRepeats = new(StringComparer.Ordinal);
    private long additionalFields;

    /// <summary>Tokens without types; every token is checked as String.</summary>
    public ParserCoverage(IEnumerable<string> declaredTokens) => declared = declaredTokens.Distinct(StringComparer.Ordinal).ToArray();

    /// <summary>Tokens with their token[n].type, for example <see cref="EventPipelineSession.TokenTypes"/>.</summary>
    public ParserCoverage(IEnumerable<(string Name, string Type)> declaredTokens)
    {
        var list = declaredTokens.DistinctBy(t => t.Name, StringComparer.Ordinal).ToArray();
        declared = list.Select(t => t.Name).ToArray();
        foreach (var (name, type) in list)
            types[name] = type;
    }

    /// <summary>Events whose tokens were extracted (the parser matched).</summary>
    public int ParsedEvents
    {
        get; private set;
    }

    public IReadOnlyList<string> DeclaredTokens => declared;

    /// <summary>Declared tokens that stayed empty in every parsed event, in declaration order.</summary>
    public IReadOnlyList<string> UnfilledTokens => declared.Where(t => !filled.Contains(t)).ToArray();

    /// <summary>Average number of additional-data fields per parsed event.</summary>
    public double AverageAdditionalData => ParsedEvents == 0 ? 0 : (double)additionalFields / ParsedEvents;

    /// <summary>Additional-data keys ordered by how many events carried them.</summary>
    public IReadOnlyList<(string Key, int Events)> AdditionalDataKeys =>
        additionalKeys.OrderByDescending(p => p.Value).ThenBy(p => p.Key, StringComparer.Ordinal).Select(p => (p.Key, p.Value)).ToArray();

    /// <summary>Events with at least one String token value over <see cref="TokenLengthLimit.StringLimit"/> characters.</summary>
    public int OversizedEvents
    {
        get; private set;
    }

    /// <summary>Events whose event.name repeats an address, host, user, file or URL field (<see cref="EventNameCheck"/>).</summary>
    public int NameRepeatEvents
    {
        get; private set;
    }

    /// <summary>The fields event.name repeated, with the number of events.</summary>
    public IReadOnlyList<(string Field, int Events)> NameRepeats =>
        nameRepeats.OrderByDescending(p => p.Value).ThenBy(p => p.Key, StringComparer.Ordinal).Select(p => (p.Key, p.Value)).ToArray();

    /// <summary>Tokens that exceeded the String limit, with the number of events and the longest value.</summary>
    public IReadOnlyList<(string Token, int Events, int Longest)> OversizedTokens =>
        oversized.OrderByDescending(p => p.Value.Events).ThenBy(p => p.Key, StringComparer.Ordinal).Select(p => (p.Key, p.Value.Events, p.Value.Longest)).ToArray();

    /// <summary>Adds one event; returns the tokens of this event whose value exceeds the String limit, with their lengths.</summary>
    public IReadOnlyList<(string Token, int Length)> Add(EventPreview preview)
    {
        ArgumentNullException.ThrowIfNull(preview);
        bool parsed = false;
        var tooLong = new List<(string Token, int Length)>();
        foreach (var write in preview.Trace)
        {
            if (write.Stage == "Token conversion")
            {
                parsed = true;
                if (!string.IsNullOrEmpty(write.Before))
                    filled.Add(write.Field);
                if (TokenLengthLimit.Exceeds(types.GetValueOrDefault(write.Field), write.Before))
                {
                    int length = write.Before!.Length;
                    tooLong.Add((write.Field, length));
                    var (events, longest) = oversized.GetValueOrDefault(write.Field);
                    oversized[write.Field] = (events + 1, Math.Max(longest, length));
                }
            }
            else if (write.Stage.EndsWith("additional data", StringComparison.Ordinal))
            {
                parsed = true;
                additionalFields++;
                additionalKeys[write.Field] = additionalKeys.GetValueOrDefault(write.Field) + 1;
            }
        }
        if (parsed)
        {
            ParsedEvents++;
            var repeated = EventNameCheck.RepeatedFields(preview.Fields);
            if (repeated.Count > 0)
                NameRepeatEvents++;
            foreach (string field in repeated)
                nameRepeats[field] = nameRepeats.GetValueOrDefault(field) + 1;
        }
        if (tooLong.Count > 0)
            OversizedEvents++;
        return tooLong;
    }

    /// <summary>Short, human-readable hints; empty when nothing stands out.</summary>
    public IReadOnlyList<string> Hints(int maxNames = 8)
    {
        var hints = new List<string>();
        if (ParsedEvents == 0)
            return hints;
        var unfilled = UnfilledTokens;
        if (unfilled.Count > 0)
            hints.Add($"{unfilled.Count} of {declared.Length} tokens never received a value in {ParsedEvents:N0} parsed events: {List(unfilled, maxNames)}");
        if (OversizedEvents > 0)
        {
            hints.Add($"{TokenLengthLimit.Count(OversizedEvents)} {(OversizedEvents == 1 ? "event has" : "events have")} String token values over " +
                $"{TokenLengthLimit.Count(TokenLengthLimit.StringLimit)} characters, the ArcSight ESM and Logger destination limit: " +
                List(OversizedTokens.Select(t => $"{t.Token} ({TokenLengthLimit.Count(t.Events)} {(t.Events == 1 ? "event" : "events")}, longest {TokenLengthLimit.Count(t.Longest)})").ToArray(), maxNames));
        }
        if (NameRepeatEvents > 0)
        {
            hints.Add($"event.name repeats other fields in {NameRepeatEvents:N0} of {ParsedEvents:N0} events: " +
                $"{List(NameRepeats.Select(r => $"{r.Field} ({r.Events:N0})").ToArray(), maxNames)}. The CEF standard asks for a name that " +
                "describes the kind of event; keep variable values such as addresses and user names in their own fields.");
        }
        if (additionalFields > 0)
        {
            hints.Add($"additionaldata.enabled adds {AverageAdditionalData:0.#} unmapped fields per event ({additionalKeys.Count} distinct keys, e.g. " +
                $"{List(AdditionalDataKeys.Select(k => k.Key).ToArray(), Math.Min(maxNames, 5))}). Map the useful ones to tokens or set additionaldata.enabled=false.");
        }
        return hints;
    }

    private static string List(IReadOnlyList<string> names, int max) =>
        string.Join(", ", names.Take(max)) + (names.Count > max ? $", … (+{names.Count - max} more)" : "");
}
