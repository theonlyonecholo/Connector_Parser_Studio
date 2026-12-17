# Graph Report - FlexConnector-Parser-Creator-and-Debugger-main  (2026-12-17)

## Corpus Check
- 197 files · ~191,109 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 53 file(s) not represented in the graph (top: .properties 18, .log 11, .ttf 7)

## Summary
- 2262 nodes · 7215 edges · 111 communities (85 shown, 26 thin omitted)
- Extraction: 84% EXTRACTED · 16% INFERRED · 0% AMBIGUOUS · INFERRED: 1159 edges (avg confidence: 0.85)
- Token cost: 676,863 input · 0 output

## Graph Freshness
- Built from commit: `9dd6db20`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- MainWindow
- Field Catalog & Regex Presets
- Appearance
- CoreSuite.RegisterPipeline
- WinForms MainForm
- Event Expressions & Operations
- Cross-Platform Imports
- CoreSuite.RegisterStructuredParsers
- Core Test Suite
- SyntaxColorizer
- DelimitedParserEvaluator
- Checks.Run
- WinForms Theme
- Dialog Builders (Ui)
- Editor Helpers
- SubmessageDialog
- CI Workflow
- Coverage & Token Limits
- MainWindow.SaveAsync
- UI Test Program
- Event Pipeline Session
- ParserDesigner
- JSON Parser Evaluator
- Theme Color Table
- XmlParserEvaluator
- XQuery Context
- User Guide Workbench
- Category Maps
- WinForms Batch Form
- Appearance Dialog
- Parser Formats Docs
- Edit History & Undo
- Projects & Solution
- Task
- WinForms Editor Tools
- MainWindow.MainWindow
- Map File Processor
- CoreSuite.RegisterSchemaProfiles
- XmlNodePath
- Submessages Dialog
- PropertiesDocument.Get
- FieldCatalogDialog
- Instrumenter
- SyntaxKind
- Program.BuildApp
- Java Regex Check
- Icons
- Submessages: multiple log variants
- CoreRegressionTests.Check
- Ubuntu Screenshots
- Architecture & README
- BatchWindow
- Appearance.SizingStyles
- Python Tooling Scripts
- PropertiesDocument
- RegexDebugger.Analyze
- Recent Files
- Properties Includes
- Architecture
- IReadOnlyList
- HeadingColorizer
- FontsDialog
- Main Window Screenshots
- LineNumberGutter
- Event field catalog
- Format builder (Java date/time and RegexToken formats)
- CEF Events
- Event mapping and operations
- TokenDialog
- ParserEvaluator.cs
- Form
- Submessage & Token Screenshots
- ParserInspection.Inspect
- Cross-platform desktop edition (CROSS_PLATFORM.md)
- Java Regex Reports
- Category & Mapping Screenshots
- Development and verification guide
- Parser Suggester
- Visual Design
- Event preview and expected-event tests
- PropertyDeclaration
- AI/LLM Integration Plan
- Release 2.8.8
- Extra processors: downstream parsers
- EditorSyntax
- WslDisplayScale
- CategoryMap
- HelpTopics
- Packaging Scripts
- Expected Event Cases
- Archive Tool
- Modeled pipeline stage order
- Graphify & Repo Hygiene
- Connector Parser Studio 2.8.8 distribution readme
- Regex Presets Docs
- Extra Processor Types Guide
- Category maps and editable vocabulary
- Batch run hints (unfilled tokens, additionaldata counts, over-limit tokens, event.name values)
- Model drafts, ParserCore checks
- App Icon
- ThemeChoice
- Cross-platform code map
- Linux Launcher
- Linux Verify Script
- Category CSV Release Note
- NDJSON Release Note
- Partial Regex Preview Note

## God Nodes (most connected - your core abstractions)
1. `PropertiesDocument` - 143 edges
2. `ParserCore` - 89 edges
3. `MainForm` - 89 edges
4. `EventPipelineSession` - 78 edges
5. `MainWindow` - 75 edges
6. `XmlParserEvaluator` - 70 edges
7. `User guide — Connector Parser Studio` - 64 edges
8. `CoreSuite` - 61 edges
9. `SubmessagesDialog` - 59 edges
10. `JsonParserEvaluator` - 57 edges

## Surprising Connections (you probably didn't know these)
- `JavaRegexCompat.RewritePossessiveQuantifiers` --semantically_similar_to--> `JavaRegexCheck`  [INFERRED] [semantically similar]
  docs/CORE_REFERENCE.md → csharp/ParserCore/JavaRegexCheck.cs
- `Message click selects token/capture row` --conceptually_related_to--> `MainWindow`  [INFERRED]
  CHANGELOG.md → csharp/ParserDesigner.CrossPlatform/MainWindow.cs
