# ADR-I-002: Monorepo Layout

Status: Proposed. Evidence status: Proposed. Date: 2026-12-15.

## Context

LockSys is a modular monolith with 15 domain modules, two device adapters, multiple surfaces, shared contracts, a simulator, and cross-cutting guidance. Contract changes, row-level-security migrations, and module boundary checks must land together. The lockerhub architecture records modular monolith and CQRS vertical slices (ADR-003 and ADR-019), with service extraction criteria in ADR-025.

## Decision

Use one git repository with one .NET solution (`LockerSys.slnx`) and one pnpm workspace for TypeScript packages. Represent each module as its own implementation project plus `.Contracts` project. Put MOD-02 and MOD-04 device adapter code in separate `.Device` projects. Do not use git submodules.

No service extraction happens in this scaffold. Revisit repository or process boundaries only when the lockerhub ADR-025 evaluation records an extraction decision.

## Options considered

| Option | Trade-off | Outcome |
|---|---|---|
| Single monorepo with project-per-module boundaries | Atomic contract and schema changes, solution-wide boundary tests, one CI graph. Larger repository and build graph. | Chosen |
| Multiple repositories or submodules | Independent release cadence, but cross-repo changes for one requirement, version skew, and broken architecture scans. | Rejected for v1 |
| One .NET project with folders per module | Low ceremony, weakest build-level boundary enforcement. | Rejected |

## Consequences

- `tests/Architecture.Tests` can scan every module and surface project reference in one run.
- `contracts/` and module contract projects change in the same pull request.
- Solution build time grows with project count; filters keep per-area iteration fast.
- Extraction under ADR-025 must preserve RUL-01 to RUL-18 and replace in-process contracts with explicit network contracts.

## Related records

- `docs/architecture/project-structure.md`
- `docs/architecture/dependency-rules.md`
- `docs/guides/local-development.md`
