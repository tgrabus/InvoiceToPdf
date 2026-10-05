<!-- markdownlint-disable-file -->
<!-- markdown-table-prettify-ignore-start -->
# GitHub Issue Operations Handoff - InvoiceToPdf MVP

## Workflow

Discovery (artifact-driven), 2026-10-02. Partial autonomy. Local planning draft only;
remote discovery/duplicate assessment is blocked and the queue is NOT execution-ready.

## Planning Files

* context/foundation/roadmap.md
* .copilot-tracking/github-issues/discovery/invoice-to-pdf-mvp/issue-analysis.md
* .copilot-tracking/github-issues/discovery/invoice-to-pdf-mvp/issues-plan.md
* .copilot-tracking/github-issues/discovery/invoice-to-pdf-mvp/planning-log.md
* .copilot-tracking/github-issues/discovery/invoice-to-pdf-mvp/handoff.md

## Summary

| Action    | Proposed count | Executed count |
|-----------|----------------|----------------|
| Create    | 11 conditional | 0              |
| Update    | 0              | 0              |
| Link      | 0              | 0              |
| Close     | 0              | 0              |
| Comment   | 0              | 0              |
| No Change | 0              | 0              |

Two foundations, eight MVP slices, and one should-have post-publication follow-up.
The draft covers all 11 functional and all 8 non-functional PRD requirements.
No issues have remote numbers/links. No labels or milestones were applied.
All similarity assessments are pending, not successful no-match searches.

## Validation

Editor diagnostics found no errors in the five new files. Focused text checks and manual
review confirmed 11/11 functional and 8/8 non-functional requirement coverage, unique
Change IDs, matching candidate dependencies, and an acyclic sequence. No application
tests or command-based Markdown lint ran; no application scaffold or terminal execution
tool is available. Remote repository metadata and duplicate assessment remain unverified.

## Proposed Milestone Groups

| Group                       | Items             | Exit evidence                                    |
|-----------------------------|-------------------|--------------------------------------------------|
| M1 - First reliable task    | F-01, F-02, S-01, S-02 | Both profiles, protected API, durable recovery |
| M2 - Measurable deployment  | S-03, S-04, S-05  | Retention, reconciled collector, repeat deployment |
| M3 - Controlled evidence    | S-06, S-07        | Agreed thresholds and 12 eligible comparison runs |
| M4 - Public case study      | S-08              | Public original code and complete inspectable evidence |
| Post-publication follow-up  | S-09              | Qualifying inquiries assessed separately          |

These are local phase names without dates; repository milestone creation/assignment
requires verification and explicit approval. Parallel opportunities are S-02/S-03 and
S-04/S-05 once their common prerequisites are met. No automatic agent dispatch is implied.

## Issues

### Create

Each unchecked item references its complete body and proposed fields in issues-plan.md.
All are provisional; none may execute before the review/duplicate gates below.
No parent/sub-issue relationships or assignees are proposed.

* [ ] IS001 / {{TEMP-1}} / F-01: chore(scope): confirm MVP decisions and approval gates
* [ ] IS002 / {{TEMP-2}} / F-02: test(rendering): verify both profiles in the worker container
* [ ] IS003 / {{TEMP-3}} / S-01: feat(tasks): submit, track, and retrieve an author-only PDF
* [ ] IS004 / {{TEMP-4}} / S-02: feat(recovery): recover tasks and enforce terminal attempt limits
* [ ] IS005 / {{TEMP-5}} / S-03: feat(retention): retain PDFs for 24 hours after run completion
* [ ] IS006 / {{TEMP-6}} / S-04: feat(benchmark): reconcile requests and export raw run evidence
* [ ] IS007 / {{TEMP-7}} / S-05: chore(deployment): repeat restricted online deployment
* [ ] IS008 / {{TEMP-8}} / S-06: test(baseline): measure both profiles and freeze benchmark thresholds
* [ ] IS009 / {{TEMP-9}} / S-07: test(benchmark): complete the one- and three-worker comparison
* [ ] IS010 / {{TEMP-10}} / S-08: docs(case-study): publish reproducible evidence and trade-offs
* [ ] IS011 / {{TEMP-11}} / S-09: docs(follow-up): assess qualifying implementation inquiries

## Follow-up Attention

* Select the target GitHub owner/repository; the local Git repository has no remote.
* Restore GitHub MCP authorization: get_me failed with HTTP 401, missing Authorization header.
* Search/hydrate existing open and closed issues, then replace provisional actions with
  verified Create/Update/No Change recommendations and resolve ambiguous similarities.
* Verify available labels/milestones and issue types; do not send guessed names or IDs.
* Review roadmap framing, proposed resource/library acceptance, and issue boundaries.
* Verify exact Azure offer and charge coverage and obtain provisioning consent before deployment.
* Agree baseline-dependent deadline, stability, and acceptance targets before the comparison.

## Next Step

Start local planning with `/10x-plan confirm-mvp-decision-gates`. It prepares a focused
author decision review without provisioning resources. After repository/authentication
are available, resume discovery rather than running this provisional queue directly.
Present sanitized issue bodies and obtain explicit Create/milestone approval before
remote execution; remove local tracking paths, planning IDs, and unresolved placeholders
from every outbound GitHub field. This handoff does not authorize code implementation
or cloud deployment.
<!-- markdown-table-prettify-ignore-end -->