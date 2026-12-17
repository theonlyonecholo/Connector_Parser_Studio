# User guide — Connector Parser Studio

For version 2.0 platform setup and toolbar differences, see the [cross-platform guide](CROSS_PLATFORM.md).
The original WinForms edition runs on Windows with .NET 10 Windows Desktop Runtime.
The new Avalonia edition also runs on Linux; its prepared packages include the runtime.
All application text and offline help are English. Native Windows dialogs use the system language.

Hover over controls for hints; press **F1** for contextual, searchable offline help.
The following reference reproduces the eleven core help topics and the cross-platform workbench topic (editors, files and layout); F1 help also has topics for parser formats, JSON, the field catalog, presets, regex elements and configuration checks, schema profiles, the Java regex check and appearance.

## Getting started: from log to event

```text
A parser describes how to turn original log text into a structured connector event. The regex recognizes text, tokens name captured values, and mappings assign them to event.* fields.

Processing overview
1. The connector receives a record. Input handling and multiline assembly depend on the connector type.
2. The main regex divides the message into capturing groups.
3. token[n].name/type/format specifies each value's name, data type and optional format.
4. Optional submessages distinguish body variants using a message ID and additional regex patterns.
5. event.* mappings assign values to target fields; operations can convert or supplement them.
6. Severity mapping normalizes severity. Extra processors can invoke additional parsers or mappings.
This explains the configuration components, not every internal connector stage.

Your first parser
1. Open a .properties file or edit the initial example.
2. Paste a log into Message and enter a decoded expression in Regex.
3. Press F5, inspect groups and choose Tokens from regex.
4. Configure types and event mappings.
5. Try several logs with Test log file, then Save.

Example
Message: status=404 message=Resource missing
Regex: status=(\d+) message=(.*)
Group 1 contains 404; group 2 contains Resource missing.
Map Status to event.deviceSeverity and Message to event.message.

A successful local test confirms regex matches, not the complete correctness of the connector event. Verify the parser in the target connector before deployment.
Reference: FlexConn_DevGuide.pdf, pp. 69–76.
```

## Regex, Message and the debugger

```text
Message is the original text being tested. Regex is the pattern used to recognize it. Long expressions wrap visually without inserting newlines into their content.

Basic syntax
- \d = digit, \s = whitespace, \S = non-whitespace character, . = any character except a newline in the usual mode.
- + means one or more, * zero or more, ? optional, {2} exactly twice.
- [A-Z] selects a character from a range; A|B selects an alternative.
- ^ and $ mark line/input boundaries depending on the mode.
- (...) captures a value and adds a group. (?:...) groups an expression without a token.
- (.*) is very broad; prefer a more specific pattern for a known field.

Highlighting captures
Click inside a capturing group to highlight its captures in blue in Message. For nested groups, the innermost capturing group is selected.
An unmatched group differs from an empty capture. Empty captures show a position but have no text to highlight. Click navigation does not support conditional or balancing groups.

Options
- Automatic: refresh after a typing pause. When disabled, press F5.
- IgnoreCase (i): ignore letter case.
- Multiline (m): change ^ and $ to work with individual lines; this does not combine logs. When Message has several lines and the regex uses ^ or $, the preview turns Multiline on by itself and says so in the status line, so each line is tested as one event, as the connector does. Untick it to test Message as one text; your choice is kept until another message is loaded.
- Singleline (s): allow the dot to match newlines.
- Entire message: require the regex to cover the whole input. Otherwise the preview can find multiple partial matches. File testing always requires the entire message.
- Trim spaces/tabs: remove spaces and tabs from both ends for the preview; capture positions still refer to the original text.
- Timeout ms: limit individual regex operations so a complex expression cannot block the preview indefinitely.
- Stop: request cancellation; a running regex finishes or reaches its timeout.
The i/m/s, Entire message and Trim switches are preview settings. Configure flags and trim.message in the properties file for the actual parser.

Debug table
- Match = match sequence number.
- Group 0 = entire match; Group 1 = token[0].
- Capture = sequence number of repeated captures within a group.
- Success = whether the group captured a value.
- Position = zero-based UTF-16 index; Length = number of UTF-16 units. An unmatched group has position -1.
- Value = captured text.
Click a row to highlight that capture; arrows navigate captures, not backtracking steps.
In the cross-platform workbench the reverse also works: click inside a highlighted value in Message to select its capture or token row (JSON, XML and other structured parsers too); the innermost value wins.
```

