<!-- markdownlint-disable-file -->
<!-- markdown-table-prettify-ignore-start -->
# Issues Plan - InvoiceToPdf MVP

* Repository: unresolved; no Git remote configured
* Date: 2026-10-02
* Autonomy: Partial
* Status: draft candidates; NOT execution-ready
* Source: docs/prds/invoice-to-pdf-case-study.md v0.10

Every Create below is conditional on repository discovery, duplicate assessment, and
explicit author approval. Similarity is Uncertain for all candidates. Suggested labels
are unverified; assignees and issue types are unset. Milestone names are local grouping
proposals, not remote IDs. Nothing in this plan authorizes cloud provisioning.

## IS001 - Create - Confirm MVP decisions and approval gates

Record approval boundaries before the first working slice; do not provision resources.

* IS001 - issue_number: {{TEMP-1}}
* IS001 - title: chore(scope): confirm MVP decisions and approval gates
* IS001 - state: open (proposed)
* IS001 - labels: maintenance (suggested)
* IS001 - milestone: M1 - First reliable task (proposed)
* IS001 - assignees: none
* Roadmap: F-01 / confirm-mvp-decision-gates; Priority: Must-have; Dependencies: none
* Similarity: Uncertain; not searched

### IS001 - body

```markdown
## Outcome

The author can confirm the decisions required to plan the first working generation path.

## Acceptance Criteria

* [ ] Record existing .NET/Azure/Docker/Terraform/GitHub selections without presenting proposals as approvals.
* [ ] Confirm whether the proposed browser library is authorized for the container feasibility check; preserve final hosted-feasibility acceptance.
* [ ] Resolve approval of proposed queue, shared registry, PDF storage, and token-verification choices against PRD Q-006.
* [ ] Preserve persist-before-acknowledgment, three started attempts by default, and run-relative retention contracts.
* [ ] Record exact-offer/charge-coverage verification and author provisioning consent as mandatory pre-deployment gates; no paid resources are created here.

## Traceability

PRD FR-011, NFR-001, NFR-002, NFR-008; Q-006 and Q-008. This is decision preparation, not completion of an infrastructure layer.
```

### IS001 - Relationships

* Unlocks {{TEMP-2}} and {{TEMP-3}}; no parent/sub-issue relationship proposed

## IS002 - Create - Verify both profiles in the worker container

Test renderer/container feasibility before queued workflow implementation.

* IS002 - issue_number: {{TEMP-2}}
* IS002 - title: test(rendering): verify both profiles in the worker container
* IS002 - state: open (proposed)
* IS002 - labels: maintenance (suggested)
* IS002 - milestone: M1 - First reliable task (proposed)
* IS002 - assignees: none
* Roadmap: F-02 / verify-container-rendering; Priority: Must-have; Dependencies: {{TEMP-1}}
* Similarity: Uncertain; not searched

### IS002 - body

```markdown
## Outcome

The author can verify original single-page and multi-page PDFs in the intended worker container.

## Acceptance Criteria

* [ ] Generate both fixed synthetic profiles in a pinned Linux container with packaged original fonts, images, and templates; no runtime browser downloads or external template assets.
* [ ] Verify readability, expected page count/text, and sample appearance including fonts, totals, and page breaks.
* [ ] Run a small repeated series using a reused browser and disposed task-local contexts; record durations, memory observations, timeouts, and failures without inferring sustained throughput.
* [ ] Interrupt Chromium and verify observable failure, bounded cleanup, and browser recreation.
* [ ] Document unresolved non-root/sandbox/process/shared-memory constraints for hosted verification; no silent privilege elevation or sandbox disabling.
* [ ] Use only the approved feasibility candidate; do not implement dual renderers or a library-comparison benchmark.

## Traceability

PRD FR-001, NFR-003, NFR-004, NFR-007. Complete actual-host checks in the repeat-deployment capability.
```

### IS002 - Relationships

* blocked-by - {{TEMP-1}}: decision review authorizes the feasibility candidate

## IS003 - Create - Submit, track, and retrieve an author-only PDF

Deliver the first vertical path through protected submission, durable work, rendering, status, and download.

