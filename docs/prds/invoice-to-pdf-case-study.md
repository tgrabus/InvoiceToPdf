<!-- markdownlint-disable-file -->
<!-- markdown-table-prettify-ignore-start -->
# InvoiceToPdf - Product Requirements Document (PRD)

Version 0.11 | Status Reviewed | Owner: author | Team: author | Target: five-week after-hours MVP | Lifecycle: greenfield

Product decisions are synchronized with the [Product PRD](../../context/foundation/prd.md) and [Shape notes](../../context/foundation/shape-notes.md). Review confirms product scope, not completion of implementation, benchmarks, credit verification or publication checks. Technical preferences below remain planning inputs.

## Progress Tracker

| Phase | Done | Gaps | Updated |
|-------|------|------|---------|
| Context | Yes | None | 2026-09-30 |
| Problem & Users | Yes | Audience response not yet measured | 2026-09-30 |
| Scope | Yes | None | 2026-10-02 |
| Requirements | Reviewed | Three performance decisions deliberately deferred until after baseline | 2026-10-02 |
| Metrics & Risks | Reviewed | Baseline and measurements pending; shared-credit availability unverified | 2026-10-02 |
| Operationalization | Planned | Azure credit coverage, service selection and operational procedures | 2026-10-02 |
| Finalization | Yes | Product scope accepted; baseline decisions and delivery checks remain pending | 2026-10-02 |

Deferred product decisions: 3 | Technical planning and credit verification remain open | Rollout dates TBD

## 1. Executive Summary

### Context

InvoiceToPdf is an educational architecture case study for software architects evaluating scalable PDF generation with Chromium. A new, publicly inspectable application and deployment scripts will back the written trade-off analysis and reproducible measurements. Previous client work is historical context only; no client code, templates, or data will be reused.

### Core Opportunity

Published evidence can help architects assess the approach and the author's implementation capability, then decide whether to inquire about a similar deployment. Demand for a service or SaaS product is not assumed.

### Goals

| Goal ID | Statement | Type | Baseline | Target | Timeframe | Priority |
|---------|-----------|------|----------|--------|-----------|----------|
| G-001 | Demonstrate completion of a roughly 15,000-PDF monthly batch with an explicit deadline and declared instance count | Technical | Measure single-instance baseline first | Deadline and capacity target set after baseline, before assessing final benchmarks | MVP, five weeks | Must-have |
| G-002 | Publish reproducible, honest performance and cost evidence for both invoice profiles at one and three instances | Evidence | No new solution measurements | Three eligible runs per profile/instance configuration, raw measurements, methodology, costs, and incident runs published | MVP | Must-have |
| G-003 | Publish working code, repeatable author-run deployment, and architectural trade-offs | Credibility | No public implementation | Public repository and case study linked and inspectable | MVP | Must-have |
| G-004 | Detect interest in implementation work from the author's architect/developer network | Discovery | No measured response | At least 2 direct requests to discuss implementing a similar solution | Three months from case study publication | Should-have |

## 2. Problem Definition

### Current Situation

An architect assessing high-volume PDF generation cannot judge scalability or cost from a diagram or a historical throughput claim alone. The author's previous synchronous, containerized Chromium deployment is a useful reference, but its reported approximately 15,000-16,000 invoices per hour is not a target or a benchmark for this new implementation.

### Problem Statement

The audience needs working code, deployable infrastructure, explicit trade-offs, and repeatable batch measurements that distinguish successful runs from failures and recovery incidents.

### Root Causes

* Browser-backed rendering uses significant resources and has scaling constraints.
* Claims about throughput can hide submission time, failed documents, instance count, and test conditions.
* A short batch cannot establish a sustained hourly maximum or regional resilience.

### Impact of Inaction

Without evidence, the author cannot make a credible technical case or learn whether the network wants help implementing this approach.

## 3. Users & Personas

| Persona | Goals | Pain Points | Impact |
|---------|-------|-------------|--------|
| Software Architect (primary reader) | Assess scalable PDF architecture and a potential implementation partner | Unverifiable speed claims and missing failure/cost data | Can inspect code, methodology, results, and limitations |
| Author (operator and publisher) | Run controlled tests, inspect output, and publish evidence | Manual correlation and hidden task failures | Can trace accepted work through terminal outcomes and report it |

