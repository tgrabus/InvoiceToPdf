# S15 Isolated Rendering API Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Move S12 rendering into a separate API/Chromium container while preserving worker-owned durable success.

**Architecture:** Keep `IPdfRenderer` and processing/storage in Tasks; replace its Playwright adapter with an HTTP adapter. An independent, stateless renderer container targeted at ACA accepts HTML/options and returns PDF bytes, owning only its local Playwright/Chromium lifecycle. It has no application integrations or references to Tasks, its hosts, or ServiceDefaults.

**Tech Stack:** .NET SDK 10.0.401 / `net10.0`; ASP.NET Core; Playwright 1.64.1; existing Aspire 13.6.x; Azure Storage/Azurite; xUnit v3/Microsoft.Testing.Platform; NSubstitute; PdfPig.

**Spec:** [S15 story](../../../context/changes/S15/S15-extract-isolated-renderer.md), [sequence](../../../context/changes/S15/S15-extract-isolated-renderer.sequence.md), [ADR-007](../../../context/adr/ADR-007-colocate-renderer-api-and-chromium.md). Preserve applicable [S12 requirements](../../../context/changes/S12/S12-process-single-page-invoice.spec.md); current source paths and [testing strategy](../../../context/testing-strategy.md) supersede historical paths.

## Current task status

- **Task 1:** Implemented and tested; aligned to the fixed rendering policy of [ADR-008](../../../context/adr/ADR-008-rendering-technical-module-html-only.md).
- **Task 2:** Implemented, tested and aligned to the HTML-only request of ADR-008.
- **Tasks 3–4:** Implement against the HTML-only contract. **Task 5:** Not started.
- **Evidence:** Task 1 commit `a4465d6`; Task 2 commit `a369d95`; review fix `e9f7810`. The last full solution run passed 44 tests before subsequent worktree changes.

## Global Constraints

- “The worker no longer owns or connects directly to Chromium.”
- “Playwright connects through loopback CDP at `http://127.0.0.1:9222`; CDP is not exposed outside the renderer container.”
- “The renderer receives no storage credentials, application dependency secrets, shared sensitive volumes, or runtime identity granting dependency access.”
- “Network restrictions are enforced outside the rendering process; verification records the environment and limits of the evidence.”
- “Rendering or HTTP failure never produces Succeeded or acknowledgement of incomplete work.”
- Preserve Processing → input read → render → committed PDF → atomic Succeeded/reference update → queue deletion. Retain accepted HTML and existing submission/status contracts.
- Preserve A4, print backgrounds, preferred CSS page size, fresh contexts, blocked service workers/downloads/network, inline CSS, and embedded assets. Disable document JavaScript as required by S12/S15.
- Submission API alone validates document size. Renderer accepts the supplied HTML without its own document-size policy or duplicate document validation.
- Renderer has no storage, queue, task-registry, external API, identity-provider, or telemetry-exporter integrations. Local Chromium/CDP is internal to its container; logs go to standard output.
- No worker-to-renderer authentication, S04 durable task recovery/attempt-exhaustion policy, S13 download, S06 retention, pool/allocation policy, benchmark, CI/CD, upgrades, or production provisioning. Bounded HTTP retries within one processing attempt are in S15.
- Disposable renderers using ACA Dynamic Sessions are a future direction, not S15 implementation scope. Add no session SDK, allocation API, session management, or speculative lifecycle abstraction.
- Use synthetic inputs. No performance or ACA security claims from local tests.
- Follow current organization: HTTP routes in `Endpoints`, external integrations in `Infrastructure`, host wiring in `Program.cs`. Keep Tasks feature boundaries unchanged; do not introduce a new application layer, shared-contract project, or generic renderer framework.
- Keep error handling at existing boundaries. Use framework binding, one renderer HTTP exception handler, and the existing worker use-case decorators. Do not catch every exception, classify Playwright messages, wrap exceptions only to rethrow them, or add fallback PDFs.

## Review Focus

