# S12 implementation tasks

Status: Tasks 1-9 implemented previously; Task 10 implemented and smoke-verified on 2026-11-03. See [runtime verification](../S12-runtime-verification.md) for results and existing formatting/renderer limitations. Source: [plan](plan.md) and [specification](../S12-process-single-page-invoice.spec.md).

New tests: Application UseCase coverage and exactly one Infrastructure Playwright rendering test. Existing regression suites remain. No new Azurite fixture, Storage adapter tests, worker tests, or E2E tests. Docker setup is last; runtime/image pinning is not required.

Paths below are repository-relative. Tasks 1-9 retain historical project paths; Task 10 uses the current Tasks module layout.

## Task 1: Add renderer test infrastructure

**Description:** Add the Infrastructure test project and browser dependencies needed for local rendering.

**Acceptance criteria:**
- [x] Add an xUnit v3/MTP Infrastructure test project to the solution, with the unchanged invoice fixture available.
- [x] Add Microsoft.Playwright to Infrastructure and PdfPig to the test project through normal central package management.
- [x] Document compatible local Chromium installation and Playwright-managed startup; no Azurite, Aspire, or worker image dependency.

**Verification:** Solution restore/build and test-project discovery; no placeholder tests.

**Dependencies:** None. **Scope:** Medium, 4 files.

**Files:** `Directory.Packages.props`; `HtmlToPdf.slnx`; `src/HtmlToPdf.Infrastructure/HtmlToPdf.Infrastructure.csproj`; proposed `tests/HtmlToPdf.Infrastructure.Tests/HtmlToPdf.Infrastructure.Tests.csproj`.

## Task 2: Render the invoice fixture

**Description:** Implement the protected production renderer and its single real-browser integration test.

**Acceptance criteria:**
- [x] Reuse a browser launched by Playwright locally or connected over configured CDP; create fresh disposable contexts and configure protections before loading content.
- [x] Follow the load/font/A4/background/CSS-page-size recipe; preserve cancellation and resource ownership.
- [x] One Infrastructure test renders the unchanged invoice and parses a nonempty, exactly one-page PDF using PdfPig, without Azurite.

**Verification:** Run the Infrastructure test project with no Storage configuration, then build the solution.

**Dependencies:** 1. **Scope:** Medium, 4 files.

**Files:** proposed `src/HtmlToPdf.Application/Features/IPdfRenderer.cs`; proposed `src/HtmlToPdf.Infrastructure/PlaywrightPdfRenderer.cs`; proposed `src/HtmlToPdf.Infrastructure/BrowserLifetime.cs`; proposed `tests/HtmlToPdf.Infrastructure.Tests/RendererTests.cs`.

## Checkpoint A: Local rendering

- [x] One real rendering test passes without Azurite or worker Docker setup.
- [x] Solution builds; no additional renderer tests or harnesses introduced.

## Task 3: Persist processing transitions

**Description:** Add the internal result association and narrow processing-write operations.

**Acceptance criteria:**
- [x] Processing updates an existing task; ID and AcceptedAt remain unchanged.
- [x] Success writes Succeeded and a nonempty PdfBlobName together; no upsert or success without a reference.
- [x] Legacy records without the new property remain readable.

**Verification:** Build and run existing Application status tests; verify transition behavior through Task 5's UseCase tests. No new Table integration tests.

**Dependencies:** None. **Scope:** Medium, 4 files.

**Files:** `src/HtmlToPdf.Domain/HtmlToPdfTask.cs`; proposed `src/HtmlToPdf.Application/Features/IProcessingTaskStore.cs`; `src/HtmlToPdf.Infrastructure/TaskEntity.cs`; `src/HtmlToPdf.Infrastructure/AzureTableTaskStore.cs`.

## Task 4: Store private PDF results

**Description:** Upload a task-specific PDF and return its reference only after Blob confirms completion.

**Acceptance criteria:**
- [x] Use private `pdfs`, blob `{taskId:N}.pdf`, and `application/pdf`.
- [x] Await upload completion before returning the reference; failure returns no successful reference.
- [x] Retain input HTML and dispose owned upload resources.

**Verification:** Build and inspect upload/ownership behavior; orchestration uses a substitute in Task 5. No new Blob integration tests.

**Dependencies:** None. **Scope:** Small, 2 files.

**Files:** proposed `src/HtmlToPdf.Application/Features/IPdfStore.cs`; proposed `src/HtmlToPdf.Infrastructure/AzureBlobPdfStore.cs`.

## Task 5: Orchestrate conversion

**Description:** Implement ProcessTaskUseCase and its Application-layer tests using the existing messaging/result pattern.

**Acceptance criteria:**
- [x] Enforce lookup, Processing write, input read, render, upload, and success/reference persistence in order; preserve identity/time.
- [x] Deterministic tests prove later operations wait for preceding writes/uploads; empty or wrong-task references cannot succeed.
- [x] Missing task/input, non-Pending state, adapter failures, and cancellation stop downstream success operations; dispose input without recording Failed or deleting HTML.

**Verification:** Run Application UseCase tests with fakes/substitutes, then build the solution.

**Dependencies:** 2, 3, 4. **Scope:** Small, 2 files.

