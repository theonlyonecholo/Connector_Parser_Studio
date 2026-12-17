namespace ParserCore.Tests;

public static partial class CoreSuite
{
    private static void RegisterJavaRegex()
    {
        Test("Java regex check: syntax only one engine accepts and constructs that differ", () =>
        {
            bool Has(string pattern, string kind, string text) =>
                JavaRegexCheck.Analyze(pattern).Any(f => f.Kind == kind && f.Message.Contains(text, StringComparison.Ordinal));
            Check(Has(@"(?'user'\w+)", "Java error", "(?'name'"));
            Check(Has(@"(?<open>\()(?<close-open>\))", "Java error", "Balancing"));
            Check(Has(@"(?<user_name>\w+)", "Java error", "Group name 'user_name'"));
            Check(Has(@"(?<=user=.*)x", "Java error", "Lookbehind"));
            Check(!Has(@"(?<=user=\w{1,8})x", "Java error", "Lookbehind"), "bounded lookbehind is fine in Java");
            Check(Has(@"(?#note)a", "Java error", "(?#comment)"));
            Check(Has(@"(?n)(a)", "Java error", "(n)"));
            Check(Has(@"a\hb", ".NET error", @"\h"));
            Check(Has(@"\Qa.b\E", ".NET error", @"\Q"));
            Check(Has(@"\p{Alpha}+", ".NET error", "POSIX"));
            Check(Has(@"\p{InGreek}", ".NET error", "IsGreek"));
            Check(Has(@"\p{IsLatin}", "Differs", "block"));
            Check(!Has(@"\p{Lu}", ".NET error", "p{Lu}"), "general categories work in both");
            Check(Has(@"[a-z&&[^aeiou]]", "Differs", "intersection"));
            Check(Has(@"[a-z-[aeiou]]", "Differs", "subtraction"));
            Check(Has(@"(?U)\w+", ".NET error", "(U)"));
            Check(JavaRegexCheck.Analyze(@"\d+").Single().Kind == "Note", "ASCII-only classes are a note without a non-ASCII sample");
            Check(JavaRegexCheck.Analyze(@"\w+", "naïve").Single().Kind == "Differs");
            Check(JavaRegexCheck.Analyze(@"(.*)", "a\rb").Single().Kind == "Differs");
            Check(JavaRegexCheck.Analyze(@"user=(\S+) port=(\d+)").All(f => f.Kind == "Note"));
            Check(Has(@"\0101", "Differs", "three octal digits"), "Java \\0101 is 'A'; .NET reads \\010 then '1'");
            Check(!Has(@"\012", "Differs", "octal"), "two-digit octal agrees");
            Check(!Has(@"\0400", "Differs", "octal"), "\\0400 is \\040 then '0' in both");
            Check(Has(@"a\0", "Java error", @"\0 must"));
            Check(JavaRegexCheck.Analyze("(é+)", ignoreCase: true).Any(f => f.Kind == "Differs" && f.Message.Contains("ASCII-only", StringComparison.Ordinal)),
                "the ignore-case option is ASCII-only in Java for non-ASCII letters");
            Check(!JavaRegexCheck.Analyze("(abc)", "abc", ignoreCase: true).Any(f => f.Kind == "Differs"));
        });
        Test("Java regex check: Java-default rewrite exposes Unicode and carriage-return differences", () =>
        {
            Check(JavaRegexCheck.EmulateJavaDefaults(@"\d+\.\w") == @"[0-9]+\.[a-zA-Z0-9_]");
            Check(JavaRegexCheck.EmulateJavaDefaults(@"[\d,]") == "[0-9,]");
            Check(JavaRegexCheck.EmulateJavaDefaults(@"[^\S]") is null);
            Check(JavaRegexCheck.EmulateJavaDefaults(@"\Qa.b\E") == @"a\.b");
            Check(JavaRegexCheck.EmulateJavaDefaults("a.b", dotAll: true) == "a.b");
            Check(JavaRegexCheck.EmulateJavaDefaults(@"\0101[\0102]") == @"\u0041[\u0042]");
            Check(JavaRegexCheck.EmulateJavaDefaults("é+", ignoreCase: true) == "(?-i:é)+");
            Check(JavaRegexCheck.EmulateJavaDefaults("(?i)é+") == "(?i)(?-i:é)+");
            Check(JavaRegexCheck.EmulateJavaDefaults("é+") == "é+", "case-sensitive patterns are left alone");
            Check(JavaRegexCheck.EmulateJavaDefaults("[a-z&&[^aeiou]]+") == "(?:(?=[^aeiou])[a-z])+", "intersection becomes a lookahead");
            Check(JavaRegexCheck.EmulateJavaDefaults("[a-c[x-z]]") == "(?:[a-c]|[x-z])", "nested union becomes an alternation");
            Check(JavaRegexCheck.EmulateJavaDefaults("[^a-z&&[aeiou]]") is null, "a negated intersection is not rewritten");
            Check(JavaRegexCheck.EmulateJavaDefaults(@"\p{Alpha}+\P{Digit}[\p{Punct}]") == @"[a-zA-Z]+[^0-9][!-/:-@\[-`{-~]");
            Check(JavaRegexCheck.EmulateJavaDefaults(@"[\P{Alpha}]") is null);
            Check(JavaRegexCheck.EmulateJavaDefaults(@"a\Rb\x{41}") == @"a(?:\r\n|[\n\x0B\f\r\u0085\u2028\u2029])b\u0041");
            Check(JavaRegexCheck.EmulateJavaDefaults(@"\p{Lu}\p{IsLatin}") == @"\p{Lu}\p{IsLatin}", "Unicode properties are left to the findings");
            foreach (string javaOnly in new[] { @"(\p{Alpha}+)", @"a\h+b", @"a\Rb", @"\x{41}+", "([a-z&&[^aeiou]]+)", "[a-c[x-z]]+" })
                Check(JavaRegexCheck.Compare(javaOnly, ["x"]).EmulatedPattern is { } emulated && new System.Text.RegularExpressions.Regex(emulated) is not null,
                    $"the Java-defaults run compiles {javaOnly}");
            var caseless = JavaRegexCheck.Compare("(é+)", ["ÉÉ", "éé"], ignoreCase: true);
            Check(caseless.Samples[0].DotNetMatched && caseless.Samples[0].EmulatedMatched == false && caseless.Samples[1].EmulatedMatched == true,
                "Java's ignore-case does not fold é and É without (?u)");

            var unicode = JavaRegexCheck.Compare(@"user=(\w+)", ["user=alice", "user=José"]);
            Check(unicode.JavaRuntime is null || unicode.JavaStatus is not null);
            Check(!unicode.Samples[0].Differs, "ASCII values agree");
            Check(unicode.Samples[1].DotNetMatched && unicode.Samples[1].EmulatedMatched == false && unicode.Samples[1].Differs,
                ".NET \\w matches é; Java's does not");
            Check(unicode.HasDifferences);

            var cr = JavaRegexCheck.Compare(@"msg=(.*)", ["msg=line1\rline2"]);
            Check(cr.Samples[0].DotNetMatched && cr.Samples[0].EmulatedMatched == false);
            var dotAll = JavaRegexCheck.Compare(@"msg=(.*)", ["msg=line1\rline2"], dotAll: true);
            Check(!dotAll.Samples[0].Differs);

            var same = JavaRegexCheck.Compare(@"(\d+) (\S+)", ["42 ok", "x"]);
            Check(!same.Samples.Any(s => s.Differs) && same.Samples[0].DotNetGroups.SequenceEqual(["42", "ok"]));
        });
        Test("Java regex check: word boundaries depend on the runtime, word classes stay ASCII", () =>
        {
            foreach (bool legacy in new[] { false, true })
            {
                bool Matches(string pattern) => System.Text.RegularExpressions.Regex.IsMatch("xé",
                    JavaRegexCheck.EmulateJavaDefaults(pattern, legacyBoundary: legacy)!);
                Check(Matches(@"x\b.") == !legacy && Matches(@"x\B.") == legacy);
                Check(!Matches(@"x\w"));
            }
            Check(JavaRegexCheck.EmulateJavaDefaults(@"\x{D800}") is null, "an isolated surrogate cannot be converted to a Unicode scalar");
        });
        Test("Java regex check: real java.util.regex when a Java runtime is installed", () =>
        {
            string? java = JavaRegexCheck.FindJava();
            if (java is null)
                return; // Optional: no JDK on this machine. The .NET-side protocol is covered above.
            var report = JavaRegexCheck.Compare(@"user=(\w+)(?: port=(\d+))?", ["user=alice port=22", "user=José", "nope"], javaExecutable: java);
            Check(report.JavaStatus!.StartsWith("Compared", StringComparison.Ordinal), report.JavaStatus);
            Check(report.Samples[0].JavaMatched == true && report.Samples[0].JavaGroups!.SequenceEqual(["alice", "22"]));
            Check(report.Samples[1].JavaMatched == false && report.Samples[1].DotNetMatched);
            Check(report.Samples[2].JavaMatched == false);
            var invalid = JavaRegexCheck.Compare(@"(?<a_b>x)", ["x"], javaExecutable: java);
            Check(invalid.JavaStatus!.Contains("cannot compile", StringComparison.Ordinal), invalid.JavaStatus);

            // The Java-defaults emulation must agree with java.util.regex wherever it can be expressed.
            (string Pattern, string[] Samples, bool IgnoreCase, bool DotAll)[] cases =
            [
                (@"n=(\d+)", ["n=123", "n=\u0661\u0662"], false, false),
                (@"a\s+b", ["a b", "a\u00a0b"], false, false),
                ("a.b", ["axb", "a\rb", "a\u0085b", "a\u2028b"], false, false),
                ("a.b", ["a\rb", "a\nb"], false, true),
                (@"x\b.*", ["x y", "xé"], false, false),
                ("(a++)b", ["aaab"], false, false),
                (@"\Qa.b\E", ["a.b", "axb"], false, false),
                ("(é+)", ["ÉÉ", "éé"], true, false),
                ("(?i)(é+)", ["ÉÉ"], false, false),
                (@"\0101+", ["AA"], false, false),
                (@"([\w.-]+)", ["a.b-c", "ü.x"], false, false),
                (@"user=(\w+)(?: port=(\d+))?", ["user=bob"], false, false),
                ("([a-z&&[^aeiou]]+)", ["bcd", "bad", "a&&b"], false, false),
                ("[a-c[x-z]]+", ["abxz", "abd"], false, false),
                (@"(\p{Alpha}+)\p{Punct}", ["abc!", "é!"], false, false),
                (@"a\h+b", ["a b", "a\u00a0b", "a\nb"], false, false),
                (@"a\Rb", ["a\r\nb", "a\nb", "a\u2028b", "ab"], false, false),
                (@"\x{41}+", ["AAA", "B"], false, false),
            ];
            foreach (var c in cases)
            {
                var r = JavaRegexCheck.Compare(c.Pattern, c.Samples, ignoreCase: c.IgnoreCase, dotAll: c.DotAll, javaExecutable: java);
                Check(r.JavaStatus!.StartsWith("Compared", StringComparison.Ordinal), c.Pattern + ": " + r.JavaStatus);
                foreach (var s in r.Samples)
                    Check(s.EmulatedMatched == s.JavaMatched && (s.JavaMatched != true || s.EmulatedGroups!.SequenceEqual(s.JavaGroups!)),
                        $"emulation agrees with Java for /{c.Pattern}/ on \"{s.Text}\"");
            }
        });
    }
}
