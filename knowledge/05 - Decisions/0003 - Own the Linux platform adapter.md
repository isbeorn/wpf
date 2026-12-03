---
status: reviewed
updated: 2026-12-03
record_type: retrospective
decision_date: 2026-10-19
---
# 05.0003 - Own the Linux platform adapter

## Context

The first experiments used a third-party host adapter.
The user wanted to avoid long-term dependence on Avalonia platform changes.
The user accepted focused Skia and HarfBuzz dependencies.

## Decision

Maintain the Linux adapter in this project.
Use X11 and public GLib/GIO services behind existing WPF portability contracts.
Preserve WPF's dispatcher, controls, bindings, layout and input routing.
Retain the accepted Skia renderer and HarfBuzz shaping integration.

## Consequences

The active graph must have no Avalonia platform, runtime, build or source-import dependency.
The team owns native event, window, input and service maintenance.
Historical Avalonia-backed runs do not qualify the owned host.

## Validation

Verify source/package closure and native execution on the owned backend.
Preserve dependency notices and source provenance.
See [[01 - Architecture/01 - Owned Linux WPF architecture]].

## Sources

- [[06 - Sources/01 - Conversation decision register#C12 - Owned backend and focused libraries]]
- [Recorded approval](../../Documentation/portability/backend-decision.md#approved-owned-linux-backend-19-october-2026).
- Commits `9af389708`, `9ed87a4bc` and `2e3e2174e` in [[06 - Sources/03 - Branch commit index]].
