# Parser formats and extra processors

The cross-platform workbench supports authoring, token discovery, event preview,
offline batch testing for six connector
parser families: regex, JSON, delimited, key-value, XML and database. All
evaluators live in `ParserCore` without external NuGet packages and run locally.

## Family detection

`ParserInspection.Inspect` classifies a `.properties` file using its property
keys and explicit connector parser filename suffixes. Parent directory names are
ignored. Mixed-family configurations (such as `regex` combined with
`key.delimiter`) and unknown files remain inspectable, but event evaluation
marks them incomplete rather than guessing a parser type.

| Family | Typical file suffixes | Primary properties | Example |
| --- | --- | --- | --- |
| Regex | `.sdkrfilereader.properties` | `regex` | `examples/demo.sdkrfilereader.properties` |
| JSON | `.jsonparser.properties`, `.sdkjsonfilereader.properties` | `trigger.node.location`, `token[n].location` | `examples/json/cloud-audit.jsonparser.properties` |
| Delimited | `.sdkfilereader.properties` | `delimiter`, `delimited.delimiter` | `examples/formats/firewall-csv.sdkfilereader.properties` |
| Key-value | `.sdkkeyvaluefilereader.properties`, `.keyvalueparser.properties` | `key.delimiter`, `key.value.delimiter` | `examples/formats/sysmon-kv.sdkkeyvaluefilereader.properties` |
| XML | `.xmlparser.properties`, `.sdkxmlfilereader.properties` | `trigger.node.location`, `namespace[n].*`, XPath `/@`, `[@` and `//` | `examples/formats/windows-event.xmlparser.properties` |
| XML (XQuery) | `.xqueryparser.properties` | `trigger.node.expression` | `examples/formats/scan-report.xqueryparser.properties` |
| Database | `.sdkdatabase.properties`, `.sdkibdatabase.properties`, `.sdktbdatabase.properties` | `query` | `examples/formats/audit-db.sdkdatabase.properties` |
| SNMP | `.snmptrap.properties`, `.sdksnmptrap.properties` | `trap.types`, `token[n].oid` | `examples/formats/door-access.sdksnmptrap.properties` |

Without a file name (a pasted parser), some locations fit both JSON and XML. URL-style
keys (`http://...`) and keys that start with `@` (`@odata.type`, `@timestamp`) are JSON
keys, not XPath. A parser whose locations are only plain absolute paths such as
`/Event/System/EventID` is treated as JSON unless the Message sample is an XML
document; then the main window evaluates it as XML (`ParserInspection.SampleFamilyHint`).
Save it with a `.xmlparser.properties` name to make the choice permanent.

XML configurations can use dotted node paths as well as XPath:

- `unique.element.path=root.children(Event)` selects each event element.
- Token locations walk from the event element: `child(System).child(EventID).text`,
  `child(Data){attribute(Name)=Port}.text`, `attribute(xsi:type)`,
  `parent.attribute(id)`, `child(Item)[2].cdata`, `element` (outer XML).
- Filters compare a relative path with `=`, `!=`, `.In."a,b"` or
  `.Matches."regex"`. An unprefixed name matches the local name in any namespace.

The XML event location editor reads and writes whichever key the parser uses
(`trigger.node.location` for XPath, `unique.element.path` for node paths).
A duplicate token name produces a warning; the last non-null value wins.
`examples/formats/waf-report.*` shows node paths with expected
fields.

## XQuery parsers

XQuery parsers (`*.xqueryparser.properties`) are previewed by the XML evaluator:

- `trigger.node.expression` selects the event nodes; each node is one event. A
  relative trigger (`Event`, `Events/Event`) is read from the document node and,
  if that finds nothing, from the document element.
- `hop.node.count`, `hop.node[n].name` and `hop.node[n].expression` name nodes on
  the way to the trigger. A later expression refers to them as `$name`. Hops the
  trigger depends on are iterated like nested loops; any other hop takes the match
  that contains the event (else the first match).
- `$root` is the document. `root.nodes=name` renames it; the connector can supply
  more than one document there, but the preview has only one, so further names
  stay empty (with a warning).
- `token[n].expression` is evaluated from `token[n].node`: the trigger node when
  it is empty or `.`, else a hop name or `root`. The trigger node is also
  `$` + `trigger.node.name`, or the last element name of the trigger path.
- `namespace[n].prefix=default` declares the document's default namespace, so
  unprefixed names match it.
- `extraevent.count` and `extraevent[n].filename` run more XQuery parsers on the
  same document. The file is the name plus `.xqueryparser.properties`, resolved
  under the parser's folder (a leading folder equal to that folder's name is
  also tried without it). Their events follow the main parser's.

