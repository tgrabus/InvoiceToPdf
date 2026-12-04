---
title: "ADR: Use Playwright .NET for Chromium PDF rendering"
description: Micro MADR for the HtmlToPdf browser automation library.
ms.date: 2026-10-06
ms.topic: concept
---

## Status

* Accepted on 2026-10-06 by the author.

## Considered options

* `Microsoft.Playwright`: official .NET binding with documented version-linked browser provisioning.
* `PuppeteerSharp`: viable community-maintained .NET port; application-owned browser provisioning.
* JavaScript Puppeteer: introduces a Node.js worker or integration boundary without a demonstrated MVP benefit.

## Decision outcome

* Choose `Microsoft.Playwright` with local headless Chromium for its official binding and documented provisioning workflow.
* Keep browser-specific code inside the renderer; API, task state, and queue contracts remain library-independent.
* No dual renderer or automatic fallback in MVP; reconsider PuppeteerSharp for proven expertise, required capability, or a Playwright-specific deployment blocker.

## Consequences

* Reuse one browser per renderer with fresh, disposed contexts, bounded concurrency, and render timeouts; durable recovery remains application-owned.
* Browser sandbox or privilege exceptions require an explicit security decision.

## References

* [Playwright .NET](https://playwright.dev/dotnet/docs/library), [browser provisioning](https://playwright.dev/dotnet/docs/browsers), [Docker limitations](https://playwright.dev/dotnet/docs/docker), [PuppeteerSharp](https://www.puppeteersharp.com/)