**Files:** proposed `src/HtmlToPdf.Application/Features/ProcessTaskUseCase.cs`; proposed `tests/HtmlToPdf.Application.Tests/Features/ProcessTaskUseCaseTests.cs`.

## Checkpoint B: Processing behavior

- [x] Application UseCase tests pass and prove ordering/failure boundaries.
- [x] The single Infrastructure rendering test still passes.

## Task 6: Receive and acknowledge deliveries

**Description:** Add a consumption contract while preserving existing enqueue behavior.

**Acceptance criteria:**
- [x] Receive one message with its body and opaque acknowledgement details; preserve GUID message format.
- [x] Delete uses the received message ID/pop receipt; receiving never automatically deletes.
- [x] Empty queue, errors, and cancellation leave messages unacknowledged.

**Verification:** Build and inspect Azure SDK mapping; run existing submission regressions. No new queue integration tests.

**Dependencies:** None. **Scope:** Small, 2 files.

**Files:** proposed `src/HtmlToPdf.Application/Features/ITaskReceiver.cs` including receipt record; `src/HtmlToPdf.Infrastructure/AzureQueueTaskStorage.cs`.

## Task 7: Implement the sequential worker

**Description:** Receive, dispatch through a scoped handler, then acknowledge only successful work.

**Acceptance criteria:**
- [x] Process one task at a time with validated visibility/poll settings.
- [x] Only successful, uncancelled processing permits deletion; delete failure preserves durable success.
- [x] Shutdown stops receives and cancels work/delays; logs contain identifiers/categories only.

**Verification:** Build and inspect acknowledgement/failure/shutdown paths. No new worker test suite.

**Dependencies:** 5, 6. **Scope:** Small, 2 files.

**Files:** `src/HtmlToPdf.Worker/Worker.cs`; proposed `src/HtmlToPdf.Worker/WorkerOptions.cs`.

## Task 8: Activate local worker composition

**Description:** Register worker-only dependencies and keep AppHost project-hosted until final Docker setup.

**Acceptance criteria:**
- [x] Register hosted worker, processing handler, receiver, PDF adapter, renderer, and browser lifetime.
- [x] AppHost supplies inputs, pdfs, queue, and table references; API configuration remains unchanged.
- [x] Host shutdown/browser disposal are wired; unusable browser configuration fails clearly at startup.

**Verification:** Build and run existing regressions; inspect registrations and local resource references. No new composition or Aspire E2E tests.

**Dependencies:** 7. **Scope:** Medium, 4 files.

**Files:** `src/HtmlToPdf.Infrastructure/DependencyInjection.cs`; `src/HtmlToPdf.Worker/Program.cs`; `src/HtmlToPdf.Worker/appsettings.json`; `src/HtmlToPdf.AppHost/AppHost.cs`.

## Checkpoint C: Local implementation

- [x] Worker and AppHost build with the intended registrations.
- [x] Agreed new tests and existing regression suites pass; no expanded test scope.

## Task 9: Verify local regressions

**Description:** Run the agreed checks and record their evidence before packaging.

**Acceptance criteria:**
- [x] Application UseCase tests and the single Infrastructure rendering test pass.
- [x] Existing API/architecture suites and formatting checks pass; no new tests added to those suites.
- [x] Record actual evidence and limits: no independent real-Storage, acknowledgement, or full-flow automation is claimed.

**Verification:** Run the commands in the plan; inspect diff for public contract changes, retention, and sensitive logging.

**Dependencies:** 8. **Scope:** Medium, up to 3 documentation files.

**Files:** proposed `context/changes/S12/S12-runtime-verification.md`; `context/changes/S12/tasks/plan.md`; `context/changes/S12/tasks/todo.md`.

## Task 10: Set up Docker

**Description:** Package the working worker and Chromium after local implementation and regressions pass. No runtime or image-digest pinning requirement.

**Acceptance criteria:**
- [x] Include .NET 10, compatible Chromium/native dependencies, and fallback fonts; install browsers at build time only.
- [x] Run non-root with sandbox enabled and private CDP; handle process startup/readiness/shutdown.
- [x] Smoke-check the packaged worker, Storage access, egress restrictions, and resource limits; record target-host limitations without production provisioning.

**Verification:** Build/smoke-run using the configured container CLI and record commands/results. No additional automated test suite.

**Dependencies:** 9. **Scope:** Medium, 5 files including upstream sandbox profile and shell line-ending policy.

**Files:** [Dockerfile](../../../../src/Tasks/HtmlToPdf.Tasks.Worker/Dockerfile); [start-container.sh](../../../../src/Tasks/HtmlToPdf.Tasks.Worker/start-container.sh); [seccomp-profile.json](../../../../src/Tasks/HtmlToPdf.Tasks.Worker/seccomp-profile.json); [.gitattributes](../../../../.gitattributes); [runtime verification](../S12-runtime-verification.md). AppHost remains project-hosted.

## Final checkpoint

- [x] Agreed new tests and existing regressions pass; Docker smoke results and remaining host limitations are recorded.
- [x] Task 10 adds no automated tests; existing suites pass, including the single rendering test. Prior Tasks module changes already expanded integration coverage.
- [ ] Human review before merge/deploy; neither merge nor deployment is included here.

## Unresolved questions

None for this packaging task. Target-host sandbox/egress feasibility and existing renderer/formatting limitations remain documented in runtime verification.

