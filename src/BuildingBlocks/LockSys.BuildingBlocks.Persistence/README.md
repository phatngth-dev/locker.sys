# LockSys.BuildingBlocks.Persistence

EF Core conventions for module-owned persistence: EF Core 10.0.16 with Npgsql 10.0.4 (central package management), one DbContext and schema per module, one writer per aggregate table (RUL-06), hand-written RLS policy SQL inside migrations, and one local transaction per aggregate root (RUL-15). Migrations run through `tools/DbMigrator`.

Status: Proposed scaffold.

Concepts and verified sources: see `docs/architecture/building-blocks.md` (section 5).
