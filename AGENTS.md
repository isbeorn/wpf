# Knowledge Retrieval

Treat `knowledge/` as the authoritative engineering knowledge base.

**Retrieve information on demand. Never preload the entire vault.**

1. Determine which knowledge domains are relevant to the current task.
2. Search filenames and paths first to identify candidate documents.
3. Use `knowledge/INDEX.md` for navigation when the relevant location is unclear.
4. Search document contents with targeted `rg` queries when necessary.
5. Read only relevant documents or sections. Follow links selectively.
6. Stop retrieving once sufficient information is available.
7. Reuse retrieved context instead of repeatedly reading the same documents.

Prefer narrow searches over broad scans. Do not load unrelated documents or
entire directories. Retrieve background information only for a clear task need.

# Engineering Discipline

- Consult relevant knowledge before you design or implement behavior.
- Prefer validated and reviewed information over preliminary research.
- Never invent measurements, game constants or unsupported claims.
- Identify missing knowledge and research requirements.
- Define measurable acceptance criteria and validation tests.
- Keep facts separate from implementation decisions.
- Update affected knowledge documents when requirements or models change.
- Avoid duplication of information already documented elsewhere.

**Core principle:** Retrieval must be targeted and proportional to the task.
Each feature or asset must link requirements, sources and measurable validation criteria.

# Knowledge base conventions

- Use ASD-STE100 for authored engineering text.
- Use Markdown and Obsidian `[[links]]`. Give each document one focused topic and a descriptive filename.
- Number topic documents as `NN - Topic.md` within each numbered domain.
  Keep `knowledge/INDEX.md` as the navigation entry. Keep four-digit numbers for ADRs.
  Preserve assigned numbers when you add later documents.
- Cite sources. Mark **fact**, **assumption** and **approximation**. State limitations and uncertainties.
- Set front-matter `status` to `draft`, `reviewed`, `validated` or `deprecated`.
- Link assets to their design and validation documents.
- Put new engineering decisions in `knowledge/05 - Decisions/` as numbered ADRs.
  Follow the structure of the existing ADRs. Preserve superseded decisions as deprecated records.
- Keep executable tests and implementation code outside `knowledge/`.
- Use the maintenance procedure in `knowledge/00 - Project/04 - Knowledge maintenance.md`
  when you change knowledge structure, evidence status or historical records.

# Current work control

The user paused WPF/NINA implementation on 3 December 2026.
Documentation and knowledge reconstruction are authorized.
Resume implementation, builds, application probes and resource workloads only
after a new user instruction. Read the current state in
`knowledge/00 - Project/02 - Current engineering state.md` when work resumes.

# Windows host safeguards, 21 October 2026

The user restored Windows after Explorer, Start and Task Manager failed with
`0xc0000017`. The incident audit identified repeated .NET SDK first-run additions
to persistent user PATH as the supported cause. The approved cleanup removed 218
WPF tool-path entries. See
`Documentation/portability/windows-host-incident-2026-10-21.md`.

- The user explicitly authorized resuming NINA implementation and Windows-side
  testing after the cleanup. This is an exception to the earlier Ubuntu-only
  restriction. Keep artifacts and investigation reports inside the workspace.
- Before every .NET SDK invocation, set `DOTNET_ADD_GLOBAL_TOOLS_TO_PATH=false`
  and `DOTNET_GENERATE_ASPNET_CERTIFICATE=false` in the invocation's process
  environment, inherited by all children. Do not persist these variables.
- Capture raw user and machine PATH before and after Windows toolchain batches.
  Stop further execution and report the exact difference if either changes.
  Use the guarded portability entry points. Apply the same
  safeguards to ad hoc commands and generated helper scripts.
- `DOTNET_CLI_HOME`, a private desktop and temporary directories are not host
  isolation boundaries. Do not rely on `DOTNET_SKIP_FIRST_TIME_EXPERIENCE` to
  prevent modern SDK first-run side effects. Never reproduce the oversized-PATH
  failure on this host.
- Do not install, update, replace, remove or repair Windows system, shared or
  user-level .NET runtimes or SDKs. Do not change host registry settings,
  persistent environment variables, services, drivers, boot settings or ACLs.
- Any further host repair or persistent configuration change requires a new
  explicit user instruction for the concrete action. Testing authorization does
  not grant it.
- Apply these restrictions to every delegated agent and every execution route.
- GitHub writes require explicit human confirmation of the concrete target and
  changes. Keep this work local.
