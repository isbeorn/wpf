---
status: reviewed
updated: 2026-12-03
record_type: retrospective
decision_date: 2026-10-18
---
# 05.0002 - Keep the portable runtime separate from upstream

## Context

**fact**: The upstream checkout has a coherent newer Windows build configuration.
NINA's selected contract is .NET 10.
An initial version-12 portable experiment exposed version-10 Windows metadata identity conflicts.

## Decision

Keep the upstream Windows SDK, target and version files intact.
Build the portable product through opt-in projects.
Use SDK 10.0.401, `net10.0` and WPF assembly version 10.0.0.0.
Use distinct portable package IDs.

## Consequences

Source revision, target framework, assembly version and package identity remain separate records.
Do not rewrite assembly references or invent WPF declarations to force compatibility.
Public signing preserves identity without authenticating a Microsoft release.

## Validation

Verify actual BAML, unchanged selected control binaries and ordinary consumer identity/loading behavior.
See [[01 - Architecture/05 - Portable package and assembly model]].

## Sources

- [Original baseline decision](../../Documentation/portability/runtime-baseline.md).
- Commit `75fa22a1c` in [[06 - Sources/03 - Branch commit index]].
