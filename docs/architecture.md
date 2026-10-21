---
title: HtmlToPdf Architecture
description: Architecture.
ms.date: 2026-10-02
ms.topic: concept
---

## System Context

```mermaid
flowchart LR
    Author[Author test runner] -->|HTTPS and token| System
    subgraph System[HtmlToPdf boundary]
        Service[Restricted API and PDF processing]
    end
    Operator[Author as deployer] -->|Provision and operate| System
    Service -->|Sanitized evidence exported manually| Public[Public repository and case study]
    Reader[Reader] --> Public
```

## Component Architecture

```mermaid
flowchart LR
    API[API] --> Registry[(Tasks)]
    Dispatcher[Dispatcher within API] -->|Discover and reconcile| Registry
    Dispatcher --> Queue[(pdf-tasks)]
    Queue --> Worker[Worker and Chromium]
    Worker --> Registry
    API -->|Store accepted HTML| Inputs[(inputs)]
    Worker -->|Read HTML by task ID| Inputs
    Worker --> PDFs[(pdfs)]
    API -->|Authorized reads| PDFs
```
### Components

| Component                  | Responsibility                                                                                                       |
|----------------------------|----------------------------------------------------------------------------------------------------------------------|
|  API                       | Authenticates requests, stores submitted tasks, reports status, and authorizes PDF access. |
| Durable task registry      | Stores task state, processing attempts, worker ownership, PDF references, and per-task expiry. |
| Recoverable dispatcher     | Finds durable tasks awaiting dispatch and publishes them to the queue, repairing interrupted delivery.                |
| Task queue                 | Buffers work for workers and supports redelivery; the registry tracks logical tasks and processing attempts.           |
| Private HTML input storage | Keeps each accepted input available to workers across API restarts and processing retries.                             |
| Worker/local Chromium      | Claims tasks, loads submitted HTML, renders PDFs, uploads results, records outcomes, and deletes input after terminal state is durable. |
| PDF storage                | Stores generated PDFs with anonymous access disabled and retains each PDF for 7 days after the test ends.           |
| Public GitHub evidence     | Holds source code and sanitized benchmark evidence for the case study, separate from private runtime data.             |


## Deployment Architecture

```mermaid
flowchart LR
    Author[Author] -->|HTTPS| API
    subgraph Azure[Poland Central resource group]
        subgraph Environment[Container Apps - Consumption]
            API[API - HTTPS, scale to zero]
            Worker[Worker - queue scale, 0 to 1]
        end
        Storage[GPv2 - Blob Queue Tables]
        Support[ACR Log Analytics]
        API -->|Managed identity| Storage
        Worker -->|Managed identity| Storage
        Storage -->|Diagnostics| Logs[Log Analytics]
        Support -.- Environment
    end
```

### Resources

One new resource group groups the resources in `polandcentral` for lifecycle management. Single region, no failover commitment. If a required service or quota is unavailable in Poland Central, stop and reassess instead of falling back to another region.

### Compute

| Resource | Purpose | Essential settings |
| --- | --- | --- |
| Container Apps environment | Shared hosting boundary for the API and rendering workers. | Workload profiles; Consumption only |
| API Container App | Accepts tasks, reports status, serves PDFs, and dispatches durable work to the queue. | Linux `amd64`; external HTTPS ingress; scale to zero; managed identity |
| Worker Container App | Consumes queued tasks and renders PDFs using a local Chromium process. | Linux `amd64`; queue-based scaling from zero; maximum one replica; no ingress |

### Storage

| Resource | Purpose | Essential settings |
| --- | --- | --- |
| Storage account | Hosts PDF files, accepted HTML, queued work, and durable task records. | One GPv2 account; `Standard_LRS`; Hot blob tier |
| Blob container | Stores generated PDFs for authenticated download through the API. | `pdfs`; anonymous access disabled; 7 days after test end |
| Blob container | Stores accepted HTML until the task reaches a durable terminal state. | `inputs`; anonymous access disabled; terminal-state cleanup plus orphan cleanup |
| Storage queue | Delivers task references to workers for processing. | `pdf-tasks` |
| Task table | Persists task status, processing attempts, worker ownership, result references, and per-task expiry. | `Tasks` |

### Supporting services and access

| Resource | Purpose | Essential settings |
| --- | --- | --- |
| Container Registry | Stores the API and worker container images for deployment. | Basic; RBAC-only mode; admin account disabled |
| API managed identity | Authenticates the API to Azure services without connection-string credentials. | One user-assigned identity; API-specific permissions |
| Worker managed identity | Authenticates workers to Azure services independently of the API. | One user-assigned identity; worker-specific permissions |
| Log Analytics workspace | Collects application and platform logs for troubleshooting. | `PerGB2018`; 30-day retention |
| Azure Monitor diagnostic settings | Route Storage data-plane logs to Log Analytics. | Resource-scoped diagnostic settings |
| RBAC role assignments | Grant identities and deployers only the access their responsibilities require. | Scoped runtime data-plane and deployment roles |

The dev-test resource group has a €100 monthly cost budget with actual-cost notifications at 50%, 80%, and 100%. The amount uses the subscription billing currency. Budget alerts are not a hard spending cap.

Aspire provisions and deploys the AppHost model. GitHub Actions validates pull requests and deploys successful merges to `main` using OIDC. The first cloud deployment and federated identity setup are operator-run. See [dev-test deployment](../deployment/dev-test.md).

## API Authentication

API endpoints require a signed JWT bearer token by default. The API validates the token signature, issuer, audience, and expiration. The fallback authorization policy protects endpoints unless an endpoint explicitly opts out.