## 4. Scope

### In Scope

* Online, author-only API accepting one synthetic invoice PDF task per request; the author selects an invoice variant and a positive invoice count in an external test tool, then starts near-simultaneous separate requests with one action.
* Two fixed synthetic profiles: a short single-page invoice and a longer multi-page invoice.
* Durable, shared task state; identifier-based status lookup, recovery and terminal outcomes; one-day availability of generated PDFs after a run ends.
* Three eligible, separate one- and three-instance benchmark runs per profile, including batch time, rendering times, success/failure counts, declared instance count, cost, and incident disclosure.
* Public case study, raw measurements, architecture trade-offs, new source code, deployment scripts, and author-run setup instructions.

### Out of Scope

* Visitor-run API or demo, authentication/roles for the public case study, browser panel, live charts, and test cancellation.
* Automatic publication dashboard and independent third-party deployment verification.
* Regional failover guarantee, actual per-instance activity measurement, per-task queue wait measurement, and full visual inspection of every PDF.
* Implementation or benchmark comparison of a synchronous generator; historical experience may be discussed as context only.
* SaaS offering or unlimited retry of unrenderable documents.

### Assumptions and Constraints

* Five weeks of after-hours work; no hard calendar deadline is set.
* Around EUR 100 per billing month is estimated project headroom from shared Azure credits, not a hard project-usage cap. The author may free credits by reducing other resource usage; if insufficient credits remain, postpone further runs until capacity is available or the next credit refresh.
* Inputs and published artifacts use newly created synthetic material only.
* The API has no fixed batch-size cap; the author bears the cost risk of mistakenly submitted tests.
* Azure is the default hosting choice. The author reports an MSDN/Visual Studio subscriber credit offer starting around EUR 130 per month and says usage stops when credits run out; other resources on the subscription consume some credits, leaving an estimated EUR 100 per month for this project. The exact subscription tier, credited amount, other resource consumption and billing coverage have not been independently verified. The reported subscription-level credit cutoff must be checked before paid deployment; it does not reserve EUR 100 for the project. Queue, shared registry, Azure services, token verification, and infrastructure tooling remain technology decisions. Terraform and Azure Blob Storage are candidates, not commitments. Do not switch providers without author approval.

## 5. Product Overview

### Value Proposition

A credible, inspectable answer to how a Chromium-backed invoice generator handles a finite queued batch, its costs, its scaling behavior through three instances, and its failure modes.

### UX / UI

The author selects an invoice variant and a positive invoice count in the test tool. One author action starts the series; the tool sends a separate API request for each PDF, not a single batch request. The author polls task identifiers, inspects sample PDFs, and assembles results manually. Readers use a public written case study and repository. No browser-based generator interface is required in MVP.

### US-01: Author selects an invoice, sets its count and starts a run

* **Given** the author has authorized access and two fixed synthetic invoice variants: single-page and multi-page.
* **When** the author selects an invoice variant, sets a positive invoice count in the test tool and starts a separate request for each PDF.
* **Then** every accepted task has an ID through which the author reads its status and result; each task ends with one PDF or an explicit error.

#### Acceptance Criteria

* Acceptance is not successful PDF generation.
* The author reconciles submitted requests with accepted, succeeded and failed task IDs.
* A successful run has exactly one PDF per invoice, available for 24 hours after the run completes.
* Incomplete and incident runs are published separately with reasons for exclusion from typical-performance means.
* One author action starts the series in the test tool, not a single batch request to the API.

### Business Logic

Each accepted task ends with one PDF or an explicit error, recovering after interruption with at most three started processing attempts by default; downtime itself consumes no attempt.

Resume count is reported separately from the processing-attempt limit. Only complete incident-free runs on supported inputs qualify for typical-performance means; a recovery incident excludes a run even when it eventually produces every PDF.

## 6. Functional Requirements

