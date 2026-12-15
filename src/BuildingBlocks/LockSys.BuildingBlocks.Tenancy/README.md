# LockSys.BuildingBlocks.Tenancy

Tenant resolution and scope concepts: `TenantScope`, `ITenantContext`, and the PostgreSQL row-level-security session setting (`app.tenant_id`) that persistence adapters apply per connection. Entry order is authentication, then tenant resolution, then the handler body (RUL-02); RLS policies are hand-written migration SQL because the Npgsql EF provider generates no policy DDL.

Status: Proposed scaffold.

Concepts and verified sources: see `docs/architecture/building-blocks.md` (section 2).
