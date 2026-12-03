---
status: draft
updated: 2026-12-03
---
# 03.01 - Pending NINA qualification

## Work control

**fact**: This work is paused.
The following order applies only after the user resumes implementation.
Full Phase 5 remains open.

| ID | Task | Acceptance criterion | Requirement |
| --- | --- | --- | --- |
| WORK-01 | Complete family12 evidence reconciliation. | Recorded consumer results and missing supplemental checks have explicit family-bound status. | REQ-06 |
| WORK-02 | Compose a new ordinary NINA publication. | Exact selected packages and approved NINA components have a verified manifest and source/resource continuity. | REQ-02, REQ-06 |
| WORK-03 | Finish [[03 - Work/02 - Framing22 integration]]. | All 22 required checks pass with correct loaded modules, unchanged inputs and owned cleanup. | REQ-01, REQ-04, REQ-05 |
| WORK-04 | Finish [[03 - Work/03 - Sequence details qualification]]. | The relevant true/false linked details states produce the expected real UI outcome. | REQ-05 |
| WORK-05 | Finish [[03 - Work/04 - Altitude chart qualification]]. | Actual transit/meridian labels have a supported alignment and overlap result. | REQ-05 |
| WORK-06 | Refresh affected original-App workflows. | Required operations and paired recovery paths pass in the selected current publication. | REQ-02 through REQ-05 |
| WORK-07 | Complete later resource qualification. | Measured acceptance and the agreed sustained workload pass with real UI and lifecycle evidence. | REQ-07 |

## Scope of the workflow refresh

Refresh capture/save/reload and annotation/cancel/recovery where continuity does not justify reuse.
Refresh paired Framing controls, sequencer execution and relevant desktop services.
Keep profile/settings and theme/language scope explicit.
Retain earlier Guider/Markdown evidence unless a concrete change creates an uncovered required interaction.

Do not expand this into automatic tests of all inventoried XAML paths.
Do not start endurance while required functional outcomes remain open.

## Current dependencies

Family12 production is finished.
The full current ordinary NINA publication is not yet qualified.
The dirty Framing recipe and original-App integration depend on correct component composition.
Use [[04 - Validation/02 - Package and publication register]] before a new run.

## Sources

- [[00 - Project/01 - Scope and acceptance criteria]]
- [Pending work at the last handover](../../Documentation/portability/handover-2026-10-27.md#prioritized-next-steps).
- [[05 - Decisions/0008 - Finish functional work before endurance]]