* IS003 - issue_number: {{TEMP-3}}
* IS003 - title: feat(tasks): submit, track, and retrieve an author-only PDF
* IS003 - state: open (proposed)
* IS003 - labels: feature, security (suggested)
* IS003 - milestone: M1 - First reliable task (proposed)
* IS003 - assignees: none
* Roadmap: S-01 / author-generate-and-retrieve; Priority: Must-have; Dependencies: {{TEMP-1}}, {{TEMP-2}}
* Similarity: Uncertain; not searched

### IS003 - body

```markdown
## Outcome

The author can submit one fixed-profile task, poll by task ID, and download its successful PDF.

## Acceptance Criteria

* [ ] Require the author token for generation, status, and PDF access; test missing, invalid, and valid tokens for each protected operation.
* [ ] Each accepted request creates one unique logical task and promptly returns its ID only after durable, discoverable work is persisted.
* [ ] Accept either fixed original synthetic profile; no arbitrary HTML/customer data, bulk-generation request, or fixed series-size cap is added.
* [ ] Correlate every accepted task with its run and eventual PDF or explicit error.
* [ ] Expose pending/processing/succeeded/failed state and resume count by task ID; clean execution reports zero resumes.
* [ ] Retrieve a successful PDF through authorized access with anonymous storage access disabled; keep secrets out of code and logs.
* [ ] Measure acceptance behavior without inventing a numeric target; baseline agreement will establish it.

## Traceability

PRD FR-001, FR-002, FR-003, FR-004, FR-007, NFR-002, NFR-003. Fault recovery and the complete retention guarantee are subsequent capabilities.
```

### IS003 - Relationships

* blocked-by - {{TEMP-1}}, {{TEMP-2}}: decisions and container feasibility

## IS004 - Create - Recover tasks and enforce terminal attempt limits

Prove durable acceptance under adversarial interruptions rather than equating queue delivery with attempts.

* IS004 - issue_number: {{TEMP-4}}
* IS004 - title: feat(recovery): recover tasks and enforce terminal attempt limits
* IS004 - state: open (proposed)
* IS004 - labels: feature (suggested)
* IS004 - milestone: M1 - First reliable task (proposed)
* IS004 - assignees: none
* Roadmap: S-02 / recover-and-terminate-tasks; Priority: Must-have; Dependencies: {{TEMP-3}}
* Similarity: Uncertain; not searched

### IS004 - body

```markdown
## Outcome

After service resumes, the author can reconcile every accepted task to a PDF or explicit terminal failure.

## Acceptance Criteria

* [ ] Crash after registry insertion and before queue publication; recover and reconcile the acknowledged task ID without losing work.
* [ ] Concurrently deliver duplicate messages; maintain one logical task and one authoritative successful result.
* [ ] Stop workers and allow redelivery; downtime and duplicate delivery alone consume no started processing attempt.
* [ ] Resume interrupted processing and report recovery count distinctly from a retry after a handled failure.
* [ ] Pause a worker past its ownership lease, recover elsewhere, then release it; stale ownership cannot overwrite newer state/results.
* [ ] Interrupt after PDF upload and before success commit; recover to a consistent downloadable result.
* [ ] Unrenderable tasks fail explicitly; exhausting three started attempts by default reaches failed state, with no fourth start and no indefinite retries.
* [ ] Restart/reconciliation checks find zero lost accepted IDs and terminal states readable across instances.

## Traceability

PRD FR-003, FR-004, FR-005, FR-006, NFR-001, NFR-006; solution architecture reliability invariants.
```

### IS004 - Relationships

* blocked-by - {{TEMP-3}}: initial durable generation path; parallel with {{TEMP-5}}

## IS005 - Create - Retain PDFs for 24 hours after run completion

Make the retention clock depend on the run, including PDFs produced early in a long series.

* IS005 - issue_number: {{TEMP-5}}
* IS005 - title: feat(retention): retain PDFs for 24 hours after run completion
* IS005 - state: open (proposed)
* IS005 - labels: feature (suggested)
* IS005 - milestone: M2 - Measurable deployment (proposed)
* IS005 - assignees: none
* Roadmap: S-03 / retain-pdfs-after-run; Priority: Must-have; Dependencies: {{TEMP-3}}
* Similarity: Uncertain; not searched

