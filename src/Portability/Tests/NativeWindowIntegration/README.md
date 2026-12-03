# Genuine WPF Window on the owned Linux backend

This fixture uses actual source-built WPF Window, controls, presentation source, retained renderer and InputManager with the owned X11 peer. Bootstrap is `NativeWindowHost.InitializeForCurrentThread()`. Independent XTest requests, X11 geometry/properties, selection peers and pixel readback observe native behavior. No other UI framework owns the controls.

Run only on a dedicated Xvfb server. X11Fixture publishes private XSETTINGS and refuses to replace an existing owner. Both byte orders, positive boundaries, the declared 5-pixel missing-distance fallback, malformed payloads and setting-name grammar remain covered. Controlled click thresholds test both signs of each axis at 4/5 physical pixels and 399/400 milliseconds through the actual WPF source provider, without claiming exact native sleep timing.

The default sequence preserves hidden construction, actual source/layout, synchronous premultiplied BGRA presentation, buffer validation, previous-frame overlap clear/clip, retained/expose/occlusion repaint, stale-cache and already-equal size requests, paired grow/shrink, zero/subpixel allocation/recovery, one-pixel/DPI round trips, exact RGB48 source preservation and repeated lifetimes. Real Button/TextBox input covers paired keys, all five buttons, held snapshots, outside release, capture transfer/loss/recovery, cursor visibility/shape, disable/enable, activation, Hide/Show, ownership, synchronous modal frames and canceled/accepted/reentrant close.

`--owned-input-only` also checks logical focus restoration between real native
window sources without a second textbox click. Native focus, WPF active source,
remembered scope element, actual keyboard focus, text and binding updates are
separate observations. Explicit focus requests must not transiently restore an
old target. Hidden, disabled, removed and moved remembered targets and reentrant
redirect/close/Hide/disable callbacks remain covered. Restore mode is captured
when the presentation source is constructed, before its lazy input provider;
Auto/None tests change the global default before first input and after later
activation to verify source-lifetime policy. `--chrome-only` additionally pairs
Main-like and owned floating captions with genuine textbox click/key controls,
stationary caption activation, held movement and modal/nonactivation exclusions.

`--empty-window-only --chrome-dpi=96` isolates a genuine transparent borderless
notification-style Window: synchronous empty Show/Hide, item add/remove, native
pixels, same-source reopen and close cleanup. `--minimum-window-extents-only`
also checks both axes around one physical pixel, initial/live sizing, finite
maximum hints, invalid requests and unrelated-window recovery. Repeat at 144
DPI for fractional scaling. The default mode additionally covers the minimum
pixel DPI round trips. The existing watchdog and private-display rules apply.

`--window-frame-only --chrome-dpi=96` requires Openbox and first checks framed
Hide/Show, explicit hidden Left/Top, genuine visible native moves in both
directions and hidden close/save. It then checks a fully acknowledged borderless
outer size before adding/removing a real native frame, later native user
growth/shrink and three framed save/recreate lifetimes. It records native
client/root/frame geometry and visibility separately from public dimensions,
RestoreBounds and pending placement. Logical hiding must not publish native
unmap/reparent coordinates as a new outer location; pre-first-show native
placement remains eligible. The Openbox control clears frame extents on hide;
the retained-frame GNOME ordering is recorded separately and modeled by the
managed lifecycle cases. The mode has three focused cases plus settings and
completion checks. Repeat at 192 DPI for the scaled boundary. It stops after
its first failing case.

