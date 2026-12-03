---
status: reviewed
updated: 2026-12-03
---
# 04.08 - Framing renderer results

## Source boundary

**fact**: Commit `55ce1c08d` isolates Windows GDI state in the NINA raster component.
Linux-executed constructors and cache methods no longer require GdiPlus types.
Windows resources remain behind a private non-inlined construction boundary.
A guarded branch alone was insufficient because JIT compilation can resolve types first.

## Recorded results

The GDI-free component passes 41 renderer/cache behavior checks on the ordinary final8 runtime.
The checks cover cache lifetime, image updates, transforms and calibrated hatch behavior.
The component retains 37 BAML resource keys.

A separate metadata-only ABI audit compares 186 public/protected types.
The original and portable API snapshots match.
The audit loads neither inspected assembly.

The old runtime reflection-copy check was not a useful Linux behavior test.
It forced resolution of dormant Windows-only signatures.
Its API purpose is covered by the separate metadata audit.

## Provider and limits

The current provider is under `current/nina/wpfbase-gdi-free-20261022-1/component/`.
Its recorded compile reference is a legacy Stage family.
That compile provenance is not the runtime under test.
The current Framing fixture must bind the exact provider and actual ordinary runtime separately.

Hatch and font pixels are not claimed as Windows byte identity.
These results do not close [[03 - Work/02 - Framing22 integration]].
This component supports REQ-03 and REQ-05.

## Asset and source links

- Design: [[01 - Architecture/02 - NINA adaptation boundaries]].
- [Boundary transformation](../../src/Portability/Tests/NinaPortableWpfBase/Apply-Boundary.ps1).
- [Behavior and ABI guide](../../src/Portability/Tests/NinaPortableWpfBase/README.md).
- [Renderer verification](../../artifacts/portability/current/nina/wpfbase-gdi-free-20261022-1/qualification/root-renderer-verification.json).
- [Metadata audit](../../artifacts/portability/current/nina/wpfbase-gdi-free-20261022-1/qualification/abi-audit-1/audit/abi-audit.json).