## Properties configuration and saving

```text
The configuration is a text file of key=value properties. Keys are case-sensitive. Comments begin with # or !. The last definition of a duplicate key wins. A trailing backslash can continue a value on the next line.

Two representations of a regex
In the Regex field: status=(\d+) message=(.*)
In .properties: regex=status=(\\d+) message=(.*)
Properties has its own escaping, so backslashes are doubled. Write regex to configuration escapes automatically; Load regex from configuration decodes the value.

Minimal configuration example
regex=status=(\\d+) message=(.*)
token.count=2
token[0].name=Status
token[0].type=String
token[1].name=Message
token[1].type=String
event.deviceSeverity=Status
event.message=Message
severity.map.high.if.deviceSeverity=400..599

Opening and saving
In the cross-platform edition, choose Parser → Open parser… to load a configuration and its main parser setting.
- Save writes the current configuration; Save as… chooses another file.
- If the working setting differs from the configuration, the application asks which value to use.
- Applying a dialog updates the editor; only Save writes the file.
- Several windows can run at once; if another window or editor changed the parser file after you opened or last saved it, Save asks before overwriting it (Cancel, then Save as…, keeps both versions).
- Settings such as fonts and recent files are shared: the last window to save them wins.
Load regex from configuration replaces the working expression with the configured value. Write regex to configuration updates the regex property, not the tokens. After changing groups, check token.count, names and dependent references.

Encoding
Properties files are read as Latin-1 or using their BOM. ASCII export with Unicode escapes preserves international characters. This is separate from the log file encoding setting.

Undo and redo
- Ctrl+Z: undo up to 100 text edits in the active field.
- Ctrl+Y / Ctrl+Shift+Z: redo. A new edit discards the redo branch.
- History is not saved to disk. Opening another parser resets it.
- Generated changes can be undone in the main configuration field. History does not cover structural tree or table operations.

Reference: guide, pp. 69–71; history and saving details describe this application.
```

## Cross-platform workbench: editors, files and layout

```text
Layout
The main window has three panes: Message, the working pattern (Regex, JSON trigger location, delimiter or query) and the lower work area with the options, actions, status line and result tabs.
Drag a splitter to give a pane more room. Every pane keeps a minimum height, so dragging never pushes another pane out of the window. Double-click a splitter to restore the default layout. Pane heights are remembered between sessions as proportions of the window.

Line numbers and caret position
Configuration .properties and every other properties editor show line numbers. The right end of the status line shows the caret line and column of the editor you are working in, for example Configuration · Ln 200, Col 1.
In Diagnostics, double-click a line that cites a configuration line to open Configuration .properties with that line selected. Check configuration citations ("Line 12 · …"), duplicate keys ("lines 4, 9", first line) and configuration load errors jump; reports that cite a Message line (JSON, delimited or key-value input) do not.

Find, Replace and copy
Right-click any editor (Message, the working pattern, Configuration .properties, Diagnostics) for:
- Find… (Ctrl+F) and Replace… (Ctrl+H). Enter or F3 finds the next match, Shift+F3 the previous one, Esc closes the search bar. A short selection becomes the search text. Read-only editors such as Diagnostics offer Find only.
- Copy, Copy all and Select all, plus Cut and Paste where the text is editable.
- Zoom in, Zoom out and Reset zoom.

Text size
To make the editor text larger or smaller, hold Ctrl and turn the mouse wheel, or press Ctrl+plus or Ctrl+minus; Ctrl+0 returns to the default size. The size applies to every editor and is saved like the Fonts setting.

Token and field lists
In the token and field lists (Regex captures, JSON/XML/CSV tokens, Regex elements, JSON/XML/CSV fields), Ctrl+C copies the selected row. Right-click for Copy row, Copy value (the full value, never shortened like the row text) and Copy all rows.

Message files
After Load message…, the title bar shows Message: <file> after the parser name, and the Message label names the file; hover the label for its full path.
- The name is marked (edited) once Message no longer matches the file; undoing back to the loaded text removes the mark. The file itself is never changed.
- A typed, pasted or template message shows no file name.
- Reload message, next to the Message label, reads the loaded file again, for example after it changed on disk. If Message was edited, it asks before discarding the edits.

Recent files
Recent… in the File group lists up to ten recent parsers and ten recent message files, newest first, with the folder beside each name.
- Missing files are marked and cannot be opened.
- Opening a recent parser asks about unsaved changes first.
- Clear recent files empties both lists.
The list, the theme, the fonts and the pane layout are stored per user under the local application-data directory / ConnectorParserStudio and are used again at the next start.
```