- `In-app AI features (draft parser, explain diagnostic, suggest mappings)` --references--> `EventFieldCatalog`  [INFERRED]
  docs/AI_LLM_integration.md → csharp/ParserCore/EventFieldCatalog.cs
- `SNMP trap parser family` --references--> `SnmpTrapParserEvaluator`  [INFERRED]
  CHANGELOG.md → csharp/ParserCore/SnmpTrapParser.cs
- `F1 contextual offline help` --references--> `HelpDialog`  [INFERRED]
  docs/USER_GUIDE.md → csharp/ParserDesigner.CrossPlatform/HelpDialog.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Supported connector parser families** — docs_parser_formats_json_parsers, docs_parser_formats_delimited_parsers, docs_parser_formats_key_value_parsers, docs_parser_formats_xml_parsers, docs_parser_formats_xquery_parsers, docs_parser_formats_database_parsers, docs_parser_formats_snmp_trap_parsers [EXTRACTED 1.00]
- **Event mapping editor features** — docs_assets_event_mapping_snippets_ubuntu_message_snippet_preview, docs_assets_event_mapping_snippets_ubuntu_manage_fields, docs_assets_event_mapping_snippets_ubuntu_required_field_warning, docs_assets_event_mapping_snippets_ubuntu_token_mapping_table [EXTRACTED 1.00]
- **EventPipelineSession processing stages** — csharp_parsercore_eventpipeline_parsercore_eventpipelinesession, docs_event_pipeline_modeled_stages, docs_event_pipeline_supported_expressions, docs_event_pipeline_map_files, docs_event_pipeline_chained_extra_processors, docs_event_pipeline_severity_normalization [EXTRACTED 1.00]
- **Linked parser file resolution** — docs_user_guide_ntsubparser, docs_user_guide_include_directive, docs_user_guide_dependency_root, docs_user_guide_map_files [EXTRACTED 1.00]
- **Parser processing pipeline stages** — docs_user_guide_tokens, docs_user_guide_submessages, docs_user_guide_event_mapping, docs_user_guide_severity_mapping, docs_user_guide_extra_processors [EXTRACTED 1.00]
- **ParserCore checks that verify AI-drafted parsers** — docs_ai_llm_integration_model_drafts_parsercore_checks, csharp_parsercore_parserinspection_parsercore_parserinspection, csharp_parsercore_eventpipeline_parsercore_eventpipelinesession, csharp_parsercore_javaregexcheck_parsercore_javaregexcheck, docs_core_reference_suggestfield [EXTRACTED 1.00]
- **4,000-character String token limit reporting flow** — changelog_string_token_4000_limit, csharp_parsercore_tokenlengthlimit_parsercore_tokenlengthlimit, csharp_parsercore_parsercoverage_parsercore_parsercoverage, csharp_parsercore_eventpipeline_parsercore_eventpipelinesession [EXTRACTED 1.00]
- **WinForms offline help system** — csharp_parserdesigner_helptopics_parserdesigner_helptopics, csharp_parserdesigner_helpui_parserdesigner_helpui, csharp_parserdesigner_helpwindow_parserdesigner_helpwindow, docs_ui_reference_help_topic_style [EXTRACTED 1.00]
- **WinForms parity modules added in 2.8.8** — changelog_winforms_parity, csharp_parserdesigner_theme_parserdesigner_theme, csharp_parserdesigner_editortools_parserdesigner_editortools, csharp_parserdesigner_linenumbergutter_parserdesigner_linenumbergutter, csharp_parserdesigner_panelayout_parserdesigner_panelayout, csharp_parserdesigner_listcopy_parserdesigner_listcopy, csharp_parsercore_recentfiles_parsercore_recentfiles [EXTRACTED 1.00]
- **Batch log-file test diagnostics** — docs_user_guide_test_results, docs_user_guide_batch_hints, docs_user_guide_result_colors, docs_user_guide_route_marks [INFERRED 0.85]
- **Cross-platform workbench Ubuntu UI surfaces** — docs_assets_partial_debug_ubuntu_parser_studio_main_window, docs_assets_parser_suggestion_ubuntu_parser_suggestion_dialog, docs_assets_submessage_workbench_ubuntu_submessage_workbench, docs_assets_submessage_workbench_compact_ubuntu_submessage_workbench_compact [INFERRED 0.85]
- **Parser Studio editions shown in documentation screenshots (Windows, Ubuntu, compact)** — docs_assets_parser_studio_screenshot, docs_assets_parser_studio_ubuntu_screenshot, docs_assets_parser_studio_icons_compact_screenshot [INFERRED 0.85]
- **Submessage editor screenshots (compact and partial-match states)** — docs_assets_submessages_compact_submessage_editor_dialog, docs_assets_submessages_partial_ubuntu_submessage_editor_partial_match, docs_assets_submessages_partial_ubuntu_partial_match_diagnostic [INFERRED 0.85]
- **Event field validation (catalog, mapping, schema profiles)** — csharp_parsercore_eventfieldcatalog_parsercore_eventfieldcatalog, csharp_parsercore_eventmapping_parsercore_eventmapping, docs_core_reference_schemaprofiles, docs_core_reference_suggestfield [INFERRED 0.85]
- **Event field validation and advisory checks** — docs_event_pipeline_schema_profiles, docs_event_field_catalog_consumer_reserved_fields, docs_event_field_catalog_legacy_field_name_suggestions, changelog_string_token_4000_limit, docs_event_field_catalog_documented_length [INFERRED 0.85]
- **Parser family evaluators run by EventPipelineSession** — csharp_parsercore_parserevaluator_parsercore_parserevaluator, csharp_parsercore_jsonparser_formats_parsercore_jsonparserevaluator, csharp_parsercore_delimitedparser_parsercore_delimitedparserevaluator, csharp_parsercore_keyvalueparser_parsercore_keyvalueparserevaluator, docs_core_reference_xmlparserevaluator, csharp_parsercore_databaseparser_parsercore_databaseparserevaluator, csharp_parsercore_snmptrapparser_parsercore_snmptrapparserevaluator, csharp_parsercore_eventpipeline_parsercore_eventpipelinesession [INFERRED 0.85]

