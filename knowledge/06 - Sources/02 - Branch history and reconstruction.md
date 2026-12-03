---
status: reviewed
updated: 2026-12-03
source_head: 66c599ba1c3fdb723f5c8a0306fb9edc55cb19bd
---
# 06.02 - Branch history and reconstruction

## Method

**fact**: The source history contains 261 commits after pinned baseline `65d15adece1df9a73e3d1abc11f8bbf99e9fc7a9`.
The recorded endpoint is documentation commit `66c599ba1`.
The full extracted list is [[06 - Sources/03 - Branch commit index]].

The timeline below records implementation and documentation milestones.
Use [[06 - Sources/01 - Conversation decision register]] for human approvals.
Commit dates and messages alone do not prove approval or passing tests.
Use cited evidence for behavioral results.

## Reconstructed timeline

| Date | Milestone | Commits and linked record |
| --- | --- | --- |
| 18 October | Accepted NINA-first roadmap and initial inventory. | `d923baacc`, `f93957041`; [[00 - Project/01 - Scope and acceptance criteria]]. |
| 18 October | Baseline separated upstream Windows and portable runtime identities. | `75fa22a1c`; [[05 - Decisions/0002 - Keep the portable runtime separate from upstream]]. |
| 18 October | Early rendering/text/native-host experiments and framework foundations. | `90fa98095`, `c39969138`, `fedf4a4a1`; [[01 - Architecture/01 - Owned Linux WPF architecture]]. |
| 18 October | Unicode 17 bidi and word-selection behavior recorded. | `a331a589c`, `e01fc4e20`; [[05 - Decisions/0004 - Maintain attributed Unicode 17 sources]]. |
| 18 October | Complete text commits and managed composition sessions added. | `55287c201`, `d23d8a661`, `8fbb2a7a3`. Native IME was later deferred. |
| 19 October | Accepted RGB48 timing and source-built NINA application path. | `0f41ca95e`, `0b49e8134`, `66984503d`. |
| 19 October | Owned backend direction and direct Unicode source maintenance. | `9af389708`, `057a94fed`; [[05 - Decisions/0003 - Own the Linux platform adapter]]. |
| 19 October | Owned X11, GLib, clipboard, portal and window implementation. | `9ed87a4bc`, `fed24ae15`, `b40946348`, `e60440faf`. |
| 19 October | Simulator-only NINA and astronomy integration. | `91360c247`, `608607b12`; [[01 - Architecture/02 - NINA adaptation boundaries]]. |
| 19 October | Managed FlowDocument direction and implementation. | `63a6d52c4`, `8972f8086`; [[05 - Decisions/0010 - Use managed document layout for NINA]]. |
| 19 October | Owned backend cutover with retired adapter dependencies. | `2e3e2174e`; [[05 - Decisions/0011 - Retire the initial Avalonia adapter]]. |
| 20 October | Sections/lists/tables and portable packages progressed. | `99d397615`, `f03fc3311`, `7e82b4bd3`. |
| 20 October | NINA annotations and map rendering moved through portable WPF. | `f2ccca0c6`, `16e092972`; [[04 - Validation/07 - Scientific imaging results]]. |
| 21 October | Focused Accord adaptation approved and implemented. | `98040e581`, `ec2761707`, `94f78b70c`. |
| 21 October | Clipboard and sequence dialog outcomes recorded. | `2b714fab1`; [[04 - Validation/03 - NINA workflow coverage]]. |
| 21 October | PATH cause, cleanup and SDK guards recorded. | `597784678`, `fee80950b`; [[02 - Environment/05 - Host safety and PATH incident]]. |
| 22 October | Single-monitor scope and actual Xorg DPI/input recorded. | `bcf5e877f`, `a19fe9a7e`; [[04 - Validation/09 - Docking and desktop results]]. |
| 22 October | Functional-first order and Insert/TSF repair. | `f7df4499f`, `629112d31`; [[04 - Validation/04 - Native text editing results]]. |
| 22 October | Final8 packages and actual NINA input replay recorded. | `d5ed7800a`; [[04 - Validation/02 - Package and publication register]]. |
| 23 October | Linux raster JIT boundary isolated. | `55ce1c08d`; [[04 - Validation/08 - Framing renderer results]]. |
| 23 October | Folder dialogs, Linux paths and Border brush ownership repaired. | `4b0da75c8`, `bafb5915c`, `2a9c0e11c`. |
| 27 October | Newcomer handover corrected final8/family12 status and preserved unfinished files. | `66c599ba1`; [[00 - Project/02 - Current engineering state]]. |
| 3 December | User paused implementation and requested this knowledge reconstruction. | [[06 - Sources/01 - Conversation decision register#C23 - Pause and knowledge authority]]. |

## Reconstruction limits

Some detailed continuation notes are uncommitted.
They are sources for scoped observations, not proof of committed production behavior.
Old handovers contain superseded status.
The knowledge pages retain scope and cite the underlying records.

No post-October implementation progress is inferred from silence in Git history.
Ignored files or VM state can change without a commit.
Exact user approval dates remain unknown where the available sources do not establish them.

## Source assets

- Git objects in this local checkout, baseline through the recorded endpoint.
- [[06 - Sources/03 - Branch commit index]]
- [[06 - Sources/04 - Legacy document register]]
- [[06 - Sources/01 - Conversation decision register]]
