---
title: Invoice-to-PDF Case Study PRD
description: Product requirements for a scalable HTML-to-PDF generation service and its reproducible benchmark, published as a technical case study.
author: Tomasz Grabusinski
ms.date: 2026-10-15
ms.topic: reference
keywords:
  - html-to-pdf
  - benchmark
  - case study
estimated_reading_time: 6
---

## Document Control

| Field     | Value                                                                  |
|-----------|------------------------------------------------------------------------|
| Status    | Review                                                                 |
| Version   | 0.2.0                                                                  |
| Owner     | Tomasz Grabusinski                                                     |
| Sources   | [shape-notes.md](./shape-notes.md), [backlog](./backlog/README.md), [architecture](./architecture/architecture.md) |

## Problem Statement

A Software Architect evaluating scalable HTML-to-PDF generation (for example, invoices rendered with a headless browser) cannot judge a solution from a description alone. They need architectural decisions with their trade-offs, working code and infrastructure, and a repeatable performance benchmark.

The case study combines educational material with a technical portfolio and an invitation to collaborate on a similar implementation. Credibility comes from reproducible measurements, explicit decision analysis, and a public repository with the code and scripts.

## Target Users

| Persona            | Needs                                                                                              |
|--------------------|----------------------------------------------------------------------------------------------------|
| Software Architect | Measurable results, a working solution, and justified trade-offs to learn from, compare variants, or assess a potential delivery partner. |
| Author             | The only person who deploys, calls the API, runs the test series, and publishes the results.       |

## Goals

| ID   | Goal                                                                                                                                                  |
|------|-------------------------------------------------------------------------------------------------------------------------------------------------------|
| G-01 | A deployed online service accepts one HTML document per API call and, within the NFR-003 target, confirms acceptance of the task to generate one PDF.                      |
| G-02 | The author runs a series of tests, collects the results manually, and publishes series completion time and average completion rate from repeatable runs, including failed runs, with configuration, method, and cost analysis. |
| G-03 | The public case study links to a repository containing the code, deployment scripts, and instructions that show how the working solution is delivered. |

## Success Metrics

| Metric                                  | Measure                                                                 | Target                          |
|-----------------------------------------|-------------------------------------------------------------------------|---------------------------------|
| Series completion time                  | Time from series start to series end                                    | Published for each test series  |
| Average completion rate                 | PDFs completed per unit of time across a series                         | Published for each test series  |
| Acceptance latency                      | Time from submission request to acceptance response for one task        | p95 ≤ 2 s per series (OQ-01)   |
| Render-time stability                   | Render time of later PDFs compared with the first ones, queue wait excluded | Similar for the same invoice (OQ-02) |
| Task outcome coverage                   | Accepted tasks that end as a PDF or an explicit error                   | 100%                            |

## Scope

### In Scope

* Authenticated API to submit one HTML document as a task, look up task status, and download the resulting PDF.
* Background processing of accepted tasks into single-page PDFs, with recovery of interrupted work.
* Test tool that submits the fixture `samples/invoice.html` in a chosen number of near-simultaneous tasks and collects raw results.
* Online deployment and a public repository with code, deployment scripts, and instructions.

### Non-Goals

* Public demo (may be considered after publication).
* Multi-page invoices.
* Checking the look and content of every PDF; PDFs are inspected selectively.
* Access for anyone other than the author.
* Real or confidential data.

## Functional Requirements

| ID     | Requirement                                                                                                                                              | Goal | Priority |
|--------|----------------------------------------------------------------------------------------------------------------------------------------------------------|------|----------|
| FR-001 | The API shall accept one HTML document per submission as a distinct task and return a unique task ID only after the task is durably recorded as pending and handed over for processing. | G-01 | Must     |
| FR-002 | The API shall reject a submission with empty HTML or HTML larger than 1 MB, and create no task.                                                         | G-01 | Must     |
| FR-003 | The API shall not report acceptance when the task cannot be durably recorded or handed over for processing.                                             | G-01 | Must     |
| FR-004 | The API shall report acceptance as receipt of the task, not as readiness of a PDF.                                                                       | G-01 | Must     |
| FR-005 | The API shall report the current state of a task by its ID, distinguishing pending, processing, succeeded, and failed, and shall expose no PDF for unfinished tasks. | G-01 | Must     |
| FR-006 | The system shall keep task state readable regardless of which instance serves the request and after a single instance restarts.                          | G-01 | Must     |
| FR-007 | The system shall process each accepted task into a PDF and report success only after that task's PDF is stored.                                          | G-01 | Must     |
| FR-008 | The API shall let the author download the PDF belonging to a succeeded task by its identifier.                                                           | G-03 | Must     |
| FR-009 | While the service is unavailable, a task interrupted by an instance failure shall wait, and once the service returns the system shall retry it until 3 processing attempts are used. | G-01 | Must     |
| FR-010 | When the attempt limit is exhausted or a PDF cannot be produced, the system shall end the task with an explicit error.                                   | G-01 | Must     |
| FR-011 | The test tool shall let the author trigger any positive number of near-simultaneous API calls.                                                           | G-02 | Must     |
| FR-012 | The system shall record, per PDF, the start and end time of generation, the time from acceptance to completion, and the number of resumptions.            | G-02 | Must     |
| FR-013 | The system shall record, per test series, the start and end time and the number of successes and errors, and per submission call the acceptance latency. | G-02 | Must     |
| FR-014 | The system shall keep generated PDFs available for inspection for 7 days after the test ends; after that no further storage is required.                  | G-02 | Should   |

