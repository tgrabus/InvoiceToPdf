---
status: accepted
date: 2026-10-15
scope: [tasks]
---

# ADR-003: Pass submitted documents by reference through a durable document store

## Context

- Accepting and processing run on separate execution paths, so the HTML must stay readable across API restarts and processing retries.
- A 1 MB request held in memory as a whole creates a large allocation that stays live while the request is processed. At high request rates, this risks out-of-memory failures.

## Decision

Store each accepted HTML document as one object, keyed by task ID, in a private durable document store. Pass only the task ID between components (claim check).

- Accept the HTML as a raw request body and stream it directly to the store without buffering it in memory.
- Enforce the 1 MB limit while reading. Commit the object only on success, so rejected or aborted uploads leave nothing behind.
- Task records and queue messages carry the task ID, never the document.

## Alternatives Considered

### Embed the HTML in the task record

- Pros: No extra store.
- Cons: Record size limits of typical task registries are too small for 1 MB.
- Rejected: Cannot hold the maximum input size.

### Embed the HTML in the queue message

- Pros: No extra store.
- Cons: Message size limits of typical queues are too small for 1 MB.
- Rejected: Cannot hold the maximum input size.

### Pass the HTML from the API to the processor directly

- Pros: No storage hop.
- Cons: Couples the API and processor. Loses the document on API restart.
- Rejected: Fails the restart and retry requirement.

### Store the HTML in a general-purpose database

- Pros: Durable.
- Cons: Adds a service with no benefit for write-once, read-once documents.
- Rejected: Extra service without benefit.

### Buffer the body before storing it

- Pros: Simpler to read the body.
- Cons: Buffering in memory needs a smaller limit. Buffering to a temporary file adds a second copy and a local disk dependency.
- Rejected: Streaming avoids per-request memory growth.

## Consequences

- The 1 MB limit comes from API validation, not from queue or record limits.
- API memory per request does not depend on body size.
- A committed document becomes orphaned if the API fails before the task record is stored, so orphan cleanup is required.
- Streaming does not remove bandwidth or store throughput limits. Set capacity from load tests.
