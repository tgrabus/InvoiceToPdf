---
title: "ADR: Use Playwright .NET for Chromium PDF rendering"
description: Micro MADR for the HtmlToPdf browser automation library.
ms.date: 2026-10-06
ms.topic: concept
---

## Status

* Accepted on 2026-10-06 by the author.

## Context and decision drivers

* The initial .NET implementation targets Chromium PDF generation for two fixed invoice profiles and benchmark batches with one and three workers.
* Prioritize delivery within five after-hours weeks, .NET maintainability, and reproducible container provisioning.

## Considered options

* `Microsoft.Playwright`: official .NET binding with documented version-linked browser provisioning.
* `PuppeteerSharp`: viable community-maintained .NET port; application-owned browser provisioning.
* JavaScript Puppeteer: introduces a Node.js worker or integration boundary without a demonstrated MVP benefit.

## Decision outcome

* Choose `Microsoft.Playwright` with local headless Chromium per .NET worker container for its official binding and documented provisioning workflow.
* Keep browser-specific code inside worker rendering; API, task state, and queue contracts remain library-independent.
* No dual renderer or automatic fallback in MVP; reconsider PuppeteerSharp for proven expertise, required capability, or a Playwright-specific deployment blocker.

## Consequences

* Reuse one browser per worker with fresh, disposed task contexts, bounded concurrency, and render timeouts; durable recovery remains application-owned.
* Package local templates, fonts, and images; pin the library, matching Chromium, and image digest, with no runtime browser downloads.
* Accept driver packaging and process-lifecycle overhead; no throughput, resource, cost, or identical-output advantage over PuppeteerSharp is established.
* Browser sandbox or privilege exceptions require an explicit security decision.

## References

* [Playwright .NET](https://playwright.dev/dotnet/docs/library), [browser provisioning](https://playwright.dev/dotnet/docs/browsers), [Docker limitations](https://playwright.dev/dotnet/docs/docker), [PuppeteerSharp](https://www.puppeteersharp.com/)
