---
title: Testing Strategy
description: Acceptance criterion verification and test boundaries for the API and invoice-processing workflow.
ms.date: 2026-10-21
ms.topic: concept
---

## Test Design per Story

- One walking skeleton test (happy path scenario) on API level should exist to verify the feature end-to-end flow early.
- Add tests at other layers only for behavior the API test does not verify

## Layer Mapping

| Project                        | Boundary                                                        | Tools and test behavior                                              |
| ------------------------------ | --------------------------------------------------------------- | -------------------------------------------------------------------- |
| `HtmlToPdf.Application.Tests`  | Application use cases                                           | xUnit v3 tests use focused fakes or substitutes for ports.           |
| `HtmlToPdf.Api.Tests`          | HTTP API plus real application and infrastructure registrations | Use `WebApplicationFactory`, `Testcontainers`.                       |
| `HtmlToPdf.E2E.Tests`          | The complete journey                                            | Use `Aspire.Hosting.Testing`.                                        |
| `HtmlToPdf.Architecture.Tests` | Project dependencies and architecture conventions               | Keep architecture rules separate from behavior and acceptance tests. |
