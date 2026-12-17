# Changelog

## 2.9.0 — 2026-12-17

- Turn on Multiline in the regex preview when Message has several lines and the regex uses `^` or `$`. Without it `$` matches only at the end of the whole text, so a log of 100 events showed one match (the last line). The status line and Diagnostics say when this happens; a Multiline click by the user is kept until another message is loaded (RegexDebugger.NeedsMultiline).
- Preview a Message over 250,000 characters from its start instead of refusing it with "Unable to evaluate the regex": the text up to the last complete line within the limit is tested, and the status line says how many lines that was and points to Test log file… for the whole file (RegexDebugger.LimitInput). Diagnostics no longer prints an empty "Regex error position:" line for errors without a position.

## 2.8.9 — 2026-12-17

- Fix submessage patterns that capture nothing: Save now writes an empty `fields=` line for them, as connector parsers do. Without the key the connector stopped loading the parser with "Fields for pattern [n] are not defined". Check configuration reports a pattern without a fields key, with the fix (SubmessageConfiguration.MissingFieldsDiagnostics).
- Write property values without needless escapes: `=`, `:`, `#`, `!` and spaces inside a value are saved as typed, so `regex=sec key is null here` and `extramappings=event.name=__stringConstant("Key: null")` no longer become `sec\ key\ is…` or `event.name\=…`. Keys are still escaped fully, and a value's leading space, backslashes, control characters and non-ASCII characters still are (PropertiesDocument.Escape).

## 2.8.8 — 2026-12-11

