# ADR-I-004: Simulator-First Testing

Status: Proposed. Evidence status: Proposed. Date: 2026-12-15.

## Context

LockSys actuates physical doors through locker controllers, but no bench hardware, lab, or pilot site exists yet. The lockerhub hardware test plan defines five evidence levels: L0 device profile review, L1 simulator contract tests, L2 gateway integration tests, L3 hardware-in-the-loop bench tests, and L4 field pilot acceptance. Its promotion rule is strict: a simulator PASS records software evidence at L1 or L2 and zero hardware evidence.

## Decision

Build `LockerSim` as a wire-level MQTT peer that speaks the canonical topic tree (`locksys/{tenantId}/{facilityId}/{lockerId}/{telemetry|state|command|ack}`) through the real broker and the real device gateway. Integration tests publish and subscribe over MQTT exactly like a controller; they never call domain handlers directly to fake device evidence.

Simulator results are labelled L1/L2 software evidence only. No hardware requirement is marked Verified or Tested from a simulator run. L3 bench and L4 pilot work stays Blocked until device profiles, bench units, and entry gates exist.

## Options considered

| Option | Trade-off | Outcome |
|---|---|---|
| Wire-level MQTT simulator through the real broker and gateway | Proves topics, QoS handling, correlation joins, dedup, expiry, retained state, and Last Will behavior. Cannot prove actuation, sensor resolution, or jam mechanics. | Chosen for L1/L2 |
| In-process fake controller at the handler boundary | Fast unit tests, but bypasses broker, ACL, serialization, and correlation logic. | Rejected for integration evidence; allowed inside unit tests only |
| Wait for hardware before testing device flows | Blocks all device-leg implementation. | Rejected |

## Consequences

- Device-leg development proceeds now against recorded fault scenarios mapped to HIL-01 to HIL-17.
- Every simulator run record carries simulator version, configuration identifier, seed, and per-case outcomes.
- A configuration change without a version change supersedes prior run records.
- Physical claims (door, latch, occupancy, tamper, reader behavior per model) stay Unknown until L0 profile review and L3/L4 run records exist.

## Follow-ups

- Complete the LockerSim MQTT client loop, enrollment, and fault injectors.
- Add broker-backed integration tests with Testcontainers for PostgreSQL, Redis, RabbitMQ, and Mosquitto.
- Keep L3/L4 procedures ready and Blocked; never promote simulator evidence.
