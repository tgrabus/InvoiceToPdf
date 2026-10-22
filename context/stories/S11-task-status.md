---
title: S11 - Retrieve invoice task status
identifier: S11
description: Vertical slice for author-only lookup of recorded invoice task progress.
status: Ready for Planning
type: feature
priority: P1
depends_on:
  - S14
  - S01
---

## Story

As the Author monitoring an accepted invoice task,
I want to retrieve its current status by task ID,
so that I can distinguish pending, processing, succeeded, and failed work and request a PDF only when one is ready.

## Domain Examples

| Task | Recorded state | Expected lookup |
| --- | --- | --- |
| `00000000-0000-0000-0000-000000000001` | Pending | Reports pending and no PDF result |
| `00000000-0000-0000-0000-000000000002` | Processing | Reports processing and no PDF result |
| `00000000-0000-0000-0000-000000000003` | Succeeded, with a recorded PDF result | Reports succeeded and identifies only task 3's PDF result |
| `00000000-0000-0000-0000-000000000004` | Failed | Reports failed and no PDF result |
| `00000000-0000-0000-0000-000000000099` | Not recorded | Reports not found and no task details |

## Acceptance Criteria

### AC-01: Report the requested task's current state

```gherkin
Given accepted tasks are recorded in the pending, processing, succeeded, and failed states
When the Author looks up each task by its task ID
Then each lookup reports the current recorded state of the requested task
```

### AC-02: Expose a PDF result only for successful work

```gherkin
Given the requested task is recorded in one of the states below
When the Author looks up the task by its task ID
Then PDF result visibility matches the recorded state
```

| Recorded state | PDF result visibility |
| --- | --- |
| Pending | No PDF result |
| Processing | No PDF result |
| Failed | No PDF result |
| Succeeded | The PDF result recorded for the requested task |

### AC-03: Reject lookup of an unknown task

```gherkin
Given no task exists with ID 00000000-0000-0000-0000-000000000099
When the Author looks up that task ID
Then the lookup reports that the task was not found
```

## Out of Scope

* Moving a task between states and recording terminal errors belongs to [S12](S12-process-single-page-invoice.md).
* Downloading or inspecting PDF content belongs to [S13](S13-retrieve-invoice-pdf.md).
* Recovering interrupted work and enforcing the attempt limit belongs to S04.
* Authentication behavior is delivered by [S14](S14-authenticate-api-requests.md) and is not repeated here.

## Technical Notes

* The task ID returned by [S01](S01-accept-invoice.md) is the lookup key.
* A successful lookup may expose an opaque reference to the task's PDF result. It must not expose a direct public storage URL.
* The endpoint route, response contract, and protocol status codes are planning decisions. The observable outcomes above are fixed.

## Dependencies

* [S01](S01-accept-invoice.md) provides the accepted task ID and durable pending record.
* [S14](S14-authenticate-api-requests.md) protects the lookup endpoint for author-only access.

## Requirement Traceability

| Requirement | Covered by |
| --- | --- |
| FR-005 | AC-01, AC-02, AC-03 |