### IS005 - body

```markdown
## Outcome

The author can download successful PDFs for at least 24 hours after their run completes.

## Acceptance Criteria

* [ ] Establish authoritative run closure and reconciliation rules for interrupted submission or uncertain acknowledgment; do not treat unfinished runs as completed.
* [ ] Retain a PDF generated early in a long run through the required window after run completion, not merely after blob creation.
* [ ] Test boundary behavior with a controlled clock or equivalent focused check; early cleanup/access expiry must not truncate the minimum window.
* [ ] Keep token-protected downloads and private storage throughout retention; cleanup after the window is allowed, but not required at the exact boundary.
* [ ] Keep measurement records independent of runtime-PDF expiry so publication evidence can outlive files.

## Traceability

PRD FR-003, FR-007, NFR-005. Run bookkeeping does not introduce a bulk-generation endpoint.
```

### IS005 - Relationships

* blocked-by - {{TEMP-3}}: download/task/run path; parallel with {{TEMP-4}}

## IS006 - Create - Reconcile requests and export raw run evidence

Deliver the author's request-generator/collector workflow and auditable run classification.

* IS006 - issue_number: {{TEMP-6}}
* IS006 - title: feat(benchmark): reconcile requests and export raw run evidence
* IS006 - state: open (proposed)
* IS006 - labels: feature (suggested)
* IS006 - milestone: M2 - Measurable deployment (proposed)
* IS006 - assignees: none
* Roadmap: S-04 / reconcile-and-export-runs; Priority: Must-have; Dependencies: {{TEMP-4}}, {{TEMP-5}}
* Similarity: Uncertain; not searched

### IS006 - body

```markdown
## Outcome

The author can send a positive-size series of individual requests and export reconciled raw measurements.

## Acceptance Criteria

* [ ] Use an external request generator to submit near-simultaneous individual requests with run correlation; no fixed batch cap, cancellation feature, or browser panel.
* [ ] Record expected, accepted, succeeded, and failed totals and task IDs; distinguish pending work from terminal results.
* [ ] Test lost client responses and interrupted submission; reconcile uncertain acceptance against durable state and prevent false run eligibility.
* [ ] Export per-task render start/end and resume count plus run start/end, profile, declared worker count, and configuration.
* [ ] Measure render start before task-local preparation and end when PDF bytes are ready; exclude queue wait/upload from render duration and include persisted-result readiness in batch completion.
* [ ] Successful-batch timing spans first request sent to last PDF ready; incomplete batches never have a completed-batch duration, even if an observation/terminal timestamp exists.
* [ ] Classify eligible runs as complete, supported-input, failure-free, and incident-free; retain failed/recovered/incomplete runs with explicit exclusion reasons.
* [ ] Raw data supports recomputation of duration and completed PDFs / series duration / declared worker count; do not add per-task queue wait or actual per-worker activity measurements.

## Traceability

PRD FR-002, FR-003, FR-008, FR-009, NFR-004, NFR-006, NFR-007. The author assembles publication manually.
```

### IS006 - Relationships

* blocked-by - {{TEMP-4}}, {{TEMP-5}}: trustworthy terminal state and run closure; parallel with {{TEMP-7}}

## IS007 - Create - Repeat restricted online deployment

Complete author-run deployment and hosted verification only after separate billing/resource approval.

* IS007 - issue_number: {{TEMP-7}}
* IS007 - title: chore(deployment): repeat restricted online deployment
* IS007 - state: open (proposed)
* IS007 - labels: infrastructure, security (suggested)
* IS007 - milestone: M2 - Measurable deployment (proposed)
* IS007 - assignees: none
* Roadmap: S-05 / repeat-author-deployment; Priority: Must-have; Dependencies: {{TEMP-4}}, {{TEMP-5}}, deployment gates
* Similarity: Uncertain; not searched

### IS007 - body

