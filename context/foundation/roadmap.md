---
project: InvoiceToPdf
version: 1
status: draft
created: 2026-10-05
updated: 2026-10-05
prd_version: 1
main_goal: quality
top_blocker: external
---

# Roadmap: InvoiceToPdf

> Derived from [prd.md](prd.md) (v1), [shape-notes.md](shape-notes.md), [tech-stack.md](tech-stack.md), and the auto-researched, author-confirmed baseline.
> Edit in place for incremental changes; archive when superseded. Items are listed in dependency order, not calendar order.

## Vision recap

An architect assessing high-volume PDF generation cannot judge scalability or cost from a diagram or a historical throughput claim alone. The audience needs working code, deployable infrastructure, explicit trade-offs, and repeatable batch measurements that distinguish successful runs from failures and recovery incidents. Published evidence can help architects assess the approach and the author's implementation capability, then decide whether to inquire about a similar deployment.

## North star

The north star here means the smallest end-to-end capability that establishes a working basis for the case study; it does not establish scalability or final benchmark success.

**S-01: Author can submit one protected task and retrieve its PDF or explicit error.** The author chose this first proof over a measured finite run. It exposes generation and access-control failures before adding the test tool, consistent with the quality sequencing goal.

Invest carefully in backend correctness and durable task data because acceptance, terminal results, and recovery must be trustworthy. Keep the interface minimal and infrastructure limited to safe, repeatable deployment and required evidence. Introduce each technical element in its first consuming slice; existing stack choices remain inputs to technical planning, not completed work.

## At a glance

| ID | Change ID | Outcome (user can ...) | Prerequisites | PRD refs | Status |
|---|---|---|---|---|---|
| F-01 | verify-paid-deployment-eligibility | (foundation) Paid-deployment eligibility and shared-credit checks are recorded | - | NFR-008 | blocked |
| S-01 | first-protected-pdf-task | Author can submit one protected task and retrieve its PDF or explicit error | - | US-01, FR-001, FR-004, FR-006, NFR-002, NFR-003 | ready |
| S-02 | reconcile-measured-invoice-run | Author can start a finite run and reconcile its tasks with raw measurements | S-01 | US-01, FR-002, FR-003, FR-008, NFR-004, NFR-006, NFR-007 | proposed |
| S-03 | recover-interrupted-invoice-tasks | Author can recover interrupted accepted work without losing tasks or exceeding the attempt limit | S-02 | US-01, FR-004, FR-005, FR-006, FR-008, NFR-001, NFR-006 | proposed |
| S-04 | preserve-run-relative-pdf-access | Author can download successful PDFs throughout the run-relative access window | S-02 | US-01, FR-007, NFR-002, NFR-005 | proposed |
| S-05 | repeat-restricted-online-deployment | Author can repeat a clean deployment and reach the complete restricted API | F-01, S-03, S-04 | FR-011, NFR-002, NFR-007, NFR-008 | proposed |
| S-06 | establish-single-instance-baseline | Author can measure both profiles on one instance and set final acceptance targets | S-05 | FR-001, FR-008, FR-009, NFR-004, NFR-006, NFR-007, NFR-008 | proposed |
| S-07 | compare-final-batch-evidence | Author can assess same-sized one- and three-instance runs with honest time and cost evidence | S-06 | FR-001, FR-008, FR-009, NFR-004, NFR-006, NFR-007, NFR-008 | blocked |
| S-08 | publish-inspectable-case-study | Software Architect can inspect the public case study, repository, and lasting evidence | S-07 | FR-009, FR-010, NFR-003, NFR-005, NFR-007 | proposed |

## Streams

Navigation groups independent prerequisite chains. Item prerequisites below remain authoritative; branches are not a calendar or a requirement for concurrent execution.

| Stream | Theme | Chain | Note |
|---|---|---|---|
| A | Deployment eligibility and public evidence | F-01 -> S-05 -> S-06 -> S-07 -> S-08 | Joins the task capabilities from Stream B at S-05; separates the external gate from local work. |
| B | Protected tasks and accountable runs | S-01 -> S-02 -> (S-03 / S-04) | Establishes correctness first; recovery and run-relative access can proceed independently after run reconciliation. |

## Baseline

Auto-researched and author-confirmed as of 2026-10-05: documentation only, with no application scaffold or executable infrastructure. Declared choices in [tech-stack.md](tech-stack.md) are not evidence of implementation. No executable layer is present or being re-scaffolded.

* Frontend: absent; browser UI is explicitly out of scope.
* Backend / API: absent; choice declared in the stack notes.
* Data: absent; shared state, delivery, and PDF storage choices declared.
* Auth: absent; author-token verification declared, not implemented.
* Deploy / infra: absent; orchestration, hosting, and delivery choices declared.
* Observability: absent; documentation exists, but no executable wiring.

