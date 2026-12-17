namespace ParserCore.Tests;

public static partial class CoreSuite
{
    private static void RegisterEventName()
    {
        Test("Event name hint: names that repeat addresses, users or files are flagged; coincidences are not", () =>
        {
            Dictionary<string, string?> Fields(string name, params (string Key, string Value)[] more)
            {
                var fields = new Dictionary<string, string?>(StringComparer.Ordinal) { ["event.name"] = name };
                foreach (var (key, value) in more)
                    fields[key] = value;
                return fields;
            }
            var repeated = EventNameCheck.RepeatedFields(Fields("Login failed for alice from 192.0.2.7",
                ("event.sourceAddress", "192.0.2.7"), ("event.destinationUserName", "alice"), ("event.destinationPort", "443")));
            Check(repeated.SequenceEqual(["event.sourceAddress", "event.destinationUserName"]), string.Join(", ", repeated));
            Check(EventNameCheck.RepeatedFields(Fields("Login failed", ("event.sourceAddress", "192.0.2.7"))).Count == 0, "a descriptive name passes");
            Check(EventNameCheck.RepeatedFields(Fields("Admin console opened", ("event.destinationUserName", "ad"))).Count == 0, "values under 3 characters are ignored");
            Check(EventNameCheck.RepeatedFields(Fields("Administrator login", ("event.destinationUserName", "admin"))).Count == 0, "part of a longer word does not count");
            Check(EventNameCheck.RepeatedFields(Fields("Blocked 192.0.2.15", ("event.sourceAddress", "192.0.2.1"))).Count == 0, "part of a longer address does not count");
            Check(EventNameCheck.RepeatedFields(Fields("Port 8443 scan", ("event.sourceHostName", "8443"))).Count == 0, "numbers are ignored");
            Check(EventNameCheck.RepeatedFields(Fields("Upload of REPORT.PDF blocked", ("event.fileName", "report.pdf"))).Count == 1, "case does not matter");
            Check(EventNameCheck.Hint(Fields("Login failed")) is null && EventNameCheck.Hint(Fields("x from web-01", ("event.sourceHostName", "web-01")))!.Contains("event.sourceHostName"));

            // The Log workbench aggregates the check over a run.
            const string parser = "regex=(\\\\S+) (\\\\S+)\ntoken.count=2\ntoken[0].name=Ip\ntoken[1].name=Action\n" +
                "event.sourceAddress=Ip\nevent.name=__concatenate(Action,\" from \",Ip)\n";
            var session = new EventPipelineSession(parser);
            var coverage = new ParserCoverage(session.TokenTypes);
            coverage.Add(session.Evaluate("192.0.2.7 denied"));
            coverage.Add(session.Evaluate("198.51.100.4 allowed"));
            Check(coverage.NameRepeatEvents == 2 && coverage.NameRepeats.Single() == ("event.sourceAddress", 2), $"{coverage.NameRepeatEvents}");
            Check(coverage.Hints().Any(h => h.StartsWith("event.name repeats other fields in 2 of 2 events: event.sourceAddress (2)", StringComparison.Ordinal)),
                string.Join(" | ", coverage.Hints()));
        });
    }
}
