# Building Blocks Concepts

Status: Proposed. Evidence status: Proposed for LockSys rules; library API facts in the Verified sources section were checked against Context7 and Firecrawl on 2026-12-15.

This record explains what each building block project in `src/BuildingBlocks/` (plus `src/ServiceDefaults/`) is for, which concepts it owns, which verified library mechanisms it will use, and which projects may reference it. Lockerhub owns the normative rules (RUL-01 to RUL-18 in `docs/architecture/dependency-rules.md`); this document maps those rules to concrete project concepts.

## Overview

| Block | Project | Owns (concepts) | Consumed by |
|---|---|---|---|
| Contracts | `src/BuildingBlocks/LockSys.BuildingBlocks.Contracts` | Event envelope, aggregate reference, dedup identities (`eventId`, `commandId`, `correlationId`), tenant scope key, CMD/QRY/EVT naming | Every module, surface, and host |
| Tenancy | `src/BuildingBlocks/LockSys.BuildingBlocks.Tenancy` | Tenant resolution, current-tenant context, PostgreSQL RLS session setting | Hosts, modules, surfaces (context read only) |
| Identity | `src/BuildingBlocks/LockSys.BuildingBlocks.Identity` | Authentication abstraction, claim concepts, authorization entry order | Hosts, surfaces |
| Messaging | `src/BuildingBlocks/LockSys.BuildingBlocks.Messaging` | Internal-leg transport concepts: durable outbox/inbox, dedup before side effects, envelope reuse | Modules, hosts, worker |
| Persistence | `src/BuildingBlocks/LockSys.BuildingBlocks.Persistence` | EF Core conventions, per-module DbContext guidance, migration and RLS SQL placement | Modules, migrator, hosts |
| Testing | `src/BuildingBlocks/LockSys.BuildingBlocks.Testing` | Shared test fixtures and builders for module and integration tests | Test projects only |
| ServiceDefaults | `src/ServiceDefaults/LockSys.ServiceDefaults` | OpenTelemetry, health checks, resilience defaults | Hosts |

Reference direction: building blocks reference Contracts or nothing. No building block references a module, surface, or host. Surfaces may reference Contracts, Tenancy (context), and Identity only; the architecture tests reject surface references to Persistence, Messaging, or Testing.

## 1. Contracts — envelope and identities

Concepts:

- One shared envelope for every cross-context fact. Fields follow `contracts/events/event-envelope.schema.json`: `eventId`, `eventType` (EVT-01 to EVT-12, EVT-013 to EVT-018), nullable `tenantId` (platform-scope events carry null), `aggregate` (`aggregateType`, `aggregateId`, `aggregateVersion`), `occurredAt`, `recordedAt`, `correlationId`, optional `causationId`, `schemaVersion`, and open `payload`.
- Three distinct identities, never conflated:
  - `eventId`: one per event append. The producer generates it once and reuses it across retries and redelivery of the same fact; a new fact gets a new ID. Consumers dedup on it.
  - `commandId`: dedup identity for commands. A duplicate delivery actuates zero additional times.
  - `correlationId`: one per business attempt. It joins the authorization record, command, ack, sensor evidence, and completion record. A human reissue after timeout receives a new correlation ID.
- Tenant scope key travels on every CMD, QRY, and EVT payload (RUL-09).
- Evolution: additive payload changes stay inside one `schemaVersion`; breaking changes bump the version. Consumers ignore unknown payload fields inside a version.

Scaffold state: `EventEnvelope` and `AggregateReference` records now exist under `Envelope/`. Per-type CMD/QRY payload records land with module contracts.

## 2. Tenancy — resolution and row-level security

Concepts:

- Entry order (RUL-02): MOD-13 authentication, then MOD-01 tenant resolution, then the handler body. A failed check stops the handler with zero domain writes.
- The resolved tenant flows through a scoped `ITenantContext` (see `TenantScope` in the Tenancy project). Request handlers never accept a tenant ID from an untrusted source.
- Database enforcement is PostgreSQL row-level security, not application filtering alone:
  - Each aggregate table enables RLS with a policy comparing its tenant scope column to the session setting, for example `USING ("TenantId" = NULLIF(current_setting('app.tenant_id', true), ''))`.
  - A scoped EF Core `DbConnectionInterceptor` sets `app.tenant_id` from the tenant context on each connection (`set_config`), so EF queries, raw SQL, and background jobs all run under the same policy.
  - The application connects with a role that does not own the tables and cannot bypass RLS; table owners bypass policies unless `FORCE ROW LEVEL SECURITY` is set, which silently disables isolation.
  - EF global query filters are defense-in-depth only: `.IgnoreQueryFilters()`, raw SQL, and non-EF data paths bypass them, while RLS applies to every query path.
- Verified library fact: the Npgsql EF Core provider generates no RLS policy DDL. Policies are hand-written SQL (`migrationBuilder.Sql(...)`) inside migrations. See Verified sources.
- RUL-09 exceptions (only three): tenant slug uniqueness at platform scope (MOD-01), AGG-11 pre-binding staging at platform scope, and MOD-15 catalogue access through a platform-scoped versioned plan reference.

## 3. Identity — authentication abstraction

Concepts:

