---
description: "Repository-wide engineering interaction and development rules for coding agents."
---

# Context files

Load these on demand; do not read them all upfront.

- `context/prd.md` - product requirements; read for scope and goals.
- `context/shape-notes.md` - shaping notes and early design decisions.
- `context/tech-stack.md` - chosen technologies and versions.
- `context/testing-strategy.md` - test layers, hosting and conventions; read before writing tests.
- `context/backlog/roadmap.md` - roadmap and story ordering.
- `context/adr/` - architecture decision records
- `docs/architecture.md` - current architecture overview.

## Architecture and Conventions

- Use Clean Architecture-lite with vertical slices in Application and Api.

## Project Structure

- `src/` holds Domain, Application, Infrastructure, Api, Worker, AppHost, and ServiceDefaults.
- `tests/` holds Application.Tests (fakes in `Fakes/`), Api.Tests, and Architecture.Tests.