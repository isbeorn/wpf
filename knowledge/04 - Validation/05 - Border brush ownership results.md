---
status: reviewed
updated: 2026-12-03
---
# 04.05 - Border brush ownership results

## Defect and repair

**fact**: Private render pens gave a shared bound brush an additional InheritanceContext.
The UnitTextBox suffix binding could report PathError while both colors still matched.
Color equality alone was therefore an insufficient assertion.

Commit `2a9c0e11c` disables mentoring before Brush assignment in four Border pen initializers.
The repair follows the existing render-only Shape pattern.
It adds no public API or test-only production structure.

## Recorded verification

Three affected cases fail before the repair.
The ancestor-source control already passes.
After the repair, all four cases pass across five opaque/semitransparent states.
All 20 states require Active bindings and unchanged brush/expression identities.
They compare native X11 and premultiplied bitmap border pixels.
They require transparent bitmap interiors.

Initial failed capture probes are retained.
The final fixture captures the target at its layout origin.
No renderer change, forced binding update, status relaxation or timeout increase produced the pass.

## Limits

The recorded candidate11 feature result is not a complete Framing22 result.
Family12 production contains the committed repair.
The affected ordinary-package and original-App integration still need explicit closure.
See [[03 - Work/02 - Framing22 integration]].

## Asset and source links

- Requirement: REQ-01 and REQ-04 in [[00 - Project/01 - Scope and acceptance criteria]].
- Design: [[01 - Architecture/01 - Owned Linux WPF architecture]].
- [Border implementation](../../src/Microsoft.DotNet.Wpf/src/PresentationFramework/System/Windows/Controls/Border.cs).
- [Public-behavior fixture](../../src/Portability/Tests/NativeWindowIntegration/BorderBindingCases.cs).
- [Before/after verification](../../artifacts/portability/current/border-binding-smoke-20261022-1/root-border-verification.json).