1. Retry only transient HTTP outcomes; stop on cancellation and permanent errors (Task 3 unit tests).
2. Replaying rendering may repeat browser work but must not repeat task transitions or PDF persistence (Tasks 3–4).
3. Preserve scripts-disabled/offline/fresh-context configuration and context disposal (Tasks 1–2, focused unit coverage).
4. Preserve request/options and binary one-page PDF response across HTTP (Task 2 contract integration test).
5. Credential/network separation needs packaging inspection and local runtime evidence; contract tests alone do not prove it (Task 5 manual checks).

---

## Decisions and current gaps

- **HTTP:** `POST /internal/render`, `application/json`, body `{"html":"..."}`; success `200 application/pdf` containing raw PDF bytes. No task IDs, storage references, URLs, or fetch instructions cross this boundary.
- **Protocol ([ADR-008](../../../context/adr/ADR-008-rendering-technical-module-html-only.md)):** HTML is the only input; the renderer owns a fixed policy (A4, print backgrounds, preferred CSS page size). Use framework JSON binding for malformed/missing `html` (`400`) and wrong media type (`415`). Keep default handling of unknown JSON properties; no custom parser or schema-validation layer. Expose no format, script, network, file-access, or CDP options. Do not duplicate document validation or reject supplied HTML solely for being empty, whitespace, or larger than the submission API accepts.
- **Document-size ownership (author-confirmed):** existing submission API `SubmitTaskUseCase.MaximumHtmlSizeBytes = 1_000_000` remains the sole application document-size rule. Remove the proposed 8 MiB renderer POST-body cap, custom size-reading middleware and related tests. Renderer reads the delivered HTML/options and renders them. Document inherent host/proxy transport constraints separately; they are not a new renderer document-size policy or a promise of unlimited platform capacity.
- **Access (author-confirmed scope):** worker-to-renderer authentication is deferred for separate investigation. Renderer conversion and health routes are unauthenticated in S15; worker sends no Authorization header. Add no authentication middleware, token providers, JWT issuers, Entra configuration, role assignments, credentials, or authentication packages/tests for this boundary. This is an explicit temporary exception to PRD NFR-001 for the internal renderer only; do not claim renderer authentication compliance. Existing public API JWT authentication and its regression coverage remain unchanged.
- **Network boundary:** keep renderer ingress internal to composition with no public endpoint. Preserve external network restrictions and credential/identity separation; these controls do not authenticate callers. No identity-provider metadata/key-discovery egress is needed in S15. No document-body logging or renderer OpenAPI. Use HTTPS outside local development; certificate validation stays enabled.
- **Addressing:** worker `Renderer:BaseAddress` defaults to Aspire service address `http://renderer`; explicit HTTPS URI supported. Configuration is operator-owned, never document-owned. Disable redirects to prevent accidental alternate endpoints.
- **HTTP retries:** replace the renderer client's inherited standard handler with one `AddResilienceHandler("renderer-retry", ...)` containing only `HttpRetryStrategyOptions`. Use `MaxRetryAttempts = 2` (at most three HTTP sends), `Delay = TimeSpan.FromSeconds(1)`, exponential backoff and jitter, and the library's transient predicate: HTTP `408`, `429`, `5xx`, and `HttpRequestException`. Honor Retry-After through the library. Never retry caller cancellation, redirects, other `4xx`, or a successfully received response that fails PDF validation. Use no hedging or nested retry policies. Handler retries cover sending/response headers; a later PDF-body read failure fails this processing attempt without acknowledgement, rather than adding another retry loop.
- **Retry safety:** renderer has no durable task/storage side effects; a repeated POST can render again but cannot create another task or save its result. Buffer request JSON once so every send uses the same HTML/options. Retry only the HTTP call, never the surrounding use case, upload or success write. A lost response can cause duplicate browser work; S15 makes no exactly-once rendering promise. HTTP retries do not increment S04 logical processing-attempt counts.
- **Timeouts:** preserve existing Playwright operation timeouts and `HttpClient.Timeout = Timeout.InfiniteTimeSpan`; do not inherit the standard handler's 10-second attempt/30-second total timeout. Forward cancellation through HTTP sends, retry delays and response reads. Overall processing deadlines and queue-visibility renewal remain S04 concerns; current queue visibility is 300 seconds.
- **Errors:** protocol errors use framework `400/415`; unsupported option values return `400`. Register `AddProblemDetails` and one `IExceptionHandler` under renderer `ErrorHandling`, following the current API pattern: log unexpected failures once and return generic `500` without document/exception details. Do not classify browser exceptions into `503/504` or inspect exception messages. Readiness alone returns unhealthy `503`. Let rendering, transport and response-read failures propagate to these boundaries; the existing worker decorator supplies failure results after HTTP retries. Cancellation stays cancellation. No additional catch-all blocks, document-size rejection, response-body logging, or HTML logging.
- **Lifecycle:** retain current browser reuse and sequential worker processing without selecting fleet size or future allocation policy. Container entry point starts Chromium and waits for local CDP before host startup. Readiness checks browser connection; disconnection stops renderer host, allowing container restart. Graceful shutdown drains/cancels requests, disposes contexts/driver, then stops Chromium.
- **ACA hosting/future disposal:** target the independent renderer container at ACA, with request/response as its application boundary and no task-specific durable state. The worker calls an operator-configured renderer address. This boundary leaves disposable rendering environments possible later; S15 does not implement ACA Dynamic Sessions, session discovery/allocation, or per-document container disposal.
- **Document JavaScript (author-confirmed decision):** set `JavaScriptEnabled = false` before loading submitted HTML. Current `PdfRenderer` sets it to `true`; Task 1 corrects this with explicit author agreement and regression coverage. Request options must not enable document scripts. Keep the controlled renderer-owned `document.fonts.ready` evaluation. Do not describe this correction as a behavior-preserving move.
- **Sandbox (author-confirmed decision):** Chromium sandbox is disabled for the target ACA renderer because the author's tested ACA environment cannot enable it. Use `--no-sandbox` in the renderer entry point and `ChromiumSandbox = false` for local Playwright launches matching that configuration. This explicitly supersedes S12's sandbox-enabled assumption; do not reopen it as an approval question. Isolation reduces exposure but does not replace the sandbox. Current worker script still contains `--enable-sandbox`; implementation must change that flag when extracting packaging. No new ACA verification was performed during planning.
- **Working tree:** author has committed prerequisite implementation changes and will commit this plan after accepting it, before execution. Do not commit the plan or execute it during review. Recheck actual working-tree state at execution time and preserve unrelated changes.