## Communities (111 total, 26 thin omitted)

### Community 0 - "MainWindow"
Cohesion: 0.05
Nodes (13): MainWindow, CaptureItem, IsToken, CommandsOverflow, CurrentJsonEvent, CurrentStructuredEvent, IsDirty, IsJsonMode (+5 more)

### Community 1 - "Field Catalog & Regex Presets"
Cohesion: 0.06
Nodes (21): Event-consumer reserved fields warning, Unknown event field suggestions (legacy names, near misses), EventFieldCatalog, BuiltIn, Path, SavedCatalog, EventFieldDefinition, EventAssignment (+13 more)

### Community 2 - "Appearance"
Cohesion: 0.22
Nodes (4): Appearance, Current, SettingsPath, AppearanceSettings

### Community 3 - "CoreSuite.RegisterPipeline"
Cohesion: 0.09
Nodes (16): ParserEvaluator, Source, Submessage, SubPattern, TextSpan, ElementDebugResult, Summary, RegexElement (+8 more)

### Community 4 - "WinForms MainForm"
Cohesion: 0.08
Nodes (13): DebugResult, MainForm, WorkingFieldName, Family, IsRegex, MessageMatchesFile, MessageSourceName, LastEditor (+5 more)

### Community 5 - "Event Expressions & Operations"
Cohesion: 0.09
Nodes (7): Approximated operations with Diagnostics notes (__getDeviceDirection, __getNormalizedOS, __getTimeZone), CEF standard date formats (Appendix A), Connector operations (__ functions, 72 added in 2.8.8), EventExpressions, GuideOperationNames, NoteScope, JavaRegexCompat

### Community 8 - "Core Test Suite"
Cohesion: 0.08
Nodes (9): ParserCore.Tests, CoreSuite, Cases, CoreTestCase, CoreSuite, CoreSuite, SnmpDir, XQueryParser (+1 more)

### Community 9 - "SyntaxColorizer"
Cohesion: 0.21
Nodes (4): SyntaxColorizer, Enabled, CaptureHighlighter, Spans

### Community 10 - "DelimitedParserEvaluator"
Cohesion: 0.11
Nodes (8): DelimitedParserEvaluator, Delimiter, Source, Tokens, ParserProposal, StructuredEvaluationResult, StructuredLeaf, StructuredParserHelpers

### Community 11 - "Checks.Run"
Cohesion: 0.10
Nodes (10): JsonTokenDefinition, HelpDialog, TopicItem, JavaRegexDialog, ReportText, JsonTokensDialog, StructuredTokensDialog, SuggestParserDialog (+2 more)

### Community 12 - "WinForms Theme"
Cohesion: 0.06
Nodes (26): Theme, Background, Current, ErrorInk, GridHeaderFont, HeaderFont, HeaderTag, HelpBodyFont (+18 more)

### Community 13 - "Dialog Builders (Ui)"
Cohesion: 0.25
Nodes (4): TokenFormats, Symbols, Types, FormatDialog

### Community 15 - "SubmessageDialog"
Cohesion: 0.27
Nodes (3): UndoTextBox, SubmessageDialog, ResultSource

### Community 16 - "CI Workflow"
Cohesion: 0.06
Nodes (35): env, name, runs-on, steps, strategy, DOTNET_CLI_TELEMETRY_OPTOUT, DOTNET_NOLOGO, PARSER_SCREENSHOTS (+27 more)

