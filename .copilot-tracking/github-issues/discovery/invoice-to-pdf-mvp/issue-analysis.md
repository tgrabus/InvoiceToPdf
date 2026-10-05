<!-- markdownlint-disable-file -->
<!-- markdown-table-prettify-ignore-start -->
# Discovery Issue Analysis - InvoiceToPdf MVP

* Artifact(s): docs/prds/invoice-to-pdf-case-study.md v0.10; solution architecture; proposed Azure infrastructure; proposed browser ADR
* Repository: unresolved; no Git remote configured
* Workflow date: 2026-10-02
* Similarity: all candidates Uncertain; GitHub authentication failed and target repository is unknown

## Planned Issues

Actions below are provisional Create suggestions, never duplicate-clearance results.
Working descriptions and complete suggested bodies are in issues-plan.md; the roadmap
provides sequencing and stable Change IDs. No existing issue fields were retrieved.

| ID    | Roadmap | Working title                                                       | Working labels             | Working milestone         | Key search terms                              |
|-------|---------|---------------------------------------------------------------------|----------------------------|---------------------------|-----------------------------------------------|
| IS001 | F-01    | chore(scope): confirm MVP decisions and approval gates               | maintenance                | M1 - First reliable task  | "InvoiceToPdf" "decision"; "token verifier"   |
| IS002 | F-02    | test(rendering): verify both profiles in the worker container         | maintenance                | M1 - First reliable task  | "Chromium" "container"; "Playwright" "invoice" |
| IS003 | S-01    | feat(tasks): submit, track, and retrieve an author-only PDF           | feature, security          | M1 - First reliable task  | "PDF" "task" "token"; "durable acceptance"   |
| IS004 | S-02    | feat(recovery): recover tasks and enforce terminal attempt limits     | feature                    | M1 - First reliable task  | "PDF" "recovery"; "started attempts"         |
| IS005 | S-03    | feat(retention): retain PDFs for 24 hours after run completion         | feature                    | M2 - Measurable deployment | "PDF" "retention"; "run completion"          |
| IS006 | S-04    | feat(benchmark): reconcile requests and export raw run evidence       | feature                    | M2 - Measurable deployment | "benchmark" "reconcile"; "raw results"       |
| IS007 | S-05    | chore(deployment): repeat restricted online deployment                | infrastructure, security   | M2 - Measurable deployment | "InvoiceToPdf" "deployment"; "shared credits" |
| IS008 | S-06    | test(baseline): measure both profiles and freeze benchmark thresholds  | maintenance                | M3 - Controlled evidence  | "PDF" "baseline"; "benchmark" "threshold"   |
| IS009 | S-07    | test(benchmark): complete the one- and three-worker comparison         | maintenance                | M3 - Controlled evidence  | "benchmark" "three"; "eligible runs"         |
| IS010 | S-08    | docs(case-study): publish reproducible evidence and trade-offs        | documentation              | M4 - Public case study    | "case study" "PDF"; "publish" "evidence"     |
| IS011 | S-09    | docs(follow-up): assess qualifying implementation inquiries           | documentation              | Post-publication follow-up | "implementation" "inquiries"; "audience"     |

Milestones and labels are recommendations, not discovered repository values. Proposed
feature milestones have no dates or estimates. No extra epic is needed: roadmap items
are meaningful issue-sized capabilities, and milestone groupings provide navigation.
Dependencies are blocking relationships, not invented parent/sub-issue relationships.

## Related and Discovered Information

* IS001: Resolve approval boundaries from PRD Q-006, NFR-008, the approved topology,
  and the proposed browser/resource choices. Billing verification stays a pre-deployment gate.
* IS002: The browser ADR requires a container check before queued implementation;
  both original profiles, cleanup, and reproducible packaging must be observable.
* IS003: FR-001..FR-004 require restricted individual submissions and task/run correlation.
  FR-007's initial download path is completed by IS005's retention contract.
* IS004: Architecture invariants turn FR-005/FR-006 into interruption, duplication,
  stale-ownership, and upload/commit checks; broker deliveries are not attempts.
