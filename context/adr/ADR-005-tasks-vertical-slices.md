---
status: accepted
date: 2026-12-21
scope: [tasks]
---

# ADR-005: Tasks module uses vertical slices with slice-owned ports

## Context

- The Tasks module hosts several independent use cases: submit a task, report its status, process it, and later download its result and recover interrupted work.
- Stories are delivered one at a time. A change for one story should not ripple into code owned by another story.
- Use cases must be testable without real I/O, and infrastructure must be replaceable without touching business logic.
- The rendering module is a separate deployable (ADR-004) and must stay decoupled from task logic.

## Decision

Organize application code by feature slice, and let each slice own the ports it depends on.

- A slice contains its entry point (an HTTP endpoint or a message handler), its use case, its request and response contracts, and the ports it consumes.
- A slice declares each port it needs and names it after its own need. Ports expose only the operations that slice uses.
- Adapters implement ports and live outside the slices. One adapter may implement ports from several slices.
- When a new slice needs an operation that an existing port already offers, it redeclares that operation with the identical signature, so one adapter method serves every slice.
- A slice never references a sibling slice. Shared code is limited to the domain model and cross-cutting primitives, such as the use-case contract and result and error types. Feature logic never moves into shared code.
- Dependencies point inward: slices depend on the domain and shared primitives; adapters depend on slices' ports; only the composition root knows both.
- Modules never reference each other in code. They communicate only through their network contract.

## Alternatives Considered

### Horizontal layers (endpoints, services, repositories)

- Pros: Familiar. One place per technical concern.
- Cons: Every feature change touches every layer. Shared services and repositories grow to serve all features and couple them.
- Rejected: Works against story-by-story delivery.

### Separate projects per layer (onion or clean architecture)

- Pros: Compiler-enforced layer boundaries.
- Cons: Many projects and mapping layers for a small module. Features stay spread across projects.
- Rejected: Ceremony without benefit at this size. Automated architecture tests enforce the same boundaries.

### One shared repository interface per aggregate

- Pros: No duplicated port declarations.
- Cons: A wide interface couples every slice to every operation. Fakes must implement operations a test never uses.
- Rejected: Narrow slice-owned ports keep slices independent.

## Consequences

- A slice can be added, changed, or removed without editing sibling slices.
- Use-case tests substitute only the ports that slice declares.
- Similar port declarations appear in several slices. This duplication is intentional.
- Adapters implement multiple ports, so an adapter change must respect every declaring slice's contract.
- Shared code must be guarded so it does not absorb feature logic.
- Automated architecture tests enforce slice isolation, feature-to-adapter dependency direction, and module isolation.
- A slice can later move to its own deployable with little change, because it already depends only on its ports.

## References

- [ADR-004](ADR-004-colocate-renderer-api-and-chromium.md)
- [Testing strategy](../testing-strategy.md)
