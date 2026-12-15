# Module Map

Status: Proposed. Evidence status: Proposed. The scaffold defines project boundaries and contracts only; zero module feature is implemented.

The 15 modules in this repository map one-to-one to MOD-01 to MOD-15 in the lockerhub documentation set. FR ranges are listed for navigation; lockerhub owns the requirement text and acceptance criteria.

| MOD | Module | Tier | FR range | Implementation project | Contracts project | Device adapter | Lockerhub module record |
|---|---|---|---|---|---|---|---|
| MOD-01 | Tenants | Kernel | FR-001 to FR-007 | `src/Modules/LockSys.Modules.Tenants` | `src/Modules/LockSys.Modules.Tenants.Contracts` | None | `05-projects/locksys/modules/tenants.md` |
| MOD-02 | Facilities | Kernel + device leg | FR-008 to FR-011 | `src/Modules/LockSys.Modules.Facilities` | `src/Modules/LockSys.Modules.Facilities.Contracts` | `src/Modules/LockSys.Modules.Facilities.Device` | `05-projects/locksys/modules/facilities.md` |
| MOD-03 | Assignment Engine | Kernel | FR-012 to FR-017 | `src/Modules/LockSys.Modules.AssignmentEngine` | `src/Modules/LockSys.Modules.AssignmentEngine.Contracts` | None | `05-projects/locksys/modules/assignment-engine.md` |
| MOD-04 | Access Credentials | Kernel + device leg | FR-018 to FR-024 | `src/Modules/LockSys.Modules.AccessCredentials` | `src/Modules/LockSys.Modules.AccessCredentials.Contracts` | `src/Modules/LockSys.Modules.AccessCredentials.Device` | `05-projects/locksys/modules/access-credentials.md` |
| MOD-05 | Parcels | Custody | FR-025 to FR-030 | `src/Modules/LockSys.Modules.Parcels` | `src/Modules/LockSys.Modules.Parcels.Contracts` | None | `05-projects/locksys/modules/parcels.md` |
| MOD-06 | IT Assets | Custody | FR-031 to FR-036 | `src/Modules/LockSys.Modules.ItAssets` | `src/Modules/LockSys.Modules.ItAssets.Contracts` | None | `05-projects/locksys/modules/it-assets.md` |
| MOD-07 | Evidence | Custody | FR-037 to FR-042 | `src/Modules/LockSys.Modules.Evidence` | `src/Modules/LockSys.Modules.Evidence.Contracts` | None | `05-projects/locksys/modules/evidence.md` |
| MOD-08 | Keys | Custody | FR-043 to FR-048 | `src/Modules/LockSys.Modules.Keys` | `src/Modules/LockSys.Modules.Keys.Contracts` | None | `05-projects/locksys/modules/keys.md` |
| MOD-09 | Rentals | Custody | FR-049 to FR-054 | `src/Modules/LockSys.Modules.Rentals` | `src/Modules/LockSys.Modules.Rentals.Contracts` | None | `05-projects/locksys/modules/rentals.md` |
| MOD-10 | Billing | Support | FR-055 to FR-060 | `src/Modules/LockSys.Modules.Billing` | `src/Modules/LockSys.Modules.Billing.Contracts` | None | `05-projects/locksys/modules/billing.md` |
| MOD-11 | Maintenance | Support | FR-061 to FR-066 | `src/Modules/LockSys.Modules.Maintenance` | `src/Modules/LockSys.Modules.Maintenance.Contracts` | None | `05-projects/locksys/modules/maintenance.md` |
| MOD-12 | Notifications | Support | FR-067 to FR-072 | `src/Modules/LockSys.Modules.Notifications` | `src/Modules/LockSys.Modules.Notifications.Contracts` | None | `05-projects/locksys/modules/notifications.md` |
| MOD-13 | Identity and Users | Kernel | FR-073 to FR-078 | `src/Modules/LockSys.Modules.IdentityUsers` | `src/Modules/LockSys.Modules.IdentityUsers.Contracts` | None | `05-projects/locksys/modules/identity-users.md` |
| MOD-14 | Integrations | Support | FR-079 to FR-084 | `src/Modules/LockSys.Modules.Integrations` | `src/Modules/LockSys.Modules.Integrations.Contracts` | None | `05-projects/locksys/modules/integrations.md` |
| MOD-15 | Pricing Plans | Kernel | FR-085 to FR-090 | `src/Modules/LockSys.Modules.PricingPlans` | `src/Modules/LockSys.Modules.PricingPlans.Contracts` | None | `05-projects/locksys/modules/pricing-plans.md` |

## Tier summary

| Tier | Modules | Dependency direction |
|---|---|---|
| Kernel | MOD-01, MOD-02, MOD-03, MOD-04, MOD-13, MOD-15 | MOD-01 is the foundation. MOD-13 and MOD-15 depend on MOD-01. Kernel modules hold zero references to custody or support modules. |
| Custody and support | MOD-05 to MOD-12, MOD-14 | Reference kernel contracts and their own module; return side effects through events or commands to the owning module. |
| Device leg | MOD-02 `.Device`, MOD-04 `.Device` | Sole path for commands to controllers and observations from controllers and readers. |
| Surface | `src/Surfaces/*` | Reference module contracts only. Hold zero domain state. |

## Module boundaries that must stay visible

- MOD-05 to MOD-09 each own a separate custody root: parcel custody, rental agreement, key custody, IT asset custody, and evidence item. No shared universal item entity or lifecycle spans them.
- MOD-10 owns metering application, invoices, charges, credits, refunds, and receipts. MOD-15 owns plan definitions, features, pricing models, discounts, and price facts. MOD-15 holds zero dependency on MOD-10.
- MOD-14 owns endpoint registration, event filters, signing secrets, API keys, and connector configuration. MOD-12 owns notification and webhook dispatch runs and delivery history.
- MOD-11 owns work orders. MOD-06 owns asset maintenance attributes and raises preventive request facts; MOD-11 returns completion facts.

## Related records

- `docs/architecture/dependency-rules.md`
- `docs/traceability/requirements-map.md`
- `docs/architecture/decisions/ADR-I-002-monorepo-layout.md`
