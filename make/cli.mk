# ── Block: cli ─────────────────────────────────────────────────────────────────
# Projects : cli/LockSys.Cli.Application (business logic: CliVersion,
#            LockerHubApplication) + cli/LockSys.Cli (System.CommandLine host).
# Depends  : itself only (references the Application project).
# Smoke    : run-cli prints "lockerhub 0.0.0-scaffold" (--version).

## restore-cli: Restore the CLI host (pulls in LockSys.Cli.Application)
restore-cli:
	dotnet restore cli/LockSys.Cli/LockSys.Cli.csproj

## build-cli: Build the lockerhub CLI (host + Application)
build-cli:
	dotnet build cli/LockSys.Cli/LockSys.Cli.csproj

## clean-cli: dotnet clean the CLI host project
clean-cli:
	dotnet clean cli/LockSys.Cli/LockSys.Cli.csproj --nologo -v q

## run-cli: CLI smoke check — dotnet run with --version
run-cli:
	dotnet run --project cli/LockSys.Cli -- --version

.PHONY: restore-cli build-cli clean-cli run-cli
