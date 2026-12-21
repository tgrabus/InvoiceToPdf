---
status: accepted
date: 2026-12-21
scope: [renderer]
---

# ADR-009: Renderer module is a plain minimal web API

## Context

- The Renderer is a technical service, not a bounded context (ADR-004). It turns HTML into PDF bytes and owns the browser lifecycle and execution limits.
- It exposes one operation, has no business rules, no task state, and no outbound dependencies.
- The Tasks module uses slices, ports, a use-case pipeline, and result types. Without a declared style, those patterns get copied into the Renderer where they add no value.

## Decision

Build the Renderer as a plain minimal web API.

- Each endpoint is a small handler that validates its request and calls one rendering component directly.
- No feature slices, ports, adapters, use-case contract, decorators, or result types.
- Failures are exceptions. One global handler turns them into problem-details responses (RFC 9457).
- The rendering component owns the browser lifecycle, isolation settings, and execution limits. The endpoint owns only request and response mapping.
- The module does not reference other modules in code. It communicates only through its network contract.

Revisit this style when any of these appear: a second independent operation, business rules, or an outbound dependency.

## Alternatives Considered

### Reuse the Tasks style (vertical slices, ports, use-case pipeline)

- Pros: One style across the solution.
- Cons: Interfaces, decorators, and result mapping for a single operation with no I/O to substitute in tests except the browser.
- Rejected: Ceremony without benefit.

### Leave the style undeclared

- Pros: No document to maintain.
- Cons: Contributors and agents copy Tasks patterns into the Renderer, or let it drift without a reference.
- Rejected: Each module needs an agreed style.

## Consequences

- The Renderer stays small and easy to read. Its behavior is tested through its HTTP endpoint and the rendering component.
- Tasks patterns must not be copied into the Renderer, and Renderer shortcuts must not be copied into Tasks.
- The Renderer architecture tests check only module isolation.
- Growing past the revisit triggers requires a new or superseding style ADR.

## References

- [ADR-004](ADR-004-colocate-renderer-api-and-chromium.md)
- [ADR-005](ADR-005-tasks-vertical-slices.md)
- [RFC 9457: Problem Details for HTTP APIs](https://www.rfc-editor.org/rfc/rfc9457)