### Community 17 - "Coverage & Token Limits"
Cohesion: 0.09
Nodes (15): 4,000-character String token limit (ArcSight ESM/Logger), EventNameCheck, ParserCoverage, AdditionalDataKeys, AverageAdditionalData, DeclaredTokens, NameRepeatEvents, NameRepeats (+7 more)

### Community 19 - "UI Test Program"
Cohesion: 0.14
Nodes (5): AdvancedDialog, ResultSource, TokenRow, TokenRow, Program

### Community 20 - "Event Pipeline Session"
Cohesion: 0.14
Nodes (17): EventPipelineSession, Family, HasExtraEvents, TokenNames, TokenTypes, EventWrite, MapDependency, SubmessageDefinition (+9 more)

### Community 22 - "JSON Parser Evaluator"
Cohesion: 0.14
Nodes (9): JsonParserEvaluator, DependencyRoot, ParserFolder, SubParseTokens, JsonLeaf, Source, Tokens, TriggerLocation (+1 more)

### Community 23 - "Theme Color Table"
Cohesion: 0.06
Nodes (30): ColorTable, ButtonPressedGradientBegin, ButtonPressedGradientEnd, ButtonPressedGradientMiddle, ButtonSelectedGradientBegin, ButtonSelectedGradientEnd, ButtonSelectedGradientMiddle, ButtonSelectedHighlight (+22 more)

### Community 24 - "XmlParserEvaluator"
Cohesion: 0.09
Nodes (12): Source, Tokens, TriggerLocation, UsesNodePaths, Warnings, XmlParserEvaluator, ExtraEvents, Hops (+4 more)

### Community 25 - "XQuery Context"
Cohesion: 0.11
Nodes (12): XQueryContext, Function, ArgTypes, Maxargs, Minargs, ReturnType, Variable, IsLocal (+4 more)

### Community 26 - "User Guide Workbench"
Cohesion: 0.17
Nodes (19): User guide — Connector Parser Studio, Capture highlighting (click group / click value), Cross-platform guide (CROSS_PLATFORM.md), Cross-platform workbench: editors, files and layout, Debug table (Match, Group, Capture, Success, Position, Length, Value), Diagnostics line navigation to configuration, F1 contextual offline help, Find/Replace and editor context menu (+11 more)

### Community 27 - "Category Maps"
Cohesion: 0.15
Nodes (9): CategoryCatalog, Defaults, CategoryValue, CategoryCatalogDialog, Item, CategoryMapDialog, CategoryValueItem, DraftDirty (+1 more)

### Community 28 - "WinForms Batch Form"
Cohesion: 0.18
Nodes (4): BatchForm, ConfigurationSource, NativePoint, TokenColors

### Community 29 - "Appearance Dialog"
Cohesion: 0.14
Nodes (10): Appearance, SettingsPath, AppearanceSettings, ThemeChoice, Dark, Light, System, AppearanceDialog (+2 more)

### Community 30 - "Parser Formats Docs"
Cohesion: 0.07
Nodes (29): Parser formats and extra processors (PARSER_FORMATS.md), Database parsers (offline sample rows, SELECT-list tokens, _DB_* values), Delimited parsers, Dependency root, Extra processors chaining (extraprocessor[n].*), Parser family detection (ParserInspection.Inspect), JSON parsers (trigger.node.location, token[n].location), JSON token formats (__uri, __collection, __subParse) (+21 more)

### Community 31 - "Edit History & Undo"
Cohesion: 0.14
Nodes (3): EditHistory, Change, UndoRichTextBox

### Community 33 - "Projects & Solution"
Cohesion: 0.13
Nodes (14): ConnectorParserStudio.Tests, Microsoft.NET.Sdk, Microsoft.NET.Sdk, Microsoft.NET.Sdk, Microsoft.NET.Sdk, Microsoft.NET.Sdk, net10.0-windows, Microsoft.NET.Sdk (+6 more)

### Community 34 - "Task"
Cohesion: 0.14
Nodes (3): AdvancedDialog, SchemaProfilesDialog, Selected

### Community 35 - "WinForms Editor Tools"
Cohesion: 0.15
Nodes (5): WinForms edition parity with cross-platform edition, StructuredDebug, EditorTools, FindReplaceForm, ListCopy

### Community 36 - "MainWindow.MainWindow"
Cohesion: 0.08
Nodes (6): Target-version schema profiles (CE 24.3 built in), EventPreviewDialog, HistoryText, SelectedProfile, VisibleRows, Node

### Community 37 - "Map File Processor"
Cohesion: 0.18
Nodes (9): MapFileProcessor, CompiledMap, Getter, GetterKind, Exact, Range, Regex, PropertiesIncludes (Expand, ResolveFromParserRoot) (+1 more)