* IS005: FR-007/NFR-005 require expiry after run completion, not PDF creation.
* IS006: FR-008/FR-009 separate completed-batch timing from render timing and expose
  incident/incomplete runs. Submission ambiguity must prevent false eligibility.
* IS007: FR-011 requires clean repeat deployment; proposed Azure settings require
  approval, Q-008 verification, and actual-host browser/security checks.
* IS008: PRD Q-001 and FR-002/NFR-004 thresholds follow the baseline; API capacity is fixed.
* IS009: FR-009 requires three eligible runs per profile/worker configuration:
  12 eligible runs, with excluded runs published separately and shared credits reviewed.
* IS010: FR-010 requires no-login evidence access, original source/scripts, costs,
  raw results, previews, limitations, and long-lived reports after runtime PDF expiry.
* IS011: G-004 is a should-have assessment of at least two direct implementation-discussion
  requests in three months, not technical-feedback count or a technical release gate.

## Requirement Coverage

| Requirement | Owning candidate(s) | Discriminating acceptance evidence                             |
|-------------|---------------------|----------------------------------------------------------------|
| FR-001      | IS002, IS003         | Both fixed original profiles; inspectable PDFs and sample checks |
| FR-002      | IS003, IS006, IS008  | One task/request; positive-size request series; measured acceptance target |
| FR-003      | IS003, IS004, IS006  | Task/run IDs reconciled to authoritative PDF/error              |
| FR-004      | IS003, IS004         | Protected task lookup, all states, and correct resume count     |
| FR-005      | IS004               | Restart/fault tests leave no accepted task lost                 |
| FR-006      | IS004               | Explicit failure; no fourth started attempt; downtime excluded |
| FR-007      | IS003, IS005         | Protected download through run end plus 24 hours               |
| FR-008      | IS006               | Raw timestamps, counts, profiles, configuration, worker count  |
| FR-009      | IS006, IS008, IS009  | Eligibility checks; frozen method; 12 eligible comparison runs  |
| FR-010      | IS010               | Public methodology/code/evidence/previews and verified links   |
| FR-011      | IS007, IS010         | Repeated clean author deployment and published steps           |
| NFR-001     | IS004, IS007         | Durable interruption recovery and rollback/redeploy checks     |
| NFR-002     | IS003, IS007         | Valid/invalid/absent tokens, HTTPS, private storage/secrets      |
| NFR-003     | IS002, IS003, IS010  | Original synthetic assets; no credentials/client artifacts     |
| NFR-004     | IS006, IS008, IS009  | Correct timing boundaries, baseline thresholds, comparable runs |
| NFR-005     | IS005, IS010         | Run-relative minimum retention; long-lived publication evidence |
| NFR-006     | IS004, IS006, IS009  | Reconciled expected/accepted/terminal totals and resumes        |
| NFR-007     | IS002, IS006, IS007, IS008, IS009, IS010 | Pinned configuration; repeat deployment and test method |
| NFR-008     | IS007, IS008, IS009  | Offer/coverage verified; remaining credits checked; usage reported |
| G-004       | IS011               | Qualifying inquiries assessed separately after publication     |

## Similarity and Remote Search Plan

For each ordered keyword group, scope searches to the confirmed repository with
`repo:OWNER/REPO is:issue`, checking both open and closed items. Hydrate plausible
matches; compare title, body, verified labels, and milestone before classifying.
Use Match/Similar/Distinct/Uncertain accurately; none is currently Distinct.
If a closed issue already satisfies the capability, propose No Change.

## Approval Gates

* Review the roadmap and candidate boundaries before remote creation.
* Obtain repository selection and restore GitHub MCP authorization before duplicate searches.
* Verify labels/milestones and supported issue types before using those fields.
* Ask explicit approval for Create and milestone operations under Partial autonomy.
* Preserve resource-deployment approval and subscription verification as separate gates.
<!-- markdown-table-prettify-ignore-end -->