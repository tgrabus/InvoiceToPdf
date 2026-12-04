# Implementation plan: S12 single-page invoice processing

Status: Tasks 1-9 implemented previously; Docker Task 10 implemented and locally smoke-verified on 2026-11-03. See [runtime verification](../S12-runtime-verification.md) for commands, evidence, and existing limitations. The Docker image requires the documented seccomp profile and runtime network/resource settings.

## Scope

Implement the [S12 specification](../S12-process-single-page-invoice.spec.md): persist Processing, render accepted HTML, commit its PDF, save Succeeded with the PDF reference, then acknowledge the queue message. Preserve S01 submission and S11 status contracts. Retain input HTML.

Author decisions override the earlier plan's broader requirements:

- No runtime/image pinning task.
- Docker setup is the final task.
- New automated coverage consists only of Application UseCase tests and one Infrastructure Playwright rendering test.
- No new Storage adapter, worker lifecycle, API contract, architecture, or E2E tests. Run existing regression suites without expanding them.
- The renderer test needs Chromium, not Azurite, Storage credentials, Aspire, or a worker image.

Recovery, Failed transitions, downloads, retention, benchmarks, CI changes, and production provisioning remain outside S12.

## Implementation decisions

| Concern | Decision |
| --- | --- |
| Ownership | Application orchestrates; Infrastructure owns Azure/Playwright; Worker receives, dispatches, and acknowledges. |
| Result | Internal nullable `PdfBlobName`; blob `{taskId:N}.pdf`, content type `application/pdf`, private `pdfs`. No HTTP field. |
| Writes | Add a narrow processing-write port alongside `ITaskStore`; implement both on `AzureTableTaskStore`. Update existing records, never upsert. |
| Success | Persist Succeeded and a nonempty, task-specific reference in one Table update, only after committed upload. Preserve task ID and AcceptedAt. |
| Compatibility | Keep legacy S11 records readable without a PDF reference. Require a reference for new processing success. |
| Rendering | `IPdfRenderer` accepts HTML stream/cancellation and returns PDF bytes. Application disposes input; renderer disposes task context. |
| Queue | Separate receive/acknowledge port; preserve existing enqueue contract and GUID message format. Keep receipt details out of logs. |
| Composition | Worker-only registrations add processing, PDF storage, receiver, and browser lifetime. API startup must not require browser/PDF configuration. |

Use existing command/result conventions. Missing task/input or non-Pending state does not succeed. Adapter failures stop downstream processing; the worker does not acknowledge unsuccessful work.

## Worker policy

- One replica for local verification, one in-flight task, receive batch size one, no prefetch.
- Proposed configurable defaults: visibility 5 minutes, empty/error polling delay 2 seconds, host shutdown allowance 30 seconds.
- No visibility renewal, immediate requeue, attempt counter, poison queue, or recovery guarantee. Visibility is not a render deadline.
- Persist Processing before reading HTML. Commit PDF before success/reference persistence. Delete queue message only after success.
- Failure before durable success leaves the message unacknowledged. Delete failure after success leaves the PDF and successful record intact.
- Shutdown stops receiving, cancels active work, closes the context, observes outstanding Playwright operations, disposes the driver, and stops/reaps owned Chromium.
- Log identifiers and failure categories only; never HTML, PDFs, credentials, receipts, or storage locations.

## Browser first; Docker last

Use [ADR-001](../../../adr/ADR-001-pdf-browser-library.md) with the Author's pinning exception. Install compatible Playwright/Chromium for local development. Use Playwright `LaunchAsync` locally, with its Chromium sandbox enabled. When `Browser:CdpEndpoint` is configured, connect through CDP instead. Reuse the browser and create a fresh disposable context per task. Production CDP process setup belongs to Docker task 10.

Disable JavaScript, service workers, and downloads; enable offline mode and abort routed requests before loading HTML. Use load wait, controlled `document.fonts.ready` evaluation, A4, backgrounds, and preferred CSS page size. Inline CSS and embedded assets remain supported. Missing assets do not justify weaker protections.

Docker setup follows local implementation and regression checks. Package .NET 10, compatible Chromium/native dependencies, and fallback fonts. Install browsers at image build time; no runtime downloads. Run non-root with sandbox enabled and private CDP. Verify container startup/shutdown, Storage access, egress restrictions, and resource limits. No image-digest pinning requirement.

Target-host sandbox/egress support remains a final packaging/deployment concern. Local success does not prove Azure support. Do not provision production or weaken safeguards to resolve a host limitation.

## Test boundary

### Application UseCase tests

Add processing tests in the existing [Application test project](../../../../tests/HtmlToPdf.Application.Tests/HtmlToPdf.Application.Tests.csproj). Use fakes/substitutes for persistence and rendering.

Cover the ordered success path, preserved identity/time, Processing before input/rendering, upload before success/reference persistence, and no later success operation after failure or cancellation. Use deterministic barriers for asynchronous ordering. Missing or invalid PDF references must not succeed.

### One Infrastructure rendering test

Add `HtmlToPdf.Infrastructure.Tests` with one real Playwright test:

1. Let Playwright launch local sandboxed Chromium.
2. Render the unchanged synthetic invoice fixture through the production renderer.
3. Parse the PDF with test-only PdfPig; assert nonempty output and exactly one page.
4. Dispose context and the Playwright-owned browser and driver.

Use xUnit v3/MTP and the repository's GWT/AAA conventions. This test does not start Azurite or perform Storage operations.

Existing API tests may still require Azurite when run as regressions. No new Aspire/E2E harness is added. The earlier plan's broader test matrix is superseded: this reduced coverage does not independently prove real Storage round trips, queue acknowledgement, or adversarial browser/lifecycle behavior.

## Ordered tasks

1. Add the Infrastructure test project and browser dependencies.
2. Implement the renderer and its single integration test.
3. Persist Processing and success/reference transitions.
4. Store task-specific PDFs.
5. Implement processing orchestration and Application UseCase tests.
6. Add queue receive/acknowledge operations.
7. Implement the sequential worker.
8. Wire worker composition and local AppHost references.
9. Run existing regressions and record local evidence.
10. Set up Docker.

Acceptance criteria, dependencies, and checkpoints: [todo.md](todo.md).

## Verification commands

Run from repository root after the relevant projects exist:

```powershell
dotnet restore HtmlToPdf.slnx
dotnet build HtmlToPdf.slnx --no-restore
dotnet test --project tests/HtmlToPdf.Application.Tests/HtmlToPdf.Application.Tests.csproj --no-restore
dotnet test --project tests/HtmlToPdf.Infrastructure.Tests/HtmlToPdf.Infrastructure.Tests.csproj --no-restore
dotnet test --project tests/HtmlToPdf.Api.Tests/HtmlToPdf.Api.Tests.csproj --no-restore
dotnet test --project tests/HtmlToPdf.Architecture.Tests/HtmlToPdf.Architecture.Tests.csproj --no-restore
dotnet format HtmlToPdf.slnx --verify-no-changes --no-restore
```

MTP/xUnit runner compatibility was confirmed during initial planning; this was not a test-suite pass. Record actual implementation results separately. Docker build/smoke commands belong to the final task after checking the configured container CLI. Use Aspire lifecycle tools for manual VS Code startup.

## Unresolved questions

None for this packaging task. Local Docker Desktop sandbox/egress checks passed. Production target-host feasibility remains unverified; see runtime verification.
