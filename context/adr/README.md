---
title: "Architecture decision index"
description: Quick lookup of ADR topics, statuses, and accepted decisions.
ms.date: 2026-12-04
ms.topic: overview
---

## Decisions

| ADR | Topic | Status | Decision |
| --- | --- | --- | --- |
| [ADR-001](ADR-001-pdf-browser-library.md) | Browser library | Accepted | Playwright .NET with headless Chromium. |
| [ADR-003](ADR-003-pass-documents-by-reference.md) | HTML input storage | Accepted | Stream HTML into a durable document store, one object per task, max 1 MB; pass only the task ID (claim check). |
| [ADR-004](ADR-004-colocate-renderer-api-and-chromium.md) | Renderer | Accepted | Separate HTML-only renderer container that launches its own Chromium. |
| [ADR-005](ADR-005-tasks-vertical-slices.md) | Tasks architecture style | Accepted | Tasks uses feature slices that own narrow ports; no slice-to-slice references; adapters outside slices. |
| [ADR-006](ADR-006-cohost-api-and-background-processing.md) | Process topology | Accepted | Task API and background processing share one deployable; rendering stays separate. |
| [ADR-007](ADR-007-use-case-pipeline-and-error-contract.md) | Use-case pipeline | Accepted | One generic use-case contract, typed errors, cross-cutting decorators, RFC 9457 HTTP errors. |
| [ADR-008](ADR-008-deny-by-default-endpoint-access.md) | Endpoint access | Accepted | Global fallback policy requires authentication; only health probes and the development API description opt out. |
| [ADR-009](ADR-009-renderer-minimal-service.md) | Renderer architecture style | Accepted | Plain minimal web API: endpoint calls one rendering component; no slices, ports, or use-case pipeline. |
| [ADR-010](ADR-010-task-recovery.md) | Task recovery | Proposed | The task registry owns attempt ownership and the attempt limit; overdue tasks can be requeued without relying on the original message. |

## Index rules

* Read this index first; open the relevant ADR for rationale, alternatives, or detailed constraints. ADR files are authoritative.
* Update the corresponding row when adding, accepting, superseding, or refining an ADR; preserve links to superseded records.
* When an ADR only refines another, consolidate it into the surviving ADR, note the consolidation in the body under the title, and remove the refining file.
* Every module (bounded context or technical service) has exactly one architecture-style ADR. Read it before changing the module, and add one when adding a module. The module-to-style map lives in [tech-stack.md](../tech-stack.md).
* Every ADR starts with YAML frontmatter, the authoritative source for its metadata:
  * `status`: `proposed`, `accepted`, `superseded`, `deprecated`, or `rejected`.
  * `date`: decision date, `YYYY-MM-DD`.
  * `scope`: list of affected modules, such as `[tasks]`, `[renderer]`, or `[tasks, renderer]`. Before changing a module, read every accepted ADR whose scope includes it.
  * `supersedes` and `superseded-by`: ADR IDs; include only when they apply. Explain a partial supersession in one sentence under the title.
* Keep the Status column in this index consistent with the frontmatter.
