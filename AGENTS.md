This is HTML to PDF conversion solution written in .NET.

## Context files

Load these on demand; do not read them all upfront.

- `context/prd.md` - product requirements; read for scope and goals.
- `context/shape-notes.md` - shaping notes and early design decisions.
- `context/tech-stack.md` - chosen technologies and versions.
- `context/testing-strategy.md` - test layers, hosting and conventions; read before writing tests.
- `context/roadmap.md` - roadmap and story ordering.
- `context/adr/` - architecture decision records
- 
## Architecture
- follow clean architecture 
- load skill when needed `clean-architecture-dotnet`

## Project Structure

- `src/` holds codebase.
- `tests/` holds test projects.

## Plan Mode

- Make the plan extremely concise. Sacrifice grammar for the sake of concision.
- At the end of each plan, give me a list of unresolved questions to answer, if any