---
status: reviewed
updated: 2026-12-03
---
# 01.05 - Portable package and assembly model

## Contract

**fact**: The portable product is separate from the upstream Windows build configuration.
It uses SDK 10.0.401, `net10.0` and WPF assembly version 10.0.0.0.
Do not change the root SDK/TFM to build the portable product.

`Wpf.Portable.Runtime` contains the selected runtime assemblies and Linux native assets.
`Wpf.Portable.Sdk` contains compiler/targets and selects the exact Runtime package.
The packages do not replace the machine's shared .NET installation.

Public signing preserves reviewed binding identities.
It does not authenticate these binaries as Microsoft releases.

## Identity and provenance

All recorded local families use package version `10.0.0-portable.1`.
Package version alone cannot identify the selected build.
Use archive hashes, manifests, source records and actual loaded module identities.
Use [[04 - Validation/02 - Package and publication register]] for family identities.

Use a fresh owned feed/cache when a family changes.
An old same-version cache has already selected the wrong SDK.

Compile-only Windows contracts must not enter the Linux runtime.
Do not copy GdiPlus support contracts into a consumer to hide a type-resolution fault.
The selected genuine Windows.Core helper does not establish support for all declared Windows services.

## Validation

This model implements REQ-06 and supports REQ-01.
The source assets are `src/Portability/Packaging/` and `eng/portability/`.
Prove ordinary restore, compilation, publish and execution through external consumers.
Keep producer proof separate from consumer and original-App results.

## Sources

- [[05 - Decisions/0002 - Keep the portable runtime separate from upstream]]
- [Package model](../../src/Portability/Packaging/README.md).
- [Runtime baseline decision](../../Documentation/portability/runtime-baseline.md).
