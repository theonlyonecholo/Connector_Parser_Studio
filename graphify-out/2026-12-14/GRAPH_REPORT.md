# Graph Report - FlexConnector-Parser-Creator-and-Debugger-main  (2026-12-14)

## Corpus Check
- 198 files · ~190,191 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 53 file(s) not represented in the graph (top: .properties 18, .log 11, .ttf 7)

## Summary
- 2229 nodes · 7052 edges · 109 communities (85 shown, 24 thin omitted)
- Extraction: 84% EXTRACTED · 16% INFERRED · 0% AMBIGUOUS · INFERRED: 1137 edges (avg confidence: 0.85)
- Token cost: 520,979 input · 0 output

## Graph Freshness
- Built from commit: `0582f014`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- Appearance
- WinForms MainForm Analysis
- Event Field Table & Schema Profiles
- CoreSuite.RegisterPipeline
- Event Expression Operations
- Core Regression Tests
- WinForms Theme & List Copy
- Avalonia Dependencies
- Cross-Platform UI Helpers
- PropertiesDocument.Get
- CoreSuite.RegisterCoverage
- JSON Parser Evaluator
- SyntaxColorizer
- PropertiesDocument
- PropertiesDocument
- Event Pipeline Stages & CEF
- GitHub Actions CI
- WinForms UI Test Program
- MainWindow
- MainWindow
- Help Dialog & UI Tests
- Coverage, Name Checks & Limits
- XQuery Engine
- WinForms Color Table
- CategoryCatalog
- SubmessagesDialog
- Edit History (Undo)
- Instrumenter
- ParserCore
- Event Pipeline Session
- MainWindow.MainWindow
- Appearance Settings
- CoreSuite.RegisterCatalogs
- WinForms Batch Testing
- XmlParserEvaluator
- Regex Editor Actions
- Task
- Solutions & Project Files
- CategoryMapDialog
- CoreSuite.RegisterStructuredParsers
- BatchWindow
- DelimitedParserEvaluator
- Expected-Event Tests
- PropertiesIncludes
- Changelog: Recent Features
- XmlNodePath
- Architecture
- XElement
- CefEvents
- Parser Suggestion Screenshots
- Java Regex Check
- CSV Map File Processor
- Graphify Remap Tool
- Editor Tools (Zoom)
- Recent Files
- JsonEventResult
- Form
- BatchWindow.DetailAsync
- Chained parser extra processors
- Event Field Validation Docs
- SubmessageDialog
- Main Window Screenshots
- Category Map Docs
- Cross-Platform Distribution Docs
- ParserDesigner.CrossPlatform.Tests/Program.cs
- Appearance.SizingStyles
- EventMapping
- Parse States
- FontsDialog
- Submessage Editor Screenshots
- UI Module Reference
- Visual Design & Appearance Docs
- Java Regex Findings
- Category Maps Screenshots
- JSON Formats & Extra Processors Docs
- User Guide & Preview Scope
- Public References
- Submessage Workbench Docs
- Changelog & README Features
- AI / LLM Integration Plan
- SyntaxKind
- Cross-Platform Settings Docs
- Parser Formats Docs
- RegexDebugger
- HashSet
- Parser Suggester
- Contributing & Conventions
- EditorSyntax
- Family Detection & Public Review
- Model drafts, ParserCore checks
- SnmpTrap
- Expected-Event Results
- TokenFormats
- Linux Package Docs
- Packaging Scripts
- FilterKind
- PropertiesDocument.cs
- Graphify Tooling Docs
- Regex Presets Docs
- App Icon
- Item
- HelpTopic
- Linux Launcher Script
- Linux Verify Script

## God Nodes (most connected - your core abstractions)
1. `PropertiesDocument` - 143 edges
2. `ParserCore` - 87 edges
3. `MainForm` - 85 edges
4. `EventPipelineSession` - 78 edges
5. `MainWindow` - 73 edges
6. `XmlParserEvaluator` - 70 edges
7. `CoreSuite` - 67 edges
8. `SubmessagesDialog` - 58 edges
9. `JsonParserEvaluator` - 56 edges
10. `Theme` - 48 edges

## Surprising Connections (you probably didn't know these)
- `JavaRegexCompat.RewritePossessiveQuantifiers` --semantically_similar_to--> `JavaRegexCheck`  [INFERRED] [semantically similar]
  docs/CORE_REFERENCE.md → csharp/ParserCore/JavaRegexCheck.cs
