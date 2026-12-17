# Graph Report - FlexConnector-Parser-Creator-and-Debugger-main  (2026-12-17)

## Corpus Check
- 197 files · ~190,093 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 51 file(s) not represented in the graph (top: .properties 18, .log 11, .ttf 7)

## Summary
- 2242 nodes · 7220 edges · 101 communities (73 shown, 28 thin omitted)
- Extraction: 84% EXTRACTED · 16% INFERRED · 0% AMBIGUOUS · INFERRED: 1164 edges (avg confidence: 0.85)
- Token cost: 676,863 input · 0 output

## Graph Freshness
- Built from commit: `15fe9c12`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- MainWindow
- Field Catalog & Regex Presets
- Appearance & Fonts
- WinForms MainForm
- Event Expressions & Operations
- Cross-Platform Imports
- PropertiesDocument.PropertiesDocument
- Core Test Suite
- Syntax Colorizers
- ConfigurationDiagnostics.Check
- Checks.Run
- WinForms Theme
- Dialog Builders (Ui)
- Editor Helpers
- SubmessageDialog
- CI Workflow
- Coverage & Token Limits
- PropertiesDocument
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
- Event Preview Dialog
- Map File Processor
- Schema Profiles
- XmlNodePath
- Submessages Dialog
- PropertiesDocument.Get
- EventMapping
- Instrumenter
- EditorSyntax.Properties
- BatchWindow
- Java Regex Check
- Icons
- Submessages: multiple log variants
- Capture Highlighting
- Ubuntu Screenshots
- Architecture & README
- BatchWindow.DetailAsync
- EventMappingDialog.EventMappingDialog
- Python Tooling Scripts
- CoreSuite.RegisterPipeline
- ParserEvaluator
- Recent Files
- Properties Includes
- Architecture
- IReadOnlyList
- Structured Capture Results
- FontsDialog
- Main Window Screenshots
- LineNumberGutter
- ParserCore
- CategoryMap
- Format builder (Java date/time and RegexToken formats)
- CEF Events
- Event mapping and operations
- XmlParserEvaluator.Evaluate
- ParserEvaluator.cs
- Form
- Submessage & Token Screenshots
- ParserInspection
- Cross-Platform Publishing
- Java Regex Reports
- Category & Mapping Screenshots
- Log file testing and debugging (Test log file)
- Parser Suggester
- Visual Design
- XQueryExtraEvent
- PropertyDeclaration
- AI/LLM Integration Plan
- Extra processors: downstream parsers
- Packaging Scripts
- Expected Event Cases
- Graphify & Repo Hygiene
- Extra Processor Pipeline
- Regex Presets Docs
- Extra Processor Types Guide
- Submessage Patterns
- App Icon
- Linux Launcher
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
7. `User guide — Connector Parser Studio` - 64 edges
8. `CoreSuite` - 63 edges
9. `SubmessagesDialog` - 59 edges
10. `JsonParserEvaluator` - 57 edges

## Surprising Connections (you probably didn't know these)
- `JavaRegexCompat.RewritePossessiveQuantifiers` --semantically_similar_to--> `JavaRegexCheck`  [INFERRED] [semantically similar]
  docs/CORE_REFERENCE.md → csharp/ParserCore/JavaRegexCheck.cs
- `In-app AI features (draft parser, explain diagnostic, suggest mappings)` --references--> `EventFieldCatalog`  [INFERRED]
  docs/AI_LLM_integration.md → csharp/ParserCore/EventFieldCatalog.cs
- `SNMP trap parser family` --references--> `SnmpTrapParserEvaluator`  [INFERRED]
  CHANGELOG.md → csharp/ParserCore/SnmpTrapParser.cs
- `Category dictionary (categories.json)` --references--> `CategoryCatalog`  [INFERRED]
  docs/CATEGORY_MAPS.md → csharp/ParserCore/CategoryMap.cs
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

## Communities (101 total, 28 thin omitted)

### Community 0 - "MainWindow"
Cohesion: 0.08
Nodes (11): RegexGroupRegion, MainWindow, PropertiesType, CommandsOverflow, CurrentJsonEvent, CurrentStructuredEvent, IsDirty, IsJsonMode (+3 more)

### Community 1 - "Field Catalog & Regex Presets"
Cohesion: 0.06
Nodes (18): Event field before/after history, EventFieldCatalog, BuiltIn, Path, SavedCatalog, EventFieldDefinition, EventFieldRow, Changes (+10 more)

