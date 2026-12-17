# Cross-platform desktop edition — 2.8.9

This edition uses C# / .NET 10, Avalonia 12.1.4 and AvaloniaEdit 12.0.0.
Both regex editors include a persistent local [regex preset library](REGEX_PRESETS.md)
and a button to wrap selected text in a capturing group.
The [submessage workbench](SUBMESSAGE_WORKBENCH.md) includes routing-ID previews,
search and a shared connector field picker. URLs remain plain text for highlighting.
Event mapping includes a [field catalog](EVENT_FIELD_CATALOG.md) with documented
types, lengths and restrictions, plus persistent custom definitions and overrides.
It also supports token search with snippets and [category map creation](CATEGORY_MAPS.md).
It is a native desktop application, not a website or a Wine wrapper. The existing
WinForms edition remains available in its separate Windows solution.

The log workbench colors the selected event by result: green for passed regex
stages, red for failed-stage input or an unresolved message-ID token, and orange
for estimated partial prefixes or evaluation errors. Capture selection is blue.
Red does not identify a proven first failing character. For multiple failed
submessage patterns, partial highlighting previews the first attempted pattern;
use Edit submessage to inspect other alternatives. Prefix-debug offsets are
relative to the tested input (the body token for submessages). Empty inputs and
missing suffixes are explained in text. These colors do not validate connector
token conversions, transformations or extra processors.

## Ready-to-run packages

The prepared distribution has `app/linux-x64/` and `app/win-x64/`. Both include
the .NET runtime. Keep every file in the selected directory together; copying
only the launcher is insufficient. The application does not require administrator
access to edit files in a directory you own. Operating-system library installation
may require administrator access.

On Ubuntu, extract the Linux archive, open a terminal in its directory, then run:

```bash
chmod +x ConnectorParserStudio.CrossPlatform
./ConnectorParserStudio.CrossPlatform
```

Use an interactive Linux desktop with X11 or XWayland. The application currently
uses Avalonia's X11 backend, including under WSLg. Install its native dependencies:

```bash
sudo apt update
sudo apt install libx11-6 libice6 libsm6 libfontconfig1
# Ubuntu 26.04:
sudo apt install libicu78
# Ubuntu 24.04 uses libicu74 instead.
```

