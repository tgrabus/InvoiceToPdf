---
title: S11 task status plan
description: Agreed contracts, acceptance coverage, and walking-skeleton-first TDD implementation sequence for S11.
ms.date: 2026-10-23
ms.topic: concept
---

## Scope

Implement [S11 task status lookup](S11-task-status.md): report a
task's current recorded state or report not found. Planning agreed; implementation
not started. G1-G2 and test coverage simplified with user approval on 2026-10-23;
Implementation sequence added below; no tests or production implementation started.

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
| Malformed GUID                   | 400  | `invalid_task_id`          |
| Valid GUID with no task record   | 404  | `task_not_found`           |
| Task storage unavailable         | 503  | `task_storage_unavailable` |
| Corrupt state / unexpected error | 500  | Existing generic handling  |

Use existing Problem Details mapping and its `errorCode` extension for 400, 404,
and 503. Preserve existing generic exception handling and logging for 500.
Treat the all-zero GUID as a valid-format unknown ID. Validate malformed IDs
explicitly; do not let a GUID route constraint turn them into route-level 404s.
Preserve S14 authentication behavior without new authentication-body guarantees.

### Application

- `GetTaskStatus(TaskId)` implements the existing query pattern.
- Return `Result<GetTaskStatusResponse>` with `Guid TaskId` and `string Status`.
- Reuse `ITaskStore.FindTaskAsync(TaskId, CancellationToken)`.
- Keep HTTP mapping in the API; never serialize the domain task directly.
- Distinguish a missing row from unavailable storage or a missing table.
- No new repository interface or persistence schema.

## Domain model

- Use the existing Ardalis.SmartEnum dependency for `HtmlToPdfTaskStatus`.
- Define four closed instances: Pending, Processing, Succeeded, Failed.
- Use private status construction and explicit boundary mapping by stable name.
- Preserve current HTTP/storage strings; no numeric serialization or migration.
- Keep task properties limited to `TaskId`, `AcceptedAt`, and typed `Status`.
- Keep `TaskId` behavior unchanged.
- New tasks use `CreatePending`; rehydration restores any known recorded state.
- Reject missing, blank, unknown, numeric, or wrong-case stored names.
- Corrupt data produces a logged 500, never Pending, 404, or unavailable 503.
- Lookup reports the record without repairing it or inspecting PDF storage.
- Defer transition methods and additional lifecycle invariants to later stories.

## Gherkin Scenarios (approved)

