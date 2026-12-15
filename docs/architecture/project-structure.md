# Project Structure

Status: Proposed. Evidence status: Proposed. No product feature is implemented by this scaffold.

## Purpose

This repository is the implementation home for LockSys. The lockerhub documentation set remains the source of truth for requirements, architecture decisions, domain boundaries, interface contracts, and hardware evidence. Code, contracts, simulator tooling, tests, and implementation guides live here.

The structure keeps one build graph, one contract source per interface, and build-time enforcement of the module rules recorded in lockerhub (`05-architecture/module-and-dependency-rules.md`).

## Repository layout

```text
locker.sys/
├── README.md  AGENTS.md  CONTRIBUTING.md  LICENSE
├── global.json  Directory.Build.props  Directory.Packages.props
├── .editorconfig  nuget.config  .gitignore  LockerSys.slnx
├── .github/workflows/ci.yml
├── contracts/                  # canonical copied schemas and topic rules
│   ├── events/                 # shared event envelope
│   ├── mqtt/                   # topic map and payload JSON Schemas
│   └── openapi/                # partner API contract
├── docs/
│   ├── architecture/           # structure, module map, dependency rules, ADRs
│   ├── guides/                 # local development, simulator, testing, deployment
│   └── traceability/           # FR-to-module traceability map
├── src/
│   ├── AppHost/                # Aspire local orchestration, dev only
│   ├── ServiceDefaults/        # OpenTelemetry, health, resilience defaults
│   ├── BuildingBlocks/         # contracts, tenancy, identity, messaging, persistence, testing
│   ├── Modules/                # 15 modules, each with a .Contracts project, plus 2 .Device adapters
│   ├── Surfaces/               # five HTTP and gateway surface projects
│   └── Hosts/                  # Api, Worker, Migrator
├── apps/
│   ├── office-web/             # Angular backoffice and installable PWA
│   ├── kiosk/                  # Uno Platform kiosk application
│   ├── customer-mobile/        # README stub, blocked by C-07
│   └── courier-mobile/         # README stub, blocked by C-07
├── packages/                   # shared TypeScript packages and design tokens
├── cli/LockSys.Cli/            # operator CLI, binary name lockerhub
├── tools/                      # LockerSim, LockerSim.Control, Seed, DbMigrator
├── tests/                      # Architecture, Unit, Contract, Integration, E2E, Performance
└── deploy/                     # local compose fallback; helm and k8s placeholders
```

## Solution projects

| Area | Projects | Responsibility |
|---|---|---|
| Building blocks | `LockSys.BuildingBlocks.Contracts`, `.Tenancy`, `.Identity`, `.Messaging`, `.Persistence`, `.Testing` | Shared cross-cutting abstractions. No domain state. |
| Service defaults | `LockSys.ServiceDefaults` | OpenTelemetry, health checks, resilience defaults for hosts. |
| Modules | `LockSys.Modules.<Name>` and `LockSys.Modules.<Name>.Contracts` for MOD-01 to MOD-15 | Domain model, vertical slices, persistence, events, and module contracts. |
| Device adapters | `LockSys.Modules.Facilities.Device` (MOD-02), `LockSys.Modules.AccessCredentials.Device` (MOD-04) | Sole assemblies that reference MQTTnet and controller, reader, or broker adapter types. |
| Surfaces | `LockSys.Surfaces.WebOffice`, `.Kiosk`, `.Mobile`, `.PartnerApi`, `.DeviceGateway` | Endpoint and handler slices. Reference module contract projects only. |
| Hosts | `LockSys.Api`, `LockSys.Worker`, `LockSys.Migrator` | Process composition, authentication, tenant resolution, background work, migrations. |
| Local orchestration | `LockSys.AppHost` | Aspire development orchestration only. Not a production topology. |
| CLI | `LockSys.Cli` | `lockerhub` operator CLI against the platform API. |
| Tools | `LockSys.LockerSim`, `LockSys.LockerSim.Control`, `LockSys.Seed`, `LockSys.DbMigrator` | Wire-level simulator, deterministic fault control, virtual estate seed, migration wrapper. |
| Tests | `Architecture.Tests`, `Unit.Tests`, `Contract.Tests`, `Integration.Tests`, `E2E.Tests`, `tests/Performance` | Rule enforcement, unit, contract, broker-backed integration, browser E2E, future performance. |

