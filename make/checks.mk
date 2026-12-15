# ── Block: checks ──────────────────────────────────────────────────────────────
# Engine : scripts/checks/main.go (Go, stdlib only) — this block only forwards.
#          JSON validity, Markdown links, tracked-artifact hygiene, and
#          absolute-path scans. No Python anywhere in the workflow.

## check-json: Parse every JSON file under contracts/, apps/office-web/, packages/ (tsconfig JSONC excluded)
check-json:
	go run scripts/checks/main.go json

## check-links: Verify every relative Markdown link in docs/ resolves to a real path
check-links:
	go run scripts/checks/main.go links

## check-artifacts: Fail if a locally generated artifact directory is tracked by git
check-artifacts:
	go run scripts/checks/main.go artifacts

## check-paths: Fail if committed Markdown contains a workstation absolute path
check-paths:
	go run scripts/checks/main.go absolute-paths

## check-docs: Documentation hygiene = links + absolute paths
check-docs: check-links check-paths

## check-contracts: Contract hygiene = JSON validity under contracts/ and the frontend workspace
check-contracts: check-json

## check-arch: Architecture suite as a repository check (alias of test-arch)
check-arch: test-arch

## check-all: Run every Go repository check (json + links + artifacts + paths)
check-all:
	go run scripts/checks/main.go all

.PHONY: check-json check-links check-artifacts check-paths check-docs check-contracts check-arch check-all
