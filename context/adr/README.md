---
title: "Architecture decision index"
description: Quick lookup of ADR topics, statuses, and accepted decisions.
ms.date: 2026-11-04
ms.topic: overview
---

## Decisions

| ADR | Topic | Status | Decision |
| --- | --- | --- | --- |
| [ADR-001](ADR-001-pdf-browser-library.md) | PDF renderer / browser library | Accepted (2026-10-06); deployment boundary partially superseded by ADR-007 | Use Microsoft.Playwright with headless Chromium; no dual renderer or automatic fallback in MVP. ADR-007 moves browser ownership from the storage worker to a separate renderer. |
| [ADR-004](ADR-004-test-hosting-strategy.md) | API integration and end-to-end test hosting | Accepted (2026-10-13) | Use Testcontainers for controllable API integration tests and Aspire.Hosting.Testing for the unmocked full-stack journey. |
| [ADR-005](ADR-005-html-input-in-blob-storage.md) | HTML input storage | Accepted (2026-10-15) | Store each accepted HTML document as a blob named by task ID in the private `inputs` container. |
| [ADR-006](ADR-006-stream-html-to-blob-storage.md) | HTML ingestion path | Accepted (2026-10-15) | Accept the HTML as a raw `text/html` body and stream it to a block blob without buffering; enforce the 1 MB limit while reading and bound concurrent submissions. |
| [ADR-007](ADR-007-colocate-renderer-api-and-chromium.md) | Rendering boundary and browser discovery | Accepted (2026-11-03); implementation pending | Colocate a small rendering API and Chromium in a separate renderer container. The worker sends HTML and receives PDF bytes; browser discovery stays on loopback CDP inside the renderer. |
| [ADR-008](ADR-008-rendering-technical-module-html-only.md) | Rendering ownership and MVP contract | Accepted (2026-11-04); implementation alignment pending | Keep rendering outside Tasks as a technical module, without a separate business bounded context. Accept HTML only; rendering settings are fixed inside the renderer. Refines the request contract in ADR-007. |

## Index rules

* Read this index first; open the relevant ADR for rationale, alternatives, or detailed constraints. ADR files are authoritative.
* Update the corresponding row when adding, accepting, superseding, or refining an ADR; preserve links to superseded records.
