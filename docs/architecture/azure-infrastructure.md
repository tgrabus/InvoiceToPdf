---
title: InvoiceToPdf Azure Infrastructure
description: Proposed Azure resources, essential settings, and outstanding approvals.
ms.date: 2026-10-02
ms.topic: concept
status: "Proposed, not deployment approval."
---

## Infrastructure

```mermaid
flowchart LR
 Author["Author"] -->|HTTPS| API

 subgraph Azure["Azure / West Europe"]
  subgraph Apps["Container Apps / Consumption"]
    API["API"]
    Worker["Workers"]
  end
  Storage["Storage / Blob, Queue, Tables"]
  Support["Supporting services<br/>ACR / Key Vault / Log Analytics"]

  API <--> Storage
  Storage <--> Worker
  Support -.- Apps
 end

 classDef neutral fill:#ffffff,stroke:#a8b3bf,color:#384655
 class Author,Support neutral
 style Azure fill:#f7f9fc,stroke:#c6d2df,color:#384655
 style Apps fill:#ffffff,stroke:#91b9e3,color:#123454
```

## Resources

One new resource group groups the resources in `westeurope` for lifecycle management.
Single region, no failover commitment.

### Compute

| Resource | Purpose | Essential settings |
| --- | --- | --- |
| Container Apps environment | Shared hosting boundary for the API and rendering workers. | Workload profiles; Consumption only |
| API Container App | Accepts tasks, reports status, serves PDFs, and dispatches durable work to the queue. | Linux `amd64`; single-revision mode; recoverable dispatcher |
| Worker Container App | Consumes queued tasks and renders PDFs using a local Chromium process. | Linux `amd64`; single-revision mode; no ingress |

### Storage

| Resource | Purpose | Essential settings |
| --- | --- | --- |
| Storage account | Hosts PDF files, queued work, and durable task and run records. | One GPv2 account; `Standard_LRS`; Hot blob tier |
| Blob container | Stores generated PDFs for authenticated download through the API. | `pdfs`; anonymous access disabled |
| Storage queue | Delivers task references to workers for processing. | `pdf-tasks` |
| Task table | Persists task status, processing attempts, worker ownership, and result references. | `Tasks` |
| Run table | Persists batch metadata and completion state used for run-relative PDF retention. | `Runs` |

### Supporting services and access

| Resource | Purpose | Essential settings |
| --- | --- | --- |
| Container Registry | Stores the API and worker container images for deployment. | Basic; RBAC-only mode; admin account disabled |
| API managed identity | Authenticates the API to Azure services without connection-string credentials. | One user-assigned identity; API-specific permissions |
| Worker managed identity | Authenticates workers to Azure services independently of the API. | One user-assigned identity; worker-specific permissions |
| Key Vault | Stores the API token verifier outside application configuration and Terraform state. | Standard; RBAC; 90-day soft delete; purge protection |
| Log Analytics workspace | Collects application and platform logs for troubleshooting. | `PerGB2018`; 30-day retention |
| Azure Monitor diagnostic settings | Route selected resource logs and metrics to monitoring destinations. | Resource-scoped diagnostic settings |
| RBAC role assignments | Grant identities and deployers only the access their responsibilities require. | Scoped runtime data-plane and deployment roles |