- Document in Help (Appearance) how to get more fonts on Linux: use the Windows fonts under WSL through fontconfig, or install font packages or font files. Every step is a command line to copy and paste: a one-line `echo` writes fonts.conf, so no indented XML has to be typed. Move Help (F1) into the header beside Fonts…. The Fonts dialog opens with Monospaced only off, so the Text editors list shows every font.
- Make the offline help easier to read: every topic is divided into headed sections with short paragraphs and lists, both help windows draw section headings in bold (the cross-platform one also draws the title larger and headings in color), and the user guide carries the same text (HelpTopics.IsHeading).
- Preview the JSON token formats of the 26.4 guide. `__uri()` writes a node as `path:value` pairs joined with `|/`, the path starting with the node's name, as shipped parsers expect. `__collection(keyField, withPrefix, withPostfix, mapFile)` turns an array of objects into tokens named `[node->]key[->member]`, with keys renamed by the optional map file; mappings that name a key the event lacks read as null with a note. `__subParse(mapFile)` runs the JSON sub-parser the map names for the token's value on the same event and merges its fields over the parent's; a value the map lacks keeps the parent event with a note. Map and sub-parser files are looked for beside the parser or map file, then under the dependency root.
- Preview database parsers that declare no tokens, the layout of most shipped database parsers (340 of 343 in the 8.5.3 set): the mappings name the query's result columns, so the SELECT list's columns (aliases, `CAST(… AS …)`, `EXTRACT(… FROM …)`) and the connector's `_DB_*` values become the tokens, sample-row columns match without regard to case as JDBC labels do, extra sample-row columns pass through, and a column the query does not return reads as null with a note, as `__oneOf(:port,port,dstport)` relies on. Event mapping no longer reports those columns as undeclared (DatabaseParserEvaluator.ImplicitColumns, ColumnNames).
- Read includes written `_include_=path` as well as `_include_ path`; 39 database parsers of the 8.5.3 set use that form and their includes were silently skipped.
- Resolve includes, map files, extra processor files and NT subparsers from the connector's parser root when the chosen dependency root is the parser's own folder: a path such as `shared/gate.map.csv` is also tried beneath the folders above it (at most four levels; paths with `..` stay inside the chosen root) (PropertiesIncludes.ResolveFromParserRoot).
- Detect the family of include-only subparsers: a parser that takes its regex from an included file, such as the NT event log subparsers, is inspected with its includes expanded and shows Regex instead of Unknown, and Check configuration no longer reports its main regex missing. Duplicate keys are reported from the file as written, so overriding an included value is no longer a duplicate and no longer leaves event preview incomplete (ParserInspection.WithIncludes).
- Accept `event.parserVersion` (8 characters) and `event.parserIdentifier` (36) as documented fields: every shipped parser sets them, and they no longer raise "not defined in profile" or the event-consumer warning in Event preview and Event mapping.
- Explain unknown event fields: older names that shipped parsers still use name the documented field to prefer (`targetAddress` → `destinationAddress`, `customString1` → `deviceCustomString1`, `eventName` → `name` and others), and near misses suggest the field meant (`deviceCusomString6` → `deviceCustomString6`) in the schema check and Event mapping (EventMapping.SuggestField).
- Support `__getVendor(...)`, which 580 shipped parsers use for event.deviceVendor; the preview returns the vendor name as given.
- Support 72 more connector operations from the developer guide's operation table (the same table is in the 26.4 guide): string and condition helpers (`__split`, `__contains`, `__ifGreaterOrEqual`, `__regexTokenFindAndJoin`, `__concatenateDeleting`, `__oneOfHostName` and others), number conversions (`__hexStringToLong`, `__longToString`, `__toHex`, `__divide`, …), address conversions (`__hexStringToIPV6Address`, `__byteArrayToIPv6`, `__getIpV6AddressFromHighLow`, `__longToDot4QuadAddress`, …) and time stamps (`__createTimeStamp`, `__parseMutableTimeStamp`, `__createLocalTimeStampFromNanoSeconds`, …). Binary database columns are given in sample rows as hexadecimal. `__createOptionalTimeStampFromString` now accepts one argument with the default `yyyy-MM-dd HH:mm:ss`. (EventExpressions.Operations).
- Approximate `__getDeviceDirection`, `__getNormalizedOS` and `__getTimeZone`, whose results come from lists inside the connector: the preview uses what the guide documents (the direction words it names, the `/Operating System/<name>` fallback, zone names it recognises) and adds a note to Diagnostics whenever it had to guess, without marking the event incomplete (EventExpressions.CollectNotes).
- Choose the fonts: Fonts… in the cross-platform header picks the interface font and the text-editor font (Message, pattern, Configuration .properties and the editors in dialogs), each with its size in pixels. Changes show at once in every window; Save keeps them per user in appearance.properties (%LOCALAPPDATA%\ConnectorParserStudio on Windows, ~/.local/share/ConnectorParserStudio on Linux) and the next start applies them again, and Cancel or closing the dialog restores the previous fonts. Headings and captions keep their proportion to the interface size; Restore defaults returns to Segoe UI or Selawik and Cascadia Mono at 14 px (FontsDialog).
- Zoom the text editors: Ctrl+mouse wheel, Ctrl+plus and Ctrl+minus make every editor one pixel larger or smaller (8–32 px), Ctrl+0 returns to 14 px, and the editor menu has Zoom in, Zoom out and Reset zoom. The size is the editor font size of the Fonts dialog and is saved per user (Appearance.ZoomEditors).
- Draw each font name in the Fonts dialog in its own font, and list only monospaced editor fonts unless Monospaced only is cleared; the font in use always stays listed (FontsDialog.IsMonospaced).
- Compare Message with its loaded file without copying the whole text: the result is cached per edit and the comparison stops at the first difference, so typing in very large messages stays fast (MainWindow.DocumentEquals).
- Keep the over-4,000-character note in the status line when the regex preview reports a partial match.
- Convert the CEF standard's date formats (Appendix A) in the local preview: `MMM dd HH:mm:ss.SSS`, `MMM dd yyyy HH:mm:ss` and `MMM dd yyyy HH:mm:ss.SSS`, each also with a trailing time zone (`zzz`, for example `UTC`, `PST`, `GMT+01:00` or `+0100`), and `MMM dd HH:mm:ss zzz` / `MMM dd HH:mm:ss.SSS zzz`. Days may be two-digit, space-padded or single-digit. The TimeStamp templates offer `MMM dd yyyy HH:mm:ss.SSS zzz` (EventExpressions).
- Bring the WinForms edition's look and editing up to the cross-platform edition. A new View menu offers Light, Dark and System theme, Fonts and theme… (interface and editor font with size, bold and italic, chosen with the Windows font picker; the editor list can be limited to monospaced fonts), Find… / Replace… and editor zoom. Changes show at once in every open window and are saved per user in appearance-windows.properties; Cancel restores the previous look. Capture highlights keep dark text in the dark theme, and the title bar follows the theme (Appearance, AppearanceDialog, Theme).
- Find and replace in every WinForms editor (Ctrl+F, Ctrl+H; F3 and Shift+F3 find again; searches wrap around; Match case; Replace all is one undo step; read-only editors offer Find only), and zoom every editor with Ctrl+mouse wheel, Ctrl+plus, Ctrl+minus and Ctrl+0 (EditorTools, FindReplaceForm).
- Preview XQuery parsers (`*.xqueryparser.properties`), which were only recognised before: `trigger.node.expression` selects the events; `hop.node[n]` names nodes on the way (`$host`), iterated like nested loops; `token[n].expression` reads from `token[n].node` (trigger, hop or `root`); `root.nodes`, `trigger.node.name`, `namespace[n].prefix=default` and `extraevent[n]` (more parser files on the same document, run in event preview) are honoured. Expressions run as XPath 1.0 with variables plus the XQuery that connector parsers commonly use (`eq`/`ne`/…, `fn:`, comma sequences, `exists`, `string-join`, `lower-case`, `matches` and others); `for`/`let`, `if … then … else` and constructors are reported, not evaluated. The XML event location field and Tokens… keep `trigger.node.expression` and `token[n].expression`, and discovered fields are relative to the trigger. All 60 XQuery parsers of the 8.5.2 set load; 95% of their 1,507 expressions are evaluated (XmlParser.XQuery.cs).
- Hint when event.name repeats other fields: the Log workbench hints list how many events have a name containing an address, host, user, file or URL value, and Event preview shows it on the Diagnostics tab. The CEF standard asks for a name that describes the kind of event (EventNameCheck). Also fixed: XQuery events were marked incomplete in event preview and the Log workbench.
- Bring more of the cross-platform editing to the WinForms edition: line numbers in Configuration .properties and the caret's Ln/Col in the status line; the loaded message file named in the title bar and the Message caption, with (edited) and Reload message; splitters between Message, Regex and the lower area and between the debug table and Diagnostics, remembered in layout-windows.properties (double-click for the default); Copy row, Copy value and Copy all rows on the debug table and the Test log file grids; tab headers in the theme colors (LineNumberGutter, PaneLayout, ListCopy).
- Open JSON, Delimited, Key-value, XML, Database and SNMP parsers in the WinForms edition: the working field holds the family's setting, the debug tab lists each event's tokens with their positions and Message highlights the values; Tokens from regex, Submessages and Test log file stay regex-only there. The working-field mapping moved to ParserCore so both editions share it (WorkingSetting, StructuredDebug).
- Show parser files with LF line ends one property per line in the WinForms edition (the Windows edit control breaks only at CRLF), and save them with LF again.
- Show each event field's before/after history: selecting a row in Event preview's field table lists every stage that wrote the field, in pipeline order, with the value before and after, and Set by counts the changes when several stages changed it (EventFieldTable.DescribeHistory).
- Mark the route in the submessage sidebar: after a test, ✓ route and ✓ won mark the definition and pattern that matched and ✗ those tried without a match; the marks clear when the draft changes.
- Keep the toolbar usable in narrow windows: below 1,100 pixels, Category maps, Severity / processors and CEF events move into a More… menu.
- Preview SNMP trap parsers: `sdksnmp.N.snmptrap.properties` (tokens in varbind order, traps of type N) and `sdksnmp.N.sdksnmptrap.properties` (`trap.types`, `token[n].oid`, an instance suffix such as `.0` also matches) are a new SNMP family in the main window, Tokens…, Event mapping, Event preview, Test log file and Log workbench, with a New parser template and the door-access example. Traps are pasted as the connector's trap dump (`Received SNMPv1 trap`, `VarBind #n`, `StringValue:`) or as `OID = value` lines; warnings note `trap.types` after `token.count` and varbinds no token reads (SnmpTrapParser).
- Read CEF as an input format: Testing → CEF events… previews each line of Message as the connector's native CEF parsing reads it, without a parser: header fields, short or full extension keys, CEF escapes, CEF dates converted to milliseconds and unknown keys as additional data, with the field table, schema profile checks and Diagnostics of Event preview (CefEvents).
- Create the release archives in the package script: after publishing, `scripts/package-cross-platform.ps1` runs `scripts/make-archives.cs`, which writes the Windows zip, the Linux tar.gz (root-owned, executable launcher and binary) and `SHA256SUMS-<version>.txt`. `-NoArchives` skips it.
- Show extra events in the Log workbench: for XQuery parsers with `extraevent[n]`, each row's processing column counts the complete extra events, an incomplete extra event marks the row incomplete, and the detail pane lists each extra event with its route and first problem.
- Run several windows safely: Save now notices when another window (or another editor) changed the parser file after it was opened or last saved here, and asks before overwriting it, in both editions. The check compares content (SHA-256), not timestamps. Per-user settings files are written through uniquely named temporary files, so two windows saving at the same moment no longer collide (FileFingerprint).
- Java regex check: the Java-defaults run now translates Java-only syntax instead of skipping it: POSIX classes (`\p{Alpha}`, `\p{Punct}`, `\P{Digit}` and the rest), `\h`, `\R`, `\x{...}`, class intersection (`[a-z&&[^aeiou]]`, as lookaheads) and nested classes (`[a-c[x-z]]`). Tests compare each with real Java 21. Negated classes with `&&` or nested classes are still reported rather than rewritten.
- Java regex check: flag three-digit octal escapes (`\0101` is `A` in Java but `\010` followed by `1` in .NET), a bare `\0` (Java rejects it) and case-insensitive matching of non-ASCII letters (ASCII-only in Java unless `(?u)`), including the Ignore case option, not only an inline `(?i)`. The Java-defaults run now models both, and the tests compare it with a real Java 21 java.util.regex when a JDK is installed (JavaRegexCheck).
- Add File → Recent files to the WinForms edition: up to ten parsers and ten message files, shared with the cross-platform edition, with missing files marked and Clear recent files. The recent-files store moved to ParserCore so both editions use one list (RecentFiles, UserData).
- Remove the Comfortable/Compact density selector: control heights and padding now follow the interface font size (30 px commands at the default 14 px), so a smaller font also gives tighter controls. A saved density setting is ignored.
- Select the token or capture row from Message: clicking inside a highlighted value (JSON, XML and other structured tokens, or regex captures) selects its row in the token list, scrolls it into view and names it with its length in the status line. The innermost value wins; the caret stays where you clicked; a caret outside every value clears the selection and restores the analysis status, which short-lived hints (configuration line → token, Diagnostics jumps, appearance warnings) never replace. Caret moves made by the application (element stepping, event navigation, row selection) or by editing Message (typing, paste, load) do not change the selected row, and the token status keeps any warning or error tone. While the Regex elements tab is shown, clicks in Message leave the element highlight and status in place.
- Flag String token values longer than 4,000 characters, the String limit of the ArcSight ESM and ArcSight Logger destinations (new TokenLengthLimit class). Token and capture rows show each value's length and mark oversized values with ⚠; the status line, Diagnostics and Event preview warn. Tokens without a type count as String; regex groups beyond token.count, the entire match and earlier repetitions of a repeated group show a plain length, because only a group's last capture becomes the token value. Lengths use the same number format in every regional setting.
- Report oversized String tokens across a whole file in Test log file: a summary count, a hint naming each token with the events affected and its longest value, and a Tokens over 4,000 characters filter; the hint tooltip lists every affected token (ParserCoverage.OversizedTokens, EventPipelineSession.TokenTypes).
- Keep every main-window pane on screen: Message, the working pattern and the lower work area (options, actions, status and result tabs) share the window height in proportion, each with a minimum height, so dragging a splitter can no longer push the pattern, actions or tabs out of view. Double-click a splitter to restore the default layout. Pane proportions are remembered between sessions (PaneLayout).
- State in the README and the references that the project is independent and not affiliated with OpenText, and that product names are used only to identify compatible products. Remove the outdated Czech user guide (docs/USER_GUIDE.cs.md), which still used the old ArcSight FlexConnector name.
- Show line numbers in every `.properties` editor, and the caret line and column of the focused editor (Message, pattern, Configuration .properties or Diagnostics) at the right of the status line. Double-click a Diagnostics line that cites a configuration line (Check configuration's `Line 12 · …`, a duplicate key's `lines 4, 9`, or a configuration load error) to open Configuration .properties with that line selected; lines that cite Message input (JSON, delimited or key-value errors) do not jump.
- Add Find and Replace to every editor (right-click, or Ctrl+F / Ctrl+H; Enter or F3 finds the next match, Shift+F3 the previous, Esc closes). A short selection becomes the search text; read-only editors such as Diagnostics offer Find only.
- Copy from every main-window tab and from Message: text editors (Message, the working pattern, Configuration .properties, Diagnostics and the editors in dialogs) have a right-click menu with Copy, Copy all and Select all, plus Cut and Paste where editable. The token and field lists (regex captures, JSON/XML/CSV tokens, regex elements, JSON/XML/CSV fields) copy the selected row with Ctrl+C; their right-click menu adds Copy value (the full value, never shortened like the row text) and Copy all rows (Ui.AddListCopy).
- Name the file loaded into Message: the title bar shows `Message: <file>` after the parser name and the Message label repeats it, with the full path in its tooltip. Editing Message after loading adds `(edited)`; a typed, pasted or template sample message shows no file name. Reload message, next to the Message label, reads the file again and asks first if Message was edited.
- Add Recent… to the File group: up to ten recent parsers and ten recent message files, newest first, with missing files marked; Clear recent files empties the list (RecentFiles). Opening a recent parser asks about unsaved changes first.
- Add the help topic Cross-platform workbench: editors, files and layout, reproduced in docs/USER_GUIDE.md.
- Correct the version shown in docs/DISTRIBUTION.md (it still said 2.8.6).
- Add an optional code knowledge graph for contributors: `graphify-out/graph.json` and `GRAPH_REPORT.md` are tracked, `.graphifyignore` leaves out lock files and notice texts, and `tools/graphify/remap_semantic_ids.py` repairs documentation-to-code links after a rebuild (docs/DEVELOPMENT.md). Rename the WinForms token editor screenshot to `docs/assets/token-snippets-windows.png`, matching `token-snippets-ubuntu.png`.