### Community 2 - "Appearance & Fonts"
Cohesion: 0.08
Nodes (12): Appearance, Current, SettingsPath, AppearanceSettings, ThemeChoice, Dark, Light, System (+4 more)

### Community 4 - "WinForms MainForm"
Cohesion: 0.08
Nodes (14): PaneLayout, SettingsPath, MainForm, WorkingFieldName, Family, IsRegex, MessageMatchesFile, MessageSourceName (+6 more)

### Community 5 - "Event Expressions & Operations"
Cohesion: 0.09
Nodes (7): Approximated operations with Diagnostics notes (__getDeviceDirection, __getNormalizedOS, __getTimeZone), CEF standard date formats (Appendix A), Connector operations (__ functions, 72 added in 2.8.8), EventExpressions, GuideOperationNames, NoteScope, JavaRegexCompat

### Community 7 - "PropertiesDocument.PropertiesDocument"
Cohesion: 0.20
Nodes (3): ParserProposal, StructuredParserHelpers, StructuredTokenDefinition

### Community 8 - "Core Test Suite"
Cohesion: 0.06
Nodes (12): CoreRegressionTests, Names, UiRegressionTests, ConnectorParserStudio.Tests, ParserCore.Tests, CoreSuite, Cases, CoreTestCase (+4 more)

### Community 9 - "Syntax Colorizers"
Cohesion: 0.12
Nodes (7): HeadingColorizer, HeadingLines, MessageMatchesFile, SyntaxColorizer, Enabled, CaptureHighlighter, Spans

### Community 10 - "ConfigurationDiagnostics.Check"
Cohesion: 0.06
Nodes (29): DelimitedParserEvaluator, Delimiter, Source, Tokens, JsonEvaluationResult, KeyValueParserEvaluator, KeyDelimiter, KeyValueDelimiter (+21 more)

### Community 11 - "Checks.Run"
Cohesion: 0.07
Nodes (18): AdvancedDialog, EventFieldPicker, FieldCatalogDialog, HelpDialog, TopicItem, JavaRegexDialog, ReportText, JsonTokensDialog (+10 more)

### Community 12 - "WinForms Theme"
Cohesion: 0.06
Nodes (27): Program, Theme, Background, Current, ErrorInk, GridHeaderFont, HeaderFont, HeaderTag (+19 more)

### Community 13 - "Dialog Builders (Ui)"
Cohesion: 0.21
Nodes (5): JsonTokenDefinition, TokenFormats, Symbols, Types, FormatDialog

### Community 15 - "SubmessageDialog"
Cohesion: 0.11
Nodes (11): SubmessageConfiguration, BodyToken, IdToken, Messages, Trim, SubmessageDefinition, MessageId, Options (+3 more)

### Community 16 - "CI Workflow"
Cohesion: 0.06
Nodes (35): env, name, runs-on, steps, strategy, DOTNET_CLI_TELEMETRY_OPTOUT, DOTNET_NOLOGO, PARSER_SCREENSHOTS (+27 more)

### Community 17 - "Coverage & Token Limits"
Cohesion: 0.09
Nodes (14): 4,000-character String token limit (ArcSight ESM/Logger), EventNameCheck, ParserCoverage, AdditionalDataKeys, AverageAdditionalData, DeclaredTokens, NameRepeatEvents, NameRepeats (+6 more)

### Community 18 - "PropertiesDocument"
Cohesion: 0.13
Nodes (5): JsonTokenGenerator, PropertiesDocument, Source, Values, WorkingSetting

### Community 20 - "Event Pipeline Session"
Cohesion: 0.16
Nodes (11): EventPipelineSession, Family, HasExtraEvents, TokenNames, TokenTypes, EventPreview, EventWrite, MapDependency (+3 more)

### Community 21 - "ParserDesigner"
Cohesion: 0.08
Nodes (8): ParserDesigner, AdvancedDialog, ResultSource, HelpTopic, HelpTopics, ParserSourceDialog, ResultSource, Help topic style rules (headings, short paragraphs, lists)

### Community 22 - "JSON Parser Evaluator"
Cohesion: 0.11
Nodes (12): JsonParserEvaluator, DependencyRoot, ParserFolder, SubParseTokens, JsonEventResult, EventJson, FormatWarnings, JsonLeaf (+4 more)

