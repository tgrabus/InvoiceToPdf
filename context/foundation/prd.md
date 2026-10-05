---
project: InvoiceToPdf
version: 1
status: reviewed
created: 2026-10-02
context_type: greenfield
product_type: api
target_scale:
  users: small
  qps: No sustained-arrival target; submission rate recorded per finite batch
  data_volume: roughly 15,000 PDFs per monthly batch
timeline_budget:
  mvp_weeks: 5
  hard_deadline: null
  after_hours_only: true
---

# InvoiceToPdf PRD

## Vision & Problem Statement

An architect assessing high-volume PDF generation cannot judge scalability or cost from a diagram or a historical throughput claim alone. Without evidence, the author cannot make a credible technical case or learn whether the network wants help implementing this approach.

The audience needs working code, deployable infrastructure, explicit trade-offs, and repeatable batch measurements that distinguish successful runs from failures and recovery incidents. Published evidence can help architects assess the approach and the author's implementation capability, then decide whether to inquire about a similar deployment. Demand for a service or SaaS product is not assumed.

## User & Persona

Software Architect (primary reader): assess scalable PDF architecture and a potential implementation partner. Pain points: unverifiable speed claims and missing failure/cost data. Can inspect code, methodology, results, and limitations.

### Secondary persona

Author (operator and publisher): run controlled tests, inspect output, and publish evidence. Pain points: manual correlation and hidden task failures. Can trace accepted work through terminal outcomes and report it.

The author uses an API and test tool, polls task identifiers, inspects sample PDFs, and assembles results manually. Readers use a public written case study and repository. No browser-based generator interface is required in MVP.

## Success Criteria

### Primary

* Demonstrate completion of a roughly 15,000-PDF monthly batch with an explicit deadline and declared instance count. Measure single-instance baseline first; deadline and capacity target set after baseline, before assessing the final benchmarks.
* Publish reproducible, honest performance and cost evidence for both invoice profiles at one and three instances. Three eligible runs per profile/instance configuration, raw measurements, methodology, costs, and incident runs published.

### Secondary

* At least 2 direct requests to discuss implementing a similar solution within three months from case study publication.

Technical questions, comments and general feedback do not count as qualified implementation inquiries unless they explicitly request a discussion about implementation. The author records qualifying requests during the three-month window and reviews the total at its end. This post-publication assessment is separate from MVP delivery acceptance.

### Guardrails

* Zero missing PDFs in an eligible complete run; disclose all failures/recoveries separately. Incident and incomplete runs published separately with exclusion reasons; no incomplete run has a completed-batch duration.
* Zero lost accepted tasks in restart test; no more than three started attempts per task. Downtime itself does not consume an attempt; no regional availability promise.
* Inputs and published artifacts use newly created synthetic material only. Zero client-derived data/code and credentials in public artifacts. Historical experience may be anonymized.
* Do not infer a sustained hourly maximum, linear scaling above three instances, or regional resilience from these tests. The historical synchronous throughput is a reference, not a target.
* Determine and report the visual-review sample for each run, covering both invoice profiles without a fixed minimum. Limit quality claims to checked files, not all PDFs.
* Public repository and case study linked and inspectable, with working code, repeatable author-run deployment, and architectural trade-offs.

## User Stories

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

## Functional Requirements

### Submission and results

- FR-001: Author can select either fixed synthetic single-page or multi-page invoice without editing data and visually check samples from both profiles. Priority: must-have
- FR-002: Author can select an invoice variant and a positive invoice count in the test tool and start near-simultaneous separate requests, one PDF task per API request, receiving a unique task ID for every accepted request, with no single-request batch API or fixed series cap. Priority: must-have
- FR-003: Author can correlate each accepted task with its test run and eventual PDF or explicit error, reconciling accepted, completed, and failed task IDs, with one PDF per invoice in a successful run. Priority: must-have
- FR-004: Author can read pending/processing/succeeded/failed state, result or error, and resume count by task ID, distinguishing unfinished from terminal tasks, with zero resumes meaning no interruption. Priority: must-have

Acceptance is not success. Every accepted request has an ID and later reaches a terminal result. The API has no fixed batch-size cap; the author bears the cost risk of mistakenly submitted tests.

### Recovery and PDF access

- FR-005: Author can recover interrupted work after service returns, with task status preserved across instances and restart, no accepted task lost, downtime alone consuming no processing attempt, resume count reflecting recovery, and three started processing attempts maximum by default. Priority: must-have
- FR-006: Author can identify explicit failure for unsupported input, unrenderable tasks, or tasks exhausting three unsuccessful started processing attempts by default, without indefinite retries or downtime consuming an attempt. Priority: must-have
- FR-007: Author can download successful PDFs for one day after the run completes, with later PDF retention not required and reports outliving PDFs. Priority: must-have

### Measurement and publication

- FR-008: Author can record per-task render start/end and resume count, and run start/end, accepted/success/failure counts, profile, declared instance count, and configuration, supporting recomputation of batch duration and average completions per declared instance. Priority: must-have
- FR-009: Author can perform three eligible complete incident-free runs per profile and instance count and publish individual results, their mean, and time/cost for same-sized one- and three-instance series, publishing incident and incomplete runs separately with exclusion reasons and no completed-batch duration for an incomplete run. Priority: must-have
- FR-010: Software Architect can inspect a public case study linking methodology, configuration, raw results, trade-offs, limitations, preview PDFs, and a public repository with fresh code and deployment instructions, without login and with no visitor API access. Priority: must-have
- FR-011: Author can provision and deploy the complete solution online with documented steps and scripts, repeating deployment from a clean environment and reaching a working restricted API, without third-party reproduction being a gate. Priority: must-have

