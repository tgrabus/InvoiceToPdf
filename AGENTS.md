This is HTML to PDF conversion solution written in .NET.

## Context files

Load these on demand; do not read them all upfront.

Treat `context/**` as read-only by default. Before creating, editing, deleting, moving, or renaming anything there, list the affected paths and proposed changes. Ask for explicit human approval and wait for it before writing. Approval covers only the paths and changes described. A general task request, workflow instruction, or silence is not approval.

- `context/prd.md` - product requirements; read for scope and goals.
- `context/tech-stack.md` - architecture, project responsibilities, technologies, and versions; read before exploring, reviewing, or changing code.
- [Testing strategy](context/testing-strategy.md) - test boundaries, doubles, wiring, and repository conventions; read when planning, writing, or reviewing tests.
- `context/roadmap.md` - roadmap and story ordering.
- `context/adr/` - architecture decision records
- `context/changes/Sxx/` - one story file per roadmap story;


## Project Structure

- `src/` holds codebase.
- `tests/` holds test projects.

## Plan Mode

- Make the plan extremely concise. Sacrifice grammar for the sake of concision.
- At the end of each plan, give me a list of unresolved questions to answer, if any
