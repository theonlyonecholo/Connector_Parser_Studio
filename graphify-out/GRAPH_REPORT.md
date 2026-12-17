# Graph Report - FlexConnector-Parser-Creator-and-Debugger-main  (2026-12-17)

## Corpus Check
- 213 files · ~191,436 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 53 file(s) not represented in the graph (top: .properties 18, .log 11, .ttf 7)

## Summary
- 2243 nodes · 7222 edges · 114 communities (84 shown, 30 thin omitted)
- Extraction: 84% EXTRACTED · 16% INFERRED · 0% AMBIGUOUS · INFERRED: 1162 edges (avg confidence: 0.85)
- Token cost: 155,884 input · 0 output

## Community Hubs (Navigation)
- Main Window Commands
- Field Catalog & Regex Presets
- Appearance & Fonts
- Parser Evaluation Core
- WinForms MainForm
- Event Expressions & Operations
- Cross-Platform Imports
- Database & Key-Value Parsers
- Core Test Suite
- Syntax Colorizers
- Analysis & SNMP/Delimited
- UI Regression Checks
- WinForms Theme
- Dialog Builders (Ui)
- Editor Helpers
- CI Workflow
- Coverage & Token Limits
- Properties Document & JSON Tokens
- UI Test Program
- Event Pipeline Session
- Project Namespaces
- JSON Parser Evaluator
- Theme Color Table
- XML Parser Evaluator
- XQuery Context
- User Guide Workbench
- Category Maps
- WinForms Batch Form
- Appearance Dialog
- Parser Formats Docs
- Edit History & Undo
- WinForms Submessage Dialog
- Projects & Solution
- XML Node Path Evaluation
- WinForms Editor Tools
- Event Preview Dialog
- Map File Processor
- Schema Profiles
- XML Node Path Steps
- Submessages Dialog
- Configuration Diagnostics & Inspection
- Event Write Post-processing
- Regex Element Debugger
- Batch Window
- Event Mapping
- Java Regex Check
- WinForms Help UI
- Submessages & Extra Processors Guide
- Capture Highlighting
- Ubuntu Screenshots
- Architecture & README
- Submessage Testing
- Event Mapping Dialog
- Python Tooling Scripts
- Advanced Configuration
- Recent Files
- Properties Includes
- Release 2.8.8 & Scope
- Log File Reading
- Structured Capture Results
- XML Node Path Reader
- Main Window Screenshots
- Development & Verification
- Regex Analysis Imports
- Event Preview & Category Docs
- References & Sources
- CEF Events
- Pane Layout & Name Check
- Submessage Debugger
- XQuery Evaluation
- Token Dialogs
- Submessage & Token Screenshots
- Event Mapping Guide
- Cross-Platform Publishing
- Java Regex Reports
- Category & Mapping Screenshots
- Event Field Catalog Docs
- Parser Suggester
- Visual Design
- Property Layout
- WinForms Regex Analysis
- AI/LLM Integration Plan
- WSL Display Scale
- File Fingerprint
- Distribution Readme
- Regex Debugger
- SNMP Trap Model
- XML Filter Kinds
- Packaging Scripts
- Expected Event Cases
- Regex Group Map
- Graphify & Repo Hygiene
- Extra Processor Pipeline
- Regex Presets Docs
- Extra Processor Types Guide
- JSON Event Result
- Submessage Patterns
- Token Formats
- App Icon
- JSON Token Definitions
- Property Declarations
- Submessage Tree Node
- Local Field Overrides
- Linux Launcher
- Pattern Attempts
- Linux Verify Script
- Category CSV Release Note
- NDJSON Release Note
- Partial Regex Preview Note

## God Nodes (most connected - your core abstractions)
1. `PropertiesDocument` - 148 edges
2. `MainWindow` - 118 edges
3. `ParserCore` - 89 edges
4. `MainForm` - 89 edges
5. `EventPipelineSession` - 78 edges
6. `XmlParserEvaluator` - 70 edges
7. `CoreSuite` - 67 edges
8. `User guide — Connector Parser Studio` - 65 edges
9. `SubmessagesDialog` - 59 edges
10. `JsonParserEvaluator` - 57 edges

## Surprising Connections (you probably didn't know these)
- `JavaRegexCompat.RewritePossessiveQuantifiers` --semantically_similar_to--> `JavaRegexCheck`  [INFERRED] [semantically similar]
  docs/CORE_REFERENCE.md → csharp/ParserCore/JavaRegexCheck.cs
- `Seven-column category CSV (getter + six setters)` --references--> `CategoryMap`  [INFERRED]
  docs/CATEGORY_MAPS.md → csharp/ParserCore/CategoryMap.cs
