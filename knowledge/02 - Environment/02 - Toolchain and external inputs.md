---
status: reviewed
updated: 2026-12-03
---
# 02.02 - Toolchain and external inputs

## Recorded pins

**fact**: The canonical portable configuration is in `src/Portability/Packaging/PackageProfile.json`.

| Input | Recorded selection |
| --- | --- |
| WPF source baseline | `65d15adece1df9a73e3d1abc11f8bbf99e9fc7a9`. |
| Portable SDK | 10.0.401. |
| Portable target | `net10.0`, `linux-x64`. |
| Qualified runtime | Microsoft.NETCore.App 10.0.12. |
| NINA source | `4742afae0a09c79be772f23fcf163fb5852d2775`. |
| Graphics and shaping | SkiaSharp 3.119.4; HarfBuzzSharp 8.3.1.5. |
| Unicode data | 17.0.0. |

Some managed package dependencies use version 10.0.13.
Those package pins are separate from the SDK and runtime selections.

## Local input locations

The WSL SDK executable is
`artifacts/portability/current/prereqs/sdk-linux-x64/dotnet`.
The guest SDK executable is
`/home/stefan/wpf-portability-local/prereqs/dotnet-10.0.401/dotnet`.
The private Linux PowerShell is under `prereqs/powershell-linux-x64-7.5.4/`.
The Windows.Core archive is `prereqs/windows-core.zip`.

## Inputs outside a clean clone

Preserve these inputs before transfer or cleanup:

- Pinned original NINA sources, managed companions, satellites and licenses.
- Private SDKs, reference/runtime packs and the existing package cache.
- Source prerequisite archives and prepared sources.
- The frozen Microsoft compiler/control oracle and its provenance manifest.
- Qualified SOFA, NOVAS, CFITSIO, SQLite and required catalog data.
- Adapted NINA component PE/PDB files and their intakes.
- Profiles, layout state and absolute-path offline caches.

A clean clone alone does not provide a complete offline build environment.
A missing input must remain an explicit gap.
Do not replace it with an arbitrary assembly or bypass its hash check.

## OS prerequisites

The runtime needs .NET OS dependencies, X11 libraries, libxkbcommon, GLib/GIO and readable fonts.
Skia uses Fontconfig and FreeType.
Portal dialogs need the user's D-Bus session and FileChooser portal.
Private tests also use Xvfb, Openbox and XTest.

Read the linked package guide for exact SONAMEs and recorded versions.
Do not install or upgrade host components as part of knowledge maintenance.

## Sources

- [Package profile](../../src/Portability/Packaging/PackageProfile.json).
- [Prerequisites](../../src/Portability/Packaging/README.md#linux-prerequisites-and-qualification-scope).
- [External inputs](../../Documentation/portability/handover-2026-10-27.md#5-required-toolchain-and-external-inputs).
