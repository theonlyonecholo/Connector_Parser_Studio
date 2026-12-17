namespace ParserCore.Tests;

public static partial class CoreSuite
{
    // examples/formats/door-access.*: an invented badge-access controller (enterprise 32473, documentation addresses).
    private static string SnmpDir => Path.Combine(AppContext.BaseDirectory, "examples", "formats");
    private const string SnmpParserFile = "door-access.sdksnmptrap.properties";

    private static void RegisterSnmp()
    {
        Test("SNMP traps: dump and OID = value input, OID tokens, trap.types and mappings", () =>
        {
            string source = PropertiesDocument.Load(Path.Combine(SnmpDir, SnmpParserFile)).Source;
            string sample = File.ReadAllText(Path.Combine(SnmpDir, "door-access-traps.log"));
            var inspection = ParserInspection.Inspect(source, SnmpParserFile);
            Check(inspection.Family == "SNMP" && inspection.Supported && inspection.Diagnostics.Count == 0, string.Join("; ", inspection.Diagnostics));
            Check(ParserInspection.Inspect(source, null).Family == "SNMP", "trap.types and token[n].oid identify SNMP without a file name");

            var traps = SnmpTrapParserEvaluator.ReadTraps(sample);
            Check(traps.Count == 3 && traps[0].TrapType == 6 && traps[1].TrapType == 1 && traps[2].TrapType is null);
            Check(traps[0].VarBinds[2].Oid == "1.3.6.1.4.1.32473.2.1.3.0" && traps[0].VarBinds[2].Value == "alice", "StringValue is read, not the Java byte-array Value");
            Check(sample.Substring(traps[0].VarBinds[1].ValueIndex, traps[0].VarBinds[1].ValueLength) == "Lab entrance B");
            Check(traps[2].VarBinds[4].Value == "203.0.113.9" && traps[2].VarBinds[0].Value == "dc-south-02" && traps[2].VarBinds[0].Oid.StartsWith("1.3.6", StringComparison.Ordinal),
                "type prefixes, quotes and the leading dot are removed");
            Check(sample.Substring(traps[2].VarBinds[0].ValueIndex, traps[2].VarBinds[0].ValueLength) == "dc-south-02");

            var evaluated = new SnmpTrapParserEvaluator(source, SnmpParserFile).Evaluate(sample);
            Check(evaluated.Success && evaluated.Events.Count == 2 && evaluated.Status.Contains("Skipped 1 trap of type 1", StringComparison.Ordinal), evaluated.Status);
            Check(evaluated.Events[0].Route == "trap type 6 · 6 varbinds · agent 192.0.2.40", evaluated.Events[0].Route);

            var session = new EventPipelineSession(source, SnmpDir, SnmpParserFile);
            var events = session.EvaluateAll(sample);
            Check(events.Count == 2 && events.All(e => e.Complete), string.Join("; ", events.SelectMany(e => e.Diagnostics)));
            Check(events[0].Fields["event.name"] == "Door access denied" && events[0].Fields["event.sourceUserName"] == "alice" &&
                events[0].Fields["event.sourceAddress"] == "198.51.100.17" && events[0].Fields["event.deviceCustomString1"] == "Lab entrance B");
            Check(events[1].Fields["event.sourceUserName"] == "bob" && events[1].Fields["event.deviceHostName"] == "dc-south-02");

            var leaves = SnmpTrapParserEvaluator.InspectLeaves(sample);
            Check(leaves.Count == 6 && leaves[4].SuggestedType == "IPAddress" && leaves[0].Selector == "1.3.6.1.4.1.32473.2.1.1.0");
        });

        Test("SNMP traps: positional files, file trap type, configuration checks and Apply", () =>
        {
            const string positional = "token.count=2\ntoken[0].name=Host\ntoken[1].name=Message\nevent.deviceHostName=Host\nevent.message=Message\n";
            const string trap = "Received SNMPv1 trap\n  Trap Type : 3\nVarBind #0\n  1.3.6.1.4.1.32473.9.1\n  StringValue: core-sw-1\n" +
                "VarBind #1\n  1.3.6.1.4.1.32473.9.2\n  StringValue: Link down on port 7\nVarBind #2\n  1.3.6.1.4.1.32473.9.3\n  StringValue: extra\n";
            Check(ParserInspection.Inspect(positional, "sdksnmp.3.snmptrap.properties").Family == "SNMP");
            var byOrder = new SnmpTrapParserEvaluator(positional, "sdksnmp.3.snmptrap.properties");
            Check(!byOrder.ByOid && byOrder.FileTrapType == 3);
            var result = byOrder.Evaluate(trap);
            Check(result.Success && result.Events[0].Tokens[1].Value == "Link down on port 7" && result.Events[0].Tokens[1].Selector == "varbind #1" &&
                result.Status.Contains("1 varbind has no token", StringComparison.Ordinal), result.Status);
            var otherType = new SnmpTrapParserEvaluator(positional, "sdksnmp.4.snmptrap.properties").Evaluate(trap);
            Check(!otherType.Success && otherType.Status.Contains("receives trap type 4 only", StringComparison.Ordinal), otherType.Status);
            var preview = new EventPipelineSession(positional, null, "sdksnmp.3.snmptrap.properties").Evaluate(trap);
            Check(preview.Complete && preview.Fields["event.message"] == "Link down on port 7");

            Throws<FormatException>(() => new SnmpTrapParserEvaluator("trap.types=1\ntoken.count=1\ntoken[0].name=A\n"));
            Throws<FormatException>(() => new SnmpTrapParserEvaluator("trap.types=one\ntoken.count=0\n"));
            var late = new SnmpTrapParserEvaluator("token.count=1\ntoken[0].name=A\ntoken[0].oid=1.3.6.1.4.1.32473.1\ntrap.types=6\n");
            Check(late.Warnings.Any(w => w.Contains("must come before token.count", StringComparison.Ordinal)));
            Check(new SnmpTrapParserEvaluator("token.count=1\ntoken[0].name=A\ntoken[0].oid=.1.3.6.1.4.1.32473.1\n").Warnings.Any(w => w.Contains("trap.types is not set", StringComparison.Ordinal)));
            Check(!new SnmpTrapParserEvaluator(positional).Evaluate("no traps here").Success);

            string applied = SnmpTrapParserEvaluator.Apply("event.name=Name\ntoken.count=9\ntrap.types=1\n", "0,6",
                [new(0, "Name", "1.3.6.1.4.1.32473.1.0", "String", ""), new(1, "Addr", ".1.3.6.1.4.1.32473.2", "IPAddress", "")]);
            var appliedDoc = new PropertiesDocument(applied);
            var lines = appliedDoc.Declarations();
            Check(appliedDoc.Get("trap.types") == "0,6" && appliedDoc.Get("token[1].oid") == "1.3.6.1.4.1.32473.2" &&
                lines.First(d => d.Key == "trap.types").Line < lines.First(d => d.Key == "token.count").Line, applied);
            Throws<FormatException>(() => SnmpTrapParserEvaluator.Apply("", "6", [new(0, "A", "", "String", "")]));
            string order = SnmpTrapParserEvaluator.Apply("", "", [new(0, "A", "", "String", "")]);
            Check(!order.Contains(".oid", StringComparison.Ordinal) && !order.Contains("trap.types", StringComparison.Ordinal));
            Check(SnmpTrapParserEvaluator.SplitBatchEntries(trap + "\n" + trap).Select(e => e.LineNumber).SequenceEqual([1, 13]), "one log entry per trap, with its first line");
        });
    }
}