## Tokens and data types

```text
A token is a named value from a capturing group. The first group corresponds to token[0], the second to token[1]; token.count specifies the count. The name is used in mapping references. The type should match the target event field.

Tokens from regex
The generator creates one row per capturing group. Group 0 and (?:...) do not create tokens.
- Existing metadata is reused by index; check name meanings after reordering groups.
- Names must be nonempty and unique.
- Apply also writes the main regex and removes surplus tokens. It does not rename references in mappings or submessages.
Message snippet shows raw token text from the first match in the current message. For repeated groups, it shows the last capture. The preview uses the main debugger settings, distinguishes empty and unmatched tokens, and does not convert types. Hover over a cell for a longer snippet. Snippets are not saved into the parser.

Types
- String: text, such as a user name or message.
- Integer: whole number from -2147483648 to 2147483647, such as a port.
- Long: whole number from -9223372036854775808 to 9223372036854775807.
- Double: decimal number; the guide documents it for event domain field sets (p. 204).
- IPAddress: IPv4; IPv6 with ipv6.aware=true. Check the configuration before switching a parser to IPv6.
- IPv6Address: the guide specifies 16 bytes represented as 32 hexadecimal characters.
- MacAddress: MAC address, e.g. 00:06:3E:22:51:B9, also with hyphens.
- Date: date; suggested default MM/dd/yyyy.
- Time: time of day; suggested default HH:mm:ss.
- TimeStamp: date and/or time; for example yyyy-MM-dd HH:mm:ss.
- RegexToken: further extraction by substitution, such as s/From: (.*)/$1/.

Choosing a type and format
The Type column provides a list. Date, Time, TimeStamp and RegexToken supply a suggestion when Format is empty. Existing formats are preserved: check them after changing type. Unknown types from the original file remain in the list.
Format builder opens the helper for the selected row. You can also enter a format directly in the table. An empty format removes token[n].format on export.
The local regex debugger shows raw captures; it does not perform these type conversions.

Destination length
A String token can extract text of any length, but the ArcSight ESM and ArcSight Logger destinations accept at most 4,000 characters for a String value.
In the cross-platform edition, token and capture rows show each value's length; a String value (or one without a type) longer than 4,000 characters is flagged with ⚠, and the status line, Diagnostics, Event preview and Test log file report it.
Lengths count UTF-16 characters, as Java does. For a repeated regex group only the last capture, the value the connector receives, is checked.

Reference: guide, pp. 71, 196–197 and 204.
```

## Date, time and RegexToken formats

```text
A format tells the connector how to read a token value. It is not a regex. It uses Java symbols, not .NET formatting.

Format builder
Choose a template and edit Format. Clicking a symbol inserts it at the cursor or replaces selected text.
- Apply format returns the value to the token row.
- Clear format empties the field; Cancel discards the draft.
- Ctrl+Z undoes text edits.

Common symbols
- yyyy year, MM numeric month, MMM abbreviated month name, dd day of month.
- HH hour 0–23, hh hour 1–12 with a for AM/PM, kk hour 1–24, KK hour 0–11.
- mm minutes, ss seconds, SSS milliseconds. Take care with MM versus mm!
- EEE day of week, G era, w week of year, W week of month, D day of year, F day of week in month.
- z time zone name, Z numeric RFC 822 time zone (e.g. +0200).
- Enclose literal text in single quotes: 'T' or 'at'. Two single quotes represent one literal single quote.

Example values → formats
2026-10-14 09:30:05 → yyyy-MM-dd HH:mm:ss
2026-10-14T09:30:05+0200 → yyyy-MM-dd'T'HH:mm:ssZ
09:30:05.123 → HH:mm:ss.SSS
Oct 14 09:30:05 → MMM dd HH:mm:ss
Oct 14 2026 09:30:05.123 GMT+02:00 → MMM dd yyyy HH:mm:ss.SSS zzz (CEF; zzz may also be UTC, PST or +0200)
Syslog without a year requires supplying one through mapping, e.g. __useCurrentYear. Verify the month-name language and time zone in the connector.

RegexToken
s/From: (.*)/$1/ extracts rajiv from From: rajiv. The part before the second slash is a regex; $1 in the replacement refers to its first group. This further processes the token value; it is not the main regex for the entire log.

The builder produces configuration text; it does not validate conversion of a particular value. Templates are starting points: adapt them to the actual log. Enter a decoded format; export handles properties escaping.
Reference: guide, pp. 138 and 196–197.
```