## Module anatomy

Each module implementation project is expected to grow these folders as its first vertical slice lands:

- `Contracts/` (separate `.Contracts` project): named CMD, QRY, and EVT records and read contracts.
- `Domain/`: aggregates, value objects, invariants, and state machines.
- `Features/`: one folder per CQRS vertical slice with handler, validator, and slice tests.
- `Persistence/`: module-owned DbContext, configurations, and projections.
- `Events/`: domain event handlers with inbox deduplication.
- `ModuleRegistration.cs`: dependency injection entry point.

The scaffold carries assembly markers, module contract identifiers, and registration stubs only.

## Ownership rules

- One module owns each aggregate table; one writer per store. No shared universal item entity spans MOD-05 to MOD-09.
- Cross-module interaction uses named CMD, QRY, and EVT contracts. A domain aggregate holds no navigable reference into another module's aggregate.
- Surfaces reference module `Contracts` projects and allowed building-block contracts only. A surface holds zero direct table access, controller or broker calls, and provider SDK calls.
- Device leg code lives only in `.Device` projects. Command issue proves no physical step until device evidence arrives.
- Every aggregate table carries tenant scope and runs under PostgreSQL row-level security.
- Provider SDK types stay in the owning adapter module and carry Unknown contract status until evidence exists.

## Frontend stack

- `apps/office-web`: Angular 22, TypeScript 6, Angular Material 22 (Material 3), Angular Service Worker PWA, RxJS 7, and Vitest via the Angular unit-test builder. This is the chosen backoffice and PWA stack; SSO uses OIDC Authorization Code with PKCE and does not require a Vue fallback.
- `apps/kiosk`: Uno Platform 7 (`Uno.Sdk` 7.0.22), C#, .NET 10, C# Markup fluent UI, and MVVM (CommunityToolkit.Mvvm) with Fluent 2 controls. The kiosk declares its UI in C# code, uses no XAML page files, and uses no JavaScript UI framework.
- `apps/customer-mobile` and `apps/courier-mobile`: README stubs only until the sponsor resolves contradiction C-07.
- `packages/`: shared TypeScript configuration, ESLint baseline, design tokens, and API client placeholder for the Angular workspace.

## Build baseline

- Target framework: `net10.0`. SDK pinned in `global.json` to `10.0.115` with `rollForward: latestFeature`.
- Central Package Management lives in `Directory.Packages.props`; floating versions and extra package sources are not allowed.
- `TreatWarningsAsErrors` is enabled in `Directory.Build.props`.
- Solution entry point: `LockerSys.slnx`.

## Open gates

| Gate | Effect on structure |
|---|---|
| ADR-016 .NET 10 baseline still Proposed | Scaffold uses `net10.0`; record approval before a release build. |
| C-06 hosting mode | Production deployment stays undecided; Aspire is dev-only and Helm/Kubernetes stay placeholders. |
| C-07 mobile scope | Mobile app folders stay README stubs. |
| Identity provider choice | JWT bearer abstraction only; no provider package referenced. |
| MediatR versus Wolverine licensing | Both listed in package baseline; neither is referenced by production code yet. |
| Hardware availability | L3/L4 hardware evidence stays blocked; simulator covers L1/L2 software evidence only. |

## Related records

- `docs/architecture/module-map.md`
- `docs/architecture/building-blocks.md`
- `docs/architecture/dependency-rules.md`
- `docs/architecture/decisions/ADR-I-002-monorepo-layout.md`
- `docs/architecture/decisions/ADR-I-003-aspire-dev-only.md`