```markdown
## Outcome

The author can repeat provisioning and deployment from a clean environment to a working restricted online API.

## Acceptance Criteria

* [ ] Before paid deployment, verify the exact subscriber offer, reported credit-exhaustion stop, applicable charge coverage, current balance, and concurrent other-resource use.
* [ ] Obtain explicit author approval of the proposed Azure resources and hosted test; approved topology alone is insufficient.
* [ ] Review projected usage including supporting and idle resources; treat estimated EUR 100 shared-credit headroom as neither reserved credits nor a hard project cutoff.
* [ ] Publish repeatable scripts/steps and demonstrate a second author-run deployment from a clean environment.
* [ ] Test missing/invalid/valid tokens over HTTPS for every protected operation; enforce private PDF storage and appropriate runtime identities/secret handling without publishing credentials.
* [ ] Generate both profiles on the actual host and verify non-root/process/sandbox/shared-memory constraints and browser-crash recovery; seek an explicit security decision for any required exception.
* [ ] Verify rollback and stopping/restarting compute preserve accepted task/run state.
* [ ] Document teardown/compute-stop procedures and residual charges; review actual usage including credited consumption.

## Traceability

PRD FR-011, NFR-001, NFR-002, NFR-007, NFR-008; Q-008. No provider switch or third-party deployment verification is required.
```

### IS007 - Relationships

* blocked-by - {{TEMP-4}}, {{TEMP-5}} and verified billing/provisioning consent; parallel with {{TEMP-6}}

## IS008 - Create - Measure both profiles and freeze benchmark thresholds

Turn baseline-dependent questions into explicit author-agreed performance criteria.

* IS008 - issue_number: {{TEMP-8}}
* IS008 - title: test(baseline): measure both profiles and freeze benchmark thresholds
* IS008 - state: open (proposed)
* IS008 - labels: maintenance (suggested)
* IS008 - milestone: M3 - Controlled evidence (proposed)
* IS008 - assignees: none
* Roadmap: S-06 / baseline-and-freeze-method; Priority: Must-have; Dependencies: {{TEMP-6}}, {{TEMP-7}}
* Similarity: Uncertain; not searched

### IS008 - body

```markdown
## Outcome

The author can establish single-worker baselines and agree criteria before controlled comparison.

## Acceptance Criteria

* [ ] Measure both profiles separately with one worker, correctly separating render duration and complete-batch duration.
* [ ] Tune bounded concurrency before freezing measured settings; declare warm-up separately and disclose browser restarts as incidents.
* [ ] Record pinned package/browser/image configuration, resources, profile definitions, timing boundaries, and sample-inspection method.
* [ ] Agree the approximately 15,000-PDF batch deadline, render-stability criterion, and numeric acceptance-time target using measured results rather than the historical client throughput.
* [ ] Define a benchmark instance as a rendering worker replica; keep API capacity unchanged between one- and three-worker tests.
* [ ] Freeze comparison series sizes/settings; check available shared credits and projected cost before each run.
* [ ] Publish baseline observations with limitations; do not claim sustained hourly maximum or guaranteed scale-out.

## Traceability

PRD FR-008, FR-009, NFR-004, NFR-007, NFR-008; Q-001 and FR-002 acceptance-time TBD. Thresholds are this capability's output.
```

### IS008 - Relationships

* blocked-by - {{TEMP-6}}, {{TEMP-7}}: collector and verified online deployment

## IS009 - Create - Complete the one- and three-worker comparison

Collect the entire eligible matrix with cost and incident disclosure.

* IS009 - issue_number: {{TEMP-9}}
* IS009 - title: test(benchmark): complete the one- and three-worker comparison
* IS009 - state: open (proposed)
* IS009 - labels: maintenance (suggested)
* IS009 - milestone: M3 - Controlled evidence (proposed)
* IS009 - assignees: none
* Roadmap: S-07 / run-controlled-comparison; Priority: Must-have; Dependencies: {{TEMP-8}}, agreed thresholds
* Similarity: Uncertain; not searched

### IS009 - body

