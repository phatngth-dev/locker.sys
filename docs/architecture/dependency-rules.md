# Dependency Rules

Status: Proposed. Evidence status: Proposed. The scaffold records each rule, its normative lockerhub source, and the repository check that enforces or will enforce it.

Source: lockerhub document `05-architecture/module-and-dependency-rules.md` (RUL-01 to RUL-18). The lockerhub record owns normative wording and review status; this document maps the rules to repository structure and checks.

## Rule map

| Rule | Summary | Repository check |
|---|---|---|
| RUL-01 | Surface isolation. Surface handlers depend on module CMD and QRY contracts only, with zero direct table, controller, broker, or provider access. | `DependencyRuleTests.Surface_projects_reference_only_module_contracts` scans surface project references. Namespace and call scans land with surface code. |
| RUL-02 | Kernel foundation and entry order. MOD-01 depends on zero modules. MOD-13 and MOD-15 depend on MOD-01. Authentication and tenant resolution run before handler bodies. | `DependencyRuleTests.Kernel_projects_reference_zero_custody_or_support_modules`; pipeline tests land with host middleware. |
| RUL-03 | Allowed direction. Custody and support modules reference kernel contracts and their own module. Kernel modules reference zero custody or support modules. | `Kernel_projects_reference_zero_custody_or_support_modules` and `Custody_and_support_projects_reference_only_kernel_contracts_or_own_module`. |
| RUL-04 | Device leg isolation. Only MOD-02 and MOD-04 `.Device` adapters issue door commands and intake hardware observations. | `Only_device_adapter_projects_reference_mqttnet`; call scans and gateway integration tests land with device code. |
| RUL-05 | Acyclic code references. No module reference cycle. Event-mediated feedback exists only for the three named pairs. | `Module_reference_graph_is_acyclic`; contract registry diff lands with contracts. |
| RUL-06 | One writer per store. Each aggregate table has one owning module. Custody modules share zero tables. | Schema ownership test lands with the first persistence slice. |
| RUL-07 | Zero universal item entity across MOD-05 to MOD-09. | Model and schema scan lands with custody aggregates. |
| RUL-08 | Cross-context contracts. Cross-module interaction uses named CMD, QRY, and EVT contracts. No foreign aggregate navigation. Partner payload types stay in MOD-14. | Reference boundary scan and type scan land with module contracts. |
| RUL-09 | Tenant scope on every aggregate table, enforced with PostgreSQL RLS; three named exceptions only. | Cross-tenant integration tests and schema scan land with persistence. |
| RUL-10 | MOD-14 anti-corruption layer. Integrations holds connector and registration state, zero domain lifecycle state. | Schema and namespace scan lands with MOD-14 code. |
| RUL-11 | Pricing and billing split. MOD-10 depends on MOD-15 price facts; MOD-15 depends on zero facts from MOD-10. | Reference scan lands with MOD-15 contracts. |
| RUL-12 | Webhook split. MOD-14 owns registration and secrets; MOD-12 owns dispatch and delivery history. | Schema and write-path scan lands with webhook slices. |
| RUL-13 | Maintenance split. MOD-11 owns work orders; MOD-06 owns asset maintenance attributes. | Write-path scan and maintenance flow test land with those modules. |
| RUL-14 | Provisional MOD-03 to MOD-04 eligibility-read edge remains Proposed. MOD-03 writes zero credential state. | Contract usage scan and assignment denial test land with assignment slices. |
| RUL-15 | One local transaction per aggregate root; cross-aggregate steps use events and compensating commands. Hardware and provider steps complete only on confirmation. | Handler transaction inspection and flow tests land with persistence. |
| RUL-16 | Sync and async discipline. Sync handlers wait on zero notification, telemetry append, or settlement. Async consumers deduplicate before side effects. | Replay tests and handler scans land with event consumers. |
| RUL-17 | CQRS vertical slices. One feature slice lives in one owning module; read slices write zero state. | Slice inventory inspection lands with feature code. |
| RUL-18 | External contract boundary. Provider contracts stay Unknown until evidence exists; provider adapter types stay in owning modules. | Provider type scan lands as provider adapters are added. |

## Reconciled code-reference matrix

Edges are written in depends-on form. `Contracts` means the provider's `.Contracts` project is the reference target unless the rule requires an event-mediated flow only.

| Consumer | Allowed providers |
|---|---|
| MOD-01 Tenants | None (foundation) |
| MOD-02 Facilities | MOD-01 |
| MOD-03 AssignmentEngine | MOD-02; MOD-04 eligibility read (RUL-14, provisional) |
| MOD-04 AccessCredentials | MOD-01 |
| MOD-05 Parcels | MOD-02, MOD-03 |
| MOD-06 ItAssets | MOD-02, MOD-04 |
| MOD-07 Evidence | MOD-02, MOD-04 |
| MOD-08 Keys | MOD-02, MOD-04 |
| MOD-09 Rentals | MOD-02, MOD-10 |
| MOD-10 Billing | MOD-01; MOD-15 price facts (RUL-11) |
| MOD-11 Maintenance | MOD-02; MOD-06 asset facts (RUL-13) |
| MOD-12 Notifications | MOD-01; domain events from MOD-05 to MOD-09 |
| MOD-13 IdentityUsers | MOD-01 |
| MOD-14 Integrations | MOD-01; domain events from MOD-05 to MOD-09 through MOD-12 dispatch |
| MOD-15 PricingPlans | MOD-01; zero reference to MOD-10 |

The three event-mediated feedback pairs are MOD-11 completion to MOD-06, MOD-10 charge and payment facts to MOD-09, and MOD-12 delivery facts to publishing domain modules. Each direction travels on a separate named contract.

## Build enforcement status

Currently enforced by `tests/Architecture.Tests/DependencyRuleTests.cs`:

- Kernel projects hold zero custody or support module references.
- Custody and support projects reference kernel `.Contracts` projects or their own module only.
- Surface projects reference module `.Contracts` projects only and no persistence, messaging, or testing building blocks.
- Only `.Device` projects reference `MQTTnet`.
- The module project reference graph is acyclic.

Still Proposed until module code exists: namespace and type scans, schema ownership and tenant-scope scans, contract registry diff, slice inspection, and integration and replay tests listed in the lockerhub enforcement table. A violation is a defect; an exception requires a superseding decision record naming rule ID, scope, accountable role, reviewers, and review date.

## Related records

- `docs/architecture/module-map.md`
- `docs/architecture/project-structure.md`
- `docs/guides/testing.md`
