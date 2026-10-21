---
title: Testing Strategy
description: Acceptance criterion verification and test boundaries for the API and invoice-processing workflow.
ms.date: 2026-10-13
ms.topic: concept
---

## Acceptance Criteria

* Prioritize automation by failure consequences, not implementation convenience. Automate customer-critical behavior and criteria where failure could lose or corrupt task data, violate authorization or privacy, misreport acceptance or completion, or break the core API-to-worker path.
* Use test names in the form `GivenContext_WhenAction_ThenOutcome`, with `// Arrange`, `// Act`, and `// Assert` sections.
* Assert observable outcomes and persisted state. Assert internal calls or ordering only when the contract requires them.

## Test Layers

| Project                        | Boundary                                                        | Tools and test behavior                                                                                                                                                                                                                   |
|--------------------------------|-----------------------------------------------------------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `HtmlToPdf.Application.Tests`  | Application use cases and failure semantics                     | xUnit v3 tests use focused fakes or substitutes for ports.   |
| `HtmlToPdf.Api.Tests`          | HTTP API plus real application and infrastructure registrations | Use `WebApplicationFactory<Program>`, `HttpClient`, `Testcontainers`. |
| `HtmlToPdf.E2E.Tests`          | The complete journey                   | Use `Aspire.Hosting.Testing`.                                                                                                         |
| `HtmlToPdf.Architecture.Tests` | Project dependencies and architecture conventions               | Keep architecture rules separate from behavior and acceptance tests.                                                                                                            