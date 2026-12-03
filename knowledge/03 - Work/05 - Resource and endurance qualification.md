---
status: draft
updated: 2026-12-03
---
# 03.05 - Resource and endurance qualification

## Work control and scope

**fact**: Resource execution is paused and remains behind functional qualification.
No accepted Linux memory budget or completed overnight result is recorded.
This task supports REQ-07.

The resource workload is 640x480 Gray16 RANDOM simulation with one-second exposures.
It is separate from the 6000x4000 prepared scientific display workload.

## Existing evidence

The Windows 35-minute reference completed idle, warmup, steady acquisition and recovery blocks.
It recorded 1,462 captures and 1,461 image changes.
A recovery Snapshot and normal shutdown completed.
Hardware, layout and build differences remain explicit.

An early Linux calibration crashed on the ordinary Insert path.
It retained six idle samples, 19 active samples and 48 allocator rows.
It has no recovery block or normal terminal result.
The Insert defect was later repaired and qualified separately.

The collector's Python 3.10 timestamp and absent-root defects have 132 finite controls.
Later resource-authority utilities have 25 finite checks.
Neither result is application, sampler or endurance execution.

## Required future evidence

1. Complete functional qualification first.
2. Select a current publication, fresh desktop binding and exact process ownership.
3. Complete a valid Linux calibration without fabricated samples.
4. Define resource acceptance from measurements and documented scope differences.
5. Run the agreed eight-hour simulator workload.
6. Verify real UI responsiveness and capture throughout the defined checkpoints.
7. Verify cancel/drain, recovery, normal close and fresh relaunch/capture.

Windows working set/private commit is not Linux RSS/PSS.
Cumulative allocation is not live native memory.
Do not claim a leak result from an unmeasured subtraction or an error-free sampler.
Old run06/run07 releases and PIDs are stale records, not current authorization.

## Sources

- [[05 - Decisions/0008 - Finish functional work before endurance]]
- [Interrupted calibration](../../artifacts/portability/current/nina/collector-timestamp-compatibility-20261022-1/growth-successor/RETRY2-FAILED-HANDOFF.json).
- [Finite successor checks](../../artifacts/portability/current/nina/resource-successor-20261022-1/root-finite-verification.json).
- [Resource history](../../Documentation/portability/handover-2026-10-27.md#13-resource-work-retain-it-defer-execution).
