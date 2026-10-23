---
title: Application backlog
description: Vertical-slice story index and planning readiness for the HtmlToPdf MVP.
---

## Story Index

| ID | Story | Status | Depends On | PRD Requirements |
| --- | --- | --- | --- | --- |
| S01 | [Accept task submissions](changes/S01/S01-accept-invoice.md) | Done | S14 | [FR-001](prd.md#functional-requirements), [FR-002](prd.md#functional-requirements), [FR-003](prd.md#functional-requirements), [FR-004](prd.md#functional-requirements) |
| S14 | [Authenticate API requests](changes/S14/S14-authenticate-api-requests.md) | Done | None | [NFR-001](prd.md#non-functional-requirements) |
| S11 | [Retrieve invoice task status](changes/S11/S11-task-status.md) | Ready for Planning | S01, S14 | [FR-005](prd.md#functional-requirements) |
| S12 | [Process a single-page invoice task](changes/S12/S12-process-single-page-invoice.md) | Ready for Planning | S01, S11 | [FR-007, FR-010](prd.md#functional-requirements), [NFR-008](prd.md#non-functional-requirements) |
| S13 | [Retrieve a generated invoice PDF](changes/S13/S13-retrieve-invoice-pdf.md) | Ready for Planning | S12, S14 | [FR-008](prd.md#functional-requirements) |
| S04 | Recover accepted work after interruption | Placeholder | S12 | [FR-009, FR-010](../prd.md#functional-requirements), [NFR-008](../prd.md#non-functional-requirements) |
| S06 | Retain each successful PDF for its default availability period | Placeholder | S13 | [FR-014](../prd.md#functional-requirements) |

## Dependency Graph

The index remains authoritative for dependencies and status; graph position does not indicate planning readiness.

```mermaid
flowchart LR
    S14["S14 Authenticate API requests"] --> S01["S01 Accept task submissions"]
    S14 --> S11["S11 Retrieve task status"]
    S14 --> S13["S13 Retrieve generated PDF"]
    S01 --> S11
    S01 --> S12["S12 Process single-page invoice"]
    S11 --> S12
    S12 --> S13
    S12 --> S04["S04 Recover interrupted work"]
    S13 --> S06["S06 Retain successful PDFs"]
```

## Streams

Streams group the existing stories into delivery tracks, not additional scope or new story IDs.

| Stream | Theme                   | Chain                               | Note                                                                                  |
| ------ | ----------------------- | ----------------------------------- | ------------------------------------------------------------------------------------- |
| A      | First complete PDF flow | `S14 -> S01 -> S11 -> S12 -> S13`     | Deliver authenticated submission, observable processing, and download. S14 is done.     |
| B      | Interrupted-work recovery | `S04`                             | Branch from A after S12; recovery can proceed alongside S13.                           |
| C      | PDF availability        | `S06`                               | Branch from A after S13; retention can proceed alongside S04 without depending on it.   |

## Readiness

| Status | Meaning |
| --- | --- |
| Placeholder | Allocated ID and outcome; no detailed story file yet |
| Blocked | BLocked; blocking deps need to be resolved before work can proceed |
| Draft | Detailed story awaiting agreement on acceptance and scope |
| Ready for Planning | Outcome, examples, boundaries and dependencies agreed |
| Planned | Approved linked plan resolves technical decisions and verification |
| In Progress | Implementation underway |
| Done | Shared Definition of Done met |

## Definition of Done

* Acceptance criteria are verified; functional behavior has automated test coverage.
* Required manual checks are completed; verification evidence is linked from the story.