## Event mapping and operations

```text
Normalization maps different logs to common connector fields. A token is an input variable; event.* is a target event field.

Direct mapping
event.sourceAddress=ClientIp
event.sourcePort=ClientPort
event.message=Message
event.deviceReceiptTime=Timestamp
The token type must match the target field type. IPAddress differs from String even when both look like IP address text.

Expressions and constants
event.deviceProduct=__stringConstant("MyProduct")
event.deviceReceiptTime=__useCurrentYear(Timestamp)
Operations beginning with __ can convert numbers, combine text, supply time components or select values. Parameters are token references or literals as required by the operation. See Appendix A of the guide for exact signatures.

Field meanings
- source/destination identify the source and destination of the described event; device identifies the reporting device.
- deviceSeverity is the original severity or selected device status code.
- message contains message text.
- requestUrl contains the full URL. Avoid assigning it together with derived URI components of the same event; the guide warns of a conflict.
Understand the log before mapping addresses to sourceAddress.

Event mapping editor
Choose a target field to see its expected type.
- Token mode lists declared tokens, Constant creates __stringConstant, and Expression stores an entered operation.
- Add / update inserts the draft into the table or updates the same field. Add or clear any unfinished draft above the table before applying.
- Double-click table cells to edit existing mappings. Remove mapping deletes the selected row.
- Apply to configuration writes changes into the main text; then Save. Cancel discards the draft.
Direct event.* mappings are separate from submessage mappings and other properties, which the editor preserves.
In the cross-platform edition, Search tokens filters names and captured sample values. The token dropdown includes a short raw-value snippet. Category maps creates exact event-class-ID CSV mappings and provides a persistent, editable category dictionary. Save the CSV and then save the returned parser configuration.

Additional data
additionaldata.name=Token sends a vendor-specific name=value pair with the event, outside the schema fields.
- In the cross-platform edition, Additional data starts such a target; in both editions you can type additionaldata.name as the target field.
- Names may contain letters, digits, _, - and dots.
- additionaldata.enabled and additionaldata.duplicate.keys.allowed are settings, not entries, and are left unchanged. A warning appears when additionaldata.enabled=false, because the connector then drops the entries.
Event format guidelines for these names: one alphanumeric word, preferably VendorProductKeyName (for example AcmeFirewallRuleGroup), and not an event extension dictionary name such as sourceUserName or suser. The editor warns otherwise.
Additional data is kept in downstream event consumers and is searchable as text, but it is not available to reports or correlation rules; use a dictionary field when one fits.

Checks and limits
The editor rejects duplicate fields and empty expressions. Diagnostics warn about unknown direct tokens, type mismatches against the field catalog, missing event.name, or requestUrl/URI conflicts. Warnings do not prevent saving because another parser component may supply values. Custom event fields can be entered manually.
The application does not execute general connector operations or event mapping. Type checks cover direct tokens, not expression return types. A green regex match does not validate the resulting event.

Reference: guide, pp. 71–73, Appendix A and Appendix E from p. 198.
```

## Submessages: multiple log variants

