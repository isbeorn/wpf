---
status: reviewed
updated: 2026-12-03
record_type: retrospective
approval_date: unknown
---
# 05.0009 - Keep the docking bridge private

## Context

Pointer docking needs actual native stacking order and raising without activation.
The first proposal added public NativeHost methods and a control dependency.
The user requested a revised bridge design.

## Decision

Use an internal PresentationFramework bridge for the pinned portable AvalonDock component.
Use conditional friend access as approved.
Keep public WPF and NativeHost APIs unchanged.
Avoid a new NativeHost dependency in AvalonDock.

## Consequences

The friend relationship grants broad internal access to that signed component.
Preserve the pinned component and interface scope.
Do not expose a public cross-platform window-stack API solely for tests.

## Validation

Verify overlapping targets, native ordering, capture/focus preservation and drag interruption.
Use [[04 - Validation/09 - Docking and desktop results]] for actual results.

## Sources

- [[06 - Sources/01 - Conversation decision register#C10 - Private docking bridge]]
- [Accepted architecture and gate](../../Documentation/cross-platform-plan.md).
- [Portable docking sources](../../src/Portability/Tests/NinaPortableViews/AvalonDock/README.md).
