# ── Block: hosts ───────────────────────────────────────────────────────────────
# Projects : src/Hosts/* (LockSys.Api, LockSys.Worker, LockSys.Migrator) and
#            src/AppHost/LockSys.AppHost (Aspire local orchestration, dev only).
# Depends  : buildingblocks + modules + surfaces (bottom-up prerequisites).
# Run      : run-apphost = Aspire dev orchestration; run-api = API host only.

HOST_PROJECTS := $(shell find src/Hosts src/AppHost -name '*.csproj' -not -path '*/obj/*' | sort)

## restore-hosts: Restore bb+modules+surfaces prerequisites, then host projects
restore-hosts: restore-surfaces
	@for p in $(HOST_PROJECTS); do echo "restore $$p"; dotnet restore "$$p"; done

## build-hosts: Build bb+modules+surfaces prerequisites, then host projects bottom-up
build-hosts: build-surfaces
	@for p in $(HOST_PROJECTS); do echo "build $$p"; dotnet build "$$p"; done

## clean-hosts: dotnet clean host + AppHost projects (prerequisite blocks untouched)
clean-hosts:
	@for p in $(HOST_PROJECTS); do dotnet clean "$$p" --nologo -v q || true; done

## build-apphost: Build only the Aspire AppHost (after bb+modules+surfaces prerequisites)
build-apphost: build-surfaces
	dotnet build src/AppHost/LockSys.AppHost/LockSys.AppHost.csproj

## run-apphost: Start Aspire local orchestration (dev only, not production)
run-apphost:
	dotnet run --project src/AppHost/LockSys.AppHost/LockSys.AppHost.csproj

## run-api: Run the API host directly (health endpoint today, slices later)
run-api:
	dotnet run --project src/Hosts/LockSys.Api/LockSys.Api.csproj

.PHONY: restore-hosts build-hosts clean-hosts build-apphost run-apphost run-api
