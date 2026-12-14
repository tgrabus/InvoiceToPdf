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
I want to download the PDF of a succeeded invoice task by its task ID,
so that I can inspect that invoice without waiting for unrelated tasks or the whole run to finish.

## Domain Examples

| Task                                   | Recorded state | Stored PDF                           | Expected download       |
| -------------------------------------- | -------------- | ------------------------------------ | ----------------------- |
| `00000000-0000-0000-0000-000000000003` | Succeeded      | Rendered from `samples/invoice.html` | Returns that task's PDF |
| `00000000-0000-0000-0000-000000000001` | Pending        | None                                 | Reports not found       |
| `00000000-0000-0000-0000-000000000002` | Processing     | None                                 | Reports not found       |
| `00000000-0000-0000-0000-000000000005` | Failed         | None                                 | Reports not found       |
| `00000000-0000-0000-0000-000000000099` | Not recorded   | None                                 | Reports not found       |

## Acceptance Criteria

### AC-01: Download returns the requested succeeded task's PDF

```gherkin
Given task 00000000-0000-0000-0000-000000000003 has succeeded with a stored PDF
When the Author downloads the PDF of task 00000000-0000-0000-0000-000000000003
Then exactly one PDF document is returned
And it is the PDF stored for task 00000000-0000-0000-0000-000000000003
```

### AC-02: Unknown task has no PDF to download

```gherkin
Given no task exists with ID 00000000-0000-0000-0000-000000000099
When the Author downloads the PDF of that task ID
Then the download reports that the PDF was not found
And no PDF content is returned
```

### AC-03: Tasks that have not succeeded expose no PDF

```gherkin
Given a task is recorded as <state>
When the Author downloads the PDF of that task
Then the download reports that the PDF was not found
And no PDF content is returned

Examples:
  | state      |
  | Pending    |
  | Processing |
  | Failed     |
```

## Out of Scope

- Authentication and author-only access are delivered by
  [S14](../../archive/S14/S14-authenticate-api-requests.md) and are not repeated here.
- Rendering and storing the PDF belong to
  [S12](../../archive/S12/S12-process-single-page-invoice.md) and
  [S15](../../archive/S15/S15-extract-isolated-renderer.md).
- Recording Failed tasks belongs to S04. AC-03 only fixes the download outcome for a
  task already recorded as Failed.
- A succeeded task whose stored PDF is missing, and PDF availability over time,
  belong to S06.
- Visual verification of PDF content, manual or automated.
- Bulk download, listing results, and download by anything other than task ID.

## Technical Notes

- The task ID returned by [S01](../../archive/S01/S01-accept-invoice.md) is the
  download key, as for [S11](../../archive/S11/S11-task-status.md).
- Add the download as a separate endpoint in `HtmlToPdf.Tasks` under the existing
  `/api/tasks` group. The renderer is not involved.
- Follow the existing vertical slice pattern of `Features/GetTaskStatus`: endpoint,
  use case behind `IUseCase<,>`, and `Result` mapped with `ToProblem()`.
- Pending, Processing, Failed, and unknown tasks must give the same not-found
  outcome, so the download does not reveal unfinished work (FR-005).
- PDFs are in the private `pdfs` container, linked via the internal
  `PdfBlobName`. `IPdfStore` only writes today; a read path is needed.
- Stream the PDF through the API. Do not expose blob names, storage URLs, or SAS links.
- Keep the [S11 status contract](../../archive/S11/S11-task-status.plan.md#http)
  unchanged: no download link is added to the status response.
- Route, response headers (content type, file name), and protocol status codes are
  planning decisions. The observable outcomes above are fixed.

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