- JWT bearer abstraction only. No identity provider package is referenced; the provider choice stays Unknown/Undecided with the Security Engineer and System Architect.
- Authentication runs before tenant resolution on every request (RUL-02). Unauthenticated and cross-tenant requests produce zero handler writes.
- Claim concepts (tenant scope, subject, roles/permissions) stay Proposed until the provider decision records real claim mappings. No provider-specific types leak into modules or surfaces.

## 4. Messaging — two legs, durable handling

Concepts:

- Two transports, never mixed (lockerhub messaging topology):
  - Device leg: MQTT 5 through the real broker, canonical topic tree, referenced only by the MOD-02/MOD-04 `.Device` projects (MQTTnet 5.2.0.1603 in the package baseline).
  - Internal leg: RabbitMQ between modules/worker. Cross-module interaction uses named CMD/QRY/EVT contracts (RUL-08); event subscriptions create zero code references.
- Durable handling concepts (verified against WolverineFx 7.1.1 in the package baseline):
  - Publish through a durable outbox so the business write and the outgoing fact commit together (`PublishAllMessages().ToRabbitQueue(...).UseDurableOutbox()`).
  - Every listener runs a durable inbox; consumers dedup on `eventId`/`commandId`/provider reference before each side effect (RUL-16). Duplicate side effects per identity must stay zero in replay tests.
  - Transport auto-provisioning (`UseRabbitMq(...).AutoProvision()`) declares queues, exchanges, and bindings from code; named connections integrate with Aspire service discovery.
- Open decision: MediatR 15.0.0 versus WolverineFx 7.1.1 for CQRS dispatch carries a licensing review. The baseline lists both versions in `Directory.Packages.props`; production code references neither yet. Messaging concepts above (outbox/inbox, dedup) hold under either choice.

## 5. Persistence — EF Core conventions

Concepts:

- EF Core 10.0.16 with Npgsql.EntityFrameworkCore.PostgreSQL 10.0.4 (central package management). One DbContext and schema per module; one writer per aggregate table (RUL-06); checksum of ownership is enforced by schema scan once persistence lands.
- RLS policies are migration SQL (see Tenancy). Migrations run through `tools/DbMigrator` in CI and AppHost startup.
- Transaction boundary is one aggregate root per local transaction (RUL-15); cross-aggregate steps travel as events plus compensating commands. A command issue record completes zero physical or financial step.
- High-volume telemetry appends to the observation store (TimescaleDB in the local compose stack) outside AGG-11 child records; threshold breaches raise work-order and alert events.

## 6. Testing — shared fixtures

Concepts:

- xUnit 2.9.3 suites per level (`tests/Architecture.Tests`, `Unit.Tests`, `Contract.Tests`, `Integration.Tests`, `E2E.Tests`).
- Testcontainers.PostgreSql 4.17.0 (baseline) provides PostgreSQL for L2 tests; Redis, RabbitMQ, and Mosquitto containers follow the same pattern.
- Time flows through `TimeProvider`; tests never sleep-loop to simulate timeouts.
- `LockSys.BuildingBlocks.Testing` will hold shared fixtures (tenant context builders, envelope factories, container helpers). Surfaces must never reference it (architecture test enforced).

## 7. ServiceDefaults — observability baseline

Concepts:

- `AddServiceDefaults()` registers OpenTelemetry (1.22.0 baseline), health checks, and resilience defaults for hosts. `LockSys.Api` already calls it.
- Aspire service discovery names define inter-service addresses in development; production discovery stays Unknown under C-06.

## Verified sources (accessed 2026-12-15)

| Claim used above | Source |
|---|---|
| Npgsql EF Core migrations generator emits no RLS policy DDL; policies require hand-written SQL | Context7 library `/npgsql/efcore.pg`, `NpgsqlMigrationsSqlGenerator` documentation |
| EF Core + Npgsql provider versions and capabilities | Context7 library `/npgsql/efcore.pg` (v10.0.3 listed) and `/websites/learn_microsoft_en-us_ef_core` |
| Wolverine RabbitMQ: `UseRabbitMq`, `AutoProvision`, durable outbox/inbox policies, named connections | Context7 library `/websites/wolverinefx_net`, RabbitMQ transport and publishing guides |
| RLS pattern: policy in migration SQL, `DbConnectionInterceptor` with `set_config('app.tenant_id')`, non-owner role, query-filter bypass traps | Firecrawl web search result: PostgreSQL Row-Level Security with EF Core (thecodeman.net), retrieved 2026-12-15 |
| Envelope fields, identities, evolution rules | `contracts/events/event-envelope.schema.json` (copied from lockerhub EVT-CAT) |
| Package versions (EF Core 10.0.16, Npgsql 10.0.4, MQTTnet 5.2.0.1603, WolverineFx 7.1.1, MediatR 15.0.0, xUnit 2.9.3, Testcontainers 4.17.0) | `Directory.Packages.props` |

Library documentation proves library behavior only. LockSys statuses stay Proposed until decision records and test evidence exist.

## Related records

- `docs/architecture/dependency-rules.md`
- `docs/architecture/project-structure.md`
- `docs/architecture/module-map.md`
- `docs/guides/testing.md`
- `contracts/README.md`
