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
I want an accepted single-page invoice task to progress through processing to success with a real stored PDF,
so that I can verify the first working invoice-generation flow.

## Acceptance Criteria

### AC-01: Report processing when the worker starts accepted work

```gherkin
Given an accepted task contains the agreed invoice fixture and is recorded as Pending
When the worker starts processing that task from the queue
Then the task is recorded as Processing
And that state is observable through status lookup while processing is in progress
```

### AC-02: Report success only after storing the task's PDF

```gherkin
Given the worker has rendered a PDF for an accepted task
When the worker records successful completion
Then that task's PDF has already been durably stored
And the task has an internal association with that stored PDF
And status lookup reports Succeeded with only taskId and status
```

## Out of Scope

* Terminal failure recording, application-managed retry policy, attempt exhaustion,
  and recovery of crashed or stuck tasks belong to S04 in the
  [roadmap](../../roadmap.md). Queue redelivery remains the retry mechanism;
  this story does not establish recovery or eventual terminal-outcome guarantees.
* Downloading a succeeded task's PDF and visually inspecting it belong to
  [S13](../S13/S13-retrieve-invoice-pdf.md).
* Multi-page and non-fixture correctness are not guaranteed by this story.
  This does not introduce fixture-based submission restrictions or change the
  existing HTML acceptance rules.
* PDF retention belongs to S06 in the [roadmap](../../roadmap.md).
* No acceptance-to-completion duration or throughput target is promised here.

## Technical Notes

* Follow the existing [architecture](../../../docs/architecture.md): a dedicated
  worker consumes task references from `pdf-tasks`, reads accepted HTML from
  private input storage, and stores generated PDFs in the private `pdfs` Blob
  container. This is not in-process background rendering inside the API.
* Durable storage means the PDF is persisted in Blob storage, not only in
  worker memory or a temporary local file. Blob naming and the internal mapping
  from task ID to its authoritative PDF are planning decisions.
* Preserve the [S11 status contract](../S11/S11-task-status.plan.md#http).
  The response contains only `taskId` and `status`; PDF references, storage
  locations, download links, and error details remain excluded.
* The mechanism that protects the authoritative result across repeated or
  concurrent deliveries is a planning decision. The acceptance criteria do not
  require exactly-once queue delivery or deduplication of client submissions.
* Require a finite render timeout, as established by
  [ADR-001](../../adr/ADR-001-pdf-browser-library.md). Choose its numeric value
  during planning. The PRD's acceptance-latency target is not a rendering or
  end-to-end completion target.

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
