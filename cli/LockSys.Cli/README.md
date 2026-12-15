# LockSys.Cli (lockerhub)

Operator CLI executable against the platform API. Stack: System.CommandLine 3.0.1; Spectre.Console output and the generated OpenAPI client land with the CLI implementation plan.

This project is the host only: argument parsing (`Program.cs`) and console output. Business logic lives in `LockSys.Cli.Application` (`CliVersion`, `LockerHubApplication` command catalog and behavior).

Commands map one-to-one to documented routes in lockerhub document 07. CLI holds no extra authority beyond the API and opens no door directly.

Status: Proposed scaffold. `dotnet run --project cli/LockSys.Cli -- --version` prints `lockerhub 0.0.0-scaffold`.
