---
title: Testing Strategy
description: Acceptance criterion verification and test boundaries for the API and invoice-processing workflow.
ms.date: 2026-10-21
ms.topic: concept
---

## Test Design per Story

- Before implementation, map agreed examples and material risks to tests in the story or its implementation plan. Use a compact table: acceptance criterion or risk, scenario, entry boundary, observable assertion, and test project. A separate test-plan file is not required.
- Choose the cheapest boundary that can expose the failure. Start with application tests for use-case behavior; add HTTP, persistence, or full-journey coverage where those boundaries introduce a distinct risk.
- Add direct domain tests for complex rules or combinations that are clearer and cheaper to verify independently. Do not test passive DTOs, getters, or trivial constructors merely for coverage.
- Gherkin in Markdown or example tables can define behavior; executable feature files and step-definition infrastructure are not required.

## Skill Guidance

Repository instructions and this strategy define project policy. Installed skills provide on-demand methods, not permission to replace that policy. Surface conflicting skill rules before applying them; do not silently import project layouts, scenario quotas, tools, or completion gates.

| Skill                        | Use                                                                                        |
| ---------------------------- | ------------------------------------------------------------------------------------------ |
| `bdd-methodology`            | Refine or review acceptance examples.                                                      |
| `test-design-mandates`       | Map agreed examples to boundaries and assertions; check for missing or redundant coverage. |
| `clean-architecture-testing` | Select boundaries and doubles using the existing test projects and ADR-004 hosting split.  |

## Layer Mapping

| Project                        | Boundary                                                        | Tools and test behavior                                              |
| ------------------------------ | --------------------------------------------------------------- | -------------------------------------------------------------------- |
| `HtmlToPdf.Application.Tests`  | Application use cases                                           | xUnit v3 tests use focused fakes or substitutes for ports.           |
| `HtmlToPdf.Api.Tests`          | HTTP API plus real application and infrastructure registrations | Use `WebApplicationFactory`, `Testcontainers`.                       |
| `HtmlToPdf.E2E.Tests`          | The complete journey                                            | Use `Aspire.Hosting.Testing`.                                        |
| `HtmlToPdf.Architecture.Tests` | Project dependencies and architecture conventions               | Keep architecture rules separate from behavior and acceptance tests. |