## File map

Repository-relative paths below are exact; directory entries list files to create.

| Action | Files / responsibility |
| --- | --- |
| Create renderer host | `src/Rendering/HtmlToPdf.Renderer/`: `HtmlToPdf.Renderer.csproj`, `Program.cs`, `IRendererMarker.cs`, `appsettings.json`, `Properties/launchSettings.json` |
| Create HTTP boundary | Same project, `Endpoints/RenderPdfEndpoint.cs`, `Endpoints/RenderPdfRequest.cs`; `ErrorHandling/GlobalExceptionHandler.cs` for the single unexpected-error boundary |
| Transfer PDF/browser implementation | Copy Tasks `Infrastructure/Pdf/PdfRenderer.cs`, `BrowserLifetime.cs`, `ChromiumOptions.cs` into renderer `Infrastructure/Pdf/`; add `RenderPdfOptions.cs` there. Delete Tasks originals at Task 3 cutover |
| Create renderer readiness | Renderer `Infrastructure/Pdf/BrowserReadinessCheck.cs`, `Infrastructure/Pdf/BrowserStartup.cs`; registrations in `Infrastructure/DependencyInjection.cs` |
| Replace worker adapter | Tasks `Infrastructure/Pdf/HttpPdfRenderer.cs`, `RendererOptions.cs`; modify `Infrastructure/DependencyInjection.cs`; remove old Tasks `Infrastructure/Pdf/PdfRenderer.cs` after cutover |
| Composition/dependencies | `HtmlToPdf.slnx`, `Directory.Packages.props`, Tasks/Worker/AppHost project files, Worker `Worker.cs`, `appsettings.json`, AppHost `AppHost.cs` |
| Packaging | Move worker `start-container.sh` into renderer; create renderer `Dockerfile`; simplify worker `Dockerfile`; retire worker browser-specific `seccomp-profile.json` if no longer referenced, without adding sandbox-enabling privileges |
| Tests | One HTTP contract test in existing integration project: `Infrastructure/Renderer/RenderPdfContractTests.cs`; migrate/replace the existing direct invoice browser test. Adapt existing fixtures/worker/workflow tests only as necessary. Unit project: `Infrastructure/Pdf/HttpPdfRendererTests.cs`, `Infrastructure/Renderer/PdfRendererTests.cs`, `Endpoints/RenderPdfEndpointTests.cs`, `ErrorHandling/GlobalExceptionHandlerTests.cs`, existing `Features/ProcessTaskUseCaseTests.cs`; add renderer project reference to its existing project file. Extend existing architecture project/reference checks. |
| Runtime evidence/docs | `docs/s15-renderer-runtime.md`, `context/changes/S15/S15-runtime-verification.md`, `docs/architecture.md`, `context/tech-stack.md`, `context/testing-strategy.md`; add completion links to S15 story/roadmap only after verification |

