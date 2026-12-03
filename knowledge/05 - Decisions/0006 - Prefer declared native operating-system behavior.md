---
status: reviewed
updated: 2026-12-03
record_type: retrospective
approval_date: unknown
---
# 05.0006 - Prefer declared native operating-system behavior

## Context

Some desktop behavior cannot match Windows exactly without additional compatibility machinery.
The user explicitly preferred simple native behavior and documented differences.

## Decision

Use native services within the agreed WPF-facing contract.
Accept session-only clipboard copies and declared picker differences.
Use the approved missing-distance fallback and ResizeMode policy.
Preserve real NINA workflows and scientific values.

## Consequences

Expected OS differences are not automatic defects.
Do not silence real service errors or claim an untested Windows guarantee.
Add compatibility machinery only for a demonstrated application requirement.

## Validation

Verify observable service outcomes, paired operations and owner/focus recovery.
State persistence and other excluded guarantees explicitly.
See [[01 - Architecture/04 - Desktop service contracts]].

## Sources

- [[06 - Sources/01 - Conversation decision register#C06 - Missing double-click distance]]
- [[06 - Sources/01 - Conversation decision register#C08 - Clipboard and native simplicity]]
- [[06 - Sources/01 - Conversation decision register#C15 - ResizeMode behavior]]
- [Accepted contract](../../Documentation/cross-platform-plan.md#compatibility-contract).
