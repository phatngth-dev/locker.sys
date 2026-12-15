# ── Block: surfaces ────────────────────────────────────────────────────────────
# Projects : src/Surfaces/* — WebOffice, Kiosk, Mobile, PartnerApi, DeviceGateway
#            endpoint slices. Contracts-only references (architecture enforced).
# Depends  : buildingblocks + modules (prerequisite targets enforce bottom-up).

SURFACE_PROJECTS := $(shell find src/Surfaces -name '*.csproj' -not -path '*/obj/*' | sort)

## restore-surfaces: Restore bb+modules prerequisites, then every surface project
restore-surfaces: restore-modules
	@for p in $(SURFACE_PROJECTS); do echo "restore $$p"; dotnet restore "$$p"; done

## build-surfaces: Build bb+modules prerequisites, then every surface project bottom-up
build-surfaces: build-modules
	@for p in $(SURFACE_PROJECTS); do echo "build $$p"; dotnet build "$$p"; done

## clean-surfaces: dotnet clean every surface project (prerequisite blocks untouched)
clean-surfaces:
	@for p in $(SURFACE_PROJECTS); do dotnet clean "$$p" --nologo -v q || true; done

.PHONY: restore-surfaces build-surfaces clean-surfaces
