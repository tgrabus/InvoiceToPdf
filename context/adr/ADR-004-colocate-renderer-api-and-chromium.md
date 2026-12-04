---
title: "ADR: Isolated HTML-only renderer that launches its own Chromium"
description: Micro MADR for the rendering boundary, contract, and browser lifecycle.
ms.date: 2026-12-04
ms.topic: concept
---

## Status

* Accepted on 2026-11-03.

## Considered options

* Keep Chromium in the worker: a browser compromise exposes worker credentials.
* Worker connects to a remote Chromium fleet: needs allocation and instance-aware routing, because CDP discovery and WebSocket can hit different replicas.
* Separate renderer container with its own Chromium: chosen.
* Inside the renderer, attach over loopback CDP to a script-started Chromium: two browser paths, an open debug port, and no isolation gain. Rejected in favor of launching Chromium through Playwright.

## Decision

* A separate renderer container hosts a small rendering API and its own Chromium. It has no storage credentials, secrets, or dependency identity; network restrictions are enforced outside the process.
* Rendering is a technical module outside Tasks, not a bounded context. It turns HTML into PDF bytes and owns browser lifecycle and execution limits.
* Tasks owns acceptance, retries, task state, queue acknowledgement, and result storage. A successful render alone does not complete a task.
* The contract is HTML in, PDF out, with fixed rendering settings and no task identity.
* In every environment, the renderer launches the Playwright headless shell (`install --with-deps chromium --only-shell` at build time) with `LaunchAsync` and the sandbox disabled.
* Chromium starts before the host accepts requests. A disconnect stops the host with exit code 1, and shutdown disposes the browser. `tini` runs as PID 1. There is no entry point script and no CDP port.

## Consequences

* Development, tests, and production share one browser path; integration tests must cover headless-shell output.
* The HTTP hop adds transfer overhead; measure it, no performance gain is claimed.
* The renderer and Chromium share one security boundary. Disabled document JavaScript, non-root execution, fresh contexts, and network restrictions reduce risk but do not replace the sandbox.
* Pool size, renderer reuse versus per-document disposal, and configurable rendering stay open until a concrete need arises.