## Foundations

### F-01: Verify paid-deployment eligibility

* **Outcome:** (foundation) Paid-deployment eligibility and shared-credit checks are recorded
* **Change ID:** verify-paid-deployment-eligibility
* **PRD refs:** NFR-008
* **Unlocks:** S-05 paid-deployment gate and the credit preflight required by S-06 and S-07
* **Prerequisites:** -
* **Parallel with:** S-01, S-02, S-03, S-04
* **Blockers:** Usable shared credits for paid operations
* **Unknowns:** Which subscription offer, covered charges, and credit-exhaustion stop can the author verify before paid deployment? Owner: Author. Block: yes.
* **Risk:** Unverified credit protection can expose paid operations to charges; this foundation records eligibility evidence only, not an infrastructure layer.
* **Status:** blocked

F-01 does not block local development. Its completion must establish a preflight check of remaining credits, concurrent consumption, and projected cost, followed by review of actual usage including credited consumption. Neither estimated headroom nor the reported offer amount is a verified project spending cap. If capacity is insufficient, free capacity or wait for credit refresh rather than accept an incomplete final comparison.

No separate API, data, auth, or monitoring foundation is required: each is integrated and verified through the first slice that needs it. Technical planning must resolve the existing stack's delivery, shared-state, access, and retention decisions before implementing the affected behavior.

## Slices

### S-01: Complete the first protected PDF task

* **Outcome:** Author can submit one protected task and retrieve its PDF or explicit error
* **Change ID:** first-protected-pdf-task
* **PRD refs:** US-01, FR-001, FR-004, FR-006, NFR-002, NFR-003
* **Prerequisites:** -
* **Parallel with:** F-01
* **Blockers:** -
* **Unknowns:** -
* **Risk:** A successful acknowledgement can hide a broken generation path; verify a terminal result before expanding to series.
* **Status:** ready

Support selection of either fixed, newly created synthetic invoice profile without editing data. Accept an individual task with a unique ID, persist its status, expose pending/processing/succeeded/failed and a zero resume count for uninterrupted work, and allow inspection of the resulting PDF or explicit error. Acceptance is not generation success. Unsupported input and unrenderable work must be visible, not silently successful or retried indefinitely.

Verify valid, missing, and invalid author-token access for generation, task lookup, and PDF retrieval; protect transit and keep credentials out of logs and artifacts. Use fresh implementation materials only. This establishes the local task path, not run reconciliation, interruption recovery, or the final benchmark claims.

### S-02: Reconcile a measured finite run

* **Outcome:** Author can start a finite run and reconcile its tasks with raw measurements
* **Change ID:** reconcile-measured-invoice-run
* **PRD refs:** US-01, FR-002, FR-003, FR-008, NFR-004, NFR-006, NFR-007
* **Prerequisites:** S-01
* **Parallel with:** F-01
* **Blockers:** -
* **Unknowns:** -
* **Risk:** Counting accepted requests as completed PDFs would invalidate later evidence; establish task-level reconciliation before benchmarks.
* **Status:** proposed

One author action in the test tool selects a profile and positive count, then sends near-simultaneous separate requests, one per PDF. There is no batch request or fixed series cap. Reconcile submitted and accepted requests, task IDs, successful outputs, and explicit failures with their run; a successful run has exactly one PDF per invoice.

Record per-task render start/end and resume count, run start/end, expected/accepted/succeeded/failed totals, profile, declared instance count, configuration, and submission conditions and rate. Preserve raw evidence needed to recompute the measurements, including acknowledgement observations for the later acceptance-target decision.

Run start is the first request sent; run end is all tasks terminal. Only complete runs have a completed-batch duration, from first request sent to last PDF ready. Average completions per declared instance use completed PDFs divided by series duration and declared instance count, not measured activity of each instance. Keep render duration separate; do not add per-task queue-wait measurement. Incomplete and incident results remain visible, with exclusion reasons, rather than becoming typical-performance evidence.

### S-03: Recover interrupted accepted work

* **Outcome:** Author can recover interrupted accepted work without losing tasks or exceeding the attempt limit
* **Change ID:** recover-interrupted-invoice-tasks
* **PRD refs:** US-01, FR-004, FR-005, FR-006, FR-008, NFR-001, NFR-006
* **Prerequisites:** S-02
* **Parallel with:** F-01, S-04
* **Blockers:** -
* **Unknowns:** -
* **Risk:** Restart can lose accepted work or duplicate results; establish bounded recovery before treating larger runs as trustworthy.
* **Status:** proposed

Demonstrate restart recovery with zero lost accepted tasks and status available across instances. After service resumes, every accepted task reaches one PDF or an explicit terminal error. Permit at most three started processing attempts by default; downtime alone consumes no attempt. Report resume count separately from started attempts and preserve relevant task measurements.

