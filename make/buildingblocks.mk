# ── Block: buildingblocks ─────────────────────────────────────────────────────
# Projects : src/BuildingBlocks/* (Contracts, Tenancy, Identity, Messaging,
#            Persistence, Testing) + src/ServiceDefaults/*
# Depends  : nothing (bottom of the stack). Every other block builds on these.
# Concepts : docs/architecture/building-blocks.md

BB_PROJECTS := $(shell find src/BuildingBlocks src/ServiceDefaults -name '*.csproj' -not -path '*/obj/*' | sort)

## restore-bb: Restore all BuildingBlocks + ServiceDefaults projects (no build)
restore-bb:
	@for p in $(BB_PROJECTS); do echo "restore $$p"; dotnet restore "$$p"; done

## build-bb: Build all BuildingBlocks + ServiceDefaults projects (implicit restore first)
build-bb:
	@for p in $(BB_PROJECTS); do echo "build $$p"; dotnet build "$$p"; done

## clean-bb: dotnet clean all BuildingBlocks + ServiceDefaults projects (removes bin/obj)
clean-bb:
	@for p in $(BB_PROJECTS); do dotnet clean "$$p" --nologo -v q || true; done

.PHONY: restore-bb build-bb clean-bb
