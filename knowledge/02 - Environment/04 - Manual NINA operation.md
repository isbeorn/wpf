---
status: reviewed
updated: 2026-12-03
---
# 02.04 - Manual NINA operation

## Work control

**fact**: Application work is paused.
The user must resume implementation before a new agent starts NINA.
No launch was performed for this knowledge migration.

## Recorded guest installations

The following roots existed on 27 October:

```text
/home/stefan/wpf-portability-local/phase5/nina-shell-package-final8-20261022-1
/home/stefan/wpf-portability-local/phase5/nina-shell-folder-candidate-20261022-2
```

Final8 is the recorded ordinary baseline with the Insert repair.
The folder candidate has later scoped feature evidence.
Neither directory is proof of a qualified family12 App installation.
Use [[04 - Validation/02 - Package and publication register]] before selecting a root.

## Resume procedure

1. Verify the current VM, process and session identities.
2. Preserve current profile, layout and cache state.
3. Select the intended publication and verify its manifest.
4. Read the selected controlled launch recipe.
5. Use the existing private SDK with both required SDK safeguards.
6. Observe the actual mapped window before sending input.
7. Retain logs and normal-close evidence for qualification work.

The controlled-launch sources are under
`artifacts/portability/current/nina/insert-production-replay-20261022-1/`.
They validate inputs, separate state and bound output.
Inspect their source/session pins before reuse.

The dated handover contains a manual command example.
Run desktop examples inside the Ubuntu terminal or supply the current authenticated desktop environment.
Ordinary SSH alone does not supply that environment.

## Diagnostics and limits

`WPF_NINA_PORTABLE_DIAGNOSTICS=1` enables startup binding/resource diagnostics.
Other values leave them off.
Keep stdout, stderr and the original NINA log together.
A diagnostic-enabled short run is not a comparable default-off resource measurement.

A transient 1x1 window was previously rejected before the same App mapped normally.
A submitted click does not prove a command executed.
Do not promote a forced or abnormal exit to a normal-close result.

## Sources

- [Manual operation and launch example](../../Documentation/portability/handover-2026-10-27.md#10-running-nina-manually-or-for-a-short-replay).
- [[02 - Environment/01 - Development and desktop environments]]
- [[02 - Environment/06 - State and storage preservation]]
