# LockSys Contracts

This directory holds canonical interface schemas copied or derived from the lockerhub documentation set. The lockerhub documentation remains the source of truth for contract content and status. Every contract here carries status Proposed until the API, event, and device contracts are approved.

## Files

| Path | Content | Provenance |
|---|---|---|
| `events/event-envelope.schema.json` | Shared event envelope for EVT-01 to EVT-12 and EVT-013 to EVT-018 | Copied verbatim from the lockerhub event catalog at commit `2cb22ae` on 2026-12-15 |
| `openapi/partner-api.yaml` | Partner API OpenAPI 3.1 contract | Copied verbatim from the lockerhub partner API contract at commit `2cb22ae` on 2026-12-15 |
| `mqtt/topics.md` | Canonical MQTT topic tree and payload family map | Derived from the lockerhub device protocol and event catalog |
| `mqtt/command.schema.json` | Device command payload | Derived from the lockerhub device protocol |
| `mqtt/ack.schema.json` | Device acknowledgement and rejection payload | Derived from the lockerhub device protocol |
| `mqtt/door-report.schema.json` | Door and latch report payload | Derived from the lockerhub device protocol |
| `mqtt/occupancy-report.schema.json` | Occupancy report payload | Derived from the lockerhub device protocol |
| `mqtt/heartbeat.schema.json` | Controller heartbeat payload | Derived from the lockerhub device protocol |
| `mqtt/firmware-report.schema.json` | Firmware report payload | Derived from the lockerhub device protocol |
| `mqtt/alert.schema.json` | Tamper and alert payload | Derived from the lockerhub device protocol |
| `mqtt/status.schema.json` | Retained connectivity and firmware status payload | Derived from the lockerhub device protocol |

## Rules

- The canonical MQTT topic tree is `locksys/{tenantId}/{facilityId}/{lockerId}/{telemetry|state|command|ack}`. The device-keyed `locksys/v1/...` tree is a recorded rejected alternative and is not implemented.
- Payload evolution is additive inside one `schemaVersion`. Breaking changes bump `schemaVersion` and follow the lockerhub schema evolution rules.
- Contract copies are compared against recorded baseline hashes in CI. Any divergence requires an update pull request that cites the lockerhub change.
- Contract tests live in `tests/Contract.Tests/`.
