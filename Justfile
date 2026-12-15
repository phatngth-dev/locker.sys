# LockSys task runner (just).
#
# `just` only sequences the underlying dotnet / pnpm / go commands. Complex
# repository logic (JSON validation, Markdown link checks, hygiene scans)
# lives in Go programs under scripts/ and is invoked through the `checks`
# recipe or scripts/verify.sh. No Python is used anywhere in this workflow.

default:
    @just --list

restore:
    dotnet restore LockerSys.slnx

build: restore
    dotnet build LockerSys.slnx --no-restore

test:
    dotnet test LockerSys.slnx --no-build

test-arch:
    dotnet test tests/Architecture.Tests/Architecture.Tests.csproj

test-contract:
    dotnet test tests/Contract.Tests/Contract.Tests.csproj

cli:
    dotnet run --project cli/LockSys.Cli -- --version

kiosk:
    dotnet build apps/kiosk/Kiosk.csproj -f net10.0-desktop

web-install:
    pnpm install

web-build:
    pnpm --filter @locksys/office-web build

web-test:
    pnpm --filter @locksys/office-web exec ng test --watch=false

# Run repository checks implemented in Go (scripts/checks/main.go).
# Usage: just checks [json|links|artifacts|absolute-paths|all]
checks *args="all":
    go run scripts/checks/main.go {{args}}

verify:
    bash scripts/verify.sh

clean:
    dotnet clean LockerSys.slnx