### Community 23 - "Theme Color Table"
Cohesion: 0.06
Nodes (30): ColorTable, ButtonPressedGradientBegin, ButtonPressedGradientEnd, ButtonPressedGradientMiddle, ButtonSelectedGradientBegin, ButtonSelectedGradientEnd, ButtonSelectedGradientMiddle, ButtonSelectedHighlight (+22 more)

### Community 24 - "XmlParserEvaluator"
Cohesion: 0.14
Nodes (9): Source, Tokens, TriggerLocation, UsesNodePaths, Warnings, XmlParserEvaluator, ExtraEvents, Hops (+1 more)

### Community 25 - "XQuery Context"
Cohesion: 0.10
Nodes (12): XQueryContext, Function, ArgTypes, Maxargs, Minargs, ReturnType, Variable, IsLocal (+4 more)

### Community 26 - "User Guide Workbench"
Cohesion: 0.17
Nodes (19): User guide — Connector Parser Studio, Capture highlighting (click group / click value), Cross-platform guide (CROSS_PLATFORM.md), Cross-platform workbench: editors, files and layout, Debug table (Match, Group, Capture, Success, Position, Length, Value), Diagnostics line navigation to configuration, F1 contextual offline help, Find/Replace and editor context menu (+11 more)

### Community 27 - "Category Maps"
Cohesion: 0.15
Nodes (9): CategoryCatalog, Defaults, CategoryValue, CategoryCatalogDialog, Item, CategoryMapDialog, CategoryValueItem, DraftDirty (+1 more)

### Community 28 - "WinForms Batch Form"
Cohesion: 0.17
Nodes (4): BatchForm, ConfigurationSource, NativePoint, TokenColors

### Community 29 - "Appearance Dialog"
Cohesion: 0.16
Nodes (9): Appearance, SettingsPath, AppearanceSettings, ThemeChoice, Dark, Light, System, AppearanceDialog (+1 more)

### Community 30 - "Parser Formats Docs"
Cohesion: 0.07
Nodes (29): Parser formats and extra processors (PARSER_FORMATS.md), Database parsers (offline sample rows, SELECT-list tokens, _DB_* values), Delimited parsers, Dependency root, Extra processors chaining (extraprocessor[n].*), Parser family detection (ParserInspection.Inspect), JSON parsers (trigger.node.location, token[n].location), JSON token formats (__uri, __collection, __subParse) (+21 more)

### Community 31 - "Edit History & Undo"
Cohesion: 0.13
Nodes (4): EditHistory, Change, UndoRichTextBox, UndoTextBox

### Community 33 - "Projects & Solution"
Cohesion: 0.13
Nodes (14): ConnectorParserStudio.Tests, Microsoft.NET.Sdk, Microsoft.NET.Sdk, Microsoft.NET.Sdk, Microsoft.NET.Sdk, Microsoft.NET.Sdk, net10.0-windows, Microsoft.NET.Sdk (+6 more)

### Community 35 - "WinForms Editor Tools"
Cohesion: 0.31
Nodes (3): WinForms edition parity with cross-platform edition, EditorTools, FindReplaceForm

### Community 36 - "Event Preview Dialog"
Cohesion: 0.14
Nodes (6): Target-version schema profiles (CE 24.3 built in), ExpectedEventSuite, EventPreviewDialog, HistoryText, SelectedProfile, VisibleRows

### Community 37 - "Map File Processor"
Cohesion: 0.18
Nodes (9): MapFileProcessor, CompiledMap, Getter, GetterKind, Exact, Range, Regex, Setter (+1 more)

### Community 38 - "Schema Profiles"
Cohesion: 0.19
Nodes (7): SchemaProfile, SchemaProfileStore, Documented, Path, SavedProfiles, SchemaProfilesDialog, Selected

### Community 39 - "XmlNodePath"
Cohesion: 0.06
Nodes (24): XmlNodePath, AttributeStep, ChildStep, Filter, FilterKind, Equal, Exists, In (+16 more)

### Community 40 - "Submessages Dialog"
Cohesion: 0.14
Nodes (5): SubmessagesDialog, CaptureItem, Node, OthersCollapsed, SidebarBadges

### Community 41 - "PropertiesDocument.Get"
Cohesion: 0.17
Nodes (6): ConfigurationDiagnostics, DatabaseParserEvaluator, ImplicitColumns, Query, Source, Tokens

### Community 42 - "EventMapping"
Cohesion: 0.16
Nodes (6): Event-consumer reserved fields warning, Unknown event field suggestions (legacy names, near misses), EventAssignment, EventMapping, Fields, EventPipeline

