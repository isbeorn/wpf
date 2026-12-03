---
status: reviewed
updated: 2026-12-03
---
# 01.04 - Desktop service contracts

## Design facts

**fact**: NativeHost owns X11 windows and the GLib event context.
WPF owns focus policy, routed input, modal frames and application lifetime.
The native adapter supplies operating-system observations and operations.

| Service | Accepted contract |
| --- | --- |
| Input | Deliver complete committed Unicode text. Preserve paired native key/button and capture behavior. |
| Double click | Use valid observed time and distance. Use the declared five-pixel distance only when that field is absent. |
| Clipboard | Keep CLIPBOARD separate from PRIMARY. Session-only successful copies are accepted. |
| Open/Save/Folder dialogs | Use the desktop portal with actual ownership and WPF modal recovery. |
| Portal dismissal | Responses 1 and 2 are nonaccepted results. Unknown or malformed responses remain errors. |
| Initial directory | Treat the portal hint as best effort. The recorded portal 1.14.4 can ignore Open/Folder hints. |
| ResizeMode | Preserve programmatic maximize. Document desktop shortcut/menu differences. |
| Native IME | Deferred. Ordinary native text commits remain required. |
| Accessibility | Owned peer export exists. Further real screen-reader qualification is deferred. |

Do not upgrade the guest portal or change persistent settings to conceal a compatibility gap.
Keep accepted OS differences explicit.

## Asset and validation links

The implementation is in `src/Portability/Backend/NativeHost/Linux/`.
Framework dialog implementations are in PresentationFramework's `Microsoft/Win32/` sources.
These assets implement REQ-04.

See [[04 - Validation/06 - Folder dialog and path results]].
See [[04 - Validation/04 - Native text editing results]].
See [[04 - Validation/09 - Docking and desktop results]].

## Sources

- [NativeHost contract](../../src/Portability/Backend/NativeHost/README.md#desktop-contracts).
- [[05 - Decisions/0006 - Prefer declared native operating-system behavior]]
- [[06 - Sources/01 - Conversation decision register#C09 - Native IME deferral]]
