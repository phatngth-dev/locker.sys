#!/usr/bin/env bash
# LockSys verification gate.
#
# Runs the .NET build and test suite, then the repository checks
# implemented in Go (scripts/checks/main.go): JSON validity under
# contracts/ and the frontend workspace, Markdown relative-link
# resolution, tracked-artifact hygiene, and absolute-path scan.
# No Python is used anywhere in this gate.
set -euo pipefail

cd "$(dirname "$0")/.."

echo "== dotnet build =="
dotnet build LockerSys.slnx

echo "== dotnet test =="
dotnet test LockerSys.slnx --no-build

echo "== repository checks (Go) =="
go run scripts/checks/main.go all

echo "Verify: PASS"
