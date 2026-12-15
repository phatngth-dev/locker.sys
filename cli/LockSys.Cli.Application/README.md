# LockSys.Cli.Application

Business logic for the `lockerhub` operator CLI. `LockSys.Cli` (the executable) owns System.CommandLine parsing and console output only; this project owns version identity, the planned command catalog, and command behavior as it lands.

Status: Proposed scaffold. `CliVersion.Display` feeds the `--version` smoke check (`lockerhub 0.0.0-scaffold`).
