# Local Development Guide

Status: Proposed scaffold. The repository builds and its scaffold tests pass; product runtime flows (API vertical slices, simulator loop, seeded estate) land with the first implementation slices.

## Prerequisites

| Tool | Version | Purpose |
|---|---|---|
| .NET SDK | 10.0.115 (`global.json`, rollForward latestFeature) | All .NET projects target `net10.0` |
| Node.js | 26 | Angular workspace tooling |
| pnpm | 12.23.0 | Frontend workspace installs (`pnpm-lock.yaml` at repo root) |
| Docker with Compose | Current | Local PostgreSQL, Redis, RabbitMQ, Mosquitto, MinIO fallback |
| Go | Current | Repository checks in `scripts/checks/` used by the verify gate |
| GNU Make | 4.4+ | Task runner (`Makefile` + per-block files in `make/`); every target wraps a plain command below. Run `make help` for the full reference |

## Branch setup

Branch names: `docs/<topic>`, `feat/<topic>`, `fix/<topic>`, `chore/<topic>`. Commit format: `<type>(<scope>): <imperative summary>`, max 72 characters, no period, no emoji, no AI attribution. Stage explicit paths only.

## .NET commands

```bash
dotnet restore LockerSys.slnx
dotnet build LockerSys.slnx --no-restore
dotnet test LockerSys.slnx --no-build
dotnet test tests/Architecture.Tests/Architecture.Tests.csproj
dotnet test tests/Contract.Tests/Contract.Tests.csproj
dotnet run --project cli/LockSys.Cli -- --version   # prints: lockerhub 0.0.0-scaffold
```

## Task runner (GNU Make, modular by block)

Invocation shape: `make [action]-[target]` (for example `make build-modules`). The root `Makefile` includes per-block files from `make/` — `buildingblocks.mk`, `modules.mk`, `surfaces.mk`, `hosts.mk`, `cli.mk`, `tools.mk`, `frontend.mk`, `tests.mk`, `infra.mk`, `checks.mk` — and defines the aggregate targets (`build`, `restore`, `test`, `check`, `run`, `clean`, `verify`, `help`). Run `make help` for the detailed reference. Complex logic lives in Go programs under `scripts/`; Make only sequences the underlying dotnet/pnpm/docker/go commands.

Blocks build **bottom-up** through prerequisites: buildingblocks -> modules -> surfaces -> hosts -> cli/tools -> kiosk/web. Naming a mid-stack target builds its prerequisites first (`make build-modules` builds the bb block, then modules; `make build` builds every block in order). Clean targets affect only the named block (`make clean` cleans everything; `make clean-infra` stops the Compose stack).

| Action prefix | Targets | Example |
|---|---|---|
| `build-` / `restore-` | `bb`, `modules`, `surfaces`, `hosts`, `apphost`, `cli`, `tools`, `kiosk`, `web` (bare `make build` = all blocks) | `make build-surfaces` |
| `test-` | `arch`, `unit`, `contract`, `integration`, `e2e`, `web`, `solution` (bare `make test` = solution + web) | `make test-contract` |
| `run-` | `cli` (smoke), `kiosk`, `web` (dev server), `apphost`, `api`, `simulator`, `infra` | `make run-cli` |
| `clean-` | Same block targets, named block only | `make clean-web` |
| `check-` | `json`, `links`, `artifacts`, `paths`, `docs`, `contracts`, `arch`, `all` (Go programs) | `make check-docs` |
| `infra-` | `up`, `down`, `ps` for the local Compose stack | `make infra-up` |
| `verify` | Full gate via `scripts/verify.sh` (same as CI) | `make verify` |

```bash
make help
make build
make build-bb
make build-modules
make test-arch
make test
make run-cli
make check-all
make verify
make clean-modules
```

## Frontend workspace (pnpm + Angular)

Install once from the repository root; the lockfile is committed.

```bash
pnpm install
pnpm --filter @locksys/office-web dev
pnpm --filter @locksys/office-web build
pnpm --filter @locksys/office-web test
```

The backoffice skeleton was generated with the Angular CLI (`pnpm dlx @angular/cli@22.3.1 new office-web`) and customized with Angular Material 3, the PWA service worker (`ngsw-config.json`), and workspace packages. Only the `esbuild` build script is approved in `pnpm-workspace.yaml` (`allowBuilds`); other native build scripts stay blocked.

## Kiosk (Uno Platform, C# Markup + MVVM)

```bash
dotnet build apps/kiosk/Kiosk.csproj -f net10.0-desktop
dotnet run --project apps/kiosk/Kiosk.csproj -f net10.0-desktop
```

The kiosk is a separate Uno.Sdk project outside `LockerSys.slnx`. UI is declared in C# (`MainPage.cs`) and bound to CommunityToolkit.Mvvm view models (`ViewModels/`).

## Simulated estate (planned flow)

```bash
dotnet run --project src/AppHost/LockSys.AppHost
```

Aspire orchestrates local development only (see ADR-I-003). Until the first vertical slice lands, the AppHost and hosts are placeholders. The Compose fallback for infrastructure only:

```bash
docker compose -f deploy/compose/docker-compose.dev.yml up -d
docker compose -f deploy/compose/docker-compose.dev.yml down
```

Compose credentials are local-development values only; never reuse them outside a disposable local stack.

## Verification gate

```bash
bash scripts/verify.sh
make verify
```

The gate builds the solution, runs all .NET tests, then runs the Go repository checks: JSON validity under `contracts/` and the frontend workspace, Markdown relative-link resolution, tracked-artifact hygiene, and an absolute workstation path scan. Expected final line: `Verify: PASS`.

## Repository checks directly

```bash
go run scripts/checks/main.go json
go run scripts/checks/main.go links
go run scripts/checks/main.go artifacts
go run scripts/checks/main.go absolute-paths
go run scripts/checks/main.go all
```

No Python is used anywhere in this workflow. Complex one-off logic belongs in a Go program under `scripts/` invoked from the Justfile or `scripts/verify.sh`.
