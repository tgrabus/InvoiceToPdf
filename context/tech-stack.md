# Technology Stack

## Architecture

### Hosts

| Project            | Description                                 | Architecture style                                                                                                              |
| ------------------ | ------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------- |
| HtmlToPdf.Tasks    | API and background processing.              | Vertical slices ([ADR-005](adr/ADR-005-tasks-vertical-slices.md), [ADR-007](adr/ADR-007-use-case-pipeline-and-error-contract.md)) |
| HtmlToPdf.Renderer | Technical API with Chromium.                | Plain minimal web API ([ADR-009](adr/ADR-009-renderer-minimal-service.md))                                                      |
| HtmlToPdf.AppHost  | Aspire orchestration for local development. | None; local orchestration only                                                                                                  |

## Tools and purpose

| Tool or technology                    | Purpose and status                                                |
| ------------------------------------- | ----------------------------------------------------------------- |
| C# and .NET 10                        | Language and runtime for all projects.                            |
| ASP.NET Core                          | HTTP APIs and background processing.                              |
| .NET Aspire                           | Local orchestration for the host, renderer, and storage emulator. |
| Azure Storage (Blob, Queue, Table)    | Document store, task queue, and task registry. Implements ADR-003 with streamed block blob uploads committed only on success. |
| xUnit v3, NSubstitute, Testcontainers | Unit and integration testing.                                     |
| GitHub Actions                        | CI/CD provider; no workflow configured.                           |
