namespace ParserDesigner;

internal sealed record HelpTopic(string Id, string Title, string Text);

/// <summary>
/// Offline help topics, shared by both editions. Layout rules, kept by every topic so the help reads easily:
/// a section starts with a heading line (short, no closing period, after a blank line); paragraphs stay short;
/// options and steps are lists ("- " or "1. "). The help windows draw heading lines in bold (see IsHeading).
/// </summary>
internal static class HelpTopics
{
    /// <summary>Longest heading line; longer lines are text.</summary>
    internal const int MaxHeadingLength = 60;

    /// <summary>True when line <paramref name="index"/> is a section heading: a short line that follows a blank line
    /// (or starts the text), introduces the next line, does not end with a period and is not a list item,
    /// an indented example or a key=value line.</summary>
    internal static bool IsHeading(IReadOnlyList<string> lines, int index)
    {
        string line = lines[index];
        if (line.Length is 0 or > MaxHeadingLength || char.IsWhiteSpace(line[0]) || char.IsDigit(line[0]) ||
            line.StartsWith("- ", StringComparison.Ordinal) || line.EndsWith('.') || line.Contains('='))
            return false;
        return (index == 0 || lines[index - 1].Trim().Length == 0) && index + 1 < lines.Count && lines[index + 1].Trim().Length > 0;
    }

