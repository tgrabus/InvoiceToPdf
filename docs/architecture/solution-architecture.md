---
title: InvoiceToPdf Solution Architecture
description: Proposed MVP architecture, reliability contracts, deployment trade-offs, and benchmark validation gates.
ms.date: 2026-10-02
ms.topic: concept
status: "Topology approved on 2026-10-02. The author approved the review scope."
---

## Decision drivers

| Driver | Architectural consequence |
|--------|---------------------------|
| Approximately 15,000 PDFs per batch | Queue work; measure capacity before setting a deadline |
| One PDF task per request | No bulk generation endpoint; keep run bookkeeping separate |
| One and three declared instances | Define an instance as a rendering worker replica; keep API capacity unchanged |
| Accepted tasks survive restarts | Persist before acknowledgment; repair gaps between storage and queue delivery |
| Three started attempts, excluding downtime | Persist processing attempts independently of broker delivery counts |
| Two fixed synthetic profiles | Package original templates, fonts, and data with the worker image |
| PDFs available for 24 hours after run completion | Base expiry on the run, not individual blob creation time |
| Author-only online use | Authenticate submission, lookup, and PDF download; no public storage container |
| Shared credits and intermittent testing | Separate persistent data from compute that can be stopped |

## Candidate topology

```mermaid
flowchart LR
    Author[Author test runner] -->|HTTPS and token| API[API]
    API --> Registry[(Durable task and run registry)]
    Dispatcher[Recoverable dispatcher] -->|Discover durable work| Registry
    Dispatcher --> Queue[(Task queue)]
    Queue --> Worker[Worker and local Chromium]
    Worker --> Registry
    Worker --> PDFs[(PDF storage)]
    API --> PDFs
```

## Components

| Component                  | Responsibility                                                                                                       |
|----------------------------|----------------------------------------------------------------------------------------------------------------------|
| Author test runner         | Submits individual PDF tasks, tracks batch completion, and collects benchmark results.                                |
|  API                       | Authenticates requests, persists tasks before acknowledging them, reports status, and authorizes PDF access.           |
| Durable task/run registry  | Stores task and run state, processing attempts, worker ownership, PDF references, and run-relative expiry.             |
| Recoverable dispatcher     | Finds durable tasks awaiting dispatch and publishes them to the queue, repairing interrupted delivery.                |
| Task queue                 | Buffers work for workers and supports redelivery; the registry tracks logical tasks and processing attempts.           |
| Worker/local Chromium      | Claims tasks, renders PDFs using packaged templates and fonts, uploads results, and records success or failure.        |
| PDF storage                | Stores generated PDFs with anonymous access disabled and retains them for 24 hours after run completion.               |
| Public GitHub evidence     | Holds source code and sanitized benchmark evidence for the case study, separate from private runtime data.             |

## Reliability invariants

| Invariant | Discriminating check |
|-----------|----------------------|
| Every acknowledged task has durable discoverable work | Crash after registry insert but before queue publish; resume and reconcile the task ID |
| Redelivery does not create another logical task | Deliver the same queue message concurrently to two workers |
| Downtime and duplicate deliveries do not consume attempts | Stop workers, allow redelivery, and compare durable attempt counts |
| An expired worker cannot replace a newer result | Pause a worker past its ownership lease, recover elsewhere, then release the old worker |
| A succeeded task points to one downloadable PDF | Interrupt between blob upload and status commit, then recover |
| Three unsuccessful started attempts terminate processing | Interrupt or fail each allowed attempt; verify explicit failure without a fourth start |
| Resume count identifies interrupted processing | Compare a clean task, an interrupted task, and a retry after a handled failure |
| Retention lasts through the run-relative window | Finish the first PDF early in a long run and retrieve it within 24 hours after run end |
| An incomplete run is not reported as a successful batch | Lose a client response or interrupt submission, then reconcile expected and accepted IDs |