The preview evaluates XPath 1.0 with these variables. It translates the XQuery
that connector parsers commonly use: value comparisons (`eq`, `ne`, `lt`, `le`,
`gt`, `ge`), the `fn:` prefix and top-level comma sequences (as unions). It also
evaluates `exists`, `empty`, `lower-case`, `upper-case`, `ends-with`,
`string-join`, `matches` and `replace`. FLWOR (`for`, `let`), `if … then … else`
and element constructors are reported as not evaluated. When an expression
selects several nodes, the first one is the value. Confirm results in the
connector.

## JSON parsers

JSON parsers select each event root with `trigger.node.location` (`/` for a
single object per event, or an array path such as `/records` when one document
contains multiple events). Each token uses `token[n].location` relative to the
trigger node or from the document root. When an array trigger is used, envelope
fields outside the array fall back to the document root.

Optional properties include `token[n].isarray=true` to join array elements and
`additionaldata.enabled=true` to expose unmapped leaf values as
`additionaldata.*`. Escaped JSON pointer segments (`~1`, `~0`) and literal keys
containing `/` (such as Azure `http://schemas.microsoft.com/identity/claims/...`
keys) are both supported.

### JSON token formats

Three `token[n].format` values change what a JSON token holds. They come from the
"Create custom SmartConnectors" guide for 26.4; where the guide's text and its examples
disagree, the preview follows the examples and the shipped parsers, as noted below.

- `__uri()` writes every leaf below the node as `path:value`, joined with `|/`. The path
  starts with the node's own name (the last segment of the location) and adds each object
  key; array items add nothing. Values are JSON text, so strings keep their quotes:
  `actors/name:"carol"|/actors/kind:"User"|/actors/size:3`. Regular expressions then pick
  values from that text. The guide's own example leaves out the node name; shipped parsers
  rely on it, so the preview writes it.
- `__collection(keyField, withPrefix, withPostfix, keyFieldMapFileName)` turns an array of
  objects into named tokens. For each object, the value of `keyField` is the key, and each
  other member becomes a token named `[node->]key[->member]`: `withPrefix` adds the node's
  name and `withPostfix` the member's (both default to `true`). The optional map file holds
  `key,name` lines that replace raw keys with readable names; it is read from the parser's
  folder, then from the dependency root. The array token itself has no value, the mappings
  use the generated names (for example `event.sourceUserName=Owner` for
  `{"Name":"Owner","Value":"dana"}` with `__collection(Name,false,false)`), and on a node that
  is not an array the format is ignored. The guide's text puts spaces around `->`; its
  examples do not, and neither does the preview. String values are the text; objects and
  arrays are JSON. Because the names depend on each event's array, a mapping that names one
  this event lacks reads as null, with a note, rather than failing the event.