- `Category dictionary (categories.json)` --references--> `CategoryCatalog`  [INFERRED]
  docs/CATEGORY_MAPS.md → csharp/ParserCore/CategoryMap.cs
- `Event format reference Version 27 alignment` --references--> `EventFieldCatalog`  [INFERRED]
  CHANGELOG.md → csharp/ParserCore/EventFieldCatalog.cs
- `In-app AI features (draft parser, explain diagnostic, suggest mappings)` --references--> `EventFieldCatalog`  [INFERRED]
  docs/AI_LLM_integration.md → csharp/ParserCore/EventFieldCatalog.cs
- `Seven-column category CSV (getter + six setters)` --references--> `CategoryMap`  [INFERRED]
  docs/CATEGORY_MAPS.md → csharp/ParserCore/CategoryMap.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Cross-platform verify, package and archive release flow** — docs_cross_platform_verify_cross_platform_script, docs_cross_platform_package_cross_platform_script, docs_cross_platform_make_archives_tool, docs_cross_platform_distribution_sha256sums [EXTRACTED 1.00]
- **Supported connector parser families** — docs_parser_formats_json_parsers, docs_parser_formats_delimited_parsers, docs_parser_formats_key_value_parsers, docs_parser_formats_xml_parsers, docs_parser_formats_xquery_parsers, docs_parser_formats_database_parsers, docs_parser_formats_snmp_trap_parsers [EXTRACTED 1.00]
- **Shared presentation modules styling every form** — csharp_parserdesigner_theme_parserdesigner_theme, docs_ui_reference_appearance_settings, docs_ui_reference_editortools, docs_ui_reference_help_system, docs_ui_reference_tokencolors [EXTRACTED 1.00]
- **Log-to-event configuration pipeline (regex, tokens, submessages, mappings, severity, extra processors)** — docs_user_guide_regex_debugger, docs_user_guide_tokens_and_types, docs_user_guide_submessages, docs_user_guide_event_mapping, docs_user_guide_severity_mapping, docs_user_guide_extra_processors [EXTRACTED 1.00]
- **Event mapping editor features** — docs_assets_event_mapping_snippets_ubuntu_message_snippet_preview, docs_assets_event_mapping_snippets_ubuntu_manage_fields, docs_assets_event_mapping_snippets_ubuntu_required_field_warning, docs_assets_event_mapping_snippets_ubuntu_token_mapping_table [EXTRACTED 1.00]
- **EventPipelineSession processing stages** — csharp_parsercore_eventpipeline_parsercore_eventpipelinesession, docs_event_pipeline_modeled_stages, docs_event_pipeline_supported_expressions, docs_event_pipeline_map_files, docs_event_pipeline_chained_extra_processors, docs_event_pipeline_severity_normalization [EXTRACTED 1.00]
- **ParserCore checks that verify AI-drafted parsers** — docs_ai_llm_integration_model_drafts_parsercore_checks, csharp_parsercore_parserinspection_parsercore_parserinspection, csharp_parsercore_eventpipeline_parsercore_eventpipelinesession, csharp_parsercore_javaregexcheck_parsercore_javaregexcheck, docs_core_reference_suggestfield [EXTRACTED 1.00]
- **Cross-platform workbench Ubuntu UI surfaces** — docs_assets_partial_debug_ubuntu_parser_studio_main_window, docs_assets_parser_suggestion_ubuntu_parser_suggestion_dialog, docs_assets_submessage_workbench_ubuntu_submessage_workbench, docs_assets_submessage_workbench_compact_ubuntu_submessage_workbench_compact [INFERRED 0.85]
- **Parser Studio editions shown in documentation screenshots (Windows, Ubuntu, compact)** — docs_assets_parser_studio_screenshot, docs_assets_parser_studio_ubuntu_screenshot, docs_assets_parser_studio_icons_compact_screenshot [INFERRED 0.85]
- **Submessage editor screenshots (compact and partial-match states)** — docs_assets_submessages_compact_submessage_editor_dialog, docs_assets_submessages_partial_ubuntu_submessage_editor_partial_match, docs_assets_submessages_partial_ubuntu_partial_match_diagnostic [INFERRED 0.85]
- **Event field validation (catalog, mapping, schema profiles)** — csharp_parsercore_eventfieldcatalog_parsercore_eventfieldcatalog, csharp_parsercore_eventmapping_parsercore_eventmapping, docs_core_reference_schemaprofiles, docs_core_reference_suggestfield, changelog_event_format_reference_v27 [INFERRED 0.85]
- **Event field validation and advisory checks** — docs_event_pipeline_schema_profiles, docs_event_field_catalog_consumer_reserved_fields, docs_event_field_catalog_legacy_field_name_suggestions, docs_cross_platform_string_token_4000_limit, docs_event_field_catalog_documented_length [INFERRED 0.85]
- **Parser family evaluators run by EventPipelineSession** — csharp_parsercore_parserevaluator_parsercore_parserevaluator, docs_core_reference_jsonparserevaluator, csharp_parsercore_delimitedparser_parsercore_delimitedparserevaluator, csharp_parsercore_keyvalueparser_parsercore_keyvalueparserevaluator, docs_core_reference_xmlparserevaluator, csharp_parsercore_databaseparser_parsercore_databaseparserevaluator, csharp_parsercore_snmptrapparser_parsercore_snmptrapparserevaluator, csharp_parsercore_eventpipeline_parsercore_eventpipelinesession [INFERRED 0.85]

