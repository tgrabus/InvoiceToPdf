---
title: InvoiceToPdf Architecture Review
description: Missing infrastructure decisions and their effects on the approved MVP topology.
ms.date: 2026-10-02
ms.topic: concept
status: Review recommendations only; not deployment approval.
---

## Executive Summary

The [infrastructure proposal](azure-infrastructure.md) lists the main resources but does not yet define enough settings for repeatable deployment and benchmarks. Keep the existing topology; close the following gaps before deployment. Recommendations below are not approved settings. Review scope is documentation, not deployed configuration.

## Findings

1. P1: Worker startup is unspecified ([worker](azure-infrastructure.md#L45)). With no ingress, zero minimum replicas and no event scale rule leave the worker unable to start. Specify fixed replicas for benchmarks or an authenticated `azure-queue` rule for elastic operation.
2. P1: Dispatcher availability is unspecified ([API](azure-infrastructure.md#L44)). HTTP-driven scale-to-zero can suspend reconciliation when no client is calling. Define when the API must stay running, or choose an independent scheduled recovery mechanism. Work recorded before a failed queue publish must still be rediscovered.
3. P1: Benchmark capacity is unspecified ([compute](azure-infrastructure.md#L43)). Define worker minimum/maximum replicas for one- and three-replica tests, unchanged API capacity, CPU/memory, render concurrency and warmup conditions. Fixed minimum/maximum counts are a benchmark control, not a platform guarantee against maintenance or restart effects.
4. P1: Identity wiring is not deployable yet ([RBAC](azure-infrastructure.md#L67)). Add a principal/role/scope matrix, identity attachment, registry pull configuration and token-verifier loading. Cover queue publishing/processing, table access, PDF reads/writes/deletion, scaler access if used, and deployment permissions. RBAC-only ACR needs `AcrPull` for image pulls and ARM-audience authentication enabled; Key Vault reads need an appropriate data-plane role.
5. P2: Security boundaries are implicit ([storage](azure-infrastructure.md#L51)). Specify API external ingress, target port and HTTPS-only access; public versus restricted networking for Storage, Key Vault and ACR; Storage minimum TLS and Shared Key policy; and account-level prevention of anonymous blob access. A private blob container is not a private network endpoint.
6. P2: Run-relative retention has no execution owner ([Runs](azure-infrastructure.md#L55)). Name the component or schedule that deletes eligible PDFs, its permissions and restart behavior. A simple one-day blob-age rule can delete an early result before 24 hours after run completion. Define handling of abandoned runs and orphan uploads without changing the required availability window.
7. P2: Container lifecycle controls are missing ([worker](azure-infrastructure.md#L45)). Specify health checks for API and worker, Chromium startup allowance, ephemeral workspace requirements and graceful shutdown. Link queue visibility renewal and ownership recovery to the existing reliability invariants. Pin image digests or unique deployment tags and define rollback without deleting task/run records.
8. P2: Monitoring and deployment gates are incomplete ([monitoring](azure-infrastructure.md#L65)). Select log categories and destinations, correlation fields, token redaction and log-volume controls. Add links to subscription-credit verification, quota/provider checks, secure Terraform state/bootstrap, token provisioning/rotation, cost attribution and stop/start procedures. Stopping compute does not remove persistent-service charges; budget alerts are not a spending stop.

## System Context

```mermaid
flowchart LR
    Author[Author test runner] -->|HTTPS and token| System
    subgraph System[InvoiceToPdf boundary]
        Service[Restricted API and PDF processing]
    end
    Operator[Author as deployer] -->|Provision and operate| System
    Service -->|Sanitized evidence exported manually| Public[Public repository and case study]
    Reader[Reader] --> Public
```

* Overview: Separate runtime access from public evidence access.
* Key components: The author runs tests and deploys; readers inspect published evidence.
* Relationships: Only the author accesses runtime APIs; publication is a separate manual flow.
* Design decisions: Preserve author-token access and exclude a public generation demo.
* NFR considerations: Scalability is finite-batch; performance is measured; security requires token isolation; reliability claims exclude regional failover; maintainability uses separate runtime and evidence lifecycles.
* Trade-offs: A single-author token is smaller in scope than a multi-user identity system.
* Risks and mitigations: Public artifacts can leak secrets; redact and inspect before publication.

## Architecture Overview

Retain asynchronous processing, a durable registry and at-least-once queue delivery. Application recovery contracts already belong in the [solution architecture](solution-architecture.md); infrastructure must keep their execution paths available. No additional database or messaging service is required by this review.

## Component Architecture

```mermaid
flowchart LR
    API[API] --> Registry[(Tasks and Runs)]
    Dispatcher[Dispatcher within API] -->|Discover and reconcile| Registry
    Dispatcher --> Queue[(pdf-tasks)]
    Queue --> Worker[Worker and Chromium]
    Worker --> Registry
    Worker --> PDFs[(pdfs)]
    API -->|Authorized reads| PDFs
```

* Overview: Show where recovery depends on API execution, not only queue consumers.
* Key components: API accepts and reads; dispatcher publishes; workers render; registry owns durable state.
* Relationships: Registry persistence precedes dispatch; workers persist results separately from queue acknowledgment.
* Design decisions: Keep the dispatcher in the proposed API unless its lifecycle requires a separately approved scheduler.
* NFR considerations: Scalability isolates workers; performance depends on render concurrency; security separates identities; reliability uses reconciliation and ownership checks; maintainability keeps contracts in one existing document.
* Trade-offs: Co-hosting avoids another service but couples recovery to API availability.
* Risks and mitigations: Scale-to-zero can suspend dispatch; define a positive running minimum during active work or a scheduled recovery path.

## Deployment Architecture

```mermaid
flowchart LR
    Author[Author] -->|HTTPS| API
    subgraph Azure[West Europe resource group]
        subgraph Environment[Container Apps workload profiles - Consumption]
            API[API - capacity TBD]
            Worker[Worker - fixed 1 or 3 for benchmarks]
        end
        Storage[GPv2 - Blob Queue Tables]
        Support[ACR Key Vault Log Analytics]
        API -->|Managed identity| Storage
        Worker -->|Managed identity| Storage
        Support -.- Environment
    end
```

* Overview: Retain the proposed single-region deployment and mark missing capacity choices.
* Key components: Compute is independently stoppable; data and supporting services persist.
* Relationships: Identity authenticates calls; network reachability must be decided separately. The group boundary is not a network security zone.
* Design decisions: For this MVP, do not assume separate staging/production deployments. Document one author-test environment and local development; additional environments remain unapproved.
* NFR considerations: Scalability uses declared replica settings; performance fixes per-replica resources; security needs explicit endpoint policies; reliability remains single-region LRS; maintainability requires repeatable state/bootstrap and image versions.
* Trade-offs: Public service endpoints with identity reduce networking complexity but provide less network isolation.
* Risks and mitigations: Unspecified access can block deployments or overexpose endpoints; approve networking and role scopes before provisioning.

## Data Flow

```mermaid
flowchart LR
    Input[Profile and task request] --> Auth[Authenticate and validate]
    Auth --> Registry[(Tasks and Runs)]
    Registry --> Dispatch[Reconcile and enqueue reference]
    Dispatch --> Queue[(Queue)] --> Render[Claim and render packaged synthetic input]
    Render --> PDFs[(PDFs)]
    Render --> Registry
    Registry --> Cleanup[Retention owner TBD]
    Cleanup -->|Delete only eligible results| PDFs
```

* Overview: Include the missing retention execution path without inventing a new Azure service.
* Key components: Requests select packaged profiles; queue entries reference tasks; PDFs and task/run state have distinct lifetimes.
* Relationships: Cleanup evaluates run completion, not merely blob creation age; authorized API downloads read stored results.
* Design decisions: Keep long-lived published measurements independent from disposable PDFs.
* NFR considerations: Scalability needs efficient registry queries; performance avoids carrying PDFs in queue messages; security validates input and restricts access; reliability preserves the run-relative window; maintainability names cleanup ownership.
* Trade-offs: Application-aware retention needs processing logic but matches the required time origin.
* Risks and mitigations: Early deletion violates availability; check the oldest PDF in a long run. Blob lifecycle is periodic and does not directly evaluate a Runs table record.

## Key Workflows

```mermaid
sequenceDiagram
    actor Author
    participant API
    participant Registry
    participant Dispatcher as Dispatcher within API
    participant Queue
    participant Worker
    participant PDFs
    Author->>API: Submit authenticated task
    API->>Registry: Persist discoverable work
    API-->>Author: Accepted task ID
    Dispatcher->>Registry: Find undispatched work
    Dispatcher->>Queue: Publish task reference
    Worker->>Queue: Receive reference
    Worker->>Registry: Claim ownership and started attempt
    Worker->>PDFs: Upload result
    Worker->>Registry: Commit success and PDF reference
    Worker->>Queue: Delete delivery
    Author->>API: Read status and download PDF
    API->>PDFs: Authorized result read
    API-->>Author: PDF
```

* Overview: Show the ordering required even when the author stops polling.
* Key components: API and dispatcher share hosting; workers execute independently.
* Relationships: Acknowledgment follows persistence; successful queue deletion follows the durable terminal outcome.
* Design decisions: Interrupted steps are recovered under existing registry invariants, not assumed to be one distributed transaction.
* NFR considerations: Scalability permits parallel claims; performance separates acknowledgment from rendering; security covers all author calls; reliability relies on replay-safe ownership; maintainability centralizes outcome state.
* Trade-offs: At-least-once delivery is simpler infrastructure but requires idempotent processing.
* Risks and mitigations: Crash between persistence and enqueue can strand work; stop the API at that boundary, resume without client traffic and verify reconciliation.

## Non-Functional Requirements Analysis

* Scalability: Approve fixed benchmark replicas and document a separate elastic profile only if needed.
* Performance: Select legal Consumption CPU/memory combinations; establish Chromium concurrency and warmup after measurement.
* Security: Complete ingress, endpoint access, identity roles, secret bootstrap/rotation and redaction decisions.
* Reliability: Retain restart recovery and the three-started-attempt limit; do not equate broker redelivery counts with attempts.
* Maintainability: Link operational details rather than duplicating them; version infrastructure and images alongside benchmark configuration.

## Risks and Mitigations

P1 findings can prevent processing, recovery or valid comparisons. P2 findings need decisions before repeatable deployment. These are missing specifications, not confirmed faults in a deployed system. Multi-region failover, private endpoints, Application Insights and separate staging are not mandatory additions for the approved MVP.

## Technology Stack Recommendations

Keep Container Apps, GPv2 Storage, Basic RBAC-only ACR, Key Vault and Log Analytics. Add services only when an approved execution or access requirement cannot be met by the current components.

## Next Steps

1. Add a compact runtime settings table and role/scope matrix to the existing proposal.
2. Name retention and reconciliation execution owners and link their reliability contracts.
3. Record outstanding networking, state, secret and credit approvals with owners.
4. Verify clean deployment, worker startup, recovery without HTTP traffic, long-run PDF retention and one/three-replica configuration. No runtime or deployment checks were performed in this review.

## References

* [Container Apps scaling and no-ingress startup](https://learn.microsoft.com/en-us/azure/container-apps/scale-app)
* [Managed identity configuration and scale rules](https://learn.microsoft.com/en-us/azure/container-apps/managed-identity)
* [Managed identity image pulls and ACR prerequisites](https://learn.microsoft.com/en-us/azure/container-apps/managed-identity-image-pull)
* [Container resources and immutable image version recommendations](https://learn.microsoft.com/en-us/azure/container-apps/containers)
* [Container Apps health probes](https://learn.microsoft.com/en-us/azure/container-apps/health-probes)
* [Blob lifecycle conditions and periodic execution](https://learn.microsoft.com/en-us/azure/storage/blobs/lifecycle-management-overview)