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
| just (optional) | 1.59+ | Task runner (`Justfile`); every recipe wraps a plain command below |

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

## Task runner (just)

The `Justfile` at the repository root sequences the same commands; complex logic lives in Go programs under `scripts/` and is called through recipes, never reimplemented in shell.

```bash
just --list
just build
just test
just test-arch
just test-contract
just cli
just kiosk
just web-install
just web-build
just web-test
just checks all
just verify
just clean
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
just verify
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