- `Category dictionary (categories.json)` --references--> `CategoryCatalog`  [INFERRED]
  docs/CATEGORY_MAPS.md → csharp/ParserCore/CategoryMap.cs
- `In-app AI features (draft parser, explain diagnostic, suggest mappings)` --references--> `EventFieldCatalog`  [INFERRED]
  docs/AI_LLM_integration.md → csharp/ParserCore/EventFieldCatalog.cs
- `FileFingerprint` --conceptually_related_to--> `RecentFiles / UserData`  [INFERRED]
  csharp/ParserCore/FileFingerprint.cs → docs/CORE_REFERENCE.md

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **WinForms parity modules added in 2.8.8** — changelog_winforms_parity, csharp_parserdesigner_theme_parserdesigner_theme, csharp_parserdesigner_editortools_parserdesigner_editortools, csharp_parserdesigner_linenumbergutter_parserdesigner_linenumbergutter, csharp_parserdesigner_panelayout_parserdesigner_panelayout, csharp_parserdesigner_listcopy_parserdesigner_listcopy, csharp_parsercore_recentfiles_parsercore_recentfiles [EXTRACTED 1.00]
- **4,000-character String token limit reporting flow** — changelog_string_token_4000_limit, csharp_parsercore_tokenlengthlimit_parsercore_tokenlengthlimit, csharp_parsercore_parsercoverage_parsercore_parsercoverage, csharp_parsercore_eventpipeline_parsercore_eventpipelinesession [EXTRACTED 1.00]
- **ParserCore checks that verify AI-drafted parsers** — docs_ai_llm_integration_model_drafts_parsercore_checks, csharp_parsercore_parserinspection_parsercore_parserinspection, csharp_parsercore_eventpipeline_parsercore_eventpipelinesession, csharp_parsercore_javaregexcheck_parsercore_javaregexcheck, docs_core_reference_suggestfield [EXTRACTED 1.00]
- **Parser family evaluators run by EventPipelineSession** — csharp_parsercore_parserevaluator_parsercore_parserevaluator, csharp_parsercore_jsonparser_formats_parsercore_jsonparserevaluator, csharp_parsercore_delimitedparser_parsercore_delimitedparserevaluator, csharp_parsercore_keyvalueparser_parsercore_keyvalueparserevaluator, docs_core_reference_xmlparserevaluator, csharp_parsercore_databaseparser_parsercore_databaseparserevaluator, csharp_parsercore_snmptrapparser_parsercore_snmptrapparserevaluator, csharp_parsercore_eventpipeline_parsercore_eventpipelinesession [INFERRED 0.85]
- **Event field validation (catalog, mapping, schema profiles)** — csharp_parsercore_eventfieldcatalog_parsercore_eventfieldcatalog, csharp_parsercore_eventmapping_parsercore_eventmapping, docs_core_reference_schemaprofiles, docs_core_reference_suggestfield [INFERRED 0.85]
- **EventPipelineSession processing stages** — csharp_parsercore_eventpipeline_parsercore_eventpipelinesession, docs_event_pipeline_modeled_stages, docs_event_pipeline_supported_expressions, docs_event_pipeline_map_files, docs_event_pipeline_chained_extra_processors, docs_event_pipeline_severity_normalization [EXTRACTED 1.00]
- **Event field validation and advisory checks** — docs_event_pipeline_schema_profiles, docs_event_field_catalog_consumer_reserved_fields, docs_event_field_catalog_legacy_field_name_suggestions, changelog_string_token_4000_limit, docs_event_field_catalog_documented_length [INFERRED 0.85]
- **Supported connector parser families** — docs_parser_formats_json_parsers, docs_parser_formats_delimited_parsers, docs_parser_formats_key_value_parsers, docs_parser_formats_xml_parsers, docs_parser_formats_xquery_parsers, docs_parser_formats_database_parsers, docs_parser_formats_snmp_trap_parsers [EXTRACTED 1.00]
- **WinForms offline help system** — csharp_parserdesigner_helptopics_parserdesigner_helptopics, csharp_parserdesigner_helpui_parserdesigner_helpui, csharp_parserdesigner_helpwindow_parserdesigner_helpwindow, docs_ui_reference_help_topic_style [EXTRACTED 1.00]
- **Parser processing pipeline stages** — docs_user_guide_tokens, docs_user_guide_submessages, docs_user_guide_event_mapping, docs_user_guide_severity_mapping, docs_user_guide_extra_processors [EXTRACTED 1.00]
- **Batch log-file test diagnostics** — docs_user_guide_test_results, docs_user_guide_batch_hints, docs_user_guide_result_colors, docs_user_guide_route_marks [INFERRED 0.85]
- **Linked parser file resolution** — docs_user_guide_ntsubparser, docs_user_guide_include_directive, docs_user_guide_dependency_root, docs_user_guide_map_files [EXTRACTED 1.00]
- **Event mapping editor features** — docs_assets_event_mapping_snippets_ubuntu_message_snippet_preview, docs_assets_event_mapping_snippets_ubuntu_manage_fields, docs_assets_event_mapping_snippets_ubuntu_required_field_warning, docs_assets_event_mapping_snippets_ubuntu_token_mapping_table [EXTRACTED 1.00]
- **Parser Studio editions shown in documentation screenshots (Windows, Ubuntu, compact)** — docs_assets_parser_studio_screenshot, docs_assets_parser_studio_ubuntu_screenshot, docs_assets_parser_studio_icons_compact_screenshot [INFERRED 0.85]
- **Cross-platform workbench Ubuntu UI surfaces** — docs_assets_partial_debug_ubuntu_parser_studio_main_window, docs_assets_parser_suggestion_ubuntu_parser_suggestion_dialog, docs_assets_submessage_workbench_ubuntu_submessage_workbench, docs_assets_submessage_workbench_compact_ubuntu_submessage_workbench_compact [INFERRED 0.85]
- **Submessage editor screenshots (compact and partial-match states)** — docs_assets_submessages_compact_submessage_editor_dialog, docs_assets_submessages_partial_ubuntu_submessage_editor_partial_match, docs_assets_submessages_partial_ubuntu_partial_match_diagnostic [INFERRED 0.85]

