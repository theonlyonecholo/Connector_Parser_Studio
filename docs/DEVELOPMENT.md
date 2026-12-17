# Development and verification

## Prerequisites and configuration

Use Windows and .NET 10 SDK with Windows Desktop reference packs. No external
NuGet packages are required. The solution uses `.slnx`; use an SDK/IDE that supports
this format. `csharp/Directory.Build.props` defines shared nullable, implicit-usings
and warnings-as-errors settings. Individual UI projects enable WinForms and target
`net10.0-windows`; the core targets `net10.0`.

Run commands from the repository root. If a running executable locks build output,
close it or use a separate `--artifacts-path build/<name>` instead of overwriting it.

## One verification command

```powershell
./scripts/verify.ps1
```

The script stops on any failed command and restores the original working directory.
It does not publish, commit, install packages or alter source formatting. Build
artifacts go to `build/verify`; screenshots go to `build/`.

For individual steps:

```powershell
dotnet build csharp/ConnectorParserStudio.Windows.slnx -c Release --artifacts-path build/dev
dotnet build/dev/bin/ParserCore.Tests/release/ParserCore.Tests.dll
dotnet build/dev/bin/ParserDesigner.UiTests/release/ParserDesigner.UiTests.dll
dotnet format whitespace csharp/ConnectorParserStudio.Windows.slnx --no-restore --verify-no-changes
```

To apply formatting, omit `--verify-no-changes`. Formatting is governed by the
root `.editorconfig`. Generated `bin`/`obj` files are not source files to edit.

## Test ownership

`ParserCore.Tests` is a package-free executable. `CoreSuite.cs` holds the small
harness (`Test`, `Check`, `Throws`) and shared fixtures; each topic file
(`PropertiesTests.cs`, `BatchTests.cs`, `StructuredParserTests.cs`, ...) registers its
checks in a `Register...` method listed in `CoreSuite.Build`. Add new checks to the
matching topic file; test names must be unique. `Program.cs` runs them and prints
PASS/FAIL lines. It checks properties escaping and preservation, token generation, severity,
processor validation, regex captures/timeouts/cancellation, group source mapping,
submessage routing and edits, log loading, format templates and event assignments.

`ParserDesigner.UiTests/Program.cs` runs on an STA thread and pumps WinForms messages.
It creates real forms, reads controls through reflection and exercises their event
handlers. It verifies capture colors, undo/redo capacity, regex navigation,
submessage editing, batch retesting, token formats, event mapping, F1/search and
layout at minimum sizes. Screenshots use `DrawToBitmap`.

Run UI tests in an interactive Windows session. They are not browser tests and
cannot be replaced with a headless Linux run. Their root discovery supports the
standard project output and the documented `build/<name>` artifact layout; arbitrary
output depths require adjusting root discovery first.

The regression programs return nonzero on failure. `csharp/ConnectorParserStudio.Tests`
(xunit v3 on Microsoft.Testing.Platform, opted in by the root `global.json`) exposes
every core check as its own test and runs the native UI program as one test, so
`dotnet test --project csharp/ConnectorParserStudio.Tests` and IDE test explorers run them too.
The UI test is skipped on Linux when no display is set; use `xvfb-run`. The WinForms
UI tests are not part of it. Inspect generated images after visual changes; geometric assertions
do not prove every text label is readable at all DPI settings.

## Adding configuration behavior

1. Implement parsing/validation/source transformation in `ParserCore` first.
2. Work with decoded values and update source through `PropertiesDocument`.
3. Preserve unrelated and unknown extension options. Scope removals narrowly.
4. Add tests for round trips, rejection cases and a realistic example.
5. Add an editor that works on a draft and returns a result only on acceptance.
6. Add the command to the relevant toolbar menu and describe controls with `HelpUi`.
7. Update offline help, module documentation and the English user guide.

## Adding a preview or diagnostic

Capture inputs on the UI thread. Perform expensive work on a worker, honoring
cancellation and time limits. Check the input revision/selection version before
publishing. Return mismatch states separately from invalid configuration and
cancellation. Preserve original UTF-16 positions when trimming or extracting bodies.

If adding real connector expression evaluation, define the supported grammar and
operation list explicitly, add conversion/routing tests and update compatibility
claims. Merely displaying an expression is not executing it.

## Adding types, fields or help

- Types/formats: update `TokenFormats`; retain manual formats and unknown loaded types.
- Event fields: update `EventMapping.Fields` from a verified source; keep custom fields.
- Help topic: add a stable ID in `HelpTopics`, map the form in `HelpUi`, and annotate
  controls after the theme/help installation. Tests currently assert the topic count.
- New text field: use the undo-aware control when editable; reset history at document
  or tree-node boundaries, not after every user change.

## Code knowledge graph (optional)

The repository can carry a [graphify](https://github.com/safishamsi/graphify)
knowledge graph of the code and documentation, for navigation and for AI coding
assistants. It is optional: no build, test or package step reads it.

- Only `graphify-out/graph.json` and `graphify-out/GRAPH_REPORT.md` are committed.
  `.gitignore` keeps the extraction cache, `graph.html` and run state local.
- `.graphifyignore` (gitignore syntax) leaves out NuGet `packages.lock.json` files,
  third-party license and font notice texts, and `scripts/packaged-examples.txt`.
  These add package-version and notice nodes that hide the project structure.
- After changing code, `graphify update .` refreshes the code part of the graph
  (no model cost). Rebuilding after documentation or screenshot changes re-extracts
  those files with a model.
- Documentation extraction writes C# references without the namespace segment
  (`csharp_parsercore_tokenlengthlimit_tokenlengthlimit`), while the C# extractor
  emits `csharp_parsercore_tokenlengthlimit_parsercore_tokenlengthlimit`. Unmatched
  references silently drop documentation-to-code links, and a document that names a
  class can add a duplicate node for it. After any rebuild that re-extracts
  documentation, run
  `"$(cat graphify-out/.graphify_python)" tools/graphify/remap_semantic_ids.py`
  from the repository root, then rebuild with `--force` (served from cache). It
  points references at the real code nodes, removes the duplicates, and reports
  references it cannot match. A document node labelled exactly as a code type
  (`PropertiesDocument`) is folded into that type when the name is multi-word
  CamelCase and only one code node carries it. Add `--dry-run` to list the
  mapping without changing the cache. Re-extracting a document can also rename its nodes
  while other documents still cite the old names; add such renames to `MANUAL`
  in the script. References into the excluded notice files are expected to stay
  unmatched.
- File names containing `token` followed by a separator are skipped as possible
  secrets, so a screenshot named `token-snippets.png` is never extracted; give
  such assets a suffix (`token-snippets-windows.png`).

## Release preparation

Run verification, inspect UI screenshots and test representative saved parsers in
the intended connector. Copy the full framework-dependent output folder.
Keep artifacts, temporary files, local IDE state and machine-specific settings out
of source control. The committed README image is a curated documentation asset;
update it intentionally rather than committing every generated screenshot.

The PDF reference is not a runtime requirement. Its redistribution/license status
is separate from the C# build.