## Non-Functional Requirements

| ID      | Category        | Requirement                                                                                                                                  | Target                |
|---------|-----------------|----------------------------------------------------------------------------------------------------------------------------------------------|-----------------------|
| NFR-001 | Security        | Every endpoint shall reject requests without a valid author token, and a new endpoint shall be protected by default; the author only has access. | 100% of endpoints     |
| NFR-002 | Data protection | Code, templates, documents, and published results shall use only neutral synthetic data.                                                      | No real data          |
| NFR-003 | Responsiveness  | The API shall confirm acceptance of a task within the target, measured from the submission request to the acceptance response.               | p95 ≤ 2 s per series  |
| NFR-004 | Performance     | Render time of the same invoice shall stay similar as a series progresses; queue waiting shall not count as render time.                    | Similar to first render (OQ-02) |
| NFR-005 | Reporting       | Time from acceptance to completion shall be reported as a load-dependent variable, not as a constant performance measure.                    | Every series          |
| NFR-006 | Reproducibility | Benchmark runs shall be repeatable, with configuration and method (including whether the API is warmed before a series or cold starts are reported separately) published alongside results. | Every published result |
| NFR-007 | Cost            | Published results shall include a cost analysis.                                                                                             | Every published result |
| NFR-008 | Reliability     | An accepted task shall never be lost; it ends as a PDF or an explicit error.                                                                 | 100% of accepted tasks |

## Acceptance Criteria

| ID    | Requirement       | Criterion                                                                                                                                       |
|-------|-------------------|-------------------------------------------------------------------------------------------------------------------------------------------------|
| AC-01 | FR-001, FR-004    | When valid HTML is submitted, the response carries a unique task ID and indicates acceptance only.                                              |
| AC-02 | FR-002            | If the HTML is empty or exceeds 1 MB, then the request is rejected and no task exists.                                                          |
| AC-03 | FR-003            | If storing or handing over the task fails, then no task ID is returned and the request is not reported as accepted.                             |
| AC-04 | FR-005, FR-006    | When a task is looked up by ID, the response shows that task's current state, and the same state is returned after an instance restart.         |
| AC-05 | FR-007, FR-008    | When processing completes, the task reports succeeded only if its PDF exists, and downloading it returns exactly that task's PDF.               |
| AC-06 | FR-009, FR-010    | If an instance fails mid-task, then the task is retried after recovery; if 3 attempts are used, then the task ends with an explicit error.      |
| AC-07 | NFR-001           | When a request has a missing or invalid token, it is rejected and no data is read or changed.                                                   |
| AC-08 | FR-012, FR-013    | When a series finishes, the raw result contains every field named in FR-012 and FR-013, including the acceptance latency of each submission call. |
| AC-09 | FR-011            | When the author requests N near-simultaneous calls for any positive N, the test tool submits exactly N tasks using the fixture `samples/invoice.html`. |
| AC-10 | FR-014            | When 7 days have passed after a test ends, PDFs from that test need no longer be available; until then each remains downloadable.              |
| AC-11 | NFR-003           | When a series finishes, the p95 of acceptance latency across its submission calls is at most 2 s.                                               |
| AC-12 | NFR-004           | When a series finishes, the render time of each PDF, queue wait excluded, is similar to that of the first PDF for the same invoice.             |
| AC-13 | NFR-008           | When a series finishes, every accepted task is a PDF or an explicit error, and none remains pending or processing.                             |

## Dependencies and Risks

| Item                                              | Type       | Note                                                                              |
|---------------------------------------------------|------------|-----------------------------------------------------------------------------------|
| Headless browser rendering ([ADR-001](./adr/ADR-001-pdf-browser-library.md)) | Dependency | Render time depends on the selected library and its runtime.                      |
| Azure resources not yet provisioned               | Dependency | Online deployment is required for G-01; see [architecture](./architecture/architecture.md). |
| Queue wait inflates per-task completion time      | Risk       | Reported as load-dependent; render time is measured separately.                   |

## Open Questions

| ID    | Question                                                                                                  |
|-------|-----------------------------------------------------------------------------------------------------------|
| OQ-01 | Resolved: p95 of acceptance latency ≤ 2 s per series, measured from submission request to acceptance response; excludes rendering, queue wait and download. |
| OQ-02 | Resolved (qualitative): every render of the same invoice takes very similar time, so a later PDF shall not differ much from the first. A numeric tolerance (shape notes example: not twice as slow) may be added after the first baseline run. |
| OQ-03 | Resolved: retention is 7 days after test end; the architecture document is updated.                       |
| OQ-04 | Resolved: the test tool submits the fixture [invoice.html](../samples/invoice.html) and does not generate HTML. |

## Traceability

| Goal | Functional Requirements                                          | Non-Functional Requirements                   |
|------|------------------------------------------------------------------|-----------------------------------------------|
| G-01 | FR-001 to FR-010                                                 | NFR-001, NFR-003, NFR-008                     |
| G-02 | FR-011 to FR-014                                                 | NFR-004 to NFR-007                            |
| G-03 | FR-008                                                           | NFR-002, NFR-006                              |