Exercise interruptions and exhausted attempts through reconciled runs, including failure before work starts and interruption during processing. Recovering to a full set of PDFs does not turn an incident run into an eligible incident-free run. Technical planning must include a return-to-working-deployment procedure that preserves accepted tasks; this does not promise regional resilience.

### S-04: Preserve run-relative PDF access

* **Outcome:** Author can download successful PDFs throughout the run-relative access window
* **Change ID:** preserve-run-relative-pdf-access
* **PRD refs:** US-01, FR-007, NFR-002, NFR-005
* **Prerequisites:** S-02
* **Parallel with:** F-01, S-03
* **Blockers:** -
* **Unknowns:** -
* **Risk:** Expiring outputs relative to individual generation can remove early PDFs before a long run completes; verify the run-relative boundary.
* **Status:** proposed

Successful PDFs stay downloadable with the author token for the entire run and at least 24 hours after run completion, not merely after each task finishes. Test the access window against completed runs, including runs with terminal failures. Later retention of generated outputs is not required, while reports, configuration, and raw measurements must outlive their expiry.

### S-05: Repeat a restricted online deployment

* **Outcome:** Author can repeat a clean deployment and reach the complete restricted API
* **Change ID:** repeat-restricted-online-deployment
* **PRD refs:** FR-011, NFR-002, NFR-007, NFR-008
* **Prerequisites:** F-01, S-03, S-04
* **Parallel with:** -
* **Blockers:** Usable shared credits for paid operations
* **Unknowns:** -
* **Risk:** A local success may conceal deployment-dependent failures; verify the complete restricted workflow before using online measurements.
* **Status:** proposed

Provide author-run provisioning and deployment steps and scripts; repeat from a clean environment and reach the working restricted generation, status, and PDF APIs. Verify access rejection, accepted-task recovery, and run-relative access in the deployed environment. Establish reproducible one- and three-instance configurations and manually inspect the infrastructure metrics needed for evidence.

Credit verification must precede paid deployment and enabling automatic paid deployment. Check available shared credits and projected consumption before paid operations; review actual usage afterward. Third-party deployment reproduction and extra alerting thresholds are not acceptance gates. Service selection, version validation, token verification, retention mechanics, and rollback details remain technical-planning responsibilities.

### S-06: Establish the single-instance baseline

* **Outcome:** Author can measure both profiles on one instance and set final acceptance targets
* **Change ID:** establish-single-instance-baseline
* **PRD refs:** FR-001, FR-008, FR-009, NFR-004, NFR-006, NFR-007, NFR-008
* **Prerequisites:** S-05
* **Parallel with:** -
* **Blockers:** Usable shared credits for paid operations
* **Unknowns:** Which acceptance values does the author select from the baseline for the three Open Roadmap Questions? Owner: Author. Block: no; the baseline supplies the missing evidence.
* **Risk:** Selecting thresholds from final comparison results would bias acceptance; measure the baseline and record decisions first.
* **Status:** proposed

Measure each invoice profile separately on one declared instance, retaining raw results, configuration, submission conditions, render durations, acknowledgement observations, and actual project consumption including credited usage. Record the selected visual-review sample and checked PDFs for each run, covering both profiles across the baseline; do not generalize quality claims to unchecked files.

Use the baseline to choose the batch deadline and resulting capacity target for roughly 15,000 PDFs, acknowledgement target and conditions, and render-stability criterion and method. Record these decisions before final benchmarks. Baseline decisions are deliberately deferred, not missing product scope or permission to invent targets. No sustained-arrival QPS target is introduced.

### S-07: Assess the final batch comparison

* **Outcome:** Author can assess same-sized one- and three-instance runs with honest time and cost evidence
* **Change ID:** compare-final-batch-evidence
* **PRD refs:** FR-001, FR-008, FR-009, NFR-004, NFR-006, NFR-007, NFR-008
* **Prerequisites:** S-06
* **Parallel with:** -
* **Blockers:** Usable shared credits for paid operations
* **Unknowns:** Are all three baseline-dependent decisions in Open Roadmap Questions recorded before final benchmarks? Owner: Author. Block: yes.
* **Risk:** Mixing incident runs into typical means would misrepresent performance; lock acceptance decisions and eligibility rules before final comparison.
* **Status:** blocked

Collect three eligible complete incident-free runs for each profile and each declared instance count, one and three, using same-sized series of roughly 15,000 PDFs. Report individual results and means, time and cost, task reconciliation, raw measurements, and declared configuration. Assess the batch deadline, acknowledgement target, and profile-specific render-stability criterion selected after baseline.

