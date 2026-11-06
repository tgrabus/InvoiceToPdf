---
title: "ADR: Colocate the rendering API and Chromium for local browser discovery"
description: Micro MADR for the isolated renderer boundary and its browser connection.
ms.date: 2026-11-03
ms.topic: concept
---

## Status

* Accepted on 2026-11-03 by the author; implementation pending.
* Partially supersedes [ADR-001](ADR-001-pdf-browser-library.md): move browser ownership from the storage worker to a separate renderer. The Playwright library choice remains accepted.

## Context and decision drivers

* The current worker owns queue consumption, task updates, HTML reads, PDF writes, and rendering. Its container starts Chromium and connects through loopback CDP. See the [processing use case](../../src/Tasks/HtmlToPdf.Tasks/Features/ProcessTask/ProcessTaskUseCase.cs), [browser lifetime](../../src/Tasks/HtmlToPdf.Tasks/Infrastructure/Pdf/BrowserLifetime.cs), and [container entry point](../../src/Tasks/HtmlToPdf.Tasks.Worker/start-container.sh).
* The target remains Azure Container Apps (ACA). The author reports that the tested ACA configuration cannot run Chromium with its sandbox enabled. Separating rendering from storage access reduces the impact of a browser compromise; local CDP alone provides no security isolation.
* Keep browser discovery simple while allowing rendering environments to scale or be replaced independently of storage processing.
* The [S12 specification](../changes/S12/S12-process-single-page-invoice.spec.md) records the earlier worker/Chromium boundary and sandbox-enabled requirements. This ADR records the new packaging decision; it does not claim the existing implementation has adopted it or that production security controls have been verified.

## Considered options

* Keep the storage worker and Chromium together: preserves loopback discovery, but browser compromise can expose the worker's environment and dependency access.
* Connect the storage worker directly to a remote Chromium fleet: requires browser allocation, endpoint discovery, and routing to the correct instance.
* Introduce a small rendering API and colocate it with Chromium in a separate container: keeps browser discovery local and exposes a narrow document conversion boundary.

## Decision outcome

* Deploy a small rendering API and its owned Chromium instance in the same container, separately from the storage worker.
* The worker loads HTML, calls the rendering API, receives PDF bytes, saves the PDF, and updates task state. The rendering API accepts HTML and rendering options and returns a binary PDF response. Exact HTTP routes and schemas remain implementation details to define.
* The rendering environment has no storage credentials, application dependency secrets, shared sensitive volumes, or runtime identity granting dependency access. Enforce network restrictions outside the rendering process; removing storage adapters alone does not establish isolation.
* Use Playwright .NET inside the renderer and connect to its local Chromium through `ConnectOverCDPAsync("http://127.0.0.1:9222")`. Keep CDP on loopback; the worker calls the rendering API instead of discovering or connecting to Chrome directly.
* Give each renderer container ownership of browser startup, readiness, context disposal, and shutdown. Moving rendering out of the worker does not move queue acknowledgement or durable-success decisions out of the worker.

## Consequences

* Chrome discovery remains local even when many renderer containers exist. The caller needs the rendering service or allocated session address, not a Chrome WebSocket identifier.
* An HTTP discovery request to a load-balanced remote Chrome address can reach replica A, while the subsequent WebSocket request reaches replica B. B does not own A's browser identifier. Direct remote browser access therefore needs instance-aware routing or an allocation proxy; choosing CDP does not solve that problem by itself.
* The rendering API adds an HTTP boundary and document transfer overhead, but avoids distributing browser lifecycle and discovery responsibilities to the storage worker. Performance must be measured; no latency or throughput advantage is claimed.
* The rendering API and Chromium share one security boundary. A native browser compromise can affect the rendering API and other documents processed by that environment. Disabling document JavaScript, running non-root, using fresh contexts, and restricting network access reduce risk but do not replace Chromium's sandbox.
* Persistent renderer reuse versus disposable isolation per document remains a separate lifecycle decision. This ADR supports either approach and does not select a pool size, retention period, or customer allocation policy.

## References

* [Playwright .NET connection modes](https://playwright.dev/dotnet/docs/api/class-browsertype)
* [Chrome DevTools Protocol discovery](https://chromedevtools.github.io/devtools-protocol/index.html)
* [Chromium sandbox design](https://chromium.googlesource.com/chromium/src/+/HEAD/docs/design/sandbox.md)
