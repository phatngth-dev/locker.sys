# Deployment Guide

Status: Proposed. Production deployment is undecided under lockerhub contradiction C-06 (cloud-only versus self-hosted). This guide records the local-development mechanisms only and approves no production topology, provider, or distribution. See `docs/architecture/decisions/ADR-I-003-aspire-dev-only.md`.

## Local development (approved for dev only)

| Path | Mechanism | Use |
|---|---|---|
| `src/AppHost/LockSys.AppHost` | .NET Aspire AppHost | Local orchestration of infrastructure, API, worker, simulator, seed, and frontends with service discovery and health checks |
| `deploy/compose/docker-compose.dev.yml` | Docker Compose | Infrastructure fallback: PostgreSQL/TimescaleDB, Redis, RabbitMQ, Mosquitto, MinIO with health checks |

```bash
dotnet run --project src/AppHost/LockSys.AppHost
docker compose -f deploy/compose/docker-compose.dev.yml up -d
```

Compose values (`locksys_dev_only` passwords, published ports) are disposable local-development credentials. Never deploy them to a shared or production environment.

## Blocked placeholders

| Path | State |
|---|---|
| `deploy/helm/` | Blocked by C-06. No chart lands until the sponsor records DEC-P00-03. |
| `deploy/k8s/` | Blocked by C-06. No manifests land until the sponsor records DEC-P00-03. |

## Portability rule until C-06 closes

- One container image rule across candidate profiles: cloud Kubernetes and self-hosted containers build from the same images with profile configuration at deploy time.
- No cloud account, Kubernetes distribution, or hosting region is approved by this scaffold.
- Capacity, cost, data-residency, and procurement claims stay Unknown until a ruling and a measured workload exist.

## Gate

Owner: Sponsor with System Architect (DEC-P00-03). Effect of the ruling: record the mode (or tenant segments per mode) in a superseding ADR, then add per-profile sizing, trust boundaries, manifests, and runbooks. Until then, production deployment statements in this repository remain Proposed or Unknown.