## Communities (114 total, 30 thin omitted)

### Community 0 - "Main Window Commands"
Cohesion: 0.07
Nodes (11): MainWindow, PropertiesType, CommandsOverflow, CurrentJsonEvent, CurrentStructuredEvent, InspectionName, IsDirty, IsJsonMode (+3 more)

### Community 1 - "Field Catalog & Regex Presets"
Cohesion: 0.06
Nodes (19): Event field before/after history, EventFieldCatalog, BuiltIn, Path, SavedCatalog, EventFieldDefinition, EventFieldRow, Changes (+11 more)

### Community 2 - "Appearance & Fonts"
Cohesion: 0.06
Nodes (16): Font selection and editor zoom, Appearance, Current, SettingsPath, AppearanceSettings, ThemeChoice, Dark, Light (+8 more)

### Community 3 - "Parser Evaluation Core"
Cohesion: 0.13
Nodes (10): ParserEvaluator, Source, TextSpan, SubmessageConfiguration, BodyToken, IdToken, Messages, Trim (+2 more)

### Community 4 - "WinForms MainForm"
Cohesion: 0.08
Nodes (10): MainForm, WorkingFieldName, Family, IsRegex, MessageMatchesFile, MessageSourceName, NativePoint, LastEditor (+2 more)

### Community 5 - "Event Expressions & Operations"
Cohesion: 0.08
Nodes (7): Approximated operations with Diagnostics notes (__getDeviceDirection, __getNormalizedOS, __getTimeZone), CEF standard date formats (Appendix A), Connector operations (__ functions, 72 added in 2.8.8), EventExpressions, GuideOperationNames, NoteScope, JavaRegexCompat

### Community 7 - "Database & Key-Value Parsers"
Cohesion: 0.10
Nodes (15): DatabaseParserEvaluator, ImplicitColumns, Query, Source, Tokens, KeyValueParserEvaluator, KeyDelimiter, KeyValueDelimiter (+7 more)

### Community 8 - "Core Test Suite"
Cohesion: 0.06
Nodes (11): CoreRegressionTests, Names, UiRegressionTests, ConnectorParserStudio.Tests, ParserCore.Tests, CoreSuite, Cases, CoreTestCase (+3 more)

### Community 9 - "Syntax Colorizers"
Cohesion: 0.06
Nodes (19): EditorSyntax, SyntaxKind, CharacterClass, Comment, Escape, Group, Operator, Quantifier (+11 more)

### Community 10 - "Analysis & SNMP/Delimited"
Cohesion: 0.11
Nodes (13): DelimitedParserEvaluator, Delimiter, Source, Tokens, JsonEvaluationResult, SnmpTrapParserEvaluator, ByOid, FileTrapType (+5 more)

### Community 11 - "UI Regression Checks"
Cohesion: 0.09
Nodes (16): AdvancedDialog, CategoryCatalogDialog, EventFieldPicker, HelpDialog, TopicItem, JavaRegexDialog, ReportText, JsonTokensDialog (+8 more)

