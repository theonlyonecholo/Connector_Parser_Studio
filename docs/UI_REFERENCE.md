# Desktop module reference

All paths refer to `csharp/ParserDesigner`. UI text is English. Implementation
comments and identifiers are English. Forms are internal implementation details;
the tests intentionally inspect selected controls through reflection.

## Startup and main session

| File | Ownership |
| --- | --- |
| `Program.cs` | STA entry point, WinForms initialization, loading the saved theme and fonts (`Theme.Initialize`) and the main message loop. |
| `MainForm.cs` | Shared fields, initial sample, layout, control wiring and shutdown. |
| `MainForm.Toolbar.cs` | `CreateToolbar`: grouped File/Parser/Testing/View commands and frequent actions; `FillRecent` builds File → Recent files from the shared `ParserCore.RecentFiles` list. |
| `MainForm.Configuration.cs` | Open/save (`OpenParserFile`, `LoadMessageFile` also serve Recent files and record each file), dirty state, regex synchronization, dialog integration and guarded UI actions. |
| `MainForm.Analysis.cs` | Debounce, cancellation, revision checks, worker serialization, debug rows and reports. |
| `MainForm.Highlighting.cs` | Capture navigation, source-group selection, colors and native caret/scroll preservation. |
| `MainForm.Family.cs` | The configuration's parser family (`RefreshFamily`, captions and regex-only options), the message file name, `(edited)` and Reload message. |

These files form **one partial class**, not separate services. This preserves control
and lifecycle ownership while making responsibilities navigable. Shared state is
deliberate: do not create another independent copy of the current source or result
in a partial file.

`loading` suppresses dirty/preview reactions to initialization and file loading.
`populating` suppresses selection reactions while rebuilding grids. `coloring`
prevents formatting feedback loops. `revision` invalidates outdated async work.

## BatchForm.cs

Owns the log list, summary result array, filtered index list and selected detailed
result. The virtual grid requests values on demand instead of allocating full cells
for every log. Visible row indices are not source line numbers: translate through
the `visible` list before reading or updating a log.

`RunAsync` captures the evaluator, iterates logs in background, reports progress and
restores selection. `SelectLogAsync` serializes detail evaluation and checks a detail
version before publishing. `ApplyParserAsync` replaces the snapshot and reruns the
test. `ConfigurationSource` returns the edited source to the owner when the form
closes. Separate cancellation sources control whole-file and selected-detail work.

## Configuration dialogs

| File | Draft behavior and result |
| --- | --- |
| `TokenDialog.cs` | Reviews `TokenGenerator.Draft`, edits names/types/formats, returns `ResultSource`. Existing metadata follows group index. |
| `TokenFormatDialog.cs` | Builds a decoded format using presets, symbols and editable text; returns `ResultFormat`. |
| `SubmessageDialog.cs` | Owns an editable submessage model. Commits the previous tree node before switching; supports add/remove/reorder and draft testing. Returns `ResultSource`. |
| `EventMappingDialog.cs` | Edits a table of direct `event.*` and `additionaldata.*` assignments; helper controls add/update a target. Pending helper input must be applied or cleared. Diagnostics are advisory except structural validation. |
| `AdvancedDialog.cs` | Edits severity rules and processor source blocks; templates append to the draft. |
| `ParserSourceDialog.cs` | Edits a complete source string for batch retesting; validates with `ParserEvaluator` before accepting. |

Dialogs return data only on acceptance. They do not save to disk. The main document
is responsible for the final save and its confirmation flow. A cancelled dialog
must not mutate the owner's configuration.

`TokenDialog` also captures the current Message and preview options. After showing,
it evaluates a bounded preview in the background and fills the read-only snippet
column from the first match's last capture per group. Closing cancels the preview;
late results are ignored. Snippets and their tooltips are never serialized.

The submessage editor clears text history when switching tree nodes to prevent
undo from applying another pattern's text to the currently selected pattern.
Its async group preview uses a version and semaphore to reject stale results.

## Shared presentation modules

### Theme.cs

Applies the light or dark palette, fonts, button, menu and grid styling recursively.
At the form boundary it installs contextual help once (before styling the children,
so the footer is themed too) and asks Windows for a matching title bar. Applying the
theme to a help window must not install another help footer recursively.

Fonts are properties rebuilt from the saved `AppearanceSettings`: `UiFont`, the
editor fonts `MonoFont` and `MonoLargeFont` (Message, one point larger), and heading
fonts scaled with the interface size. A control that sets one of these fonts gets a
role on its first `Apply`, so `Preview`/`Change` can restyle every open form when the
settings change; controls that inherit their parent's font get no role. Fonts are
only assigned when they differ, because a RichTextBox re-formats all text on every
assignment. `Restyling` is true while forms are restyled: recoloring a RichTextBox
raises `TextChanged`, which the main form ignores then. `Changed` lets forms repaint
capture highlights afterwards; highlighted text uses `HighlightInk` in both themes.
`ZoomEditors` changes and saves the editor size in one-point steps.

