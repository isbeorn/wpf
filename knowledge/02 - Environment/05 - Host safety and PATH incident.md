---
status: reviewed
updated: 2026-12-03
---
# 02.05 - Host safety and PATH incident

## Cause and evidence

**fact**: Windows required System Restore after Explorer, Start and Task Manager failed with `0xc0000017`.
The incident audit strongly supports SDK first-run PATH accumulation as the cause.
Separate `DOTNET_CLI_HOME` directories added separate tool paths to persistent user PATH.
The expanded combined PATH exceeded the per-variable 32,767-character limit.
Reboot read that persistent value again.

The machine PATH remained unchanged.
The approved cleanup removed exactly 218 known WPF-generated entries.
It preserved 28 remaining entries, their spelling/order and the registry value kind.
The report does not establish that every unrelated resource warning had the same cause.

The audit did not establish global .NET or Skia replacement as the cause.
Do not reproduce the oversized-PATH failure.

## Required safeguards

Before every SDK invocation, set these variables in the process environment:

```text
DOTNET_ADD_GLOBAL_TOOLS_TO_PATH=false
DOTNET_GENERATE_ASPNET_CERTIFICATE=false
```

Let all child processes inherit them.
Do not persist them at user or machine scope.
Use the guarded entry point in `eng/portability/Invoke-PortableDotnet.ps1`.

Capture raw user and machine PATH before and after each permitted Windows toolchain batch.
Include failed launches.
Stop and report exact unexpected changes.

A private CLI home, private desktop or temporary directory is not host isolation.
`DOTNET_SKIP_FIRST_TIME_EXPERIENCE` is insufficient.
Restoring a process environment does not undo a child's registry write.

## Authority

The current AGENTS instructions retain renewed Windows test permission after cleanup.
That permission does not authorize persistent configuration changes.
Do not install or repair Windows SDKs/runtimes, registry, services, drivers, boot settings or ACLs without concrete human approval.
Apply this rule to every tool, script and agent.

The implementation pause remains in force.
No SDK invocation is required for this documentation task.

## Sources

- [Incident report and reconstruction](../../Documentation/portability/windows-host-incident-2026-10-21.md).
- [Guarded SDK invocation](../../eng/portability/Invoke-PortableDotnet.ps1).
- Cleanup evidence: `artifacts/windows-recovery-20261021-1/path-cleanup-20261021-1/`.
- [[06 - Sources/01 - Conversation decision register#C21 - Host incident cleanup and renewed permission]]