    public static readonly HelpTopic[] All =
    [
        new("field-catalog", "Event field catalog: types, limits and local definitions", """
In Event mapping, the field catalog shows each field's type and documented length. Selecting a field displays ranges, special restrictions and the documentation source.
These are reference limits: the preview does not truncate values or run connector conversions.

Sources
Built-ins follow the connector CE 24.3 guide (July 2024), pages 184–189. A length of n/a differs from an unspecified limit. Source ambiguities are marked. Verify limits for the deployed connector and destination.
The catalog also follows the public event format reference, Version 27 (April 2024):
- It adds agentSeverity, eventOutcome, reason, deviceDirection, the device/source/destination process IDs and deviceCustomFloatingPoint1-4 (Double).
- Interface names allow 128 characters and URI fields 2048.
- Fields the standard reserves for event consumers (agent* other than agentSeverity, customer*, zone references, geo-location, eventId) are marked, and Event mapping and the schema check warn when a parser sets them.
- parserVersion (8 characters) and parserIdentifier (36) identify the parser file that processed the event; connector parsers set them, so they are ordinary fields here.

Older and misspelled field names
For a field the catalog or profile does not define, Event mapping and the schema check:
- name the documented field when it is an older name that shipped parsers still use (targetAddress → destinationAddress, customString1 → deviceCustomString1, eventName → name);
- suggest the nearest field for a likely misspelling (deviceCusomString6 → deviceCustomString6).

Manage fields
Manage fields opens the local catalog editor.
- New field creates a definition; Save definition persists its key, type, length, restrictions and source.
- Editing a built-in creates a local override.
- Remove override / custom field restores the vendor entry or removes a custom entry.
Existing parser assignments are retained. Save before switching entries or closing; unsaved form changes are discarded. Saved catalog changes remain even if you cancel the mapping dialog.

Where definitions are stored
Definitions are stored in event-fields.json under the user's local application-data directory / ConnectorParserStudio. The exact path is shown in the manager. They survive restarts and upgrades. No server is contacted.

Adding an entry does not create a field in the target connector's schema. Verify target support. Type names are editable for future vendor additions, but defining a type does not implement its conversion.
"""),
        new("presets", "Regex preset library and selection groups", """
The cross-platform main and submessage regex editors share Regex presets.

Replace a selection with a preset
1. Select literal text in the regex editor, such as 192.0.2.1.
2. Open the library and choose IPv4.
3. Click Check and replace selection.
The preset must match the entire selection as literal text, not as another regex. A mismatch, invalid expression or timeout leaves the editor unchanged. The resulting full regex must also compile. A single example does not prove that other logs still match.

Edit the library
- New creates a preset. Edit Name, Regex and Description, then Save preset.
- Delete removes the selected saved preset.
- Save edits before applying them; closing or choosing another preset discards unsaved form edits.
The library is stored locally in regex-presets.json under the user's local application-data directory / ConnectorParserStudio. The exact path is shown in the dialog. It is shared by both editors and persists across restarts and application upgrades. No network service is used.

Built-in presets
Built-ins include IPv4, IPv6, ASCII FQDN labels, colon-separated MAC, unsigned integer and UUID text shape. Read each description for limitations. All can be edited or removed.

Groups
- Replacement adds a noncapturing wrapper (?:...) so alternatives stay scoped. Groups inside a custom preset still count.
- Group selection wraps the selected regex text in a capturing group; it does not escape it.
Review token counts and submessage field order after adding captures. Both edits can be undone with Ctrl+Z.

This is a .NET preview; validate the parser in the target connector Java runtime before deployment.
"""),
        new("assistance", "Cross-platform: regex elements and configuration checks", """
Configuration checks
Use Check configuration to see suggested fixes in Diagnostics. Double-click a Diagnostics line that cites a configuration line ("Line 12 · …", or a duplicate key's "lines 4, 9") to select that line in Configuration .properties; see the topic Cross-platform workbench: editors, files and layout.

Token snippets in Event mapping
In Event mapping, snippets show tokens from the first extracted event or regex match in Message. Repeated regex groups show the last capture. Hover for more text. Use Event preview / tests to see supported conversions, mappings and downstream processors.

Regex elements
Press F5 and open Regex elements. Use the Element arrows, select a row or click inside the regex on that tab.
The selected source element and its text spans are highlighted, including literals, classes, quantifiers and groups. Repeated elements may have multiple captures. Zero-length assertions show positions; skipped alternatives have no captures.
Element stepping follows source order, not internal backtracking.

Partial matches
When the complete regex fails, PARTIAL may highlight a matching prefix in orange. Use Regex elements or the Element arrows to inspect it.
- This is a prefix hypothesis, not the engine's first failure; actual parser matching and routing remain unsuccessful. The capture table still requires a complete match.
- Partial probes keep quantifiers intact and do not enter unfinished repeated groups or lookarounds. The search is bounded to two seconds.
- Unsupported constructs (backreferences, named/balancing groups, conditionals, inline flags/comments and nested classes) are explained in Diagnostics; capture debug remains available.

Submessages workbench
In the cross-platform Submessages workbench, the extracted submessage.token value and Regex remain visible above tabs for Captures, Regex elements, Fields / types, Mappings and Diagnostics.
- Press F5 or enable Automatic preview. Capture rows and regex groups highlight positions relative to the body token; Element arrows also select literals and other atoms.
- The selected pattern is tested independently against the body, even if another alternative wins routing. Actual route remains visible separately; a NOT used notice prevents confusing this independent preview with connector routing.
- Editing cancels stale previews.
- The Original log tab holds the editable full event. Body and ID token dropdowns list declared main tokens. Changing the body token or original log automatically re-extracts the body.
- Pattern edits keep the body visible even if a submessage regex is invalid. Press F5 to refresh debugging; the body label explains extraction failures.
- Trim submessage affects matching while the view preserves the raw token.
These controls are shared by Windows, Linux and macOS builds.
"""),
        new("workbench", "Cross-platform workbench: editors, files and layout", """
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
"""),
        new("appearance", "Appearance: theme, fonts and command groups", """
Command groups
In the cross-platform main window, choose Parser > Open parser to load a configuration.
- The File group contains New, Save, Save as and Load message.
- The Testing group contains Event preview / tests, CEF events and Test log file.
- In a window narrower than 1,100 pixels, Category maps, Severity / processors and CEF events move into More… at the end of the toolbar.
- Help (F1) sits in the header beside Fonts… and opens the topic for the parser family in use.

Theme and fonts
The header changes the appearance of every open window immediately.
- Theme: Light, Dark, or System theme (follows the operating system setting).
- Fonts…: the interface font and the text-editor font (Message, pattern, Configuration .properties and the editors in dialogs), each with its size in pixels. Each font name in the lists is drawn in that font.
- Monospaced only (off when the dialog opens) lists only editor fonts whose letters all have the same width, which keeps log columns aligned.
- Changes show while the dialog is open; Save keeps them, Cancel restores the previous fonts, and Restore defaults returns to the built-in fonts at 14 px.
- Control heights follow the interface font size, so a smaller font also gives tighter buttons, fields and tabs.
- Ctrl+mouse wheel, Ctrl+plus, Ctrl+minus and Ctrl+0 in any editor change the editor size without opening the dialog.
Capture highlights use the same colors in both themes, with dark text for contrast.

Saved settings
The theme is saved as soon as it changes; fonts are saved only by Save in the Fonts dialog. Both are kept in appearance.properties and applied again every time the application starts:
- Windows: %LOCALAPPDATA%\ConnectorParserStudio\appearance.properties
- Linux: ~/.local/share/ConnectorParserStudio/appearance.properties
The settings belong to the current user on this computer; other users and other computers keep their own. They are not part of any parser .properties file, and because the folder is outside the application folder they survive installing a newer version.
If the file cannot be written, the new choice stays in effect until the application closes and a message says it could not be saved. Delete the file to return to the defaults.

More fonts on Linux and WSL
On Linux the font lists show only the fonts installed on that Linux system, plus the bundled Selawik and Cascadia Mono, so they can be much shorter than on Windows.
Fonts are read when the application starts: after adding fonts, close and reopen it. In a terminal, fc-list : family | sort -u | wc -l counts the font families Linux knows.

Use the Windows fonts under WSL (nothing to download)
1. Copy these three lines, paste them into the WSL terminal and press Enter:
mkdir -p ~/.config/fontconfig
echo '<fontconfig><dir>/mnt/c/Windows/Fonts</dir></fontconfig>' > ~/.config/fontconfig/fonts.conf
fc-cache -f
2. Wait for the prompt to return: the first fc-cache run can take a minute, because it reads the Windows drive.
3. Restart the application.
To check, paste fc-list | grep -c /mnt/c/Windows/Fonts; a number above 0 means the Windows fonts are visible.
The echo line replaces an existing ~/.config/fontconfig/fonts.conf. The setting affects only your WSL user.

Fonts installed for one Windows user only
They are in C:\Users\<name>\AppData\Local\Microsoft\Windows\Fonts. To list them too, paste this line instead of the echo line above, with your Windows user name in place of NAME, then run fc-cache -f:
echo '<fontconfig><dir>/mnt/c/Windows/Fonts</dir><dir>/mnt/c/Users/NAME/AppData/Local/Microsoft/Windows/Fonts</dir></fontconfig>' > ~/.config/fontconfig/fonts.conf

Undo or refresh the WSL fonts
- After installing new fonts in Windows, paste fc-cache -f again.
- To undo, paste this line:
rm ~/.config/fontconfig/fonts.conf && fc-cache -f

Install extra fonts on Linux
1. Font packages: copy this line, paste it into the terminal and press Enter (pick the packages you want):
sudo apt update && sudo apt install fonts-noto fonts-liberation fonts-firacode fonts-jetbrains-mono fonts-hack fonts-ibm-plex
2. Or a downloaded .ttf or .otf file: paste these lines, with the file's path in place of FILE:
mkdir -p ~/.local/share/fonts
cp FILE ~/.local/share/fonts/ && fc-cache -f
3. Restart the application.

A saved font that a computer does not have falls back to the default font. Tick Monospaced only to list just the fixed-width fonts for the Text editors.

WinForms edition
- View offers Light theme, Dark theme and System theme, and Fonts and theme… to choose the interface font and the editor font with the Windows font picker (size in points, bold and italic; Monospaced fonts only limits the editor list).
- Changes show at once in every window; Save keeps them in appearance-windows.properties in the same folder, Cancel restores the previous look, Restore defaults returns to Segoe UI 10 pt and Consolas 10 pt.
- In any editor, Ctrl+F finds and Ctrl+H replaces (F3 and Shift+F3 find again, Esc closes), and Ctrl+mouse wheel, Ctrl+plus, Ctrl+minus and Ctrl+0 change the size of every editor. View has the same commands.
- File → Recent files lists up to ten parsers and ten message files, shared with the cross-platform edition.
- Configuration .properties shows line numbers, and the status line shows the caret line and column (Ln, Col) of the editor you are working in. Files with LF line ends are shown one property per line and saved with LF again.
- After Load message…, the title bar and the Message caption name the file, with (edited) once Message changes; Reload message reads the file again and asks first when Message was edited.
- Message, Regex and the lower area are divided by splitters, as are the debug table and Diagnostics; double-click a splitter for its default position. The positions are kept in layout-windows.properties.
- Right-click the debug table, or the logs and captures in Test log file, for Copy row (also Ctrl+C), Copy value (the whole value, never shortened) and Copy all rows. Tab headers follow the theme.

Other parser families in the WinForms edition
Parsers of other families open too: JSON, Delimited, Key-value, XML (XPath, node path or XQuery), Database and SNMP. The working field then holds the family's setting (event location, delimiter, key-value delimiters, SQL query or trap types), the debug tab becomes "<family> tokens" with one row per token and event, and Message highlights the values.
Tokens from regex, Submessages and Test log file stay regex-only in this edition; Event mapping and Severity / processors edit any parser.
"""),
        new("start", "Getting started: from log to event", """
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
"""),
        new("regex", "Regex, Message and the debugger", """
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
"""),
        new("properties", "Properties configuration and saving", """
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
"""),
        new("tokens", "Tokens and data types", """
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
"""),
        new("formats", "Date, time and RegexToken formats", """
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
"""),
        new("mapping", "Event mapping and operations", """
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
"""),
        new("submessages", "Submessages: multiple log variants", """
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
"""),
        new("batch", "Log file testing and debugging", """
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
"""),
        new("severity", "Severity: normalize device severity", """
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
"""),
        new("processors", "Extra processors: downstream parsers", """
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
"""),
        new("limits", "Preview scope and connector validation", """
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
"""),
        new("json", "JSON parsers and JSON extra processors", """
Author and test both standalone connector JSON parsers (*.jsonparser.properties / *.sdkjsonfilereader.properties) and syslog/regex parsers that delegate a JSON payload via extraprocessor[n].type=json.

Standalone JSON parsers
1. Set trigger.node.location to the JSON event root: / for a single object per event, or an array path such as /records when one document contains multiple events.
2. Open Tokens… to configure token[n].name, token[n].location, type, format and optional isarray. Use Discover from JSON to populate leaf paths from the sample Message.
3. Paths can be relative to trigger.node.location (e.g. /user/name) or full paths from root (e.g. /records/user/name). Envelope fields outside an array trigger fall back to the document root.
4. Set additionaldata.enabled=true to emit unmapped JSON leaf fields as additionaldata.* in the local event preview.
5. Use New to choose a JSON template and Test log file… to batch-test .json / .jsonl files.

JSON token formats (token[n].format)
- __uri(): every leaf below the node as path:value joined with |/, the path starting with the node's name; strings keep their quotes (actors/name:"carol"|/actors/kind:"User"). Read values from it with a regular expression.
- __collection(keyField, withPrefix, withPostfix, mapFile): on an array of objects, each object's keyField value names tokens for its other members, as [node->]key[->member]. Both flags default to true; the optional map file (key,name lines) renames keys. Map the generated names directly; a name this event's array lacks reads as null with a note.
- __subParse(mapFile): the map file (key,name lines) names a sub-parser for the token's value; name.jsonparser.properties parses the same event and its fields are merged over the parent's. A value the map lacks keeps the parent event, with a note. Choose a dependency root so map and sub-parser files can be found; they are looked for beside the parser (or the map) first.

Syslog / Regex + JSON extra processor
Configure a regex parser to extract the syslog header and JSON body into event.message, then attach a JSON processor in Severity / processors…:
  extraprocessor.count=1
  extraprocessor[0].type=json
  extraprocessor[0].filename=custom/payload.jsonparser.properties
  extraprocessor[0].field=event.message
  extraprocessor[0].flexagent=true
  extraprocessor[0].clearfieldafterparsing=false

Dependency root
In Event preview / tests… and Log workbench, choose the dependency root directory containing the referenced .jsonparser.properties file. The preview respects event-mapping override and field-clearing options, and continues into subsequent CSV map processors and native categorization.
"""),
        new("parser-formats", "Delimited, Key-value, XML & Database parsers", """
In addition to Regex and JSON, the cross-platform workbench supports authoring, token discovery, event preview, and batch testing for all other connector parser families.

Delimited (*.sdkfilereader.properties)
- Set delimiter (e.g. , | ; or \t), optional quote character (or quote=none), comments.start.with, and trim.tokens.
- Tokens extract columns by 0-based index (or explicit token[n].location).

Key-value (*.sdkkeyvaluefilereader.properties / *.keyvalueparser.properties)
- Set key.delimiter (e.g. space, comma, or multi-character &&) and key.value.delimiter (default =).
- Supports quoted values, keyvalue.casesensitive, concatenatevalues, and additionaldata.enabled=true for unmapped keys.

XML (*.xmlparser.properties / *.sdkxmlfilereader.properties)
- XPath style: set trigger.node.location to the event element XPath (e.g. / or /Events/Event) and optional namespace[n].prefix / namespace[n].uri declarations. Token locations accept element and attribute XPaths (e.g. System/EventID or System/TimeCreated/@SystemTime).
- Dotted node path: set unique.element.path, e.g. root.children(request).children(upstream). Token locations walk from each event element with parent, child(name), children(name)[n], attribute(name) or attribute(prefix:name), text, cdata and element, plus filters such as child(Field){child(Name).text="Port"}.child(Value).text, {attribute(status).In."open,closed"}, {text.Matches."regex"} and {attribute(id)=self.attribute(id)} (self is the event element).
- Writing a node path into the XML event location field saves it as unique.element.path; an XPath saves as trigger.node.location. Discovered fields use the same style as the event location.
- DTDs and external entities are prohibited for safety.

XQuery (*.xqueryparser.properties)
- trigger.node.expression selects the event nodes; one event per node. Optional hop.node[n].name / hop.node[n].expression define named nodes on the way, used as $name in later expressions (e.g. hop.node[0].expression=/report/hosts/host, trigger.node.expression=$host/findings/finding). $root is the document; root.nodes renames it.
- token[n].expression is read from token[n].node: the trigger node when empty, a hop name, or root. The trigger is also available as $name (trigger.node.name, else the last element name of the trigger path).
- namespace[n].prefix=default with the URI lets unprefixed names match a document's default namespace.
- extraevent[n].filename runs another XQuery parser on the same document (the file name plus .xqueryparser.properties, under the parser's folder); its events follow the main ones.
- The preview evaluates expressions as XPath 1.0 with the variables above. It also accepts eq/ne/lt/le/gt/ge, the fn: prefix, comma sequences, and exists, empty, lower-case, upper-case, ends-with, string-join, matches and replace. for/let, if/then/else and element constructors are reported as not evaluated; confirm those in the connector.

SNMP traps (sdksnmp.N.snmptrap.properties / sdksnmp.N.sdksnmptrap.properties)
- sdksnmp.N.snmptrap: the varbinds fill the tokens in order (varbind 0 is token[0]). N is the trap type the file receives; traps of another type are skipped.
- sdksnmp.N.sdksnmptrap: trap.types (e.g. 0,1,6) lists the trap types to capture and must come before token.count; each token names its varbind with token[n].oid. A varbind OID with an instance suffix (.0) also matches. trap.types or any token[n].oid identifies the family without a file name.
- Paste traps into Message: the trap dump the connector logs for traps it is not configured for (Received SNMPv1 trap, Trap Type : 6, VarBind #0, the OID line, StringValue: …), or one OID = value line per varbind (snmptrapd style; STRING:, IpAddress: and other type prefixes and quotes are removed). An empty line or a Received SNMP line starts the next trap; each trap is one event.
- The SNMP trap types field edits trap.types; Tokens… discovers the varbind OIDs of the first trap. The connector itself receives traps over UDP; the preview reads only the text you paste.

Database (*.sdkdatabase.properties / *.sdkibdatabase.properties / *.sdktbdatabase.properties)
- Configure query=SELECT ... and column tokens. Local preview simulates result rows offline using JSON objects/arrays, CSV with a header row, or key=value sample rows (no JDBC connection is executed).
- Without token declarations (most shipped database parsers), the mappings name the query's result columns: the SELECT list's columns (aliases, CAST(... AS name)) and the connector's _DB_* values (_DB_HOST and others, filled at run time; add them to the sample row to preview them) act as tokens.
- Columns match without regard to case, as JDBC labels do; sample-row columns outside the SELECT list pass through; a column the query does not return reads as null, with a note, so __oneOf(a,b) picks the column that exists.

Extra processors (chaining formats)
- Attach downstream processors in Severity / processors… with type set to regex, delimited, json, keyvalue, standardkeyvalue, xml, map or ntsubparser.
- Event preview / tests… and Log workbench resolve linked files under the dependency root, apply event-mapping override and field-clearing settings, and continue through maps and native categorization.
"""),
        new("java-regex", "Java regex check: java.util.regex versus the .NET preview", """
The connector runs connector parser regexes with java.util.regex. This application previews them with .NET, which agrees for most patterns but not all. Java regex check… (next to the regex tools) compares the two for the working regex and the events in Message, one per line.

Pattern
Each finding has a kind:
- Java error: the connector cannot compile it, e.g. (?'name'...), balancing groups, conditionals, (?#comments), the (n) flag, group names with _ , or lookbehind with * or +.
- .NET error: only Java accepts it, e.g. \h, \R, \X, \Q...\E, \x{...}, \p{Alpha} or \p{InGreek}, or the (U), (u), (d) flags.
- Differs: both compile it but match differently, e.g. && class intersection, .NET -[...] subtraction, \v, \p{Is...}, three-digit octal escapes such as \0101 (Java reads A; .NET reads \010 then 1), or ignoring case for non-ASCII letters (Java's (?i) and ignore-case option fold only A–Z unless (?u) is set).
- Note: \d \w \s \b are ASCII-only in Java and Unicode in .NET; Java's dot also stops at \r. These become Differs when the samples contain non-ASCII text or carriage returns.

Samples
Each line is matched as a whole event (Java Matcher.matches()) three ways:
1. .NET as previewed.
2. .NET with the pattern rewritten to Java's defaults (ASCII classes, Java's dot, Java's \0 octal escapes, case-sensitive non-ASCII letters when case is ignored, and Java-only syntax: POSIX classes such as \p{Alpha}, \h, \R, \x{...}, && class intersection and nested classes).
3. java.util.regex itself, when a Java runtime is installed.
Lines that differ show the groups that differ.

Java runtime
The check looks for java in JAVA_HOME\bin, then PATH. It writes a small RegexProbe.java to a temporary folder and runs it in source-file mode (Java 11 or later); the folder is deleted afterwards. Nothing leaves the computer.
Without Java, the first two comparisons still run. A .NET error finding still means the app's own preview cannot run the pattern; the second comparison shows what Java would match.

This is a comparison aid, not connector emulation. Test the parser in the target connector before deployment.
"""),
        new("schema-profiles", "Schema profiles and the event field table", """
Event field table
Event preview / tests… shows the final event as a table: field, value, the stage that last set it, and a schema check.
- Search filters the table; every word must match the field, value, stage or check. Type error or warning to list only schema findings.
- Select a field to see its history below the table: every stage that wrote it, in pipeline order, with the value before and after (unchanged writes are marked).
- When more than one stage changed a value, Set by adds the number of changes, for example "Conditional map · 2 changes".
- Trace, Diagnostics and JSON have their own tabs.

Schema profile
Limits differ between connector and destination versions, so values are checked against the profile you choose rather than one universal table. A check reports:
- Error: a string longer than MaxLength (it would be truncated); a whole number that does not parse or lies outside Min..Max; an invalid IP or MAC address; a timestamp that is not in milliseconds.
- Warning: a value outside AllowedValues, or an event field the profile does not define (the destination may drop it).
additionaldata.* fields are not part of the schema and are not checked.

Profiles…
The built-in profile "connector parser 24.3 (documented)" holds the field types, lengths and ranges from the connector parser guide (pp. 184–189). It is read-only.
- Copy as new creates a local profile; edit its JSON (Name, Description, Fields with Field, Type, MaxLength, Min, Max, AllowedValues; null means not checked) and Save profile.
- Name profiles after the version you verified, for example "Target destination 7.x".
- Profiles are stored in schema-profiles.json under the local application-data directory / ConnectorParserStudio and survive upgrades.

A profile describes limits you have verified; it does not change the connector's schema.
""")
    ];
}
