namespace ParserCore.Tests;

/// <summary>
/// Configuration layouts: database parsers without token declarations, includes written as
/// _include_=path, include-only subparsers and dependencies named from the parser root, parser identification fields
/// and older field names. The test uses a fictional badge reader.
/// </summary>
public static partial class CoreSuite
{
    private static void RegisterConfigurationLayouts()
    {
        Test("Database parsers without tokens read result columns by name", () =>
        {
            const string parser = """
                query=SELECT ev_time, LOWER(badge_user) AS badge_user, CAST(door_note AS varchar(200)) AS note, \
                    EXTRACT(YEAR FROM ev_time) AS ev_year, gate.gate_ip GATE_IP \
                    FROM badge_audit gate WHERE ev_time > ?
                event.deviceVendor=__getVendor("Example Badges")
                event.deviceProduct=__stringConstant("Door Audit")
                event.name=__oneOf(EVENT_LABEL,NOTE)
                event.sourceUserName=BADGE_USER
                event.destinationAddress=gate_ip
                event.deviceHostName=_DB_HOST
                event.parserVersion=__stringConstant("26-01-15")
                event.parserIdentifier=__stringConstant("00000000-0000-4000-8000-000000000001")
                """;
            Check(DatabaseParserEvaluator.ExtractQueryColumns(new PropertiesDocument(parser).Get("query"))
                .SequenceEqual(["ev_time", "badge_user", "note", "ev_year", "GATE_IP"]), "aliases, CAST(... AS ...) and EXTRACT(... FROM ...) stay whole");
            var evaluator = new DatabaseParserEvaluator(parser);
            Check(evaluator.ImplicitColumns && evaluator.Tokens.Select(t => t.Name).SequenceEqual(["ev_time", "badge_user", "note", "ev_year", "GATE_IP", "_DB_HOST"]),
                "query columns, then the connector's _DB_* values");

            var preview = EventPipeline.Evaluate(parser, """{"EV_TIME":"2026-01-15","BADGE_USER":"alice","NOTE":"Lab door opened","GATE_IP":"192.0.2.44","EXTRA_COL":"x"}""");
            Check(preview.Complete, string.Join("; ", preview.Diagnostics));
            Check(preview.Fields["event.sourceUserName"] == "alice" && preview.Fields["event.destinationAddress"] == "192.0.2.44",
                "columns resolve without regard to case, as JDBC labels do");
            Check(preview.Fields["event.name"] == "Lab door opened", "a column the query does not return reads as null, so __oneOf falls through");
            Check(preview.Fields["event.deviceVendor"] == "Example Badges" && preview.Fields["event.deviceHostName"] is null);
            Check(preview.Diagnostics.Any(d => d.StartsWith("EVENT_LABEL is not a column", StringComparison.Ordinal)) &&
                preview.Diagnostics.Any(d => d.StartsWith("_DB_HOST is supplied by the connector", StringComparison.Ordinal)));
            Check(preview.Trace.Any(w => w.Field == "EXTRA_COL" && w.After == "x"), "sample-row columns outside the SELECT list pass through");

            var withHost = EventPipeline.Evaluate(parser, """{"badge_user":"bob","_DB_HOST":"db01.example"}""");
            Check(withHost.Fields["event.deviceHostName"] == "db01.example", "a _DB_* value in the sample row is used");

            Check(!EventMapping.Warnings(parser, EventMapping.Load(parser)).Any(w => w.Contains("not among the declared tokens", StringComparison.Ordinal)),
                "the mapping editor treats query columns as tokens");

            var declared = new DatabaseParserEvaluator("query=select a from t\ntoken.count=1\ntoken[0].name=A1\ntoken[0].location=a\n");
            Check(!declared.ImplicitColumns && declared.Tokens.Single().Name == "A1", "declared tokens keep their behaviour");
            var strict = EventPipeline.Evaluate("query=select a from t\ntoken.count=1\ntoken[0].name=A1\ntoken[0].location=a\nevent.name=B1\n", """{"a":"1"}""");
            Check(!strict.Complete && strict.Diagnostics.Any(d => d.Contains("Unknown token/reference: B1", StringComparison.Ordinal)),
                "an unknown reference is still an error when tokens are declared");
        });

        Test("Includes: _include_=path, explicit dependency roots, and include-only subparsers", () =>
        {
            string root = Path.Combine(Path.GetTempPath(), "cps-layout-" + Guid.NewGuid().ToString("N"));
            try
            {
                Directory.CreateDirectory(Path.Combine(root, "gatelog"));
                Directory.CreateDirectory(Path.Combine(root, "shared"));
                File.WriteAllText(Path.Combine(root, "shared", "gate.common.sdkrfilereader.properties"),
                    "regex=(\\\\S+) (.*)\ntoken.count=2\ntoken[0].name=Gate\ntoken[0].type=String\ntoken[1].name=Text\ntoken[1].type=String\n" +
                    "event.deviceVendor=__stringConstant(\"Example Gates\")\nevent.message=Text\nevent.parserVersion=__stringConstant(\"26-01-01\")\n");
                File.WriteAllText(Path.Combine(root, "shared", "gate.map.csv"), "event.deviceHostName,set.event.deviceCustomString1\ngate-a,North\n");
                string sub = Path.Combine(root, "gate.north.sdkrfilereader.properties");
                string subSource = "_include_ shared/gate.common.sdkrfilereader.properties\nevent.deviceHostName=Gate\n" +
                    "event.parserVersion=__stringConstant(\"26-02-01\")\n" +
                    "extraprocessor.count=1\nextraprocessor[0].type=map\nextraprocessor[0].filename=shared/gate.map.csv\n";
                File.WriteAllText(sub, subSource);

                var problems = new List<string>();
                string equalsForm = PropertiesIncludes.Expand("_include_=shared/gate.common.sdkrfilereader.properties\nevent.message=x\n", root, problems);
                Check(problems.Count == 0 && new PropertiesDocument(equalsForm).Get("token.count") == "2" &&
                    new PropertiesDocument(equalsForm).Get("event.message") == "x", "_include_=path is expanded like _include_ path");

                string folder = Path.Combine(root, "gatelog");
                string fromFolder = PropertiesIncludes.Expand(subSource, folder, problems);
                Check(problems.Count == 1 && !fromFolder.Contains("token.count=2", StringComparison.Ordinal),
                    "includes never search above the selected root");
                Check(MapFileProcessor.Inspect(new PropertiesDocument(subSource), folder).Single().Status != "Ready",
                    "map files cannot be loaded from a sibling of the selected root");
                problems.Clear();
                PropertiesIncludes.Expand("_include_ ../shared/gate.common.sdkrfilereader.properties\n", folder, problems);
                Check(problems.Count == 1 && problems[0].Contains("outside", StringComparison.Ordinal), "paths that climb with .. stay inside the chosen root");

                var inspection = ParserInspection.Inspect(subSource, sub);
                Check(inspection.Family == "Regex" && inspection.Supported, inspection.Family);
                Check(inspection.Diagnostics.Count == 0, "overriding an included value is not a duplicate key: " + string.Join("; ", inspection.Diagnostics));
                Check(ParserInspection.Inspect(subSource, Path.GetFileName(sub)).Family == "Unknown", "without the file's folder the source is inspected as written");
                Check(ConfigurationDiagnostics.Check(subSource, sub).Count == 0, string.Join("; ", ConfigurationDiagnostics.Check(subSource, sub)));

                var preview = EventPipeline.Evaluate(subSource, "gate-a Door held open", root);
                Check(preview.Complete, string.Join("; ", preview.Diagnostics));
                Check(preview.Fields["event.message"] == "Door held open" && preview.Fields["event.parserVersion"] == "26-02-01");
                Check(preview.Fields["event.deviceCustomString1"] == "North", "map files named from the parser root are found");
            }
            finally { Directory.Delete(root, true); }
        });

        Test("Includes: shared byte budget, blocked absolute paths and symlinks", () =>
        {
            string root = Directory.CreateTempSubdirectory("cps-includes-").FullName;
            try
            {
                string file = Path.Combine(root, "large.properties");
                File.WriteAllText(file, "value=" + new string('a', 2 * 1024 * 1024));
                var problems = new List<string>();
                PropertiesIncludes.Expand("_include_=large.properties\n_include_=large.properties\n", root, problems);
                Check(problems.Count == 1 && problems[0].Contains("4 MB", StringComparison.Ordinal));
                problems.Clear();
                PropertiesIncludes.Expand("_include_ " + file, root, problems);
                Check(problems.Count == 1);
                if (!OperatingSystem.IsWindows())
                {
                    File.CreateSymbolicLink(Path.Combine(root, "link.properties"), file);
                    problems.Clear();
                    PropertiesIncludes.Expand("_include_ link.properties", root, problems);
                    Check(problems.Count == 1);
                }
            }
            finally { Directory.Delete(root, true); }
        });

        Test("Parser identification fields, older field names and misspelled fields", () =>
        {
            Check(EventFieldCatalog.BuiltIn["event.parserVersion"].Length == "8" && EventFieldCatalog.BuiltIn["event.parserIdentifier"].Length == "36");
            Check(!EventMapping.IsConsumerOnly("event.parserVersion") && !EventMapping.IsConsumerOnly("event.parserIdentifier") &&
                EventMapping.IsConsumerOnly("event.eventId"), "connector parsers set parser identification");

            var fields = new Dictionary<string, string?>
            {
                ["event.parserVersion"] = "26-01-15",
                ["event.parserIdentifier"] = "00000000-0000-4000-8000-000000000001",
                ["event.targetAddress"] = "198.51.100.7",
                ["event.deviceCusomString6"] = "x",
            };
            var issues = SchemaValidator.Validate(fields, SchemaProfileStore.Documented);
            Check(!issues.Any(i => i.Field.StartsWith("event.parser", StringComparison.Ordinal)), string.Join("; ", issues.Select(i => i.Message)));
            Check(issues.Single(i => i.Field == "event.targetAddress").Message.Contains("Older name for event.destinationAddress", StringComparison.Ordinal));
            Check(issues.Single(i => i.Field == "event.deviceCusomString6").Message.Contains("Did you mean event.deviceCustomString6?", StringComparison.Ordinal));
            fields["event.parserVersion"] = "2026-01-15";
            Check(SchemaValidator.Validate(fields, SchemaProfileStore.Documented).Any(i => i.Field == "event.parserVersion" && i.Severity == "Error"),
                "parserVersion allows 8 characters");

            Check(EventMapping.SuggestField("event.customString3") == "Older name for event.deviceCustomString3: prefer event.deviceCustomString3.");
            Check(EventMapping.SuggestField("event.filepath") == "Did you mean event.filePath?");
            Check(EventMapping.SuggestField("event.detectTime") is null && EventMapping.SuggestField("event.c") is null, "no guess without a clear equivalent");
            string mapping = "regex=(.*)\ntoken.count=1\ntoken[0].name=A\nevent.targetPort=A\n";
            Check(EventMapping.Warnings(mapping, EventMapping.Load(mapping)).Any(w => w.Contains("prefer event.destinationPort", StringComparison.Ordinal)));
            Check(EventExpressions.Evaluate("__getVendor(Example Gates)", new Dictionary<string, string?>()) == "Example Gates");
        });
    }
}
