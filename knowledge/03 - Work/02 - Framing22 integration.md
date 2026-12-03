---
status: draft
updated: 2026-12-03
---
# 03.02 - Framing22 integration

## Requirement

Verify the real Framing view and the original RAMinutes UnitTextBox.
The result must include 21 original required checks and one appended validation/recovery check.
This work supports REQ-01, REQ-04 and REQ-05.

**fact**: No complete accepted family12 Framing22 result is recorded.
The focused Border fix does not close this integration task.
See [[04 - Validation/05 - Border brush ownership results]].

## Unfinished files

These files were already modified before knowledge reconstruction:

```text
src/Portability/Tests/NinaPortableViews/Framing/Build.ps1
src/Portability/Tests/NinaPortableViews/Framing/FramingCases.cs
src/Portability/Tests/NinaPortableViews/Framing/Program.cs
src/Portability/Tests/NinaPortableViews/Framing/README.md
src/Portability/Tests/NinaPortableViews/Framing/Run.sh
src/Portability/Tests/NinaPortableViews/Framing/RuntimeGuards.cs
src/Portability/Tests/NinaPortableViews/Framing/SourceProvenance.json
```

The old handover and the NINA.WPF.Base README also contain unfinished edits.
Preserve all nine files and unrelated untracked configuration.

## Inputs and checks

Build requires a complete ordinary consumer and its publication manifest/hash.
It requires the selected Runtime/Sdk producer intake/hash and exact WPF.Base intake.
It also requires the pinned App.xaml, fresh output and private Linux SDK directory.

The selected WPF.Base must match the provider fields in SourceProvenance.json.
Compile-reference provenance is separate from the runtime actually loaded.
Changing only an intake argument does not rebase an old consumer.

The recorded source list matches the ten corresponding fixture source files.
That integrity result does not prove successful execution.

## Acceptance

- Verify exactly 22 ordered passing checks.
- Retain actual native focus and LostFocus validation outcomes.
- Require Active bindings and correct model retention/recovery.
- Require the selected Default ALC module origins.
- Require exit 0, complete capture and unchanged inputs.
- Require owned Xvfb and child cleanup.
- Preserve the 90-second watchdog and failed attempts.

Do not force a binding update or relax binding status to obtain a pass.
Do not increase the timeout without a demonstrated requirement.
The historical Cache21 freeze does not qualify the appended check.

## Sources

- [Current fixture guide](../../src/Portability/Tests/NinaPortableViews/Framing/README.md).
- [Fixture source/provenance](../../src/Portability/Tests/NinaPortableViews/Framing/SourceProvenance.json).
- [[04 - Validation/08 - Framing renderer results]]