### Community 43 - "Instrumenter"
Cohesion: 0.08
Nodes (18): PropertyLayout, Position, TextSpan, ElementDebugResult, Summary, RegexElement, RegexElementDebugger, Instrumenter (+10 more)

### Community 44 - "EditorSyntax.Properties"
Cohesion: 0.16
Nodes (9): EditorSyntax, SyntaxKind, CharacterClass, Comment, Escape, Group, Operator, Quantifier (+1 more)

### Community 45 - "BatchWindow"
Cohesion: 0.22
Nodes (4): BatchWindow, ConfigurationSource, LogRow, MappingSummary

### Community 46 - "Java Regex Check"
Cohesion: 0.20
Nodes (3): Java regex check: Java-only syntax translation and octal/case differences, JavaRegexCheck, JavaRegexCompat.RewritePossessiveQuantifiers

### Community 48 - "Submessages: multiple log variants"
Cohesion: 0.29
Nodes (7): Message ID routing and default for unknown IDs, Submessage route marks (route / won / tried), Submessage pattern properties (regex, fields, types, formats, mappings, extramappings), Submessages: multiple log variants, Regex-only classification via single default definition with ordered patterns, windows-netft-pattern-routing example parser and log, Windows NetFt: selecting submessage patterns

### Community 50 - "Ubuntu Screenshots"
Cohesion: 0.15
Nodes (17): Coverage and Assumptions Pane, Generated Default Submessage with Ordered Alternative Patterns, Parser Suggestion Dialog (Ubuntu screenshot), Proposed .properties Pane, Sample Logs Input (2-200 lines), Test/Debug F5, Element stepping, Regex<->Configuration sync, Parser Studio Main Window (Cross-platform workbench), Partial Match Diagnostic (regex boundary) (+9 more)

### Community 51 - "Architecture & README"
Cohesion: 0.22
Nodes (11): CHANGELOG, 2.0.0 native Avalonia desktop edition, 2.8.6 Independent edition (Connector Parser Studio name), AI evaluation set (invented samples + expected events), README: Connector Parser Studio, Build and run (dotnet restore/build/run), Bundled Selawik and Cascadia Mono fonts, Connector Parser Studio (+3 more)

### Community 52 - "BatchWindow.DetailAsync"
Cohesion: 0.17
Nodes (6): ParserCapture, RegexGroupMap, BatchHighlighting, CaptureItem, Highlight, Highlighting and undo (EditHistory diffs)

### Community 53 - "EventMappingDialog.EventMappingDialog"
Cohesion: 0.19
Nodes (4): StructuredDebug, EventMappingDialog, ResultSource, ListCopy

### Community 54 - "Python Tooling Scripts"
Cohesion: 0.21
Nodes (3): main(), norm(), stem()

### Community 56 - "ParserEvaluator"
Cohesion: 0.23
Nodes (5): ParserEvaluator, Source, TokenDefinition, TokenGenerator, MainForm session data flow diagram

### Community 57 - "Recent Files"
Cohesion: 0.22
Nodes (6): RecentFiles, SettingsPath, RecentKind, Message, Parser, UserData

### Community 58 - "Properties Includes"
Cohesion: 0.22
Nodes (6): Chained and conditional extra processors, Include-only subparsers family detection (NT event log), _include_ directive (= and space forms), Dependency resolution from connector parser root, PropertyBlock, PropertiesIncludes

### Community 59 - "Architecture"
Cohesion: 0.11
Nodes (15): Font selection and editor zoom, Optional code knowledge graph for contributors (graphify-out), JSON token formats (__uri, __collection, __subParse), Release 2.8.8, SNMP trap parser family, Token-less database parsers (implicit SELECT columns), XML node paths and unique.element.path, XQuery parser preview (trigger.node.expression, hop.node, extraevent) (+7 more)

### Community 60 - "IReadOnlyList"
Cohesion: 0.11
Nodes (7): EventCaseResult, LogEntry, LogFile, SnmpTrap, TrapType, SnmpVarBind, StructuredLeaf

