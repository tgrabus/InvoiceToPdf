# ADR-003: Stream submitted HTML into Azure Blob Storage

## Status

Accepted

## Date

2026-10-15

## Context

- The API and worker are separate processes, so the HTML must be readable by the worker across API restarts and processing retries.
- A 1 MB request materialized as a string or byte array creates a large allocation that stays live while the request is processed. At high request rates, this risks out-of-memory failures.

## Decision

Store each accepted HTML document as one blob named by task ID in the private container.

- Accept the HTML as a raw `text/html` request body and stream it directly to a block blob without buffering it in memory.
- Enforce the 1 MB limit while reading, and commit the blob only on success, so rejected or aborted uploads leave nothing behind.

## Alternatives Considered

### Embed the HTML in the task record (Table Storage)

- Pros: No extra storage resource.
- Cons: Property and entity size limits are too small for 1 MB.
- Rejected: Cannot hold the maximum input size.

### Embed the HTML in the queue message

- Pros: No extra storage resource.
- Cons: The 64 KB message limit is too small.
- Rejected: Cannot hold the maximum input size.

### Pass the HTML from the API to the worker over HTTP

- Pros: No storage hop.
- Cons: Couples the API and worker. Loses durability on API restart.
- Rejected: Fails the restart and retry requirement.

### Use a database

- Pros: Durable.
- Cons: Adds a service with no benefit for write-once, read-once documents.
- Rejected: Extra service without benefit.

### Buffer the body before upload

- Pros: Simpler to read the body.
- Cons: Buffering as a string needs a smaller limit. Buffering to a temporary file adds a second copy and a local disk dependency.
- Rejected: Streaming to a block blob avoids per-request memory growth.

## Consequences

- The 1 MB limit comes from API validation, not from queue or table limits.
- API memory per request does not depend on body size.
- A committed blob becomes orphaned if the API fails before the task record is stored, so orphan cleanup is required.
- Streaming does not remove bandwidth or Storage throughput limits. Set capacity from load tests.