### Community 38 - "CoreSuite.RegisterSchemaProfiles"
Cohesion: 0.13
Nodes (12): Event field before/after history, EventFieldRow, Changes, EventFieldTable, SchemaFieldRule, SchemaIssue, SchemaProfile, SchemaProfileStore (+4 more)

### Community 39 - "XmlNodePath"
Cohesion: 0.06
Nodes (25): XmlNodePath, AttributeStep, ChildStep, Filter, FilterKind, Equal, Exists, In (+17 more)

### Community 40 - "Submessages Dialog"
Cohesion: 0.18
Nodes (4): SubmessagesDialog, CaptureItem, OthersCollapsed, SidebarBadges

### Community 41 - "PropertiesDocument.Get"
Cohesion: 0.10
Nodes (18): ConfigurationDiagnostics, DatabaseParserEvaluator, ImplicitColumns, Query, Source, Tokens, KeyValueParserEvaluator, KeyDelimiter (+10 more)

### Community 42 - "FieldCatalogDialog"
Cohesion: 0.12
Nodes (7): EventFieldPicker, FieldCatalogDialog, MappingDialog, MappingRow, TokenChoice, NewParserDialog, ParserTemplate

### Community 43 - "Instrumenter"
Cohesion: 0.10
Nodes (11): PropertyLayout, Position, RegexElementDebugger, Instrumenter, Candidate, Candidates, SequenceResult, SubmessageDebugger (+3 more)

### Community 44 - "SyntaxKind"
Cohesion: 0.22
Nodes (8): SyntaxKind, CharacterClass, Comment, Escape, Group, Operator, Quantifier, SyntaxSpan

### Community 45 - "Program.BuildApp"
Cohesion: 0.21
Nodes (4): DesignerApp, Program, Program, TestApp

### Community 46 - "Java Regex Check"
Cohesion: 0.26
Nodes (3): Java regex check: Java-only syntax translation and octal/case differences, JavaRegexCheck, JavaRegexCompat.RewritePossessiveQuantifiers

### Community 48 - "Submessages: multiple log variants"
Cohesion: 0.29
Nodes (7): Message ID routing and default for unknown IDs, Submessage route marks (route / won / tried), Submessage pattern properties (regex, fields, types, formats, mappings, extramappings), Submessages: multiple log variants, Regex-only classification via single default definition with ordered patterns, windows-netft-pattern-routing example parser and log, Windows NetFt: selecting submessage patterns

### Community 49 - "CoreRegressionTests.Check"
Cohesion: 0.17
Nodes (4): CoreRegressionTests, Names, UiRegressionTests, ConnectorParserStudio.Tests

### Community 50 - "Ubuntu Screenshots"
Cohesion: 0.15
Nodes (17): Coverage and Assumptions Pane, Generated Default Submessage with Ordered Alternative Patterns, Parser Suggestion Dialog (Ubuntu screenshot), Proposed .properties Pane, Sample Logs Input (2-200 lines), Test/Debug F5, Element stepping, Regex<->Configuration sync, Parser Studio Main Window (Cross-platform workbench), Partial Match Diagnostic (regex boundary) (+9 more)

### Community 51 - "Architecture & README"
Cohesion: 0.22
Nodes (11): CHANGELOG, 2.0.0 native Avalonia desktop edition, 2.8.6 Independent edition (Connector Parser Studio name), AI evaluation set (invented samples + expected events), README: Connector Parser Studio, Build and run (dotnet restore/build/run), Bundled Selawik and Cascadia Mono fonts, Connector Parser Studio (+3 more)

### Community 52 - "BatchWindow"
Cohesion: 0.08
Nodes (12): JsonExtractedToken, ParserCapture, DebugRow, StructuredExtractedToken, BatchHighlighting, BatchWindow, CaptureItem, ConfigurationSource (+4 more)

### Community 54 - "Python Tooling Scripts"
Cohesion: 0.21
Nodes (3): main(), norm(), stem()

### Community 55 - "PropertiesDocument"
Cohesion: 0.11
Nodes (6): AdvancedConfiguration, PropertiesDocument, Entry, Source, Values, StructuredTokenDefinition

### Community 56 - "RegexDebugger.Analyze"
Cohesion: 0.17
Nodes (5): RegexDebugger, RegexGroupMap, RegexGroupRegion, MainForm session data flow diagram, WorkingSetting / StructuredDebug

### Community 57 - "Recent Files"
Cohesion: 0.18
Nodes (8): RecentFiles, SettingsPath, RecentKind, Message, Parser, UserData, PaneLayout, SettingsPath

### Community 58 - "Properties Includes"
Cohesion: 0.17
Nodes (6): Chained and conditional extra processors, Include-only subparsers family detection (NT event log), _include_ directive (= and space forms), Dependency resolution from connector parser root, PropertyBlock, PropertiesIncludes

