---
status: reviewed
updated: 2026-12-03
source_thread: 01a14de2-beee-7201-8aef-2c6e7070a75a
record_type: reconstructed
---
# 06.01 - Conversation decision register

## Source method and limits

**fact**: These records use user messages available in this conversation.
The thread title is "Assess cross-platform WPF support".
Recent thread status/summaries were also read through the app's read-only thread tool.

The register preserves selected approvals and scope changes.
It is not a complete export of every tool output or agent message.
Exact approval timestamps are unknown unless a cited dated record establishes them.
Commit dates identify recorded implementation, not necessarily the approval time.

Quotes preserve user wording.
The scope statements include the question context for short option replies.
Later explicit instructions supersede earlier conflicting instructions.

## C01 - Initial goal and local execution

**fact**: The user requested a cross-platform WPF fork with NINA as the first target.
The user selected "Linux x64 first, then ARM64 and macOS".
The user authorized phases 0 through 5, a new branch and logical local commits.
The instruction included "Keep everything local and report the feasibility results before moving on."

Record: [[00 - Project/01 - Scope and acceptance criteria]].
Implementation history begins with `d923baacc` on 18 October 2026.

## C02 - Unicode behavior

**fact**: The user selected "Follow Unicode 17 and document Windows differences (Recommended)" for bidi behavior.
The user selected "Use Unicode 17 and document differences" for word-selection character classes.
These choices do not require reproduction of differing Windows native tables.

Record: [[05 - Decisions/0004 - Maintain attributed Unicode 17 sources]].

## C03 - Scientific display workload

**fact**: The user accepted 6000x4000 Gray16 and RGB48 tests as separate workloads.
The proposal specified one full-frame update per second plus interactive zoom/pan.
The later goal accepted the RGB48 deadline and canceled further optimization of it.
The saved goal explicitly says the native RGB48 deadline is good enough.

Record: [[00 - Project/01 - Scope and acceptance criteria]].
Commit `0f41ca95e` records accepted timing on 19 October.

## C04 - Hidden managed composition

**fact**: The user selected "Restore original text while hidden (Recommended)".
The question concerned retaining one composition/undo contract while tentative text was hidden.
This did not authorize or qualify a native IME engine.
The later native IME deferral remains separate.

Related implementation: `8fbb2a7a3` in [[06 - Sources/03 - Branch commit index]].

## C05 - Private managed MessageBox

**fact**: The user selected "Approve the private managed dialog design (Recommended)".
The proposal used genuine WPF controls and owner-only disabling.
A private callback handled NINA's blocked-UI background calls through a fresh dialog thread/session.
The approval preserved public APIs and Windows behavior.

Source context: the MessageBox proposal in this conversation.
Related behavior is documented in the native-window fixture README.

## C06 - Missing double-click distance

**fact**: The user selected "Use the declared 5-pixel fallback (Recommended)".
The fallback applies only when distance is absent.
Valid published values remain authoritative. Invalid data remains an error.

Record: [[01 - Architecture/04 - Desktop service contracts]].

## C07 - Renderer sampling differences

**fact**: The user selected "Document bounded backend differences (Recommended)".
The question compared calibrated Skia output with Windows software sampling.
The approval preserved scientific values and WPF sampling modes.
It did not require a custom Windows-exact sampler.

Record: [[01 - Architecture/03 - Rendering text and image model]].

## C08 - Clipboard and native simplicity

**fact**: The user selected "Allow session-only copies and document the difference".
The user also wrote: "Choose this simplicity over overengineeering."
The context was expected operating-system differences in clipboard and desktop services.
The user did not authorize silent service failures or altered scientific data.

Record: [[05 - Decisions/0006 - Prefer declared native operating-system behavior]].

## C09 - Native IME deferral

**fact**: The user replied "Defer native IME" to the proposed internal IME-base source adaptation.
That approval was not granted.
Ordinary editing and complete Unicode text commits remain required.

Record: [[01 - Architecture/04 - Desktop service contracts]].

## C10 - Private docking bridge

**fact**: The user first replied "Revisit the bridge design" to public NativeHost additions.
The later choice was "Use the private framework bridge (Recommended)".
The revised design used internal PresentationFramework access for the pinned portable AvalonDock component.
The stated trade-off was broad friend access without new public WPF/NativeHost APIs.

Record: [[05 - Decisions/0009 - Keep the docking bridge private]].

## C11 - Simulator-only qualification

**fact**: The user selected "Use a simulator-only qualification build (Recommended)".
The question retained real App/MainWindow, view models, mediators and SimulatorCamera.
It restricted equipment inventories and vendor/USB initialization and deferred downloads.
It retained genuine astronomy libraries and a selected plugin fixture.

Record: [[05 - Decisions/0005 - Qualify an offline single-monitor NINA profile]].

## C12 - Owned backend and focused libraries

**fact**: The user requested removal of dependence on Avalonia's platform layer.
The user allowed Skia and HarfBuzz if focused, established and suitable for redistribution.
The later backend record documents their accepted retention and notices.
That choice is not a blanket legal guarantee for every future dependency.

