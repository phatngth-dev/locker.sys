# Testing Guide

Status: Proposed scaffold. Architecture, unit, and contract tests exist and pass; broker-backed integration and browser E2E suites grow with the first vertical slices.

## Evidence levels (L0 to L4)

From the lockerhub hardware test plan. Each level proves only its own column; a PASS never promotes evidence to a higher level.

| Level | Name | Proves | Never proves |
|---|---|---|---|
| L0 | Device profile evidence review | A documented claim per exact model, revision, firmware, and protocol version, with dated source and gap list | Device behavior on any unit |
| L1 | Simulator contract tests | Platform and broker logic: payload schemas, topics, QoS flags, correlation joins, timeout/offline conversion, dedup, expiry rejection | Actuation, sensor resolution, reader behavior, jam mechanics, store-and-forward firmware behavior |
| L2 | Gateway integration tests | End-to-end software behavior across broker and gateway: enrollment logic, topic binding denial, correlation, queued-intent revalidation, retained state, Last Will | Physical door, latch, occupancy, tamper, or reader facts for a named model |
| L3 | Hardware-in-the-loop bench tests | Behavior of the exact bench unit, model, controller revision, and firmware version in the run record | Other models, revisions, firmware, or live-site behavior |
| L4 | Field pilot acceptance | Behavior on pilot units under pilot site conditions | Fleet behavior or any configuration outside the pilot record |

Simulator-first rule (ADR-I-004): LockerSim speaks real MQTT through the real broker and gateway. A simulator PASS is L1/L2 software evidence and zero hardware evidence. L3/L4 stay Blocked until hardware, facility, and entry gates exist.

## Evidence vocabulary

Use exactly: Implemented, Verified, Tested, Approved, Proposed, Assumption, Unknown, Contradictory. Never collapse statuses. Simulator evidence never marks a hardware requirement Verified or Tested.

## Test projects

| Project | Level | Contents today |
|---|---|---|
| `tests/Architecture.Tests` | Static rules | RUL-01/RUL-02/RUL-03 direction (kernel zero custody refs; custody/support kernel-contracts-only), surface contracts-only references, MQTTnet in `.Device` projects only, acyclic module graph |
| `tests/Unit.Tests` | Unit | LockerSim compartment state machine: unlock to open on door report; duplicate `commandId` actuates once |
| `tests/Contract.Tests` | L1 | JSON Schema validation: command payload requires `commandId`; ack rejection with reason accepted; event envelope requires all core fields |
| `tests/Integration.Tests` | L2 (planned) | Placeholder today. Broker-backed gateway tests land with the device gateway slice |
| `tests/E2E.Tests` | Browser (planned) | Placeholder today. Playwright plus axe suites land with the first surface slice |
| `tests/Performance` | Future | README placeholder; workload values stay Unknown until an approver records targets |

Frontend unit tests run with Vitest through the Angular unit-test builder (`apps/office-web/src/app/app.spec.ts`).

## Rules for new tests

- Integration tests speak MQTT through the real broker and gateway. Never call domain handlers directly to fake device evidence.
- In-process fakes are allowed inside unit tests only.
- Time flows through `TimeProvider`; never use sleep loops to wait out a timeout.
- Testcontainers (PostgreSQL/TimescaleDB, Redis, RabbitMQ, Mosquitto) provide the L2 environment when integration tests land.
- Async consumers deduplicate on event identity, command identity, or provider reference; replay tests assert zero duplicate side effects.
- Cross-tenant reads and writes must fail and raise a security log entry (RUL-09).

## Commands

```bash
dotnet test LockerSys.slnx --no-build
dotnet test tests/Architecture.Tests/Architecture.Tests.csproj
dotnet test tests/Contract.Tests/Contract.Tests.csproj
just test-arch
just test-contract
pnpm --filter @locksys/office-web exec ng test --watch=false
bash scripts/verify.sh
```