### Community 59 - "Architecture"
Cohesion: 0.18
Nodes (8): Contributing guide, No declared repository license, Architecture, Asynchronous preview (debounce, revision, cancellation), Editing lifecycle (draft, ResultSource, explicit save), Highlighting and undo (EditHistory diffs), Two-way token navigation (MoveMessageCaret), Core module reference

### Community 60 - "IReadOnlyList"
Cohesion: 0.08
Nodes (15): EventCaseResult, EventExpectations, EventPreview, JsonEvaluationResult, JsonEventResult, EventJson, FormatWarnings, LogEntry (+7 more)

### Community 61 - "HeadingColorizer"
Cohesion: 0.27
Nodes (3): HeadingColorizer, HeadingLines, MessageMatchesFile

### Community 63 - "Main Window Screenshots"
Cohesion: 0.18
Nodes (13): Capture Navigation (Test/Debug F5, Stop, Previous capture, Next capture), Help Status Bar (hover for field descriptions, F1 explains active field), Icon Command Toolbar (Open, Save, Load message, Suggest parser, Tokens, Submessages, Event mapping, Severity/processors, Test log file, Event preview/tests, Help), Regex Debug Controls (Test/Debug F5, Regex presets, Group selection, Previous/Next element, Stop, Write/Load regex to configuration), Result Tabs (Configuration .properties, Regex elements, Regex captures, Diagnostics), Parser Studio Cross-Platform UI (compact width, icon buttons), WinForms Menu Bar (File, Parser, Testing, Save, Test logs), Parser Studio Windows (WinForms) UI - ArcSight Parser Designer C# (+5 more)

### Community 64 - "LineNumberGutter"
Cohesion: 0.18
Nodes (3): LineNumberGutter, FirstVisibleLine, NativePoint

### Community 66 - "Event field catalog"
Cohesion: 0.28
Nodes (9): Per-user settings folder (ConnectorParserStudio), additionaldata.* name guideline check, Consumer-reserved fields warning, Event field catalog, event-fields.json local definitions, Event format reference Version 27, Legacy field name and misspelling suggestions, Manage fields (local overrides/custom fields) (+1 more)

### Community 67 - "Format builder (Java date/time and RegexToken formats)"
Cohesion: 0.22
Nodes (10): .NET vs Java regex engine differences, Format builder (Java date/time and RegexToken formats), __ operations / expressions (Appendix A), Preview limits (250,000 chars, 16,000 regex chars, 1,000 matches, 5,000 captures), Preview scope and connector validation, RegexToken substitution (s/pattern/replacement/), __stringConstant operation, Token types (String, Integer, Long, Double, IPAddress, IPv6Address, MacAddress, Date, Time, TimeStamp, RegexToken) (+2 more)

### Community 68 - "CEF Events"
Cohesion: 0.22
Nodes (4): CEF events input preview (Testing -> CEF events), CefEvents, EventExpressions.CollectNotes, EventExpressions (allowlisted evaluator)

### Community 69 - "Event mapping and operations"
Cohesion: 0.32
Nodes (7): Event mapping and operations, Event field catalog, FlexConn_DevGuide.pdf (connector reference guide), Getting started: from log to event, Mapping checks and diagnostics warnings, requestUrl / URI component conflict, Severity mapping (severity.map.*)

### Community 70 - "TokenDialog"
Cohesion: 0.25
Nodes (7): TokenDialog, ResultSource, Apply writes regex, removes unused tokens, keeps mapping/submessage names, Format builder (templates and format symbols), Group-to-Token Table (Name, Type, Format, Message snippet), Token numbering follows .NET (Java/ArcSight named groups may differ), Tokens from Regex Dialog (Windows/WinForms screenshot)

### Community 71 - "ParserEvaluator.cs"
Cohesion: 0.14
Nodes (7): ParseState, Error, MainMismatch, Matched, NoSubmessage, SubmessageMismatch, PatternAttempt

### Community 72 - "Form"
Cohesion: 0.13
Nodes (9): HelpUi, State, HelpWindow, ParserSourceDialog, ResultSource, TokenFormatDialog, ResultFormat, Desktop module reference (UI_REFERENCE.md) (+1 more)

### Community 73 - "Submessage & Token Screenshots"
Cohesion: 0.20
Nodes (11): Definitions & Pattern Order Tree, Message ID Input Preview (LOGIN), Regex Element Stepper (Previous/Next element, Elements tab), Submessage Editor Dialog (compact, icon buttons), Fields / Types Tab (event.sourceUserName, event.deviceAction), Partial Match Diagnostic (SubmessageMismatch, regex boundary), Submessage Editor on Ubuntu showing PARTIAL match, Capturing Group to Token Mapping (+3 more)