- `__subParse(mapFileName)` runs a sub-parser chosen by the token's value. The map file
  (`key,name` lines, from the parser's folder or the dependency root) gives a name for each
  value; `name.jsonparser.properties`, beside the map file or under the dependency root,
  then parses the same event node, and its fields are merged over the parent's. The token
  keeps its value. A value the map lacks leaves the parent event as it is, with a note, as
  the connector logs an error and goes on; a mapped sub-parser that cannot be found or
  loaded makes the preview incomplete. Sub-parsers need a dependency root.

Example (invented): `token[0].location=kind`, `token[0].format=__subParse(cloud.subparsers.map.csv)`,
with the line `7,storage/storage.audit` in the map, sends events whose `kind` is 7 to
`storage/storage.audit.jsonparser.properties`, which typically sets
`trigger.node.location=/` and reads the same object.

Open **Tokens…** in JSON mode to edit `trigger.node.location` and token paths in
`JsonTokensDialog`, or use **Discover from JSON** to populate leaf paths from
**Message**. Both **Message** and **Test log file…** accept single JSON objects,
top-level arrays and line-delimited JSON (NDJSON, one JSON object per line);
when multiple JSON events are loaded into **Message**, **Event preview / tests…**
provides an **Event 1 of N** stepper to inspect each event. If an existing JSON
parser declares duplicate `token[n].name` entries, local evaluation still runs
using the last non-null match per token name and reports the exact colliding
token indices as warnings in **Diagnostics**.

## Delimited parsers

Delimited parsers read `delimiter` (or `delimited.delimiter`), optional `quote`
(default `"`, or `quote=none` to disable quoting), `trim.tokens` and
`comments.start.with`. Tokens address 0-based columns by index or explicit
`token[n].location`.

Open **Tokens…** to configure separator, quote and trimming options in
`StructuredTokensDialog` and extract sample column values from **Message**.

## Key-value parsers

Key-value parsers read `key.delimiter` (default space; multi-character delimiters
such as `&&` are supported), `key.value.delimiter` (default `=`), `trim.tokens`
(default `true`), `keyvalue.casesensitive` / `casesensitive` / `Casesensitive`,
`concatenatevalues` and `additionaldata.enabled`. Quoted values containing
delimiters or escaped quotes are preserved.

Each token matches a source key named by `token[n].location`, `token[n].key` or
`token[n].name`. Set `concatenatevalues=true` to combine duplicate keys with
commas instead of retaining only the last value.

## XML parsers

XML parsers use `trigger.node.location` to locate each event element (such as
`/` or `/Events/Event`) and optional `namespace[n].prefix` / `namespace[n].uri`
declarations. Token locations accept relative or absolute XPaths to elements and
`@attribute` values. Default-namespaced documents (`xmlns="..."`) also resolve
via local-name fallback when plain element paths are written.

For safety, XML parsing disables DTDs and external entities
(`DtdProcessing.Prohibit`, `XmlResolver = null`, zero entity expansion and a
4 MB input limit). In **Test log file…**, container documents whose root
contains repeated child elements of the same name split into one batch entry per
event element while preserving root attributes and namespaces. **Suggest
parser…** selects XML mode automatically when sample input begins with `<`.

## Database parsers

Database parsers configure a SQL statement in `query` and map result-set column
names in `token[n].location`, `token[n].column` or `token[n].name`. Optional
`additionaldata.enabled=true` exposes unmapped columns.

The workbench does not execute SQL or open JDBC connections. Paste sample rows
into **Message** (or load a file in **Test log file…**) as JSON objects or
arrays, CSV with a header row, or key=value lines. **Discover from sample**
reads sample columns and can also extract projected column names and aliases from
`SELECT ... FROM`. Event preview adds a diagnostic noting that database rows are
simulated offline.

Most shipped database parsers declare no tokens at all: their mappings name the
query's result columns directly (`event.sourceUserName=BADGE_USER`). Without
`token.count` or `token[n]` keys, the workbench takes the columns of the SELECT list
(aliases, `CAST(... AS name)`, `EXTRACT(... FROM ...)` kept whole) as the tokens, plus
the connector's `_DB_*` values that the mappings use (`_DB_HOST` and others; the
connector fills them at run time, so add them to the sample row to preview them).
Columns match without regard to case, as JDBC column labels do; sample-row columns
outside the SELECT list pass through; and a column the query does not return reads as
null with a note, so `__oneOf(EVENT_LABEL,NOTE)` falls through to the column that
exists. With declared tokens, an unknown reference is still an error.

Worked example (invented): a badge-audit table.

```properties
query=SELECT ev_time, LOWER(badge_user) AS badge_user, gate.gate_ip GATE_IP \
    FROM badge_audit gate WHERE ev_time > ?
event.deviceVendor=__getVendor("Example Badges")
event.sourceUserName=BADGE_USER
event.destinationAddress=gate_ip
event.deviceHostName=_DB_HOST
```

The sample row `{"EV_TIME":"2026-01-15","BADGE_USER":"alice","GATE_IP":"192.0.2.44"}`
gives `sourceUserName=alice` and `destinationAddress=192.0.2.44`; Diagnostics notes that
`_DB_HOST` comes from the connector.

## SNMP trap parsers

SNMP trap parsers come in two forms, both named after the trap type `N` they
receive:

- `sdksnmp.N.snmptrap.properties` fills the tokens in varbind order: varbind 0
  is `token[0]`. Traps whose `Trap Type` is not `N` are skipped.
- `sdksnmp.N.sdksnmptrap.properties` lists the trap types to capture in
  `trap.types` (for example `trap.types=0,1,6`), which must come before
  `token.count`, and names each token's varbind with `token[n].oid`. A varbind
  whose OID adds an instance suffix (`1.3.6.1.4.1.32473.2.1.3.0` for
  `token[n].oid=1.3.6.1.4.1.32473.2.1.3`) also matches. `trap.types` or any
  `token[n].oid` identifies the family when the file has no name yet.

The connector receives traps over UDP; the preview reads them from text pasted
into **Message**, in either of two styles:

```text
Received SNMPv1 trap
    Generating Agent : 192.0.2.40
    Trap Type : 6
VarBind #0
    1.3.6.1.4.1.32473.2.1.1.0
    StringValue: dc-north-01
```

```text
.1.3.6.1.4.1.32473.2.1.1.0 = STRING: "dc-south-02"
.1.3.6.1.4.1.32473.2.1.5.0 = IpAddress: 203.0.113.9
```

The first is the dump the connector logs for a trap it is not configured for;
`StringValue` is used, not the Java byte-array `Value`. The second is one
`OID = value` line per varbind, as snmptrapd prints them; type prefixes and
quotes are removed. An empty line or a `Received SNMP` line starts the next
trap, and each trap is one event. The working-setting field edits `trap.types`;
**Tokens…** discovers the varbind OIDs of the first trap and writes
`trap.types` before `token.count`. Warnings note a `trap.types` placed after
`token.count`, OID tokens without `trap.types`, and varbinds that no token reads.

