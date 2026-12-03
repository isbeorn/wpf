---
status: reviewed
updated: 2026-12-03
---
# 04.09 - Docking and desktop results

## Docking

**fact**: Actual final7 GNOME replay verifies original inner/outer docking guide glyphs.
It verifies genuine center hover/drop, redocking and saved-layout replay over three normal lifetimes.
Commit `87e4b29bc` repairs decoding of the original indexed-PNG guide assets.

Bounded motion checks observed up to four pixels of transient lag.
The settled error was zero after 150 ms in those profiles.
This is not a universal smoothness or latency claim.

## Desktop input and scale

Actual Xorg evidence verifies published 96/120/96 DPI transitions.
It includes reversible numeric editing and populated menu/submenu navigation.
Escape restores focus and Space reopens the selected menu.
The original settings were restored.

The separate XWayland compositor-scale result stayed at WPF 96 DPI.
It does not qualify WPF fractional DPI or native Wayland.
Physical multi-monitor qualification remains deferred.

Earlier actual clipboard and sequence Open/SaveAs outcomes retain final5 scope.
They do not become family12 passes without a continuity or replay result.

## Traceability and assets

These results support REQ-04.
Design: [[01 - Architecture/04 - Desktop service contracts]].
The original PNG fixtures belong to the image decoder tests.
Their design is [[01 - Architecture/03 - Rendering text and image model]].

## Sources

- [Actual docking](../../artifacts/portability/current/nina/vm-final7-docking-replay-20261022-1/root-verification.json).
- [Actual Xorg](../../artifacts/portability/current/nina/gnome-xorg-combined-execution-20261022-1/root-verification.json).
- [Indexed-PNG asset record](../../src/Portability/Tests/ImagingIntegration/Assets/DecoderFixtures.md).
- [Original guide fixture](../../src/Portability/Tests/ImagingIntegration/Assets/DockPaneEmpty.png).
- [[05 - Decisions/0009 - Keep the docking bridge private]]