### Appearance.cs and AppearanceDialog.cs

`AppearanceSettings` (theme, interface and editor font name, size in points and
bold/italic style) is stored in `appearance-windows.properties` in the per-user
folder (`ParserCore.UserData`). Invalid or out-of-range values fall back one by one.
`AppearanceDialog` (View → Fonts and theme…) previews every change, saves on Save
and restores the previous look on Cancel or close. Fonts are chosen with the
Windows `FontDialog`; *Monospaced fonts only* sets `FixedPitchOnly` for the editor.

### EditorTools.cs

`EditorTools.Attach` (called by `Theme.Apply` for every multi-line editor) adds
Ctrl+F, Ctrl+H, F3/Shift+F3 and zoom (Ctrl+wheel, Ctrl+plus/minus, Ctrl+0) and keeps
the selection visible. `FindReplaceForm` is a single modeless window that follows
the editor that opened it: case-insensitive by default, searches wrap around,
Replace all assigns the text once so it is one undo step, and read-only editors get
Find only.

### LineNumberGutter.cs, PaneLayout.cs and ListCopy.cs

`LineNumberGutter` paints line numbers beside Configuration .properties, redrawn on
`UndoTextBox.ViewChanged` (scrolling, keys, mouse selection); its `CaretText` gives
the logical `Ln, Col` shown at the right of the status line. `PaneLayout` stores the
three splitter positions (Message, Regex, debug table) as shares in
`layout-windows.properties`; `MainForm.ApplyPaneLayout` applies each as soon as its
splitter has room (the debug splitter waits until its tab is first shown) and sets the
minimum panel sizes only after moving the splitter inside them. `ListCopy` adds
Copy row / Copy value / Copy all rows to the debug table and the Test log file grids.
Non-regex families are shown through `ParserCore.StructuredDebug`, which reports each
event as a match and each token as a group, so the grid, highlights and capture
stepping need no family-specific code. `Theme` owner-draws tab headers in the theme
colors.

### TokenColors.cs

Provides the deterministic token/group palette used by message highlighting and
grid legends. The same group index must map to the same color in both locations.

### EditHistory.cs

Contains `EditHistory`, `UndoTextBox` and `UndoRichTextBox`. The controls intercept
Ctrl+Z, Ctrl+Y and Ctrl+Shift+Z and offer the same commands in a context menu.
`Begin`/`End` bracket native window-message transactions. `Changed` records one
minimal contiguous text replacement; `CreateChange` computes common prefix/suffix
boundaries. `Restore` suppresses recursive history recording while still raising
normal control changes. `ResetHistory` begins a new document/session boundary.

Capacity is 100 changes. New edits discard redo; formatting-only changes do not
count. The last text snapshot is retained for diffing, with older states stored as
differences. Read-only controls must not apply undo commands.

### HelpTopics.cs

Stores the bundled English topic catalog as `HelpTopic` records. It documents product
behavior and connector concepts with source page references. Keep limitations in
sync with the implementation; do not describe an unsupported conversion as executed.

Keep each topic easy to read: start every section with a heading line (60 characters
at most, no closing period, after a blank line), keep paragraphs short, and write
options and steps as lists (`- ` or `1. `). `IsHeading` recognizes heading lines; both
help windows draw them in bold. A UI test checks that every topic has headings and no
line longer than 500 characters. Copy changed core topics into `docs/USER_GUIDE.md`.

### HelpUi.cs

Installs tooltips, accessible descriptions, F1 routing and a status-strip entry.
State is keyed by form through a weak table. `Describe` associates a control with
text and a topic after it has been attached to its form. Tooltips are disposed when
the form closes. Grid header descriptions explain column semantics.

### HelpWindow.cs

Shows topics and searches both titles and full content. It preserves selection
when possible, displays an explicit empty-search result and supports Escape to
close. It has no dependency on the PDF file at runtime.

## Layout and navigation rules

- Use grouped commands instead of adding another wide main-toolbar button.
- Wrapping flow panels need content-sized table rows, not a fixed height that clips
  a second row. The main toolbar supports overflow as an additional fallback.
- Respect supported minimum sizes; larger default screenshots alone are insufficient.
- Keep Message/Regex editable while viewing results. Preserve selection and scroll
  during formatting and never steal focus from the user to paint highlights.
- Keep labels, keyboard access, F1 routing and accessible descriptions aligned.

See [development recipes](DEVELOPMENT.md) before adding a new editor or preview.