## Communities (109 total, 24 thin omitted)

### Community 0 - "Appearance"
Cohesion: 0.20
Nodes (8): Appearance, Current, SettingsPath, AppearanceSettings, ThemeChoice, Dark, Light, System

### Community 1 - "WinForms MainForm Analysis"
Cohesion: 0.07
Nodes (15): Multi-window save safety (FileFingerprint SHA-256), FileFingerprint, DebugResult, MainForm, WorkingFieldName, Family, IsRegex, MessageMatchesFile (+7 more)

### Community 2 - "Event Field Table & Schema Profiles"
Cohesion: 0.15
Nodes (10): SchemaFieldRule, SchemaIssue, SchemaProfile, SchemaProfileStore, Documented, Path, SavedProfiles, SchemaValidator (+2 more)

### Community 3 - "CoreSuite.RegisterPipeline"
Cohesion: 0.09
Nodes (16): ParserEvaluator, Source, TextSpan, ElementDebugResult, Summary, RegexElement, SubmessageConfiguration, BodyToken (+8 more)

### Community 4 - "Event Expression Operations"
Cohesion: 0.09
Nodes (4): EventExpressions, GuideOperationNames, NoteScope, JavaRegexCompat

### Community 5 - "Core Regression Tests"
Cohesion: 0.06
Nodes (11): CoreRegressionTests, Names, UiRegressionTests, ConnectorParserStudio.Tests, ParserCore.Tests, CoreSuite, Cases, CoreTestCase (+3 more)

### Community 7 - "WinForms Theme & List Copy"
Cohesion: 0.05
Nodes (28): ListCopy, Theme, Background, Current, ErrorInk, GridHeaderFont, HeaderFont, HeaderTag (+20 more)

### Community 10 - "PropertiesDocument.Get"
Cohesion: 0.09
Nodes (21): ConfigurationDiagnostics, DatabaseParserEvaluator, ImplicitColumns, Query, Source, Tokens, KeyValueParserEvaluator, KeyDelimiter (+13 more)

### Community 12 - "JSON Parser Evaluator"
Cohesion: 0.14
Nodes (9): JsonParserEvaluator, DependencyRoot, ParserFolder, SubParseTokens, JsonLeaf, Source, Tokens, TriggerLocation (+1 more)

### Community 13 - "SyntaxColorizer"
Cohesion: 0.21
Nodes (4): SyntaxColorizer, Enabled, CaptureHighlighter, Spans

### Community 14 - "PropertiesDocument"
Cohesion: 0.14
Nodes (3): AdvancedConfiguration, TokenDefinition, TokenGenerator

### Community 15 - "PropertiesDocument"
Cohesion: 0.11
Nodes (9): JsonTokenGenerator, ParserProposal, PropertiesDocument, Entry, Source, Values, StructuredParserHelpers, StructuredTokenDefinition (+1 more)

### Community 17 - "GitHub Actions CI"
Cohesion: 0.06
Nodes (35): env, name, runs-on, steps, strategy, DOTNET_CLI_TELEMETRY_OPTOUT, DOTNET_NOLOGO, PARSER_SCREENSHOTS (+27 more)

### Community 18 - "WinForms UI Test Program"
Cohesion: 0.11
Nodes (8): AdvancedDialog, ResultSource, TokenRow, TokenRow, TokenRow, EventMappingDialog, ResultSource, Program

### Community 19 - "MainWindow"
Cohesion: 0.04
Nodes (14): MainWindow, CaptureItem, IsToken, CommandsOverflow, CurrentJsonEvent, CurrentStructuredEvent, IsDirty, IsJsonMode (+6 more)

