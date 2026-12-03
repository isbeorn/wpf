---
status: reviewed
updated: 2026-12-03
---
# 04.04 - Native text editing results

## Failure and repair

**fact**: Ordinary Insert handling reached Windows TSF registry discovery on Linux.
The registry roots were unavailable and NINA terminated with a NullReferenceException.
A genuine focused TextBox reproduced the same path without NINA.
InputMethod state subscription reproduced a neighboring failure.

Commit `629112d31` caches Windows TSF as unavailable in portable builds.
It preserves the original Windows branch and the existing lock/cache contract.
It does not add native IME support.

## Component validation

Both raw Insert key reports and the public ToggleInsert command pass.
The test verifies insert, overwrite and return to insert.
It verifies actual text, two-way model values and focus.
Eight selected Ubuntu input scenarios pass, including the 37-check Core pipeline.

## Original-App validation

Final8 actual GNOME/Xorg input overtyped 30 to 40 and committed 40 to the real model.
It returned to insertion and recovered to 30 through Delete/Tab.
RAMinutes exercised valid 30, invalid 60, recovery 30, invalid -1, recovery 0 and valid 59.
Invalid values retained the previous coordinates.
The original coordinate object and values were restored.
The App closed normally.

This evidence supports REQ-04 for the selected state.
It does not close [[03 - Work/02 - Framing22 integration]] or native IME qualification.

## Asset and source links

- Design: [[01 - Architecture/04 - Desktop service contracts]].
- Implementation: [Shared capability check](../../src/Microsoft.DotNet.Wpf/src/Shared/MS/Internal/TextServicesLoader.cs).
- Tests: [Input integration](../../src/Portability/Tests/InputIntegration/README.md).
- [Component verification](../../artifacts/portability/current/nina/toggle-insert-20261022-1/root-verification.json).
- [Original-App verification](../../artifacts/portability/current/nina/insert-production-replay-20261022-1/run02-original-app-input-root-verification.json).