Record: [[05 - Decisions/0003 - Own the Linux platform adapter]].

## C13 - Attributed Unicode sources

**fact**: The user selected "Maintain the attributed Unicode sources (Recommended)".
The proposal covered 34 pure Unicode algorithm/data files with original licenses and provenance.
It excluded Avalonia UI/runtime services and removed source-import/rewrite preparation.

Record: [[05 - Decisions/0004 - Maintain attributed Unicode 17 sources]].

## C14 - Managed document layout

**fact**: The user selected "Approve managed document layout (Recommended)".
The proposal covered selected Markdown, lists, links, code editors and a table/image fixture.
It preserved genuine WPF document/selection contracts and reused the owned formatter/renderer.
General printing, pagination and rich-text editing remained later targets.

Record: [[05 - Decisions/0010 - Use managed document layout for NINA]].

## C15 - ResizeMode behavior

**fact**: The user selected "Preserve programmatic maximize; document desktop shortcut differences (Recommended)".
The question concerned Openbox requiring native resize permission for programmatic maximize.
WPF caption/border behavior still had to honor ResizeMode.

Record: [[01 - Architecture/04 - Desktop service contracts]].

## C16 - Scientific processing differences

**fact**: The user selected "Process every pixel correctly" for odd-width images.
The alternative was reproduction of the existing Windows padding bug.
The user later selected standard scaling filters with documented Windows differences.
The question retained raw scientific samples, precision/format and exact mirrors.

Record: [[05 - Decisions/0007 - Preserve NINA science through focused adaptations]].

## C17 - Focused Accord adaptation

**fact**: The user selected "Approve focused Accord adaptation (Recommended)".
The proposal source-built the existing dependency with narrow pixel-size changes.
It preserved numerical kernels and required existing LGPL notices/source and regression checks.

Record: [[05 - Decisions/0007 - Preserve NINA science through focused adaptations]].

## C18 - NINA-first work and endurance order

**fact**: The user initially selected "Finish WPF gates first; defer image processing".
The user later selected "Yes, prioritize NINA startup".
The later instruction made NINA-required components the priority and deferred unused WPF capabilities.

The user then questioned lengthy tests while basic requirements remained open.
The implementation plan moved functional checks ahead of endurance.
Commit `f7df4499f` records that order.

Record: [[05 - Decisions/0008 - Finish functional work before endurance]].

## C19 - Offline workflow tests and user interaction

**fact**: The user participated in native docking and picker tests.
Some picker actions differed from the requested sequence.
Those outcomes required clarification rather than invented cancel/accept results.
The user reported that the Focuser moved without crashing, then reported misplaced docking guides.
Later commits repaired the guide path and retained scoped replay evidence.

Record: [[04 - Validation/09 - Docking and desktop results]].

## C20 - Single-monitor profile

**fact**: The user stated that only the existing Linux VM was available.
The user selected "Qualify the single-monitor profile; document multi-monitor as unqualified".
Commit `bcf5e877f` records this scope on 22 October.

Record: [[05 - Decisions/0005 - Qualify an offline single-monitor NINA profile]].

## C21 - Host incident cleanup and renewed permission

**fact**: The user required read-only investigation of the Windows failures and stopped NINA work.
The user later approved removal of the identified 218 PATH entries after backup.
The user then authorized updated incident documentation and resumed implementation and Windows tests.
The concrete host-safety restrictions remain in AGENTS.md.

This history does not authorize unrelated persistent host changes.
The current implementation pause supersedes the earlier instruction to continue.

Record: [[02 - Environment/05 - Host safety and PATH incident]].

## C22 - Storage and manual VM use

**fact**: The user requested removal of artifacts that were no longer needed.
The user authorized `\\10.86.10.22\Belzeberg\tmp` for suitable large temporary artifacts.
The user also used the VM manually between automated tests.
Test state and user activity must therefore be checked, not assumed absent.

Record: [[02 - Environment/06 - State and storage preservation]].

## C23 - Pause and knowledge authority

**fact**: On 3 December 2026, the user requested a pause and an in-depth engineering knowledge base.
The user designated `knowledge/` as authoritative and required targeted retrieval.
The user specified ASD-STE100, Obsidian links, claim labels, document statuses and numbered ADRs.
The primary agent changed the saved implementation goal to paused.

The current source is this user request and the corresponding AGENTS.md update.
Record: [[05 - Decisions/0001 - Use an authoritative engineering knowledge base]].

## C24 - GitHub write confirmation

**fact**: Current user instructions require human confirmation for each concrete GitHub write scope.
Local implementation, preparation or a permissive tool setting does not grant that confirmation.
This knowledge migration remains local.

Source: [AGENTS.md](../../AGENTS.md).

## C25 - Historical reconstruction request

**fact**: During this migration, the user requested use of chat and branch commit history.
The request was: "use the chat and commit history of this branch to recreate historical decisions and documents".
This authorizes reconstruction, not fabricated approval dates or new implementation behavior.

Records: [[06 - Sources/02 - Branch history and reconstruction]] and [[06 - Sources/03 - Branch commit index]].
