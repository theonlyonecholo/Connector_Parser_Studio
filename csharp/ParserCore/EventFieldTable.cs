namespace ParserCore;

/// <summary>One final event field: its value, the stage that last wrote it and the schema check.</summary>
/// <param name="Check">Schema findings joined by "; ", or "" when the value passes.</param>
/// <param name="Severity">"Error", "Warning" or "" for the worst finding.</param>
/// <param name="History">Every trace entry for the field, in pipeline order (the before/after history); empty when none.</param>
public sealed record EventFieldRow(string Field, string? Value, string SetBy, string Check, string Severity, IReadOnlyList<EventWrite>? History = null)
{
    /// <summary>Number of stages that changed the value (writes whose value differs from the one before).</summary>
    public int Changes => History?.Count(w => !string.Equals(w.Before, w.After, StringComparison.Ordinal)) ?? 0;
}

/// <summary>Builds and filters the structured field table shown by the event preview.</summary>
public static class EventFieldTable
{
    public static IReadOnlyList<EventFieldRow> Build(EventPreview preview, SchemaProfile? profile)
    {
        var issues = profile is null ? [] : SchemaValidator.Validate(preview.Fields, profile);
        var byField = issues.GroupBy(i => i.Field, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.ToArray(), StringComparer.Ordinal);
        return preview.Fields
            .OrderBy(f => f.Key.StartsWith("event.", StringComparison.Ordinal) ? 0 : 1)
            .ThenBy(f => f.Key, StringComparer.Ordinal)
            .Select(f =>
            {
                var writer = preview.Trace.LastOrDefault(t => t.Field == f.Key && string.Equals(t.After, f.Value, StringComparison.Ordinal));
                var found = byField.GetValueOrDefault(f.Key) ?? [];
                string severity = found.Any(i => i.Severity == "Error") ? "Error" : found.Length > 0 ? "Warning" : "";
                var history = preview.Trace.Where(t => t.Field == f.Key).ToArray();
                return new EventFieldRow(f.Key, f.Value, writer?.Stage ?? "", string.Join("; ", found.Select(i => i.Message)), severity, history);
            })
            .ToArray();
    }

    /// <summary>The before/after history of one field as text lines: "1. stage: before → after · status".</summary>
    public static IReadOnlyList<string> DescribeHistory(EventFieldRow row)
    {
        static string Show(string? value) => value is null ? "(null)" : value.Length > 200 ? "\"" + value[..200] + "…\"" : "\"" + value + "\"";
        var history = row.History ?? [];
        if (history.Count == 0)
            return [$"{row.Field}: no recorded stage wrote this field."];
        return history.Select((w, i) =>
            $"{i + 1}. {w.Stage}: {(string.Equals(w.Before, w.After, StringComparison.Ordinal) ? Show(w.After) + " (unchanged)" : Show(w.Before) + " → " + Show(w.After))}" +
            (w.Status.Length > 0 ? $" · {w.Status}" : "")).ToArray();
    }

    /// <summary>Rows whose field, value, stage or check contains every space-separated term (case-insensitive).</summary>
    public static IReadOnlyList<EventFieldRow> Filter(IReadOnlyList<EventFieldRow> rows, string? query)
    {
        string[] terms = (query ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (terms.Length == 0)
            return rows;
        return rows.Where(r => terms.All(t =>
            r.Field.Contains(t, StringComparison.OrdinalIgnoreCase) ||
            (r.Value?.Contains(t, StringComparison.OrdinalIgnoreCase) ?? false) ||
            r.SetBy.Contains(t, StringComparison.OrdinalIgnoreCase) ||
            r.Check.Contains(t, StringComparison.OrdinalIgnoreCase) ||
            (t.Equals("error", StringComparison.OrdinalIgnoreCase) && r.Severity == "Error") ||
            (t.Equals("warning", StringComparison.OrdinalIgnoreCase) && r.Severity == "Warning"))).ToArray();
    }
}
