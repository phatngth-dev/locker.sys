# LockSys.BuildingBlocks.Identity

Authentication abstraction for the platform entry order (RUL-02): JWT bearer concepts only, zero provider package referenced, zero provider types leaked into modules or surfaces. Failed authentication or tenant resolution stops the handler with zero domain writes. Claim mappings stay Proposed until the identity provider decision lands.

Status: Proposed scaffold.

Concepts and verified sources: see `docs/architecture/building-blocks.md` (section 3).
