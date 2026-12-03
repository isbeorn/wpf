---
status: reviewed
updated: 2026-12-03
---
# 04.06 - Folder dialog and path results

## Framework and App changes

**fact**: Commit `4b0da75c8` adds portable OpenFolderDialog through the shared item-dialog lifetime.
Portal responses 1 and 2 are nonaccepted dismissals.
Unknown or malformed responses remain failures.

Commit `bafb5915c` changes four NINA folder-separator expressions.
They use `Path.DirectorySeparatorChar`.
The App's 104 BAML payloads and 115 resource keys remain unchanged.

## Recorded tests

The private protocol fixture passes 40 checks.
Candidate9's actual Escape returned response 2 and aborted NINA with exit -6.
That failed lifetime is retained.

Candidate10 actual GNOME replay passes Cancel, owned-directory acceptance, reopen and Escape.
It preserves owner/modal recovery and closes normally with exit 0.
The selected image directory persists with a Linux trailing slash.

These are REQ-04 results for the selected candidate.
They are not full family12 App qualification.

## Accepted platform limitation

The recorded portal version is 1.14.4.
Its Open/Folder initial-directory hint can be ignored.
Treat the hint as best effort.
No portal upgrade or persistent configuration change is authorized.

## Asset and source links

- Design: [[01 - Architecture/04 - Desktop service contracts]].
- [Portal implementation](../../src/Portability/Backend/NativeHost/Linux/PortalFileDialogs.cs).
- [Protocol fixture](../../src/Portability/Tests/NativeWindowIntegration/FileDialogCases.cs).
- [Candidate publication](../../artifacts/portability/current/nina/folder-path-app-runtime10-20261022-2/publication-handoff.json).
- [Actual candidate close/state](../../artifacts/portability/current/nina/insert-production-replay-20261022-1/native-folder-candidate2-run01/root-closed-verification.json).
