---
title: Testing Strategy
description: Acceptance criterion verification and test boundaries for the API and invoice-processing workflow.
ms.date: 2026-10-26
ms.topic: concept
---

## Test Design per Story

- Use API tests for walking-skeleton integration and HTTP-specific behavior.
- Prefer the lowest layer that can verify the behavior. 


## Layer Mapping

| Project                        | Boundary                                                        | Tools and test behavior                                              |
| ------------------------------ | --------------------------------------------------------------- | -------------------------------------------------------------------- |
| `HtmlToPdf.Application.Tests`  | Application use cases                                           | xUnit v3 tests use focused fakes or substitutes for ports.           |
| `HtmlToPdf.Infrastructure.Tests` | Infrastructure integrations, such as Azure Table Storage or the PDF renderer | Add integration tests where required; use real dependencies (mocked via wiremock) or emulators, with `Testcontainers` where applicable. |
| `HtmlToPdf.Api.Tests`          | HTTP API plus real application and infrastructure registrations | Use `WebApplicationFactory`, `Testcontainers`.                       |
| `HtmlToPdf.Worker.Tests`       | Worker host wiring, queue consumption, acknowledgement and redelivery, and shutdown | Add worker-specific tests when required; host the worker independently and use `Testcontainers` for dependencies where applicable. |
| `HtmlToPdf.E2E.Tests`          | The complete journey                                            | Use `Aspire.Hosting.Testing`.                                        |
| `HtmlToPdf.Architecture.Tests` | Project dependencies and architecture conventions               | Keep architecture rules separate from behavior and acceptance tests. |
