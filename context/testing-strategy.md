---
title: Testing Strategy
description: Test boundaries for the combined Tasks host, renderer, and vertical slice architecture.
---

## Test Projects

| Project | Coverage |
| --- | --- |
| [HtmlToPdf.Tasks.Tests](../tests/HtmlToPdf.Tasks.Tests) | Unit tests for Tasks features. No Docker or Chromium. |
| [HtmlToPdf.Tasks.IntegrationTests](../tests/HtmlToPdf.Tasks.IntegrationTests) | Tasks host: API, worker, infrastructure. Azurite and a fake `IPdfRenderer`; no real Renderer, no Chromium. |
| [HtmlToPdf.Renderer.IntegrationTests](../tests/HtmlToPdf.Renderer.IntegrationTests) | Renderer HTTP contract with real Chromium. |
| [HtmlToPdf.E2E.Tests](../tests/HtmlToPdf.E2E.Tests) | Full journey through the Aspire AppHost: Azurite, renderer container, Tasks service, real JWT. |
| [HtmlToPdf.Architecture.Tests](../tests/HtmlToPdf.Architecture.Tests) | Namespace boundaries, feature isolation, single Tasks project, renderer independence, allowed project references. |

## Layout

Tests stay in `tests/`, one project per deployable and test layer. Inside the Tasks unit and integration projects, mirror the production slices: `Features/<Feature>/...` in both. Find all tests of a feature by folder name.

- Cross-feature or host-level tests go to `Infrastructure/` or `Shared/` (fakes, fixtures).
- Renderer integration tests mirror the renderer slices the same way (`Features/<Feature>/`).
- Do not create a test project per slice.
- Tasks.IntegrationTests never hosts the real Renderer. `ApiFixture` replaces `IPdfRenderer` with `FakePdfRenderer`. Real Renderer behavior is covered only by Renderer.IntegrationTests and E2E.

## Test Design

- Feature tests exercise handlers directly with fakes or substitutes. Keep existing acceptance scenarios independent of HTTP hosting.
- Domain tests focus on business rules and invariants when relevant.
- Organize Tasks integration tests under Features/<Feature> (API and worker tests of a slice), Infrastructure, and Shared/Fixtures. Each host fixture owns isolated storage.
- API tests remove only the Tasks background hosted service to keep pending-state and queue assertions deterministic. Authentication tests use the real JWT handler.
- `ApiFixture` runs the Tasks host with the background worker removed, so API tests stay deterministic. Worker tests use `WorkerFixture` (subclass, worker enabled) to run the combined Tasks host with its real background service, isolated Azurite, and a fake `IPdfRenderer`. The full submit-to-PDF journey is covered only by E2E; API and worker slices are tested separately.
- Follow test pyramid principles. Avoid duplicating all feature scenarios through both unit and HTTP tests.
- Use Given-When-Then names and Arrange-Act-Assert structure.

## Categories and execution

Unit tests use Category=Unit. Integration suites use Category=Integration and Area traits: Renderer, Api, Worker, and Hosting. E2E tests use Category=E2E.
Architecture tests use Category=Architecture and remain in a separate project. Traits allow focused execution within each suite.

The repository opts into Microsoft.Testing.Platform in global.json. Build explicitly before running tests:

    dotnet build HtmlToPdf.slnx
    dotnet test --solution HtmlToPdf.slnx --no-build --filter-not-trait "Category=E2E"

E2E is slow (first run builds the renderer image, about 5 minutes) and needs Docker. Run it on demand or in a separate CI job.

Run module unit tests without Docker or Chromium:

    dotnet test --project tests/HtmlToPdf.Tasks.Tests/HtmlToPdf.Tasks.Tests.csproj --no-build

Run all Tasks integrations, including infrastructure and the combined Tasks host with a fake renderer:

    dotnet test --project tests/HtmlToPdf.Tasks.IntegrationTests/HtmlToPdf.Tasks.IntegrationTests.csproj --no-build

Run a focused Tasks integration area, for example API:

    dotnet test --project tests/HtmlToPdf.Tasks.IntegrationTests/HtmlToPdf.Tasks.IntegrationTests.csproj --no-build --filter-trait "Area=Api"

Run renderer integrations (needs Chromium only):

    dotnet test --project tests/HtmlToPdf.Renderer.IntegrationTests/HtmlToPdf.Renderer.IntegrationTests.csproj --no-build

Run the end-to-end journey through the AppHost:

    dotnet test --project tests/HtmlToPdf.E2E.Tests/HtmlToPdf.E2E.Tests.csproj --no-build

Run architecture checks independently:

    dotnet test --project tests/HtmlToPdf.Architecture.Tests/HtmlToPdf.Architecture.Tests.csproj --no-build

Testcontainers requires a running container engine. Install the Playwright browser matching the current package after building:

    pwsh tests/HtmlToPdf.Renderer.IntegrationTests/bin/Debug/net10.0/playwright.ps1 install chromium

Docker is needed by Azurite-backed API and worker tests and by E2E. Chromium is needed only by Renderer.IntegrationTests.
E2E starts the AppHost with Azurite, the renderer container and the Tasks service, then submits an invoice with a real JWT and polls until the task succeeds. It uses the development signing key from `appsettings.Development.json`.
Container packaging, private CDP and network isolation remain manual runtime evidence: see [S15 runtime verification](changes/S15/S15-runtime-verification.md).
Each host fixture owns its resources.
