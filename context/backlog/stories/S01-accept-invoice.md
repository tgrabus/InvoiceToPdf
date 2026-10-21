---
title: S01 - Accept task submissions
identifier: S01
description: Vertical slice for durable acceptance of HTML-to-PDF task submissions.
status: In progress
type: feature
priority: P1
depends_on:
  - S14
---

## Story

As the Author,
I want to submit one HTML document and receive a task ID only after the task is durably recorded as pending and successfully handed over for processing,
so that I can track the task without mistaking acceptance for a finished PDF.

## Acceptance Criteria

### AC-01: Accept valid submission

For these criteria, 1 MB means 1,000,000 raw request-body bytes. The service checks only that the body is non-empty and within the size limit; it does not validate markup. A body consisting only of space, tab, carriage-return and line-feed characters counts as empty.

```gherkin
Given the Author submits the valid HTML
And the body is one of the sizes below
When the Author submits request
And the HTML is stored, the task is durably recorded as pending, and processing handover succeeds
Then accepted submission receives a task ID
And task begins in the pending state
```

| HTML body                                                  |
|------------------------------------------------------------|
| Synthetic invoice HTML of typical size                     |
| Valid HTML body of 1 byte                                  |
| Valid HTML body of 1,000,000 bytes                         |

Accepted means the HTML is stored, the task is durably recorded as pending, and processing handover has succeeded. Durable pending storage alone is insufficient: if queue handover fails, the response must not report acceptance or return a task ID. Acceptance is not PDF readiness. The acceptance time is the start point for the acceptance-to-completion duration (FR-012).

### AC-02: Reject a submission that is not valid

```gherkin
Given the Author makes a submission of one of the kinds below
When the submission is attempted
Then the submission is not accepted
And no task is created
```

| Submission                                                                                       |
|--------------------------------------------------------------------------------------------------|
| Empty body (0 bytes)                                                                             |
| Whitespace-only body (for example, 3 line feeds)                                                 |
| Valid HTML body of 1,000,001 bytes                                                               |

### AC-03: Do not accept failed storage or processing handover

```gherkin
Given the Author submits valid HTML within the size limit
And HTML storage, task recording, or processing handover fails
When the Author submits the document
Then the response does not report acceptance
And no task ID is returned
```

Orphaned HTML from failed submission is handled as implementation hygiene within this story, not as a separate S15 feature. The plan must define safe handling of partially persisted submissions and uncertain handover outcomes without reporting acceptance on failure.

## Out of Scope

* Performance verification is out of scope for this story: the acceptance latency target (former AC-04, NFR-006) and shedding of excess concurrent submissions (former AC-07). Former AC-05, AC-06 and AC-08 were merged into AC-02 and AC-01, and the size-boundary table was split between them, so only AC-01 to AC-03 remain.

## Technical Notes

* ADR-005: the accepted HTML is one blob named by task ID in the private `inputs` container.
* ADR-006: the raw `text/html` body streams to the blob without buffering. The size limit is enforced while reading, and the blob is committed only on success.
* The pending task record lives in Table Storage. Initial handover to the `pdf-tasks` queue must succeed before S01 reports acceptance; S04 covers interrupted-work recovery. The plan must reconcile the recoverable dispatcher with this acceptance boundary.
* Roadmap RQ-01 was resolved on 2026-10-21 in favor of the literal FR-001/FR-003 requirement: processing handover must succeed before acceptance.
* Write order begins with blob, then task record, followed by processing handover before acceptance. Define failure handling and orphan cleanup in this plan; roadmap RQ-02 classifies cleanup as implementation hygiene within existing work.
* Candidate status codes: `400` empty body, `413` too large, `415` wrong content type, `503` storage unavailable. Status codes and the response body shape are for the plan to decide.