## Task 1: Extract browser ownership into an independent host

**Files:** renderer host/PDF/browser files in the file map; solution; existing unit/integration project references; `tests/HtmlToPdf.Tasks.Tests/Infrastructure/Renderer/PdfRendererTests.cs`.

**Interfaces:** renderer-local `IBrowserLifetime.GetBrowserAsync(CancellationToken) : Task<IBrowser>`; `BrowserLifetime : IAsyncDisposable`; `PdfRenderer(IBrowserLifetime).RenderAsync(string html, CancellationToken cancellationToken) : Task<byte[]>`. No Tasks dependency.

- [x] Establish build/test baseline using repository commands below. Record existing failures; do not discard unrelated work.
- [x] Add a focused unit test capturing `BrowserNewContextOptions`: fresh context per call, JavaScript disabled, service workers blocked, offline enabled and downloads disabled. Assert context disposal on success and a representative rendering failure; verify caller cancellation propagates. Use substituted Playwright interfaces, not an exception matrix or new real-browser suite.
- [x] Build; expect missing renderer types/reference before extraction.
- [x] Create Web SDK host inheriting `net10.0` with no project references. Extract browser lifetime and retain Tasks originals until Task 3 cutover. Use a fixed production CDP endpoint rather than copying configurable Chromium options. Add Playwright 1.64.1 using central management. Use framework hosting, console logging and health checks directly; no ServiceDefaults, outbound telemetry exporters, application integrations, or storage configuration/packages.
- [x] Extract rendering with supplied options, fresh context, routed-request abort, existing load/font/PDF recipe and `JavaScriptEnabled = false`. ADR-008 supersedes supplied options; fixed-policy alignment remains pending.
- [x] Add `BrowserStartup : IHostedService` with `StartAsync(CancellationToken) : Task` and `StopAsync(CancellationToken) : Task`. Production uses fixed loopback CDP; allow local launch only in Development/Testing, with `ChromiumSandbox = false`. Keep browser readiness and disconnect-triggered host shutdown together under `Infrastructure/Pdf`; register them through `Infrastructure/DependencyInjection.cs`. Check cancellation between Playwright operations and keep context disposal in `await using`; add no generic operation wrapper or recovery/reconnect loop.
- [x] Build and run focused unit tests; passed. Extraction and script-disable correction were committed together as `a4465d6`.

## Task 2: Add the HTTP endpoint and one contract integration test

**Files:** renderer `Endpoints/RenderPdfEndpoint.cs`, `Endpoints/RenderPdfRequest.cs`, `Infrastructure/Pdf/RenderPdfOptions.cs`, `ErrorHandling/GlobalExceptionHandler.cs`, `Program.cs`, `appsettings.json`, `Infrastructure/Pdf/BrowserReadinessCheck.cs`; unit `Endpoints/RenderPdfEndpointTests.cs`, `ErrorHandling/GlobalExceptionHandlerTests.cs`; integration `Shared/Fixtures/RendererFixture.cs`, `Infrastructure/Renderer/RenderPdfContractTests.cs`. Replace existing `Infrastructure/Playwright/PdfRendererTests.cs` invoice test rather than keeping duplicate coverage.

