# ADR-001: Use Playwright .NET for Chromium PDF rendering

## Status

Accepted; partially superseded by ADR-004.

## Date

2026-10-06

## Context

HtmlToPdf converts submitted HTML into PDF with headless Chromium. A .NET browser automation library must drive Chromium and provision the browser binaries. Browser-specific code must stay isolated from the API, task state, and queue contracts.

## Decision

Use `Microsoft.Playwright` with local headless Chromium. It is the official .NET binding and has a documented, version-linked browser provisioning workflow.

- Keep browser-specific code inside the renderer. API, task state, and queue contracts remain library-independent.

## Alternatives Considered

### PuppeteerSharp

- Pros: Viable community-maintained .NET port.
- Cons: The application owns browser provisioning. It is not an official binding.
- Rejected: Playwright has an official binding and documented provisioning. PuppeteerSharp stays the reconsideration candidate.

### JavaScript Puppeteer

- Pros: Native Puppeteer API.
- Cons: Needs a Node.js worker or integration boundary.
- Rejected: The extra boundary has no demonstrated MVP benefit.

## Consequences

- One browser per renderer is reused, with fresh, disposed contexts, bounded concurrency, and render timeouts.
- Durable recovery remains application-owned.
- Browser sandbox or privilege exceptions require an explicit security decision.
- Changing the library later means changing the renderer only, because contracts are library-independent.

## References

- [Playwright .NET](https://playwright.dev/dotnet/docs/library), [browser provisioning](https://playwright.dev/dotnet/docs/browsers), [Docker limitations](https://playwright.dev/dotnet/docs/docker)
- [PuppeteerSharp](https://www.puppeteersharp.com/)
- [ADR-004](ADR-004-colocate-renderer-api-and-chromium.md)
