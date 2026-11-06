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
    subgraph TasksHost[Tasks host - one deployable]
        API[API]
        Dispatcher[Dispatcher within API]
        Worker[Background worker]
    end
    API --> Registry[(Tasks)]
    Dispatcher -->|Discover and reconcile| Registry
    Dispatcher --> Queue[(pdf-tasks)]
    Queue --> Worker
    Worker -->|HTML over HTTP| Renderer[Renderer and Chromium]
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
| Worker                     | Claims tasks, loads submitted HTML, calls the renderer over HTTP (bounded transient retries), uploads results, records outcomes, and deletes input after terminal state is durable. |
| Renderer                   | Stateless, integration-free container (API plus local Chromium) that turns supplied HTML into a PDF. No storage, queue, identity or authentication configuration; worker authentication is deferred (temporary NFR-001 exception). See [runtime guide](s15-renderer-runtime.md). |
| PDF storage                | Stores generated PDFs with anonymous access disabled and retains each PDF for 7 days after the test ends.           |
| Public GitHub evidence     | Holds source code and sanitized benchmark evidence for the case study, separate from private runtime data.             |


## Deployment Architecture

```mermaid
flowchart LR
    Author[Author] -->|HTTPS| Tasks
    subgraph Azure[Poland Central resource group]
        subgraph Environment[Container Apps - Consumption]
            Tasks[Tasks - API and background worker]
            Renderer[Renderer and Chromium - internal HTTP]
        end
        Storage[GPv2 - Blob Queue Tables]
        Support[ACR Log Analytics]
        Tasks -->|Managed identity| Storage
        Tasks -->|HTML over HTTP| Renderer
        Storage -->|Diagnostics| Logs[Log Analytics]
        Support -.- Environment
    end
```

### Resources

One new resource group groups the resources in `polandcentral` for lifecycle management. Single region, no failover commitment. If a required service or quota is unavailable in Poland Central, stop and reassess instead of falling back to another region.

### Compute

| Resource | Purpose | Essential settings |
| --- | --- | --- |
| Container Apps environment | Shared hosting boundary for the Tasks host and renderer. | Workload profiles; Consumption only |
| Tasks Container App (target, not provisioned) | Hosts API and background worker together: accepts tasks, reports status, serves PDFs, dispatches and consumes queued work, calls the renderer, and records outcomes. | Linux `amd64`; external HTTPS ingress; managed identity; shared replica lifecycle; HTTP and queue scaling must both be configured before enabling scale to zero |
| Renderer Container App (target, not provisioned) | Converts HTML to PDF with local Chromium (sandbox disabled). Disposable Dynamic Sessions are future scope. | Linux `amd64`; internal ingress only; no storage identity or credentials |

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
| Container Registry | Stores the Tasks and renderer container images for deployment. | Basic; RBAC-only mode; admin account disabled |
| Tasks managed identity | Authenticates the combined API and worker host to Azure services without connection-string credentials. | One user-assigned identity; permissions required by both API and worker |
| Log Analytics workspace | Collects application and platform logs for troubleshooting. | `PerGB2018`; 30-day retention |
| Azure Monitor diagnostic settings | Route Storage data-plane logs to Log Analytics. | Resource-scoped diagnostic settings |
| RBAC role assignments | Grant identities and deployers only the access their responsibilities require. | Scoped runtime data-plane and deployment roles |

## API Authentication

API endpoints require a signed JWT bearer token by default. The API validates the token signature, issuer, audience, and expiration. The fallback authorization policy protects endpoints unless an endpoint explicitly opts out.
