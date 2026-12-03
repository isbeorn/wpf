---
status: reviewed
updated: 2026-12-03
---
# 02.06 - State and storage preservation

## Recorded constraints

**fact**: Two disks filled during earlier work.
The user requested cleanup and authorized a network location for suitable temporary data.
That location is `\\10.86.10.22\Belzeberg\tmp`.
Use it only for artifacts without important read/write performance requirements.
Some build drivers require local roots.

**approximation**: On 27 October, free space was 32.75 GiB on C: and 328 GiB on E:.
The guest home filesystem had about 208 GiB free.
These are dated observations, not current capacity or reservations.

## Preservation rules

Keep current source, verified intakes, licenses, evidence and user state.
Do not treat all ignored artifacts as disposable.
Check free space before a resumed build.
Bound logs, core dumps, duplicate packages and native temporary outputs.

Preserve current profiles before a test changes them.
Restore only state owned by that test.
Do not replace newer user settings with an old carry.

The offline Framing cache has an absolute dependency under
`phase5/nina-shell-tooltip-20261020-1/app/QualificationState/FramingAssistantCache`.
Deleting this cache can reset useful offline state.

## Transfer and cleanup

A transfer must include local commits, unfinished files and required external inputs.
A remote clone alone may omit all three.
Inspect exact absolute targets before approved recursive cleanup.
Retain authoritative counterparts and their hashes before deleting duplicates.

Use executable, arguments and start time to establish process ownership.
An old PID in a launch record is not current ownership.
Do not terminate unrelated dotnet, Python, Xorg or SSH processes.

## Sources

- [[06 - Sources/01 - Conversation decision register#C22 - Storage and manual VM use]]
- [Preservation constraints](../../Documentation/portability/handover-2026-10-27.md#11-unfinished-working-tree-to-preserve).
- [[02 - Environment/02 - Toolchain and external inputs]]
