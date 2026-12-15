# ADR-I-001: .NET 10 Baseline

Status: Proposed. Evidence status: Proposed. Date: 2026-12-15.

## Context

The lockerhub runtime lifecycle record (ADR-016) proposes .NET 10 LTS as the platform baseline and records that .NET 8 support ended on 2026-11-10. The proposal awaits sponsor and Product Owner approval through DEC-P00-03. This repository needs one target framework now so the scaffold and future slices share a single build baseline.

## Decision

All .NET projects target `net10.0` and use SDK `10.0.115` pinned in `global.json` with `rollForward: latestFeature`. Central Package Management pins package versions in `Directory.Packages.props`.

This is an implementation baseline proposal, not an approval of lockerhub ADR-016. If the sponsor records a different baseline, a superseding ADR and coordinated project retarget are required.

## Options considered

| Option | Trade-off | Outcome |
|---|---|---|
| Target `net10.0` while ADR-016 stays Proposed | Current LTS, supported runtime, matches lockerhub proposed baseline. Carries a gate to record approval before release. | Chosen |
| Target `net8.0` | Older package ecosystem. Support ended 2026-11-10. | Rejected |
| Multi-target net8.0 and net10.0 | Doubles build and test cost during scaffold with zero consumer need. | Rejected |

## Consequences

- Scaffold projects restore and build on the pinned .NET 10 SDK.
- ADR-016 approval remains an open gate before any release build is treated as Approved.
- Uno Platform kiosk targets `net10.0-desktop` on the same SDK baseline.
- Package upgrades remain explicit edits to `Directory.Packages.props`, never floating versions.

## Follow-ups

- Sponsor and Product Owner record DEC-P00-03 against lockerhub ADR-016.
- Revisit the baseline only through a superseding ADR.