**Interfaces:** `RenderPdfRequest(string? Html)` with required JSON member; `RenderPdfEndpoint.Map(RouteGroupBuilder group) : void`, matching current endpoint classes; `Program.cs` creates `/internal` group. `RendererFixture : WebApplicationFactory<IRendererMarker>, IAsyncLifetime` exposes `CreateRendererClient() : HttpClient` without credentials. `BrowserReadinessCheck.CheckHealthAsync(HealthCheckContext, CancellationToken) : Task<HealthCheckResult>`.

- [x] Write `GivenInvoice_WhenPosted_ThenReturnsSinglePagePdf` using real renderer registrations and Chromium. POST the unchanged invoice fixture and original agreed options without credentials; assert `HttpStatusCode.OK`, `application/pdf`, nonempty bytes, and `Assert.Single(PdfDocument.Open(pdf).GetPages())` with the document disposed. Update for ADR-008 before treating the new contract as verified.
- [x] Build and run `dotnet test --project tests/HtmlToPdf.Tasks.IntegrationTests/HtmlToPdf.Tasks.IntegrationTests.csproj --no-build --filter-trait "Area=Renderer"`; observed missing-route failure. Use `Category=Integration`, `Area=Renderer`.
- [x] Implement the original endpoint using framework JSON binding and typed HTTP results, following `Tasks.Api/Endpoints`. Check required non-null request members and supported options only; do not validate HTML content/size or add a custom POST-body cap. Forward cancellation and return PDF only after context disposal. Wire generic unexpected-error handling once in `Program.cs`; add no endpoint-level `try/catch`. Conversion/readiness/aliveness routes require no authentication. ADR-008 HTML-only alignment remains pending.
- [x] Add focused unit coverage for supported-option rejection and option forwarding, plus one generic handler failure assertion. Do not exhaustively test framework binding or every Playwright exception. No renderer document-validation tests or additional hosted integration scenarios; keep the one real-browser contract test. Replace option-specific assertions when aligning to ADR-008.
- [x] Build and run the original contract test; a parsed one-page PDF passed without storage configuration using already-installed matching Chromium. Browser installation was not repeated.
- [x] Commit endpoint/contract files: `a369d95`; Development bad-request fix: `e9f7810`.
- [x] Align the renderer request, fixed rendering policy, and affected tests with ADR-008.

## Task 3: Cut worker over to an HTTP adapter with bounded transient retries

**Files:** Tasks `Infrastructure/Pdf/HttpPdfRenderer.cs`, `RendererOptions.cs`, DI/project; worker `Worker.cs`/configuration; `tests/HtmlToPdf.Tasks.Tests/Infrastructure/Pdf/HttpPdfRendererTests.cs`; central package references only if needed. Remove old Tasks browser implementation after caller migration.

**Interfaces:** keep `IPdfRenderer.RenderAsync(Stream html, CancellationToken cancellationToken) : Task<byte[]>`; add `HttpPdfRenderer(IHttpClientFactory clientFactory) : IPdfRenderer`; named client `renderer`; `RendererOptions.BaseAddress : Uri`. A private request record matches the wire contract; no renderer-host or shared-contract project reference.

- [ ] Write focused unit tests with a fake `HttpMessageHandler` through the configured renderer retry pipeline. Assert exact route/HTML-only body, no Authorization header, and returned bytes. A `503` then success asserts `Assert.Equal(2, handler.SendCount)`; persistent `503` asserts `Assert.Equal(3, handler.SendCount)` and failure. Cover representative `408`, `429`, transport failure, permanent `400`, and redirect outcomes; cancellation stops retries. Trust the library's transient classification rather than testing every status/exception. Use zero retry delay in tests only.
- [ ] Build/run unit suite; expect missing-adapter or retry-count failures.
- [ ] Implement BOM-aware UTF-8 input reading with `leaveOpen: true`; serialize buffered JSON once. Require `200`, `application/pdf` and nonempty PDF bytes; keep full PDF parsing in the contract test, not the adapter. A wrong content type, empty body or interrupted body read fails without another retry loop. Let transport/status/read exceptions propagate to the existing use-case decorator; add no adapter catch blocks or exception translation. Keep caller-owned stream open.
- [ ] Configure service discovery, disabled redirects and infinite client timeout. Call `RemoveAllResilienceHandlers()`, then add the single retry-only handler specified above. Use existing centrally pinned `Microsoft.Extensions.Http.Resilience`; no package upgrade, extra timeout, circuit breaker or hedging. Unit tests must exercise this registration, not a separately recreated policy.
- [ ] Replace `IPdfRenderer` registration. Remove worker browser injection/startup, Chromium options and Tasks Playwright dependency/sources. Leave processing/storage/queue ordering intact. Dispose owned client/request/response/reader objects.
- [ ] Build and run unit/architecture suites; expect pass. No new worker-registration integration test. Commit: `refactor: render worker tasks through http with transient retries`.