### Community 12 - "WinForms Theme"
Cohesion: 0.06
Nodes (27): Program, Theme, Background, Current, ErrorInk, GridHeaderFont, HeaderFont, HeaderTag (+19 more)

### Community 14 - "Editor Helpers"
Cohesion: 0.09
Nodes (3): MessageMatchesFile, RegexEditorActions, Ui

### Community 16 - "CI Workflow"
Cohesion: 0.06
Nodes (35): env, name, runs-on, steps, strategy, DOTNET_CLI_TELEMETRY_OPTOUT, DOTNET_NOLOGO, PARSER_SCREENSHOTS (+27 more)

### Community 17 - "Coverage & Token Limits"
Cohesion: 0.10
Nodes (17): 4,000-character String token limit (ArcSight ESM/Logger), ParserCoverage, AdditionalDataKeys, AverageAdditionalData, DeclaredTokens, NameRepeatEvents, NameRepeats, OversizedEvents (+9 more)

### Community 18 - "Properties Document & JSON Tokens"
Cohesion: 0.11
Nodes (7): JsonTokenGenerator, PropertiesDocument, Entry, Source, Values, WorkingSetting, MainForm session data flow diagram

### Community 19 - "UI Test Program"
Cohesion: 0.13
Nodes (6): AdvancedDialog, ResultSource, TokenRow, TokenRow, TokenRow, Program

### Community 20 - "Event Pipeline Session"
Cohesion: 0.19
Nodes (10): EventExpectations, EventPipelineSession, Family, HasExtraEvents, TokenNames, TokenTypes, EventPreview, ParserResult (+2 more)

### Community 21 - "Project Namespaces"
Cohesion: 0.10
Nodes (4): ParserDesigner, ParserCore, ParserSourceDialog, ResultSource

### Community 22 - "JSON Parser Evaluator"
Cohesion: 0.14
Nodes (9): JsonParserEvaluator, DependencyRoot, ParserFolder, SubParseTokens, JsonLeaf, Source, Tokens, TriggerLocation (+1 more)

### Community 23 - "Theme Color Table"
Cohesion: 0.06
Nodes (30): ColorTable, ButtonPressedGradientBegin, ButtonPressedGradientEnd, ButtonPressedGradientMiddle, ButtonSelectedGradientBegin, ButtonSelectedGradientEnd, ButtonSelectedGradientMiddle, ButtonSelectedHighlight (+22 more)

### Community 24 - "XML Parser Evaluator"
Cohesion: 0.13
Nodes (9): Source, Tokens, TriggerLocation, UsesNodePaths, Warnings, XmlParserEvaluator, ExtraEvents, Hops (+1 more)

### Community 25 - "XQuery Context"
Cohesion: 0.11
Nodes (12): XQueryContext, Function, ArgTypes, Maxargs, Minargs, ReturnType, Variable, IsLocal (+4 more)

### Community 26 - "User Guide Workbench"
Cohesion: 0.12
Nodes (29): User guide — Connector Parser Studio, Capture highlighting (click group / click value), Cross-platform guide (CROSS_PLATFORM.md), Cross-platform workbench: editors, files and layout, Debug table (Match, Group, Capture, Success, Position, Length, Value), Diagnostics line navigation to configuration, .NET vs Java regex engine differences, F1 contextual offline help (+21 more)

### Community 27 - "Category Maps"
Cohesion: 0.11
Nodes (10): CategoryCatalog, Defaults, CategoryMap, Rows, CategoryValue, Item, CategoryMapDialog, CategoryValueItem (+2 more)

### Community 28 - "WinForms Batch Form"
Cohesion: 0.17
Nodes (4): BatchForm, ConfigurationSource, NativePoint, TokenColors

### Community 29 - "Appearance Dialog"
Cohesion: 0.16
Nodes (9): Appearance, SettingsPath, AppearanceSettings, ThemeChoice, Dark, Light, System, AppearanceDialog (+1 more)

### Community 30 - "Parser Formats Docs"
Cohesion: 0.08
Nodes (25): Parser formats and extra processors (PARSER_FORMATS.md), Database parsers (offline sample rows, SELECT-list tokens, _DB_* values), Delimited parsers, Dependency root, Extra processors chaining (extraprocessor[n].*), Parser family detection (ParserInspection.Inspect), JSON parsers (trigger.node.location, token[n].location), JSON token formats (__uri, __collection, __subParse) (+17 more)

### Community 31 - "Edit History & Undo"
Cohesion: 0.14
Nodes (3): EditHistory, Change, UndoRichTextBox