```text
A submessage is part of the original log parsed by another pattern after the main regex. It is useful for logs with a common header and different body formats.

Example
Log: id=LOGIN body=user=alice result=success
Main regex in the editor: id=(\S+) body=(.*)
token[0].name=MessageID, token[1].name=Body (both String).
Submessage token = Body; Message ID token = MessageID.
The submessage with Message ID LOGIN uses regex user=(\S+) result=(\S+).
fields = event.sourceUserName,event.deviceAction
The first submessage group is $1 (alice), the second $2 (success). Numbering starts again at one.

Editor fields
- Submessage token: the token containing the body, property submessage.token.
- Message ID token: the token selecting a definition, submessage.messageid.token.
- Trim submessage: remove leading and trailing spaces/tabs before testing the body.
- Message ID: the exact value this definition handles.
- Default for unknown IDs: a definition without a messageid property. Used for undefined IDs, not when all patterns for a known ID fail.
The default can contain several patterns, tried in order until the first match. Select Default for unknown IDs to omit messageid; an explicitly empty messageid property is different.

Cross-platform workbench
- Automatic preview is enabled by default. Regex edits and pattern selection refresh highlights after a short pause; turn it off to test manually with F5.
- MESSAGE ID INPUT is shown separately from the body. This is the raw main-token value named by submessage.messageid.token; the status distinguishes an empty capture, an undeclared token and failed extraction.
- Search submessages by ID, regex or mapping text; filtering preserves draft edits and original indices.
- In Fields / types, Choose event field opens a searchable catalog with types, restrictions and persistent custom definitions. Inside a field entry it replaces that comma-separated entry; at the end it appends a field. Undo reverses one choice. Review mappings/types/formats when changing field order.
- URLs and email addresses remain plain text so highlights can cover any part.

Pattern properties
Application limits: 1,000 submessages (indices 0–999), 1,000 patterns per submessage and 5,000 patterns total. These are local application limits.
- regex: decoded pattern for the entire submessage body.
- fields: comma-separated target event fields in capturing group order. Every pattern needs this key, even when the regex captures nothing: the connector stops loading the parser with "Fields for pattern [n] are not defined". Save writes an empty fields= line for such a pattern.
- types: explicit types in the same order; otherwise the connector may infer types from target fields.
- formats: formats in the same order; null marks an item without a format.
- mappings: expressions for individual fields, e.g. __getProtocolName($1)|$2. The default separator is | because operations may contain commas.
- mappings.delimiter: a custom mappings separator.
- extramappings: additional assignments, e.g. event.name=__stringConstant("Unparsed event").
- extramappings.delimiter: separator for additional assignments (default |).

Tree and order
- Add submessage adds a definition. Add pattern adds a variant to the selected definition. Remove deletes the selected pattern or entire definition. Earlier/Later changes the order.
- Each definition shows its pattern count; each pattern shows the start of its regex.
- Double-click a definition, or press Right/Left in the list, to expand or collapse its patterns; Collapse all / Expand all applies to every definition except the selected one. Parsers with more than 12 patterns open with only the selected definition expanded. Search always shows matching patterns.
- The first matching pattern wins; put specific variants before broad ones such as (.*). Indices and counts are recalculated on Apply.
- After a test, the sidebar marks the route: ✓ route on the definition and ✓ won on the pattern that matched, ✗ on definitions and patterns tried without a match. The marks clear when the draft changes.

Testing
Test preview (F5) evaluates the draft against the entire selected log. Clicking inside a group highlights its field if this pattern was selected. Repeated groups show the last field value.
Apply to configuration returns changes to the editor; then Save. Cancel discards the draft. Switching nodes resets the fields' text histories.
Local testing performs routing and regex matching; fields are labels. It does not execute types, formats, mappings or extramappings.

Reference: guide, pp. 136–146.
```

## Log file testing and debugging

