# Event field catalog

Event mapping's **Field catalog** displays the field name, type and documented
length. Selecting an entry shows its numeric range or other restrictions,
documentation source/version and whether it is a local definition. You can also
type a field key directly to see its metadata.

The bundled metadata follows the **connector Developer's Guide
CE 24.3 (July 2024), pages 184–189**, checked on 2026-10-20:
[official PDF](https://www.microfocus.com/documentation/arcsight/arcsight-smartconnectors-25.1/pdfdoc/flexconn_devguide/flexconn_devguide.pdf).
The download is hosted under connector software 25.1; the document itself identifies
its version as CE 24.3.

The catalog is also checked against **the public event format reference,
Version 27** (connector software 24.2, April 2024), event extension dictionary:

- Producer fields the connector parser table omits are included: `agentSeverity`,
  `eventOutcome` (63), `reason`, `deviceDirection` (0 = inbound, 1 = outbound),
  `deviceProcessId`, `sourceProcessId`, `destinationProcessId`, and
  `deviceCustomFloatingPoint1`–`4` (Double) with their labels.
- `deviceInboundInterface` and `deviceOutboundInterface` use the event format length 128;
  the connector parser CE 24.3 table prints 15.
- URI fields use the event format length 2048.
- Fields the standard reserves for event consumers (`agent*` except
  `agentSeverity`, `customer*`, zone URIs, external IDs and keys, geo-location,
  `eventId`) carry that note. Event mapping and the schema check warn when a parser
  sets one. `rawEvent` is also a consumer field in the standard, but the connector
  parser guide lets a parser assign it when `PreserveRawEvent=No`, so it is not flagged.
- `parserVersion` (String, 8) and `parserIdentifier` (String, 36) identify the parser
  file that processed the event. The standard lists them with the consumer fields, but
  the parser files are part of the connector and every shipped parser sets both, so the
  catalog defines them as ordinary fields without the consumer note.
- A field the catalog or profile does not define is still a warning. When it is an older
  name that shipped parsers still use, the message names the documented field to prefer
  (`targetAddress`, `targetPort`, `targetHostName`, `targetUserId` … → `destination…`;
  `customString1`–`6` → `deviceCustomString1`–`6`; `customNumber1`–`3` →
  `deviceCustomNumber1`–`3`; `eventName` → `name`; `eventCategory` →
  `deviceEventCategory`; `protocol` → `transportProtocol`; and a few others). The pairs
  come from the shipped parsers setting one name or the other, never both; names without
  a clear equivalent, such as `detectTime`, get no suggestion. A likely misspelling
  suggests the nearest field (`deviceCusomString6` → `deviceCustomString6`).

`additionaldata.*` names are checked against the event format custom extension guidelines:
one alphanumeric word (preferably `VendorProductKeyName`) and not a dictionary
name, either full (`sourceUserName`) or short (`suser`). Event mapping also notes
that such values arrive as Additional Data, which downstream consumers keep but do not
offer to reports or correlation.

Lengths and ranges are reference information, not automatic truncation or value
conversion. `n/a` is distinct from a missing length specification. The source
table does not define a universal byte/character counting rule, so the UI labels
the value as “Documented length”. Deployment behavior depends on the target
connector and destination. The guide's ambiguous `bytesOut` upper bound is
explicitly identified rather than silently corrected. Custom strings 1–6 use
the 4000 length documented in CE 24.3; their label fields use 1023.
Independently of these field lengths, extracted String token values are checked
against the 4,000-character limit of the ESM and Logger destinations (see
[Event preview](EVENT_PIPELINE.md#modeled-stages)).

Choose **Manage fields…** to:

- Add a field with **New field** and **Save definition**.
- Edit a built-in entry, saving a local override.
- Define a type name, length, range/limitations and documentation reference.
- Remove a custom entry, or restore a built-in with **Remove override / custom field**.

Field keys use `event.fieldName` syntax. Existing keys are read-only in the
manager; create another entry to use another key. Type names remain editable so
future vendor types can be described. Save before changing selection or closing:
unsaved form edits are discarded. Catalog edits save immediately and independently
of applying/cancelling the parser mapping dialog. Existing assignments are never
deleted by removing catalog metadata.

Local definitions are saved in `ConnectorParserStudio/event-fields.json` under
the user's local application-data directory (typically `%LOCALAPPDATA%` on
Windows or `~/.local/share` on Linux). The manager shows the exact path.
Only overrides and additions are persisted; vendor defaults remain recoverable.
The file survives application upgrades and can be backed up separately. Invalid
files are reported without being silently overwritten. No network request occurs
when loading or editing the catalog.

The mapping dialog's advisory token-type checks use the effective local catalog.
Defining metadata does **not** extend the connector event schema, implement a new
converter, or prove the target connector accepts that field. Configure supported
custom/additional-data facilities in the target product as appropriate. Unknown
fields can still be written as mappings, with advisory diagnostics.