## 2.8.7

- Move Open parser to the Parser group in the desktop workbench.
- Update editor labels and help to match the available options.
- Restrict packaging to selected sample files and include the upstream D-Bus library notice.

## 2.8.6 — Independent edition

- Adopt the Connector Parser Studio name and clarify source and affiliation.
- Restore syntax colors, configuration diagnostics and duplicate-pattern checks from the earlier workbench.
- Remove the full-parser suggestion command. Built-in templates and token generation remain available.

## 2.8.5 — 2026-12-09

- Read XML parsers that use `unique.element.path` and node paths (`root`, `parent`, `self`, `child(name)[n]{filter}`, `children(name)`, `attribute(name)`, `text`, `cdata`, `element`), alongside XPath. The XML event location editor reads and writes whichever syntax the parser uses. Duplicate XML token names warn (last non-null value wins) instead of failing. Example: examples/formats/waf-report.*. Backed by the new XmlNodePath class.
- Run `ntsubparser` processors: the source/name fields select `nt/nt_eventlog.<source>.sdkrfilereader.properties` (falling back to `nt_eventlog.common`), with `_include_` expansion that stays inside the dependency root (new PropertiesIncludes class).
- Support `regex.` and `range.` getters (numeric, IPv4 and IPv6 ranges), `set.expr(...)` expression setters and `set.additionaldata.*` in map files. Duplicate getter rows are reported (first row wins) and rejected under `!Flags EnfrcUniqID`. Header-only maps, stray quotes and maps up to 100,000 rows load.
- Add an optional Java regex check (main window, regex mode; JavaRegexCheck and JavaRegexDialog): it lists the constructs that behave differently in java.util.regex and .NET (ASCII `\d \w \s \b`, line terminators for `.`, unsupported syntax) and compares matches per sample line. When a JDK is available (JAVA_HOME or PATH) it also runs the real java.util.regex.
- Add target-version schema profiles (SchemaProfiles.cs, SchemaProfilesDialog): event preview validates final fields against a profile (types, lengths, ranges, IP/MAC, timestamps, allowed values). A documented connector parser CE 24.3 profile is built in; copy and edit your own in Profiles…, stored per user.
- Show event preview results as a searchable field table (field, value, which stage set it, schema check; EventFieldTable), with Trace, Diagnostics and JSON on their own tabs.
- Edit `additionaldata.*` entries in Event mapping (both editions) next to `event.*` fields; `additionaldata.enabled` and `additionaldata.duplicate.keys.allowed` stay settings, and a warning appears when `additionaldata.enabled=false`.
- Group the main commands into File, Parser and Testing.
- Add a dark theme (Light, Dark or follow the system) and a compact density, chosen in the header and saved per user (Appearance.cs). Capture highlights keep dark text in both themes.
- Make the submessage sidebar quieter: smaller commands, a muted pattern count and regex preview per row, and collapsible definitions (double-click, Left/Right, or Collapse all / Expand all). Parsers with more than 12 patterns open with only the selected definition expanded.
- Fix a crash when a dialog was closed right after it opened.