| FR ID | Title | Description | Goals | Personas | Priority | Acceptance | Notes |
|-------|-------|-------------|-------|----------|----------|------------|-------|
| FR-001 | Select profile | Author selects either fixed synthetic single-page or multi-page invoice without editing data | G-002 | Author | Must-have | Both profiles generate inspectable PDFs; samples from both are visually checked | Choose and report a sample per run, covering both profiles across runs, with no fixed minimum; quality claims apply only to checked files |
| FR-002 | Submit work | Author selects an invoice variant and a positive invoice count in the test tool; one action starts near-simultaneous separate requests, each accepting one PDF task and returning a unique task ID | G-001 | Author | Must-have | Every accepted request has an ID and later reaches a terminal result; no single-request batch API or fixed series cap | Numeric acceptance-time target and measurement conditions set after baseline, before final benchmarks |
| FR-003 | Correlate results | Each accepted task links to its test run and eventual PDF or explicit error | G-001, G-002 | Author | Must-have | Report reconciles accepted, completed, and failed task IDs; a successful run has one PDF per invoice | Acceptance is not success |
| FR-004 | Read status | API returns pending/processing/succeeded/failed state, result or error, and resume count by task ID | G-001, G-002 | Author | Must-have | Polling distinguishes unfinished from terminal tasks; zero resumes means no interruption | Token required for status and PDF access |
| FR-005 | Persist and recover | Shared durable registry preserves task status across instances and restart; interrupted work resumes after service returns | G-001 | Author | Must-have | Restart test shows no accepted task lost; downtime alone consumes no processing attempt; resume count reflects recovery | Three started processing attempts maximum by default |
| FR-006 | Terminate failures | Unrenderable tasks and tasks exhausting three started processing attempts by default reach explicit failure | G-002 | Author | Must-have | Unsupported input or three unsuccessful started attempts ends in reported failure without indefinite retries; downtime consumes no attempt | Failed runs excluded from typical mean |
| FR-007 | Inspect PDFs | Successful PDFs are downloadable by the author for one day after the run completes | G-002 | Author | Must-have | Download works within the retention window; later PDF retention is not required | Reports outlive PDFs |
| FR-008 | Record raw results | Capture per-task render start/end and resume count; capture run start/end, accepted/success/failure counts, profile, declared instance count, configuration, submission rate and conditions | G-002 | Author | Must-have | Individual run record supports recomputing batch duration and average completions per declared instance | No per-task queue-wait metric or sustained-arrival QPS target |
| FR-009 | Compare runs | Author performs three eligible complete incident-free runs per profile and instance count and publishes individual results, their mean, and time/cost for same-sized one- and three-instance series | G-001, G-002 | Author, Software Architect | Must-have | Three eligible results per configuration; incident and incomplete runs published separately with exclusion reasons; no incomplete run has a completed-batch duration | If shared credits are insufficient, free capacity or continue after the next credit refresh; do not publish incomplete comparison as final |
| FR-010 | Publish evidence | Public case study links methodology, configuration, raw results, trade-offs, limitations, preview PDFs, and public repository with fresh code and deployment instructions | G-002, G-003 | Software Architect | Must-have | Reader can inspect artifacts without login and identify how author deployed and measured the system | No visitor API access |
| FR-011 | Deploy repeatably | Author can provision and deploy the complete solution online with documented steps and scripts | G-003 | Author | Must-have | Author repeats deployment from a clean environment and reaches a working restricted API | Third-party reproduction not a gate |

## 7. Non-Functional Requirements

