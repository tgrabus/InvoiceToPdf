---
title: "ADR: Split API integration and end-to-end test hosting"
description: Micro MADR for controlling test dependencies without losing full-stack coverage.
ms.date: 2026-10-13
ms.topic: concept
---

## Status

* Accepted on 2026-10-13 by the author.

## Context and decision drivers

* API integration tests need the real API, application, and Azure Storage implementations while retaining control over their external dependencies.
* Full-stack tests need the real API, worker, and storage composition to verify asynchronous PDF generation.
* One hosting approach does not provide both fine-grained dependency control and the complete production-like application topology.

## Considered options

* Use Aspire for every test. This exercises the full topology but is not the preferred harness when tests need to control individual dependencies.
* Use Testcontainers and custom hosts for every test. This provides control but duplicates the full application composition in test code.
* Split the harness by boundary: Testcontainers for API integration dependencies and Aspire for unmocked end-to-end journeys.

## Decision outcome

* Use `WebApplicationFactory<Program>` with real application and infrastructure registrations, backed by Testcontainers for API integration dependencies.
* Use `Aspire.Hosting.Testing` for the full journey. Do not replace dependencies with mocks in those tests.

## Consequences

* The normal CI test run requires a container runtime and runs both local-container API integration and end-to-end tests.
* Tests against live Azure resources remain separate and are added only for behavior the emulator does not represent.
