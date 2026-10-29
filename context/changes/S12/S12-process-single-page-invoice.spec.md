---
title: S12 - Process a single-page invoice specification
description: Success-path requirements, protection-first rendering policy, and verification boundaries for queued invoice rendering.
status: Draft for review
ms.date: 2026-10-28
ms.topic: concept
---

# Spec: Process a single-page invoice

## Objective

Give the Author the first working background conversion flow: an accepted
invoice task progresses from Pending through Processing to Succeeded, with its
own PDF already durably stored when success is recorded.

This specifies the single capability in the [S12 story](S12-process-single-page-invoice.md).
Queue consumption, rendering, and persistence are parts of that capability;
they do not introduce separately shippable features. The
[proposed sequence](S12-process-single-page-invoice.sequence.md) supplies the
ordering contract. This document is a specification, not an implementation plan.

## Scope and assumptions

- The verification input is the existing synthetic [invoice fixture](../../../samples/invoice.html).
  Single-page output is required for this fixture. S12 does not add general
  page-count validation or change which HTML submissions S01 accepts.
- [S01](../S01/S01-accept-invoice.md) supplies durable HTML, a Pending task,
  and a queued task ID. [S11](../S11/S11-task-status.plan.md#http) supplies
  authenticated status lookup with exactly `taskId` and `status`.
- The success path assumes one delivery of a valid accepted task, without
  concurrent processing of that task. This is a verification condition, not
  an exactly-once delivery guarantee.
- Proposed initial worker concurrency is one task at a time, with one reusable
  Chromium instance per worker. Confirm concurrency during planning.
- Retain accepted HTML after success, as explicitly scoped by S12. The broader
  architecture's terminal-state input cleanup is not implemented here.
- Rely on Playwright's existing timeout behavior for now, as confirmed by the
  Author. No additional application-managed render deadline is introduced.
  This does not establish a bound on the complete conversion.
- Minimize the rendering attack surface before preserving visual fidelity.
  Missing images, fonts, or external styles do not invalidate an otherwise
  generated PDF. Never relax browser protections to restore those assets.

## Existing implementation and required capability

The current [worker](../../../src/HtmlToPdf.Worker/Worker.cs) throws
`NotImplementedException`, and its [host](../../../src/HtmlToPdf.Worker/Program.cs)
does not register it as a hosted service. Existing adapters support queue
submission, task creation/read, and HTML storage/read. They do not yet support
worker receive/delete, processing updates, or PDF storage.

The [AppHost](../../../src/HtmlToPdf.AppHost/AppHost.cs) declares `pdfs` but does
not pass its reference to the worker. The current task model and Table entity
have no PDF association. Planning must provide these missing capabilities
without changing submission or status response contracts.

Implement directly from the story's rendering recipe, as selected by the Author.
The referenced Playwright prototype is absent from this checkout and does not
need to be restored for S12. Its reported Windows/Docker results are historical
context, not verification of the production worker.

## Behavioral requirements

### Processing and durable success

For a valid accepted Pending task, perform these operations in order:

1. Receive its reference from `pdf-tasks`, retaining acknowledgement details.
2. Load the existing task record. Do not create a replacement task.
3. Durably record Processing before loading HTML or starting the renderer.
4. Read that task's accepted HTML from private `inputs` storage.
5. Render the HTML using a fresh browser context.
6. Upload the resulting PDF to private `pdfs` storage and await successful commit.
7. Persist Succeeded and the task's internal PDF association together in the
   same task-record update, preserving its ID and acceptance timestamp.
8. Acknowledge the received message by deleting it only after that update succeeds.

Use the same task ID throughout. The proposed internal association is
`PdfBlobName`, with the blob named `{taskId:N}.pdf` and content type
`application/pdf`. These names follow the story's proposal; planning may refine
the representation while preserving task-specific association and privacy.

For S12 completion, a stored PDF alone is insufficient: the task record must
also durably retain a nonempty reference to that task's PDF. Persist that
reference and Succeeded together; never write Succeeded first and attach the
reference later. If the reference is missing or cannot be saved, the worker
must not report successful completion or acknowledge the message. The Author's
"PDF link" means this internal stored-result reference; it does not require a
public URL or a new field in the S11 status response.

Durable storage means the Blob service has confirmed the upload, and an
independent read can retrieve the committed object. A buffer in the worker,
an initiated upload, or a local PDF file is insufficient. Blob and Table writes
are separate operations; this story does not claim a cross-service transaction.

Processing must be observable in the registry while work is underway. A fast
render may finish between client polls; clients need not observe every state.
Status lookup remains read-only and returns exactly `taskId` and `status`.
PDF references, blob names, storage URLs, and download links remain internal.

### Failure boundaries

- If task lookup, the Processing write, HTML loading, rendering, or PDF upload
  fails, do not record Succeeded or acknowledge the message.
- If the success/reference write fails after PDF upload, do not report successful
  completion or acknowledge the message. A stored PDF with a nonterminal task
  is a possible partial outcome. Never persist Succeeded without its reference.
- If acknowledgement fails after durable success, retain the successful record
  and PDF. Redelivery remains possible; duplicate handling is deferred.
- Missing tasks, missing HTML, malformed queue messages, or cancellation must
  not be converted into successful completion or destructive acknowledgement.
  Detailed operational handling belongs in the plan, without adding a poison
  queue, attempt counter, or terminal-failure workflow to S12.
- Do not record Failed, roll back durable success, delete inputs, or promise
  recovery as part of this slice. Queue redelivery remains the retry mechanism;
  S04 must define recovery of tasks left Pending or Processing.

### Rendering and worker lifetime

Follow [ADR-001](../../adr/ADR-001-pdf-browser-library.md) and the story's recipe:

- Connect to local Chromium with `ConnectOverCDPAsync`; reuse the browser across
  tasks and create a fresh disposable context per task.
- Disable page JavaScript, service workers, and downloads. Set offline mode
  and abort all routed requests before loading submitted HTML.
- Use `SetContentAsync` with load wait, await `document.fonts.ready`, then
  `PdfAsync` with A4, print backgrounds enabled, and CSS page size preferred.
  The controlled font-readiness evaluation is renderer code, not permission
  for submitted page scripts to run.
- Support inline CSS and embedded `data:` images/fonts. Relative paths have no
  input-file base directory. Do not fetch remote assets to complete rendering.
- Blocked or missing source images, stylesheets, or fonts do not by themselves
  prevent Succeeded. Rendering must still produce a PDF, and the PDF and its
  task-specific reference must both be durably stored.
- Prefer omitted assets and available fallback fonts over weakening protection.
  Do not enable external-resource allowlists, local-file asset resolution,
  page scripts, service workers, downloads, or a less restricted fallback
  renderer to improve appearance. Embedded assets remain subject to the story's
  rendering restrictions; their use does not permit external fetching.
- Do not follow or fetch document hyperlinks during rendering. S12 does not
  claim that generated PDFs have been sanitized for use in a PDF viewer;
  renderer request blocking alone does not establish that property.
- Dispose task contexts and streams on success, failure, and cancellation.
  Stop receiving new work during shutdown, clean up the worker-owned browser
  and driver, and never acknowledge incomplete work as successful.

Package the worker for .NET 10 with matching pinned Playwright and Chromium
versions, a pinned shipping image digest, a non-root user, and no runtime
browser downloads. Keep CDP private and the Chromium sandbox enabled.

The Author accepts same-container Chromium and its shared worker security
boundary, including potential worker identity exposure, for S12. CDP and request
blocking are not process isolation. This trade-off does not authorize disabling
the sandbox, elevated privileges, or public CDP. Planning must define and verify
target-host sandbox support, browser egress restrictions, and resource limits.
The worker still requires Storage access. Production provisioning is not part
of this specification.

## Tech stack

Use repository configuration as the version source; the
[technology overview](../../tech-stack.md) contains older scaffold descriptions.

| Component | Current selection |
| --- | --- |
| SDK / target | .NET SDK 10.0.401 with latest-patch roll-forward; `net10.0` |
| Hosting | .NET Worker Service; Aspire 13.6.4 for local composition |
| Persistence | Azure Blob, Queue, and Table Storage; Azurite for local verification |
| Rendering | Microsoft.Playwright and Chromium per ADR-001; exact matching versions and image digest still to select |
| Task statuses | Existing Ardalis.SmartEnum 8.2.0 model |
| Tests | xUnit v3 4.0.2, NSubstitute 6.2.0, Testcontainers.Azurite 4.16.0, NetArchTest.Rules 1.3.2 |

Sources: [SDK configuration](../../../global.json),
[build properties](../../../Directory.Build.props), and
[central package versions](../../../Directory.Packages.props).

## Commands

Run from the repository root. These are verification commands for implementation;
they were not run while drafting this document. Restore requires package access.
Integration tests require a working container runtime. Browser tests additionally
require the pinned browser environment selected during planning.

```powershell
dotnet restore HtmlToPdf.slnx
dotnet build HtmlToPdf.slnx --no-restore
dotnet test --project tests/HtmlToPdf.Application.Tests/HtmlToPdf.Application.Tests.csproj --no-restore
dotnet test --project tests/HtmlToPdf.Api.Tests/HtmlToPdf.Api.Tests.csproj --no-restore
dotnet test --project tests/HtmlToPdf.Architecture.Tests/HtmlToPdf.Architecture.Tests.csproj --no-restore
dotnet format HtmlToPdf.slnx --verify-no-changes --no-restore
dotnet run --project src/HtmlToPdf.AppHost/HtmlToPdf.AppHost.csproj
```

The test commands use the Microsoft.Testing.Platform selection in the SDK
configuration. Planning must verify runner compatibility and add exact commands
for any new integration project and browser/container checks. Existing AppHost
startup alone does not prove S12 works; worker and browser wiring are missing.
In VS Code, use the Aspire lifecycle tools to start and stop the AppHost.

## Project structure

| Location | Responsibility |
| --- | --- |
| [Domain](../../../src/HtmlToPdf.Domain/) | Task identity, status, and task-result association |
| [Application features](../../../src/HtmlToPdf.Application/Features/) | Processing orchestration and library-independent ports |
| [Infrastructure](../../../src/HtmlToPdf.Infrastructure/) | Playwright rendering and Azure Storage adapters |
| [Worker](../../../src/HtmlToPdf.Worker/) | Background receive/acknowledge loop, composition, and process lifetime |
| [AppHost](../../../src/HtmlToPdf.AppHost/) | Local resources and worker references |
| [Application tests](../../../tests/HtmlToPdf.Application.Tests/) | Use-case ordering and failure boundaries with fakes/substitutes |
| [API tests](../../../tests/HtmlToPdf.Api.Tests/) | Existing submission/status contract regressions |
| [Architecture tests](../../../tests/HtmlToPdf.Architecture.Tests/) | Layer and naming constraints |
| [Tests](../../../tests/) | New adapter/worker integration coverage; project placement decided in planning |
| [S12 documents](./) | Story, sequence, specification, and later approved planning artifacts |

## Code style

Follow the [editor configuration](../../../.editorconfig) and existing feature
conventions: four-space indentation, braces on new lines, PascalCase public
members, camelCase parameters, `Async` suffixes, and explicit cancellation tokens.
Use public sealed use cases, existing messaging/result patterns where applicable,
and no `Service` or `Dto` suffixes in Application. Keep Azure and Playwright types
out of Domain and Application; hosts compose adapters rather than owning workflow
rules.

Existing style example from [task-status lookup](../../../src/HtmlToPdf.Application/Features/GetTaskStatusUseCase.cs):

```csharp
public sealed class GetTaskStatusUseCase(ITaskStore taskStore)
    : IQueryHandler<GetTaskStatus, GetTaskStatusResponse>
{
    public async Task<Result<GetTaskStatusResponse>> HandleAsync(
        GetTaskStatus query,
        CancellationToken cancellationToken)
    {
        var task = await taskStore.FindTaskAsync(query.TaskId, cancellationToken);

        if (task is null)
        {
            return Error.NotFound("task_not_found", "No task exists with the requested ID.");
        }

        return new GetTaskStatusResponse(task.TaskId.Value, task.Status.Name);
    }
}
```

## Testing strategy and success criteria

Follow the [testing strategy](../../testing-strategy.md): Given-When-Then names,
Arrange-Act-Assert structure, integration coverage for the walking skeleton,
and focused lower-layer tests for behavior not already established there.
No new percentage coverage target is introduced.

| ID | Required evidence | Verification seam |
| --- | --- | --- |
| SC-01 / AC-01 | Processing is durably recorded before input loading/rendering begins; task ID and acceptance time are preserved. | Application ordering test; Table round-trip integration coverage |
| SC-02 / AC-02 | An accepted fixture task reaches Succeeded through the real worker; an independent Blob read retrieves its committed PDF and the task record retains the matching internal association. | Walking skeleton using real registrations, Azurite, queue receive/delete, and Chromium |
| SC-03 | The fixture produces a parseable, nonempty PDF with exactly one page. A PDF header alone is insufficient evidence. | Real renderer integration test; select inspection tooling during planning |
| SC-04 | Success and a nonempty task-specific PDF reference are persisted together, only after upload completion; acknowledgement follows that persistence. Blocking/failing those operations proves later operations do not run prematurely. | Application ordering tests, Table round-trip coverage, and worker acknowledgement tests |
| SC-05 | Upload failure, a missing PDF reference, or failure to save success and its reference must not produce successful completion or acknowledgement. Earlier processing failures stop the remaining success path. | Focused failure injection at Application/worker seams |
| SC-06 | Submitted scripts do not run; network resources are blocked; inline CSS and embedded image/font assets work under the rendering restrictions. | Real-browser integration checks with controlled inputs and request observation |
| SC-07 | Sequential tasks use fresh contexts without leaking document state; failure/cancellation disposes a context; shutdown releases browser/driver resources without acknowledging unfinished work. | Renderer and worker lifecycle integration checks |
| SC-08 | Distinct task IDs have distinct PDF associations; existing submission and exact status JSON contracts remain intact and expose no storage metadata. | Storage isolation coverage plus existing API regressions |
| SC-09 | Layer constraints remain valid; the worker runs with the selected pinned browser packaging, sandbox enabled, private CDP, and no runtime downloads. | Architecture suite and documented container/host verification |
| SC-10 | An invoice referencing blocked or unavailable images/fonts can complete successfully with a stored PDF and saved reference. No asset-recovery fetch or less restricted render attempt occurs. | Real-browser resource-blocking coverage combined with application completion coverage |

Use deterministic barriers for intermediate-state and ordering assertions instead
of hoping a polling interval catches Processing. Use bounded waits in integration
tests; a test timeout is not a production completion SLA. Keep fixture appearance
review and authenticated PDF download in S13. Do not require byte-identical PDFs
across renders. Do not replace real storage or Chromium with fakes in the walking
skeleton. Local Azurite/container checks do not prove Azure-host isolation.

## Boundaries

### Always

- Preserve S01 acceptance behavior and S11 status shape.
- Keep orchestration in Application and cloud/browser adapters in Infrastructure.
- Store the PDF first, persist its reference together with Succeeded, then
  acknowledge the message.
- Retain input HTML, use synthetic data, and keep runtime storage private.
- Prioritize a smaller rendering attack surface over visual fidelity; accept
  omitted assets without weakening the configured protections.
- Run affected tests and architecture checks before implementation closeout.
- Record unresolved design choices and the limits of deployment evidence.

### Ask first

- Obtain agreement before changing the Author's recorded scope or protection
  decisions. Routine planning details must remain within those decisions.
- Obtain agreement before expanding public APIs, adding failure/recovery policy,
  changing input retention, or introducing unrelated dependencies or CI changes.
- Obtain an explicit security decision for any sandbox or privilege exception,
  as required by ADR-001. Existing story authorization covers the necessary
  worker, renderer, storage updates, and internal PDF association.

### Never

- Mark a task Succeeded before its PDF upload is confirmed or without saving
  its task-specific PDF reference, or acknowledge incomplete work as successful.
- Expose PDF references, credentials, input HTML, or PDF contents in status
  responses or routine logs.
- Disable the Chromium sandbox silently, expose CDP publicly, or describe
  request routing as a complete security boundary.
- Claim exactly-once processing, crash recovery, eventual terminal outcomes,
  throughput, or completion-time guarantees from this success-only slice.
- Add S04 retry/exhaustion/Failed transitions, S13 download/visual review, S06
  retention, benchmark instrumentation, or production provisioning to S12.

## Requirement traceability

| Requirement | S12 coverage |
| --- | --- |
| FR-007 | AC-01 and AC-02, demonstrated by SC-01 through SC-05 and SC-08 |
| NFR-008 | Successful-result durability only; full terminal-outcome coverage remains S04 |
| FR-005 / S11 | Existing status contract preserved, verified by SC-08 |
| FR-008 | Deferred to S13 |
| FR-009 / FR-010 | Deferred to S04 |

## Author decisions

Recorded from specification review on 2026-10-28:

1. **Saved PDF reference:** Succeeded requires a saved reference to the generated
   PDF, in addition to the PDF itself being durably stored. The reference stays
   internal under the existing S11 contract.
2. **Timeouts:** Rely on Playwright timeout behavior for now; do not add a
   separate whole-render deadline. This is the S12 interpretation of ADR-001's
   timeout expectation, not a complete conversion-time guarantee.
3. **Deployment boundary:** Same-container Chromium and the stated shared
   worker identity/security trade-off are accepted. Sandbox and private-CDP
   requirements remain in force; host controls still need verification.
4. **Rendering baseline:** Use the story recipe directly. Restoring the missing
   prototype is not a prerequisite.
5. **Missing assets and protection:** An invoice without its requested fonts or
   images is acceptable. Blocked or missing source assets do not prevent success
   when the PDF and its reference are saved. Minimizing the rendering attack
   surface takes priority over appearance; do not relax controls to recover
   assets. This retains the accepted same-container boundary and does not claim
   complete browser isolation or PDF-viewer sanitization.

## Open questions

None for the S12 behavior specified here. Technical selections remain below.

## Planning details still to select

- Queue visibility and polling settings, concurrency, and shutdown mechanics,
  without implying duplicate protection or crash recovery.
- Matching Playwright/browser versions, shipping image digest, font packaging,
  and PDF inspection tooling for the one-page assertion.
- Target-host sandbox, egress, resource, and CDP controls and verification.

These details must respect the recorded decisions. They do not reopen the
accepted same-container trade-off, story recipe, or timeout approach.