### Community 63 - "Main Window Screenshots"
Cohesion: 0.18
Nodes (13): Capture Navigation (Test/Debug F5, Stop, Previous capture, Next capture), Help Status Bar (hover for field descriptions, F1 explains active field), Icon Command Toolbar (Open, Save, Load message, Suggest parser, Tokens, Submessages, Event mapping, Severity/processors, Test log file, Event preview/tests, Help), Regex Debug Controls (Test/Debug F5, Regex presets, Group selection, Previous/Next element, Stop, Write/Load regex to configuration), Result Tabs (Configuration .properties, Regex elements, Regex captures, Diagnostics), Parser Studio Cross-Platform UI (compact width, icon buttons), WinForms Menu Bar (File, Parser, Testing, Save, Test logs), Parser Studio Windows (WinForms) UI - ArcSight Parser Designer C# (+5 more)

### Community 66 - "CategoryMap"
Cohesion: 0.05
Nodes (35): Bundled Selawik and Cascadia Mono fonts (SIL OFL 1.1), Linux launcher connector-parser-studio.sh, WSL display scale matching, CategoryMap, Rows, WslDisplayScale, Category dictionary (categories.json), Category maps and editable vocabulary (+27 more)

### Community 67 - "Format builder (Java date/time and RegexToken formats)"
Cohesion: 0.22
Nodes (10): .NET vs Java regex engine differences, Format builder (Java date/time and RegexToken formats), __ operations / expressions (Appendix A), Preview limits (250,000 chars, 16,000 regex chars, 1,000 matches, 5,000 captures), Preview scope and connector validation, RegexToken substitution (s/pattern/replacement/), __stringConstant operation, Token types (String, Integer, Long, Double, IPAddress, IPv6Address, MacAddress, Date, Time, TimeStamp, RegexToken) (+2 more)

### Community 68 - "CEF Events"
Cohesion: 0.23
Nodes (4): CEF events input preview (Testing -> CEF events), CefEvents, EventExpressions.CollectNotes, EventExpressions (allowlisted evaluator)

### Community 69 - "Event mapping and operations"
Cohesion: 0.19
Nodes (12): Additional data (additionaldata.name), Batch run hints (unfilled tokens, additionaldata counts, over-limit tokens, event.name values), 4,000-character String limit for ArcSight ESM/Logger, Event mapping and operations, Event field catalog, FlexConn_DevGuide.pdf (connector reference guide), Getting started: from log to event, Mapping checks and diagnostics warnings (+4 more)

### Community 71 - "ParserEvaluator.cs"
Cohesion: 0.15
Nodes (7): ParseState, Error, MainMismatch, Matched, NoSubmessage, SubmessageMismatch, PatternAttempt

### Community 72 - "Form"
Cohesion: 0.10
Nodes (14): HelpUi, State, HelpWindow, TokenDialog, ResultSource, TokenFormatDialog, ResultFormat, Apply writes regex, removes unused tokens, keeps mapping/submessage names (+6 more)

### Community 73 - "Submessage & Token Screenshots"
Cohesion: 0.20
Nodes (11): Definitions & Pattern Order Tree, Message ID Input Preview (LOGIN), Regex Element Stepper (Previous/Next element, Elements tab), Submessage Editor Dialog (compact, icon buttons), Fields / Types Tab (event.sourceUserName, event.deviceAction), Partial Match Diagnostic (SubmessageMismatch, regex boundary), Submessage Editor on Ubuntu showing PARTIAL match, Capturing Group to Token Mapping (+3 more)

### Community 75 - "Cross-Platform Publishing"
Cohesion: 0.13
Nodes (18): Message click selects token/capture row, MainWindow, Cross-platform desktop edition (CROSS_PLATFORM.md), Build from source (.NET 10 SDK, ConnectorParserStudio.slnx), Cross-platform code map, SHA256SUMS.txt distribution checksums, Publishing (package-cross-platform.ps1, make-archives.cs, SHA256SUMS), Cross-platform verification scripts and UI regression (+10 more)

### Community 76 - "Java Regex Reports"
Cohesion: 0.22
Nodes (5): JavaRegexFinding, JavaRegexReport, HasDifferences, JavaRegexSample, Differs

### Community 77 - "Category & Mapping Screenshots"
Cohesion: 0.22
Nodes (10): Categorizer Deploy Path (user/agent/aup/acp/categorizer/current/), Category Dictionary, Category Fields (Object/Behavior/Technique/DeviceGroup/Significance/Outcome), Category Maps Editor Screenshot (Ubuntu), Native Categorizer (vendor/product CSV), Event Mapping Editor with Message Snippets Screenshot (Ubuntu), Manage Fields (event field catalog), Message Snippet Preview (+2 more)

