---
title: "Architecture decision index"
description: Quick lookup of ADR topics, statuses, and accepted decisions.
ms.date: 2026-12-04
ms.topic: overview
---

## Decisions

| ADR | Topic | Status | Decision |
| --- | --- | --- | --- |
| [ADR-001](ADR-001-pdf-browser-library.md) | Browser library | Accepted; partially superseded by ADR-004 | Playwright .NET with headless Chromium. |
| [ADR-002](ADR-002-test-hosting-strategy.md) | Test hosting | Accepted | Testcontainers for API integration tests; Aspire for end-to-end tests. |
| [ADR-003](ADR-003-html-input-in-blob-storage.md) | HTML input storage | Accepted | Stream HTML into one blob per task, max 1 MB. |
| [ADR-004](ADR-004-colocate-renderer-api-and-chromium.md) | Renderer | Accepted | Separate HTML-only renderer container that launches its own Chromium. |

## Index rules

* Read this index first; open the relevant ADR for rationale, alternatives, or detailed constraints. ADR files are authoritative.
* Update the corresponding row when adding, accepting, superseding, or refining an ADR; preserve links to superseded records.
* When an ADR only refines another, consolidate it into the surviving ADR, note the consolidation in its Status, and remove the refining file.
