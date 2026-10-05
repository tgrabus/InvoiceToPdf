---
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
---

## Why this stack

ASP.NET Core webapi provides a typed, conventional API foundation for a solo author delivering a five-week, after-hours PDF-generation case study. Docker packages the API and rendering workers; Aspire AppHost defines local orchestration and deployment, with [Aspire deployment to Azure Container Apps](https://aspire.dev/deployment/azure/container-apps/) provisioning Azure resources and deploying containers without Terraform. Azure Storage Account provides Blob, Queue and Table services; Key Vault holds the author-token verifier. Author-token validation, durable task processing, bounded recovery and run-relative PDF retention require explicit implementation beyond the starter. GitHub Actions runs checks and auto-deploys on merge to main; verify subscription credit coverage before enabling paid deployment. Azure Container Apps is an author-approved exception to the starter registry's deployment target list. The starter passes all four quality criteria, and all five self-check statements were confirmed. Verified scaffolding confidence applies only to the base .NET starter, not the customized Aspire/ACA deployment; pin and validate Aspire versions before deployment. Payments, realtime UI and AI are out of scope.