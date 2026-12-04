---
title: S11 - Retrieve invoice task status
identifier: S11
description: Vertical slice for author-only lookup of recorded invoice task progress.
status: Done
type: feature
priority: P1
depends_on:
  - S14
  - S01
---

## Story

As the Author monitoring an accepted invoice task,
I want to retrieve its current status by task ID,
so that I can distinguish pending, processing, succeeded, and failed work.

## Domain Examples

| Task | Recorded state | Expected lookup |
| --- | --- | --- |
| `00000000-0000-0000-0000-000000000001` | Pending | Reports pending |
| `00000000-0000-0000-0000-000000000002` | Processing | Reports processing |
| `00000000-0000-0000-0000-000000000003` | Succeeded | Reports succeeded |
| `00000000-0000-0000-0000-000000000099` | Not recorded | Reports not found |

## Acceptance Criteria

### AC-01: Report the requested task's current state

```gherkin
Given accepted tasks are recorded in the pending, processing, succeeded, and failed states
When the Author looks up each task by its task ID
Then each lookup reports the current recorded state of the requested task
```

### AC-02: Reject lookup of an unknown task

```gherkin
Given no task exists with ID 00000000-0000-0000-0000-000000000099
When the Author looks up that task ID
Then the lookup reports that the task was not found
```

## Out of Scope

* Moving a task through processing to success belongs to [S12](../S12/S12-process-single-page-invoice.md).
* Downloading a succeeded task's PDF by task ID through a separate endpoint, and inspecting its content, belongs to [S13](../S13/S13-retrieve-invoice-pdf.md).
* Recording terminal errors, recovering interrupted work, and enforcing the attempt limit belong to S04.
* Authentication behavior is delivered by [S14](../S14/S14-authenticate-api-requests.md) and is not repeated here.

## Technical Notes

* The task ID returned by [S01](../S01/S01-accept-invoice.md) is the lookup key.
* Status lookup must not expose PDF content, result references, storage locations, or download links, including for succeeded tasks.
* The endpoint route, response contract, and protocol status codes are planning decisions. The observable outcomes above are fixed.

## Dependencies

* [S01](../S01/S01-accept-invoice.md) provides the accepted task ID and durable pending record.
* [S14](../S14/S14-authenticate-api-requests.md) protects the lookup endpoint for author-only access.

## Requirement Traceability

| Requirement | Covered by |
| --- | --- |
| FR-005 | AC-01, AC-02 |

## Completion and Verification

Completed on 2026-10-25 within the simplified scope and agreed test boundaries.
See the [implementation plan and closeout evidence](S11-task-status.plan.md#phase-4-regression-and-closeout).

* AC-01: the API walking skeleton verifies submission and Pending lookup through
  real persistence, including the exact response shape. Application tests verify
  Processing, Succeeded, and Failed without HTTP or storage containers.
* AC-02: application tests verify task_not_found and ErrorKind.NotFound for an
  unknown valid ID and the all-zero GUID, with a different task already recorded.
* The solution build and all 36 API, application, and architecture tests passed.
* Manual inspection confirmed no task-record writes, PDF access, result
  references, storage locations, download links, or lifecycle transitions in the
  lookup flow.

Missing-table differentiation, outage and corrupt-state scenarios, and separate
HTTP failure assertions are not claimed as verified. The remaining limitations
are recorded in the [closeout limitations](S11-task-status.plan.md#closeout-limitations).
