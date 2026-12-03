---
status: reviewed
updated: 2026-12-03
---
# 01.02 - NINA adaptation boundaries

## Facts

**fact**: NINA is pinned to source revision `4742afae0a09c79be772f23fcf163fb5852d2775`.
Its recorded assembly version is 3.3.0.1068.
The port uses real NINA markup, controls, view models and algorithms.
Some application source requires explicit platform adaptations.

The original source cache is outside Git under `artifacts/portability/current/nina/source/`.
Its pinned directory is `nina-4742afae0a09c79be772f23fcf163fb5852d2775`.
Builders verify original files before they copy and adapt them.

## Maintained assets

| Application area | Maintained source or transformation | Design and validation |
| --- | --- | --- |
| Startup and App integration | `src/Portability/Tests/NinaPortableApplication/` | [[01 - Architecture/01 - Owned Linux WPF architecture]]; [[04 - Validation/03 - NINA workflow coverage]]. |
| Simulator-only composition | The application's `SimulatorQualification/` sources and manifests. | [[05 - Decisions/0005 - Qualify an offline single-monitor NINA profile]]. |
| Core and astronomy | `src/Portability/Tests/NinaPortableAstronomy/Apply-Boundary.ps1`. | [[05 - Decisions/0007 - Preserve NINA science through focused adaptations]]. |
| Imaging and FITS | `src/Portability/Tests/NinaPortableImage/`, including portable source fragments. | [[04 - Validation/07 - Scientific imaging results]]. |
| Map renderer and cache | `src/Portability/Tests/NinaPortableWpfBase/Apply-Boundary.ps1`. | [[04 - Validation/08 - Framing renderer results]]. |
| Docking and selected views | `src/Portability/Tests/NinaPortableViews/`. | [[04 - Validation/09 - Docking and desktop results]]. |

The `Tests` directory name is historical.
It also contains production adaptation inputs.
Edit tracked transformations and sources for durable changes.
Generated artifact sources alone are not the maintained implementation.

## Startup and equipment

The portable entry initializes the native host, then calls genuine `NINA.App.Main`.
The original Application owns the normal dispatcher lifetime.
The qualification build restricts equipment inventories before view-model construction.
It preserves the real SimulatorCamera and mediators.
It excludes vendor/USB initialization and unapproved plugin intake.

## Limits

A source-built component is not automatically a runnable application closure.
Keep original binary, source-adapted component and generated markup claims separate.
No complete fresh-checkout, one-command App package builder is recorded.
See [[02 - Environment/03 - Build and publication procedures]].

## Sources

- [Application adaptation guide](../../src/Portability/Tests/NinaPortableApplication/README.md).
- [Core and astronomy guide](../../src/Portability/Tests/NinaPortableAstronomy/README.md).
- [[06 - Sources/01 - Conversation decision register#C18 - NINA-first work and endurance order]]
