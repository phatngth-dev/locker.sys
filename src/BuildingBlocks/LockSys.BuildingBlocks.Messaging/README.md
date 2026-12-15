# LockSys.BuildingBlocks.Messaging

Internal-leg messaging concepts: durable outbox/inbox handling, named CMD/QRY/EVT contracts, and dedup on `eventId` / `commandId` / provider reference before any side effect (RUL-16). The device leg (MQTT) stays in the MOD-02/MOD-04 `.Device` projects only. MediatR 15 versus WolverineFx 7.1.1 remains an open licensing decision; production code references neither yet.

Status: Proposed scaffold.

Concepts and verified sources: see `docs/architecture/building-blocks.md` (section 4).
