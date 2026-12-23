---
title: S13 - Retrieve a generated invoice PDF
identifier: S13
description: Vertical slice for protected task-specific PDF download.
status: Ready for Planning
type: feature
priority: P1
depends_on:
    - S14
    - S12
---

## Story

As the Author running an invoice test series,
I want to download the Task PDF of a succeeded invoice task by its task ID,
so that I can inspect that invoice without waiting for unrelated tasks or the whole run to finish.

## Domain Examples

| Task                                   | Recorded state | Task PDF | Expected download            |
| -------------------------------------- | -------------- | -------- | ---------------------------- |
| `00000000-0000-0000-0000-000000000003` | Succeeded      | Stored   | Returns that task's Task PDF |
| `00000000-0000-0000-0000-000000000001` | Pending        | None     | Reports not found            |
| `00000000-0000-0000-0000-000000000002` | Processing     | None     | Reports not found            |
| `00000000-0000-0000-0000-000000000005` | Failed         | None     | Reports not found            |
| `00000000-0000-0000-0000-000000000099` | Not recorded   | None     | Reports not found            |

## Acceptance Criteria

### AC-01: Download returns the requested succeeded task's PDF

```gherkin
Given task 00000000-0000-0000-0000-000000000003 has succeeded with a stored Task PDF
When the Author downloads the PDF of task 00000000-0000-0000-0000-000000000003
Then the Author receives the Task PDF
```

### AC-02: Unknown task has no PDF to download

```gherkin
Given no task exists with ID 00000000-0000-0000-0000-000000000099
When the Author downloads the PDF of that task ID
Then the download reports that the task was not found
```

### AC-03: Tasks that have not succeeded expose no PDF

```gherkin
Given a task is recorded as <state>
When the Author downloads the PDF of that task
Then the download reports that the PDF was not found

Examples:
  | state      |
  | Pending    |
  | Processing |
  | Failed     |
```

## Out of Scope

- Caching of the Task PDF. No response sets cache headers.
- Visual verification of PDF content, manual or automated.

## Dependencies

- [S14](../../archive/S14/S14-authenticate-api-requests.md) (Done) protects the new
  endpoint for author-only access by default.
- [S12](../../archive/S12/S12-process-single-page-invoice.md) (Done) produces the
  Succeeded task and its stored PDF association.

## Requirement Traceability

| Requirement                                          | Covered by   |
| ---------------------------------------------------- | ------------ |
| FR-008                                               | AC-01, AC-02 |
| FR-005 (no PDF for unfinished tasks)                 | AC-03        |
| PRD AC-05 (download returns exactly that task's PDF) | AC-01        |

## Effort

3 points: one read-only endpoint following the existing status pattern, a new
PDF read path, and three ACs.