- Align the field catalog with Public event format reference, Version 27: allow 128 characters in `deviceInboundInterface` and `deviceOutboundInterface` (the connector parser table printed 15, so longer interface names were reported as schema errors), and show the event format length 2048 for URI fields.
- Add the documented producer fields `agentSeverity` (allowed values Unknown/Low/Medium/High/Very-High or 0–10), `eventOutcome`, `reason`, `deviceDirection`, `deviceProcessId`, `sourceProcessId`, `destinationProcessId` and `deviceCustomFloatingPoint1`–`4` (Double, checked by the schema profile) with their labels.
- Mark the fields the event format reference reserves for event consumers (`agent*`, `customer*`, zone references, geo-location, `eventId`, parser identification) in the catalog, and warn in Event mapping and the schema check when a parser sets one.
- Check `additionaldata.*` names against the event format custom extension guidelines (one alphanumeric word, preferably VendorProductKeyName, not a dictionary name) and note that additional data is not available to downstream event consumer reports or correlation.
- Update the starter parser and log in `examples/demo.*`.
## 2.8.4 — 2026-12-08

- Match the Windows display scale under WSL automatically: the Linux build reads the Windows scale (for example 150%) at startup, so it is the same size as the Windows build however it is started. AVALONIA_GLOBAL_SCALE_FACTOR still overrides it.
- Skip blank and whitespace-only lines when splitting NDJSON files into events (they were tested as failed events); entries keep their original line numbers. Database sample rows do the same.
- Treat an empty JSON root array (`[]`) as zero events instead of one event containing `[]`.
- Detect pasted JSON parsers with `@`-prefixed keys (`@odata.type` in Microsoft Defender/Graph alerts, `@timestamp`) as JSON instead of XML.
- Evaluate a pasted parser whose locations are plain absolute paths (fitting both JSON and XML) as XML when the Message sample is an XML document, across preview, batch testing and event preview.

