---
status: reviewed
updated: 2026-12-03
---
# 00.03 - Engineering terminology

Use these terms consistently.
Definitions do not establish implementation support.

| Term | Definition |
| --- | --- |
| WPF | Windows Presentation Foundation, the .NET UI framework that this project ports. |
| NINA | The astronomical imaging application used as the first compatibility target. |
| View model | The application state and commands used by a view. NINA class names often use VM. |
| Linux VM | The Hyper-V virtual machine. This term does not mean a NINA view model. |
| XAML | The declarative UI source used by WPF. |
| BAML | The compiled markup stored in an assembly. |
| Fixture | A controlled test application that exercises real implementation classes. |
| Consumer | An application that uses the portable packages. |
| Publication | A runnable application directory with dependency metadata and selected runtime files. |
| Family | One selected source, package and runtime set with recorded identities and hashes. |
| Stage | A development build composition. It is not automatically a qualified distribution. |
| Intake | A record that identifies exact components, source records and hashes. |
| Carry | Preserved state from a specified normal-close lifetime. |
| PE | A managed executable or assembly file in this project. |
| PDB | A symbol file that records executable identity and compiled source checksums. |
| ALC | A .NET AssemblyLoadContext. |
| Default ALC | The normal application load context. |
| ABI | The binary interface represented by types, signatures and calling conventions. |
| Original-App replay | A test through the actual NINA application and its controls. |
| Native input | Input delivered through the selected operating-system path. |
| Root verification | A check by the primary agent. It does not mean Linux root permission. |
| Qualification | Evidence that defined acceptance criteria pass within a stated scope. |

## Sources

- [27 October terminology](../../Documentation/portability/handover-2026-10-27.md#terms-used-in-the-handover).
- [[04 - Validation/01 - Evidence and status rules]]
