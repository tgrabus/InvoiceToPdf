---
title: S11 task status plan
description: Agreed contracts, acceptance coverage, and walking-skeleton-first TDD implementation sequence for S11.
ms.date: 2026-10-25
ms.topic: concept
---

## Scope

Implement [S11 task status lookup](S11-task-status.md): report a
task's current recorded state or report not found. Implementation and closeout
completed on 2026-10-25. G1-G2 and test coverage simplified with user approval
on 2026-10-23. The phased implementation sequence and application-level status
and missing-ID test boundaries were agreed on 2026-10-25.

No processing transitions, retries, worker ownership, terminal errors, PDF
verification, or download behavior. Authentication remains owned by S14.

## Contracts

### HTTP

`GET /api/tasks/{taskId}` returns `200 OK` with exactly:

```json
{
    "taskId": "00000000-0000-0000-0000-000000000001",
    "status": "Pending"
}
```

Allowed status strings: `Pending`, `Processing`, `Succeeded`, `Failed`.
A recorded Failed task still returns 200: the lookup succeeded.

No timestamps, failure details, processing metadata, PDF content, result
references, storage locations, or download links, including for Succeeded.

| Outcome                          | HTTP | Error code                 |
| -------------------------------- | ---- | -------------------------- |
| Valid GUID with no task record   | 404  | `task_not_found`           |


### Application

- `GetTaskStatus(TaskId)` implements the existing query pattern.
- Return `Result<GetTaskStatusResponse>` with `Guid TaskId` and `string Status`.
- Reuse `ITaskStore.FindTaskAsync(TaskId, CancellationToken)`.
- Keep HTTP mapping in the API; never serialize the domain task directly.
- Missing-table and storage-outage differentiation is deferred from the
  simplified S11 scope; see the closeout limitations.
- No new repository interface or persistence schema.

## Domain model

- Use the existing Ardalis.SmartEnum dependency for `HtmlToPdfTaskStatus`.
- Define four closed instances: Pending, Processing, Succeeded, Failed.
- Use private status construction and explicit boundary mapping by stable name.
- Accept only exact stable names in storage. Unknown, incorrectly cased, or
  missing status values are corruption; never normalize or default them.
- Defer transition methods and additional lifecycle invariants to later stories.

## Implementation plan

Execute phases in order. Use test -> minimal implementation -> verification
for each behavior change; keep the walking skeleton green after phase 1.
Add lower-layer tests only for behavior not already verified through HTTP,
following the [testing strategy](../../testing-strategy.md).

### Phase 1: Walking skeleton

- [x] Write one failing API test: submit HTML -> receive 202 -> follow Location
  -> receive 200 with exactly the same taskId and status Pending.
- [x] Reuse the existing API factory, authenticated test identity, and real
  Azurite persistence. Use unique task IDs and isolate test data.
- [x] Wire the query, handler, DI registration, and GET endpoint through
  FindTaskAsync. Read the persisted status; do not hardcode Pending or replace
  production persistence with an in-memory store.
- [x] Make the test green using the existing string status. Verify the
  existing submission test remains green.

Exit: submission -> durable task record -> HTTP lookup works through real
application and infrastructure registrations. No worker, PDF, browser,
deployment, or full Aspire host is needed.

### Phase 2: Closed status model and recorded states

- [x] Introduce HtmlToPdfTaskStatus with four closed instances. Wire the domain
  task, pending creation, storage serialization/rehydration, and explicit
  POST/GET response mapping. Keep HTTP and persisted strings unchanged.
- [x] Cover Processing, Succeeded, and Failed through GetTaskStatusUseCase with
  the existing in-memory task store. Reuse the API skeleton for Pending;
  do not add transitions or duplicate its coverage.
- [x] Assert each application lookup succeeds with the same taskId and exact
  status name, including Failed. A Succeeded task needs no PDF. Keep the
  HTTP 200 and exact JSON shape assertions in the API skeleton, not a status
  matrix. Remove the storage-specific ETag assertions from this phase.
- [x] Keep the skeleton and existing submission behavior green after replacing
  the internal representation.

Exit: application tests verify the three additional recorded status names without
HTTP or storage containers. The API skeleton verifies Pending through real
persistence and HTTP mapping. Persistence round-trip coverage for the additional
statuses is not claimed. No lifecycle rules added.

### Phase 3: Failure contracts

- [x] Cover an unknown valid ID and the all-zero GUID through
  GetTaskStatusUseCase with the existing in-memory task store seeded with a
  different task. Assert failure, ErrorKind.NotFound, and task_not_found.

Exit: both missing-ID cases are verified at the application seam. HTTP 404
mapping is not independently tested by these cases. No outage or corruption
cases are included in this phase.

Verification: `dotnet test tests\HtmlToPdf.Application.Tests` passed all 12
tests on 2026-10-25 with no warnings. The new cases passed immediately against
the existing handler; no production changes were needed.

### Phase 4: Regression and closeout

- [x] Run the solution build, affected API/application regression suites,
  and existing architecture checks.
- [x] Confirm read-only lookup, exact response shape, and no PDF access,
  result references, storage locations, download links, or lifecycle changes.
- [x] Update S11 task completion and story/planning status only after checks
  pass. Record verification results; leave unrelated documentation unchanged.

Exit: both acceptance criteria are verified at the agreed seams. HTTP shape and
real persistence wiring are covered by the Pending walking skeleton; the status
matrix and missing-ID cases stay at the application boundary.

#### Verification results

All commands passed on 2026-10-25:

| Command | Result |
| --- | --- |
| `dotnet build --no-restore` | Succeeded, 0 errors, 1 existing NU1902 warning |
| `dotnet test tests\HtmlToPdf.Application.Tests --no-restore` | 12 passed |
| `dotnet test tests\HtmlToPdf.Api.Tests --no-restore` | 6 passed |
| `dotnet test tests\HtmlToPdf.Architecture.Tests --no-restore` | 18 passed |

The build warning concerns MessagePack 2.5.302 and
[GHSA-qhrr-8q5h-9q3h](https://github.com/advisories/GHSA-qhrr-8q5h-9q3h).
No dependencies were changed during closeout.

Manual code inspection confirmed the lookup invokes only the task-store read
operation and maps to a response with taskId and status. It does not access PDF
storage, expose result references or download links, or introduce lifecycle
transitions. The storage constructor retains its existing table-initialization
behavior; lookup does not update task records.

#### Closeout limitations

- The additional statuses are verified in application tests, not through Azure
  serialization or separate HTTP cases.
- HTTP 404 and errorCode mapping were inspected in the existing shared result
  mapper, not independently exercised by the new missing-ID tests.
- Missing-table, outage, and corrupt-state scenarios remain outside the
  simplified Phase 3 coverage. The current store returns null for storage 404
  exceptions, so a missing table can be reported as a missing task. This
  differentiation is not implemented or claimed as verified.

## Unresolved questions

None.
