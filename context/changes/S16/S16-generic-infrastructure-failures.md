---
title: S16 - Handle infrastructure failures generically
identifier: S16
description: Remove dependency-specific failure mapping from storage and queue adapters and rely on the generic exception handling of the use-case pipeline.
status: Draft
type: refactor
priority: P1
depends_on:
    - S01
    - S11
---

## Outcome

Storage and queue adapters no longer translate infrastructure failures into
`UnavailableException`. Any unexpected failure reaches the use-case pipeline
([ADR-007](../../adr/ADR-007-use-case-pipeline-and-error-contract.md)), which logs the full
exception and returns one generic error. Adapters keep only the handling that business
behaviour needs.

## Why

- No client, queue consumer or requirement acts on the difference between "unavailable" and
  "unexpected".
- The mapping is incomplete. When storage is unreachable, the storage client throws
  `AggregateException` after its last retry, which the current filters miss.
- The mapping can mislead. `AzureBlobHtmlStore` reports every storage error as unavailable,
  including denied access.
- Transient faults are already retried by the storage client, and failed queue messages are
  redelivered.

## Behaviour Change

This refactor changes the public error contract of the submit and status routes.

| Failure                             | Today                                | After                  |
| ----------------------------------- | ------------------------------------ | ---------------------- |
| HTML or task storage fails          | 503 `submission_storage_unavailable` | 500 `unexpected_error` |
| Handover to the queue fails         | 503 `processing_handover_failed`     | 500 `unexpected_error` |
| Storage or queue unreachable        | 500 `unexpected_error`               | Unchanged              |
| Empty or too large document         | 400 or 413 with its own code         | Unchanged              |
| Unknown task                        | 404 `task_not_found`                 | Unchanged              |

## Acceptance Criteria

| ID | Rule | Expected result |
| --- | --- | --- |
| AC-01 | A failed submission is never accepted | When HTML storage, task recording or queue handover fails, the submission fails with `unexpected_error` and returns no task ID. S01 AC-03 still holds. |
| AC-02 | Clients get no internal details | The error message is the generic one. It contains no exception text, dependency name or storage name. |
| AC-03 | The cause stays diagnosable | The original exception is logged once per failed use case, at error level, with its stack trace and the request type. |
| AC-04 | Business errors keep their codes | Validation, size limit and not-found errors keep their current status and `errorCode`. |
| AC-05 | One place handles unexpected failures | Storage and queue adapters contain no `catch` that only translates an infrastructure failure. `UnavailableException` and its error kind no longer exist. |

## Scope

- Remove the five translating `catch` blocks: two in `AzureTableTaskStore`, two in
  `AzureBlobHtmlStore`, one in `AzureTaskQueue`.
- Remove `UnavailableException`, `ErrorKind.Unavailable`, `Error.Unavailable` and the 503
  branch in `ResultHttpExtensions`.
- In the OpenAPI metadata of the submit and status routes, replace 503 with 500.
- Amend ADR-007 and its row in the [ADR index](../../adr/README.md):
  - An unavailable dependency is an unexpected failure, not an expected one.
  - Adapters translate an exception only when a caller acts differently because of it.
- Fix the compile error in `GlobalExceptionHandlerTests` (missing `problemDetailsService`
  argument). The unit test project does not build today, so this story cannot be verified
  without it.

`UseCaseException` and `ValidationException` stay; the empty and too large document errors
use them.

## Out of Scope

- New retry logic. The storage client already retries transient faults; tune its options if
  the defaults prove insufficient.
- Restoring 503. Add it as one central mapping when a client, gateway or alert needs it.
- Handling of a missing HTML blob. `AzureBlobHtmlStore` throws instead of returning null, so
  `html_not_found` is never reported. This story does not change that.
- The S13 download route. Its spec must follow the same rule: only a missing PDF is handled
  explicitly.

## Testing Strategy

Follows [testing-strategy.md](../../testing-strategy.md).

No new tests. Clean up the existing ones:

- Delete the three tests in `SubmitTaskAcceptanceTests` that cover unavailable
  dependencies: HTML storage fails, task storage fails, and queue handover fails.
- Delete the fakes only they use: `FailingHtmlStore`, `FailingTaskStore` and
  `UnavailableTaskQueue`.
- Existing validation and not-found tests cover AC-04 and must pass unchanged.

Deliberately not tested: AC-01, AC-02, AC-03 and AC-05. Confirm them in code review. The
deleted tests were the automated coverage of S01 AC-03.

## Effort

1 point: mostly deletion, in code and tests, and one ADR amendment.