```markdown
## Outcome

The author can compare time and cost of equal-size series at one and three declared workers.

## Acceptance Criteria

* [ ] Complete two profiles x two worker counts x three separate eligible runs: 12 eligible runs, with equal series sizes across worker counts for each profile and roughly 15,000-PDF batches against the agreed deadline.
* [ ] Each eligible run has every expected PDF ready, no terminal failures, supported input, and no incident; recovered runs are excluded from typical means even if complete.
* [ ] Publish each result and the per-configuration mean, normalized completions per declared worker, raw task/run measurements, and measured costs including credited consumption.
* [ ] Publish incident, failed, and incomplete runs separately with exclusion reasons; do not assign incomplete runs a completed-batch duration.
* [ ] Check shared-credit balance, other-resource usage, and projected run cost before each test; free capacity or postpone when insufficient rather than publish an unfinished comparison as final.
* [ ] State inspected PDF sample sizes and limit quality claims accordingly.
* [ ] Do not infer regional resilience, actual per-worker activity, linear scaling above three, or a sustained hourly maximum.

## Traceability

PRD FR-009, NFR-004, NFR-006, NFR-007, NFR-008. No synchronous or renderer-library comparison is added.
```

### IS009 - Relationships

* blocked-by - {{TEMP-8}}: frozen method and author-agreed thresholds; shared credits checked per run

## IS010 - Create - Publish reproducible evidence and trade-offs

Make the complete case study inspectable without exposing runtime access or private artifacts.

* IS010 - issue_number: {{TEMP-10}}
* IS010 - title: docs(case-study): publish reproducible evidence and trade-offs
* IS010 - state: open (proposed)
* IS010 - labels: documentation (suggested)
* IS010 - milestone: M4 - Public case study (proposed)
* IS010 - assignees: none
* Roadmap: S-08 / publish-case-study-evidence; Priority: Must-have; Dependencies: {{TEMP-9}}
* Similarity: Uncertain; not searched

### IS010 - body

```markdown
## Outcome

Readers can inspect the public case study, original implementation, deployment steps, and complete evidence without login.

## Acceptance Criteria

* [ ] Publish working fresh source, repeatable deployment scripts, and author-run setup/test instructions in a public repository.
* [ ] Link methodology, frozen configuration, raw measurements, individual eligible results and means, incident/excluded runs, and observed costs including credited consumption.
* [ ] Publish original synthetic preview PDFs, architectural trade-offs, sampling limitations, scaling/timing caveats, and honest failure disclosures.
* [ ] Review all public artifacts for client-derived materials, credentials, author tokens, and private operational details; historical experience remains anonymized context only.
* [ ] Verify all public links without login and retain reports/raw data/configuration after generated runtime PDFs expire.
* [ ] Keep deliberately published preview samples separate from restricted expiring runtime output; no visitor-run API/demo, automatic publication dashboard, or independent third-party deployment gate.

## Traceability

PRD FR-010, FR-011, NFR-003, NFR-005, NFR-007. Completion is the technical MVP publication gate.
```

### IS010 - Relationships

* blocked-by - {{TEMP-9}}: complete comparison, not a partial final report

## IS011 - Create - Assess qualifying implementation inquiries

Track the should-have discovery result separately from technical delivery.

* IS011 - issue_number: {{TEMP-11}}
* IS011 - title: docs(follow-up): assess qualifying implementation inquiries
* IS011 - state: open (proposed)
* IS011 - labels: documentation (suggested)
* IS011 - milestone: Post-publication follow-up (proposed)
* IS011 - assignees: none
* Roadmap: S-09 / evaluate-implementation-interest; Priority: Should-have; Dependencies: {{TEMP-10}}
* Similarity: Uncertain; not searched

### IS011 - body

```markdown
## Outcome

The author can assess whether the published case study produces qualifying implementation interest.

## Acceptance Criteria

* [ ] Share the published case study with the existing architect/developer network.
* [ ] Record direct requests to discuss implementing a similar solution in an author log; technical questions/general feedback do not qualify without that request.
* [ ] Assess the target of at least two qualifying requests within three months from publication.
* [ ] Record the outcome separately from MVP delivery acceptance; use it to consider, not automatically build, a later demo.

## Traceability

PRD G-004, FR-010, sections 8 and 13. This should-have follow-up is not a publication blocker.
```

### IS011 - Relationships

* blocked-by - {{TEMP-10}}: publication starts the observation window
<!-- markdown-table-prettify-ignore-end -->