### Community 78 - "Log file testing and debugging (Test log file)"
Cohesion: 0.29
Nodes (7): Category maps (event-class-ID CSV mappings), docs/CATEGORY_MAPS.md, Event mapping editor, Log file testing and debugging (Test log file), Result colors (green/red/orange), Test result categories (Match, Main regex mismatch, Missing submessage, Submessage mismatch, Error/timeout, Not tested), Clear status badges (suggested, not implemented)

### Community 79 - "Parser Suggester"
Cohesion: 0.39
Nodes (3): ParserSuggester, Part, Shape

### Community 80 - "Visual Design"
Cohesion: 0.22
Nodes (9): Visual design (VISUAL_DESIGN.md), Application mark (brackets + log lines app-icon), Grouped main actions toolbar (File/Parser/Testing, overflow More…), Resizable, remembered panes (2.8.8), Route badges in submessage sidebar (2.8.8), Structured event preview (field table, before/after history), Theme and fonts (Appearance.cs theme resources), Native UI regression suite (min-size windows, icon coverage) (+1 more)

### Community 83 - "AI/LLM Integration Plan"
Cohesion: 0.24
Nodes (7): AI / LLM integration plan, cps command-line tool (inspect/preview/check/batch), In-app AI features (draft parser, explain diagnostic, suggest mappings), MCP server over ParserCore, Stable versioned JSON output, SchemaProfiles / SchemaValidator, EventMapping.SuggestField

### Community 85 - "Extra processors: downstream parsers"
Cohesion: 0.40
Nodes (6): CEF events reader, event.name repeats variable value hint (CEF naming), Event preview / tests, Extra processor parameters (filename, field, flexagent, condition*, casesensitive...), Extra processors: downstream parsers, Schema profile checks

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

### Community 101 - "App Icon"
Cohesion: 0.67
Nodes (4): App Icon (PNG), App Icon (SVG source), Bracketed Lines Icon Motif, Icon Palette (#17324d navy, #55d6be teal, #ffcf70 amber)

## Knowledge Gaps
- **319 isolated node(s):** `Values`, `Source`, `MessageId`, `Options`, `Patterns` (+314 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 493 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **28 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `PropertiesDocument` connect `PropertiesDocument` to `CoreSuite.RegisterStructuredParsers`, `WinForms MainForm`, `PropertiesDocument.PropertiesDocument`, `ConfigurationDiagnostics.Check`, `Checks.Run`, `Dialog Builders (Ui)`, `SubmessageDialog`, `UI Test Program`, `Event Pipeline Session`, `JSON Parser Evaluator`, `XmlParserEvaluator`, `Task`, `Map File Processor`, `PropertiesDocument.Get`, `EventMapping`, `Instrumenter`, `Capture Highlighting`, `BatchWindow.DetailAsync`, `CoreSuite.RegisterPipeline`, `ParserEvaluator`, `IReadOnlyList`, `ParserCore`, `ParserInspection`?**
  _High betweenness centrality (0.084) - this node is a cross-community bridge._
- **Are the 81 inferred relationships involving `PropertiesDocument` (e.g. with `AdvancedConfiguration.Apply()` and `CategoryMap.ApplyNative()`) actually correct?**
  _`PropertiesDocument` has 81 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Values`, `Source`, `MessageId` to the rest of the system?**
  _319 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `MainWindow` be split into smaller, more focused modules?**
  _Cohesion score 0.07575757575757576 - nodes in this community are weakly interconnected._
- **Why does `XmlParserEvaluator` connect `XmlParserEvaluator` to `ParserCore`, `CoreSuite.RegisterStructuredParsers`, `XmlParserEvaluator.Evaluate`, `PropertiesDocument.PropertiesDocument`, `XmlNodePath`, `PropertiesDocument.Get`, `ConfigurationDiagnostics.Check`, `BatchWindow`, `Dialog Builders (Ui)`, `XQueryExtraEvent`, `PropertiesDocument`, `Event Pipeline Session`, `XQuery Context`, `IReadOnlyList`?**
  _High betweenness centrality (0.061) - this node is a cross-community bridge._
- **Are the 3 inferred relationships involving `MainForm` (e.g. with `Program.Main()` and `Program.CheckAppearanceAndEditorTools()`) actually correct?**
  _`MainForm` has 3 INFERRED edges - model-reasoned connections that need verification._
- **Should `Field Catalog & Regex Presets` be split into smaller, more focused modules?**
  _Cohesion score 0.06440677966101695 - nodes in this community are weakly interconnected._