| NFR ID | Category | Requirement | Metric/Target | Priority | Validation | Notes |
|--------|----------|-------------|---------------|----------|------------|-------|
| NFR-001 | Reliability | Every accepted task eventually reaches one explicit terminal result after service resumes, with three started processing attempts by default | Zero lost accepted tasks in restart test; no more than three started attempts per task | Must-have | Interrupt worker, restore service, reconcile IDs and outcomes | Downtime itself does not consume an attempt; no regional availability promise |
| NFR-002 | Security | Require an author-held token on deployed generation, status and PDF access APIs | Requests with missing or invalid token rejected; valid token works over HTTPS | Must-have | Test valid, invalid and absent tokens for all protected endpoints | Keep token out of public code, reports and logs |
| NFR-003 | Privacy | Use synthetic invoices and original implementation artifacts; exclude client materials and secrets from publication | Zero client-derived data/code and credentials in public artifacts | Must-have | Review public repository and sample reports before release | Historical experience may be anonymized |
| NFR-004 | Performance | Measure finite-batch completion including submission, separately from per-PDF render duration; record submission rate and conditions per test | Numeric acceptance-time target, batch deadline/capacity target and render stability criterion set after baseline, before final benchmarks | Must-have | Baseline, repeated runs by profile and instance count; agreed acknowledgement measurement conditions and render-stability assessment method | No sustained-arrival QPS target; do not claim sustained maximum from short run |
| NFR-005 | Data retention | Make PDFs available for one day after run completion; retain published reports/configuration/raw measurements long term | PDF access for 24 hours after run completion; published evidence remains available after PDF expiry | Must-have | Retrieve PDF during window and review report after expiry | Storage policy implementation TBD |
| NFR-006 | Observability | Surface task failures, resumed tasks and run completeness | For each run: expected/accepted/succeeded/failed totals and per-task resume count | Must-have | Reconcile test-tool requests with registry and report | Infrastructure metrics collected manually |
| NFR-007 | Reproducibility | Document environment, configuration, test method, inputs and individual measurements | Author can rerun both profiles on one and three instances using published steps | Must-have | Repeat author-run deployment and test | No independent deployment test |
| NFR-008 | Cost | Plan project runs against available shared Azure credits without treating estimated EUR 100 headroom as a hard cap | Confirm reported credit-exhaustion stop before paid deployment; check remaining credits and other resource usage before each run; report project usage including credited consumption | Must-have | Verify subscription offer and charge coverage, compare projected run cost with available credits, then review actual usage | Other resources consume credits concurrently; delay or free capacity if insufficient; no project-specific EUR 100 cutoff is required |

## 8. Data & Analytics

### Inputs and Outputs

Inputs are fixed synthetic invoice profiles and test configuration (run ID, invoice variant and positive invoice count selected in the test tool, declared instance count). Outputs are task IDs, states, PDFs or errors, timestamps, resume counts, published raw results and costs. The public report retains measurements after generated PDFs expire. Each run records submission rate and conditions; there is no sustained-arrival QPS target.

### Instrumentation Plan

| Event | Trigger | Payload | Purpose | Owner |
|-------|---------|---------|---------|-------|
| Task accepted | API accepts one request | Task ID, run ID, profile | Reconcile requested work | Author |
| Render started/ended | Worker starts/completes generation | Task ID, timestamps, outcome, resume count | Measure render duration and detect recovery | Author |
| Run started/ended | First request sent/all tasks terminal | Run ID, timestamps, counts, instance count, configuration, submission rate and conditions | Calculate complete-run duration and classify failures | Author/test tool |

### Metrics & Success Criteria

| Metric | Type | Baseline | Target | Window | Source |
|--------|------|----------|--------|--------|--------|
| Complete-batch duration for roughly 15,000 PDFs | Outcome | Establish single-instance result | Deadline and resulting capacity target set after baseline, before assessing final benchmarks | First request sent to last PDF ready; complete runs only | Test tool and task registry |
| Average completions per declared instance | Diagnostic | Establish single-instance rate | Report measured value, not guaranteed scale-out | Completed PDFs / series duration / declared instance count | Run report |
| Task acknowledgement time | Diagnostic | Establish baseline under recorded submission conditions | Numeric target and measurement conditions set after baseline, before final benchmarks | One request to acknowledgement of its accepted task; conditions agreed after baseline | Test tool |
| Rendering time by profile | Diagnostic | Establish separately | Numeric stability criterion and assessment method for both profiles set after baseline, before final benchmarks | Individual render start to end | Worker measurements |
| Run completeness and incidents | Guardrail | New implementation | Zero missing PDFs in an eligible complete run; disclose all failures/recoveries separately | Every run | Task registry and report |
| Comparable run cost | Decision input | Measure after deployment | Publish observed one- and three-instance cost for equal series, including credited usage | Each configuration and billing month | Infrastructure billing/manual observations |
| Qualified implementation inquiries | Discovery | Unknown | At least 2 direct requests to discuss implementing a similar solution | Three months from case study publication | Author log |

