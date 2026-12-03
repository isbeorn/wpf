---
status: draft
updated: 2026-12-03
---
# 03.04 - Altitude chart qualification

## Established facts

**fact**: The altitude chart was observed as visible.
The original converter returns an OxyPlot enum to a System.Windows enum property.
The observed binding rejects that value.
The recorded original and portable OxyPlot components are byte-identical.

This evidence does not establish a missing generic WPF enum conversion.
It also does not qualify transit/meridian label placement.

## Required check

Construct the actual relevant chart state.
Observe the transit and meridian labels.
Check alignment, visible content and overlap.
Use a matched reference if source inspection cannot establish the expected result.
Retain the selected component identity and actual binding outcome.

## Acceptance

Record a measurable label-placement result for the selected NINA state.
Repair a supported required defect or document the exact accepted limitation.
Do not use chart visibility alone as the pass criterion.
This task supports REQ-05.

## Sources

- [Binding classification](../../artifacts/portability/current/nina/diagnostics-classification-20261022-1/report.json).
- [Open warning record](../../Documentation/portability/handover-2026-10-27.md#8-open-work-and-warning-dispositions).
