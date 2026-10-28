---
title: Testing Strategy
description: Acceptance criterion verification and test boundaries for the API and invoice-processing workflow.
ms.date: 2026-10-26
ms.topic: concept
---

## Test Design

- Write integration test(s) for walking-skeleton.
- Usecase tests should target Application layer.
- Domain tests should focus on business rules and invariants when it is relevant.
- Infrastructure tests should focus on integrations with external systems and adapters.
- Folow test pyramid principles.
- GWT (Given-When-Then) for naming
- AAA (Arrange-Act-Assert) for structuring test scenarios

## Test Mapping

| Layer Type   | Tool                                         |
| ------------ | -------------------------------------------- |
| Application  | xUnit, Fakes, Substitutes                    |
| Integration  | xUnit, Testcontainers, Wiremock              |
| Presentation | xUnit, WebApplicationFactory, Testcontainers |
| E2E          | xUnit, Aspire.Hosting.Testing                |
| Architecture | xUnit, ArchUnit or similar                   |
