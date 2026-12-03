---
status: reviewed
updated: 2026-12-03
record_type: retrospective
approval_date: unknown
---
# 05.0010 - Use managed document layout for NINA

## Context

The selected NINA Markdown and editor paths need genuine WPF document behavior.
The native Windows PTS path is unavailable on Linux.
The user approved a bounded owned managed layout.

## Decision

Use the project's text formatter and renderer with real WPF document and selection contracts.
Cover the selected Markdown, list, link, code-editor and declared table/image fixtures.
Keep general pagination, printing and broad rich-text editing as later qualification targets.
Add no replacement UI framework or new layout dependency.

## Consequences

Do not defer document behavior that the selected NINA path actually needs.
Do not claim all FlowDocument or editing APIs from the selected fixtures.

## Validation

Verify actual view construction, content, layout, caret and selection paths in the selected original controls.
See [[01 - Architecture/03 - Rendering text and image model]] and [[04 - Validation/03 - NINA workflow coverage]].

## Sources

- [[06 - Sources/01 - Conversation decision register#C14 - Managed document layout]]
- Commits `63a6d52c4`, `8972f8086`, `99d397615` and `f03fc3311` in [[06 - Sources/03 - Branch commit index]].