Run started/ended: first request sent/all tasks terminal. Complete-batch duration: first request sent to last PDF ready; complete runs only. Average completions per declared instance: completed PDFs / series duration / declared instance count. Rendering time: individual render start to end, established separately by profile. No per-task queue-wait metric.

Failed runs excluded from typical mean. If shared credits are insufficient, free capacity or continue after the next credit refresh; do not publish incomplete comparison as final.

## Non-Functional Requirements

* NFR-001: Every accepted task eventually reaches one explicit terminal result after service resumes, with three started processing attempts by default. Zero lost accepted tasks in restart test; no more than three started attempts per task. Downtime itself does not consume an attempt; no regional availability promise. Priority: must-have.
* NFR-002: Require an author-held token on deployed generation, status and PDF access APIs. Requests with missing or invalid token rejected; valid token works. Data and tokens are protected in transit; keep the token out of public code, reports and logs. Priority: must-have.
* NFR-003: Use synthetic invoices and original implementation artifacts; exclude client materials and secrets from publication. Zero client-derived data/code and credentials in public artifacts. Review public repository and sample reports before release. No additional legal/compliance obligations beyond this boundary have been identified; no compliance certification is claimed. Priority: must-have.
* NFR-004: Measure finite-batch completion including submission, separately from per-PDF render duration. Set the numeric acceptance-time target, batch deadline and render stability criterion after baseline, before the final benchmarks. There is no sustained-arrival QPS target; record the submission rate and conditions for each test. Do not claim sustained maximum from a short run. Priority: must-have.
* NFR-005: Make PDFs available for one day after run completion; retain published reports/configuration/raw measurements long term. PDF access for 24 hours after run completion; published evidence remains available after PDF expiry. Priority: must-have.
* NFR-006: Surface task failures, resumed tasks and run completeness. For each run: expected/accepted/succeeded/failed totals and per-task resume count. Infrastructure metrics collected manually. Priority: must-have.
* NFR-007: Document environment, configuration, test method, inputs and individual measurements. Author can rerun both profiles on one and three instances using published steps. Repeat author-run deployment and test; no independent deployment test. Priority: must-have.
* NFR-008: Plan project runs against available shared credits without treating estimated EUR 100 headroom as a hard cap. Confirm reported credit-exhaustion stop before paid deployment; check remaining credits and other resource usage before each run; report project usage including credited consumption. Verify subscription offer and charge coverage, compare projected run cost with available credits, then review actual usage. Other resources consume credits concurrently; delay or free capacity if insufficient; no project-specific EUR 100 cutoff is required. Priority: must-have.

Five weeks of after-hours work; no hard calendar deadline is set. Benchmark and publication within five-week MVP if credits permit; otherwise continue after freeing capacity or next refresh.

The five-week effort was acknowledged on 2026-09-24. The three baseline-dependent decisions below are deliberately deferred, not unresolved scope or permission to invent numerical targets. Selection of services, token verification, retention implementation and rollback procedures belongs to technical planning. The reported credit offer and exhaustion behavior still require verification before paid deployment.

## Business Logic

Each accepted task ends with one PDF or an explicit error, recovering after interruption with at most three started processing attempts, while downtime itself consumes no attempt.

The input is a fixed synthetic invoice variant and an individual generation request. The author selects the invoice count in the test tool, which sends separate requests. Acceptance produces a task ID but does not mean success; the author uses that ID to read status and the PDF or explicit error. The default limit is three started attempts, and resume count is reported separately.

A successful run contains exactly one PDF per invoice. Only complete incident-free runs on supported inputs qualify for typical-performance means. Failures, missing PDFs and recovery incidents are disclosed separately, even when a recovered run eventually produces every PDF.

## Access Control

The public case study and repository need no reader login, while generation, task lookup and generated PDF access require an author-held token. Requests with missing or invalid token rejected; valid token works. Token required for status and PDF access. No visitor API access.

Do not publish tokens, client-derived code, templates, data, or private operational details. Invoice data is synthetic and non-sensitive by design; historical production experience must be anonymized.

## Non-Goals

* Visitor-run API or demo, authentication/roles for the public case study, browser panel, live charts, and test cancellation
* Automatic publication dashboard and independent third-party deployment verification
* Regional failover guarantee, actual per-instance activity measurement, per-task queue wait measurement, and full visual inspection of every PDF
* Implementation or benchmark comparison of a synchronous generator; historical experience may be discussed as context only
* SaaS offering or unlimited retry of unrenderable documents

Five after-hours weeks: prioritize must-haves; exclude synchronous comparison and public demo from MVP. Audience follow-up may inform consideration of a public demo, not a commitment to building one.

## Open Questions

1. What deadline and resulting capacity target should the roughly 15,000-PDF batch meet? Owner: Author. Decide after baseline, before assessing the final benchmarks. Deliberately deferred.
2. What numeric target and measurement conditions should apply to acknowledgement of one accepted task? Owner: Author. Decide after baseline, before the final benchmarks. Deliberately deferred.
3. What numeric criterion and assessment method should establish render-time stability for both profiles? Owner: Author. Decide after baseline, before the final benchmarks. Deliberately deferred.