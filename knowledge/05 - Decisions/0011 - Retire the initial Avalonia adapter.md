---
status: deprecated
updated: 2026-12-03
record_type: retrospective
superseded_by: "[[05 - Decisions/0003 - Own the Linux platform adapter]]"
---
# 05.0011 - Retire the initial Avalonia adapter

## Context

**fact**: Early experiments used an Avalonia-backed adapter and a bounded Unicode analysis dependency.
Those experiments helped test native hosting and text boundaries.
The user later rejected long-term dependence on Avalonia's platform layer.

## Historical decision

The initial adapter was a feasibility path, not the current delivery architecture.
The owned host replaced it.
Only the specifically approved pure Unicode derivatives remain as maintained attributed sources.

## Consequences

Do not restore the retired adapter or use its results to qualify the owned host.
Follow [[05 - Decisions/0003 - Own the Linux platform adapter]].
Follow [[05 - Decisions/0004 - Maintain attributed Unicode 17 sources]].

This retrospective record preserves the change in direction.
It is not approval for a new dependency.

## Sources

- [[06 - Sources/01 - Conversation decision register#C12 - Owned backend and focused libraries]]
- Commits `90fa98095`, `dee00c084`, `b1b3bc92b` and `2e3e2174e` in [[06 - Sources/03 - Branch commit index]].
- [Original backend history](../../Documentation/portability/backend-decision.md).
