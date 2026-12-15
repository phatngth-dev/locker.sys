# Contributing to locker.sys

LockSys implementation follows the architecture recorded in the lockerhub documentation repository. Read `docs/architecture/project-structure.md`, `docs/architecture/module-map.md`, and `docs/guides/local-development.md` before opening a change.

## Branches

Use one branch per change with a conventional prefix:

| Prefix | Use |
|---|---|
| `feat/<topic>` | New product capability or scaffold |
| `fix/<topic>` | Defect repair |
| `docs/<topic>` | Architecture records, ADRs, guides, traceability |
| `chore/<topic>` | Build, tooling, repository hygiene |

## Commits

Format: `<type>(<scope>): <imperative summary>`

- Max 72 characters, no period, no emoji, no AI attribution.
- Write a body only for non-obvious why, breaking changes, or reversions.
- Stage explicit paths. Never stage untracked local archives or generated working files.

## Change checklist

1. Module placement matches `docs/architecture/module-map.md` and the tier rules.
2. Dependency rules RUL-01 to RUL-18 hold; architecture tests pass.
3. Contract changes update `contracts/` and cite their lockerhub provenance.
4. Tests carry the correct level trait: unit, L1 contract, L2 gateway integration, or L3/L4 hardware.
5. Simulator results are labelled software evidence only.
6. Documentation status labels use the lockerhub evidence vocabulary.
7. `bash scripts/verify.sh` passes.

## Local working files

Keep untracked working files out of every commit. Add new local tool output folders to `.gitignore` instead of staging them.