### Community 20 - "MainWindow"
Cohesion: 0.19
Nodes (3): StructuredExtractedToken, MainWindow, PropertiesType

### Community 21 - "Help Dialog & UI Tests"
Cohesion: 0.08
Nodes (12): AdvancedDialog, FieldCatalogDialog, HelpDialog, TopicItem, JavaRegexDialog, ReportText, MappingDialog, MappingRow (+4 more)

### Community 22 - "Coverage, Name Checks & Limits"
Cohesion: 0.11
Nodes (13): ParserCoverage, AdditionalDataKeys, AverageAdditionalData, DeclaredTokens, NameRepeatEvents, NameRepeats, OversizedEvents, OversizedTokens (+5 more)

### Community 23 - "XQuery Engine"
Cohesion: 0.10
Nodes (12): XQueryContext, Function, ArgTypes, Maxargs, Minargs, ReturnType, Variable, IsLocal (+4 more)

### Community 24 - "WinForms Color Table"
Cohesion: 0.06
Nodes (30): ColorTable, ButtonPressedGradientBegin, ButtonPressedGradientEnd, ButtonPressedGradientMiddle, ButtonSelectedGradientBegin, ButtonSelectedGradientEnd, ButtonSelectedGradientMiddle, ButtonSelectedHighlight (+22 more)

### Community 25 - "CategoryCatalog"
Cohesion: 0.31
Nodes (4): CategoryCatalog, Defaults, CategoryValue, CategoryValueItem

### Community 26 - "SubmessagesDialog"
Cohesion: 0.12
Nodes (6): PatternAttempt, SubmessagesDialog, CaptureItem, Node, OthersCollapsed, SidebarBadges

### Community 27 - "Edit History (Undo)"
Cohesion: 0.14
Nodes (3): EditHistory, Change, UndoRichTextBox

### Community 28 - "Instrumenter"
Cohesion: 0.09
Nodes (14): PropertyLayout, Position, RegexElementDebugger, Instrumenter, Candidate, Candidates, SequenceResult, SubmessageDebugger (+6 more)

### Community 30 - "Event Pipeline Session"
Cohesion: 0.21
Nodes (9): EventPipelineSession, Family, HasExtraEvents, TokenNames, TokenTypes, EventPreview, ParserResult, Success (+1 more)

### Community 31 - "MainWindow.MainWindow"
Cohesion: 0.12
Nodes (3): Icons, PaneLayout, SettingsPath

### Community 32 - "Appearance Settings"
Cohesion: 0.16
Nodes (9): Appearance, SettingsPath, AppearanceSettings, ThemeChoice, Dark, Light, System, AppearanceDialog (+1 more)

### Community 33 - "CoreSuite.RegisterCatalogs"
Cohesion: 0.10
Nodes (12): EventFieldCatalog, BuiltIn, Path, SavedCatalog, EventFieldDefinition, RegexPreset, RegexPresetEditing, RegexPresetStore (+4 more)

### Community 34 - "WinForms Batch Testing"
Cohesion: 0.13
Nodes (4): BatchForm, ConfigurationSource, NativePoint, TokenColors

### Community 35 - "XmlParserEvaluator"
Cohesion: 0.13
Nodes (9): Source, Tokens, TriggerLocation, UsesNodePaths, Warnings, XmlParserEvaluator, ExtraEvents, Hops (+1 more)

### Community 38 - "Solutions & Project Files"
Cohesion: 0.13
Nodes (14): ConnectorParserStudio.Tests, Microsoft.NET.Sdk, Microsoft.NET.Sdk, Microsoft.NET.Sdk, Microsoft.NET.Sdk, Microsoft.NET.Sdk, net10.0-windows, Microsoft.NET.Sdk (+6 more)

### Community 39 - "CategoryMapDialog"
Cohesion: 0.23
Nodes (5): CategoryMap, Rows, CategoryMapDialog, DraftDirty, RowItem

### Community 40 - "CoreSuite.RegisterStructuredParsers"
Cohesion: 0.15
Nodes (3): EventCaseResult, ParserInspection, InspectionName

### Community 41 - "BatchWindow"
Cohesion: 0.15
Nodes (5): JsonTokenDefinition, BatchWindow, ConfigurationSource, LogRow, JsonTokensDialog

### Community 42 - "DelimitedParserEvaluator"
Cohesion: 0.15
Nodes (6): DelimitedParserEvaluator, Delimiter, Source, Tokens, StructuredLeaf, StructuredTokensDialog