### Community 32 - "WinForms Submessage Dialog"
Cohesion: 0.16
Nodes (7): SubmessageDefinition, MessageId, Options, Patterns, UndoTextBox, SubmessageDialog, ResultSource

### Community 33 - "Projects & Solution"
Cohesion: 0.13
Nodes (14): ConnectorParserStudio.Tests, Microsoft.NET.Sdk, Microsoft.NET.Sdk, Microsoft.NET.Sdk, Microsoft.NET.Sdk, Microsoft.NET.Sdk, net10.0-windows, Microsoft.NET.Sdk (+6 more)

### Community 34 - "XML Node Path Evaluation"
Cohesion: 0.17
Nodes (3): RootStep, XmlNodePathResult, Value

### Community 35 - "WinForms Editor Tools"
Cohesion: 0.18
Nodes (5): WinForms edition parity with cross-platform edition, EditorTools, FindReplaceForm, LineNumberGutter, FirstVisibleLine

### Community 36 - "Event Preview Dialog"
Cohesion: 0.13
Nodes (6): Target-version schema profiles (CE 24.3 built in), ExpectedEventSuite, EventPreviewDialog, HistoryText, SelectedProfile, VisibleRows

### Community 37 - "Map File Processor"
Cohesion: 0.15
Nodes (10): MapFileProcessor, CompiledMap, Getter, GetterKind, Exact, Range, Regex, Setter (+2 more)

### Community 38 - "Schema Profiles"
Cohesion: 0.20
Nodes (7): SchemaProfile, SchemaProfileStore, Documented, Path, SavedProfiles, SchemaProfilesDialog, Selected

### Community 39 - "XML Node Path Steps"
Cohesion: 0.16
Nodes (14): XmlNodePath, AttributeStep, ChildStep, Filter, ParentStep, SelfStep, Step, Text (+6 more)

### Community 40 - "Submessages Dialog"
Cohesion: 0.19
Nodes (3): SubmessagesDialog, OthersCollapsed, SidebarBadges

### Community 43 - "Regex Element Debugger"
Cohesion: 0.18
Nodes (8): ElementDebugResult, Summary, RegexElement, RegexElementDebugger, Instrumenter, Candidate, Candidates, SequenceResult

### Community 44 - "Batch Window"
Cohesion: 0.18
Nodes (6): ParserCapture, BatchHighlighting, BatchWindow, CaptureItem, ConfigurationSource, LogRow

### Community 45 - "Event Mapping"
Cohesion: 0.15
Nodes (6): Event-consumer reserved fields warning, Unknown event field suggestions (legacy names, near misses), EventAssignment, EventMapping, Fields, EventPipeline

### Community 46 - "Java Regex Check"
Cohesion: 0.22
Nodes (3): Java regex check: Java-only syntax translation and octal/case differences, JavaRegexCheck, JavaRegexCompat.RewritePossessiveQuantifiers

### Community 47 - "WinForms Help UI"
Cohesion: 0.20
Nodes (5): HelpUi, State, HelpWindow, Desktop module reference (UI_REFERENCE.md), Layout and navigation rules

### Community 48 - "Submessages & Extra Processors Guide"
Cohesion: 0.15
Nodes (16): CEF events reader, event.name repeats variable value hint (CEF naming), Event preview / tests, Extra processor parameters (filename, field, flexagent, condition*, casesensitive...), Extra processors: downstream parsers, FlexConn_DevGuide.pdf (connector reference guide), Getting started: from log to event, Message ID routing and default for unknown IDs (+8 more)

### Community 50 - "Ubuntu Screenshots"
Cohesion: 0.15
Nodes (17): Coverage and Assumptions Pane, Generated Default Submessage with Ordered Alternative Patterns, Parser Suggestion Dialog (Ubuntu screenshot), Proposed .properties Pane, Sample Logs Input (2-200 lines), Test/Debug F5, Element stepping, Regex<->Configuration sync, Parser Studio Main Window (Cross-platform workbench), Partial Match Diagnostic (regex boundary) (+9 more)

### Community 51 - "Architecture & README"
Cohesion: 0.15
Nodes (15): CHANGELOG, 2.0.0 native Avalonia desktop edition, 2.8.6 Independent edition (Connector Parser Studio name), Architecture, Asynchronous preview (debounce, revision, cancellation), Editing lifecycle (draft, ResultSource, explicit save), Highlighting and undo (EditHistory diffs), Core module reference (+7 more)

### Community 52 - "Submessage Testing"
Cohesion: 0.17
Nodes (4): DebugRow, CaptureItem, IsToken, CaptureItem

