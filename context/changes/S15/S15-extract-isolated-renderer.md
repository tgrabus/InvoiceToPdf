---
title: S15 - Refactor S12 to use an isolated rendering API
identifier: S15
description: Extract the implemented S12 renderer into a separate rendering API and Chromium container under ADR-007.
status: Draft
type: refactor
priority: P1
depends_on:
  - S12
---

## Outcome

Refactor the implemented [S12 processing flow](../S12/S12-process-single-page-invoice.md) to adopt [ADR-007](../../adr/ADR-007-colocate-renderer-api-and-chromium.md). A separate container owns the rendering API, Playwright, and Chromium. The storage worker sends accepted HTML and rendering options over HTTP and receives PDF bytes. S12 remains completed under its original architecture; this story owns the architectural transition.

## Acceptance Criteria

| ID | Rule | Expected result |
| --- | --- | --- |
| AC-01 | Separate rendering from storage processing | The worker calls a rendering API accepting HTML and rendering options and returning a binary PDF. The worker no longer owns or connects directly to Chromium. |
| AC-02 | Keep browser discovery and lifecycle local | The renderer owns Chromium startup, readiness, fresh-context disposal, and shutdown. Playwright connects through loopback CDP at `http://127.0.0.1:9222`; CDP is not exposed outside the renderer container. |
| AC-03 | Preserve S12 durable-success behavior | The worker records Processing, loads HTML, calls the renderer, commits the PDF, persists Succeeded with its task-specific reference, then acknowledges the queue message. Rendering or HTTP failure never produces Succeeded or acknowledgement of incomplete work. |
| AC-04 | Isolate renderer dependency access | The renderer receives no storage credentials, application dependency secrets, shared sensitive volumes, or runtime identity granting dependency access. Network restrictions are enforced outside the rendering process; verification records the environment and limits of the evidence. |
| AC-05 | Update packaging and composition | Separate worker and renderer images and Aspire composition support the existing processing flow through the rendering API. The renderer runs without storage configuration. |
| AC-06 | Preserve existing behavior | The agreed invoice produces a parseable single-page PDF through the HTTP boundary. Existing submission, status, PDF association, input retention, and document rendering protections remain intact. |

## Planning Notes

* Define the internal HTTP route and schema, rendering options, service addressing, access controls, cancellation, timeouts, and error mapping during planning.
* Move browser-specific implementation and dependencies into the renderer; retain queue consumption, storage adapters, task state, and durable-success decisions in the worker.
* Update architecture documentation and runtime instructions to describe the new boundary. Preserve S12 implementation history and identify assumptions superseded by this story.
* Plan verification for the HTTP rendering path, worker success ordering, failure behavior, browser lifecycle, and credential/network separation. Local evidence does not prove ACA isolation.
* Record actual sandbox behavior and any explicit security exception. Renderer separation and request blocking do not replace Chromium's sandbox.

## Out of Scope

* S04 retry policy, attempt exhaustion, terminal failures, and crash recovery. S04 follows this refactor and must cover the HTTP boundary.
* S13 PDF download, S06 retention, benchmark tooling, CI/CD, and production provisioning.
* Selecting a renderer pool size, retention period, customer allocation policy, or persistent versus disposable per-document lifecycle. ADR-007 leaves these decisions open.
* Performance improvement claims. Measure HTML/PDF transfer overhead in later benchmarks.
