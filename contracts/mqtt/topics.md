# LockSys MQTT Topics

Status: Proposed. Derived from the lockerhub device protocol and event catalog.

## Canonical topic tree

```text
locksys/{tenantId}/{facilityId}/{lockerId}/telemetry
locksys/{tenantId}/{facilityId}/{lockerId}/state
locksys/{tenantId}/{facilityId}/{lockerId}/command
locksys/{tenantId}/{facilityId}/{lockerId}/ack
```

The device-keyed `locksys/v1/{tenantId}/{deviceId}/...` tree is a recorded rejected alternative. One controller never runs over two trees.

## Leaves and payload schemas

| Leaf | Direction | Payload families | Schema |
|---|---|---|---|
| `command` | Down | Device command for one locker | `command.schema.json` |
| `ack` | Up | Acknowledgement or rejection for one command identifier | `ack.schema.json` |
| `telemetry` | Up | Door and latch reports, occupancy reports, heartbeats, firmware reports, tamper and alert episodes | `door-report.schema.json`, `occupancy-report.schema.json`, `heartbeat.schema.json`, `firmware-report.schema.json`, `alert.schema.json` |
| `state` | Up | Retained connectivity and firmware summary | `status.schema.json` |

## Broker and transport rules

- MQTT 5 with mutual TLS per controller. The broker binds each client certificate to one tenant, one facility, and an enumerated locker set.
- The topic segments and payload identifiers must agree with the certificate binding. A mismatch is rejected and audited.
- Commands are never retained. The `state` leaf is the single retained family. Acknowledgements, alerts, and telemetry are not retained.
- QoS is a transport property and never equals exactly-once business effect. Consumers dedup on `eventId`; commands dedup on `commandId`; business effects dedup on `correlationId` and the owning aggregate identity.
- Expired commands never actuate a door. Receipt-side expiry support stays Unknown per device model until device profile evidence exists.
- Additive payload fields stay inside one `schemaVersion`. Breaking changes bump `schemaVersion` and follow the lockerhub schema evolution rules.