```text
Test log file in the cross-platform edition uses the selected parser family to split a sample file into events. Regex parsers can use configured line filters and multiline rules. The WinForms edition tests one physical line at a time. Input files are limited to 32 MB.

Workflow
1. Select an encoding and Open logs. UTF-8 recognizes a BOM; use Latin-1 only for files in that encoding.
2. Testing runs in the background. Test all repeats it; Stop leaves remaining rows untested.
3. Select a log or use the arrows. Filter the list to matches, problems or untested entries.
4. Details show the original text, result colors, message ID and selected submessage[n].pattern[m]. The attempt list shows which patterns failed. Select a token/field to highlight its capture in blue.
5. Edit submessage opens the selected or first attempted pattern. Add a variant for a different log. Edit parser opens the entire configuration. Applying changes automatically retests the file.
6. Changes return to the main configuration when you close the window. Use Save to write them to disk.

Results
- Match: the main regex and any submessage match.
- Main regex: mismatch: first fix the common header, separators or overall pattern.
- Missing submessage: no definition for the message ID and no default.
- Submessage: mismatch: the ID is known, but no body variant matches. A default does not fix this.
- Error / timeout: a limit or processing error; inspect the details.
- Not tested: the record has not yet been evaluated.
After a fix, check previously successful logs too. A broader pattern can change the selected variant. The selected line is retained if it remains in the active filter.
Testing uses the configuration, including trim.message and trim.submessage, rather than the main debugger's experimental switches.

Hints (cross-platform edition)
After a run, the window lists:
- declared tokens that never received a value;
- how many unmapped additionaldata fields each event adds;
- String tokens whose value exceeded the 4,000-character ArcSight ESM and Logger limit (events affected and longest value). The filter Tokens over 4,000 characters shows only the affected logs; each names the token and its length.
Hover over the hint for the complete lists.
A hint also appears when event.name repeats an address, host, user, file or URL field ("Login failed for alice from 192.0.2.7"): the CEF standard asks for a name that describes the kind of event, with variable values in their own fields. Event preview / tests… shows the same hint on its Diagnostics tab. Values under 3 characters, numbers and parts of longer words are ignored.

Result colors
- Green: the regex stage passed. When a submessage fails, the main extraction can still be green.
- Red: input of a failed stage, or the ID token with no route. This is not a guaranteed exact error location.
- Orange: an estimated matching prefix or an uncertain error/timeout. A partial prefix does not count as a successful parse.
For multiple failed submessage patterns, the partial preview uses the first attempted pattern, named in the details. Edit submessage to inspect other variants.
Missing text at the end and empty tokens have no character to color; read the diagnostic. Colors describe regex matching, not event processing.

Events, maps and categories
In the cross-platform edition, the batch workbench also evaluates supported token conversions, event mappings and CSV processors. It shows category values, unmatched map rows and incomplete processing separately from regex results.
Use the incomplete-processing and no-category filters to find gaps. Category maps edits CSV mappings and retests the logs. The local categorizer/ directory beside the parser enables native categorizer preview; see docs/CATEGORY_MAPS.md for deployment paths and limits.
```

## Severity: normalize device severity

```text
Devices may report different severity scales or only a status code. event.deviceSeverity carries the original value; severity.map.* maps it to low, medium, high or veryhigh.

Severity rules
In the dialog, first enter event.deviceSeverity, for example Status (a captured token name). Then fill in rules:
high: 400..599
medium: 300..399
low: 100..299
Lists can contain text or numbers, such as OPEN,CLOSE or 404,500. Ranges include both endpoints.

Resulting property
severity.map.high.if.deviceSeverity=400..599
Status 404 maps to high. Empty rules are removed. Choose rules based on event meaning, not just the size of a number.

Preview
The preview supports a direct event.deviceSeverity reference to a token in the first match. General connector expressions can be saved but are not evaluated in the preview.
Text comparison is exact; overlapping rules are marked as ambiguous without assuming precedence. Check coverage of expected values.

Reference: guide, pp. 73–75.
```

## Extra processors: downstream parsers

