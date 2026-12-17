# AI / LLM integration — plan for future development

Status: **not started** (assessed 2026-12-14, version 2.8.8).

## Current state

Connector Parser Studio has no AI or LLM integration. It makes no model calls, has
no MCP server and no command-line mode: both editions start the GUI only.

The codebase is still well placed for it. `ParserCore` is a separate library with no
UI dependency, and it already does the deterministic work an AI assistant needs
checked:

- parser inspection and family detection (`ParserInspection`);
- event preview (`EventPipelineSession`, `EventPipeline.Evaluate`);
- configuration checks (`ConfigurationDiagnostics`);
- the Java regex check (`JavaRegexCheck`);
- field suggestions (`EventMapping.SuggestField`);
- batch testing.

Its diagnostics tell apart real errors (the event is incomplete), approximations
(results that depend on connector data) and notes.

## Guiding principle

**The model drafts and ParserCore checks.** Each parser or mapping a model writes
goes through the local preview and checks before anyone relies on it. The model
never has the final say on whether a parser is correct.

## What it requires, in order

### 1. A machine interface to ParserCore (needed first)

- **Command-line tool**, for example:
  - `cps inspect <parser>`
  - `cps preview <parser> <sample> [--root <dir>]`
  - `cps check <parser>`
  - `cps batch <parser> <log-file>`

  Each command returns JSON with the fields, diagnostics, whether the event is
  complete, and the trace.
- **MCP server**, as an alternative or in addition. It offers the same functions as
  tools, so Claude Code, Claude Desktop and other agents can call them directly.
  This is the most useful option and the smallest step from the current code.
- **Stable JSON output.** `EventPreview`, the diagnostics and `EventWrite` (the
  trace) are C# records today. They need a fixed, versioned JSON format: a
  serializer plus a published schema.

Estimate: a few days. Most of the logic already exists; the work is wiring and
serialization.

### 2. Context the model needs

Short reference text, built from the project's own documentation:

- supported operations, including the approximated and not-implemented lists
  (`EVENT_PIPELINE.md`);
- token types and formats, including the JSON formats (`PARSER_FORMATS.md`);
- the event field catalog (`EVENT_FIELD_CATALOG.md`);
- the parser families and their properties.

**Licensing constraint:** follow the open-source rule. No OpenText guide text,
shipped parsers or vendor samples go into prompts, reference text or examples that
ship with the project. Examples must be invented: fictional vendors, documentation
IP ranges (192.0.2.0/24, 198.51.100.0/24, 203.0.113.0/24), enterprise OID 32473.

### 3. AI features in the app (optional)

- **Draft parser from sample:** the model proposes a parser, and the preview and
  checks run on it automatically.
- **Explain this diagnostic:** a plain-language explanation and a suggested fix.
- **Suggest mappings** for unmapped tokens, checked against the field catalog.
- **Settings:** provider, model and API key. Keys are stored in the OS credential
  store, never in `.properties` files or settings files.
- **Privacy:** an explicit opt-in before any log data leaves the machine. Logs often
  contain IP addresses, user names and hostnames, so offer masking and a
  local-model option.

### 4. Supporting work

- **Evaluation set:** invented samples paired with expected events, to measure how
  good AI-drafted parsers are over time (the existing expected-event JSON format can
  be reused).
- **Documentation:** a privacy and data-flow note, a CHANGELOG entry, and help and
  user guide topics for the new features.

## Recommended first step

Build the MCP server over `ParserCore` together with the versioned JSON output. Any
AI client can use it from day one, and the same JSON output serves the command-line
tool and the in-app features later.
