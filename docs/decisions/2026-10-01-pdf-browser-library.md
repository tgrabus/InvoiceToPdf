---
title: "ADR: Use Playwright .NET for Chromium PDF rendering"
description: Compare Playwright .NET and PuppeteerSharp for the InvoiceToPdf MVP and propose a browser automation library.
ms.date: 2026-10-01
ms.topic: concept
---

## Status

Proposed. Awaiting author acceptance and a small container feasibility check.
No library has been installed and no comparative performance test has been run.

## Context

The [PRD](../prds/invoice-to-pdf-case-study.md), version 0.10, requires two fixed
synthetic invoice profiles, Chromium-based PDF generation, restart recovery,
and comparable finite batches with one and three worker instances.
The author selected .NET, Azure, Docker, Terraform, and GitHub, with five
after-hours weeks available for the MVP.

The author initially requested Puppeteer, then reopened the choice between
Playwright and Puppeteer. No leading selection priority was specified.
We therefore prioritize delivery within the MVP and maintainability; we do not
assume prior Puppeteer experience means prior PuppeteerSharp experience.

The decision is about the browser automation library, not the PDF layout
engine. In either candidate, Chromium performs HTML/CSS layout and PDF output.
The selected browser build, fonts, assets, print settings, concurrency, and
container resources affect the result. Sharing the Chromium engine does not
guarantee identical output, equal resource usage, or equal throughput.

For a .NET worker, the direct comparison is `Microsoft.Playwright` versus
`PuppeteerSharp`. The JavaScript `puppeteer` package is a separate option that
would introduce a Node.js worker or integration boundary; it is not a .NET
package. PuppeteerSharp is a community-maintained .NET port, not the official
Puppeteer JavaScript package.

## Options considered

| Criterion              | Playwright .NET                         | PuppeteerSharp                         |
|------------------------|-----------------------------------------|----------------------------------------|
| .NET integration       | Official Playwright language binding    | Community-maintained Puppeteer port    |
| Chromium PDF output    | Supported through the page PDF API      | Supported through the page PDF API    |
| Local browser per worker | Supported                             | Supported                              |
| Process integration    | Includes a platform-specific driver     | Offers direct browser protocol APIs   |
| Browser provisioning   | Version-linked browser installation     | BrowserFetcher or explicit executable |
| Docker preparation     | Official documentation and test images  | Application-owned browser/dependencies |
| Measured performance   | Not measured in this project            | Not measured in this project          |
| Wider browser testing  | Available, not an MVP decision driver    | Automation available, not an MVP need  |

Both can reuse a browser and isolate work in browser contexts/pages. Neither
provides the durable task registry, application retry budget, distributed
ownership, PDF retention, or benchmark reconciliation required by the PRD.
Both expose remote connection capabilities; this ADR does not claim that
remote browser pooling is impossible. It is unnecessary for the proposed
worker-per-browser topology.

JavaScript Puppeteer remains reasonable for a Node.js-first worker. Introducing
that additional application stack has no demonstrated benefit for the selected
.NET MVP, so we do not recommend it here.

## Decision

We recommend `Microsoft.Playwright` with local headless Chromium in each .NET
worker container. Use the library package, not a browser test-runner package.

Both .NET candidates satisfy the required PDF capability. The tie-breaker is
the official .NET binding maintained within the Playwright project and its
documented browser provisioning/version compatibility workflow. This is a
maintenance preference, not a commercial support guarantee, a promise of fewer
bugs, or evidence that Playwright renders PDFs faster.

PuppeteerSharp is a viable alternative. Prefer it if the author confirms useful
existing expertise, a necessary Puppeteer-specific capability, or a concrete
deployment problem with Playwright's driver. Do not select Playwright merely
for cross-browser testing, tracing, or locator auto-waiting: those capabilities
do not establish readiness of invoice fonts/images or solve this batch workflow.

Do not implement both libraries or add an automatic renderer fallback in MVP.
Keep browser-specific code inside the worker's rendering component; the API,
task state, and queue messages must not expose browser-library objects.
Replacing the implementation later should not require changing those contracts.

## Consequences

### Worker and rendering lifecycle

