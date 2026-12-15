# MOD-14 Integrations

- Module ID: MOD-14
- Tier: Support
- FR range: FR-079 to FR-084
- Status: Proposed scaffold
- Implementation project: `src/Modules/LockSys.Modules.Integrations/`
- Contracts project: `src/Modules/LockSys.Modules.Integrations.Contracts/`
- Lockerhub reference: module document `docs/05-projects/locksys/modules/` in lockerhub (cite by module name, not copied here)

## Project anatomy

- `Contracts/` (separate `.Contracts` project): CMD, QRY, and EVT records plus read contracts.
- `Domain/`: aggregates, value objects, invariants, state machines.
- `Features/`: one folder per vertical slice.
- `Persistence/`: module-owned DbContext, configurations, projections.
- `Events/`: domain event handlers with inbox dedup.
- `ModuleRegistration.cs`: dependency injection entry point.

## Rules

- One writer per aggregate table, schema owned by this module.
- Tenant scope key on every aggregate table; PostgreSQL RLS enforced.
- Cross-module calls use contracts only; no foreign aggregate navigation.
- Status labels follow the lockerhub evidence vocabulary.
