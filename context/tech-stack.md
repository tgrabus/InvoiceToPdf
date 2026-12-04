# Technology Stack

## Architecture

### Hosts

| Project            | Description                                                 |
| ------------------ | ----------------------------------------------------------- |
| HtmlToPdf.Tasks    | API and background processing. Vertical slice architecture. |
| HtmlToPdf.Renderer | Technical API with Chromium.                                |
| HtmlToPdf.AppHost  | Aspire orchestration for local development.                 |

## Tools and purpose

| Tool or technology                    | Purpose and status                                                |
| ------------------------------------- | ----------------------------------------------------------------- |
| C# and .NET 10                        | Language and runtime for all projects.                            |
| ASP.NET Core                          | HTTP APIs and background processing.                              |
| .NET Aspire                           | Local orchestration for the host, renderer, and storage emulator. |
| xUnit v3, NSubstitute, Testcontainers | Unit and integration testing.                                     |
| GitHub Actions                        | CI/CD provider; no workflow configured.                           |