Technical questions, comments and general feedback do not count as qualified implementation inquiries unless they explicitly request a discussion about implementation. The author records qualifying requests during the three-month window and reviews the total at its end. This post-publication assessment is separate from MVP delivery acceptance.

Do not infer a sustained hourly maximum, linear scaling above three instances, or regional resilience from these tests. The historical synchronous throughput is a reference, not a target.

Choose and report the visual-review sample for each run, covering both profiles across their respective runs without a fixed minimum. Quality claims apply only to checked files. A recovered run remains excluded from typical-performance means even if it eventually produces every PDF.

## 9. Dependencies

| Dependency | Type | Criticality | Owner | Risk | Mitigation |
|------------|------|-------------|-------|------|------------|
| Azure subscription, credits and billing access | External | High | Author | Other resources consume part of the roughly EUR 130 monthly credits; remaining headroom varies | Verify offer, credit-exhaustion stop and billing coverage before paid deployment; check remaining credits before runs |
| Durable shared task registry and recovery mechanism | Technical | High | Author | Restart loses or duplicates work | Verify task reconciliation during interruption test |
| External request generator and result collector | Technical | High | Author | Submission overhead skews comparisons | Record first send and full run conditions |
| Public hosting for code, reports, and case study | Publication | Medium | Author | Readers cannot inspect evidence | Check public links before release |

## 10. Risks & Mitigations

| Risk ID | Description | Severity | Likelihood | Mitigation | Owner | Status |
|---------|-------------|----------|------------|------------|-------|--------|
| R-001 | Unexpected project or other-resource consumption depletes shared Azure credits and interrupts runs or other workloads | High | Unknown | Verify credit-exhaustion behavior and charge coverage; review shared balance and projected run cost, free credits or postpone tests if needed | Author | Open, offer verification TBD |
| R-002 | Recovery incident is mistaken for typical throughput | High | Unknown | Publish incident runs separately and record exclusion reasons | Author | Planned |
| R-003 | Sample visual review misses malformed PDFs | Medium | Unknown | Choose and report sample size per run, covering both profiles across runs without a fixed minimum; limit quality claims to checked files | Author | Planned |
| R-004 | Five after-hours weeks prove insufficient | Medium | Unknown | Prioritize must-haves; exclude synchronous comparison and public demo from MVP | Author | Open |
| R-005 | Historical client material leaks into public assets | High | Unknown | Create new synthetic assets and review repository before release | Author | Planned |

## 11. Privacy, Security & Compliance

Invoice data is synthetic and non-sensitive by design; historical production experience must be anonymized. The public case study and repository need no reader login, while generation, task lookup and generated PDF access require an author-held token. Do not publish tokens, client-derived code, templates, data, or private operational details. Applicable legal/compliance obligations beyond this boundary have not been identified.

## 12. Operational Considerations

| Aspect | Requirement | Notes |
|--------|-------------|-------|
| Deployment | Repeatable author-run provisioning and deployment of an online generator on Azure by default | Azure service selection and tooling TBD |
| Rollback | Restore a working deployment without losing accepted task state | Procedure TBD |
| Monitoring | Inspect task results and infrastructure manually during/after runs | No live dashboard in MVP |
| Alerting | Detect failed tasks in reports; operational alert thresholds TBD | No notification requirement established |
| Support | Author operates tests and handles inquiries | Single-operator MVP |
| Capacity planning | Size finite monthly batch after baseline, checking one vs three instances | Set deadline/capacity, acceptance-time target and render-stability criterion before final benchmarks; no sustained-arrival QPS target or SLO |
| Spending | Check shared Azure credit balance, other resources' consumption and projected project usage before each test | Free credits if feasible or wait for next credit refresh when insufficient; report cost even when paid from credits |

## 13. Rollout & Launch Plan