### Community 43 - "Expected-Event Tests"
Cohesion: 0.16
Nodes (7): EventFieldRow, Changes, EventFieldTable, EventPreviewDialog, HistoryText, SelectedProfile, VisibleRows

### Community 45 - "Changelog: Recent Features"
Cohesion: 0.14
Nodes (16): Approximated operations (__getDeviceDirection, __getNormalizedOS, __getTimeZone), CEF standard date formats (Appendix A), EventNameCheck hint (event.name repeating other fields), Fonts dialog and editor zoom, Optional graphify code knowledge graph for contributors, 72 connector operations from developer guide operation table, Java regex check: POSIX classes, octal escapes, intersections, PaneLayout (panes stay on screen) (+8 more)

### Community 46 - "XmlNodePath"
Cohesion: 0.12
Nodes (15): XmlNodePath, AttributeStep, ChildStep, Filter, ParentStep, Reader, End, SelfStep (+7 more)

### Community 47 - "Architecture"
Cohesion: 0.17
Nodes (12): Release archives and SHA256SUMS (make-archives.cs), Architecture, Asynchronous preview (debounce, revision, cancellation), Editing lifecycle (draft, ResultSource, explicit save), Two-way token navigation (MoveMessageCaret), Core module reference, README: Connector Parser Studio, Build and run (dotnet restore/build/run) (+4 more)

### Community 48 - "XElement"
Cohesion: 0.16
Nodes (3): RootStep, XmlNodePathResult, Value

### Community 49 - "CefEvents"
Cohesion: 0.17
Nodes (4): CEF events input preview, CefEvents, EventNameCheck, StructuredEventResult

### Community 50 - "Parser Suggestion Screenshots"
Cohesion: 0.15
Nodes (17): Coverage and Assumptions Pane, Generated Default Submessage with Ordered Alternative Patterns, Parser Suggestion Dialog (Ubuntu screenshot), Proposed .properties Pane, Sample Logs Input (2-200 lines), Test/Debug F5, Element stepping, Regex<->Configuration sync, Parser Studio Main Window (Cross-platform workbench), Partial Match Diagnostic (regex boundary) (+9 more)

### Community 52 - "CSV Map File Processor"
Cohesion: 0.10
Nodes (14): _include_=path include syntax, ntsubparser processor, Recent files (shared by both editions), MapFileProcessor, CompiledMap, Getter, GetterKind, Exact (+6 more)

### Community 53 - "Graphify Remap Tool"
Cohesion: 0.21
Nodes (3): main(), norm(), stem()

### Community 54 - "Editor Tools (Zoom)"
Cohesion: 0.12
Nodes (4): EditorTools, FindReplaceForm, LineNumberGutter, FirstVisibleLine

### Community 55 - "Recent Files"
Cohesion: 0.25
Nodes (6): RecentFiles, SettingsPath, RecentKind, Message, Parser, UserData

### Community 56 - "JsonEventResult"
Cohesion: 0.25
Nodes (5): JsonEvaluationResult, JsonEventResult, EventJson, FormatWarnings, JsonExtractedToken

### Community 57 - "Form"
Cohesion: 0.10
Nodes (14): HelpUi, State, HelpWindow, ParserSourceDialog, ResultSource, TokenDialog, ResultSource, TokenFormatDialog (+6 more)

### Community 58 - "BatchWindow.DetailAsync"
Cohesion: 0.15
Nodes (6): ParserCapture, DebugRow, RegexGroupRegion, BatchHighlighting, CaptureItem, Highlight

### Community 59 - "Chained parser extra processors"
Cohesion: 0.40
Nodes (5): Chained parser extra processors, _include_ resolution from parser root, JSON __subParse(mapFile) sub-parser, Map file extra processors (CSV getters/setters), ntsubparser Windows event-source parser selection

### Community 60 - "Event Field Validation Docs"
Cohesion: 0.18
Nodes (13): 4,000-character String token limit (ESM/Logger), additionaldata.* name guideline check, Consumer-reserved fields warning, Connector Developer's Guide CE 24.3 (pp. 184-189), Event field catalog, Event format reference Version 27, Legacy field name and misspelling suggestions, Approximated operations (__getDeviceDirection, __getNormalizedOS, __getTimeZone) (+5 more)

### Community 61 - "SubmessageDialog"
Cohesion: 0.24
Nodes (3): UndoTextBox, SubmessageDialog, ResultSource