| Focused mode | Required observable behavior |
|---|---|
| `--wm-only` | Real EWMH state/restore in both directions, pending geometry, state/DPI callback close and unrelated subsequent frames. Requires a real WM. |
| `--window-presentation-only` | Decorations, topmost and transparent pixels, resize, capture, Hide/Show and owner closure. |
| `--popup-only` | Genuine Classic ComboBox template, separate PopupRoot source, native mouse selection/dismissal, paired Enter/Escape/Tab/Shift+Tab, owner native focus, real grabs, movement, lifecycle and callback reentry. |
| `--mouse-placement-only` | Natural default ToolTip hover, native departure and reopen; Mouse/MousePoint anchors, cursor hotspots, both motion directions and four screen corners. Repeat with `--chrome-dpi=192`. |
| `--popup-placement-only` | Native edge nudging and content-height restriction. Startup scaling comes from native DPI policy/settings. |
| `--popup-reconciliation-only` | Real release over owner/popup/unrelated/root, queued reconciliation, recapture and unmap cleanup. |
| `--popup-alpha-only` | Both StaysOpen values, premultiplied ARGB32 storage, foreign-grab rejection and retry. |
| `--text-commits-only` | Actual BMP keyboard transport plus controlled whole-string/supplementary callback delivery, one routed event, binding, selection replacement, undo/redo, malformed rejection and disabled/hidden/closed isolation. Native Enter/Tab/Ctrl+A remain separate transport assertions. |
| `--owned-input-only` | XKB remapping, Shift/lock snapshots, keypad NumLock, dead/Multi_key compose, supplementary/scalar commits and cancellation through the native decoder and genuine editors. |
| `--clipboard-only` | Public Clipboard/IDataObject/editor paths, independent selections, Unicode, ownership replacement, PRIMARY isolation, snapshots, validation, cancellation, read-only commands and shutdown. |
| `--clipboard-manager-only` | Session-only copies/Flush stay prompt with responsive or stalled managers and do not request persistence. |
| `--file-dialog-protocol <directory>` | Actual Open/Save/OpenFolder APIs/native owners against a private protocol-only portal. Accept/cancel/reuse, folder accept/cancel/veto/multiselect/invalid-result rollback, portal Response 2 dismissal for Open/Save/Folder, portal-version gating, custom CommonDialog rejection, Unicode paths, filters/multiselect, final Save paths, FileOk veto/exception rollback, focus/modality and malformed/closed-request cleanup. |
| `--border-binding-context` | Markup-created control template whose BorderBrush is a SolidColorBrush with its Color bound by ElementName or templated ancestor. Across opaque/semitransparent style swaps of the source color it requires public BindingStatus.Active, the updated bound color, and correct border pixels in RenderTargetBitmap snapshots and native X11 for non-uniform (every pen/geometry branch) and uniform (reused first pen) borders. Needs the runner's owned Xvfb (`WPF_BORDER_BINDING_PRIVATE_X=1`). |
| `--automation-only` | Genuine managed WPF peers, bounds, movement, DPI, focus, close and reopen. This alone does not prove exported AT-SPI. |
| `--atspi-only` | External busctl tree queries and real bound Button invocation, identity, disable/enable, focus, bounds, Hide/Show, pre-layout access and cleanup. |
| `--atspi-text-only` | External text/selection/editing protocol backed by an actual TextBox provider. |
| `--atspi-richtext-only` | Also selects the actual RichTextBox provider case. Qualification remains pending native PTS/managed bottomless document support. |
| `--atspi-disconnect-only` | Real owned-bus disconnect before the queued Closed callback, followed by actual Window/source cleanup. Requires the runner's exact bus PID/start identity. |
| `--primary-screen-only <scale>` | Independent root pixels, observed native screen snapshot, once-only DIP conversion and closed ComboBox metadata. |
| `--virtual-screen-only <scale>` | Four process-wide desktop metrics and resource keys, full bounds versus reserved work area, background reads and immutable startup values. |
| `--splash-only --dpi=96` or `192` | Existing SplashScreen resource/lifetime checks plus independent splash/focus observations. `--splash-unregistered` uses a fresh process for missing-backend failure. |

Popup serial checks construct owned X11 ABI payloads and enter actual core/XI2 handlers. They preserve obsolete/current/newer ordering, both crossing directions and native zero/maximum rollover. Temporary fixture observers count CaptureLost without releasing the independently held real server grab; original callback delegates/router state are restored before ordinary native activity resumes. No production test hook is added.