## Chaining formats with extra processors

A parent parser (such as a syslog regex parser placing the payload in
`event.message`) can chain downstream processors via **Severity / processors…**:

```properties
extraprocessor.count=1
extraprocessor[0].type=json
extraprocessor[0].filename=syslog-payload.jsonparser.properties
extraprocessor[0].field=event.message
extraprocessor[0].flexagent=true
extraprocessor[0].clearfieldafterparsing=false
extraprocessor[0].overrideeventmappings=true
```

Local evaluation supports `json`, `regex`, `delimited`, `keyvalue`,
`standardkeyvalue`, `xml` and `map` processors. Set **Dependency root** in
**Event preview / tests…** (or save the parser before opening **Test log
file…**) so relative filenames resolve beneath that directory.

When `filename` omits the extension, `MapFileProcessor.Inspect` checks standard
family suffixes (`.jsonparser.properties`, `.sdkrfilereader.properties`,
`.sdkfilereader.properties`, `.keyvalueparser.properties`,
`.xmlparser.properties`, `.properties`). For `standardkeyvalue`, `key.delimiter`
defaults to `,` if omitted in the referenced file. `field` defaults to
`event.message`; `overrideeventmappings=false` retains non-null parent values;
`clearfieldafterparsing=true` removes the source field after downstream parsing.
Conditional processor rules (`conditionfield`, `conditiontype` and
`conditionvalues`) are evaluated before running each processor; non-matching
processors are skipped cleanly in the trace. Nested processor depth is bounded
to 8 levels, and paths outside the dependency root are rejected.

## Workbench features for multi-format editing

- **New…** (`NewParserDialog`) provides starter configurations and sample
  messages for all six parser families.
- **MainWindow** adapts tab headers, sync buttons and regex-only options to the
  active parser family and provides resizable `GridSplitter` panes for multi-line
  JSON and XML payloads.
- **Event preview / tests…** includes **Previous event** and **Next event**
  controls to inspect every event emitted from JSON array triggers, multi-event
  XML documents and multi-row database samples.
- On Linux/X11 and WSLg, Avalonia runs with `X11PlatformOptions.OverlayPopups`
  enabled so tooltips and dropdowns render inside the window overlay without
  XWayland/RDP popup resize artifacts.

## Worked examples

- `examples/json/cloud-audit.jsonparser.properties` (`.jsonl`, `.expected.json`):
  standalone JSON parser with `additionaldata.enabled=true` and conditional maps.
- `examples/json/syslog-json.sdkrfilereader.properties` with
  `syslog-payload.jsonparser.properties`: syslog regex header delegating a JSON
  body via `extraprocessor[0].type=json`.
- `examples/formats/firewall-csv.sdkfilereader.properties` (`.log`,
  `.expected.json`): quoted CSV delimited parser.
- `examples/formats/sysmon-kv.sdkkeyvaluefilereader.properties` (`.log`,
  `.expected.json`): multi-character `&&` key-value parser with additional data.
- `examples/formats/windows-event.xmlparser.properties` (`.xml`,
  `.expected.json`): multi-event XML parser with element and `@attribute` XPaths.
- `examples/formats/waf-report.xmlparser.properties` (`.xml`, `.expected.json`):
  node-path XML parser (`unique.element.path`, `child(...)`, filters,
  `attribute(...)`, `parent`) for a fictional web application firewall report.
- `examples/formats/scan-report.xqueryparser.properties` (`.xml`): XQuery parser
  for a fictional scanner report with hop nodes, `token[n].node`, a default
  namespace, `ne`, `fn:upper-case` and a `$root` lookup by reference.
- `examples/formats/audit-db.sdkdatabase.properties` (`.json`,
  `.expected.json`): database parser tested offline against JSON sample rows.
- `examples/formats/door-access.sdksnmptrap.properties`
  (`door-access-traps.log`): SNMP trap parser for a fictional badge-access
  controller, with OID tokens, `trap.types=6` and traps in both input styles
  (one of another type, which is skipped).
- `examples/formats/syslog-kv.sdkrfilereader.properties` with
  `syslog-kv-detail.keyvalueparser.properties`: syslog regex delegating a
  key-value body via `extraprocessor[0].type=keyvalue`.

## Scope

Local evaluation is an offline authoring preview, not the connector
runtime. Live JDBC queries, SNMP reception (UDP, SNMPv3 security, MIB lookups), arbitrary undocumented `__`
operations, `RegexToken` substitutions and connector-specific multiline ingestion
are not executed locally. Always validate saved `.properties` files in the
target connector before production deployment.
