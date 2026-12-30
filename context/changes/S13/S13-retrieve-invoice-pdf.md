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

| Task                                   | Recorded state | PDF in storage   | Expected download            |
| -------------------------------------- | -------------- | ---------------- | ---------------------------- |
| `00000000-0000-0000-0000-000000000003` | Succeeded      | Stored           | Returns that task's Task PDF |
| `00000000-0000-0000-0000-000000000004` | Succeeded      | No longer stored | Reports PDF not found        |
| `00000000-0000-0000-0000-000000000001` | Pending        | None             | Reports PDF not found        |
| `00000000-0000-0000-0000-000000000002` | Processing     | None             | Reports PDF not found        |
| `00000000-0000-0000-0000-000000000005` | Failed         | None             | Reports PDF not found        |
| `00000000-0000-0000-0000-000000000006` | Failed         | Stored           | Reports PDF not found        |
| `00000000-0000-0000-0000-000000000099` | Not recorded   | None             | Reports task not found       |

## Acceptance Criteria

### AC-01: Download returns the requested succeeded task's PDF

```gherkin
Given task 00000000-0000-0000-0000-000000000003 has succeeded with a stored Task PDF
And another task has succeeded with a different stored Task PDF
When the Author downloads the PDF of task 00000000-0000-0000-0000-000000000003
Then the Author receives exactly the Task PDF stored for task 00000000-0000-0000-0000-000000000003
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

### AC-04: Succeeded task whose PDF is no longer stored

```gherkin
Given task 00000000-0000-0000-0000-000000000004 has succeeded
And its Task PDF is no longer stored
When the Author downloads the PDF of task 00000000-0000-0000-0000-000000000004
Then the download reports that the PDF was not found
```

## Out of Scope

- Caching of the Task PDF. The `200` response sets no cache headers.
- Visual verification of PDF content, manual or automated.

## API Contract

`GET /api/tasks/{taskId}/pdf`, bearer token required (default policy).

`200 OK` returns the exact bytes of the stored Task PDF:

- `Content-Type: application/pdf`
- `Content-Length`: size of the stored PDF
- `Content-Disposition`: attachment with file name `{taskId}.pdf`, with the task ID in
  hyphenated form
- Whole file only; `Range` requests are ignored.

| Case                                        | Status | `errorCode`                      |
| ------------------------------------------- | ------ | -------------------------------- |
| Malformed task ID                           | 400    | None                             |
| Unknown task                                | 404    | `task_not_found`                 |
| Pending, Processing or Failed               | 404    | `pdf_not_found`                  |
| Succeeded, PDF no longer stored             | 404    | `pdf_not_found`                  |
| Succeeded, no recorded PDF name             | 404    | `pdf_not_found`                  |
| Temporary task or PDF storage failure       | 503    | `submission_storage_unavailable` |
| Any other failure before the response starts | 500    | `unexpected_error`               |

- Error bodies use the shared problem-details mapping
  ([ADR-007](../../adr/ADR-007-use-case-pipeline-and-error-contract.md)).
- 401 and malformed-ID behaviour match the status route.
- A failure after the response starts breaks the transfer; the Author downloads again.
- The status response is unchanged. No storage names or links are exposed.

## Design

- **Approach:** stream the PDF through the Tasks API. Rejected alternatives:
  - Load the whole PDF in memory: memory use grows with PDF size and parallel downloads.
  - Redirect to a signed storage link: the link works without a token until it expires, and
    it exposes storage names.
- **Slice:** new `Features/DownloadTaskPdf` with `DownloadTaskPdfQuery(TaskId TaskId)`
  and `DownloadTaskPdfResponse(Stream Content, long Length)`
  ([ADR-005](../../adr/ADR-005-tasks-vertical-slices.md)). The endpoint sets
  `Content-Length` from `Length` and disposes the stream.
- **Ports:**
  - `IDownloadTaskStore`: `Task<HtmlToPdfTask?> FindTaskAsync(TaskId, CancellationToken)`.
    Existing signature, implemented by `AzureTableTaskStore`.
  - `IDownloadPdfStore`: `Task<Stream?> OpenReadAsync(string pdfBlobName, CancellationToken)`.
    Implemented by `AzureBlobPdfStore`. Returns null when the file is missing; throws
    `UnavailableException` for temporary failures, using the same status list as
    `AzureTableTaskStore`.
- **Rule:** the use case opens the PDF only for a Succeeded task with a recorded
  `PdfBlobName`, and by that recorded name.
- **Model:** no change to the task model or stored data.

## Testing Strategy

Follows [testing-strategy.md](../../testing-strategy.md).

| ID | Boundary            | Proves                                                                      | AC    |
| -- | ------------------- | --------------------------------------------------------------------------- | ----- |
| T1 | Use-case acceptance | Returns the requested task's PDF, not another task's                        | AC-01 |
| T2 | Use-case acceptance | Unknown task returns `task_not_found`                                       | AC-02 |
| T3 | Use-case acceptance | Pending, Processing and Failed (theory) return `pdf_not_found`              | AC-03 |
| T4 | Hosted integration  | 200, contract headers and exact bytes through the real host and storage     | AC-01 |
| T5 | End-to-end          | The existing invoice journey also downloads a file starting with `%PDF-`    | AC-01 |
| T8 | Use-case acceptance | Succeeded task with a missing file returns `pdf_not_found`                  | AC-04 |

Deliberately not tested: the temporary storage failure mapping, a missing container, a
Succeeded task without a recorded PDF name, malformed ID, mid-transfer failure, and
cancellation. Check outage and missing-container handling of both storage adapters in
code review.

## Dependencies

- [S14](../../archive/S14/S14-authenticate-api-requests.md) (Done) protects the new
  endpoint for author-only access by default.
- [S12](../../archive/S12/S12-process-single-page-invoice.md) (Done) produces the
  Succeeded task and its stored PDF association.

## Requirement Traceability

| Requirement                                          | Covered by          |
| ---------------------------------------------------- | ------------------- |
| FR-008                                               | AC-01, AC-02, AC-04 |
| FR-005 (no PDF for unfinished tasks)                 | AC-03               |
| FR-014, PRD AC-10 (PDF stays downloadable)           | Partial: read path only; retention is S06 |
| NFR-001, PRD AC-07 (token required)                  | T7                  |
| PRD AC-05 (download returns exactly that task's PDF) | AC-01               |

## Effort

3 points: one read-only endpoint following the existing status pattern, a new
PDF read path, and four ACs.