### Community 75 - "Cross-platform desktop edition (CROSS_PLATFORM.md)"
Cohesion: 0.28
Nodes (8): Message click selects token/capture row, Cross-platform desktop edition (CROSS_PLATFORM.md), Build from source (.NET 10 SDK, ConnectorParserStudio.slnx), SHA256SUMS.txt distribution checksums, Publishing (package-cross-platform.ps1, make-archives.cs, SHA256SUMS), Window clamping to screen working area, scripts/package.ps1 (WinForms packaging), Publishing this project on GitHub

### Community 76 - "Java Regex Reports"
Cohesion: 0.22
Nodes (5): JavaRegexFinding, JavaRegexReport, HasDifferences, JavaRegexSample, Differs

### Community 77 - "Category & Mapping Screenshots"
Cohesion: 0.22
Nodes (10): Categorizer Deploy Path (user/agent/aup/acp/categorizer/current/), Category Dictionary, Category Fields (Object/Behavior/Technique/DeviceGroup/Significance/Outcome), Category Maps Editor Screenshot (Ubuntu), Native Categorizer (vendor/product CSV), Event Mapping Editor with Message Snippets Screenshot (Ubuntu), Manage Fields (event field catalog), Message Snippet Preview (+2 more)

### Community 78 - "Development and verification guide"
Cohesion: 0.28
Nodes (8): Cross-platform verification scripts and UI regression, Development and verification guide, csharp/Directory.Build.props shared settings, ParserCore.Tests package-free harness (CoreSuite Test/Check/Throws), Release preparation (WinForms), scripts/verify.ps1 single verification command, ParserDesigner.UiTests (STA WinForms UI tests), Original WinForms Windows application

### Community 79 - "Parser Suggester"
Cohesion: 0.26
Nodes (5): ParserSuggester, Part, Shape, TokenDefinition, TokenGenerator

### Community 80 - "Visual Design"
Cohesion: 0.12
Nodes (16): Category maps (event-class-ID CSV mappings), docs/CATEGORY_MAPS.md, Event mapping editor, Log file testing and debugging (Test log file), Result colors (green/red/orange), Test result categories (Match, Main regex mismatch, Missing submessage, Submessage mismatch, Error/timeout, Not tested), Visual design (VISUAL_DESIGN.md), Application mark (brackets + log lines app-icon) (+8 more)

### Community 81 - "Event preview and expected-event tests"
Cohesion: 0.25
Nodes (7): Compatibility inspection (parser family detection), Event preview and expected-event tests, Expected-event JSON test fixtures, Field before/after history (EventFieldRow.History), INCOMPLETE result status, Java regex check (java.util.regex vs .NET), Native categorizer preview (categorizer/ directory)

### Community 83 - "AI/LLM Integration Plan"
Cohesion: 0.38
Nodes (5): AI / LLM integration plan, cps command-line tool (inspect/preview/check/batch), In-app AI features (draft parser, explain diagnostic, suggest mappings), MCP server over ParserCore, Stable versioned JSON output

### Community 84 - "Release 2.8.8"
Cohesion: 0.29
Nodes (7): Font selection and editor zoom, Optional code knowledge graph for contributors (graphify-out), Release 2.8.8, SNMP trap parser family, Token-less database parsers (implicit SELECT columns), XML node paths and unique.element.path, XQuery parser preview (trigger.node.expression, hop.node, extraevent)

### Community 85 - "Extra processors: downstream parsers"
Cohesion: 0.40
Nodes (6): CEF events reader, event.name repeats variable value hint (CEF naming), Event preview / tests, Extra processor parameters (filename, field, flexagent, condition*, casesensitive...), Extra processors: downstream parsers, Schema profile checks

### Community 87 - "WslDisplayScale"
Cohesion: 0.47
Nodes (3): Bundled Selawik and Cascadia Mono fonts (SIL OFL 1.1), WslDisplayScale, Linux fonts via fontconfig and Windows fonts under WSL

### Community 89 - "HelpTopics"
Cohesion: 0.40
Nodes (3): HelpTopic, HelpTopics, Help topic style rules (headings, short paragraphs, lists)

### Community 93 - "Modeled pipeline stage order"
Cohesion: 0.33
Nodes (6): Connector Developer's Guide CE 24.3 (pp. 184-189), Approximated operations (__getDeviceDirection, __getNormalizedOS, __getTimeZone), Modeled pipeline stage order, severity.map.* normalization to agentSeverity, Supported connector expression operations, Token types and timestamp formats

### Community 94 - "Graphify & Repo Hygiene"
Cohesion: 0.40
Nodes (4): Optional graphify code knowledge graph, .graphifyignore exclusions, tools/graphify/remap_semantic_ids.py, scripts/packaged-examples.txt