### Community 53 - "Event Mapping Dialog"
Cohesion: 0.19
Nodes (4): StructuredDebug, EventMappingDialog, ResultSource, ListCopy

### Community 54 - "Python Tooling Scripts"
Cohesion: 0.21
Nodes (3): main(), norm(), stem()

### Community 57 - "Recent Files"
Cohesion: 0.25
Nodes (6): RecentFiles, SettingsPath, RecentKind, Message, Parser, UserData

### Community 58 - "Properties Includes"
Cohesion: 0.19
Nodes (6): Chained and conditional extra processors, Include-only subparsers family detection (NT event log), _include_ directive (= and space forms), Dependency resolution from connector parser root, PropertyBlock, PropertiesIncludes

### Community 59 - "Release 2.8.8 & Scope"
Cohesion: 0.15
Nodes (10): Optional code knowledge graph for contributors (graphify-out), JSON token formats (__uri, __collection, __subParse), Release 2.8.8, SNMP trap parser family, Token-less database parsers (implicit SELECT columns), XML node paths and unique.element.path, XQuery parser preview (trigger.node.expression, hop.node, extraevent), Two-way token navigation (MoveMessageCaret) (+2 more)

### Community 61 - "Structured Capture Results"
Cohesion: 0.15
Nodes (5): JsonExtractedToken, StructuredEventResult, StructuredExtractedToken, JsonCaptureItem, StructuredCaptureItem

### Community 63 - "Main Window Screenshots"
Cohesion: 0.18
Nodes (13): Capture Navigation (Test/Debug F5, Stop, Previous capture, Next capture), Help Status Bar (hover for field descriptions, F1 explains active field), Icon Command Toolbar (Open, Save, Load message, Suggest parser, Tokens, Submessages, Event mapping, Severity/processors, Test log file, Event preview/tests, Help), Regex Debug Controls (Test/Debug F5, Regex presets, Group selection, Previous/Next element, Stop, Write/Load regex to configuration), Result Tabs (Configuration .properties, Regex elements, Regex captures, Diagnostics), Parser Studio Cross-Platform UI (compact width, icon buttons), WinForms Menu Bar (File, Parser, Testing, Save, Test logs), Parser Studio Windows (WinForms) UI - ArcSight Parser Designer C# (+5 more)

### Community 64 - "Development & Verification"
Cohesion: 0.20
Nodes (10): Contributing guide, No declared repository license, Cross-platform verification scripts and UI regression, Development and verification guide, csharp/Directory.Build.props shared settings, ParserCore.Tests package-free harness (CoreSuite Test/Check/Throws), Release preparation (WinForms), scripts/verify.ps1 single verification command (+2 more)

### Community 65 - "Regex Analysis Imports"
Cohesion: 0.17
Nodes (6): ParseState, Error, MainMismatch, Matched, NoSubmessage, SubmessageMismatch

### Community 66 - "Event Preview & Category Docs"
Cohesion: 0.17
Nodes (11): Category dictionary (categories.json), Category maps and editable vocabulary, Seven-column category CSV (getter + six setters), Extra processor vs native categorizer modes, Compatibility inspection (parser family detection), Event preview and expected-event tests, Expected-event JSON test fixtures, Field before/after history (EventFieldRow.History) (+3 more)

### Community 67 - "References & Sources"
Cohesion: 0.17
Nodes (12): Public event format reference (CEF, Version 27), Public connector development guide (FlexConn DevGuide), Documentation and third-party notices, Public reference for event categorization, docs/CATEGORY_MAPS.md, ArcSight FlexConnector Parser Designer C# guide (Czech), Log Workbench (WinForms, line-per-log testing), ParserDesigner.UiTests (+4 more)

### Community 68 - "CEF Events"
Cohesion: 0.25
Nodes (4): CEF events input preview (Testing -> CEF events), CefEvents, EventExpressions.CollectNotes, EventExpressions (allowlisted evaluator)

### Community 69 - "Pane Layout & Name Check"
Cohesion: 0.22
Nodes (5): EventNameCheck, PaneLayout, SettingsPath, PaneLayout, SettingsPath

### Community 70 - "Submessage Debugger"
Cohesion: 0.18
Nodes (7): SubmessageDebugger, SubmessageDebugResult, IdStatus, IdValue, Regex editing and element debugging, Submessage workbench, Token-based submessage input

### Community 71 - "XQuery Evaluation"
Cohesion: 0.20
Nodes (3): XQuerySettings, XQueryExtraEvent, XQueryHop

