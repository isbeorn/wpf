---
status: reviewed
updated: 2026-12-03
record_type: retrospective
approval_date: unknown
---
# 05.0004 - Maintain attributed Unicode 17 sources

## Context

The Unicode formatter passed the defined Unicode 17 bidi level cases.
Some Windows behavior differs from that Unicode version.
The adapter migration also required removal of the Unicode source-import pipeline.

## Decision

Use Unicode 17 bidi and word character classes with documented Windows differences.
Maintain 34 pure Unicode algorithm/data derivatives as attributed project sources.
Preserve their licenses and provenance.

## Consequences

This source reuse does not authorize an Avalonia UI or platform dependency.
The project owns future Unicode maintenance.
Do not reproduce Windows table differences without a new requirement.

## Validation

Preserve the 91,707-case bidi level gate and relevant editor/word-selection checks.
Record the exact Unicode data version and tested scope.
See [[01 - Architecture/03 - Rendering text and image model]].

## Sources

- [[06 - Sources/01 - Conversation decision register#C02 - Unicode behavior]]
- [[06 - Sources/01 - Conversation decision register#C13 - Attributed Unicode sources]]
- Commits `a331a589c`, `e01fc4e20` and `057a94fed` in [[06 - Sources/03 - Branch commit index]].
- [Original approved backend record](../../Documentation/portability/backend-decision.md).
