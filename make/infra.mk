# ── Block: infra ───────────────────────────────────────────────────────────────
# Stack  : deploy/compose/docker-compose.dev.yml — PostgreSQL/TimescaleDB,
#          Redis, RabbitMQ, Mosquitto, MinIO with health checks.
# Policy : local development fallback ONLY (dev credentials). Production
#          hosting stays undecided under C-06; see docs/guides/deployment.md.

COMPOSE := docker compose -f deploy/compose/docker-compose.dev.yml

## infra-up: Start the local Compose stack detached (postgres/redis/rabbitmq/mosquitto/minio)
infra-up:
	$(COMPOSE) up -d

## infra-down: Stop the local Compose stack (volumes preserved)
infra-down:
	$(COMPOSE) down

## infra-ps: Show local Compose stack status
infra-ps:
	$(COMPOSE) ps

## run-infra: Alias for infra-up (start infrastructure for run targets)
run-infra: infra-up

## clean-infra: Alias for infra-down (stop infrastructure)
clean-infra: infra-down

.PHONY: infra-up infra-down infra-ps run-infra clean-infra
