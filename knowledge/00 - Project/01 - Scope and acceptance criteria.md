---
status: reviewed
updated: 2026-12-03
---
# 00.01 - Scope and acceptance criteria

## Goal

**fact**: The target is an open-source WPF implementation that runs NINA beyond Windows.
The platform order is Linux x64, Linux ARM64 and macOS.
The user authorized local work on phases 0 through 5.

The first release profile is offline, simulator-only and single-monitor.
Qualify GNOME/Xorg and GNOME/XWayland separately.
Native Wayland is a separate backend target.

See [[05 - Decisions/0005 - Qualify an offline single-monitor NINA profile]].

## Requirements

| ID | Required behavior | Acceptance evidence |
| --- | --- | --- |
| REQ-01 | Retain genuine WPF controls, bindings, commands, templates and compiled markup. | Construct selected real views. Verify observable binding and command results. |
| REQ-02 | Run the selected NINA shell and profiles. | Verify startup, navigation, persistence and normal close across repeated lifetimes. |
| REQ-03 | Support selected imaging workflows. | Verify capture, display, statistics, processing, save, reload, cancellation and recovery. Preserve scientific samples. |
| REQ-04 | Support required desktop input and services. | Verify native editing, validation, focus, menus, capture, docking, clipboard and dialogs. |
| REQ-05 | Support selected application views. | Verify Guider, profiles, imaging, docking, Framing, sequencer and selected plugin/Markdown behavior. |
| REQ-06 | Deliver ordinary app-local packages. | Verify clean consumer restore, compile, publish and execution with exact package identities. |
| REQ-07 | Complete sustained-operation qualification. | Verify measured acceptance, responsiveness, recovery and normal close/relaunch in the agreed workload. |
| REQ-08 | Preserve source, license and host safety constraints. | Verify provenance and notices. Apply [[02 - Environment/05 - Host safety and PATH incident]]. |

## Deferred scope

Native IME and further screen-reader work are deferred.
Physical multi-monitor tests are deferred because only one monitor is available.
Real equipment, vendor SDKs and arbitrary plugins are outside this first profile.
Native WebView2, general printing and broad rich-text editing remain unqualified.
General WPF features that NINA does not use are later work.

**fact**: Ordinary editing remains required. The IME deferral does not exclude it.
See [[03 - Work/01 - Pending NINA qualification]] for current gaps.

## Performance workloads

The user accepted separate 6000x4000 Gray16 and RGB48 display workloads.
The target includes one full-frame update per second and interactive zoom/pan.
The recorded RGB48 timing exception remains accepted. Further deadline optimization was canceled.

The resource workload is separate: 640x480 Gray16 RANDOM simulator images with one-second exposures.
Do not use one workload to qualify the other.
See [[03 - Work/05 - Resource and endurance qualification]].

## Sources

- [[06 - Sources/01 - Conversation decision register#C01 - Initial goal and local execution]]
- [[06 - Sources/01 - Conversation decision register#C03 - Scientific display workload]]
- [[06 - Sources/01 - Conversation decision register#C18 - NINA-first work and endurance order]]
- [Accepted phase plan](../../Documentation/cross-platform-plan.md), especially phases 0 through 5.