`--context-menu-only` includes the original NINA Button Click storyboard route,
which opens a ContextMenu without a PlacementTarget. Native input exercises
Escape, submenu command, outside dismissal, reopen and canceled/accepted owner
close. With keyboard focus in A and the pointer over B, ownership remains with
A while MousePoint placement uses the physical cursor over B. The portable
native window is transient for the eligible active keyboard source, which may
itself be a popup; this is an input/lifetime ownership policy, not a claim that
its native parent matches stock Windows. Targets remain null. An explicit
detached target still defers and closes, while a truly ownerless popup remains
unsupported. Hidden, disabled and closing peers must reject native allocation.
Source disposal, native window removal, focus and pointer-grab cleanup are
observable requirements. The stock reference in WindowLifecycleIntegration is
a separate Windows control and does not replace the native Click test.
The focus-A/pointer-B setup first observes a real native B-to-A focus roundtrip
and both WPF keyboard sources. Repeating XSetInputFocus on the already focused
XID need not emit a new focus event after popup input deactivation. Reenable
uses public Window.Activate and observes native/WPF readiness. Cleanup removes
the test's held storyboard before assigning IsOpen, retaining primary and
cleanup exceptions separately.
Initial, secondary, re-shown and detached-target owner windows must independently
reach native MapState 2 before raw focus requests; Show returning does not await
the window manager's map acknowledgement.

Native IME is deferred. IbusTransportChecks.cs is excluded from active compilation and its former mode fails explicitly. Its prior source/evidence cannot qualify composition for this backend. Ordinary native keyboard compose and whole-string commits remain required.

Build from src/Portability with SDK 10.0.401:

```sh
dotnet build Tests/NativeWindowIntegration/NativeWindowIntegration.csproj -c Release -p:RestoreLockedMode=true
```

Existing Tmds.DBus.Protocol is now a direct test reference after removal of the former transitive dependency. No test framework is added. Linux requires Xlib, XInput2, XTest, XFixes, RandR, GLib/GIO, libxkbcommon, fonts and the existing Skia/HarfBuzz native assets. Pass `--font=<absolute pinned DejaVuSans.ttf>` for editor modes. Portal/AT-SPI modes require owned buses and their WPF_FILE_DIALOG_PRIVATE_BUS=1/WPF_ATSPI_PRIVATE_BUS=1 guards. Never attach the protocol-only portal to a live desktop bus.

Each mode requires passing JSON, completion, zero process exit and cleanup. The default watchdog is 40 seconds. Keep exact source/binary/PDB and display/WM scope with results. Prior backend proofs remain historical. Fresh package consumers, GNOME X11, GNOME XWayland, composited ARGB appearance, actual picker UI and Orca are separate qualification gates.

Mouse placement reads one XFixes cursor image snapshot for physical screen
position, occupied alpha extent and hotspot. MousePoint uses the pointer itself;
Mouse clears the occupied cursor bottom using the existing WPF pixel margins.
The existing popup placement algorithm retains DPI conversion, work area
restriction and screen edge nudging. Private Xvfb/Openbox verification passed
all 59 checks: five mouse-placement checks at each of 96 and 192 DPI plus the
existing 49 tooltip, popup and window checks. Actual NINA input and physical
desktop qualification remain separate.

`--message-box-only` exercises the private managed MessageBox through public overloads. It uses actual XTest Enter/Escape/button input, all seven button sets and native close, owner-only modality/focus, repeated and concurrent ownerless calls while the original UI is blocked, exact offhost exception identity and post-failure recovery. The controller resolves concurrent dialog handles before dispatching close input, then joins before another case starts. This qualifies owned private-X11 software input, not physical input or the earlier incomplete Windows stock seven-set calibration.

`--tooltip-only` exercises genuine ToolTip construction, layout, native mapping,
close and reopen with fresh popup sources and pointer-capture cleanup. It also
checks both tooltip animation settings and their resource keys, including local
override/removal. The portable backend disables tooltip animation and fade using
the existing ComboBox animation policy; native Windows branches remain unchanged.
The resource probe enables transparency, matching ToolTip's own popup and its
animation coercion rules. The four focused checks and the existing popup,
window-presentation and ordinary native-window regressions pass on private X11.
Actual NINA capture remains a separate full-application check.

The joint DrawingBrush/virtual-screen family passes all 87 selected native checks:
the prior 59 popup/tooltip/window checks, nine virtual-screen checks at each of
96 and 192 DPI and five primary-screen checks at each DPI. These use fresh owned
Xvfb processes. Declared monitor vectors additionally exercise signed origins,
gaps, enumeration order and fractional DPI conversion through the actual startup
union helper. They do not qualify physical multi-monitor behavior or live desktop
topology changes. Original NINA saved-layout restoration is verified separately
through the full application.