## Task 4: Adapt existing regressions and preserve durable success

**Files:** existing unit processing tests; existing integration project/fixtures/worker/workflow tests; existing architecture project/reference/module tests.

**Interfaces:** `WorkerFixture` owns `RendererFixture` unless supplied one; workflow owns its API/worker/renderer/storage fixtures explicitly. Only worker/API receive Azurite settings. Route named client through `RendererFixture.Server.CreateHandler()`, preserving serialization and retry configuration. TestServer proves the HTTP contract; Task 5 manual smoke proves actual container communication.

- [ ] Adapt existing worker/workflow fixtures for the new HTTP renderer dependency; do not introduce new storage/failure/lifecycle integration suites. Initialize renderer/storage before worker; stop worker before dependencies. Keep bounded cancellation sources alive for complete tests.
- [ ] Retain existing processing tests. Add only missing unit assertions needed for the changed boundary: exhausted HTTP retries never upload PDF or save Succeeded; successful retry stores one PDF and performs one Succeeded/reference update. Use existing fakes/substitutes, not real storage.
- [ ] Preserve worker-owned order: Processing, HTML read, render including retries, committed PDF, Succeeded/reference, queue deletion. Keep existing input retention, task association and public API/auth regressions; no new retry counters or S04 recovery behavior.
- [ ] Extend existing architecture rules: renderer has no project references or application-integration dependencies, including ServiceDefaults/Tasks/Azure adapters; Tasks/worker have no Playwright dependency; hosts do not reference each other. Supply exact project paths because renderer resides under `src/Rendering`. Preserve Tasks feature rules; the small renderer host uses `Endpoints`, `Infrastructure` and `ErrorHandling`, not Tasks module conventions or a new module framework.
- [ ] Build, then run unit/architecture suites, the single new contract test and existing integration regressions. Expected: unchanged behavior remains green with adapted fixtures. Commit: `test: adapt regressions to isolated renderer boundary`.

## Task 5: Package, compose and record local runtime checks

**Files:** renderer/worker Dockerfiles and entry point; AppHost source/project; runtime guide/evidence; architecture/stack/testing docs; S15 completion links.

**Interfaces:** renderer HTTP `8080`; Chromium `127.0.0.1:9222` only; Aspire resource `renderer`; worker setting `Renderer__BaseAddress`. ACA is the target host; renderer has no application integrations, storage credentials, dependency identity, authentication configuration, or Dynamic Sessions configuration.

- [ ] Move entry point into renderer, preserving comments and adapting process names. Replace `--enable-sandbox` with approved `--no-sandbox`; retain non-root user, CDP loopback, startup polling, signal forwarding/watchdog and cleanup. Install matching Playwright browser/fonts at image build time. Keep worker image browser-free; add no sandbox-enabling capabilities. Record resolved versions; no added image-pinning work.
- [ ] Add Dockerfile-backed renderer to Aspire; worker references its internal HTTP endpoint and waits for unauthenticated browser readiness. No renderer external endpoint, storage reference, auth parameter or identity resource.
- [ ] Perform one manual container/Aspire invoice smoke flow. Confirm a parsed one-page PDF, stored result/reference and existing submission/status behavior. Inspect browser-free worker packaging, renderer credentials/mounts/UID, private CDP, and shutdown/browser-crash behavior. Do not build an additional automated integration harness.
- [ ] Retain local isolation verification for AC-04 as manual runtime evidence. Use separate worker/storage and renderer/worker networks plus an external namespace firewall: loopback, established replies and worker-initiated renderer ingress allowed; renderer-initiated worker/storage/metadata/LAN/DNS/internet traffic denied for IPv4/IPv6. Renderer itself gets no network-admin privilege or sensitive mounts. Record positive conversion and raw-socket negative probes; application request blocking/internal networking alone is insufficient proof.
- [ ] Update runtime/architecture/stack/testing docs. Record API-owned document-size validation, integration-free ACA renderer boundary, HTTP retry policy, deferred auth/NFR-001 exception, disabled sandbox, environment, versions and actual isolation probe results. State that ACA Dynamic Sessions/disposable renderers are future scope. Preserve S12 history; ACA controls remain unprovisioned/unverified.
- [ ] Build and run required checks below; no new integration tests beyond the contract test. Link actual AC-01–06 evidence before marking S15 complete. Commit: `build: compose isolated renderer containers`.

