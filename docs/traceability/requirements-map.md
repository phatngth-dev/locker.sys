# Requirements Traceability Map

Status: Proposed. Evidence status: Proposed. Zero requirement is implemented by this scaffold.

The lockerhub documentation set owns requirement text, acceptance criteria, and approval status. This map records only the repository placement of each requirement group: module, projects, and FR range. Requirement counts preserved from lockerhub: 90 FR rows (FR-001 to FR-090), 15 modules.

## FR range to module to project

| FR range | Module | Tier | Implementation project | Contracts project |
|---|---|---|---|---|
| FR-001 to FR-007 | MOD-01 Tenants | Kernel | `src/Modules/LockSys.Modules.Tenants` | `src/Modules/LockSys.Modules.Tenants.Contracts` |
| FR-008 to FR-011 | MOD-02 Facilities | Kernel + device leg | `src/Modules/LockSys.Modules.Facilities` | `src/Modules/LockSys.Modules.Facilities.Contracts` (+ `.Device` adapter) |
| FR-012 to FR-017 | MOD-03 Assignment Engine | Kernel | `src/Modules/LockSys.Modules.AssignmentEngine` | `src/Modules/LockSys.Modules.AssignmentEngine.Contracts` |
| FR-018 to FR-024 | MOD-04 Access Credentials | Kernel + device leg | `src/Modules/LockSys.Modules.AccessCredentials` | `src/Modules/LockSys.Modules.AccessCredentials.Contracts` (+ `.Device` adapter) |
| FR-025 to FR-030 | MOD-05 Parcels | Custody | `src/Modules/LockSys.Modules.Parcels` | `src/Modules/LockSys.Modules.Parcels.Contracts` |
| FR-031 to FR-036 | MOD-06 IT Assets | Custody | `src/Modules/LockSys.Modules.ItAssets` | `src/Modules/LockSys.Modules.ItAssets.Contracts` |
| FR-037 to FR-042 | MOD-07 Evidence | Custody | `src/Modules/LockSys.Modules.Evidence` | `src/Modules/LockSys.Modules.Evidence.Contracts` |
| FR-043 to FR-048 | MOD-08 Keys | Custody | `src/Modules/LockSys.Modules.Keys` | `src/Modules/LockSys.Modules.Keys.Contracts` |
| FR-049 to FR-054 | MOD-09 Rentals | Custody | `src/Modules/LockSys.Modules.Rentals` | `src/Modules/LockSys.Modules.Rentals.Contracts` |
| FR-055 to FR-060 | MOD-10 Billing | Support | `src/Modules/LockSys.Modules.Billing` | `src/Modules/LockSys.Modules.Billing.Contracts` |
| FR-061 to FR-066 | MOD-11 Maintenance | Support | `src/Modules/LockSys.Modules.Maintenance` | `src/Modules/LockSys.Modules.Maintenance.Contracts` |
| FR-067 to FR-072 | MOD-12 Notifications | Support | `src/Modules/LockSys.Modules.Notifications` | `src/Modules/LockSys.Modules.Notifications.Contracts` |
| FR-073 to FR-078 | MOD-13 Identity and Users | Kernel | `src/Modules/LockSys.Modules.IdentityUsers` | `src/Modules/LockSys.Modules.IdentityUsers.Contracts` |
| FR-079 to FR-084 | MOD-14 Integrations | Support | `src/Modules/LockSys.Modules.Integrations` | `src/Modules/LockSys.Modules.Integrations.Contracts` |
| FR-085 to FR-090 | MOD-15 Pricing Plans | Kernel | `src/Modules/LockSys.Modules.PricingPlans` | `src/Modules/LockSys.Modules.PricingPlans.Contracts` |

## Surface placement

| Surface project | Frontend or host | Consumes |
|---|---|---|
| `src/Surfaces/LockSys.Surfaces.WebOffice` | `apps/office-web` (Angular backoffice + PWA) | Module CMD/QRY contracts via platform API |
| `src/Surfaces/LockSys.Surfaces.Kiosk` | `apps/kiosk` (Uno Platform, C# Markup + MVVM) | Module CMD/QRY contracts via platform API |
| `src/Surfaces/LockSys.Surfaces.Mobile` | `apps/customer-mobile`, `apps/courier-mobile` (stubs, C-07) | Module CMD/QRY contracts via platform API |
| `src/Surfaces/LockSys.Surfaces.PartnerApi` | `contracts/openapi/partner-api.yaml` consumers | MOD-14 partner contracts |
| `src/Surfaces/LockSys.Surfaces.DeviceGateway` | `tools/LockerSim` peer in tests | MOD-02/MOD-04 device adapters, canonical MQTT tree |

## Interface and hardware trace

| Group | Repository placement | Evidence ceiling |
|---|---|---|
| EVT-01 to EVT-12 event families | `contracts/events/event-envelope.schema.json`, module `.Contracts` projects | L1 schema validation today |
| CMD-01 to CMD-09 device/domain commands | `contracts/mqtt/command.schema.json`, MOD-02/MOD-04 `.Device` adapters | L1/L2 simulator and gateway tests (planned) |
| DEV-001 to DEV-017 device requirements | LockerSim scenarios, device gateway | L1/L2 software only; L3/L4 Blocked |
| HIL-01 to HIL-17 hardware test rows | `tools/LockerSim/Faults`, `docs/guides/simulator.md` mapping | Not run on hardware; simulator legs prove L1/L2 only |

## Open contradictions carried

- C-06 hosting mode: production deployment undecided; Aspire is dev-only, Helm/Kubernetes placeholders blocked. See `docs/guides/deployment.md`.
- C-07 mobile scope: native versus PWA unresolved; mobile app folders are README stubs.

## Related records

- `docs/architecture/module-map.md`
- `docs/architecture/dependency-rules.md`
- `docs/guides/testing.md`
- `contracts/README.md`
