---
status: reviewed
updated: 2026-12-03
---
# 04.07 - Scientific imaging results

## Recorded evidence

**fact**: Prepared Gray16 and RGB48 native controls each retain 48 functional checks for 6000x4000 frames.
They cover declared transformations and image interactions.
The user accepted the measured RGB48 timing exception.
Further deadline optimization was canceled.

Earlier original-App families captured and displayed simulator images with finite statistics.
They saved valid FITS files and reloaded through the original thumbnail path.
Scoped annotation preparation, cancellation and recovery results are recorded.
They do not automatically qualify a later family.

## FlatWizard outcome

The actual candidate App produced 17 Mono FLAT FITS files at 640x480.
Each file was 619,200 bytes. Their total size was 10,526,400 bytes.
The recorded BITPIX was 16.
Native image fit, zoom-in and cancellation recovery were observed.

The original VM lacks BoundWidth and BoundHeight.
Those warnings did not block the observed capture/save/display/zoom outcome.
This is a scoped warning disposition, not general viewport or hardware qualification.

## Limits and required criteria

Prepared display is not whole-App acquisition or autofocus.
Random frames without stars do not prove visible annotation geometry or labels.
Keep raw scientific samples separate from presentation pixels.
Verify current capture/save/reload and annotation/recovery where family continuity does not justify reuse.
This supports REQ-03.

## Asset and source links

- Design: [[01 - Architecture/03 - Rendering text and image model]].
- [NINA.Image adaptations and tests](../../src/Portability/Tests/NinaPortableImage/README.md).
- [FlatWizard verification](../../artifacts/portability/current/nina/insert-production-replay-20261022-1/native-folder-candidate2-run01/root-flatwizard-verification.json).
- [FITS samples and metadata](../../artifacts/portability/current/nina/insert-production-replay-20261022-1/native-folder-candidate2-run01/simulator-flat-fits.json).
- [Earlier workflow scopes](../../Documentation/portability/handover-2026-10-27.md#7-what-has-been-achieved).
