---
status: accepted
date: 2026-12-21
scope: [tasks]
---

# ADR-007: Uniform use-case pipeline and error contract

## Context

- Use cases are invoked from more than one entry point: HTTP endpoints and the queue consumer.
- Every use case needs the same logging, timing, and failure handling. Repeating this in each use case leads to drift.
- Expected failures, such as invalid input, a missing task, or an unavailable dependency, must be told apart from defects.
- HTTP clients need one consistent error shape with a stable, machine-readable code.

## Decision

Invoke every use case through one generic contract, add cross-cutting behavior as decorators, and model expected failures as typed errors.

- Every use case accepts a request and returns a result: either a success value or an error.
- An error carries a stable code, a human-readable message.
- Result values exist only at the use-case boundary. A use case returns them, and entry points consume them.
- Domain objects, ports, and adapters never return result values. They return plain values or throw exceptions.
- A use case returns an error result for failures it detects itself, such as a missing task.
- The exception-handling decorator converts a exception into its error.
- Cross-cutting behavior wraps use cases as decorators, registered once in the composition root.
- A new cross-cutting concern becomes a new decorator, not code inside use cases.
- Entry points map results to their protocol. HTTP maps each error kind to one status code and returns a standard problem-details body (RFC 9457) with the error code. Message consumers decide acknowledgement from the result.

## Alternatives Considered

### Exceptions only, with a global HTTP exception handler

- Pros: Less code. Familiar.
- Cons: Exceptions become control flow. Non-HTTP entry points need their own handling.
- Rejected: Does not give the queue consumer the same contract.

### Mediator library with pipeline behaviors

- Pros: Well-known pattern with ready-made pipelines.
- Cons: An extra dependency and indirection for a handful of use cases.
- Rejected: A generic interface with decorators gives the same pipeline without a library.

### Result values only, never exceptions

- Pros: One failure channel.
- Cons: Awkward inside streams and deep adapter calls, where every layer must propagate results by hand.
- Rejected: The hybrid keeps those paths simple and still exposes only results to callers.

## Consequences

- Logging and error shape are uniform across HTTP and background processing.
- Use cases can be tested through their contract without the host.
- Each layer uses one failure channel: exceptions below the use case, results at the use case and above. Returning results from domain code or adapters, or throwing from a use case to signal an expected failure, violates this ADR.
- Use-case exceptions and results share one error model.
- Decorator order matters and is fixed in the composition root.
- Each new error kind needs an HTTP mapping.
- The generic contract adds a layer of indirection between an entry point and its use case.

## References

- [ADR-005](ADR-005-tasks-vertical-slices.md)
- [RFC 9457: Problem Details for HTTP APIs](https://www.rfc-editor.org/rfc/rfc9457)
