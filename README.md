# locker.sys

Implementation repository for LockSys, the multi-tenant locker management platform specified by the lockerhub documentation set.

Status: scaffold. No product feature is implemented. Every design and technology claim is Proposed until a recorded decision and test evidence exist.

## Repository map

| Path | Contents |
|---|---|
| `src/` | .NET 10 modular monolith: BuildingBlocks, 15 module projects plus 2 device adapter projects, 5 surface projects, 3 hosts, Aspire AppHost, ServiceDefaults |
| `apps/` | Frontend surfaces: Angular backoffice + PWA (Material 3), Uno Platform kiosk (Fluent 2), mobile stubs gated by contradiction C-07 |
| `packages/` | Shared TypeScript packages: generated API client, design tokens, tsconfig, eslint config |
| `cli/` | `lockerhub` operator CLI |
| `contracts/` | Canonical event envelope, OpenAPI spec, and MQTT payload schemas |
| `tools/` | LockerSim device simulator, simctl control CLI, virtual estate seed, migration wrapper |
| `tests/` | Architecture, unit, contract (L1), integration (L2), E2E, and future performance tests |
| `deploy/` | Local compose fallback; Helm and Kubernetes remain placeholders until hosting decision C-06 |
| `docs/` | Architecture records, ADRs, developer guides, traceability map |

## Quickstart (scaffold stage)

Prerequisites: .NET SDK 10.0.115, Node 26, pnpm, Docker with Compose.

```bash
dotnet restore LockerSys.slnx
dotnet build LockerSys.slnx --no-restore
dotnet run --project cli/LockSys.Cli -- --version
bash scripts/verify.sh
```

Local runtime commands land with the first vertical slice. The planned flow is `dotnet run --project src/AppHost/LockSys.AppHost` for the simulated estate, with the Docker Compose fallback under `deploy/compose/`. The kiosk builds separately with `dotnet build apps/kiosk/Kiosk.csproj -f net10.0-desktop`.

With the task runner (`make [action]-[target]`, bottom-up by block; run `make help`): `make build`, `make build-modules`, `make test-arch`, `make run-cli`, `make build-kiosk`, `make build-web`, `make verify`. Frontend workspace: `pnpm install`, then `pnpm --filter @locksys/office-web build`.

## Architecture rules

- 15 modules map one-to-one to MOD-01 to MOD-15. See `docs/architecture/module-map.md`.
- Surfaces reference module contracts only; device adapters live in the two `.Device` assemblies.
- Canonical MQTT topic tree: `locksys/{tenantId}/{facilityId}/{lockerId}/{telemetry|state|command|ack}`.
- Simulator evidence counts for software levels L1 and L2 only, never for L3/L4 hardware evidence.

## Guides

- [Local development](docs/guides/local-development.md)
- [Simulator](docs/guides/simulator.md)
- [Testing](docs/guides/testing.md)
- [Deployment](docs/guides/deployment.md)

## Branches and commits

- Branch names: `docs/<topic>`, `feat/<topic>`, `fix/<topic>`, `chore/<topic>`.
- Commit format: `<type>(<scope>): <imperative summary>`, max 72 characters, no period, no emoji.
