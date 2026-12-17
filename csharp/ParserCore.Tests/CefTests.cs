namespace ParserCore.Tests;

public static partial class CoreSuite
{
    private static void RegisterCef()
    {
        Test("CEF events: header, extension keys, escaping, dates and additional data", () =>
        {
            var e = CefEvents.Parse(@"<134>Dec 14 09:15:02 fw-01 CEF:0|Acme|Edge Gateway|4.2|100|Login failed|7|src=192.0.2.7 spt=51123 dst=198.51.100.4 dpt=443 " +
                @"suser=alice msg=Bad password\=x\nretry cs1Label=Zone cs1=dmz rt=Dec 14 2026 09:15:02 UTC sourceServiceName=web act=blocked path=C:\\temp");
            Check(e.Complete, string.Join("; ", e.Diagnostics));
            var f = e.Fields;
            Check(f["event.deviceVendor"] == "Acme" && f["event.deviceProduct"] == "Edge Gateway" && f["event.deviceVersion"] == "4.2");
            Check(f["event.deviceEventClassId"] == "100" && f["event.name"] == "Login failed" && f["event.deviceSeverity"] == "7");
            Check(f["event.sourceAddress"] == "192.0.2.7" && f["event.sourcePort"] == "51123" && f["event.destinationPort"] == "443");
            Check(f["event.sourceUserName"] == "alice" && f["event.message"] == "Bad password=x\nretry", "\\= and \\n are unescaped; spaces stay in values");
            Check(f["event.deviceCustomString1Label"] == "Zone" && f["event.deviceCustomString1"] == "dmz");
            Check(f["event.deviceReceiptTime"] == new DateTimeOffset(2026, 12, 14, 9, 15, 2, TimeSpan.Zero).ToUnixTimeMilliseconds().ToString(System.Globalization.CultureInfo.InvariantCulture),
                "CEF dates become milliseconds");
            Check(f["event.sourceServiceName"] == "web" && f["event.deviceAction"] == "blocked", "full field names work as keys");
            Check(f["additionaldata.path"] == @"C:\temp" && e.Diagnostics.Any(d => d.Contains("Unknown extension key 'path'", StringComparison.Ordinal)),
                "unknown keys become additional data with a note");
            Check(e.Diagnostics.Any(d => d.StartsWith("Ignored the text before CEF:", StringComparison.Ordinal)), "the syslog prefix is reported");

            var pipes = CefEvents.Parse(@"CEF:0|Acme|Proxy \| Cache|1.0|200|Request \\ allowed|3|request=https://example.com/a?b\=1");
            Check(pipes.Fields["event.deviceProduct"] == "Proxy | Cache" && pipes.Fields["event.name"] == @"Request \ allowed" &&
                pipes.Fields["event.requestUrl"] == "https://example.com/a?b=1");

            var bad = CefEvents.Parse("CEF:0|Acme|Edge|1|100|Name only");
            Check(!bad.Complete && bad.ParseState == "Malformed header");
            var date = CefEvents.Parse("CEF:0|Acme|Edge|1|100|x|High|rt=yesterday end=1765703702000");
            Check(!date.Complete && date.Diagnostics.Any(d => d.StartsWith("rt=yesterday", StringComparison.Ordinal)) && date.Fields["event.endTime"] == "1765703702000",
                "an unreadable date is an error; milliseconds pass through");
            var warnings = CefEvents.Parse("CEF:0|Acme|Edge|1|100|x|Severe|msg=a=b c\\qd");
            Check(warnings.Complete && warnings.Diagnostics.Any(d => d.Contains("Severity 'Severe'")) &&
                warnings.Diagnostics.Any(d => d.Contains("escaped as \\=")) && warnings.Diagnostics.Any(d => d.Contains("\\q is not a CEF escape")));
            Check(!CefEvents.Parse("Dec 14 plain syslog").Complete);
            Check(CefEvents.Evaluate("CEF:0|A|B|1|1|n|1|src=192.0.2.1\n\nCEF:0|A|B|1|2|m|1|dst=192.0.2.2\n").Count == 2, "one event per non-empty line");
        });
    }
}