## Verification commands

Run from repository root during implementation, not while generating this plan. Before container commands, obtain the configured container CLI using `containerToolsConfig`; write its exact commands into the runtime guide. Docker/Azurite and matching Chromium are prerequisites for integrations; sandbox support is not a prerequisite under the confirmed decision.

```powershell
dotnet build HtmlToPdf.slnx
dotnet test --project tests/HtmlToPdf.Tasks.Tests/HtmlToPdf.Tasks.Tests.csproj --no-build
dotnet test --project tests/HtmlToPdf.Architecture.Tests/HtmlToPdf.Architecture.Tests.csproj --no-build
dotnet test --project tests/HtmlToPdf.Tasks.IntegrationTests/HtmlToPdf.Tasks.IntegrationTests.csproj --no-build --filter-trait "Area=Renderer"
dotnet test --project tests/HtmlToPdf.Tasks.IntegrationTests/HtmlToPdf.Tasks.IntegrationTests.csproj --no-build --filter-trait "Area=Worker"
dotnet test --project tests/HtmlToPdf.Tasks.IntegrationTests/HtmlToPdf.Tasks.IntegrationTests.csproj --no-build --filter-trait "Area=Workflow"
dotnet test --project tests/HtmlToPdf.Tasks.IntegrationTests/HtmlToPdf.Tasks.IntegrationTests.csproj --no-build --filter-trait "Area=Api"
dotnet test --solution HtmlToPdf.slnx --no-build
```

Expected: build succeeds; affected and full suites pass; runtime evidence includes actual successful HTTP PDF conversion and negative isolation probes. Baseline failures must be recorded before edits; never claim preservation from a failing baseline. Establish build/unit/architecture/browser/integration baseline before Task 1, then run each task's focused checks.

## Acceptance mapping

| Criterion | Implementation / proof |
| --- | --- |
| AC-01 boundary | Tasks 1–3; HTTP contract tests and architecture checks |
| AC-02 browser ownership | Tasks 1, 2, 5; focused unit assertions and manual lifecycle/private-CDP checks |
| AC-03 durable success | Tasks 3–4; HTTP retry unit tests, focused processing assertions and retained regressions |
| AC-04 dependency isolation | Tasks 4–5; dependency checks plus manual external-firewall/raw-socket evidence |
| AC-05 packaging/composition | Task 5; separate images and Aspire flow through unauthenticated internal renderer HTTP without renderer storage configuration |
| AC-06 preserved behavior | Tasks 1–4; one HTTP/PDF contract test, protection unit assertions and existing regressions |

## Testing scope

S15 adds one HTTP contract integration test under `Infrastructure/Renderer`, migrating the existing direct-browser invoice assertion into it. Retry behavior, failure propagation and document-context configuration use focused unit tests. Existing integration/architecture tests remain and are adapted only where necessary. Test the changed boundary and durable-success invariant, not every framework exception. Packaging/network/lifecycle checks are manual evidence, not new automated integration suites.

Retry-only configuration follows [Microsoft's HTTP resilience guidance](https://learn.microsoft.com/en-us/dotnet/core/resilience/http-resilience); the S15 retry count/backoff are explicit project choices.

## Unresolved questions

- Renderer authentication is explicitly outside S15 scope and awaits separate investigation; it does not block S15 planning or execution.
- Document-size ownership is resolved: submission API validates size; renderer adds no document-size policy. ACA Dynamic Sessions remains outside S15 scope.
- Before ACA deployment: which external controls enforce renderer isolation? Sandbox is confirmed disabled, not an unresolved question.
