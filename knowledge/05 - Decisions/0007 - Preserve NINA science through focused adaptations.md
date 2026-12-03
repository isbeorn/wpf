---
status: reviewed
updated: 2026-12-03
record_type: retrospective
approval_date: unknown
---
# 05.0007 - Preserve NINA science through focused adaptations

## Context

NINA image and astronomy code contains Windows-specific native loading and bitmap plumbing.
The user initially deferred image processing, then prioritized the components required for a usable NINA launch.

## Decision

Keep genuine scientific algorithms and public component contracts.
Replace necessary Windows plumbing with owned buffers and narrow platform boundaries.
Render annotations through ordinary WPF drawing APIs.
Use the approved focused Accord source adaptation with its existing notices and source.

Process every real odd-width pixel correctly.
Use accepted standard cache-image filters with documented Windows differences.
Preserve raw scientific arrays.

## Consequences

Application adaptations remain separate from WPF framework repairs.
Do not replace astronomy or image algorithms with test doubles to claim support.
Do not load Windows-only types on a Linux-executed JIT path.

## Validation

Compare scientific samples and measured results through the existing component tests.
Verify original-App acquisition, preparation, annotations and file recovery separately.
See [[04 - Validation/07 - Scientific imaging results]] and [[04 - Validation/08 - Framing renderer results]].

## Sources

- [[06 - Sources/01 - Conversation decision register#C16 - Scientific processing differences]]
- [[06 - Sources/01 - Conversation decision register#C17 - Focused Accord adaptation]]
- [[06 - Sources/01 - Conversation decision register#C18 - NINA-first work and endurance order]]
- Commits `f2ccca0c6`, `ec2761707` and `55ce1c08d` in [[06 - Sources/03 - Branch commit index]].
