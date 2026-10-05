---
title: InvoiceToPdf Bootstrap Verification
description: Scaffold commands, version choices, checks, and deferred implementation work.
bootstrapped_at: 2026-10-05T08:47:22.6308228Z
starter_id: dotnet
starter_name: .NET (ASP.NET Core webapi)
project_name: invoice-to-pdf
language_family: dotnet
package_manager: dotnet
cwd_strategy: subdir-then-move
bootstrapper_confidence: verified
phase_3_status: ok
audit_command: dotnet list InvoiceToPdf.sln package --vulnerable --include-transitive
---

## Hand-off

Consumed from [tech-stack.md](../../foundation/tech-stack.md), with author confirmation to create initial projects and local orchestration only:

```yaml
starter_id: dotnet
package_manager: dotnet
project_name: invoice-to-pdf
hints:
  language_family: dotnet
  team_size: solo
  deployment_target: azure-container-apps
  ci_provider: github-actions
  ci_default_flow: auto-deploy-on-merge
  bootstrapper_confidence: verified
  path_taken: custom
  quality_override: false
  self_check_answers:
    typed: true
    from_official_starter: true
    conventions: true
    docs_current: true
    can_judge_agent: true
  has_auth: true
  has_payments: false
  has_realtime: false
  has_ai: false
  has_background_jobs: true
```

### Why this stack

ASP.NET Core webapi provides a typed, conventional API foundation for a solo author delivering a five-week, after-hours PDF-generation case study. Docker packages the API and rendering workers; Aspire AppHost defines local orchestration and deployment, with [Aspire deployment to Azure Container Apps](https://aspire.dev/deployment/azure/container-apps/) provisioning Azure resources and deploying containers without Terraform. Azure Storage Account provides Blob, Queue and Table services; Key Vault holds the author-token verifier. Author-token validation, durable task processing, bounded recovery and run-relative PDF retention require explicit implementation beyond the starter. GitHub Actions runs checks and auto-deploys on merge to main; verify subscription credit coverage before enabling paid deployment. Azure Container Apps is an author-approved exception to the starter registry's deployment target list. The starter passes all four quality criteria, and all five self-check statements were confirmed. Verified scaffolding confidence applies only to the base .NET starter, not the customized Aspire/ACA deployment; pin and validate Aspire versions before deployment. Payments, realtime UI and AI are out of scope.

## Pre-scaffold verification

| Signal      | Value    | Severity | Notes                                         |
| ----------- | -------- | -------- | --------------------------------------------- |
| npm package | Not run  | N/A      | .NET starter, not an npm CLI                  |
| GitHub repo | Not run  | N/A      | Registry documentation URL is Microsoft Learn |
| .NET SDK    | 10.0.401 | N/A      | Pinned in global.json                         |
| Aspire CLI  | 13.2.4   | N/A      | Existing global installation left unchanged   |
| Docker      | 29.7.2   | N/A      | Running Linux-container engine                |

## Scaffold log

- Base invocation: `dotnet new webapi -n InvoiceToPdf.Api -o .bootstrap-scaffold -f net10.0 --no-restore`; exit code 0
- The isolated API directory was moved to `src/InvoiceToPdf.Api`; no conflicting paths or `.scaffold` siblings
- Remaining projects were created with official `worker`, `console`, `xunit`, `aspire-apphost`, and `aspire-servicedefaults` templates; all scaffold commands exited 0
- Aspire templates were installed at 13.2.4; final AppHost SDK and Azure Storage hosting integration are pinned to 13.6.0
- Root solution: `dotnet new sln -n InvoiceToPdf --format sln`, with all seven projects added
- Existing `context/`, `docs/`, `.azure/`, planning artifacts, and Git history were preserved; only this new verification directory was added under `context/`
- No existing `.gitignore` required merging; new build-output and local-artifact exclusions were added
- Temporary scaffold directory no longer exists; sample weather code, worker loops, HTTP requests, and placeholder test were removed
- Separate Dockerfiles under the API, Worker, and Dispatcher projects each publish only their host and ServiceDefaults; the initial combined root Dockerfile was removed at the author's request

The initial Aspire 13.2.4 build reported MessagePack advisories. The final 13.6.0 dependency graph reports none. The existing global CLI bundle failed the newer DCP compatibility check; NuGet-restored orchestration tooling resolved startup without modifying that installation. `ASPIRE010` is intentionally suppressed for this supported configuration. The local HTTP launch profile explicitly allows unsecured transport; production transport settings were not configured.

Validation results:

- Solution and final AppHost builds succeeded; final AppHost build had no warnings or errors
- All three service images built successfully on Linux, with non-root runtime users
- Local AppHost started with Azurite; API, worker, and dispatcher processes were confirmed running
- API `/health` returned 200; development OpenAPI contained zero application routes
- Test-runner placeholder started successfully
- xUnit harness ran successfully and reported zero tests, with the expected no-tests warning
- VS Code reported no source diagnostics

No aggregates, domain events, persistence adapters, or application interfaces were invented. Architecture terminology and separate host responsibilities are preserved. Aggregate rules, financial calculations, authorization, transaction integrity, compliance, and business test coverage are not applicable to an empty scaffold and remain unverified implementation work.

Runtime caveat: after successful startup and API checks, Aspire logged a `ContainerExec` resource-watch timeout (`Polly.Timeout.TimeoutRejectedException`, one-minute timeout). The smoke run was stopped; sustained orchestration stability was not verified. Investigate this tooling behavior before running benchmarks.

## Post-scaffold audit

Command: `dotnet list InvoiceToPdf.sln package --vulnerable --include-transitive`.

Exit code 0. All seven projects reported no vulnerable packages in the configured advisory sources. Findings: 0 critical, 0 high, 0 moderate, 0 low; direct and transitive dependencies were included. This dependency audit is not a container-image or application security review.

## Hints recorded but not acted on

All hint values are retained verbatim in the hand-off above: `bootstrapper_confidence`, `quality_override`, `path_taken`, `self_check_answers`, `team_size`, `deployment_target`, `ci_provider`, `ci_default_flow`, and every `has_*` flag.

No cloud resources, CI/CD workflow, authentication, payments, realtime UI, AI, or background processing features were created. AppHost storage references and container targets are scaffold configuration, not implementations of the reliability invariants. No agent onboarding files were generated.

## Next steps

Use the [root run guide](../../../README.md) for build and local launch commands. Implement roadmap slices separately, adding behavioral tests with each feature. Validate Aspire deployment tooling and subscription credit coverage before preparing or running Azure deployment.