### Community 62 - "Main Window Screenshots"
Cohesion: 0.18
Nodes (13): Capture Navigation (Test/Debug F5, Stop, Previous capture, Next capture), Help Status Bar (hover for field descriptions, F1 explains active field), Icon Command Toolbar (Open, Save, Load message, Suggest parser, Tokens, Submessages, Event mapping, Severity/processors, Test log file, Event preview/tests, Help), Regex Debug Controls (Test/Debug F5, Regex presets, Group selection, Previous/Next element, Stop, Write/Load regex to configuration), Result Tabs (Configuration .properties, Regex elements, Regex captures, Diagnostics), Parser Studio Cross-Platform UI (compact width, icon buttons), WinForms Menu Bar (File, Parser, Testing, Save, Test logs), Parser Studio Windows (WinForms) UI - ArcSight Parser Designer C# (+5 more)

### Community 63 - "Category Map Docs"
Cohesion: 0.17
Nodes (11): Category dictionary (categories.json), Category maps and editable vocabulary, Seven-column category CSV (getter + six setters), Extra processor vs native categorizer modes, Compatibility inspection (parser family detection), Event preview and expected-event tests, Expected-event JSON test fixtures, Field before/after history (EventFieldRow.History) (+3 more)

### Community 64 - "Cross-Platform Distribution Docs"
Cohesion: 0.15
Nodes (18): Bundled fonts Selawik + Cascadia Mono (SIL OFL 1.1), CI workflow (.github/workflows/ci.yml), ConnectorParserStudio.Tests (dotnet test), Cross-platform desktop edition (Avalonia), SHA256SUMS.txt distribution checksums, Log workbench result coloring (green/red/orange/blue), make-archives.cs (zip/tar.gz + SHA256SUMS), No project license selected (+10 more)

### Community 65 - "ParserDesigner.CrossPlatform.Tests/Program.cs"
Cohesion: 0.09
Nodes (4): Program, Program, TestApp, WslDisplayScale

### Community 67 - "EventMapping"
Cohesion: 0.25
Nodes (4): EventAssignment, EventMapping, Fields, EventPipeline

### Community 68 - "Parse States"
Cohesion: 0.29
Nodes (6): ParseState, Error, MainMismatch, Matched, NoSubmessage, SubmessageMismatch

### Community 70 - "Submessage Editor Screenshots"
Cohesion: 0.20
Nodes (11): Definitions & Pattern Order Tree, Message ID Input Preview (LOGIN), Regex Element Stepper (Previous/Next element, Elements tab), Submessage Editor Dialog (compact, icon buttons), Fields / Types Tab (event.sourceUserName, event.deviceAction), Partial Match Diagnostic (SubmessageMismatch, regex boundary), Submessage Editor on Ubuntu showing PARTIAL match, Capturing Group to Token Mapping (+3 more)

### Community 71 - "UI Module Reference"
Cohesion: 0.20
Nodes (10): Desktop module reference (UI_REFERENCE.md), Configuration dialogs (TokenDialog, TokenFormatDialog, SubmessageDialog, EventMappingDialog, AdvancedDialog, ParserSourceDialog), EditHistory / UndoTextBox / UndoRichTextBox, HelpTopics / HelpUi / HelpWindow offline help, MainForm partial class (Toolbar, Configuration, Analysis, Highlighting, Family), LineNumberGutter, PaneLayout and ListCopy, loading / populating / coloring / revision guard flags, ParserCore.StructuredDebug (events as matches, tokens as groups) (+2 more)

### Community 72 - "Visual Design & Appearance Docs"
Cohesion: 0.18
Nodes (11): AppearanceSettings / AppearanceDialog, Cross-platform workbench: editors, files and layout, Recent files (per-user ConnectorParserStudio data), Visual design (VISUAL_DESIGN.md), Application mark (brackets + log lines app-icon), Grouped main actions toolbar (File/Parser/Testing, overflow More…), Resizable, remembered panes (2.8.8), Structured event preview (field table, before/after history) (+3 more)

### Community 73 - "Java Regex Findings"
Cohesion: 0.22
Nodes (5): JavaRegexFinding, JavaRegexReport, HasDifferences, JavaRegexSample, Differs

### Community 74 - "Category Maps Screenshots"
Cohesion: 0.22
Nodes (10): Categorizer Deploy Path (user/agent/aup/acp/categorizer/current/), Category Dictionary, Category Fields (Object/Behavior/Technique/DeviceGroup/Significance/Outcome), Category Maps Editor Screenshot (Ubuntu), Native Categorizer (vendor/product CSV), Event Mapping Editor with Message Snippets Screenshot (Ubuntu), Manage Fields (event field catalog), Message Snippet Preview (+2 more)

