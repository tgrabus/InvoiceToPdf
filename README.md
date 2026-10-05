---
title: InvoiceToPdf
description: Initial .NET and Aspire solution scaffold and local development commands.
---

## Scope

.NET 10 and Aspire 13.6.0 scaffold based on the [solution architecture](docs/architecture/solution-architecture.md) and [tech stack](context/foundation/tech-stack.md). No invoice-processing features are implemented.

## Projects

- `InvoiceToPdf.Api`: empty ASP.NET Core API with OpenAPI and development-only health endpoints
- `InvoiceToPdf.Worker`: idle rendering-worker host
- `InvoiceToPdf.Dispatcher`: idle recoverable-dispatcher host
- `InvoiceToPdf.TestRunner`: author CLI placeholder, separate from the services
- `InvoiceToPdf.AppHost`: local orchestration and Azurite Blob, Queue, and Table endpoints
- `InvoiceToPdf.ServiceDefaults`: standard Aspire telemetry, health checks, and service discovery
- `InvoiceToPdf.Tests`: xUnit project with no tests yet

All projects are under `src/` and registered in `InvoiceToPdf.sln`.

## Local Development

Prerequisites: .NET SDK 10.0.401 (or a later patch in the same feature band) and a running Linux-container Docker engine.

```powershell
dotnet build InvoiceToPdf.sln
dotnet run --project src/InvoiceToPdf.AppHost --launch-profile http
```

Dashboard: <http://localhost:15110>. The startup output includes its login URL. The HTTP profile permits unsecured transport only for local development; the default HTTPS profile requires a trusted .NET development certificate.

The API exposes `/health`, `/alive`, and `/openapi/v1.json` in Development. Worker and dispatcher hosts start but process nothing. Azurite uses a local persistent Docker volume; no Azure subscription is needed. Storage references supply connection information but do not implement clients, tables, queues, or PDF containers.

AppHost uses NuGet-restored orchestration dependencies, not the globally installed Aspire CLI bundle. CLI-bundle-only features and Azure deployment remain deferred.

During the bootstrap smoke run, Aspire logged a DCP resource-watch timeout after startup. API health and host startup were verified; sustained orchestration stability needs follow-up before benchmarks.

```powershell
dotnet run --project src/InvoiceToPdf.TestRunner
dotnet test src/InvoiceToPdf.Tests/InvoiceToPdf.Tests.csproj
```

The test command currently discovers zero tests. There are no placeholder passing tests.

## Containers

Each service has its own Dockerfile. Use the repository root as the build context for the shared build settings and ServiceDefaults project:

```powershell
docker build -f src/InvoiceToPdf.Api/Dockerfile -t invoicetopdf-api:scaffold .
docker build -f src/InvoiceToPdf.Worker/Dockerfile -t invoicetopdf-worker:scaffold .
docker build -f src/InvoiceToPdf.Dispatcher/Dockerfile -t invoicetopdf-dispatcher:scaffold .
```

The images run as non-root and package only the empty hosts. Chromium, invoice templates, fonts, production probes, authentication, durable processing, retention, benchmarks, Key Vault integration, Azure deployment, and CI/CD are not implemented.

## Verification

Bootstrap checks and tooling decisions are recorded in the [verification log](context/changes/bootstrap-verification/verification.md).
