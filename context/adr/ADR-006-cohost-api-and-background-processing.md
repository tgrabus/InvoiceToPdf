---
status: accepted
date: 2026-12-21
scope: [tasks]
---

# ADR-006: Co-host the task API and background processing in one deployable

## Context

- Accepting tasks, reporting status, and processing tasks share one task registry, one document store, one queue, and one domain model.
- The service has a single user, the author, who runs benchmark series. Operational simplicity and cost matter more than independent scaling at this stage.
- Rendering untrusted HTML is already isolated in a separate deployable (ADR-004).
- Acceptance latency has a target (NFR-003), and render time must stay stable during a series (NFR-004).

## Decision

Run the task API and the background task processor in one deployable, the Tasks module.

- One process hosts the HTTP entry points and a background loop that consumes the task queue.
- Both share one composition root, one configuration, and one workload identity.
- The processor handles each message in its own dependency scope, so per-message state does not leak between messages.
- Rendering stays outside this deployable and is reached over its network contract (ADR-004).
- Revisit this decision when measurements show that processing load breaks the acceptance latency target, or when API and processor need different scaling or privileges.

## Alternatives Considered

### Separate API and worker deployables

- Pros: Independent scaling and failure isolation. Each identity holds only the permissions its role needs.
- Cons: Two deployables, duplicated configuration, and more infrastructure to provision and operate.
- Rejected: No measured need yet. Slice isolation (ADR-005) keeps a later split cheap.

### Event-triggered serverless processing

- Pros: Scales per message, and nothing runs while the queue is empty.
- Cons: A different hosting model from the API. Cold starts distort benchmark render times.
- Rejected: Conflicts with stable, reproducible benchmark measurements.

### Process the task inside the submission request

- Pros: No queue and no background processing.
- Cons: Acceptance would wait for rendering, which breaks acceptance-only semantics (FR-004) and the latency target (NFR-003).
- Rejected: Fails requirements.

## Consequences

- One deployable, one identity, and one configuration to manage.
- Processing competes with the API for CPU and memory and can raise acceptance latency under load. Benchmarks must report it.
- Scaling rules must consider both HTTP traffic and queue length. Scale to zero needs both signals.
- The shared identity holds the union of API and processor permissions.
- A crash stops both the API and processing. Queue redelivery and durable task state cover in-flight work.
- Splitting later requires a new host and composition root, not changes to slices.

## References

- [ADR-004](ADR-004-colocate-renderer-api-and-chromium.md)
- [ADR-005](ADR-005-tasks-vertical-slices.md)
- [PRD](../prd.md)
