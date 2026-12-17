namespace ParserCore.Tests;

public static partial class CoreSuite
{
    // examples/formats/scan-report.*: an invented scanner report (default namespace, two hosts, findings that refer to a catalog).
    private static string XQuerySample => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "examples", "formats", "scan-report.xml"));

    private static string XQueryParser => PropertiesDocument.Load(Path.Combine(AppContext.BaseDirectory, "examples", "formats", "scan-report.xqueryparser.properties")).Source;

    private static void RegisterXQuery()
    {
        Test("XQuery parsers: hop nodes, $variables, token[n].node, default namespace and value comparisons", () =>
        {
            Check(ParserInspection.Inspect(XQueryParser, "acme.vulns.xqueryparser.properties") is { Family: "XML", Supported: true });
            Check(ParserInspection.Inspect(XQueryParser) is { Family: "XML", Supported: true }, "trigger.node.expression alone marks an XQuery parser");
            var evaluator = new XmlParserEvaluator(XQueryParser);
            Check(evaluator.UsesXQuery && evaluator.Hops.Count == 2 && evaluator.Warnings.Count == 0, string.Join("; ", evaluator.Warnings));

            var result = evaluator.Evaluate(XQuerySample);
            Check(result.Success && result.Events.Count == 2, result.Status);
            string? Value(int e, string name) => result.Events[e].Tokens.Single(t => t.Name == name).Value;
            Check(Value(0, "Scanner") == "Acme Probe" && Value(1, "Scanner") == "Acme Probe", "a hop outside the trigger chain binds to its match");
            Check(Value(0, "HostIp") == "192.0.2.10" && Value(1, "HostIp") == "198.51.100.7", "token[n].node=host follows the host of each event");
            Check(Value(0, "HostName") == "web-01" && Value(1, "HostName") == "db-01");
            Check(Value(0, "Title") == "Weak TLS" && Value(1, "Title") == "Old SSH", "ne skips the info finding");
            Check(Value(0, "Severity") == "HIGH", "fn:upper-case");
            Check(Value(0, "Cve") == "CVE-0000-0001" && Value(1, "Cve") == "CVE-0000-0003", "$root and the trigger variable ($finding) in a predicate");
            Check(Value(0, "Generated") == "2026-12-14T08:00:00Z", "token[n].node=root");
            Check(Value(0, "HostFindings") == "2" && Value(1, "HostFindings") == "1", "numeric results without a decimal point");
            var title = result.Events[0].Tokens.Single(t => t.Name == "Title");
            Check(title.ValueIndex >= 0 && XQuerySample.Substring(title.ValueIndex, title.ValueLength) == "Weak TLS", "values are located in the sample");

            var events = new EventPipelineSession(XQueryParser, fileName: "acme.vulns.xqueryparser.properties").EvaluateAll(XQuerySample);
            Check(events.All(e => e.Complete), "XQuery events are complete: " + string.Join("; ", events.SelectMany(e => e.Diagnostics)));
            Check(events.Count == 2 && events[0].Fields["event.name"] == "Weak TLS" && events[0].Fields["event.sourceAddress"] == "192.0.2.10",
                string.Join("; ", events.SelectMany(e => e.Diagnostics)));
            Check(events[1].Fields["event.destinationPort"] == "22" && events[1].Fields["event.deviceCustomString1"] == "CVE-0000-0003");
        });
        Test("XQuery parsers: sequences, trigger.node.name, root.nodes, relative triggers and unsupported XQuery", () =>
        {
            string union = """
                namespace[0].prefix=default
                namespace[0].uri=urn:example:scan
                root.nodes=report
                trigger.node.name=item
                trigger.node.expression=$report/scan/hosts/host/findings/finding,$report/scan/hosts/host/services/service
                token.count=2
                token[0].name=Kind
                token[0].expression=local-name($item)
                token[1].name=Computed
                token[1].expression=let $x := @ref return $x
                """;
            var result = new XmlParserEvaluator(union).Evaluate(XQuerySample);
            Check(result.Success && result.Events.Count == 4, result.Status);
            Check(result.Events.Count(e => e.Tokens[0].Value == "finding") == 3 && result.Events.Count(e => e.Tokens[0].Value == "service") == 1,
                "a comma sequence selects both paths; trigger.node.name binds $item");
            Check(result.Events.All(e => !e.Tokens[1].Found) && result.Status.Contains("not evaluated in the preview", StringComparison.Ordinal),
                "FLWOR is reported, not guessed");

            string relative = "namespace[0].prefix=default\nnamespace[0].uri=urn:example:scan\ntrigger.node.expression=hosts/host\ntoken.count=1\ntoken[0].name=Ip\ntoken[0].expression=ip\n";
            var hosts = new XmlParserEvaluator(relative).Evaluate(XQuerySample);
            Check(hosts.Success && hosts.Events.Select(e => e.Tokens[0].Value).SequenceEqual(["192.0.2.10", "198.51.100.7"]),
                "a relative trigger is also tried from the document element");

            var noNamespace = new XmlParserEvaluator("trigger.node.expression=/scan/hosts/host\ntoken.count=1\ntoken[0].name=Ip\ntoken[0].expression=ip\n").Evaluate(XQuerySample);
            Check(!noNamespace.Success && noNamespace.Status.Contains("namespace[n].prefix=default", StringComparison.Ordinal), noNamespace.Status);

            var unknownNode = new XmlParserEvaluator("trigger.node.expression=//x\ntoken.count=1\ntoken[0].name=A\ntoken[0].expression=a\ntoken[0].node=nowhere\n");
            Check(unknownNode.Warnings.Any(w => w.Contains("'nowhere'", StringComparison.Ordinal)));
            Throws<FormatException>(() => new XmlParserEvaluator("trigger.node.expression=//x\ntoken.count=1\ntoken[0].name=A\ntoken[0].location=a\n"));
        });
        Test("XQuery parsers: editing keeps trigger.node.expression and token[n].expression; leaves are relative to the trigger", () =>
        {
            var evaluator = new XmlParserEvaluator(XQueryParser);
            var leaves = evaluator.InspectEventLeaves(XQuerySample);
            Check(leaves.Any(l => l.Selector == "title" && l.Value == "Weak TLS") && leaves.Any(l => l.Selector == "@severity") &&
                leaves.All(l => !l.Selector.StartsWith('/')), string.Join(", ", leaves.Select(l => l.Selector)));

            var doc = new PropertiesDocument(XQueryParser);
            Check(XmlParserEvaluator.TriggerKey(doc) == XmlParserEvaluator.XQueryTriggerKey);
            XmlParserEvaluator.WriteTrigger(doc, "$host/findings/finding");
            Check(doc.Get("trigger.node.expression") == "$host/findings/finding" && !doc.Values.ContainsKey("trigger.node.location"),
                "the expression is kept as written");
            var applied = new PropertiesDocument(XmlParserEvaluator.Apply(doc.Source, "$host/findings/finding", [new(0, "Title", "title", "String", "")]));
            Check(applied.Get("token[0].expression") == "title" && !applied.Values.ContainsKey("token[0].location") && applied.Get("token.count") == "1");
            Check(applied.Get("hop.node[1].expression") == "/scan/hosts/host", "hop nodes are kept");
        });
        Test("XQuery parsers: extraevent[n] runs another parser file on the same document", () =>
        {
            string root = Path.Combine(Path.GetTempPath(), "pd-xquery-" + Guid.NewGuid().ToString("N"));
            string folder = Path.Combine(root, "acme_file");
            Directory.CreateDirectory(folder);
            try
            {
                string main = XQueryParser + "\nextraevent.count=1\nextraevent[0].name=/scanner/service\nextraevent[0].filename=acme_file/acme_file.services\n";
                File.WriteAllText(Path.Combine(folder, "acme_file.vulns.xqueryparser.properties"), main);
                File.WriteAllText(Path.Combine(folder, "acme_file.services.xqueryparser.properties"), """
                    namespace[0].prefix=default
                    namespace[0].uri=urn:example:scan
                    trigger.node.expression=//service
                    token.count=2
                    token[0].name=Port
                    token[0].expression=@port
                    token[1].name=Proto
                    token[1].expression=@proto
                    event.destinationPort=Port
                    event.transportProtocol=Proto
                    """);
                var events = new EventPipelineSession(main, folder, Path.Combine(folder, "acme_file.vulns.xqueryparser.properties")).EvaluateAll(XQuerySample);
                Check(events.Count == 3, string.Join(" | ", events.Select(e => e.Route + ": " + string.Join("; ", e.Diagnostics))));
                var service = events[2];
                Check(service.Route.StartsWith("extraevent[0] /scanner/service", StringComparison.Ordinal) &&
                    service.Fields["event.destinationPort"] == "443" && service.Fields["event.transportProtocol"] == "tcp", service.Route);

                var batchSession = new EventPipelineSession(main, folder, Path.Combine(folder, "acme_file.vulns.xqueryparser.properties"));
                var extraOnly = batchSession.EvaluateExtraEvents(XQuerySample);
                Check(batchSession.HasExtraEvents && extraOnly.Count == 1 && extraOnly[0].Fields["event.transportProtocol"] == "tcp",
                    "the Log workbench can evaluate the extra events on their own");
                Check(!new EventPipelineSession(XQueryParser).HasExtraEvents && new EventPipelineSession(XQueryParser).EvaluateExtraEvents(XQuerySample).Count == 0);

                var withoutRoot = new EventPipelineSession(main, fileName: "acme_file.vulns.xqueryparser.properties").EvaluateAll(XQuerySample);
                Check(withoutRoot.Count == 3 && withoutRoot[2].ParseState == "Not evaluated" &&
                    withoutRoot[2].Diagnostics.Any(d => d.Contains("dependency root", StringComparison.Ordinal)));
            }
            finally
            {
                Directory.Delete(root, true);
            }
        });
    }
}
