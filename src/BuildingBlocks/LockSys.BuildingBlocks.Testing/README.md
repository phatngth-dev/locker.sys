# LockSys.BuildingBlocks.Testing

Shared test fixtures and builders for module and integration tests: tenant-context and envelope factories, plus Testcontainers PostgreSQL wiring (4.17.0 baseline) for L2 suites. Time flows through `TimeProvider`; tests never sleep-loop. Surfaces must never reference this project (architecture test enforced).

Status: Proposed scaffold.

Concepts and verified sources: see `docs/architecture/building-blocks.md` (section 6).
