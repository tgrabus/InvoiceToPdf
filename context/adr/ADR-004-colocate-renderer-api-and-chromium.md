# ADR-004: Isolated HTML-only renderer that launches its own Chromium

## Status

Accepted. Partially supersedes ADR-001: Playwright remains the library, but the renderer boundary and browser lifecycle are defined here.

## Date

2026-11-03

## Context

Rendering untrusted HTML in Chromium is a security risk. A browser compromise must not expose worker credentials. The rendering boundary, its contract, and the browser lifecycle need a defined shape.

## Decision

Use a separate renderer container that hosts a small rendering API and its own Chromium.

- The renderer has no storage credentials, secrets, or dependency identity. Network restrictions are enforced outside the process.
- Rendering is a technical module outside Tasks, not a bounded context. It turns HTML into PDF bytes and owns browser lifecycle and execution limits.
- Tasks owns acceptance, retries, task state, queue acknowledgement, and result storage. A successful render alone does not complete a task.
- The contract is HTML in, PDF out, with fixed rendering settings and no task identity.
- In every environment, the renderer launches the Playwright headless shell and the sandbox disabled (sandbox not supported in ACA).

## Alternatives Considered

### Keep Chromium in the worker

- Pros: No extra container or HTTP hop.
- Cons: A browser compromise exposes worker credentials.
- Rejected: Fails the isolation requirement.

### Worker connects to a remote Chromium fleet

- Pros: Browsers are isolated from the worker.
- Cons: Needs allocation and instance-aware routing, because CDP discovery and the WebSocket can hit different replicas.
- Rejected: Routing complexity.

### Renderer attaches over loopback CDP to a script-started Chromium

- Pros: Browser starts outside the renderer process.
- Cons: Two browser paths, an open debug port, and no isolation gain.
- Rejected: Launching Chromium through Playwright is used instead.

## Consequences

- Development, tests, and production share one browser path. Integration tests must cover headless-shell output.
- The HTTP hop adds transfer overhead. Measure it. No performance gain is claimed.
- The renderer and Chromium share one security boundary. Disabled document JavaScript, non-root execution, fresh contexts, and network restrictions reduce risk but do not replace the sandbox.
- Pool size, renderer reuse versus per-document disposal, and configurable rendering stay open until a concrete need arises.

## References

- [ADR-001](ADR-001-pdf-browser-library.md)
