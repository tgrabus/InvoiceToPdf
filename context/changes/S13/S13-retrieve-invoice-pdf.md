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
Then the Author receives the Task PDF of that task as a PDF document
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
- A succeeded task whose Task PDF is missing from storage, and Task PDF
  availability over time, belong to S06. S13 adds no handling for a missing blob.
- Caching of the Task PDF. No response sets cache headers.
- Visual verification of PDF content, manual or automated.
- Bulk download, listing results, and download by anything other than task ID.

## Technical Notes

- The task ID returned by [S01](../../archive/S01/S01-accept-invoice.md) is the
  download key, as for [S11](../../archive/S11/S11-task-status.md).
- **Selected design: Option 1 — live streaming in the Tasks API.** The protected
  `GET /api/tasks/{taskId}/pdf` endpoint reads the task record from Azure Table
  Storage. For a `Succeeded` task, it uses the recorded blob reference to stream
  the PDF from private Blob Storage as `application/pdf`. For an unknown task or
  any other recorded state, it returns `404` without reading Blob Storage.
- Add the endpoint as a separate feature in `HtmlToPdf.Tasks` under the existing
  `/api/tasks` group. The renderer is not involved.
- Follow the existing `Features/GetTaskStatus` use-case pattern. Map results
  through the shared `ToProblem()` HTTP mapping.
- This design reuses the existing Tasks host and S14 authorization. It does not
  change the processing flow or status response, or add a gateway or cache.
- Do not expose blob names, storage URLs, or SAS links. Keep the S11 status
  response unchanged; do not add a download link to it.
- **HTTP contract.** [contract-api.yml](./contract-api.yml) is the source of truth
  for HTTP behaviour: route, status codes, headers, problem bodies, and error codes.
  Implement every response it defines. The ACs state business outcomes only.
- **Slice.** Add a new feature slice `Features/DownloadTaskPdf`. It must not reference
  sibling slices or their ports.
- **Ports.** The slice owns two ports:
  - a task lookup returning the task's status and PDF blob name, implemented by the
    existing Azure Table task store;
  - a Task PDF reader that opens the PDF blob as a `Stream`, implemented by a Blob
    Storage adapter over the `pdfs` container.
- **Rule placement.** The use case decides that only a `Succeeded` task exposes a
  Task PDF. It calls the PDF reader only for a `Succeeded` task.
- **Streaming.** Return the blob `Stream` without buffering it into memory. Use
  `Results.Stream` with range processing disabled. Set `Content-Disposition` as the
  contract defines.
- **Not found.** Unknown and non-succeeded tasks return the same `404` problem with
  `errorCode: not_found`.
- **Unavailable storage.** Reuse the existing pattern: adapters map transient
  `RequestFailedException` statuses to `UnavailableException`, which the shared HTTP
  mapping turns into `503` `dependency_unavailable`.

## Testing Strategy

Follow [testing-strategy.md](../../testing-strategy.md). Test each behaviour once, at
the narrowest boundary.

- **Use-case acceptance** (`Unit`, `Acceptance`), with fake ports:
  - AC-01: a succeeded task returns its Task PDF.
  - AC-02: an unknown task returns not found.
  - AC-03: a theory over Pending, Processing, and Failed returns not found, and the
    PDF reader is never called.
- **Adapter integration** (`Integration`, Azurite via Testcontainers): the PDF
  reader opens a stored blob and returns its bytes.
- **Hosted integration** (`Integration`): the happy path only. An authenticated
  `GET` for a succeeded task returns `200`, `application/pdf`, the contract's
  `Content-Disposition`, and a valid PDF body.
- A valid PDF body starts with the `%PDF-` header.
- Do not add hosted tests for edge cases. Cover them at use-case acceptance where
  possible, or leave them untested when the behaviour belongs to framework binding,
  authentication, or shared HTTP mapping.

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
