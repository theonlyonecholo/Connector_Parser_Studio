namespace ParserCore.Tests;

/// <summary>
/// The JSON token formats __uri(), __collection(...) and __subParse(...). Every parser, map and event here is
/// invented (a fictional vendor, documentation addresses).
/// </summary>
public static partial class CoreSuite
{
    private static void RegisterJsonFormats()
    {
        Test("JSON __uri() writes a node as path:value pairs", () =>
        {
            const string parser = """
                trigger.node.location=/records
                token.count=1
                token[0].name=Targets
                token[0].location=subjects
                token[0].type=String
                token[0].format=__uri()
                event.name=__stringConstant("Sync")
                event.destinationUserName=__regexToken(Targets,".*subjects/name:.([a-z0-9-]+).*")
                event.message=Targets
                """;
            const string input = """{"records":[{"subjects":[{"name":"carol","kind":"User","size":3},{"name":"lab-02","kind":"Host"}]}]}""";
            var preview = EventPipeline.Evaluate(parser, input);
            Check(preview.Complete, string.Join("; ", preview.Diagnostics));
            Check(preview.Fields["event.message"] ==
                "subjects/name:\"carol\"|/subjects/kind:\"User\"|/subjects/size:3|/subjects/name:\"lab-02\"|/subjects/kind:\"Host\"",
                preview.Fields["event.message"] ?? "null");
            Check(preview.Fields["event.destinationUserName"] == "lab-02", "regular expressions can read the generated path and value");
        });

        Test("JSON __collection(...) names tokens after each array object's key", () =>
        {
            string root = Path.Combine(Path.GetTempPath(), "cps-json-" + Guid.NewGuid().ToString("N"));
            try
            {
                Directory.CreateDirectory(root);
                File.WriteAllText(Path.Combine(root, "keys.csv"), "# key,name\nsrc,Origin\n");
                const string parser = """
                    trigger.node.location=/
                    token.count=2
                    token[0].name=Settings
                    token[0].location=settings
                    token[0].type=String
                    token[0].format=__collection(Name,false,false)
                    token[1].name=Pairs
                    token[1].location=pairs
                    token[1].type=String
                    token[1].format=__collection(key,true,true,keys.csv)
                    event.name=__stringConstant("Policy change")
                    event.sourceUserName=Owner
                    event.deviceCustomString1=Mode
                    event.sourceAddress=pairs->Origin->ip
                    event.message=Settings
                    event.deviceCustomString2=Quota
                    """;
                const string input = """{"settings":[{"Name":"Owner","Value":"dana"},{"Name":"Mode","Value":"strict"},"ignored"],"pairs":[{"key":"src","ip":"198.51.100.7","port":443}]}""";
                var preview = EventPipeline.Evaluate(parser, input, root);
                Check(preview.Complete, string.Join("; ", preview.Diagnostics));
                Check(preview.Fields["event.sourceUserName"] == "dana" && preview.Fields["event.deviceCustomString1"] == "strict",
                    "without prefix and postfix the key alone is the name");
                Check(preview.Fields["event.sourceAddress"] == "198.51.100.7", "prefix, mapped key and member name joined with ->");
                Check(preview.Trace.Any(w => w.Field == "pairs->Origin->port" && w.After == "443"));
                Check(preview.Fields["event.message"] is null, "the array token itself has no value");
                Check(preview.Fields["event.deviceCustomString2"] is null &&
                    preview.Diagnostics.Any(d => d.StartsWith("Quota is not a token of this event", StringComparison.Ordinal)),
                    "a name this event's array does not make reads as null");

                var flat = EventPipeline.Evaluate(parser, """{"settings":{"Name":"Owner"}}""", root);
                Check(flat.Fields["event.message"] is not null && flat.Fields.GetValueOrDefault("event.sourceUserName") is null,
                    "on a node that is not an array the format is ignored");

                var noRoot = EventPipeline.Evaluate(parser, input);
                Check(noRoot.Diagnostics.Any(d => d.Contains("keys.csv is not read", StringComparison.Ordinal)) &&
                    noRoot.Fields.GetValueOrDefault("event.sourceAddress") is null, "without a dependency root the raw key is used");
            }
            finally
            {
                Directory.Delete(root, true);
            }
        });

        Test("JSON __subParse(...) runs the sub-parser the map names for the token's value", () =>
        {
            string root = Path.Combine(Path.GetTempPath(), "cps-json-" + Guid.NewGuid().ToString("N"));
            try
            {
                string folder = Path.Combine(root, "examplecloud");
                Directory.CreateDirectory(Path.Combine(folder, "storage"));
                File.WriteAllText(Path.Combine(folder, "examplecloud.subparsers.map.csv"), "7,storage/storage.audit\n9,missing/none\n");
                File.WriteAllText(Path.Combine(folder, "storage", "storage.audit.jsonparser.properties"), """
                    trigger.node.location=/
                    token.count=2
                    token[0].name=Bucket
                    token[0].location=detail/bucket
                    token[0].type=String
                    token[1].name=Client
                    token[1].location=detail/client
                    token[1].type=IPAddress
                    event.fileName=Bucket
                    event.sourceAddress=Client
                    event.name=__stringConstant("Bucket read")
                    """);
                const string parser = """
                    trigger.node.location=/items
                    token.count=2
                    token[0].name=Kind
                    token[0].location=kind
                    token[0].type=Integer
                    token[0].format=__subParse(examplecloud/examplecloud.subparsers.map.csv)
                    token[1].name=Actor
                    token[1].location=actor
                    token[1].type=String
                    event.name=__stringConstant("Cloud activity")
                    event.sourceUserName=Actor
                    event.deviceEventClassId=Kind
                    """;
                const string input = """
                    {"items":[
                      {"kind":7,"actor":"erin","detail":{"bucket":"reports","client":"203.0.113.9"}},
                      {"kind":5,"actor":"frank"},
                      {"kind":9,"actor":"gail"}]}
                    """;
                var session = new EventPipelineSession(parser, root, Path.Combine(folder, "examplecloud.jsonparser.properties"));
                var previews = session.EvaluateAll(input).ToList();
                var first = previews[0];
                Check(first.Complete, string.Join("; ", first.Diagnostics));
                Check(first.Fields["event.fileName"] == "reports" && first.Fields["event.sourceAddress"] == "203.0.113.9",
                    "the sub-parser parses the same event node");
                Check(first.Fields["event.name"] == "Bucket read" && first.Fields["event.sourceUserName"] == "erin" &&
                    first.Fields["event.deviceEventClassId"] == "7", "sub-parser fields are merged over the parent's");

                var unknown = previews[1];
                Check(unknown.Complete && unknown.Fields["event.name"] == "Cloud activity" &&
                    unknown.Diagnostics.Any(d => d.Contains("no sub-parser for Kind '5'", StringComparison.Ordinal)),
                    "a value the map lacks keeps the parent event");

                var missing = previews[2];
                Check(!missing.Complete && missing.Diagnostics.Any(d => d.Contains("none.jsonparser.properties", StringComparison.Ordinal)),
                    "a mapped sub-parser that does not exist is an error");

                Check(!EventPipeline.Evaluate(parser, input).Complete, "without a dependency root sub-parsers cannot run");
            }
            finally
            {
                Directory.Delete(root, true);
            }
        });
    }
}