* Reuse one browser instance per worker, rather than launching a browser for every PDF.
* Start the baseline with one active render per worker; tune bounded concurrency before freezing benchmark configuration.
* Create a fresh context/page for each task and dispose it on success, failure, or cancellation.
* Package original templates, fonts, and images locally; do not accept arbitrary HTML or external URLs.
* Explicitly wait for template readiness, fonts, and images, then use fixed paper size, margins, and print/background settings.
* Apply a bounded end-to-end render timeout, including PDF generation and cleanup; default action timeouts alone are insufficient.
* Stop claiming new work while the browser is unavailable and recreate it before resuming processing.
* Keep processing attempts and interruption recovery in the worker state machine; hidden library retries must not bypass the PRD attempt budget.

For measurements, record render start before task-local context/page preparation
and render end when the PDF bytes are ready. Exclude queue waiting and result
upload from render duration; include result persistence in batch completion.
Declare browser warm-up separately and keep the timing boundaries unchanged
across configurations. Browser restarts are incidents, not invisible warm-up.

### Container and dependency management

* Build an application-specific Linux worker image with the .NET runtime, Playwright driver, matching Chromium, OS dependencies, and fonts.
* Install browser binaries during image build, never while accepting or processing benchmark tasks.
* Pin package/browser versions and image digests; record them with the measured configuration.
* Install only the required Chromium distribution; Firefox and WebKit are not needed for this PDF workload.
* Re-run the feasibility check after upgrading the library, browser, fonts, or base image.

The official Playwright Docker image is documented for testing and development.
It is a reference for dependencies, not an automatically approved application
runtime. It also does not include the application's Playwright package.

Validate non-root execution, sandbox behavior, child-process cleanup, and shared
memory on the actual Azure host. Do not assume local Docker flags such as host
IPC or additional capabilities are available there. Do not silently solve a
launch failure by disabling the browser sandbox or granting elevated privileges;
any required exception needs an explicit security decision before deployment.

The driver adds packaging and process-lifecycle considerations. Its cost relative
to PuppeteerSharp has not been measured; no CPU, memory, image-size, or price
advantage is claimed for either candidate.

### Evidence and scope

The required benchmark remains the two invoice profiles at one and three worker
instances, with three eligible runs per configuration. A library-versus-library
benchmark is not added to the MVP. Report observed performance of the selected
implementation without presenting it as proof of superiority over PuppeteerSharp.

## Validation before acceptance

The working hypothesis is that Playwright .NET can generate both fixed profiles
inside the intended worker container without deployment exceptions or a separate
browser service. Test this before building the queue-processing workflow.

1. Build the intended pinned Linux image and generate both profiles without runtime downloads or external template assets.
2. Check both outputs with a PDF parser for readability, expected page count, and expected text; visually inspect a sample for fonts, totals, and page breaks.
3. Generate a small repeated batch using one reused browser and disposed task contexts; record memory, durations, timeouts, and failures without inferring sustained throughput.
4. Terminate Chromium during a render; verify the render fails observably, local resources are cleaned up, and the worker can recreate the browser. Durable task recovery is validated separately.
5. Repeat the smoke check on the selected Azure hosting configuration, including its process, sandbox, and shared-memory restrictions.

If the check fails, distinguish template/browser/host defects from a
Playwright-specific limitation. Reconsider PuppeteerSharp when there is evidence
it addresses the limitation; switching bindings alone does not fix a Chromium
sandbox or font problem. Obtain scope approval before implementing a comparative
spike beyond these checks.

## References

Documentation consulted on 2026-10-01; package versions must be selected and
pinned during implementation rather than inferred from changing examples.

* [Official Playwright .NET repository](https://github.com/microsoft/playwright-dotnet)
* [Playwright .NET library usage and bundled drivers](https://playwright.dev/dotnet/docs/library)
* [Playwright .NET browser provisioning](https://playwright.dev/dotnet/docs/browsers)
* [Playwright page PDF API](https://playwright.dev/dotnet/docs/api/class-page#page-pdf)
* [Playwright Docker guidance and limitations](https://playwright.dev/dotnet/docs/docker)
* [PuppeteerSharp project and maintenance model](https://www.puppeteersharp.com/)
* [PuppeteerSharp PDF examples](https://www.puppeteersharp.com/docs/index.html)
* [PuppeteerSharp browser installation and PDF troubleshooting](https://www.puppeteersharp.com/docs/IssuesGeneratingPdfFiles.html)