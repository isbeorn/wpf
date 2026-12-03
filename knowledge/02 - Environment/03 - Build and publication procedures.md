---
status: reviewed
updated: 2026-12-03
---
# 02.03 - Build and publication procedures

## Work control

**fact**: Builds and application tests are paused.
These procedures are references for a later user-authorized resume.
Apply [[02 - Environment/05 - Host safety and PATH incident]] before any SDK command.

## Select existing evidence first

1. Read [[04 - Validation/02 - Package and publication register]].
2. Verify the selected producer and archive hashes.
3. Check current consumers and their terminal records.
4. Identify missing checks before starting a new build.

Family12 production already finished.
Do not rerun an old producer wrapper because its old status note says running.

## Existing entry points

| Task | Maintained driver |
| --- | --- |
| Controlled source build | `eng/portability/Build-OwnedPortable.ps1`. Linux mode uses WSL. |
| Runtime/SDK packages | `eng/portability/Build-PortablePackages.ps1`. |
| Ordinary consumers | `Test-PortablePackages.ps1` and `Test-PortablePackages.sh`. |
| Archive and policy checks | Existing package-content, conflict and runtime-policy scripts in `eng/portability/`. |
| Complete view | Existing complete-view preparation and runner in `eng/portability/`. |
| NINA components | `Build-NinaPortableApplication.ps1`, `Build-NinaPortableAstronomy.ps1`, `Build-NinaPortableImage.ps1`, `Build-NinaPortableWpfBase.ps1` and `Build-NinaPortableAccord.ps1`. |
| Framing fixture | The current `NinaPortableViews/Framing/Build.ps1` and `Run.sh`. |

Use explicit private tools, verified inputs and fresh owned outputs.
Retained artifact wrappers are examples with fixed source and output pins.
They are not general resume commands.

## Package and App boundaries

A producer build is separate from consumer execution and original-App replay.
Do not repackage a random Stage directory.
Do not ship fixture assemblies with added test friend access.

The App-only package route uses a retained generated project and exact component inputs.
There is no recorded one-command builder for a fresh checkout.
Its source is under `current/nina/package-app-20261021-1/` and successor intakes.

Keep `EnableDefaultPageItems=false` for NINA's explicit Page list.
Preserve the selected Core satellites and original resource membership.
Let normal publish generate dependency metadata.
Do not hand-edit deps/runtimeconfig files or add an extra-deps workaround.

## Acceptance

For REQ-06, verify archive identity, source proof, ordinary consumers and exact published membership.
For REQ-02 through REQ-05, test the actual selected NINA publication separately.
Keep compiler references and loaded runtime origins explicit.

## Sources

- [Distribution build](../../eng/portability/Build-PortablePackages.ps1).
- [App-only qualification](../../src/Portability/Tests/NinaPortableApplication/README.md#app-only-portable-package-qualification).
- [[03 - Work/02 - Framing22 integration]]
