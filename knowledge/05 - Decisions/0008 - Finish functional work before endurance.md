---
status: reviewed
updated: 2026-12-03
record_type: retrospective
approval_date: unknown
---
# 05.0008 - Finish functional work before endurance

## Context

Long resource tests started while required NINA interactions remained unqualified.
An ordinary Insert-key crash then interrupted Linux calibration.
The user directed that lengthy tests come after required functionality.

## Decision

Complete the selected NINA functional checks and repairs before endurance.
Use short, meaningful tests for current defects and open outcomes.
Keep deferred general WPF, native IME and further accessibility work outside that priority.

## Consequences

A long acquisition result cannot clear missing UI or binding outcomes.
A short functional pass cannot establish endurance.
The current implementation pause takes precedence over this future execution order.

## Validation

Use [[03 - Work/01 - Pending NINA qualification]] to close functional tasks.
Then complete [[03 - Work/05 - Resource and endurance qualification]].
Do not invent resource acceptance thresholds or missing samples.

## Sources

- [[06 - Sources/01 - Conversation decision register#C18 - NINA-first work and endurance order]]
- Commits `f7df4499f`, `629112d31` and `66c599ba1` in [[06 - Sources/03 - Branch commit index]].