| Phase | Date | Gate Criteria | Owner |
|-------|------|---------------|-------|
| Baseline and thresholds | Within five-week MVP; date TBD | Measure single-instance baseline, then agree batch deadline/capacity, numeric acceptance-time target and measurement conditions, and render-stability criterion/method for both profiles before final benchmarks; token access and three-attempt default specified; Azure credit-exhaustion behavior verified before paid deployment | Author |
| Implementation and validation | Within five-week MVP; date TBD | API, persistence, recovery, author access, two profiles, and repeatable deployment verified | Author |
| Benchmark and publication | Within five-week MVP if credits permit; otherwise continue after freeing capacity or next refresh | Three eligible runs per profile/instance configuration, failures, raw data, costs including credited usage, original code and case study published | Author |
| Audience follow-up | Three months from case study publication | Share with existing network, count direct requests to discuss implementation and compare the total with the target of at least 2; use the result to consider a public demo, not to commit to building one | Author |

## 14. Open Questions

Three product decisions are deliberately deferred until after baseline, not unresolved scope. Technical selection and credit verification remain separate planning and pre-deployment gates. Resolved rows retain the decision history.

| Q ID | Question | Owner | Deadline | Status |
|------|----------|-------|----------|--------|
| Q-001 | What deadline and resulting capacity target should the roughly 15,000-PDF batch meet? | Author | After baseline, before assessing final benchmarks | Deliberately deferred product decision |
| Q-002 | How much shared Azure credit is expected to be available for the project? Around EUR 100 per month, not a hard project cap | Author | Revised 2026-09-30 | Resolved; offer verification in Q-008 |
| Q-003 | Is the synchronous limited-concurrency comparison required for MVP? No implementation or test in MVP | Author | Answered 2026-09-30 | Resolved |
| Q-004 | How will author-only API access be enforced, and what processing-attempt limit is appropriate? Token required; three started attempts by default | Author | Answered 2026-09-30 | Resolved; token verification design TBD |
| Q-005 | How many direct requests to discuss implementation within three months from publication constitute sufficient interest? At least 2 | Author | Answered 2026-10-01 | Resolved |
| Q-006 | Which deployment, registry, queue, and PDF storage options meet recovery, cost, and retention needs? | Author | Before implementation | Open |
| Q-007 | What if shared credits are insufficient for all eligible runs? Free credits from other resource usage if feasible or continue after the next refresh | Author | Revised 2026-09-30 | Resolved |
| Q-008 | Author reports an MSDN/Visual Studio subscriber offer with credits starting around EUR 130/month and usage stopping at credit exhaustion; which exact tier applies and what charges does its limit cover? | Author | Before paid deployment | Partially answered; exact tier and coverage unverified |
| Q-009 | Other resources consume some of the roughly EUR 130 monthly Azure credits, leaving an estimated EUR 100 for this project. Is EUR 100 a hard project cap? No; it is estimated headroom and the author can free credits if needed | Author | Answered 2026-09-30 | Resolved |
| Q-010 | What numeric target and measurement conditions should apply to acknowledgement of one accepted task? | Author | After baseline, before final benchmarks | Deliberately deferred product decision |
| Q-011 | What numeric criterion and assessment method should establish render-time stability for both profiles? | Author | After baseline, before final benchmarks | Deliberately deferred product decision |

## 15. Changelog