Derived from [S11 acceptance criteria](S11-task-status.md#acceptance-criteria)
and the agreed contracts above. Each examples row is an independent case.
No tests, implementation tasks, or code were added during scenario mapping.

### G1: Report the requested task's recorded progress

```gherkin
Scenario Outline: Report recorded progress without delivering an invoice
  Given an accepted invoice task has recorded progress of <progress>
  And the Author is authenticated
  When the Author looks up that task's progress by its task ID
  Then the lookup succeeds and reports only that task's ID and <progress>
  And no invoice content, result reference, storage location, or download link is provided
  And the lookup leaves the task's recorded progress unchanged

  Examples:
    | progress   |
    | Pending    |
    | Processing |
    | Succeeded  |
    | Failed     |
```

### G2: Distinguish an unknown task from an invalid task ID

```gherkin
Scenario Outline: Explain why a task cannot be identified
  Given the Author is authenticated
  And <task ID condition>
  When the Author looks up invoice task progress using that task ID
  Then the lookup reports <outcome> without reporting task progress

  Examples:
    | task ID condition                                                    | outcome                |
    | no task exists with ID 00000000-0000-0000-0000-000000000099             | the task was not found |
    | no task exists with ID 00000000-0000-0000-0000-000000000000             | the task was not found |
    | the supplied task ID is not in the required format                     | the task ID is invalid |
```

## Test plan

Follow [testing strategy](../../testing-strategy.md) and
[ADR-004 hosting boundaries](../../adr/ADR-004-test-hosting-strategy.md).
Protocol and test-design details stay outside Gherkin.

### Test coverage matrix

| Scenario                                    | Use Case Boundary                                                    | Layer       | Double Type                                                                                                        | Walking Skeleton                | Priority |
| ------------------------------------------- | -------------------------------------------------------------------- | ----------- | ------------------------------------------------------------------------------------------------------------------ | ------------------------------- | -------- |
| G1 / AC-01: Recorded progress HTTP contract | HTTP lookup -> `GetTaskStatus(TaskId)` through production DI         | API         | `WebApplicationFactory<Program>` with real application/infrastructure registrations and storage via Testcontainers | Strategy C (real local storage) | P1       |
| G1 / AC-01: Recorded progress behavior      | `GetTaskStatus(TaskId)`                                              | Application | InMemory `ITaskStore`; real domain objects; no I/O                                                                 | -                               | P1       |
| G2 / AC-02: Unknown task behavior           | `GetTaskStatus(TaskId)`                                              | Application | InMemory `ITaskStore` with no matching record; no I/O                                                              | -                               | P2       |
| G2 / AC-02: Unknown task HTTP contract      | HTTP lookup -> `GetTaskStatus(TaskId)` through production DI         | API         | `WebApplicationFactory<Program>` with real application/infrastructure registrations and storage via Testcontainers | -                               | P3       |
| G2: Malformed task ID                       | HTTP validation before `GetTaskStatus(TaskId)`; use case not entered | API         | `WebApplicationFactory<Program>` with real application/infrastructure registrations and storage via Testcontainers | -                               | P3       |


## Implementation plan

Execute in order, one slice per step; no re-planning. Use RED -> GREEN ->
REFACTOR within each step. Steps 1-4 cover all four G1 examples; Steps 5-7
cover all three G2 examples. Step 8 verifies the already-agreed error contracts,
not additional Gherkin scenarios.

Use the existing test projects and Azurite via Testcontainers, not new
`UnitTest`/`IntegrationTest` projects or PostgreSQL. Keep one Pending API walking
skeleton; later API cases are focused contract checks. Reuse
[ApiFactory](../../../tests/HtmlToPdf.Api.Tests/Common/ApiFactory.cs) and
[InMemoryTaskStore](../../../tests/HtmlToPdf.Application.Tests/Fakes/InMemoryTaskStore.cs).
Each case owns its records and cleanup; destructive storage probes use an
isolated fixture. Preserve S14 authentication setup.

### Step 1 - Pending walking skeleton (API)

- Scenario: `Report recorded progress without delivering an invoice`, Pending
  example; test-plan row `G1 / AC-01: Recorded progress HTTP contract`
- Create: `tests\HtmlToPdf.Api.Tests\Features\GetTaskStatusTests.cs`;
  class `GetTaskStatusTests`, test
  `GivenPendingTask_WhenLookedUp_ThenReturnsOnlyTaskIdAndPending`
- Enters through: authenticated `GET /api/tasks/{taskId}` ->
  `IQueryBus` -> `GetTaskStatus(TaskId)` use case
- Real: production DI, `ITaskStore` backed by Azurite via Testcontainers
- Write the RED test with a persisted Pending record. Assert 200, exactly the
  `taskId` and `status` JSON properties, and an unchanged stored record.
- Create `src\HtmlToPdf.Application\Features\GetTaskStatusUseCase.cs` containing
  `GetTaskStatus`, `GetTaskStatusResponse`, and `GetTaskStatusUseCase`.
  Implement the minimum Pending lookup through `ITaskStore.FindTaskAsync`.
  Wire the query handler in
  [DependencyInjection.cs](../../../src/HtmlToPdf.Infrastructure/DependencyInjection.cs)
  and GET endpoint in
  [TasksEndpoints.cs](../../../src/HtmlToPdf.Api/Endpoints/TasksEndpoints.cs).
  Finish GREEN through real DI; do not substitute the query handler or store.

### Step 2 - Recorded progress acceptance (Application)

- Scenario: `Report recorded progress without delivering an invoice`, all
  `Pending`, `Processing`, `Succeeded`, and `Failed` examples;
  test-plan row `G1 / AC-01: Recorded progress behavior`
- Create: `tests\HtmlToPdf.Application.Tests\Features\GetTaskStatusAcceptanceTests.cs`;
  class `GetTaskStatusAcceptanceTests`, theory
  `GivenRecordedProgress_WhenLookedUp_ThenReturnsRequestedTaskWithoutChanges`
- Enters through: `GetTaskStatusUseCase.HandleAsync(GetTaskStatus, ...)`
- Double: existing `InMemoryTaskStore`; real domain objects; no I/O
- Seed each known state independently. Assert the requested ID and stable status
  name, including Failed as a successful lookup, and unchanged persisted data.
  Also verify a different requested ID does not return the seeded task.
- Create `src\HtmlToPdf.Domain\HtmlToPdfTaskStatus.cs`; class
  `HtmlToPdfTaskStatus` with four closed SmartEnum instances. Update
  [HtmlToPdfTask.cs](../../../src/HtmlToPdf.Domain/HtmlToPdfTask.cs)
  for typed status, `CreatePending`, and rehydration of known names.
  Update `GetTaskStatusUseCase`, plus the existing
  [SubmitTaskUseCase.cs](../../../src/HtmlToPdf.Application/Features/SubmitTaskUseCase.cs)
  and [TaskEntity.cs](../../../src/HtmlToPdf.Infrastructure/TaskEntity.cs),
  to map stable names explicitly and keep HTTP/storage strings unchanged.
- Domain extraction: `M4 negative - saturated by AC` for the four-state lookup;
  no separate policy or rule-sweep tests. Invalid persisted names are exercised
  at the storage boundary in Step 3, not by adding lifecycle invariants.

### Step 3 - Recorded state persistence (Infrastructure)

- Scenario: `Report recorded progress without delivering an invoice`, all four
  progress examples; test-plan row
  `G1 / AC-01: Recorded progress HTTP contract` (supporting storage checks)
- Create: `tests\HtmlToPdf.Api.Tests\Infrastructure\AzureTableTaskStoreTests.cs`;
  class `AzureTableTaskStoreTests`, theory
  `GivenRecordedState_WhenLoaded_ThenPreservesTaskIdentityTimeAndState`
- Enters through: `ITaskStore.StoreTaskAsync` / `FindTaskAsync`, the persistence
  port consumed by the `GetTaskStatus(TaskId)` use case
- Real: `AzureTableTaskStore` and Azure Tables in Azurite via Testcontainers
- Verify all four stable names round-trip without numeric serialization or a
  schema change. Seed malformed raw rows separately: missing, blank, unknown,
  numeric, and wrong-case status names must fail rehydration, not default.
- Complete mapping in
  [TaskEntity.cs](../../../src/HtmlToPdf.Infrastructure/TaskEntity.cs)
  and [AzureTableTaskStore.cs](../../../src/HtmlToPdf.Infrastructure/AzureTableTaskStore.cs)
  as required by these tests. Keep decoding failures distinct from dependency
  unavailability. Do not introduce another repository interface.

### Step 4 - Remaining progress HTTP contracts (API)

- Scenario: `Report recorded progress without delivering an invoice`,
  `Processing`, `Succeeded`, and `Failed` examples;
  test-plan row `G1 / AC-01: Recorded progress HTTP contract`
- Extend the Step 1 file: `GetTaskStatusTests`, theory
  `GivenRecordedProgress_WhenLookedUp_ThenReturnsOnlyTaskIdAndStatus`
- Enters through: authenticated `GET /api/tasks/{taskId}` ->
  `GetTaskStatus(TaskId)` through production DI
- Real: existing API factory and Azurite; seed each recorded state directly,
  without a worker or state transitions
- Assert 200 even for Failed; exactly `taskId` and `status`; no invoice data,
  result reference, storage location, or download link even for Succeeded.
  Compare the stored record before and after lookup. Missing PDF data must not
  affect lookup. Keep Step 1 as the sole walking skeleton.

### Step 5 - Unknown task acceptance (Application)

- Scenario: `Explain why a task cannot be identified`, both unknown-ID examples
  (`00000000-0000-0000-0000-000000000099` and
  `00000000-0000-0000-0000-000000000000`);
  test-plan row `G2 / AC-02: Unknown task behavior`
- Extend the Step 2 file: `GetTaskStatusAcceptanceTests`, theory
  `GivenUnknownTaskId_WhenLookedUp_ThenReturnsTaskNotFound`
- Enters through: `GetTaskStatusUseCase.HandleAsync(GetTaskStatus, ...)`
- Double: existing `InMemoryTaskStore` with no matching record
- Implement `Error.NotFound` with code `task_not_found` in
  `GetTaskStatusUseCase`. Assert failure without a progress response for both
  IDs. Preserve `TaskId` behavior: the all-zero GUID is valid format.

### Step 6 - Unknown task HTTP contract (API)

- Scenario: `Explain why a task cannot be identified`, both unknown-ID examples;
  test-plan row `G2 / AC-02: Unknown task HTTP contract`
- Extend the Step 1 file: `GetTaskStatusTests`, theory
  `GivenUnknownTaskId_WhenLookedUp_ThenReturns404TaskNotFound`
- Enters through: authenticated `GET /api/tasks/{taskId}` ->
  `GetTaskStatus(TaskId)` through production DI
- Real: existing API factory and Azurite with the table present but no matching row
- Assert 404 Problem Details, `errorCode = task_not_found`, and no progress for
  both IDs. Use the existing
  [ResultHttpExtensions.cs](../../../src/HtmlToPdf.Api/Common/ResultHttpExtensions.cs);
  do not treat storage failures as an absent task.

### Step 7 - Malformed task ID (API)

- Scenario: `Explain why a task cannot be identified`, invalid-format example;
  test-plan row `G2: Malformed task ID`
- Extend the Step 1 file: `GetTaskStatusTests`, test
  `GivenMalformedTaskId_WhenLookedUp_ThenReturns400InvalidTaskId`
- Enters through: HTTP validation before `GetTaskStatus(TaskId)`; the use case
  is not entered
- Real: existing API factory and production DI; no seeded task required
- Update [TasksEndpoints.cs](../../../src/HtmlToPdf.Api/Endpoints/TasksEndpoints.cs)
  to parse the route string explicitly and return validation Problem Details
  with `errorCode = invalid_task_id`. Assert 400 with no progress, not a
  route-level 404; do not add a GUID route constraint. Confirm validation
  precedes query dispatch without replacing production services.

### Step 8 - Storage and corruption contract safeguards

- Scenario: G1 lookup and G2 unknown-task distinction; test-plan rows
  `G1 / AC-01: Recorded progress HTTP contract` and
  `G2 / AC-02: Unknown task HTTP contract` (supporting error-contract probes)
- Extend the Step 3 file: `AzureTableTaskStoreTests`, tests
  `GivenMissingRow_WhenLoaded_ThenReturnsNoTask` and
  `GivenMissingTable_WhenLoaded_ThenReportsStorageFailure`
- Extend the Step 1 file: `GetTaskStatusTests`, tests
  `GivenUnavailableTaskStorage_WhenLookedUp_ThenReturns503`,
  `GivenMissingTaskTable_WhenLookedUp_ThenReturns503`, and theory
  `GivenCorruptRecordedState_WhenLookedUp_ThenReturnsLogged500`
- Enters through: `ITaskStore.FindTaskAsync` for adapter probes; authenticated
  GET -> `GetTaskStatus(TaskId)` through production DI for HTTP probes
- Real: isolated Azurite fixtures; raw corrupt rows and controlled storage/table
  loss, not replacement application or infrastructure registrations
- Fix the blanket 404 catch in
  [AzureTableTaskStore.cs](../../../src/HtmlToPdf.Infrastructure/AzureTableTaskStore.cs):
  only a missing entity is not found; a missing table is storage failure.
  Map unavailable storage to `Error.Unavailable` / `task_storage_unavailable`
  through the lookup use case, including failures during store initialization.
  Corrupt state and unexpected exceptions retain existing generic logging and
  500 handling; do not relabel them as 404 or 503.
- Assert exact Problem Details codes for 503 and no progress on errors.
  Run the focused lookup tests, existing submission tests, and architecture
  tests; build the solution to detect any remaining typed-status consumers.

## Unresolved questions

None.
