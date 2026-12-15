# ── Block: tools ───────────────────────────────────────────────────────────────
# Projects : tools/* — LockSys.LockerSim (wire-level MQTT simulator),
#            LockSys.LockerSim.Control (simctl), LockSys.Seed (virtual estate),
#            LockSys.DbMigrator (EF migration wrapper).
# Depends  : LockerSim core types only; never references LockSys.Modules.*.

TOOL_PROJECTS := $(shell find tools -name '*.csproj' -not -path '*/obj/*' | sort)

## restore-tools: Restore every tool project (no build)
restore-tools:
	@for p in $(TOOL_PROJECTS); do echo "restore $$p"; dotnet restore "$$p"; done

## build-tools: Build every tool project
build-tools:
	@for p in $(TOOL_PROJECTS); do echo "build $$p"; dotnet build "$$p"; done

## clean-tools: dotnet clean every tool project
clean-tools:
	@for p in $(TOOL_PROJECTS); do dotnet clean "$$p" --nologo -v q || true; done

## run-simulator: Run the LockerSim scaffold host (prints simulator banner)
run-simulator:
	dotnet run --project tools/LockerSim/LockSys.LockerSim.csproj

.PHONY: restore-tools build-tools clean-tools run-simulator