| Version | Date | Author | Summary | Type |
|---------|------|--------|---------|------|
| 0.1 | 2026-09-30 | PRD Builder | Initial draft based on shape notes; unresolved decisions marked open | Draft |
| 0.2 | 2026-09-30 | PRD Builder | Excluded synchronous comparison; set EUR 100/month ceiling and three eligible runs per configuration | Scope decision |
| 0.3 | 2026-09-30 | PRD Builder | Required API token, three processing attempts by default, hard monthly spending limit and deferral of blocked runs | Constraint decision |
| 0.4 | 2026-09-30 | PRD Builder | Selected Azure as default using existing monthly credits; subscription cap remains unverified | Hosting preference |
| 0.5 | 2026-09-30 | PRD Builder | Recorded reported EUR 120/month credits and stop at exhaustion; flagged mismatch with EUR 100 usage cap | Billing clarification |
| 0.6 | 2026-09-30 | PRD Builder | Updated Azure offer family to MSDN/Visual Studio and credit estimate to starting around EUR 130/month | Billing clarification |
| 0.7 | 2026-09-30 | PRD Builder | Recorded shared credit use by other resources and estimated EUR 100 project headroom; firm cap awaits confirmation | Billing clarification |
| 0.8 | 2026-09-30 | PRD Builder | Confirmed EUR 100 is estimated shared-credit headroom, not a hard project cap; credits can be freed if needed | Budget decision |
| 0.9 | 2026-10-01 | PRD Builder | Set three-month audience observation window; count only direct requests to discuss implementation | Audience metric decision |
| 0.10 | 2026-10-01 | PRD Builder | Set audience interest target to at least 2 qualifying implementation discussion requests in three months | Audience target decision |
| 0.11 | 2026-10-02 | GitHub Copilot | Synchronize reviewed product scope, test-tool flow, US-01, task lifecycle rule, sampling policy and three baseline decision gates; preserve technical and credit-verification gaps | Product synchronization |

## 16. References & Provenance

| Ref ID | Type | Source | Summary | Conflict Resolution |
|--------|------|--------|---------|--------------------|
| REF-001 | Finalized discovery notes | [Shape notes](../../context/foundation/shape-notes.md) | Persona, scope, 11 FRs, US-01, task lifecycle, benchmark methodology, recovery and publication boundaries; finalized 2026-10-02 | Author-approved product scope; three baseline decisions deliberately deferred |
| REF-002 | Earlier author decision | PRD refinement, 2026-09-30 | No synchronous variant in MVP; earlier EUR 100/month cloud ceiling; three runs per configuration | EUR 100 limit reclassified as estimated headroom in REF-008; other decisions stand |
| REF-003 | Earlier author decision | PRD refinement, 2026-09-30 | API token, three started attempts by default; earlier EUR 100 hard monthly cap and deferral of blocked runs | Hard project cap superseded by REF-008; other decisions stand |
| REF-004 | Author decision | PRD refinement, 2026-09-30 | Azure preferred because author has monthly credits | Credits are not evidence of an enforced spending cap |
| REF-005 | Earlier author estimate | PRD refinement, 2026-09-30 | Approximately EUR 120/month Azure credits; author reports usage stops when credits run out | Credit estimate superseded by REF-006 |
| REF-006 | Updated author statement | PRD refinement, 2026-09-30 | MSDN/Visual Studio subscriber offer, starting around EUR 130/month in credits | Exact tier and coverage unverified; credits are shared, not reserved for project |
| REF-007 | Author statement | PRD refinement, 2026-09-30 | Other resources use some Azure credits, leaving an estimated EUR 100 for this project | Confirmed as estimated headroom by REF-008 |
| REF-008 | Author clarification | PRD refinement, 2026-09-30 | EUR 100 is estimated headroom from shared Azure credits; other resources can be reduced to free credits if needed | Supersedes earlier EUR 100 hard project cap |
| REF-009 | Author decision | PRD refinement, 2026-10-01 | Observe interest for three months from publication; count only direct requests to discuss implementation | Excludes technical questions and general feedback without an implementation discussion request; numeric target supplied by REF-010 |
| REF-010 | Author decision | PRD refinement, 2026-10-01 | At least 2 qualifying requests in the three-month window constitute sufficient interest | Completes G-004; does not require automatically building a public demo |
| REF-011 | Reviewed product requirements | [Product PRD](../../context/foundation/prd.md) | Finalized product scope and user-confirmed decisions, 2026-10-02 | Current product requirements; technology-neutral wording does not revoke technical preferences retained here |

Historical client experience is background only; no client code, templates or data are an implementation specification for this document.

Generated 2026-09-30 by PRD Builder (mode: collaborative draft); synchronized with reviewed product requirements 2026-10-02 by GitHub Copilot.
<!-- markdown-table-prettify-ignore-end -->