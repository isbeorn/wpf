---
status: reviewed
updated: 2026-12-03
---
# 01.01 - Owned Linux WPF architecture

## Design

**fact**: The port retains the managed WPF programming model.
The owned Linux host supplies native operations through internal portability contracts.
The host does not replace WPF controls or the WPF dispatcher queue.

| Component | Responsibility | Implementation asset |
| --- | --- | --- |
| WindowsBase | Dependency properties, Freezable and dispatcher infrastructure. | `src/Portability/Framework/WindowsBase/` and original managed sources. |
| PresentationCore | Visuals, routed input, retained rendering, text and bitmap APIs. | `src/Portability/Framework/PresentationCore/` and original managed sources. |
| PresentationFramework | Controls, templates, bindings, documents, applications and windows. | `src/Portability/Framework/PresentationFramework/` and original managed sources. |
| System.Xaml and markup compiler | XAML construction, BAML and generated component connections. | `src/Portability/Markup/` and `src/Portability/Framework/System.Xaml/`. |
| NativeHost | X11 windows, native input, desktop services and GLib dispatch. | `src/Portability/Backend/NativeHost/`. |

Initialize `NativeWindowHost` on the intended UI thread before WPF consumes dispatcher or settings services.
Let the normal Application and Dispatcher own the event loop.

## Dependencies

**fact**: The active backend has no Avalonia runtime, framework, build or source-import dependency.
Skia and HarfBuzz remain focused graphics and text dependencies.
The attributed Unicode sources remain directly maintained project sources.
AvalonDock and AvalonEdit are separate NINA control projects.

The initial adapter used Avalonia during experiments.
That approach is historical and deprecated.
See [[05 - Decisions/0011 - Retire the initial Avalonia adapter]].

## Constraints

Preserve the existing public WPF interfaces unless the requirement needs a change.
Keep native handles separate from Windows HWND semantics.
Keep the original Windows compilation path intact.
Do not introduce a second managed UI scheduler.

## Validation

This design supports REQ-01, REQ-04 and REQ-06.
Read [[04 - Validation/09 - Docking and desktop results]] for native evidence.
Read [[04 - Validation/02 - Package and publication register]] for distribution evidence.
Neither page establishes full WPF compatibility.

## Sources

- [[05 - Decisions/0003 - Own the Linux platform adapter]]
- [Owned host design](../../src/Portability/Backend/NativeHost/README.md).
- [Recorded backend decision](../../Documentation/portability/backend-decision.md#approved-owned-linux-backend-19-october-2026).
