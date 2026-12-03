---
status: reviewed
updated: 2026-12-03
---
# 00.04 - Knowledge maintenance

## Purpose

Maintain one authoritative explanation for each engineering topic.
Use [[INDEX]] when the topic location is unclear.
The repository rules in [AGENTS.md](../../AGENTS.md) define retrieval and permission requirements.

## Document structure

Use one focused topic per Markdown file.
Use descriptive filenames and Obsidian links for internal references.
Use relative Markdown links for source code, evidence and assets outside the vault.
Keep executable tests and implementation files outside this directory.

Use the document numbering rules in AGENTS.md.
The document title includes its domain and document number.
Keep assigned numbers stable. Add the next unused number for a new topic.
Keep four-digit numbers for ADRs and leave INDEX.md unnumbered.

Each document needs front-matter `status` and `updated` fields.
Use the status definitions in [[04 - Validation/01 - Evidence and status rules]].

Mark supported statements as **fact**.
Mark unverified premises as **assumption**.
Mark estimated or rounded quantities as **approximation**.
State the applicable platform, family, date and limitations.

## Writing

Use ASD-STE100 for authored engineering text.
Use short sentences and active verbs.
Give one instruction in each procedural sentence.
Keep procedural sentences within 20 words and descriptive sentences within 25 words.
Define required technical names in [[00 - Project/03 - Engineering terminology]].

Preserve exact code identifiers, hashes and source quotations.
Historical quotations and commit subjects are source material, not rewritten engineering instructions.
A formal dictionary compliance check has not been performed for this migration.
Review word choice against the specification before claiming formal language compliance.

## Update procedure

1. Identify the requirement, decision or result that changed.
2. Find its authoritative topic document.
3. Read the cited source and the affected section.
4. Change the document and its date.
5. Add evidence and state its scope.
6. Update dependent links or acceptance criteria when necessary.
7. Check changed links, front matter and factual claims.
8. Inspect the final diff. Preserve unrelated work.

Do not copy the same result into multiple current status tables.
Link to the owning result or register instead.
Historical handovers remain dated sources.

## Decision records

Put new ADRs in `05 - Decisions/`.
Use the next unused four-digit number.
Use the existing structure: Context, Decision, Consequences and Sources.
Add validation links when the decision requires measurable behavior.

Record historical decisions as retrospective records.
Separate the approval date from the reconstruction date.
Use `unknown` when the exact approval date is unavailable.
When a decision changes, add a successor and mark the previous record deprecated.
Retain the previous record and a link to its successor.

## Traceability

Link each implementation asset to its requirement, design and validation page.
Use [[00 - Project/01 - Scope and acceptance criteria]] for requirement IDs.
Use [[06 - Sources/01 - Conversation decision register]] for reconstructed user approvals.
Use [[06 - Sources/03 - Branch commit index]] for implementation history.

## Sources

- [[05 - Decisions/0001 - Use an authoritative engineering knowledge base]]
- [ASD-STE100 Issue 9](https://www.asd-ste100.org/assets/files/ASD-STE100_ISSUE9.pdf), sections 4 through 6.
- Current user instructions, recorded in [[06 - Sources/01 - Conversation decision register#C23 - Pause and knowledge authority]].
