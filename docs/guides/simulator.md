# Simulator Guide (LockerSim)

Status: Proposed scaffold. Compartment state machine, canonical topic constants, and fault types exist; the MQTT client loop, enrollment, and scenario runner land in the next simulator task. See `docs/architecture/decisions/ADR-I-004-simulator-first-testing.md`.

## Purpose

LockerSim is a wire-level MQTT 5 peer that behaves like locker controllers so device-leg software can be developed and tested with no hardware and no facility. It speaks through the real broker and the real device gateway. It never references `LockSys.Modules.*` and never calls domain handlers directly.

Evidence rule: simulator passes prove L1/L2 software evidence only. They prove zero hardware behavior. See `docs/guides/testing.md`.

## Canonical topics

All simulator traffic uses the canonical tree:

```text
locksys/{tenantId}/{facilityId}/{lockerId}/telemetry
locksys/{tenantId}/{facilityId}/{lockerId}/state
locksys/{tenantId}/{facilityId}/{lockerId}/command
locksys/{tenantId}/{facilityId}/{lockerId}/ack
```

Topic builders live in `tools/LockerSim/Protocol/MqttTopics.cs`. The rejected device-keyed `locksys/v1/...` tree is never used.

## Components

| Component | Path | Role |
|---|---|---|
| Topic constants | `tools/LockerSim/Protocol/MqttTopics.cs` | Canonical telemetry, state, command, ack topic builders |
| Compartment state machine | `tools/LockerSim/VirtualController/CompartmentStateMachine.cs` | Closed/open, occupied/empty, command-pending, door-fault states; dedup on `commandId` |
| Fault scenarios | `tools/LockerSim/Faults/FaultScenario.cs` | Typed fault records with optional delay and seed |
| Control CLI | `tools/LockerSim.Control` (`simctl`) | Deterministic fault triggers; planned commands `jam`, `offline`, `online`, `tamper`, `drop-ack`, `replay-scenario` |
| Virtual estate seed | `tools/Seed` | Demo tenant, site, zone, bank, compartments bound to simulated controllers, test users, plans, one evidence locker |
| Migration wrapper | `tools/DbMigrator` | EF Core migration entry point for CI and AppHost startup |

## Fault scenarios (mapped to HIL-01 to HIL-17)

| HIL | Scenario | Simulator fault types |
|---|---|---|
| HIL-01 | Provisioning | Enrollment flow, certificate binding, version reports (device profile dependent) |
| HIL-02 | Door open/close evidence | Valid command, ack, door report, close with occupancy change |
| HIL-03 | Jam and ajar | `Jam` |
| HIL-04 | Timeout, zero confirmation | `DropAck`, `DropReport`, `DelayAck` |
| HIL-05 | Occupancy mismatch, wrong compartment | `WrongCompartment`, `OccupancyMismatch` |
| HIL-06 | Duplicate command/ack | `DuplicateCommand`, `DuplicateAck` |
| HIL-07 | Expired command | `ExpiredCommand` (receipt-side support Unknown per model) |
| HIL-08 | Offline queue, reconnect replay | `Disconnect` plus queue and revalidation logic |
| HIL-09 | Tamper, forced open | `Tamper` |
| HIL-10 | Firmware mismatch refusal | Firmware report outside device profile |
| HIL-11 | Power/network loss recovery | `PowerLoss`, `Disconnect` |
| HIL-12 | Credential presentation at readers | Reader simulation (per equipped method) |
| HIL-13 | Clock skew, stale reports | `ClockSkew` |
| HIL-14 | Decommission, revoked certificate | Broker denial under revoked binding |
| HIL-15 | Telemetry, retained state, Last Will | Ungraceful disconnect, retained `state` publish/clear |
| HIL-16 | Maintenance return to service | Disabled compartment, repair test readings |
| HIL-17 | Emergency opening, dual control | Proposed dual-control default; contradiction carried openly |

## Behavior contract

- Dedup on `commandId`: a duplicate delivery actuates zero additional times and returns the original acknowledgement.
- Expiry checked before actuation; expired commands actuate zero doors.
- Ack carries the door step (`CommandPending`); only door, latch, and occupancy reports joined on `correlationId` complete a custody leg.
- Last Will publishes retained offline state on ungraceful disconnect; `state` is the single retained family. Commands are never retained.
- QoS is transport only; business effects dedup on `correlationId` plus owning aggregate identity.

## Run records

Every L1/L2 run records simulator version, configuration identifier, seed, broker and service versions, case list, and outcome per case. A configuration change without a version change supersedes prior run records. Record zero hardware evidence from a simulator PASS.

## Local broker

```bash
docker compose -f deploy/compose/docker-compose.dev.yml up -d mosquitto
```

Mosquitto configuration lives at `deploy/compose/mosquitto/mosquitto.conf`. Integration tests later use Testcontainers for the full broker-backed stack; see `docs/guides/testing.md`.
