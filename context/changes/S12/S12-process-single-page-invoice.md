---
title: S12 - Process a single-page invoice task
identifier: S12
description: Success-only vertical slice from accepted invoice work to a durably stored task-specific PDF.
status: Ready for Planning
type: feature
priority: P1
depends_on:
  - S01
  - S11
---

## Story

As the Author,
I want an accepted html (invoice) task to progress through processing to success with a real stored PDF,
so that I can verify the first working invoice-generation flow.

## Acceptance Criteria

### AC-01: Report processing when the worker starts accepted work

```gherkin
Given an accepted task contains the agreed invoice fixture and is recorded as Pending
When the worker starts processing that task from the queue
Then the task is recorded as Processing
```

### AC-02: Report success only after storing the task's PDF

```gherkin
Given the worker has rendered a PDF for an accepted task
When the worker records successful completion
Then that task's PDF has already been durably stored
```

## Out of Scope

* Terminal failure recording, application-managed retry policy, attempt exhaustion,
  and recovery of crashed or stuck tasks belong to S04 in the
  [roadmap](../../roadmap.md). Queue redelivery remains the retry mechanism;
  this story does not establish recovery or eventual terminal-outcome guarantees.
* Downloading a succeeded task's PDF and visually inspecting it belong to
  [S13](../S13/S13-retrieve-invoice-pdf.md).
* PDF retention belongs to S06 in the [roadmap](../../roadmap.md).
* No acceptance-to-completion duration or throughput target is promised here.

## Technical Notes

* Follow the [architecture](../../../docs/architecture.md): a separate worker
  consumes `pdf-tasks`. Keep orchestration in Application and Playwright/Storage
  adapters in Infrastructure. Worker registration, queue receive/delete, task
  updates, and PDF storage still need implementation.
* Follow the proposed [sequence](S12-process-single-page-invoice.sequence.md):
  persist Processing, load HTML, render, upload to private `pdfs`, persist
  Succeeded with its PDF association, then acknowledge the message. Proposed
  naming: `{taskId:N}.pdf` and internal `PdfBlobName`. Retain input HTML.
* The [prototype](../../../src/HtmlToPdf.PlaywrightPrototype/README.md) generated
  PDFs on Windows and in Docker via CDP; it does not prove production isolation
  or long-lived worker behavior. Adapt its
  [rendering code](../../../src/HtmlToPdf.PlaywrightPrototype/Program.cs).
* Rendering recipe: `ConnectOverCDPAsync`, fresh disposable context per task,
  JavaScript/service workers/downloads disabled, offline mode, all routed
  requests aborted. Use `SetContentAsync` with load wait, await
  `document.fonts.ready`, then `PdfAsync`: A4, backgrounds on, CSS page size
  preferred. Return PDF bytes/stream for Blob upload.
* The prototype supports inline CSS and `data:` images/fonts; relative assets
  do not resolve against the input file. Blocked/missing resources can still
  yield a PDF. Resource-validation and PDF-link policies remain planning
  decisions; S01 submission validation is unchanged.
* Reuse Chromium per worker per [ADR-001](../../adr/ADR-001-pdf-browser-library.md).
  The [entrypoint](../../../src/HtmlToPdf.PlaywrightPrototype/start-container.sh)
  demonstrates startup, temporary profiles, loopback CDP discovery/readiness,
  and shutdown. Adapt it to the worker's lifetime; keep CDP private.
* Use the [prototype Dockerfile](../../../src/HtmlToPdf.PlaywrightPrototype/Dockerfile)
  as a reference: .NET 10 plus matching Playwright/browser image, non-root user,
  no runtime browser downloads. Pin the shipping image digest per ADR-001.
* Verify target-host sandbox, egress, and resource limits. The local seccomp and
  `SYS_CHROOT` setup is not validated for Azure; `--network none` cannot serve
  a worker needing Storage. Keep the Chromium sandbox enabled. Same-container
  Chromium shares the worker's security boundary and identity exposure; CDP
  and request blocking do not provide isolation. Confirm this trade-off during
  planning before treating the prototype setup as approved deployment design.
* No new 30-second whole-render deadline: Playwright timeouts do not bound the
  full conversion. Reconcile ADR-001's timeout expectation during planning.
  Duplicate-delivery protection and crash recovery remain deferred.
* Preserve the [S11 status contract](../S11/S11-task-status.plan.md#http): only
  `taskId` and `status`; keep PDF references and storage locations internal.
* Follow the [testing strategy](../../testing-strategy.md): verify processing
  order, durable upload before success/acknowledgement, real fixture rendering,
  script/resource restrictions, repeated contexts, and shutdown. Upload failure
  must not record Succeeded; terminal failure recording remains S04.

## Dependencies

* [S01](../S01/S01-accept-invoice.md) provides accepted task IDs, durable pending
  records, stored HTML, and handover for processing.
* [S11](../S11/S11-task-status.md) provides status lookup and the existing
  `Pending`, `Processing`, `Succeeded`, and `Failed` status set. Recording Failed
  is not part of this story.

## Requirement Traceability

| Requirement | Covered by |
| --- | --- |
| FR-007 | AC-01, AC-02 |
| NFR-008 | Successful-result durability only: AC-02. Full terminal-outcome coverage requires S04. |

FR-010 is assigned to S04, not this success-only slice.