Keep incident and incomplete runs with their exclusion reasons, including recovered runs; no missing PDFs in eligible complete runs, and no completed-batch duration for incomplete runs. Record the visual-review sample per run without imposing a fixed minimum or claiming every file was reviewed. Check remaining credits and other consumption before each run. If credits are insufficient, defer work rather than declare an incomplete comparison final. Do not infer sustained hourly maximum, scaling above three instances, or regional resilience.

### S-08: Publish an inspectable case study

* **Outcome:** Software Architect can inspect the public case study, repository, and lasting evidence
* **Change ID:** publish-inspectable-case-study
* **PRD refs:** FR-009, FR-010, NFR-003, NFR-005, NFR-007
* **Prerequisites:** S-07
* **Parallel with:** -
* **Blockers:** -
* **Unknowns:** -
* **Risk:** Unsupported or undisclosed claims would undermine the evidence; review public artifacts before releasing the complete case study.
* **Status:** proposed

Publish the case study and public repository without reader login, linking fresh working code, deployment instructions, methodology, configuration, individual and mean results, time and cost evidence, incident and incomplete results, trade-offs, limitations, and selected synthetic preview PDFs. Keep the published evidence inspectable after generated outputs expire; publication does not grant visitors API access.

Review the repository, reports, and preview materials for secrets and client-derived content before release. Describe historical synchronous experience only as anonymized context, not a new comparison benchmark. Record qualified requests to discuss implementation during the PRD's post-publication assessment window, separately from MVP acceptance; general feedback and technical questions alone do not qualify.

## Backlog Handoff

| Roadmap ID | Change ID | Suggested issue title | Ready for `/10x-plan` | Notes |
|---|---|---|---|---|
| F-01 | verify-paid-deployment-eligibility | Verify paid-deployment eligibility | no | Author must supply verified offer, coverage, and exhaustion evidence; does not gate local S-01. |
| S-01 | first-protected-pdf-task | Complete the first protected PDF task | yes | Run `/10x-plan first-protected-pdf-task`. |
| S-02 | reconcile-measured-invoice-run | Reconcile a measured finite run | no | Requires S-01. |
| S-03 | recover-interrupted-invoice-tasks | Recover interrupted accepted work | no | Requires S-02; can proceed alongside S-04. |
| S-04 | preserve-run-relative-pdf-access | Preserve run-relative PDF access | no | Requires S-02; can proceed alongside S-03. |
| S-05 | repeat-restricted-online-deployment | Repeat a restricted online deployment | no | Requires F-01, S-03, S-04. |
| S-06 | establish-single-instance-baseline | Establish the single-instance baseline | no | Requires S-05; produces evidence for deferred targets. |
| S-07 | compare-final-batch-evidence | Assess the final batch comparison | no | Requires S-06 and recorded answers to all three deferred questions. |
| S-08 | publish-inspectable-case-study | Publish an inspectable case study | no | Requires S-07; public-artifact review is part of this slice. |

Readiness describes the current baseline, not an unconditional future permission. Clearing an unknown removes its block, but unmet prerequisites still leave the item proposed. Technical details and suitable implementation boundaries belong to the plan; this roadmap creates no change folders.

## Open Roadmap Questions

1. What deadline and resulting capacity target should the roughly 15,000-PDF batch meet? Owner: Author. Decide after baseline, before assessing the final benchmarks. Deliberately deferred. Block: S-07, and dependent S-08; not initial development or S-06.
2. What numeric target and measurement conditions should apply to acknowledgement of one accepted task? Owner: Author. Decide after baseline, before the final benchmarks. Deliberately deferred. Block: S-07, and dependent S-08; not initial development or S-06.
3. What numeric criterion and assessment method should establish render-time stability for both profiles? Owner: Author. Decide after baseline, before the final benchmarks. Deliberately deferred. Block: S-07, and dependent S-08; not initial development or S-06.

The separate paid-deployment unknown is owned by F-01. Insufficient shared credits gate paid operations, not local implementation or a change in product scope.

## Parked

* Visitor-run API or demo, reader authentication/roles, browser panel, live charts, and test cancellation. Why parked: PRD Non-Goals; MVP is author-operated and reader-inspectable only.
* Automatic publication dashboard and independent third-party deployment verification. Why parked: PRD Non-Goals; manual author publication and repeated author-run deployment are sufficient.
* Regional failover guarantee, actual per-instance activity measurement, per-task queue wait measurement, and full visual inspection of every PDF. Why parked: PRD Non-Goals; claims stay within the recorded batch and sample evidence.
* Implementation or benchmark comparison of a synchronous generator. Why parked: PRD Non-Goals; historical experience is context only.
* SaaS offering or unlimited retry of unrenderable documents. Why parked: PRD Non-Goals; demand is not assumed and started attempts remain bounded.

## Done