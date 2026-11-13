---
title: Testing Strategy
description: Test boundaries for the combined Tasks host, renderer, and vertical slice architecture.
---

## Test Projects

| Project | Coverage |
| --- | --- |
| [HtmlToPdf.Tasks.Tests](../tests/HtmlToPdf.Tasks.Tests) | Unit tests for Tasks features. No Docker or Chromium. |
| [HtmlToPdf.Tasks.IntegrationTests](../tests/HtmlToPdf.Tasks.IntegrationTests) | Tasks host: API, worker, infrastructure. Azurite and a fake `IPdfRenderer`; no real Renderer, no Chromium. |
| [HtmlToPdf.Renderer.Tests](../tests/HtmlToPdf.Renderer.Tests) | Unit tests for Renderer features and the Playwright adapter. No Chromium. |
| [HtmlToPdf.Renderer.IntegrationTests](../tests/HtmlToPdf.Renderer.IntegrationTests) | Renderer HTTP contract with real Chromium. |
| [HtmlToPdf.E2E.Tests](../tests/HtmlToPdf.E2E.Tests) | Full journey through the Aspire AppHost: Azurite, renderer container, Tasks service, real JWT. |
| [HtmlToPdf.Architecture.Tests](../tests/HtmlToPdf.Architecture.Tests) | Namespace boundaries, feature isolation, single Tasks project, renderer independence, allowed project references. |

## Layout

Tests stay in `tests/`, one project per deployable and test layer.

- Cross-feature or host-level tests go to `Infrastructure/` or `Shared/` (fakes, fixtures).
- Do not create a test project per slice.

## Test Design

- Feature tests exercise handlers directly with fakes or substitutes. Keep existing acceptance scenarios independent of HTTP hosting.
- Follow test pyramid principles. Avoid duplicating all feature scenarios through both unit and HTTP tests.
- Use Given-When-Then names and Arrange-Act-Assert structure.

## Categories

Unit tests use Category=Unit. Integration suites use Category=Integration.
Architecture tests use Category=Architecture and remain in a separate project. Traits allow focused execution within each suite.
