# ── Block: modules ─────────────────────────────────────────────────────────────
# Projects : src/Modules/* — 15 module projects (MOD-01..MOD-15), their
#            .Contracts projects, and the MOD-02/MOD-04 .Device adapters.
# Depends  : buildingblocks (prerequisite targets below enforce bottom-up).
# Concepts : docs/architecture/module-map.md, docs/architecture/dependency-rules.md

MODULE_PROJECTS := $(shell find src/Modules -name '*.csproj' -not -path '*/obj/*' | sort)

## restore-modules: Restore bb prerequisites, then every module project (no build)
restore-modules: restore-bb
	@for p in $(MODULE_PROJECTS); do echo "restore $$p"; dotnet restore "$$p"; done

## build-modules: Build bb prerequisites, then every module project bottom-up
build-modules: build-bb
	@for p in $(MODULE_PROJECTS); do echo "build $$p"; dotnet build "$$p"; done

## clean-modules: dotnet clean every module project (prerequisite blocks untouched)
clean-modules:
	@for p in $(MODULE_PROJECTS); do dotnet clean "$$p" --nologo -v q || true; done

.PHONY: restore-modules build-modules clean-modules
