---
title: Testing Strategy
description: Acceptance criterion verification and test boundaries for the API and invoice-processing workflow.
ms.date: 2026-10-21
ms.topic: concept
---

## Test Design per Story

- One walking skeleton test (happy path scenario) on API level should exist to verify the feature end-to-end flow early.
- All other scenarios should be covered with focused tests at the appropriate boundary level (Application, Infrastructure, Domain).

## Skill Guidance

Repository instructions and this strategy define project policy. Installed skills provide on-demand methods, not permission to replace that policy. Surface conflicting skill rules before applying them; do not silently import project layouts, scenario quotas, tools, or completion gates.

| Skill                        | Use                                                                                        |
| ---------------------------- | ------------------------------------------------------------------------------------------ |
| `test-design-mandates`       | Map agreed examples to boundaries and assertions; check for missing or redundant coverage. |
| `clean-architecture-testing` | Select boundaries and doubles using the existing test projects and ADR-004 hosting split.  |

## Layer Mapping

| Project                        | Boundary                                                        | Tools and test behavior                                              |
| ------------------------------ | --------------------------------------------------------------- | -------------------------------------------------------------------- |
| `HtmlToPdf.Application.Tests`  | Application use cases                                           | xUnit v3 tests use focused fakes or substitutes for ports.           |
| `HtmlToPdf.Api.Tests`          | HTTP API plus real application and infrastructure registrations | Use `WebApplicationFactory`, `Testcontainers`.                       |
| `HtmlToPdf.E2E.Tests`          | The complete journey                                            | Use `Aspire.Hosting.Testing`.                                        |
| `HtmlToPdf.Architecture.Tests` | Project dependencies and architecture conventions               | Keep architecture rules separate from behavior and acceptance tests. |