### Community 95 - "Connector Parser Studio 2.8.8 distribution readme"
Cohesion: 0.50
Nodes (4): Linux launcher connector-parser-studio.sh, WSL display scale matching, Connector Parser Studio 2.8.8 distribution readme, Ready-to-run packages (linux-x64, win-x64)

### Community 96 - "Regex Presets Docs"
Cohesion: 0.40
Nodes (5): Built-in presets (IPv4, IPv6, FQDN, MAC, Unsigned integer, UUID), Check and replace selection (noncapturing wrapper), regex-presets.json shared preset library, Regex presets, RFC 3986 section 3.2.2 address grammar

### Community 97 - "Extra Processor Types Guide"
Cohesion: 0.50
Nodes (5): Dependency root and parent-folder lookup, Extra processor types (regex, delimited, json, xml, keyvalue, standardkeyvalue, map, ntsubparser), _include_ directive expansion, Map files (getters, setters, duplicate rows), ntsubparser (Windows event-source subparsers)

### Community 98 - "Category maps and editable vocabulary"
Cohesion: 0.40
Nodes (4): Category dictionary (categories.json), Category maps and editable vocabulary, Seven-column category CSV (getter + six setters), Extra processor vs native categorizer modes

### Community 99 - "Batch run hints (unfilled tokens, additionaldata counts, over-limit tokens, event.name values)"
Cohesion: 0.40
Nodes (5): Additional data (additionaldata.name), Batch run hints (unfilled tokens, additionaldata counts, over-limit tokens, event.name values), 4,000-character String limit for ArcSight ESM/Logger, Tokens and data types, Tokens from regex generator

### Community 101 - "App Icon"
Cohesion: 0.67
Nodes (4): App Icon (PNG), App Icon (SVG source), Bracketed Lines Icon Motif, Icon Palette (#17324d navy, #55d6be teal, #ffcf70 amber)

### Community 102 - "ThemeChoice"
Cohesion: 0.50
Nodes (4): ThemeChoice, Dark, Light, System

## Knowledge Gaps
- **320 isolated node(s):** `IsDirty`, `IsJsonMode`, `CommandsOverflow`, `MessageSourceName`, `Options` (+315 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 509 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **26 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainForm` connect `WinForms MainForm` to `Field Catalog & Regex Presets`, `Checks.Run`, `WinForms Theme`, `SubmessageDialog`, `MainWindow.SaveAsync`, `UI Test Program`, `Event Pipeline Session`, `ParserDesigner`, `WinForms Batch Form`, `Appearance Dialog`, `Edit History & Undo`, `WinForms Editor Tools`, `PropertiesDocument`, `RegexDebugger.Analyze`, `Recent Files`, `IReadOnlyList`, `FontsDialog`, `LineNumberGutter`, `Form`, `Archive Tool`?**
  _High betweenness centrality (0.072) - this node is a cross-community bridge._
- **Are the 80 inferred relationships involving `PropertiesDocument` (e.g. with `AdvancedConfiguration.Apply()` and `CategoryMap.ApplyNative()`) actually correct?**
  _`PropertiesDocument` has 80 INFERRED edges - model-reasoned connections that need verification._
- **What connects `IsDirty`, `IsJsonMode`, `CommandsOverflow` to the rest of the system?**
  _320 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `MainWindow` be split into smaller, more focused modules?**
  _Cohesion score 0.04927536231884058 - nodes in this community are weakly interconnected._
- **Why does `PropertiesDocument` connect `PropertiesDocument` to `Field Catalog & Regex Presets`, `CoreSuite.RegisterPipeline`, `WinForms MainForm`, `CoreSuite.RegisterStructuredParsers`, `DelimitedParserEvaluator`, `Checks.Run`, `Dialog Builders (Ui)`, `MainWindow.SaveAsync`, `UI Test Program`, `Event Pipeline Session`, `JSON Parser Evaluator`, `XmlParserEvaluator`, `Map File Processor`, `PropertiesDocument.Get`, `Instrumenter`, `BatchWindow`, `RegexDebugger.Analyze`, `Architecture`, `IReadOnlyList`, `ParserInspection.Inspect`, `Parser Suggester`, `PropertyDeclaration`?**
  _High betweenness centrality (0.070) - this node is a cross-community bridge._
- **Are the 3 inferred relationships involving `MainForm` (e.g. with `Program.Main()` and `Program.CheckAppearanceAndEditorTools()`) actually correct?**
  _`MainForm` has 3 INFERRED edges - model-reasoned connections that need verification._
- **Should `Field Catalog & Regex Presets` be split into smaller, more focused modules?**
  _Cohesion score 0.05775638652350981 - nodes in this community are weakly interconnected._