ICU is required for Unicode/globalization support; do not enable invariant
globalization as a workaround because that changes text and regex behavior.
Without ICU, .NET stops before the window opens with only "Couldn't find a valid
ICU package". The packaged `connector-parser-studio.sh` launcher checks ICU, the
X11 libraries and a display first and names what is missing.
See [Avalonia's platform requirements](https://docs.avaloniaui.net/docs/supported-platforms)
and [.NET on Ubuntu](https://learn.microsoft.com/en-us/dotnet/core/install/linux-ubuntu-install)
for other distributions and system dependencies.

On Windows, run `app/win-x64/ConnectorParserStudio.CrossPlatform.exe`.
The package is unsigned; corporate application policies can still require IT approval.

## Build from source

Install the .NET 10 SDK. Avalonia dependencies are downloaded from NuGet; no
Windows Desktop SDK or Visual Studio installation is needed for this solution.
Use the cross-platform NuGet configuration explicitly: the older Windows solution
retains its package-free configuration.

```bash
dotnet restore csharp/ConnectorParserStudio.slnx --configfile csharp/ParserDesigner.CrossPlatform/NuGet.Config --packages .nuget-packages
dotnet build csharp/ConnectorParserStudio.slnx -c Release --no-restore
dotnet run --project csharp/ParserDesigner.CrossPlatform -c Release --no-build
```

Publish a self-contained application for a selected platform:

```bash
dotnet publish csharp/ParserDesigner.CrossPlatform -c Release -r linux-x64 --self-contained true --source https://api.nuget.org/v3/index.json -o build/publish/linux-x64
```

Other runtime identifiers are `win-x64`, `linux-arm64`, `osx-arm64` and `osx-x64`.
The macOS targets use the same source, but have not been executed on a Mac in this
release. A distributable macOS `.app` bundle, code signing and notarization are not
included. Mobile and browser targets are not part of this edition.

## Verification

```bash
bash scripts/verify-cross-platform.sh
```

On Windows with PowerShell:

```powershell
./scripts/verify-cross-platform.ps1
```

The UI regression executable requires a graphical session. On a headless Linux
machine, use `xvfb-run -a bash scripts/verify-cross-platform.sh` after installing
Xvfb and the native dependencies. `--skip-ui` (PowerShell: `-SkipUi`) runs the
remaining checks only; it does not establish UI compatibility.

`dotnet test --project csharp/ConnectorParserStudio.Tests -c Release` runs the same core checks
(one test each) and the UI program; CI runs the verification script on Windows and
Ubuntu (`.github/workflows/ci.yml`).

The release was checked on Windows and Ubuntu 26.04 LTS x64 under WSLg.
Tests exercise real native controls: group highlighting, 100-step undo/redo,
searchable help, token snippets/formats, JSON and structured token editors,
mapping/severity export, submessage editing, batch routing, filters, selection
retention and stale progress handling, two-way token navigation, editor and list
copy menus, Find/Replace, Diagnostics line jumps, the caret position, message file
names, Reload message, recent files, remembered pane proportions and the
minimum-window pane layout. Settings files are redirected to temporary paths, so
test runs never change the user's theme, recent files or layout.
The core regressions cover parser semantics across all six parser families,
dotted XML node paths, chained and conditional extra processors (including the NT
subparser and regex/range/expression map files), token-less database parsers,
includes and dependencies named from the parser root, schema profiles, the 4,000-character String token limit, Java regex checks, severity normalization, multiline and
line-filter rules, file round trips, configuration checks and regex-element
instrumentation. See [Parser formats](PARSER_FORMATS.md) and
[Parser assistance](PARSER_ASSISTANCE.md) for the workflows.
Native file pickers use each operating system's desktop integration; picker clicks
are not automated by the regression executable.

## Usage and differences from WinForms

- The wrapping toolbar groups its actions under File, Parser and Testing captions.
  Choose **Parser → Open parser…** for configurations and **File → Load message…**
  for sample data.
  The header selects the theme (Light, Dark, System), and **Fonts…** chooses the
  interface and text-editor fonts and sizes; control heights follow the interface
  font size. Choices apply immediately and are saved per user in
  `appearance.properties` (`%LOCALAPPDATA%\ConnectorParserStudio` on Windows,
  `~/.local/share/ConnectorParserStudio` on Linux), so the next start uses them.
- **Java regex check…** (regex mode) compares the working regex in .NET and
  java.util.regex for the events in **Message**.
- **Event preview / tests…** shows a searchable field table with schema checks
  against a selectable profile; **Profiles…** manages local profiles.
- **Message** colors each captured group or extracted structured token. Clicking
  a field/token row or moving the caret onto a `token[n].*`, `event.*`,
  `conditionalmap.*` or `submessage.*token` line in **Configuration .properties**
  highlights that token in **Message** and scrolls straight to its wrapped line
  and column. In the other direction, clicking inside a highlighted value in
  **Message** (or moving the caret there) selects the matching token or capture
  row, names it with its length in the status line and leaves the caret where it
  was. The innermost value wins, so a token inside a selected entire match or
  object is still reachable. A caret outside every value clears the selection and
  restores the analysis status; the token status never hides a warning or error
  tone. Caret moves made by the application (element stepping, event navigation,
  row selection) do not change the selected row. Long regexes wrap without
  inserting newlines.
- Token and capture rows show each value's length. A String value over 4,000
  characters (the ArcSight ESM and Logger destination limit) is marked with ⚠ and
  reported in the status line and **Diagnostics**; **Test log file** counts affected
  events, names the tokens in its hints and offers a *Tokens over 4,000 characters* filter.
- Message, the working pattern and the lower work area share the window height in
  proportion. Splitters resize them, every pane keeps a minimum height so nothing is
  pushed out of view, double-clicking a splitter restores the default layout, and
  the proportions are remembered between sessions.
- `.properties` editors show line numbers, and the status row shows the focused
  editor's caret line and column. Double-click a **Diagnostics** line that cites a
  configuration line (`Line 12 · …`, duplicate-key `lines 4, 9`, a load error) to
  select it in `Configuration .properties`; lines citing Message input do not jump.
- Right-click any editor (Message, pattern, `Configuration .properties`, **Diagnostics**)
  for Find… (Ctrl+F), Replace… (Ctrl+H, editable text only), Copy, Copy all and
  Select all (Cut and Paste where editable), plus Zoom in / Zoom out / Reset zoom;
  Ctrl+mouse wheel, Ctrl+plus, Ctrl+minus and Ctrl+0 resize every editor and save
  the size. In the token and field lists Ctrl+C
  copies the selected row; right-click for *Copy value* (full value) or *Copy all rows*.
- After **Load message…** the title bar shows `Message: <file>` and the Message label
  names the file (full path in its tooltip); `(edited)` appears once Message differs
  from the loaded file. **Reload message** reads the file again.
- **Recent…** (File group) reopens one of the last ten parsers or ten message files.
- See the help topic *Cross-platform workbench: editors, files and layout* (also in
  the [user guide](USER_GUIDE.md)) for details.
- **Tokens** includes captured-text snippets, a type selector and a format builder.
- **Submessages** uses a list of collapsible definitions and indented patterns.
  Select a definition to edit its ID; select a pattern to edit its regex and
  mappings. Earlier/Later changes evaluation order. Test before applying.
- **Test log file** shows original line numbers, message IDs, selected routes and
  attempted patterns. Edit a submessage or the full parser to retest all loaded logs.
- **Apply** changes the main editor; **Save** writes to disk. Closing a dirty main
  window offers Save, Discard or Cancel. Ctrl+S / Cmd+S saves; F5 tests (switching
  from `Configuration .properties` to extracted tokens on match or **Diagnostics**
  on error, with color-coded status feedback); F1 opens help; Esc closes secondary
  dialogs.
- Every window and dialog automatically clamps its initial size, minimum bounds
  and startup position to the active screen's logical working area so title-bar
  controls and bottom action buttons stay reachable on small, high-DPI or remote
  console displays.
- AvaloniaEdit provides up to 100 text undo steps and redo. Generated source changes
  are one undo unit. Structural list operations are discarded with Cancel rather
  than undone individually.
- Preview settings remain separate from properties. The parser still uses .NET
  regex locally; verify Java compatibility, conversions and connector operations
  in the connector. No network service or log upload is used by the application.

See the [user guide](USER_GUIDE.md) and offline help for parser concepts and limits.
Platform packaging does not change the `.properties` format.

## Code map

| File | Responsibility |
|---|---|
| `Program.cs` | Platform detection, Fluent theme and application lifecycle |
| `Appearance.cs` | Light/dark theme resources, font resources, control sizes that follow the interface font size, and the saved appearance choice |
| `FontsDialog.cs` | Interface and text-editor font and size, previewed live; Save keeps them per user |
| `Ui.cs` | Shared layouts, DPI-aware screen working-area clamping, Esc dialog close, tooltips, dialogs, editors and capture background painter |
| `MainWindow.cs` | Session state, layout, resizable panes, format-aware controls and multi-format preview |
| `MainWindow.Highlighting.cs` | Message painting, capture/token highlighting and caret-driven navigation |
| `MainWindow.Commands.cs` | File, template, pattern synchronisation and dialog commands |
| `PaneLayout.cs` | Remembered main-window pane proportions (`layout.properties`); the recent files list is `ParserCore.RecentFiles`, shared with WinForms |
| `NewParserDialog.cs` | Starter template picker for regex, JSON, delimited, key-value, XML and database parsers |
| `TokensDialog.cs` | Regex token draft, asynchronous snippets and Java format builder |
| `JsonTokensDialog.cs` | JSON `trigger.node.location`, leaf discovery and live sample extraction |
| `StructuredTokensDialog.cs` | Delimited, key-value, XML and database settings, discovery and live previews |
| `MappingDialog.cs` | Direct event and additionaldata assignments, token snippets and advisory type diagnostics |
| `JavaRegexDialog.cs` | Optional java.util.regex versus .NET comparison for the working regex |
| `SchemaProfilesDialog.cs` | Built-in and per-user schema profiles (JSON editor) |
| `AdvancedDialog.cs` | Severity and extra processor configuration |
| `SubmessagesDialog.cs` | Ordered, collapsible definitions, patterns, local tests and group navigation |
| `CategoryMapDialog.cs` | Structured category CSV editor and vocabulary dictionary management |
| `EventPreviewDialog.cs` | Offline event pipeline evaluation, searchable field table with schema checks, dependency checks and expected-event JSON tests |
| `BatchWindow.cs` | Bounded log/record loading, summary testing, parser quality hints and detailed selected-entry evaluation |
| `HelpDialog.cs` | Searchable offline help; topic text is shared with WinForms; the title is drawn larger and section headings in bold |
| `ParserDesigner.CrossPlatform.Tests` | Native UI regression executable, icon/layout audits and screenshots |

All files above are under `csharp/ParserDesigner.CrossPlatform` unless noted.
`ParserCore` remains shared and has no UI dependency. Regex work runs on background
tasks with bounded operations, cancellation and revision checks. Each worker is
serialized so fast edits cannot accumulate concurrent regex executions.

## Publishing

Run verification first, then `scripts/package-cross-platform.ps1` to create a new
source directory with self-contained Linux and Windows applications. The script
refuses an existing destination. Source and runtime dependency notices accompany
the applications; SHA-256 manifests are generated after copying the files.
Runtime updates require republishing the self-contained applications. If code
signing is added, sign before generating the final manifests and release archives.

The script then runs `scripts/make-archives.cs` (`dotnet run --file`, no other tools
needed). It writes `Connector-Parser-Studio-<version>-win-x64.zip`,
`Connector-Parser-Studio-<version>-linux-x64.tar.gz` and `SHA256SUMS-<version>.txt` next
to the release folder. Each archive has one top folder; tar entries are `root:root`, with
mode 755 for folders, the application binary and the launcher, 644 otherwise. Pass
`-NoArchives` to skip this step, or run the tool on its own:
`dotnet run --file scripts/make-archives.cs -- GitHub-Ready/Connector-Parser-Studio-<version>`.

On Linux and macOS the application uses its bundled fonts from
`ParserDesigner.CrossPlatform/Assets/Fonts`: Selawik, Microsoft's open Segoe UI-compatible
font, for the interface and Cascadia Mono for editors. Both are SIL OFL 1.1; their notices
are in `docs/licenses`. Windows keeps Segoe UI and Cascadia Mono/Consolas from the system.
The font lists show the fonts the Linux system has installed (fontconfig), which under a
fresh WSL Ubuntu is about a dozen families. Under WSL, three pasted lines make the Windows
fonts available: `mkdir -p ~/.config/fontconfig`, then
`echo '<fontconfig><dir>/mnt/c/Windows/Fonts</dir></fontconfig>' > ~/.config/fontconfig/fonts.conf`,
then `fc-cache -f`; on Linux, install font packages (`fonts-noto`, `fonts-liberation`, …) or copy
`.ttf`/`.otf` files to `~/.local/share/fonts` and run `fc-cache -f`. Restart the application
afterwards. The help topic "Appearance: theme, fonts and command groups" gives the steps.
WSLg does not pass the Windows display scale to Linux apps, so under WSL the application
reads it itself (`AppliedDPI` in the Windows registry, through `reg.exe` interop) and
renders at the same scale as the Windows build (`WslDisplayScale.cs`). An explicitly set
`AVALONIA_GLOBAL_SCALE_FACTOR` (for example `1` or `1.5`) overrides it. The window title
bar is drawn by WSLg itself; to enlarge it, set `WESTON_RDP_DEBUG_DESKTOP_SCALING_FACTOR`
in `%USERPROFILE%\.wslgconfig` and run `wsl --shutdown`.

The third-party PDF is not included in the cross-platform distribution. No project
license has been selected yet; dependency licenses do not license the project itself.