- Show parser quality hints after a batch run: declared tokens that never received a value, and how many unmapped additionaldata fields each event adds (with the complete lists in the tooltip). Backed by the new ParserCoverage class.
- Run the core regression checks under `dotnet test` (one test per check) through the new ConnectorParserStudio.Tests project, which also runs the native UI program; the root global.json opts into Microsoft.Testing.Platform.
- Add a GitHub Actions workflow that verifies Windows and Ubuntu (UI checks under Xvfb) and builds the Windows Forms edition.
- Split the core tests into topic files and JsonParser.cs into partial files plus JsonTokenGenerator.cs, without behavior changes.
- Ship a Linux launcher, connector-parser-studio.sh, that names missing ICU/X11 packages or a missing display instead of failing with .NET's ICU error, and refuses to run as root.

## 2.8.3 — 2026-12-08

- Give Linux and macOS the Windows look: bundle Selawik (Microsoft's open, Segoe UI-compatible font) for the interface and Cascadia Mono for editors, both SIL OFL 1.1, instead of falling back to system fonts such as DejaVu. Windows keeps its native fonts.
- Document AVALONIA_GLOBAL_SCALE_FACTOR for matching the Windows display scale under WSLg.

## 2.8.2 — 2026-12-08

- Detect pasted JSON parsers whose token locations contain URL-style keys (for example identity/claims/http://schemas.microsoft.com/...) as JSON instead of XML; "://" is no longer treated as XPath "//".
- Set the solution version once in csharp/Directory.Build.props for ParserCore, both desktop editions and the tests (the core library and WinForms edition previously built as 1.1.0); the window title and the default release folder of scripts/package-cross-platform.ps1 now follow it.
- Split StructuredParsers.cs into per-family files and MainWindow.cs into partial files without behavior changes.

## 2.8.1 — 2026-12-08

- Add standalone and extra-processor JSON parser support, including trigger.node.location, array triggers, root fallback, isarray, additionaldata.enabled, multi-line NDJSON evaluation in Message, duplicate token name warnings with last-non-null fallback, and a JSON token editor.
- Add offline authoring, field discovery, highlighting, event preview and batch testing for delimited, key-value, XML (with DTD/XXE protection) and database (offline sample-row simulation) parsers.
- Evaluate chained regex, delimited, key-value, standardkeyvalue, JSON, XML and CSV map extra processors locally with filename stem resolution, conditional processor rules (conditionfield/conditiontype/conditionvalues), overwrite rules and nested-depth bounds.
- Evaluate severity.map.* normalization into event.agentSeverity, recognized event.deviceTimeZone offsets/zones, Java possessive quantifiers (*+, ++, ?+, {m,n}+), XQuery separation, expanded token types/formats, URL-style JSON keys, common connector expressions (__ifThenElse, __oneOfAddress, __extractNTUser/Domain, __replaceAll, __createOptionalTimeStampFromString, __simpleMap, __regexToken*, __useCurrentYear, epoch/hex/MAC/IPv6 helpers), and multiline/line-filter log rules.
- Add format-aware MainWindow tabs and controls, automatic tab switching and color-coded status feedback on explicit Test / Debug (F5), live Configuration .properties caret-to-Message highlighting with wrapped-line scrolling, resizable editor panes with GridSplitters, a New parser template picker for all six families, and a multi-event stepper in EventPreviewDialog.
- Clamp window sizes, minimums and positions into the active display working area for small, high-DPI and remote-console screens, add Escape-to-close on secondary dialogs, and place SubmessagesDialog Message ID and body previews side-by-side for compact heights.
- Extend offline parser suggestion to all six parser families with automatic JSON and XML detection, and add live extracted token snippets in event mapping across all families.
- Reuse compiled EventPipelineSession snapshots across batch runs and fix parser inspection, map path containment, timestamp/IPv4 conversion, properties layout and WinForms minimum-size layout issues.
- Enable X11 overlay popups in the cross-platform edition to prevent tooltip and dropdown resize glitches under WSLg and XWayland.
- Add worked examples in examples/json/ and examples/formats/, documentation in docs/PARSER_FORMATS.md, and expanded core and UI regression coverage.

## 2.8.0 — 2026-10-20

- Add an exact-ID category CSV editor with searchable rows and a persistent, editable category dictionary.
- Export parser map processors or vendor/product native categorizer maps, preserving existing processor order.
- Preview native categorization from a local categorizer directory, including already-categorized event skipping.
- Search event-mapping tokens by name or captured text and show snippets in the dropdown.
- Evaluate event processing in batch log tests, with category values, map-row traces and incomplete/uncategorized filters.
- Add documented deployment distinctions, examples, core regressions and Windows/Linux UI coverage.

## 2.7.3 — 2026-10-20

- Complete action-button icons for navigation, creation, editing, format insertion and confirmation dialogs.
- Replace redundant text arrows/pluses with descriptive labels; retain shortcuts and meaningful format syntax.
- Allow button captions to wrap and apply consistent spacing to dynamically inserted actions.
- Give mapping Remove buttons sufficient width and simplify the compact submessage sidebar and tabs.
- Preserve a usable submessage results area at minimum size and bound long route diagnostics.
- Extend Windows/Linux UI checks to icon coverage and compact dialog bounds; retain the 2.7.2 mouse-click crash regressions.

## 2.7.2 — 2026-10-20

- Fix a reproducible Linux/WSLg stack overflow when clicking the submessage Message ID input preview.
- Restore the editor's normal minimum viewport height to prevent recursive caret scrolling during mouse selection.
- Add routed mouse press/release regressions for body and ID previews, compact windows and wrapped IDs.

## 2.7.1 — 2026-10-20

- Add an original application icon to native windows and the Windows executable.
- Add consistent vector action icons while retaining visible labels and accessible button names.
- Bundle editable SVG/PNG/ICO assets and an offline regeneration script.
- Document proposed visual improvements in docs/VISUAL_DESIGN.md.

## 2.7.0 — 2026-10-20

- Show the raw routing ID token and its extraction status above the submessage body.
- Keep URLs and email addresses as plain editor text so capture highlights can split them correctly.
- Add searchable connector field selection to submessage mappings, sharing the persistent custom field catalog.
- Search submessage IDs, patterns and mapping values while preserving draft edits and original indices.

## 2.6.0 — 2026-10-20

- Detect unsupported parser families and report duplicate property keys with source lines.
- Add an offline event preview with supported conversions, conditional maps, submessage assignments and a field-write trace.
- Resolve explicit map dependencies and preview exact-match CSV processors in order, including overwrite rules.
- Add reusable JSON expected-event tests with PASS, FAIL and INCOMPLETE results.
- Include worked parser, CSV maps and expected-event fixtures. See docs/EVENT_PIPELINE.md for supported behavior and limitations.

## 2.5.0 — 2026-10-20

- Show documented event-field types, lengths, ranges, restrictions and source/version in the mapping catalog.
- Add persistent local field definitions and overrides, with restoration of built-ins.
- Use locally defined types in mapping diagnostics without changing existing parser assignments.
- Update metadata from the public connector parser CE 24.3 guide, including oldFileSize/oldFileType and 4000-length custom strings.
- Preserve the regex insertion point during caret-driven element highlighting and asynchronous preview refresh in both editors.
- Document a public Sysmon parser review and prioritized compatibility improvements.

## 2.4.0 — 2026-10-20

- Add a shared persistent local regex preset library with create, edit, delete and full-selection validation in the main and submessage editors.
- Include editable IPv4, IPv6, ASCII FQDN, MAC, integer and UUID presets with documented scope.
- Add one-step undoable selection replacement and capturing-group wrapping.

## 2.3.5 — 2026-10-20

- Enable automatic submessage previews by default, including regex edits and pattern switching, and restore caret-to-capture highlighting after asynchronous refresh.
- Document default definitions with ordered pattern alternatives and verify first-match, no-match and known-ID behavior.
- Expose local submessage limits and enforce the per-definition pattern limit when exporting unfinished drafts as well as validated configurations.

## 2.3.4 — 2026-10-20

- Color selected log details by parser stage: green for matched extraction, red for a failed stage or unresolved routing token, and orange for partial or uncertain results.
- Explain partial-prefix estimates, missing suffixes and empty inputs without claiming an exact regex failure location.
- Keep capture selection in blue and compute partial previews only for the selected log, with cancellation on navigation.

## 2.3.3 — 2026-10-19

- Explain missing submessage routes in log-file details: routing token, captured ID, configured exact IDs, and why no pattern was tested.
- Clarify that message IDs are exact values rather than display labels.
- Add a Windows NetFt example with one default submessage and four regex alternatives, plus tab-delimited sample logs and routing regression coverage.

## 2.3.2 — 2026-10-19

- Keep the extracted body visible while editing or switching submessage patterns.
- Extract main tokens independently of invalid or unfinished submessage drafts; saving still validates all patterns.
- Add body and message-ID token dropdowns from declared main tokens, with automatic input refresh.
- Explain unavailable body values and cover initial loading, invalid patterns, and dropdown changes with regression tests.

## 2.3.1 — 2026-10-19

- Display the extracted submessage.token value as the submessage workbench input, with token-relative capture and partial-debug highlights.
- Keep the editable full event in an Original log tab and extract the configured token when the window opens or F5 is pressed.
- Clear missing/stale body previews and distinguish an empty captured value from failed extraction.
- Verify token selection against the local and official connector parser Developer's Guide and add regressions for body changes and failed main matching.

## 2.3.0 — 2026-10-19

- Preview matching regex prefixes when the complete regex fails, in both the main window and submessages.
- Highlight partial text in orange and navigate individual regex elements while preserving original-log offsets.
- Keep actual parser matching and routing separate from the explicitly labeled partial hypothesis.
- Bound prefix probes and cover nested groups, alternatives, quantifiers, anchors, trimming and cancellation with regressions.

## 2.2.1 — 2026-10-19

- Insert new properties beside their category and indexed siblings instead of at the end of the parser.
- Preserve existing submessage and extra processor positions during editor updates.
- Preserve unchanged raw lines and newline style, and avoid repeated processor-comment duplication.
- Cover tokens, nested submessages, event mapping, severity, processors and repeated saves with regression tests.

## 2.2.0 — 2026-10-19

- Redesigned the shared cross-platform submessage editor with persistent message/regex editors,
  separate capture, element, field, advanced-mapping and diagnostics tabs, and clear routing status.
- Added regex-element stepping, clickable capture previews, F5 and optional automatic preview.
- Added independent selected-pattern debugging without changing actual message-ID or pattern routing.
- Preserved full-log highlight offsets through trimming and long body captures; added regression coverage.

## 2.1.0 — 2026-10-19

- Added offline parser proposals from sample logs, with tokens, inferred event fields,
  ordered submessage alternatives, conventional textual severity mappings and sample coverage.
- Added raw token snippets and string-constant previews to event mapping.
- Added source-order regex element navigation with message highlights and explicit unsupported-syntax diagnostics.
- Added regression tests and a guide describing inference assumptions and debugging limits.

## 2.0.1 — 2026-10-14

- Added visible borders and inner padding to message, regex and configuration editors.
- Aligned text inputs, type selectors and buttons across native platforms.
- Kept token format builders on the same row and allocated more width to formats.
- Removed unnecessary input minimum widths that could overflow narrow grid columns.
- Widened the regex timeout input to prevent clipped values on Linux.
- Added native regression checks for wrapped regexes, compact viewports and token alignment.
- Validated the UI on Windows and Ubuntu 26.04 LTS under WSLg.

## 2.0.0 — 2026-10-14

- Added a native Avalonia desktop edition with Windows, Linux and macOS targets.
- Reused ParserCore for properties, regex debugging, token generation, event mapping,
  severity rules, extra processors and ordered submessage routing.
- Added colored message captures, regex group navigation, token snippets, format
  templates, 100-step undo/redo, offline English help and a log-file workbench.
- Added native UI regression tests and self-contained Linux x64 / Windows x64 packaging.
- Verified the native UI on Windows and Ubuntu 26.04 LTS x64 under WSLg.
- Kept the existing Windows WinForms solution available separately. macOS targets
  are available from source but have not been runtime-tested in this release.

## 1.1.0 — 2026-10-14

- Translated all application menus, dialogs, tooltips, accessibility descriptions,
  validation messages and test results into English.
- Translated all eleven searchable offline help topics and the user guide.
- Updated UI regression expectations and screenshots for the English interface.
- Set English framework diagnostic messages without changing the culture used
  for data or regular expressions. Native Windows dialogs follow Windows language settings.
- Prepared C# sources and a matching framework-dependent application package.

Requires Windows and .NET 10 Windows Desktop Runtime. Parser properties, token
names, user log content and connector expressions are preserved as entered.
