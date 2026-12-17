namespace ParserCore.Tests;

/// <summary>Operations implemented from the developer guide's operation table; all inputs are invented.</summary>
public static partial class CoreSuite
{
    private static string? Op(string expression, Dictionary<string, string?>? values = null, TimeZoneInfo? zone = null) =>
        EventExpressions.Evaluate(expression, values ?? new Dictionary<string, string?>(), 0, zone);

    private static void RegisterGuideOperations()
    {
        Test("Guide operations: strings, conditions and lookups", () =>
        {
            var row = new Dictionary<string, string?> { ["Note"] = "a/b#c", ["User"] = "LAB\\alice", ["Empty"] = null };
            Check(Op("__concatenateDeleting(\"x#/\",Note,\"#/\")", row) == "x#/abc", "characters are deleted from values, not from literals");
            Check(Op("__contains(Note,\"#\")", row) == "true" && Op("__contains(Empty,\"#\")", row) == "false");
            Check(Op("__containsFromList(Note,\"zz\",\"b#\")", row) == "true");
            Check(Op("__length(Note)", row) == "5" && Op("__length(Empty)", row) is null);
            Check(Op("__replaceFirst(\"a-b-c\",\"-\",\"+\")") == "a+b-c" && Op("__replaceFirst(\"k=7\",\"(\\\\w)=(\\\\d)\",\"$2:$1\")") == "7:k");
            Check(Op("__split(\"alpha beta gamma\",\" \",\"2\")") == "beta" && Op("__split(\"alpha\",\"\",\"\")") == "alpha" &&
                Op("__split(\"a::b\",\"::\",\"3\")") is null, "split counts from 1 and keeps the value when the delimiter is blank");
            Check(Op("__splitAsAddress(\"gw/198.51.100.9/x\",\"/\",\"2\")") == "198.51.100.9" && Op("__splitAsInteger(\"a,42\",\",\",\"2\")") == "42" &&
                Op("__splitAsLong(\"a,x\",\",\",\"2\")") is null);
            Check(Op("__regexTokenAsLong(\"size=9000000000\",\"size=(\\\\d+)\")") == "9000000000");
            Check(Op("__regexTokenFindAndJoin(\"id 4 id 7 id 9\",\"id (\\\\d)\",\"+\",\"[\",\"]\")") == "[4+7+9]");
            Check(Op("__regexTokenFindAndJoin(\"k=1\",\"(k)=(\\\\d)(x)?\",\".\",\"\",\"\")") == "k.1.", "groups that did not take part join as empty text");
            Check(Op("__regexTokenFindAndJoin(\"none\",\"(\\\\d)\",\",\",\"\",\"\")") is null);
            Check(Op("__ifTrueThenElse(__contains(Note,\"#\"),\"yes\",\"no\")", row) == "yes");
            Check(Op("__ifAorBThenElse(\"b\",\"a\",\"b\",\"hit\",\"miss\")") == "hit" && Op("__ifAorBThenElse(\"c\",\"a\",\"b\",\"hit\",\"miss\")") == "miss");
            Check(Op("__ifGreaterOrEqual(\"0\",\"0\",\"ok\",\"failed\")") == "ok" && Op("__ifGreaterOrEqual(\"-3\",\"0\",\"ok\",\"failed\")") == "failed" &&
                Op("__ifGreaterOrEqual(\"x\",\"0\",\"ok\",\"failed\")") == "ok" && Op("__ifGreaterOrEqual(Empty,\"0\",\"ok\",\"failed\")", row) is null,
                "equal counts, text counts as zero, a null operand gives null");
            Check(Op("__ifPositive(\"5\",\"up\",\"down\")") == "up" && Op("__ifPositive(\"0\",\"up\",\"down\")") == "down");
            Check(Op("__ifThenElseAddress(\"a\",\"a\",\"203.0.113.5\",\"x\")") == "203.0.113.5" && Op("__ifThenElseAddress(\"a\",\"b\",\"203.0.113.5\",\"x\")") is null);
            Check(Op("__oneOfHostName(\"192.0.2.10\",\"2001:db8::5\",\"gate-01\")") == "gate-01");
            Check(Op("__oneOfMac(\"\",\"00-1B-63-84-45-E6\")") == "00-1B-63-84-45-E6" && Op("__oneOfMac(\"zz\",\"00:1B:63:84:45:E6\")") is null);
            Check(Op("__oneOfNetBIOSName(\"\",\"\\\\\\\\HOST7\")") == "HOST7", "up to two leading backslashes are removed");
            Check(Op("__oneOfDateTime(\"\",\"1700000000000\")") == "1700000000000");
            Check(Op("__firstOfPositiveInteger(\"-1\",\"0\",\"12\",\"3\")") == "12" && Op("__firstOfPositiveInteger(\"0\")") is null);
            Check(Op("__extractProtocol(\"proto=udp/tcp\")") == "UDP" && Op("__extractProtocol(\"none\")") == "none");
            Check(Op("__convertMSDNSURL(\"(4)mail(7)example(3)org(0)\")") == "mail.example.org");
            Check(Op("__getProtocolNameFromString(\"6\")") == "TCP" && Op("__getProtocolNameFromString(\"tcp-ish\")") == "tcp-ish");
            Check(Op("__BASE64Decode(\"R2F0ZSBvcGVu\")") == "Gate open" && Op("__hexStringToString(\"476174\")") == "Gat");
            Check(Op("__foundScanHostName(\"[Unknown]\")") is null && Op("__foundScanHostName(\"scan-3\")") == "scan-3");
            Check(Op("__getTrendMicroHostName(User)", row) == "LAB" && Op("__getTrendMicroHostName(\"pc.example\")") is null &&
                Op("__getTrendMicroHostName(\"pc7\")") == "pc7");
            Check(Op("__getTrendMicroUser(User)", row) == "alice" && Op("__getTrendMicroUser(\"pc7\",\"nobody\")") == "nobody" &&
                Op("__getTrendMicroUser(\"a@b\",\"nobody\")") is null && Op("__getTrendMircoUser(User)", row) == "alice");
            Check(Op("__getXForceStringFor(\"1234\")") == "X-Force|1234" && Op("__getCVEStringFor(\"2026-0001\")") == "CVE|2026-0001");
            Check(Op("__getVulnerabilityCategory(1)") == "/scanner/device/openport" && Op("__getVulnerabilityCategory(5)") is null);
            Check(Op("__getOriginator(\"Destination\")") == "1" && Op("__getOriginator(\"other\")") == "-2147483648");
            Check(Op("__getOriginatorFromSourcePort(\"443\",1024)") == "1" && Op("__getOriginatorFromSourcePort(\"50000\",1024)") == "0");
            Check(Op("__getTypeEnumeration(\"Correlated\")") == "2" && Op("__getTypeEnumeration(\"aggregated\")") == "1" && Op("__getTypeEnumeration(\"x\")") == "0");
        });

        Test("Guide operations: numbers and addresses", () =>
        {
            Check(Op("__hexStringToLong(\"0x1F\")") == "31" && Op("__hexStringToLong(\"$ff\")") == "255");
            Check(Op("__longToString(\"255\",\"16\",\"4\")") == "00ff" && Op("__longToString(\"-10\",\"2\")") == "-1010" && Op("__longToString(\"77\")") == "77");
            Check(Op("__longToInteger(\"4294967297\")") == "1" && Op("__integerToLong(\"12\")") == "12");
            Check(Op("__safeToRoundedLong(\"2.5\")") == "3" && Op("__safeToRoundedLong(\"-2.5\")") == "-2" && Op("__parseSignedLong(\"+40\")") == "40");
            Check(Op("__divide(\"7\",\"2\")") == "4" && Op("__sum(\"1\",\"2.6\")") == "4" && Op("__subtract(\"10\",\"3\")") == "7" && Op("__product(\"3\",\"1.5\")") == "5");
            Check(Op("__toHex(\"48879\",\"8\")") == "0x0000BEEF" && Op("__toHex(\"48879\",\"3\")") == "0xEF", "odd lengths round down and high bits are dropped");
            Check(Op("__hourMinuteSecondsToSeconds(\"01:02:03\")") == "3723");
            Check(Op("__getNotZeroPort(\"0\")") is null && Op("__getNotZeroPort(\"x\")") is null && Op("__getNotZeroPort(\"8080\")") == "8080");
            Check(Op("__longToDot4QuadAddress(\"3405803781\")") == "203.0.113.5" && Op("__doubleToAddress(\"3405803781.0\")") == "203.0.113.5");
            Check(Op("__noDot4QuadStringsToAddress(\"198\",\"51\",\"100\",\"20\")") == "198.51.100.20" && Op("__noDot4QuadStringsToAddress(\"300\",\"1\",\"1\",\"1\")") is null);
            Check(Op("__noDotStringFormatToAddress(\"198051100020\")") == "198.51.100.20");
            Check(Op("__hexStringToIPV6Address(\"20010db8000000000000000000000042\")") == "2001:db8::42" && Op("__hexStringToIPV6Address(\"c0000205\")") is null);
            Check(Op("__byteArrayToIPv6(\"0x20010db8000000000000000000000042\")") == "2001:db8::42" && Op("__byteArrayToIPv6(\"2001:db8::7\")") == "2001:db8::7");
            Check(Op("__byteArrayToIPAddress(\"c0000205\")") == "192.0.2.5" && Op("__byteArrayToIPv6String(\"20010db8000000000000000000000001\")") == "2001:db8::1");
            Check(Op("__getIpV6AddressFromHighLow(\"2306139568115548160\",\"66\")") == "2001:db8::42");
            Check(Op("__getIPv4AddressEmbeddedInIPv6Address(\"::ffff:192.0.2.77\")") == "192.0.2.77");
            Check(Op("__reverseDottedDecimalAddressByteOrder(\"5.113.0.203\")") == "203.0.113.5");
            Check(Op("__getLongMACAddressByString(\"00:1b:63:84:45:e6\")") == "00:1b:63:84:45:e6");
        });

        Test("Guide operations: time stamps", () =>
        {
            var utc = TimeZoneInfo.Utc;
            var plus2 = TimeZoneInfo.CreateCustomTimeZone("Test+2", TimeSpan.FromHours(2), "Test+2", "Test+2");
            long Ms(int y, int mo, int d, int h, int mi, int s, int offsetHours = 0) =>
                new DateTimeOffset(y, mo, d, h, mi, s, TimeSpan.FromHours(offsetHours)).ToUnixTimeMilliseconds();
            string? date = EventExpressions.Convert("2026-03-04", "Date", "yyyy-MM-dd", plus2);
            string? time = EventExpressions.Convert("10:20:30", "Time", "HH:mm:ss", plus2);
            Check(Op("__createTimeStamp(D,T)", new()
            {
                ["D"] = date,
                ["T"] = time
            }, plus2) == Ms(2026, 3, 4, 10, 20, 30, 2).ToString(), "date and time combine in local time");
            Check(Op("__createTimeStampForOpsecStartTime(\"04Mar2026 10:20:30\")", null, plus2) == Ms(2026, 3, 4, 10, 20, 30, 2).ToString());
            Check(Op("__createTimeStampByStartTimeElapsed(\"04Mar2026 23:00:00\",\"02:00:05\")", null, utc) == Ms(2026, 3, 5, 1, 0, 5).ToString());
            Check(Op("__createTimeStampByHexEncodedTime(\"38020417081E\")", null, utc) == Ms(2026, 3, 4, 23, 8, 30).ToString(), "years since 1970, month 0-11");
            Check(Op("__createLocalTimeStampFromNTP(\"1700000000.250000\")") == "1700000000250");
            Check(Op("__createLocalTimeStampFromNanoSeconds(\"1700000000123456789\")") == "1700000000123");
            Check(Op("__createLocalTimeStampFromGMTSecondsMillis(\"1700000000\",\"5\")") == "1700000000005");
            Check(Op("__createLocalTimeStampFromSecondsMicrosZone(\"1700000000\",\"7000\",\"bogus\")") == "1700000000007", "an unknown zone name means GMT");
            Check(Op("__toLongTimeStamp(\"2026-03-04 10:20:30\")", null, plus2) == Ms(2026, 3, 4, 10, 20, 30, 2).ToString());
            Check(Op("__createOptionalTimeStampFromString(\"2026-03-04 10:20:30\")", null, utc) == Ms(2026, 3, 4, 10, 20, 30).ToString(), "the format defaults to yyyy-MM-dd HH:mm:ss");
            Check(Op("__parseMutableTimeStamp(\"Mar 04 2026 10:20:30\")", null, utc) == Ms(2026, 3, 4, 10, 20, 30).ToString());
            string? yearless = Op("__parseMutableTimeStamp(\"Mar 04 10:20:30\")", null, utc);
            Check(yearless is not null && DateTimeOffset.FromUnixTimeMilliseconds(long.Parse(yearless)).Year == DateTime.UtcNow.Year);
            Check(Op("__parseMutableTimeStampSilently(\"not a date\")") is null);
            Check(Op("__setYearToCurrentYear(\"0\")", null, utc) is string moved && DateTimeOffset.FromUnixTimeMilliseconds(long.Parse(moved)).Year == DateTime.UtcNow.Year);
        });

        Test("Guide operations: errors and the remaining unsupported names", () =>
        {
            foreach (string bad in new[] { "__hexStringToIPV6Address(\"abc\")", "__hourMinuteSecondsToSeconds(\"1:2\")", "__createTimeStampByHexEncodedTime(\"38\")", "__divide(\"1\",\"0\")" })
            {
                bool threw = false;
                try
                {
                    Op(bad);
                }
                catch (FormatException) { threw = true; }
                Check(threw, bad);
            }
            foreach (string pending in new[] { "__getManhuntPriority(\"1\",\"2\")", "__signedNumberToAddress(\"1\")", "__toLocalTimeStamp(\"x\")" })
            {
                bool unsupported = false;
                try
                {
                    Op(pending);
                }
                catch (NotSupportedException) { unsupported = true; }
                Check(unsupported, pending + " stays unsupported");
            }
            Check(EventExpressions.GuideOperationNames.Count >= 75);
        });

        Test("Approximated operations: device direction, normalized OS and time zone leave notes", () =>
        {
            var notes = new List<string>();
            using (EventExpressions.CollectNotes(notes))
            {
                Check(Op("__getDeviceDirection(\"Incoming\")") == "0" && Op("__getDeviceDirection(\"=>\")") == "1" && notes.Count == 0,
                    "the direction words the guide names need no note");
                Check(Op("__getDeviceDirection(\"egress\")") == "-2147483648" &&
                    notes.Single().StartsWith("__getDeviceDirection(\"egress\"): approximated as unknown", StringComparison.Ordinal));
                notes.Clear();
                Check(Op("__getNormalizedOS(\"ExampleOS 4/2\")") == "/Operating System/ExampleOS 4-2" && notes.Single().Contains("os.mappings.csv", StringComparison.Ordinal));
                notes.Clear();
                Check(Op("__getTimeZone(\"-0800\")") == "GMT-08:00" && notes.Single().Contains("agent.properties", StringComparison.Ordinal));
                notes.Clear();
                Check(Op("__getTimeZone(\"UTC\")") == "UTC" && notes.Count == 0, "a valid zone name is returned as given");
                Check(Op("__getTimeZone(\"Mars/Base\")") is null && notes.Single().Contains("does not recognise", StringComparison.Ordinal));
            }
            Check(Op("__getDeviceDirection(\"egress\")") == "-2147483648", "without a collector the operation still evaluates");

            const string parser = "regex=(\\\\S+) (.*)\ntoken.count=2\ntoken[0].name=Dir\ntoken[1].name=Os\n" +
                "event.name=__stringConstant(\"gate\")\nevent.deviceDirection=__getDeviceDirection(Dir)\nevent.deviceCustomString1=__getNormalizedOS(Os)\n";
            var preview = EventPipeline.Evaluate(parser, "egress ExampleOS");
            Check(preview.Complete, "approximation notes do not make the event incomplete: " + string.Join("; ", preview.Diagnostics));
            Check(preview.Diagnostics.Count(d => d.Contains("approximated", StringComparison.Ordinal)) == 2, string.Join("; ", preview.Diagnostics));
            Check(preview.Fields["event.deviceCustomString1"] == "/Operating System/ExampleOS");
        });
    }
}
