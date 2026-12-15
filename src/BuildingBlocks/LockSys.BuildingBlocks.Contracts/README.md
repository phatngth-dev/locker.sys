# LockSys.BuildingBlocks.Contracts

Shared contract primitives for every module, surface, and host: the event envelope, aggregate reference, and dedup identity concepts (`eventId`, `commandId`, `correlationId`), plus the tenant scope key carried by every CMD, QRY, and EVT payload.

Status: Proposed scaffold. `EventEnvelope` / `AggregateReference` records mirror `contracts/events/event-envelope.schema.json`.

Concepts and verified sources: see `docs/architecture/building-blocks.md` (section 1).
