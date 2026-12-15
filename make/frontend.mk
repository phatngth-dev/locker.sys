# ── Blocks: frontend (web + kiosk) ─────────────────────────────────────────────
# Web   : apps/office-web — Angular 22 backoffice + PWA, pnpm workspace.
#         Install once from repo root (pnpm-lock.yaml committed); only the
#         esbuild build script is approved in pnpm-workspace.yaml.
# Kiosk : apps/kiosk — Uno Platform, C# Markup + MVVM, net10.0-desktop.
#         Separate Uno.Sdk project outside LockerSys.slnx.

## restore-web: Install the pnpm workspace (root node_modules + lockfile check)
restore-web:
	pnpm install

## build-web: Production-build the Angular backoffice (dist/office-web)
build-web:
	pnpm --filter @locksys/office-web build

## test-web: Run Angular unit tests once (Vitest via the unit-test builder)
test-web:
	pnpm --filter @locksys/office-web exec ng test --watch=false

## run-web: Start the Angular dev server (long-running)
run-web:
	pnpm --filter @locksys/office-web dev

## clean-web: Remove Angular dist + installed node_modules (root and app)
clean-web:
	rm -rf apps/office-web/dist apps/office-web/node_modules node_modules

## restore-kiosk: Restore the Uno kiosk project
restore-kiosk:
	dotnet restore apps/kiosk/Kiosk.csproj

## build-kiosk: Build the Uno kiosk (net10.0-desktop, C# Markup + MVVM)
build-kiosk:
	dotnet build apps/kiosk/Kiosk.csproj -f net10.0-desktop

## clean-kiosk: dotnet clean the Uno kiosk project
clean-kiosk:
	dotnet clean apps/kiosk/Kiosk.csproj -f net10.0-desktop --nologo -v q

## run-kiosk: Run the Uno kiosk desktop app (long-running, needs a display)
run-kiosk:
	dotnet run --project apps/kiosk/Kiosk.csproj -f net10.0-desktop

.PHONY: restore-web build-web test-web run-web clean-web restore-kiosk build-kiosk clean-kiosk run-kiosk
