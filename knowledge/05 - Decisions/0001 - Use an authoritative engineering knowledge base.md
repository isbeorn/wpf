---
status: reviewed
updated: 2026-12-03
record_type: current
decision_date: 2026-12-03
---
# 05.0001 - Use an authoritative engineering knowledge base

## Context

Engineering state was spread across long handovers, chat messages and ignored evidence.
Some historical instructions became stale.
The user requested an authoritative, selectively retrieved knowledge base.

## Decision

Use `knowledge/` as the authoritative engineering knowledge base.
Keep one focused topic in each document.
Use the index for navigation when the relevant location is unclear.
Retrieve only the information that the current task needs.

Keep source code, executable tests and primary evidence outside the vault.
Keep permission and host-safety instructions in AGENTS.md.
Use dated source links and explicit claim types.

## Consequences

Current topic pages replace handovers as the current engineering explanation.
Historical handovers remain sources, not competing current status pages.
Future changes must update the affected knowledge and traceability links.

## Validation

Check front matter, links, citations, ADR numbers and preservation of existing work.
Do not treat this documentation migration as a new product qualification.

## Sources

- [[06 - Sources/01 - Conversation decision register#C23 - Pause and knowledge authority]]
- [[00 - Project/04 - Knowledge maintenance]]