### Community 72 - "Token Dialogs"
Cohesion: 0.20
Nodes (9): TokenDialog, ResultSource, TokenFormatDialog, ResultFormat, Apply writes regex, removes unused tokens, keeps mapping/submessage names, Format builder (templates and format symbols), Group-to-Token Table (Name, Type, Format, Message snippet), Token numbering follows .NET (Java/ArcSight named groups may differ) (+1 more)

### Community 73 - "Submessage & Token Screenshots"
Cohesion: 0.20
Nodes (11): Definitions & Pattern Order Tree, Message ID Input Preview (LOGIN), Regex Element Stepper (Previous/Next element, Elements tab), Submessage Editor Dialog (compact, icon buttons), Fields / Types Tab (event.sourceUserName, event.deviceAction), Partial Match Diagnostic (SubmessageMismatch, regex boundary), Submessage Editor on Ubuntu showing PARTIAL match, Capturing Group to Token Mapping (+3 more)

### Community 74 - "Event Mapping Guide"
Cohesion: 0.18
Nodes (11): Additional data (additionaldata.name), Batch run hints (unfilled tokens, additionaldata counts, over-limit tokens, event.name values), Category maps (event-class-ID CSV mappings), 4,000-character String limit for ArcSight ESM/Logger, Event mapping and operations, Event mapping editor, Event field catalog, Mapping checks and diagnostics warnings (+3 more)

### Community 75 - "Cross-Platform Publishing"
Cohesion: 0.24
Nodes (9): Message click selects token/capture row, MainWindow, Cross-platform desktop edition (CROSS_PLATFORM.md), Build from source (.NET 10 SDK, ConnectorParserStudio.slnx), SHA256SUMS.txt distribution checksums, Publishing (package-cross-platform.ps1, make-archives.cs, SHA256SUMS), Window clamping to screen working area, scripts/package.ps1 (WinForms packaging) (+1 more)

### Community 76 - "Java Regex Reports"
Cohesion: 0.22
Nodes (5): JavaRegexFinding, JavaRegexReport, HasDifferences, JavaRegexSample, Differs

### Community 77 - "Category & Mapping Screenshots"
Cohesion: 0.22
Nodes (10): Categorizer Deploy Path (user/agent/aup/acp/categorizer/current/), Category Dictionary, Category Fields (Object/Behavior/Technique/DeviceGroup/Significance/Outcome), Category Maps Editor Screenshot (Ubuntu), Native Categorizer (vendor/product CSV), Event Mapping Editor with Message Snippets Screenshot (Ubuntu), Manage Fields (event field catalog), Message Snippet Preview (+2 more)

### Community 78 - "Event Field Catalog Docs"
Cohesion: 0.24
Nodes (9): additionaldata.* name guideline check, Consumer-reserved fields warning, Connector Developer's Guide CE 24.3 (pp. 184-189), Event field catalog, Event format reference Version 27, Legacy field name and misspelling suggestions, Approximated operations (__getDeviceDirection, __getNormalizedOS, __getTimeZone), Schema profiles (schema-profiles.json) (+1 more)

### Community 79 - "Parser Suggester"
Cohesion: 0.33
Nodes (3): ParserSuggester, Part, Shape

### Community 80 - "Visual Design"
Cohesion: 0.22
Nodes (9): Visual design (VISUAL_DESIGN.md), Application mark (brackets + log lines app-icon), Grouped main actions toolbar (File/Parser/Testing, overflow More…), Resizable, remembered panes (2.8.8), Route badges in submessage sidebar (2.8.8), Structured event preview (field table, before/after history), Theme and fonts (Appearance.cs theme resources), Native UI regression suite (min-size windows, icon coverage) (+1 more)

### Community 83 - "AI/LLM Integration Plan"
Cohesion: 0.32
Nodes (6): AI / LLM integration plan, cps command-line tool (inspect/preview/check/batch), AI evaluation set (invented samples + expected events), In-app AI features (draft parser, explain diagnostic, suggest mappings), MCP server over ParserCore, Stable versioned JSON output

### Community 84 - "WSL Display Scale"
Cohesion: 0.47
Nodes (3): Bundled Selawik and Cascadia Mono fonts (SIL OFL 1.1), WslDisplayScale, Linux fonts via fontconfig and Windows fonts under WSL

### Community 86 - "Distribution Readme"
Cohesion: 0.40
Nodes (4): Linux launcher connector-parser-studio.sh, WSL display scale matching, Connector Parser Studio 2.8.8 distribution readme, Ready-to-run packages (linux-x64, win-x64)

### Community 88 - "SNMP Trap Model"
Cohesion: 0.40
Nodes (3): SnmpTrap, TrapType, SnmpVarBind

### Community 89 - "XML Filter Kinds"
Cohesion: 0.33
Nodes (6): FilterKind, Equal, Exists, In, Matches, NotEqual

