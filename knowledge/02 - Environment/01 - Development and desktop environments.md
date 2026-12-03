---
status: reviewed
updated: 2026-12-03
last_live_observation: 2026-10-27
---
# 02.01 - Development and desktop environments

## Recorded environments

**fact**: The repository is `E:\Projects\wpf` on the Windows host.
The implementation branch is `codex/nina-cross-platform`.
The recorded Git origin is `https://github.com/isbeorn/wpf.git`.
Local commits are not proof that this work exists on the remote.

| Purpose | Recorded environment |
| --- | --- |
| Source editing and orchestration | Windows with PowerShell 7. |
| Linux compilation and private fixtures | WSL distribution `Ubuntu`; recorded consumers used Ubuntu 24.04. |
| Real desktop qualification | Hyper-V VM `Linux-Physical-SSD`. |
| Guest OS | Ubuntu 22.04.5 LTS, x86_64; recorded GNOME 42.9 and glibc 2.35. |
| Guest account and address | `stefan@10.86.10.159`. |
| Guest project root | `/home/stefan/wpf-portability-local/`. |

The 27 October observation reported session 2, X11, active and unlocked.
It reported `DISPLAY=:0` and `XAUTHORITY=/run/user/1000/gdm/Xauthority`.
It found no matched NINA process.
These observations are dated. They do not establish current availability.

## Access after resume

Open the console with `vmconnect.exe localhost "Linux-Physical-SSD"`.
SSH uses the existing key `C:\Users\isbeo\.ssh\id_ed25519`.
Do not read, print or transfer the private key into this repository.

The dedicated host-key file is
`artifacts/portability/current/nina/resume-desktop-access-20261021-1/known_hosts`.
The user verified this public fingerprint:

```text
SHA256:fyUeg2rN/webJiYldM39BvYrTAkynVL7F7aUwf13LDQ
```

Use strict host-key checking and the recorded identity.
Verify a changed host key independently.
Read the current desktop environment before automated native input.
Old session 186 and its process IDs are stale.

## Limits

WSL/Xvfb evidence is not real GNOME evidence.
The available guest has one monitor and no usable sound for user-led Orca checks.
Do not create a new prerequisite for the deferred screen-reader scope.

## Sources

- [Environment and read-only observation](../../Documentation/portability/handover-2026-10-27.md#4-environment-and-access).
- [[06 - Sources/01 - Conversation decision register#C20 - Single-monitor profile]]
- [[02 - Environment/05 - Host safety and PATH incident]]