### Community 75 - "JSON Formats & Extra Processors Docs"
Cohesion: 0.22
Nodes (10): Dependency root, Extra processors chaining (extraprocessor[n].*), JSON parsers (trigger.node.location, token[n].location), JSON token formats (__uri, __collection, __subParse), MapFileProcessor.Inspect (extension resolution), __subParse sub-parser dispatch via map file, CEF events native parsing, Extra processors: downstream parsers (help topic) (+2 more)

### Community 76 - "User Guide & Preview Scope"
Cohesion: 0.20
Nodes (8): User guide - Connector Parser Studio (USER_GUIDE.md), Event mapping and operations (event.*, additionaldata, category maps), FlexConn_DevGuide.pdf (connector reference), Getting started: from log to event, Regex, Message and the debugger (debug table), Severity: normalize device severity (severity.map.*), Date, time and RegexToken formats (Java symbols, format builder), Tokens and data types (4,000-char String limit)

### Community 77 - "Public References"
Cohesion: 0.20
Nodes (10): Public event format reference (CEF, Version 27), Public connector development guide (FlexConn DevGuide), Documentation and third-party notices, Public reference for event categorization, BatchForm (virtual grid, RunAsync, SelectLogAsync), ArcSight FlexConnector Parser Designer C# guide (Czech), Log Workbench (WinForms, line-per-log testing), ParserDesigner.UiTests (+2 more)

### Community 78 - "Submessage Workbench Docs"
Cohesion: 0.22
Nodes (9): Choose event field picker, MESSAGE ID INPUT and SUBMESSAGE INPUT previews, Search submessages, Submessage workbench, Submessages: multiple log variants, Route badges in submessage sidebar (2.8.8), Regex-only classification via single default definition with ordered patterns, windows-netft-pattern-routing example parser and log (+1 more)

### Community 79 - "Changelog & README Features"
Cohesion: 0.22
Nodes (9): CHANGELOG, Category CSV editor and native categorizer preview (2.8.0), GitHub Actions CI (Windows + Ubuntu/Xvfb), Parser quality hints after batch run, Partial regex prefix preview, Release 2.0.0 (Avalonia edition), Release 2.8.1, Release 2.8.6 Independent edition (+1 more)

### Community 80 - "AI / LLM Integration Plan"
Cohesion: 0.28
Nodes (7): Offline event preview (2.6.0), AI / LLM integration plan, cps command-line tool (inspect/preview/check/batch), AI evaluation set (invented samples + expected events), In-app AI features (draft parser, explain diagnostic, suggest mappings), MCP server over ParserCore, Stable versioned JSON output

### Community 81 - "SyntaxKind"
Cohesion: 0.22
Nodes (8): SyntaxKind, CharacterClass, Comment, Escape, Group, Operator, Quantifier, SyntaxSpan

### Community 82 - "Cross-Platform Settings Docs"
Cohesion: 0.22
Nodes (7): Two-way caret-driven token navigation, Cross-platform code map, Per-user settings folder (ConnectorParserStudio), Per-user saved settings (appearance/recent-files/layout.properties), Window clamping to screen working area, event-fields.json local definitions, Manage fields (local overrides/custom fields)

### Community 83 - "Parser Formats Docs"
Cohesion: 0.28
Nodes (9): Parser formats and extra processors (PARSER_FORMATS.md), Database parsers (offline sample rows, SELECT-list tokens, _DB_* values), Delimited parsers, Workbench multi-format editing features (NewParserDialog, event stepper, OverlayPopups), SNMP trap parsers (snmptrap / sdksnmptrap, trap.types, token[n].oid), Worked example parsers (examples/json, examples/formats), XML dotted node paths (unique.element.path, child(), attribute()), XML parsers (XPath, namespaces, safe parsing) (+1 more)

### Community 84 - "RegexDebugger"
Cohesion: 0.28
Nodes (5): WinForms edition parity with cross-platform edition, RegexDebugger, RegexGroupMap, Highlighting and undo (EditHistory diffs), WorkingSetting / StructuredDebug

### Community 85 - "HashSet"
Cohesion: 0.25
Nodes (3): XQuerySettings, XQueryExtraEvent, XQueryHop

### Community 86 - "Parser Suggester"
Cohesion: 0.39
Nodes (3): ParserSuggester, Part, Shape

### Community 87 - "Contributing & Conventions"
Cohesion: 0.33
Nodes (4): Contributing guide, No declared repository license, Development and verification guide, Release preparation (WinForms)

