# Technology Stack

## Architecture

The solution uses vertical slices architecture in `HtmlToPdf.Tasks/`. `HtmlToPdf.Renderer/` is a flat technical service, per `ADR-008-rendering-technical-module-html-only.md`.

### Modules and hosts

| Project                | Description                                                   |
| ---------------------- | ------------------------------------------------------------- |
| HtmlToPdf.Tasks        | ASP.NET Core host for the task API and background processing. |
| HtmlToPdf.Renderer     | HTML-to-PDF API with Chromium. |
| HtmlToPdf.AppHost      | Aspire orchestration for local development. |

### HtmlToPdf.Tasks module structure

| Module folder  | Responsibility                                                                     |
| -------------- | ---------------------------------------------------------------------------------- |
| Features       | Independent vertical slices for use cases and contracts. |
| Domain         | Shared task model and rules.                            |
| Infrastructure | External integrations and configuration. |
| Shared         | Reusable results, contracts, and helpers. |


## Tools and purpose

| Tool or technology                                | Purpose and status                                                                                                                                                                                                               |
| ------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| C# and .NET 10                                    | Language and runtime for all projects. |
| ASP.NET Core                                      | HTTP APIs and background processing. |
| .NET Aspire                                       | Local orchestration for the host, renderer, and storage emulator. |
| Azure Blob, Queue, and Table Storage              | Stores documents, queued tasks, and task records.                                                                                                                                               |
| Docker                                            | Builds the host and renderer container images. |
| Microsoft Playwright for .NET and Chromium        | Renders HTML to PDF in the renderer. |
| OpenTelemetry and Serilog                         | Telemetry and structured logging.                                                                                                                                   |
| xUnit v3, NSubstitute, Testcontainers, and PdfPig | Unit and integration testing.                                                                                               |
| NetArchTest                                       | Checks architecture rules. |
| Azure Container Apps and Container Registry       | Planned deployment target; not provisioned locally. |
| Managed identities and Log Analytics              | Planned cloud identity and logging; not provisioned.                                                                                                                                                |
| GitHub Actions                                    | Planned CI/CD provider; no workflow configured.                                                                                                                                                                    |