```text
An extra processor passes a value to another configuration. For example, it can process JSON within event.message or supplement values from a map file. It differs from a submessage: it references a separate file and may use another parser type.

Adding a processor
Choose a type and Add template. Supply the path and parameters. Indices must be consecutive: 0,1,2,... without gaps; the count is calculated on Apply. After removing a block, renumber subsequent indices.

Types
- regex: another regular expression.
- delimited: delimiter-separated fields.
- json: JSON.
- xml: XML.
- keyvalue: key/value pairs.
- standardkeyvalue: key=value with comma-separated pairs.
- map: mapping file.
- ntsubparser: Windows event-source subparsers.

ntsubparser
ntsubparser has no filename. eventsourcefield names the field holding the Windows event source (or "Source=Message"); eventnamefield names the field to parse (default: the same field).
- The preview lower-cases the source and removes spaces and punctuation, then runs nt/nt_eventlog.<source>.sdkrfilereader.properties under the dependency root, falling back to nt/nt_eventlog.common.sdkrfilereader.properties.
- The subparser receives "Source=Message" and routes submessages by source.
- _include_ lines (also written _include_=path) in any linked parser are expanded from the dependency root.
- Shipped parsers name files from the connector's parser root (nt/..., shared/gate.map.csv); when the dependency root is the parser's own folder, includes, map files, extra processor files and nt/ are also looked for in the folders above it (at most four levels; paths with .. stay inside the dependency root).
- An include-only subparser that takes its regex from an included file is shown as a Regex parser, and keys it overrides are not reported as duplicates.

Map files
- Getters: event.field (exact), regex.event.field (Java regex; rows are tried in order and the first full match wins) and range.event.field (inclusive low-high numbers or IP addresses; use low..high for IPv6).
- Setters: set.event.field, set.additionaldata.name and set.expr(a|b).event.field, whose cell is an expression over the listed fields (empty cells leave the field unchanged).
- Rows with the same getters: the first row wins and the trace names the duplicates; with !Flags,EnfrcUniqID the map is rejected.

Parameters
- type: processor type. filename: reference to its configuration, not the parser content.
- field: input event field, such as event.message.
- flexagent: true selects parsers in flexagent; false selects fcp.
- clearfieldafterparsing: whether to clear the input field after parsing.
- overrideeventmappings: whether to overwrite existing event field mappings.
- charencoding: character encoding.
- conditionfield: field used for a condition; conditiontype: comparison method; conditionvalues: comma-separated values. Verify valid condition types for the particular processor.
- casesensitive / Casesensitive: letter-case handling. Property names are case-sensitive; use the key required by the processor. The guide's table uses Casesensitive.
- concatenatevalues: combine duplicate key values in key-value parsers instead of overwriting them.

Example
extraprocessor.count=1
extraprocessor[0].type=regex
extraprocessor[0].filename=vendor/detail
extraprocessor[0].field=event.message
extraprocessor[0].flexagent=true
extraprocessor[0].clearfieldafterparsing=false

Linked files
The guide places regular configurations in user/agent/flexagent and map files in user/agent/fcp or user/agent/aup/fcp (aup takes precedence).
Event preview / tests… and Test log file… run linked parsers, maps and ntsubparser locally when you choose the dependency root that contains them. Replace template paths with actual paths.

CEF events
CEF events… (Testing group, cross-platform edition) reads each line of Message as a CEF event, the way the connector's native CEF parsing reads it, without a parser file.
- The header fills deviceVendor, deviceProduct, deviceVersion, deviceEventClassId, name and deviceSeverity; extension keys may use the short CEF names (src, suser, rt, cs1) or the full field names (sourceAddress).
- Escapes \| and \\ in the header and \=, \\, \n and \r in extension values are decoded.
- Dates in the CEF formats (for example Dec 14 2026 09:15:02 UTC) become milliseconds; an unreadable date is an error.
- Unknown keys go to additionaldata with a note. Text before CEF: (a syslog header) is ignored.
- Severities outside 0–10 and Low, Medium, High, Very-High, and unescaped = in values, are warnings.
The field table, schema profile checks and Diagnostics work as in Event preview.

Reference: guide, pp. 75–76.
```

## Preview scope and connector validation

```text
What the preview does
The application performs properties parsing/writing, regex matching and capture extraction, capture positioning and coloring, submessage routing and first-pattern selection, log file testing and a limited severity preview.

What it does not do
It does not perform general connector operations, full event mapping, token type conversions, token format processing, RegexToken substitutions, conditional mapping, linked extra processors or multiline event assembly during file testing.

Regex engine
The regex engine is .NET; connector uses Java. Named groups, their numbering, some constructs and Unicode behavior may differ. A local match does not confirm compatibility of every construct. Use Java regex check… to list the differences for your pattern and samples.

Preview limits
Preview limits: 250,000 message characters (a longer Message is tested from its start, up to the last complete line within the limit, and the status line says how many lines were tested; Test log file… reads the whole file), 16,000 regex characters, 1,000 matches and 5,000 capture rows. Total processing time is bounded, and each regex operation has a timeout. Truncated results are not a complete list of captures. Debug shows results, not internal backtracking.

Troubleshooting
1. Check the actual log, spaces, separators and encoding.
2. Distinguish the decoded regex from its escaped properties value.
3. Check token.count, group order, names and references.
4. For submessages, check the body, message ID, variant order and default.
5. Verify the resulting event's types, formats, operations, time zone, severity and linked files in the connector.

connector reference: FlexConn_DevGuide.pdf, especially pp. 69–76, 131–146, 177–197 and 198–204. Button behavior and limits describe this C# application. Help works offline and searches topic content as well as titles.
```
