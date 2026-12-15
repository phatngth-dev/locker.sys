# AGENTS.md

LockSys implementation repository. The documentation source of truth lives in the lockerhub documentation repository. This repository ships code, contracts, simulator, tests, and implementation guides.

## Build and test commands

- Restore and build: `dotnet restore LockerSys.slnx && dotnet build LockerSys.slnx --no-restore`
- All .NET tests: `dotnet test LockerSys.slnx --no-build`
- Architecture tests only: `dotnet test tests/Architecture.Tests/Architecture.Tests.csproj`
- Contract tests only: `dotnet test tests/Contract.Tests/Contract.Tests.csproj`
- Verification gate: `bash scripts/verify.sh`
- CLI smoke: `dotnet run --project cli/LockSys.Cli -- --version`
- Task runner: `make [action]-[target]` — root `Makefile` includes per-block files in `make/*.mk`; blocks build bottom-up via prerequisites (bb -> modules -> surfaces -> hosts -> cli/tools -> kiosk/web). Run `make help` for the full reference. Examples: `make build-modules`, `make test-arch`, `make run-cli`, `make verify`
- Repository checks (complex logic): `go run scripts/checks/main.go all` — Go programs under `scripts/`, invoked from the Makefile (`make/checks.mk`) or `scripts/verify.sh`. No Python scripts.

## Structure rules

- Target framework is `net10.0`. Do not add projects on another framework without an ADR update.
- 15 module projects map to MOD-01 to MOD-15. MOD-02 and MOD-04 device adapters live in `.Device` projects only.
- Surfaces reference module `Contracts` projects only. No surface references module `Persistence`, `Domain`, or provider SDK types.
- Kernel modules hold zero references to custody or support modules. Custody and support modules reference kernel contracts only.
- One writer per aggregate table. No shared universal item entity across MOD-05 to MOD-09.
- Canonical MQTT topic tree is `locksys/{tenantId}/{facilityId}/{lockerId}/{telemetry|state|command|ack}`. Do not implement the rejected `locksys/v1/{tenantId}/{deviceId}/...` tree.
- Package versions live in `Directory.Packages.props`. Never add a floating version or a second package source.
- Aspire AppHost is local development orchestration only. Production deployment stays undecided under C-06.
- Simulator tests speak MQTT through the real broker and gateway. Never call domain handlers directly from an integration test to fake device evidence.

## Docs and writing rules

- Docs under `docs/architecture/`, `docs/guides/`, and `docs/traceability/` are committed.
- Use the lockerhub evidence vocabulary: Implemented, Verified, Tested, Approved, Proposed, Assumption, Unknown, Contradictory. Never collapse statuses.
- Simulator passes prove L1/L2 software evidence only. Never mark a hardware requirement Verified or Tested from a simulator run.
- Link lockerhub requirement groups by FR range and module ID; do not copy requirement documents into this repo.
- Keep repository-relative paths in committed documents. Do not write workstation-specific absolute paths.

## Git rules

- Branch names: `docs/<topic>`, `feat/<topic>`, `fix/<topic>`, `chore/<topic>`.
- Commit format: `<type>(<scope>): <imperative summary>`, max 72 characters, no period, no emoji, no AI attribution.
- Stage explicit paths. Never use `git add -A` over untracked local archives.
- Do not push or add remotes unless the owner asks.
