# Graph Report - FlexConnector-Parser-Creator-and-Debugger-main  (2026-12-13)

## Corpus Check
- 184 files · ~146,142 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 49 file(s) not represented in the graph (top: .properties 16, .log 10, .ttf 7)
- WARNING: 49 of 233 files seen (21%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 1702 nodes · 5644 edges · 100 communities (69 shown, 31 thin omitted)
- Extraction: 83% EXTRACTED · 17% INFERRED · 0% AMBIGUOUS · INFERRED: 943 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Community Hubs (Navigation)
- Cross-Platform UI Checks
- Appearance & Density
- Core Test Suite Registration
- Event Pipeline Session
- Cross-Platform App Imports
- Regex Element Debugger
- Regression Test Harness
- Editor Widgets & Ui Helpers
- Configuration Diagnostics
- Structured Leaf Inspection
- CI Workflow
- Dialog Construction
- Parser Suggestion & Properties Edits
- JSON Parser Evaluation
- Undo/Edit History (WinForms)
- Syntax Colorizer
- Properties Document & File I/O
- Coverage & Token Length Limits
- MainWindow Status & Navigation
- Category Map Dialogs
- WinForms Batch Form
- Submessages Dialog
- WinForms MainForm
- Solution & Project Files
- Schema Profiles
- WinForms Help UI
- Batch Log Processing
- WinForms Parser Designer
- Structured Evaluation Results
- Async File Commands
- Event Preview Dialog
- MainWindow Token Highlighting
- XML Parser Evaluator
- Map File Processor
- Capture Highlighting & Debug Rows
- XML Node-Path Evaluation
- Regex Preset Store
- Help Dialog & Buttons
- Event Expressions
- Regex Analysis & Token Generation
- UI Screenshots: Workbench
- XML Node-Path Steps
- Event Field Catalog
- XML Node-Path Parser
- Architecture & Contributing Docs
- Advanced Configuration
- UI Test Program Driver
- Properties Includes
- Core Source Files
- Java Regex Check
- WinForms Submessage Dialog
- UI Screenshots: Main Window
- User Guides & Log Testing
- Recent Files
- Parser Formats Docs
- Regex Debugger Core
- Mapping & Category Commands
- WinForms Theme & Module Reference
- UI Screenshots: Submessages
- Event Preview & Category Docs
- Changelog & Distribution
- Java Regex Report
- Batch Highlighting
- XML Node-Path Value Steps
- Event Mapping Dialog
- UI Screenshots: Mapping & Categories
- Submessage Routing Docs
- Release 2.8.8 Features
- Cross-Platform Edition Docs
- Token Formats & Dev Guide
- WinForms Token Dialog
- Visual Design Docs
- Event Field & Schema Docs
- Event Mapping
- Regex Parser Suggester
- Category Map
- Structured Capture Items
- Public Parser Review
- Event Field Table
- Schema Validator
- XML Filter Kinds
- Extra Processors Docs
- Third-Party & Reference Docs
- Packaging Scripts
- Expected Event Tests
- Regex Preset Editing
- Submessage Preview Captures
- Regex Presets Docs
- App Icon Assets
- Capture Item (WinForms)
- Help Topics
- Property Declarations
- Linux Launcher Script
- Cross-Platform Verify (sh)

## God Nodes (most connected - your core abstractions)
1. `PropertiesDocument` - 132 edges
2. `MainWindow` - 116 edges
3. `ParserCore` - 76 edges
4. `EventPipelineSession` - 57 edges
5. `SubmessagesDialog` - 54 edges
6. `XmlParserEvaluator` - 49 edges
7. `MainForm` - 49 edges
8. `CoreSuite` - 47 edges
9. `JsonParserEvaluator` - 47 edges
10. `BatchWindow` - 42 edges

## Surprising Connections (you probably didn't know these)
- `Theme` --semantically_similar_to--> `Theme and density (Appearance.cs, appearance.properties)`  [INFERRED] [semantically similar]
  csharp/ParserDesigner/Theme.cs → docs/VISUAL_DESIGN.md
- `Seven-column category CSV (getter + six setters)` --references--> `CategoryMap`  [INFERRED]
  docs/CATEGORY_MAPS.md → csharp/ParserCore/CategoryMap.cs
- `Category dictionary (categories.json)` --references--> `CategoryCatalog`  [INFERRED]
  docs/CATEGORY_MAPS.md → csharp/ParserCore/CategoryMap.cs
- `Consumer-reserved fields` --references--> `EventMapping`  [INFERRED]
  docs/EVENT_FIELD_CATALOG.md → csharp/ParserCore/EventMapping.cs
- `Map files (exact/regex/range getters, set.expr setters)` --references--> `MapFileProcessor`  [INFERRED]
  docs/EVENT_PIPELINE.md → csharp/ParserCore/MapFileProcessor.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Bundled SIL OFL fonts for Linux/macOS look** — changelog_release_2_8_3 [INFERRED 0.85]
- **4,000-char String token limit flow** — csharp_parsercore_tokenlengthlimit_parsercore_tokenlengthlimit, csharp_parsercore_eventpipeline_parsercore_eventpipelinesession, csharp_parsercore_parsercoverage_parsercore_parsercoverage, csharp_parserdesigner_crossplatform_batchwindow_parserdesigner_crossplatform_batchwindow [EXTRACTED 1.00]
- **Offline parser family evaluators** — csharp_parsercore_jsonparser_inspection_parsercore_jsonparserevaluator, csharp_parsercore_delimitedparser_parsercore_delimitedparserevaluator, csharp_parsercore_keyvalueparser_parsercore_keyvalueparserevaluator, csharp_parsercore_xmlparser_parsercore_xmlparserevaluator, csharp_parsercore_databaseparser_parsercore_databaseparserevaluator [EXTRACTED 1.00]
- **Supported parser families** — docs_parser_formats_json_parsers, docs_parser_formats_delimited_parsers, docs_parser_formats_key_value_parsers, docs_parser_formats_xml_parsers, docs_parser_formats_database_parsers [EXTRACTED 1.00]
- **Log-to-event configuration pipeline (regex, tokens, submessages, mapping, severity, processors)** — docs_user_guide_regex_debugger, docs_user_guide_tokens_and_types, docs_user_guide_submessages, docs_user_guide_event_mapping, docs_user_guide_severity_mapping, docs_user_guide_extra_processors [EXTRACTED 1.00]
- **Event mapping editor features** — docs_assets_event_mapping_snippets_ubuntu_message_snippet_preview, docs_assets_event_mapping_snippets_ubuntu_manage_fields, docs_assets_event_mapping_snippets_ubuntu_required_field_warning, docs_assets_event_mapping_snippets_ubuntu_token_mapping_table [EXTRACTED 1.00]
- **Parser Studio editions shown in documentation screenshots (Windows, Ubuntu, compact)** — docs_assets_parser_studio_screenshot, docs_assets_parser_studio_ubuntu_screenshot, docs_assets_parser_studio_icons_compact_screenshot [INFERRED 0.85]
- **Cross-platform workbench Ubuntu UI surfaces** — docs_assets_partial_debug_ubuntu_parser_studio_main_window, docs_assets_parser_suggestion_ubuntu_parser_suggestion_dialog, docs_assets_submessage_workbench_ubuntu_submessage_workbench, docs_assets_submessage_workbench_compact_ubuntu_submessage_workbench_compact [INFERRED 0.85]
- **Submessage editor screenshots (compact and partial-match states)** — docs_assets_submessages_compact_submessage_editor_dialog, docs_assets_submessages_partial_ubuntu_submessage_editor_partial_match, docs_assets_submessages_partial_ubuntu_partial_match_diagnostic [INFERRED 0.85]

## Communities (100 total, 31 thin omitted)

### Community 0 - "Cross-Platform UI Checks"
Cohesion: 0.08
Nodes (13): EventFieldPicker, FieldCatalogDialog, JavaRegexDialog, ReportText, JsonTokensDialog, TokenRow, NewParserDialog, StructuredTokensDialog (+5 more)

### Community 1 - "Appearance & Density"
Cohesion: 0.07
Nodes (16): Appearance, Current, SettingsPath, AppearanceSettings, DensityChoice, Comfortable, Compact, ThemeChoice (+8 more)

### Community 2 - "Core Test Suite Registration"
Cohesion: 0.12
Nodes (11): ParserEvaluator, Source, SubmessageConfiguration, BodyToken, IdToken, Messages, Trim, SubmessageDefinition (+3 more)

### Community 3 - "Event Pipeline Session"
Cohesion: 0.15
Nodes (10): EventPipeline, EventPipelineSession, Family, TokenNames, TokenTypes, EventPreview, EventWrite, MapDependency (+2 more)

### Community 5 - "Regex Element Debugger"
Cohesion: 0.08
Nodes (18): PropertyLayout, Position, TextSpan, ElementDebugResult, Summary, RegexElement, RegexElementDebugger, Instrumenter (+10 more)

### Community 6 - "Regression Test Harness"
Cohesion: 0.08
Nodes (8): CoreRegressionTests, Names, UiRegressionTests, ConnectorParserStudio.Tests, ParserCore.Tests, CoreSuite, Cases, CoreTestCase

### Community 8 - "Editor Widgets & Ui Helpers"
Cohesion: 0.11
Nodes (3): RegexEditorActions, RegexPresetsDialog, Ui

### Community 9 - "Configuration Diagnostics"
Cohesion: 0.14
Nodes (3): ConfigurationDiagnostics, ParserInspection, InspectionName

### Community 10 - "Structured Leaf Inspection"
Cohesion: 0.12
Nodes (11): DatabaseParserEvaluator, Query, Source, Tokens, EventCaseResult, KeyValueParserEvaluator, KeyDelimiter, KeyValueDelimiter (+3 more)

### Community 11 - "CI Workflow"
Cohesion: 0.06
Nodes (35): env, name, runs-on, steps, strategy, DOTNET_CLI_TELEMETRY_OPTOUT, DOTNET_NOLOGO, PARSER_SCREENSHOTS (+27 more)

### Community 13 - "Parser Suggestion & Properties Edits"
Cohesion: 0.15
Nodes (4): JsonTokenGenerator, ParserProposal, StructuredParserHelpers, StructuredTokenDefinition

### Community 14 - "JSON Parser Evaluation"
Cohesion: 0.13
Nodes (9): JsonParserEvaluator, JsonEvaluationResult, JsonEventResult, JsonLeaf, Source, Tokens, TriggerLocation, Warnings (+1 more)

### Community 15 - "Undo/Edit History (WinForms)"
Cohesion: 0.12
Nodes (4): EditHistory, Change, UndoRichTextBox, UndoTextBox

### Community 16 - "Syntax Colorizer"
Cohesion: 0.09
Nodes (13): EditorSyntax, SyntaxKind, CharacterClass, Comment, Escape, Group, Operator, Quantifier (+5 more)

### Community 17 - "Properties Document & File I/O"
Cohesion: 0.11
Nodes (5): PropertiesDocument, Entry, Source, Values, Repository layout

### Community 18 - "Coverage & Token Length Limits"
Cohesion: 0.11
Nodes (10): ParserCoverage, AdditionalDataKeys, AverageAdditionalData, DeclaredTokens, OversizedEvents, OversizedTokens, ParsedEvents, UnfilledTokens (+2 more)

### Community 19 - "MainWindow Status & Navigation"
Cohesion: 0.09
Nodes (10): MainWindow, PropertiesType, CurrentJsonEvent, CurrentStructuredEvent, IsDirty, IsJsonMode, MessageMatchesFile, MessageSourceName (+2 more)

### Community 20 - "Category Map Dialogs"
Cohesion: 0.16
Nodes (9): CategoryCatalog, Defaults, CategoryValue, CategoryCatalogDialog, Item, CategoryMapDialog, CategoryValueItem, DraftDirty (+1 more)

### Community 21 - "WinForms Batch Form"
Cohesion: 0.19
Nodes (4): BatchForm, ConfigurationSource, NativePoint, TokenColors

### Community 22 - "Submessages Dialog"
Cohesion: 0.19
Nodes (3): SubmessagesDialog, Node, OthersCollapsed

### Community 24 - "Solution & Project Files"
Cohesion: 0.13
Nodes (14): ConnectorParserStudio.Tests, Microsoft.NET.Sdk, Microsoft.NET.Sdk, Microsoft.NET.Sdk, Microsoft.NET.Sdk, Microsoft.NET.Sdk, net10.0-windows, Microsoft.NET.Sdk (+6 more)

### Community 25 - "Schema Profiles"
Cohesion: 0.20
Nodes (8): SchemaFieldRule, SchemaProfile, SchemaProfileStore, Documented, Path, SavedProfiles, SchemaProfilesDialog, Selected

### Community 26 - "WinForms Help UI"
Cohesion: 0.14
Nodes (5): AdvancedDialog, ResultSource, HelpUi, State, HelpWindow

### Community 27 - "Batch Log Processing"
Cohesion: 0.17
Nodes (6): LogEntry, LogFile, BatchWindow, ConfigurationSource, LogRow, MappingSummary

### Community 28 - "WinForms Parser Designer"
Cohesion: 0.15
Nodes (7): ParserDesigner, ParserCore, ParserSourceDialog, ResultSource, Program, TokenFormatDialog, ResultFormat

### Community 29 - "Structured Evaluation Results"
Cohesion: 0.16
Nodes (6): DelimitedParserEvaluator, Delimiter, Source, Tokens, StructuredEvaluationResult, StructuredEventResult

### Community 31 - "Event Preview Dialog"
Cohesion: 0.18
Nodes (3): EventPreviewDialog, SelectedProfile, VisibleRows

### Community 33 - "XML Parser Evaluator"
Cohesion: 0.22
Nodes (6): XmlParserEvaluator, Source, Tokens, TriggerLocation, UsesNodePaths, Warnings

### Community 34 - "Map File Processor"
Cohesion: 0.19
Nodes (8): MapFileProcessor, CompiledMap, Getter, GetterKind, Exact, Range, Regex, Setter

### Community 35 - "Capture Highlighting & Debug Rows"
Cohesion: 0.21
Nodes (4): DebugResult, DebugRow, RegexGroupRegion, Highlight

### Community 36 - "XML Node-Path Evaluation"
Cohesion: 0.24
Nodes (3): RootStep, XmlNodePathResult, Value

### Community 37 - "Regex Preset Store"
Cohesion: 0.24
Nodes (4): RegexPreset, RegexPresetStore, Library, Path

### Community 38 - "Help Dialog & Buttons"
Cohesion: 0.17
Nodes (3): HelpDialog, TopicItem, Icons

### Community 40 - "Regex Analysis & Token Generation"
Cohesion: 0.29
Nodes (3): EventAssignment, TokenDefinition, TokenGenerator

### Community 41 - "UI Screenshots: Workbench"
Cohesion: 0.15
Nodes (17): Coverage and Assumptions Pane, Generated Default Submessage with Ordered Alternative Patterns, Parser Suggestion Dialog (Ubuntu screenshot), Proposed .properties Pane, Sample Logs Input (2-200 lines), Test/Debug F5, Element stepping, Regex<->Configuration sync, Parser Studio Main Window (Cross-platform workbench), Partial Match Diagnostic (regex boundary) (+9 more)

### Community 42 - "XML Node-Path Steps"
Cohesion: 0.17
Nodes (8): XmlNodePath, AttributeStep, ChildStep, Filter, ParentStep, SelfStep, Step, Text

### Community 43 - "Event Field Catalog"
Cohesion: 0.28
Nodes (5): EventFieldCatalog, BuiltIn, Path, SavedCatalog, EventFieldDefinition

### Community 45 - "Architecture & Contributing Docs"
Cohesion: 0.18
Nodes (9): Contributing guide, No declared repository license, RegexGroupMap, Architecture, Highlighting and undo, MoveMessageCaret, Publishing on GitHub, Connector Parser Studio (+1 more)

### Community 48 - "Properties Includes"
Cohesion: 0.23
Nodes (5): Dark theme and compact density, Optional Java regex check, Release 2.8.5 (2026-12-09), PropertyBlock, PropertiesIncludes

### Community 49 - "Core Source Files"
Cohesion: 0.15
Nodes (7): ParseState, Error, MainMismatch, Matched, NoSubmessage, SubmessageMismatch, PatternAttempt

### Community 50 - "Java Regex Check"
Cohesion: 0.28
Nodes (3): JavaRegexCheck, JavaRegexCompat, Core module reference

### Community 52 - "UI Screenshots: Main Window"
Cohesion: 0.18
Nodes (13): Capture Navigation (Test/Debug F5, Stop, Previous capture, Next capture), Help Status Bar (hover for field descriptions, F1 explains active field), Icon Command Toolbar (Open, Save, Load message, Suggest parser, Tokens, Submessages, Event mapping, Severity/processors, Test log file, Event preview/tests, Help), Regex Debug Controls (Test/Debug F5, Regex presets, Group selection, Previous/Next element, Stop, Write/Load regex to configuration), Result Tabs (Configuration .properties, Regex elements, Regex captures, Diagnostics), Parser Studio Cross-Platform UI (compact width, icon buttons), WinForms Menu Bar (File, Parser, Testing, Save, Test logs), Parser Studio Windows (WinForms) UI - ArcSight Parser Designer C# (+5 more)

### Community 53 - "User Guides & Log Testing"
Cohesion: 0.17
Nodes (13): BatchForm.cs (virtual grid, RunAsync, SelectLogAsync), ArcSight FlexConnector Parser Designer C# guide (Czech), Log Workbench (WinForms, line-per-log testing), ParserDesigner.UiTests, 4,000-character String destination length limit, Date, time and RegexToken formats, Getting started: from log to event, Log file testing and debugging (+5 more)

### Community 54 - "Recent Files"
Cohesion: 0.32
Nodes (5): RecentFiles, SettingsPath, RecentKind, Message, Parser

### Community 55 - "Parser Formats Docs"
Cohesion: 0.17
Nodes (10): Database parsers (offline simulated rows), Delimited parsers, JSON parsers (trigger.node.location, token locations, NDJSON), JsonTokensDialog, NewParserDialog, Parser formats and extra processors, StructuredTokensDialog, X11PlatformOptions.OverlayPopups (+2 more)

### Community 57 - "Regex Debugger Core"
Cohesion: 0.22
Nodes (3): Submessage, SubPattern, RegexDebugger

### Community 58 - "Mapping & Category Commands"
Cohesion: 0.18
Nodes (4): AdvancedDialog, MappingDialog, MappingRow, TokenChoice

### Community 59 - "WinForms Theme & Module Reference"
Cohesion: 0.20
Nodes (7): Theme, Configuration dialogs (TokenDialog, TokenFormatDialog, SubmessageDialog, EventMappingDialog, AdvancedDialog, ParserSourceDialog), Desktop module reference (WinForms ParserDesigner), EditHistory / UndoTextBox / UndoRichTextBox (100-step undo), HelpTopics / HelpUi / HelpWindow offline help, MainForm partial class (Toolbar, Configuration, Analysis, Highlighting), TokenColors.cs deterministic palette

### Community 60 - "UI Screenshots: Submessages"
Cohesion: 0.20
Nodes (11): Definitions & Pattern Order Tree, Message ID Input Preview (LOGIN), Regex Element Stepper (Previous/Next element, Elements tab), Submessage Editor Dialog (compact, icon buttons), Fields / Types Tab (event.sourceUserName, event.deviceAction), Partial Match Diagnostic (SubmessageMismatch, regex boundary), Submessage Editor on Ubuntu showing PARTIAL match, Capturing Group to Token Mapping (+3 more)

### Community 61 - "Event Preview & Category Docs"
Cohesion: 0.18
Nodes (10): Category dictionary (categories.json), Category maps and editable vocabulary, Seven-column category CSV (getter + six setters), Extra processor vs native categorizer modes, Chained parser extra processors, Event preview and expected-event tests, Expected-event JSON tests (PASS/FAIL/INCOMPLETE), INCOMPLETE status (+2 more)

### Community 62 - "Changelog & Distribution"
Cohesion: 0.20
Nodes (10): Changelog, GitHub Actions CI workflow, Linux launcher connector-parser-studio.sh, Release 2.0.0 Avalonia edition, Release 2.8.1 multi-format parsers, Release 2.8.3 bundled fonts, Release 2.8.4 (2026-12-08), Release 2.8.6 Independent edition (+2 more)

### Community 63 - "Java Regex Report"
Cohesion: 0.22
Nodes (5): JavaRegexFinding, JavaRegexReport, HasDifferences, JavaRegexSample, Differs

### Community 64 - "Batch Highlighting"
Cohesion: 0.31
Nodes (3): ParserCapture, BatchHighlighting, CaptureItem

### Community 65 - "XML Node-Path Value Steps"
Cohesion: 0.20
Nodes (5): ValueKind, CData, Element, Text, ValueStep

### Community 67 - "UI Screenshots: Mapping & Categories"
Cohesion: 0.22
Nodes (10): Categorizer Deploy Path (user/agent/aup/acp/categorizer/current/), Category Dictionary, Category Fields (Object/Behavior/Technique/DeviceGroup/Significance/Outcome), Category Maps Editor Screenshot (Ubuntu), Native Categorizer (vendor/product CSV), Event Mapping Editor with Message Snippets Screenshot (Ubuntu), Manage Fields (event field catalog), Message Snippet Preview (+2 more)

### Community 68 - "Submessage Routing Docs"
Cohesion: 0.22
Nodes (8): Choose event field picker, MESSAGE ID INPUT and SUBMESSAGE INPUT previews, Search submessages, Submessage workbench, Submessages: multiple log variants, Regex-only classification via single default definition with ordered patterns, windows-netft-pattern-routing example parser and log, Windows NetFt: selecting submessage patterns

### Community 69 - "Release 2.8.8 Features"
Cohesion: 0.22
Nodes (9): Find and Replace in every editor, Message click selects token/capture row, Oversized String token flag (>4,000 chars), Remembered pane proportions, Recent… parsers and message files, Release 2.8.8 (2026-12-11), PaneLayout, SettingsPath (+1 more)

### Community 70 - "Cross-Platform Edition Docs"
Cohesion: 0.22
Nodes (8): WSL Windows display scale matching, Cross-platform code map, Cross-platform desktop edition 2.8.8, Log workbench stage colors (green/red/orange/blue), Cross-platform publishing, WslDisplayScale (AppliedDPI via reg.exe), Framework-dependent build (.NET 10 Windows Desktop Runtime), Original WinForms Windows application distribution

### Community 71 - "Token Formats & Dev Guide"
Cohesion: 0.22
Nodes (5): TokenFormats, Symbols, Types, Development and verification guide, Test ownership (CoreSuite, topic files)

### Community 72 - "WinForms Token Dialog"
Cohesion: 0.25
Nodes (7): TokenDialog, ResultSource, Apply writes regex, removes unused tokens, keeps mapping/submessage names, Format builder (templates and format symbols), Group-to-Token Table (Name, Type, Format, Message snippet), Token numbering follows .NET (Java/ArcSight named groups may differ), Tokens from Regex Dialog (Windows/WinForms screenshot)

### Community 73 - "Visual Design Docs"
Cohesion: 0.25
Nodes (8): Cross-platform workbench: editors, files and layout, Recent files list, Application mark / app-icon assets, Icons.cs action vector paths, Native UI regression suite (layout/icon coverage checks), Resizable, remembered panes (2.8.8), Theme and density (Appearance.cs, appearance.properties), Visual design

### Community 74 - "Event Field & Schema Docs"
Cohesion: 0.25
Nodes (8): Target-version schema profiles, additionaldata naming guidelines, Consumer-reserved fields, Connector Developer's Guide CE 24.3 pp.184-189, Event field catalog, Local field overrides (event-fields.json), Event format reference Version 27, Schema profiles

### Community 76 - "Regex Parser Suggester"
Cohesion: 0.39
Nodes (3): ParserSuggester, Part, Shape

### Community 80 - "Public Parser Review"
Cohesion: 0.29
Nodes (5): Key-value parsers, ParserInspection.SampleFamilyHint (JSON vs XML by sample), Public parser review and proposed next steps, S3COPS public Sysmon key-value parser, Public reference for submessage routing

### Community 83 - "XML Filter Kinds"
Cohesion: 0.33
Nodes (6): FilterKind, Equal, Exists, In, Matches, NotEqual

### Community 84 - "Extra Processors Docs"
Cohesion: 0.40
Nodes (6): Dependency root, Chaining formats with extra processors, MapFileProcessor.Inspect, Extra processors: downstream parsers, Map files (getters, setters, regex/range getters), ntsubparser (Windows event-source subparsers)

### Community 85 - "Third-Party & Reference Docs"
Cohesion: 0.33
Nodes (6): Public event format reference (CEF, Version 27), Public connector development guide (FlexConn DevGuide), Documentation and third-party notices, Public reference for event categorization, Additional data (additionaldata.*), Event mapping and operations

### Community 90 - "Regex Presets Docs"
Cohesion: 0.40
Nodes (5): Built-in presets (IPv4, IPv6, FQDN, MAC, Unsigned integer, UUID), Check and replace selection (noncapturing wrapper), regex-presets.json shared preset library, Regex presets, RFC 3986 section 3.2.2 address grammar

### Community 92 - "App Icon Assets"
Cohesion: 0.67
Nodes (4): App Icon (PNG), App Icon (SVG source), Bracketed Lines Icon Motif, Icon Palette (#17324d navy, #55d6be teal, #ffcf70 amber)

## Knowledge Gaps
- **204 isolated node(s):** `xunit.v3 (4.0.4)`, `Microsoft.NET.Sdk`, `Names`, `Cases`, `Microsoft.NET.Sdk` (+199 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 361 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **31 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `PropertiesDocument` connect `Properties Document & File I/O` to `Cross-Platform UI Checks`, `Core Test Suite Registration`, `Event Pipeline Session`, `Regex Element Debugger`, `Configuration Diagnostics`, `Structured Leaf Inspection`, `Dialog Construction`, `Parser Suggestion & Properties Edits`, `JSON Parser Evaluation`, `WinForms MainForm`, `Batch Log Processing`, `Structured Evaluation Results`, `MainWindow Token Highlighting`, `XML Parser Evaluator`, `Map File Processor`, `Regex Analysis & Token Generation`, `Architecture & Contributing Docs`, `Advanced Configuration`, `UI Test Program Driver`, `Properties Includes`, `Java Regex Check`, `Token Formats & Dev Guide`, `Event Mapping`, `Property Declarations`?**
  _High betweenness centrality (0.082) - this node is a cross-community bridge._
- **Are the 72 inferred relationships involving `PropertiesDocument` (e.g. with `AdvancedConfiguration.Apply()` and `CategoryMap.ApplyNative()`) actually correct?**
  _`PropertiesDocument` has 72 INFERRED edges - model-reasoned connections that need verification._
- **What connects `xunit.v3 (4.0.4)`, `Microsoft.NET.Sdk`, `Names` to the rest of the system?**
  _204 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Cross-Platform UI Checks` be split into smaller, more focused modules?**
  _Cohesion score 0.08144796380090498 - nodes in this community are weakly interconnected._
- **Why does `MainWindow` connect `MainWindow Status & Navigation` to `Cross-Platform UI Checks`, `Appearance & Density`, `Cross-Platform App Imports`, `Regex Element Debugger`, `Editor Widgets & Ui Helpers`, `Configuration Diagnostics`, `Structured Leaf Inspection`, `Parser Suggestion & Properties Edits`, `JSON Parser Evaluation`, `Syntax Colorizer`, `Properties Document & File I/O`, `Coverage & Token Length Limits`, `Submessages Dialog`, `Structured Evaluation Results`, `Async File Commands`, `Event Preview Dialog`, `MainWindow Token Highlighting`, `Capture Highlighting & Debug Rows`, `Help Dialog & Buttons`, `Regex Debugger Core`, `Mapping & Category Commands`, `Cross-Platform Edition Docs`, `Structured Capture Items`, `Capture Item (WinForms)`?**
  _High betweenness centrality (0.072) - this node is a cross-community bridge._
- **Should `Appearance & Density` be split into smaller, more focused modules?**
  _Cohesion score 0.0673758865248227 - nodes in this community are weakly interconnected._
- **Why does `CoreSuite` connect `Regression Test Harness` to `Core Test Suite Registration`, `Event Pipeline Session`, `Regex Preset Store`, `Regex Analysis & Token Generation`, `Structured Leaf Inspection`, `Parser Suggestion & Properties Edits`, `Advanced Configuration`, `Properties Includes`, `Properties Document & File I/O`, `Coverage & Token Length Limits`, `Java Regex Check`, `Schema Profiles`?**
  _High betweenness centrality (0.061) - this node is a cross-community bridge._