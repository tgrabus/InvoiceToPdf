---
status: proposed
date: 2026-12-22
scope: [tasks]
---

# ADR-010: Task recovery

## Context

- A queue message can be delivered again or lost. Neither the message nor its delivery count is a reliable record of processing history.
- [S04](../roadmap.md#story-index) must recover interrupted work and stop after a bounded number of attempts (FR-009, FR-010, NFR-008).
- Recovery before the first pickup and client submission idempotency are out of scope.

## Decision

The task registry owns attempts and outcomes. The queue only signals that a task may need work.

- A worker claims a task before processing. One guarded update counts the attempt and grants time-limited ownership.
- Only the current owner records an outcome. Expired ownership allows takeover while attempts remain.
- The worker reuses an existing PDF and renders only when it is confirmed absent. PDFs are stored per task and never overwritten.
- Success and failure are final. Exhausting the attempt limit records failure, even if a PDF was stored.
- A recovery job re-sends overdue, non-final tasks while attempts remain, and records failure at the limit.

```mermaid
flowchart LR
    Queue -->|Task ID| Worker
    Worker -->|Claim, record outcome| Registry[Task registry]
    Worker -->|Reuse or store PDF| Store[PDF store]
    Recovery[Recovery job] -->|Find overdue, finalize failures| Registry
    Recovery -->|Re-send task ID| Queue
```

## Alternatives Considered

### Rely on queue redelivery and its counter

- Pros: Simpler worker state.
- Cons: Replacement messages lose history. Queue cannot enforce single ownership.
- Rejected: Cannot guarantee the attempt limit.

### Renew ownership while a worker is alive

- Pros: Supports long-running work.
- Cons: Adds heartbeats and renewal-failure handling.
- Rejected: Not needed yet. Revisit if healthy attempts outlive ownership.

## Consequences

- Duplicate messages cannot spend attempts or re-render after success.
- A crash or lost ownership can cause repeated rendering. Correctness relies on guarded updates and non-overwriting PDF writes.
- Lost messages are recovered after ownership expiry and the next recovery pass.
- Verify S04 with overlapping pickups, crash between PDF storage and status update, redelivery after success, message loss, and a final attempt that expires.

## References

- [PRD](../prd.md)
- [ADR-003](ADR-003-pass-documents-by-reference.md)
- [ADR-006](ADR-006-cohost-api-and-background-processing.md)
