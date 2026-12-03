---
status: reviewed
updated: 2026-12-03
---
# 04.01 - Evidence and status rules

## Document status

| Front-matter status | Meaning |
| --- | --- |
| draft | The subject has unresolved requirements, assumptions or validation gaps. |
| reviewed | The document was checked against its cited sources. This is not a new behavioral pass. |
| validated | Defined document acceptance checks passed within the stated scope. Record those checks and their date. |
| deprecated | The guidance was superseded. Preserve its successor link and historical scope. |

A document's status is separate from the product's qualification status.
A reviewed page can correctly report a failed or incomplete test.

## Claim types

Mark a directly supported statement as **fact**.
Mark a premise without sufficient evidence as **assumption**.
Mark a rounded measurement or estimate as **approximation**.
State unknown values explicitly.
Do not infer user approval from a commit message.

## Evidence boundaries

| Evidence | What it establishes |
| --- | --- |
| Build output | Compilation for the recorded input family. |
| Producer handoff | Source/package/binary integrity within its recorded checks. |
| Consumer execution | The selected scenario for the actual loaded family. |
| Private Xvfb test | The stated private-display behavior, not real GNOME behavior. |
| Original-App replay | The observed application/model/binding outcome and lifetime. |
| Metadata API audit | The compared signatures, not execution of Windows-only APIs. |
| Screenshot | The observed pixels, not command execution or model correctness by itself. |
| Normal-close carry | State from a specified verified normal lifetime. |

## Result requirements

Record the requirement, source revision, package identity and actual loaded modules.
Record input actions, observable outcomes, errors, exit and cleanup.
Keep compile-reference origins separate from runtime origins.
Retain failed attempts and scope corrections.
Do not fabricate missing timing, recovery or terminal evidence.

PE/PDB checks connect a binary to its compiled source checksums.
Public signing and matching assembly versions do not prove source provenance.
An old launch/PID record does not establish a live process.

Use the raw timestamps and hashes when date conversion changes their display.
Exact generated CLR memory mappings have a recorded exception in the package audit.
That exception does not permit unknown deleted assembly files.

## Sources

- [Evidence rules and corrected audit](../../Documentation/portability/handover-2026-10-27.md#12-evidence-how-to-judge-a-result).
- [[00 - Project/04 - Knowledge maintenance]]
- [[06 - Sources/01 - Conversation decision register#C23 - Pause and knowledge authority]]