### Community 89 - "Family Detection & Public Review"
Cohesion: 0.29
Nodes (6): Parser family detection (ParserInspection.Inspect), Key-value parsers, SampleFamilyHint (JSON vs XML ambiguity), Public parser review and proposed next steps, S3COPS public Sysmon key-value parser, Public reference for submessage routing

### Community 90 - "Model drafts, ParserCore checks"
Cohesion: 0.18
Nodes (8): Event format reference Version 27 alignment, JSON token formats __uri / __collection / __subParse, Release 2.8.5, Target-version schema profiles, XML node paths (unique.element.path), JsonParserEvaluator, SchemaProfiles / SchemaValidator, EventMapping.SuggestField

### Community 91 - "SnmpTrap"
Cohesion: 0.40
Nodes (3): SnmpTrap, TrapType, SnmpVarBind

### Community 93 - "TokenFormats"
Cohesion: 0.33
Nodes (3): TokenFormats, Symbols, Types

### Community 94 - "Linux Package Docs"
Cohesion: 0.47
Nodes (4): connector-parser-studio.sh launcher, Connector Parser Studio 2.8.8 distribution readme, WSL display scale detection (WslDisplayScale.cs), Avalonia X11 backend (X11/XWayland/WSLg)

### Community 96 - "FilterKind"
Cohesion: 0.33
Nodes (6): FilterKind, Equal, Exists, In, Matches, NotEqual

### Community 99 - "Graphify Tooling Docs"
Cohesion: 0.40
Nodes (4): Optional graphify code knowledge graph, .graphifyignore exclusions, tools/graphify/remap_semantic_ids.py, scripts/packaged-examples.txt

### Community 100 - "Regex Presets Docs"
Cohesion: 0.40
Nodes (5): Built-in presets (IPv4, IPv6, FQDN, MAC, Unsigned integer, UUID), Check and replace selection (noncapturing wrapper), regex-presets.json shared preset library, Regex presets, RFC 3986 section 3.2.2 address grammar

### Community 101 - "App Icon"
Cohesion: 0.67
Nodes (4): App Icon (PNG), App Icon (SVG source), Bracketed Lines Icon Motif, Icon Palette (#17324d navy, #55d6be teal, #ffcf70 amber)

## Knowledge Gaps
- **315 isolated node(s):** `Current`, `SettingsPath`, `Dark`, `Light`, `System` (+310 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 507 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **24 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `PropertiesDocument` connect `PropertiesDocument` to `WinForms MainForm Analysis`, `CoreSuite.RegisterPipeline`, `Cross-Platform UI Helpers`, `PropertiesDocument.Get`, `CoreSuite.RegisterCoverage`, `JSON Parser Evaluator`, `PropertiesDocument`, `Event Pipeline Stages & CEF`, `WinForms UI Test Program`, `MainWindow`, `Help Dialog & UI Tests`, `Instrumenter`, `Event Pipeline Session`, `WinForms Batch Testing`, `XmlParserEvaluator`, `Task`, `CoreSuite.RegisterStructuredParsers`, `DelimitedParserEvaluator`, `Architecture`, `CSV Map File Processor`, `EventMapping`, `PropertiesDocument.cs`?**
  _High betweenness centrality (0.122) - this node is a cross-community bridge._
- **Are the 80 inferred relationships involving `PropertiesDocument` (e.g. with `AdvancedConfiguration.Apply()` and `CategoryMap.ApplyNative()`) actually correct?**
  _`PropertiesDocument` has 80 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Current`, `SettingsPath`, `Dark` to the rest of the system?**
  _315 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `WinForms MainForm Analysis` be split into smaller, more focused modules?**
  _Cohesion score 0.06760316066725197 - nodes in this community are weakly interconnected._
- **Why does `Theme` connect `WinForms Theme & List Copy` to `Appearance Settings`, `WinForms Batch Testing`, `UI Module Reference`, `Visual Design & Appearance Docs`, `Help Dialog & UI Tests`, `Editor Tools (Zoom)`, `WinForms Color Table`, `ParserCore`?**
  _High betweenness centrality (0.086) - this node is a cross-community bridge._
- **Are the 3 inferred relationships involving `MainForm` (e.g. with `Program.Main()` and `Program.CheckAppearanceAndEditorTools()`) actually correct?**
  _`MainForm` has 3 INFERRED edges - model-reasoned connections that need verification._
- **Should `Event Field Table & Schema Profiles` be split into smaller, more focused modules?**
  _Cohesion score 0.14838709677419354 - nodes in this community are weakly interconnected._