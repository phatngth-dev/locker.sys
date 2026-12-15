# ── Block: tests ───────────────────────────────────────────────────────────────
# Suites : tests/* (.NET) — Architecture (RUL scans), Unit (simulator state
#          machine), Contract (L1 JSON Schema), Integration/E2E (placeholders
#          growing with vertical slices). Frontend tests: test-web.
# Levels : docs/guides/testing.md (L0-L4; simulator proves L1/L2 only).

## test-arch: Architecture tests — module/surface/device dependency rules (RUL-01..18 scans)
test-arch:
	dotnet test tests/Architecture.Tests/Architecture.Tests.csproj

## test-unit: Unit tests — LockerSim compartment state machine today
test-unit:
	dotnet test tests/Unit.Tests/Unit.Tests.csproj

## test-contract: L1 contract tests — JSON Schema validation under contracts/
test-contract:
	dotnet test tests/Contract.Tests/Contract.Tests.csproj

## test-integration: L2 integration placeholder (broker-backed gateway tests land later)
test-integration:
	dotnet test tests/Integration.Tests/Integration.Tests.csproj

## test-e2e: PC/e2e placeholder (Playwright + axe suites land with first surface slice)
test-e2e:
	dotnet test tests/E2E.Tests/E2E.Tests.csproj

## test-solution: Run every .NET test in LockerSys.slnx (restore+build implied)
test-solution:
	dotnet test LockerSys.slnx

.PHONY: test-arch test-unit test-contract test-integration test-e2e test-solution
