# Technology Stack

## Tools and purpose

| Tool or technology | Purpose and status |
| --- | --- |
| C# and .NET | Language and runtime for the API, background worker, and supporting projects. |
| ASP.NET Core Web API | API host scaffold for the planned task-submission, status, and PDF-download endpoints; those application endpoints are not implemented yet. |
| .NET Worker Service | Background worker scaffold; task consumption and PDF rendering are not implemented yet. |
| .NET Aspire | Composes the API and worker for local development and runs the Azure Storage emulator. It is not currently configured to provision or deploy Azure Container Apps. |
| Azure Storage emulator | Provides Blob, Queue, and Table services for local development. Production Azure Storage is the documented deployment target, not provisioned by the current AppHost. |
| Docker | Builds container images for the API and worker. |
| Microsoft Playwright for .NET and Chromium | Selected in [ADR-001](./decisions/ADR-001-pdf-browser-library.md), but the dependency and browser provisioning are not configured yet; intended for browser-based PDF rendering in the worker. |
| OpenTelemetry | Provides ASP.NET Core, HTTP, and runtime instrumentation with OTLP export through shared service defaults. |
| xUnit | Test framework; architecture checks are present, while the application test project remains scaffolded. |
| Azure Container Apps and Container Registry | Target deployment in the [architecture](./architecture/architecture.md) to host the API and worker containers and store their images; not provisioned. |
| Azure Storage Account | Target deployment for storing generated PDFs and accepted inputs, buffering tasks, and persisting task records; not provisioned. |
| Managed identities and Log Analytics | Target architecture for authenticating workloads to Azure services and collecting operational logs; not provisioned. |
| GitHub Actions | Intended CI/CD provider and target merge flow. No workflow is currently configured, so CI checks and automatic deployment are not implemented. The repository is intended to hold source code and sanitized benchmark evidence. |