### Community 94 - "Graphify & Repo Hygiene"
Cohesion: 0.40
Nodes (4): Optional graphify code knowledge graph, .graphifyignore exclusions, tools/graphify/remap_semantic_ids.py, scripts/packaged-examples.txt

### Community 95 - "Extra Processor Pipeline"
Cohesion: 0.40
Nodes (5): Chained parser extra processors, _include_ resolution from parser root, JSON __subParse(mapFile) sub-parser, Map file extra processors (CSV getters/setters), ntsubparser Windows event-source parser selection

### Community 96 - "Regex Presets Docs"
Cohesion: 0.40
Nodes (5): Built-in presets (IPv4, IPv6, FQDN, MAC, Unsigned integer, UUID), Check and replace selection (noncapturing wrapper), regex-presets.json shared preset library, Regex presets, RFC 3986 section 3.2.2 address grammar

### Community 97 - "Extra Processor Types Guide"
Cohesion: 0.50
Nodes (5): Dependency root and parent-folder lookup, Extra processor types (regex, delimited, json, xml, keyvalue, standardkeyvalue, map, ntsubparser), _include_ directive expansion, Map files (getters, setters, duplicate rows), ntsubparser (Windows event-source subparsers)

### Community 98 - "JSON Event Result"
Cohesion: 0.50
Nodes (3): JsonEventResult, EventJson, FormatWarnings

### Community 100 - "Token Formats"
Cohesion: 0.50
Nodes (3): TokenFormats, Symbols, Types

### Community 101 - "App Icon"
Cohesion: 0.67
Nodes (4): App Icon (PNG), App Icon (SVG source), Bracketed Lines Icon Motif, Icon Palette (#17324d navy, #55d6be teal, #ffcf70 amber)

### Community 105 - "Local Field Overrides"
Cohesion: 0.67
Nodes (3): Per-user settings folder (ConnectorParserStudio), event-fields.json local definitions, Manage fields (local overrides/custom fields)

## Knowledge Gaps
- **319 isolated node(s):** `xunit.v3 (4.0.4)`, `Microsoft.NET.Sdk`, `Names`, `Cases`, `Microsoft.NET.Sdk` (+314 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 493 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **30 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `PropertiesDocument` connect `Properties Document & JSON Tokens` to `Main Window Commands`, `Parser Evaluation Core`, `WinForms MainForm`, `Database & Key-Value Parsers`, `Analysis & SNMP/Delimited`, `UI Regression Checks`, `Dialog Builders (Ui)`, `UI Test Program`, `Event Pipeline Session`, `JSON Parser Evaluator`, `XML Parser Evaluator`, `Map File Processor`, `Configuration Diagnostics & Inspection`, `Event Write Post-processing`, `Event Mapping`, `Capture Highlighting`, `Architecture & README`, `Advanced Configuration`, `Log File Reading`, `Submessage Debugger`, `Property Layout`, `WinForms Regex Analysis`, `Property Declarations`?**
  _High betweenness centrality (0.086) - this node is a cross-community bridge._
- **Are the 81 inferred relationships involving `PropertiesDocument` (e.g. with `AdvancedConfiguration.Apply()` and `CategoryMap.ApplyNative()`) actually correct?**
  _`PropertiesDocument` has 81 INFERRED edges - model-reasoned connections that need verification._
- **What connects `xunit.v3 (4.0.4)`, `Microsoft.NET.Sdk`, `Names` to the rest of the system?**
  _319 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Main Window Commands` be split into smaller, more focused modules?**
  _Cohesion score 0.06582952815829528 - nodes in this community are weakly interconnected._
- **Why does `XmlParserEvaluator` connect `XML Parser Evaluator` to `Parser Evaluation Core`, `Database & Key-Value Parsers`, `XML Node Path Steps`, `Configuration Diagnostics & Inspection`, `Analysis & SNMP/Delimited`, `XQuery Evaluation`, `Event Write Post-processing`, `Batch Window`, `System Library Imports`, `Properties Document & JSON Tokens`, `Event Pipeline Session`, `XML Event Selection`, `XQuery Context`?**
  _High betweenness centrality (0.083) - this node is a cross-community bridge._
- **Are the 3 inferred relationships involving `MainForm` (e.g. with `Program.Main()` and `Program.CheckAppearanceAndEditorTools()`) actually correct?**
  _`MainForm` has 3 INFERRED edges - model-reasoned connections that need verification._
- **Should `Field Catalog & Regex Presets` be split into smaller, more focused modules?**
  _Cohesion score 0.06151062867480778 - nodes in this community are weakly interconnected._