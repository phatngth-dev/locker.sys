# ═══════════════════════════════════════════════════════════════════════════════
# LockSys task runner — modular GNU Make, organized by concept block.
#
# Usage:  make [action]-[target]      (e.g. make build-modules)
#         make help                   (detailed descriptions)
#
# ACTIONS (prefix before the dash):
#   build-*    Restore (implicit) + build one block, prerequisites first
#   restore-*  dotnet/pnpm restore one block, prerequisites first (no build)
#   test-*     Run one test suite (arch, unit, contract, integration, e2e,
#              web, solution)
#   run-*      Run one block (cli smoke, kiosk, web dev, apphost, api,
#              simulator, infra)
#   clean-*    Clean one block only (bin/obj, dist, node_modules)
#   check-*    Repository checks (Go programs in scripts/checks/)
#   verify     Full gate: scripts/verify.sh (same entry point as CI)
#   help       This detailed block/action reference
#
# BLOCKS (bottom-up order — prerequisites enforce it automatically):
#   bb          src/BuildingBlocks/* + src/ServiceDefaults/*  (bottom layer)
#   modules     src/Modules/* (MOD-01..15 + .Contracts + 2 .Device adapters)
#   surfaces    src/Surfaces/* (contracts-only endpoint slices)
#   hosts       src/Hosts/* + src/AppHost/* (Api, Worker, Migrator, Aspire dev)
#   cli         cli/LockSys.Cli.Application + cli/LockSys.Cli (lockerhub)
#   tools       tools/* (LockerSim, simctl placeholder, Seed, DbMigrator)
#   simulator   Alias concept for the tools block (build-tools / run-simulator)
#   kiosk       apps/kiosk (Uno Platform, C# Markup + MVVM, net10.0-desktop)
#   web         apps/office-web (Angular 22 + pnpm workspace)
#   infra       deploy/compose local stack (development only, C-06 open)
#   docs        Documentation hygiene checks (check-docs)
#   contracts   JSON hygiene checks (check-contracts)
#
# Bottom-up rule: `make build-modules` builds bb first; `make build-surfaces`
# builds bb -> modules -> surfaces; `make build` builds every block in order.
# Clean targets affect only the named block; prerequisites stay untouched
# (except clean-infra, which stops the Compose stack).
#
# Per-block target files live in make/*.mk and carry their own detailed
# comments. Complex logic stays in Go programs (scripts/checks/) or plain
# dotnet/pnpm/docker commands — Make only sequences. No Python anywhere.
# ═══════════════════════════════════════════════════════════════════════════════

include make/buildingblocks.mk
include make/modules.mk
include make/surfaces.mk
include make/hosts.mk
include make/cli.mk
include make/tools.mk
include make/frontend.mk
include make/tests.mk
include make/infra.mk
include make/checks.mk

## build: Build ALL blocks bottom-up (bb -> modules -> surfaces -> hosts -> cli -> tools -> kiosk -> web)
build: build-bb build-modules build-surfaces build-hosts build-cli build-tools build-kiosk build-web
	@echo "build all: PASS (bottom-up complete)"

## restore: Restore ALL blocks bottom-up (no compile)
restore: restore-bb restore-modules restore-surfaces restore-hosts restore-cli restore-tools restore-kiosk restore-web
	@echo "restore all: PASS"

## test: Run the full .NET solution suite, then the Angular unit tests
test: test-solution test-web

## check: Run every Go repository check (json, links, artifacts, absolute paths)
check: check-all

## run: Default run target = CLI smoke check (prints lockerhub version)
run: run-cli

## clean: Clean ALL blocks (dotnet bin/obj, kiosk bin/obj, Angular dist + node_modules, Compose down)
clean: clean-bb clean-modules clean-surfaces clean-hosts clean-cli clean-tools clean-kiosk clean-web clean-infra
	@echo "clean all: PASS"

## verify: Full verification gate via scripts/verify.sh (dotnet build + tests + Go checks; same as CI)
verify:
	bash scripts/verify.sh

## help: Print detailed block, action, and example reference
help:
	@echo "LockSys task runner — make [action]-[target]"
	@echo ""
	@echo "ACTIONS"
	@echo "  build-<block>    Restore + build block (prerequisites bottom-up first)"
	@echo "  restore-<block>  Restore only, no compile"
	@echo "  test-<suite>     arch | unit | contract | integration | e2e | web | solution"
	@echo "  run-<block>      cli (smoke) | kiosk | web (dev server) | apphost | api | simulator | infra"
	@echo "  clean-<block>    Clean named block only (clean = all blocks)"
	@echo "  check-<area>     json | links | artifacts | paths | docs | contracts | arch | all"
	@echo "  verify           scripts/verify.sh full gate (CI entry point)"
	@echo ""
	@echo "BLOCKS (bottom-up; prerequisites auto-build)"
	@echo "  bb        BuildingBlocks + ServiceDefaults — contracts/envelope, tenancy, identity,"
	@echo "            messaging, persistence, testing foundations. Depends on nothing."
	@echo "  modules   MOD-01..15 + .Contracts + .Device adapters. Depends on bb."
	@echo "  surfaces  WebOffice/Kiosk/Mobile/PartnerApi/DeviceGateway slices. Depends on modules."
	@echo "  hosts     Api/Worker/Migrator + Aspire AppHost (dev only). Depends on surfaces."
	@echo "  cli       LockSys.Cli.Application (business logic) + LockSys.Cli (host, binary: lockerhub)."
	@echo "  tools     LockerSim, simctl placeholder, Seed, DbMigrator."
	@echo "  kiosk     Uno Platform desktop app (C# Markup + MVVM)."
	@echo "  web       Angular backoffice + PWA (pnpm workspace)."
	@echo "  infra     Local Docker Compose stack (dev only; C-06 decides production)."
	@echo ""
	@echo "EXAMPLES"
	@echo "  make help                Detailed reference (this text)"
	@echo "  make build               All blocks, bottom-up"
	@echo "  make build-modules       bb, then modules"
	@echo "  make test-arch           Architecture (dependency-rule) tests"
	@echo "  make test-web            Angular unit tests (Vitest)"
	@echo "  make run-cli             CLI --version smoke check"
	@echo "  make run-apphost         Aspire local orchestration"
	@echo "  make infra-up            Local Compose stack (Postgres/Redis/RabbitMQ/Mosquitto/MinIO)"
	@echo "  make check-docs          Markdown links + absolute-path scan"
	@echo "  make verify              Full gate: build + tests + Go checks"
	@echo ""
	@echo "Per-block files: make/buildingblocks.mk modules.mk surfaces.mk hosts.mk cli.mk"
	@echo "                 make/tools.mk frontend.mk tests.mk infra.mk checks.mk"

.PHONY: build restore test check run clean verify help
