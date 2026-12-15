# ADR-I-003: Aspire for Local Development Only

Status: Proposed. Evidence status: Proposed. Date: 2026-12-15.

## Context

Local development needs one command that starts PostgreSQL, Redis, RabbitMQ, the MQTT broker, the API and worker hosts, the simulator, and the frontend surfaces with service discovery and health checks. Production hosting is a separate open question: lockerhub contradiction C-06 records cloud-only hosting against self-hosted options, and issue DEC-P00-03 asks the sponsor to settle the mode. The lockerhub hosting record (ADR-018) proposes a dual-mode hold until that ruling.

## Decision

Use .NET Aspire (`src/AppHost/LockSys.AppHost`) for local development orchestration only. The Docker Compose file under `deploy/compose/` is the local fallback. Neither mechanism is a production deployment topology, and neither selects a cloud provider, a Kubernetes distribution, or a hosting mode.

`deploy/helm/` and `deploy/k8s/` stay as blocked placeholders until DEC-P00-03 lands.

## Options considered

| Option | Trade-off | Outcome |
|---|---|---|
| Aspire AppHost for local dev, Compose as fallback | Code-first orchestration, service discovery, health endpoints, one local run model. Requires a container runtime. | Chosen |
| Docker Compose only | Simple and language-agnostic. Duplicates service wiring outside the .NET graph. | Kept as fallback |
| Aspire as the production deployment mechanism | Couples the production topology to a development tool and preempts C-06. | Rejected |

## Consequences

- Developers run the simulated estate locally with no hardware and no facility.
- Production deployment design, sizing, and runbooks stay Unknown until DEC-P00-03.
- Container images and configuration stay portable across the two candidate profiles (cloud Kubernetes and self-hosted containers) so a late ruling strands no build artefact.
- Compose credentials are local-development only and must never reach a shared environment.

## Follow-ups

- Sponsor records DEC-P00-03 (hosting mode or tenant segments per mode).
- Then record per-profile sizing, trust boundaries, and deployment manifests under a superseding ADR.
