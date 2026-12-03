---
status: reviewed
updated: 2026-12-03
record_type: retrospective
approval_date: unknown
single_monitor_record_date: 2026-10-22
---
# 05.0005 - Qualify an offline single-monitor NINA profile

## Context

Real equipment and vendor initialization could block WPF qualification.
Only the existing Linux VM was available for desktop tests.
The user approved simulator-only qualification and later a single-monitor profile.

## Decision

Run the real NINA shell with approved simulator-only composition and offline boundaries.
Preserve genuine view models, mediators, profile/layout logic and the allowlisted plugin fixture.
Qualify one monitor first.
Keep physical multi-monitor explicitly unqualified.

## Consequences

No result implies vendor hardware, arbitrary plugin or online service readiness.
Xorg and XWayland still need separate evidence.
ARM64, macOS and native Wayland remain separate targets.

## Validation

Use the requirements in [[00 - Project/01 - Scope and acceptance criteria]].
Keep every excluded feature visible in the coverage record.

## Sources

- [[06 - Sources/01 - Conversation decision register#C11 - Simulator-only qualification]]
- [[06 - Sources/01 - Conversation decision register#C20 - Single-monitor profile]]
- Commits `91360c247` and `bcf5e877f` in [[06 - Sources/03 - Branch commit index]].
