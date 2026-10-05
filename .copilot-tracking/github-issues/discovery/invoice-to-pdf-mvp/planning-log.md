<!-- markdownlint-disable-file -->
<!-- markdown-table-prettify-ignore-start -->
# Discovery - InvoiceToPdf Issue Planning Log

Follow the GitHub backlog planning specification for templates, sanitization, and autonomy gates.

* Workflow: Discovery, artifact-driven (Path B)
* Date: 2026-10-02
* Repository: unresolved; local Git configuration has no remote
* Autonomy: Partial
* Previous Phase: Phase 2 - local candidate planning
* Current Phase: Phase 3 - local handoff complete; remote verification blocked

## Status

Local roadmap, eleven detailed candidates, coverage analysis, and handoff completed:
two foundations, eight MVP slices, and one post-publication follow-up. Roadmap review
status remains draft. GitHub duplicate assessment is pending, not passed.
No cloud resources, application code, GitHub issues, labels, or milestones changed.

## Discovered Artifacts and Related Files

* AT001 docs/prds/invoice-to-pdf-case-study.md - Complete - Processing; PRD v0.10 is the scope authority
* AT002 docs/architecture/solution-architecture.md - Complete - Processing; topology approved, reliability invariants
* AT003 docs/architecture/azure-infrastructure.md - Complete - Processing; proposed resource plan, not deployment consent
* AT004 docs/decisions/2026-10-01-pdf-browser-library.md - Complete - Processing; proposed Playwright ADR, selected stack recorded
* AT005 context/foundation/shape-notes.md - Complete - Related; older seven-FR seed is superseded by PRD eleven-FR mapping
* AT006 context/foundation/roadmap.md - Draft - Processing; canonical dependency-ordered roadmap

## Readiness and Framing

The roadmap skill's literal heading/regex heuristic does not match this PRD format:
the document has a vision/problem, but no US-NN headings, bullet-form FRs, or dedicated
Business Logic heading. Literal score: 1/4; this is a schema mismatch, not an empty PRD.
Content-adapted score: 3/4 (substantive vision, eleven must-have FRs with acceptance,
and declarative recovery/measurement rules); explicit Given/When/Then stories are absent.
Proceed with a draft based on those acceptance criteria rather than inventing stories.

Recommended framing: quality; first reliability proof is S-02; primary blocker is
unapproved technology/resource decisions plus subscription verification. These are
inferred recommendations awaiting review, not user-confirmed interview answers.
Baseline is documentation-only; no executable application/test/build surface exists.

## Local Hypothesis and Check

Hypothesis: durable generation followed by adversarial recovery, run-relative retention,
reconciled measurement, and controlled publication covers the PRD without adding a UI.
Discriminating check: map every FR-001..FR-011 and NFR-001..NFR-008 to a concrete candidate
acceptance criterion; verify all dependency references resolve without cycles and no
threshold or approval is silently assumed. Use editor diagnostics for newly written files.

## Remote Discovery

2026-10-02: attempted GitHub get_me before issue discovery. MCP startup failed with
HTTP 401: missing required Authorization header. No authenticated user context was obtained.
The local Git configuration also provides no target owner/repository. Do not infer the
repository from the workspace folder name or perform broad account searches.

All candidate similarity categories remain Uncertain (not assessed). Keyword groups are
recorded in issue-analysis.md. Search both open and closed issues after authentication
and repository selection; hydrate relevant matches before choosing Create/Update/No Change.
Labels, milestones, and supported issue types are unverified. No issue type will be sent
without list_issue_types. Proposed milestone names are local grouping suggestions only.

## Issue Progress

* IS001 / F-01 - Candidate complete; ready for local decision planning
* IS002 / F-02 - Candidate complete; depends on IS001
* IS003 / S-01 - Candidate complete; depends on IS001, IS002
* IS004 / S-02 - Candidate complete; depends on IS003
* IS005 / S-03 - Candidate complete; depends on IS003
* IS006 / S-04 - Candidate complete; depends on IS004, IS005
* IS007 / S-05 - Candidate complete; subscription verification and deployment approval gate
* IS008 / S-06 - Candidate complete; depends on IS006, IS007
* IS009 / S-07 - Candidate complete; baseline thresholds and available credits gate
* IS010 / S-08 - Candidate complete; depends on IS009
* IS011 / S-09 - Candidate complete; should-have after IS010, outside MVP completion gate

## Validation

* Editor diagnostics: no errors in the roadmap or four tracking files.
* Focused text checks and manual review: all FR-001..FR-011 and NFR-001..NFR-008 map
	to concrete acceptance evidence; G-004 maps to the separate should-have follow-up.
* Eleven unique Change IDs match roadmap/body/handoff entries; dependency references
	resolve and are acyclic. Parallel pairs share prerequisites without depending on each other.
* Roadmap statuses: one ready, eight proposed, two blocked; no implementation marked done.
* Guardrails retained: 12 eligible comparison runs, incomplete-batch duration exclusion,
	protected endpoints, three started attempts, run-relative retention, and shared-credit checks.
* No command-based Markdown lint or executable tests ran; this workspace has no application
	or test scaffold, and no terminal execution tool is available in this session.
* Remote duplicates, labels, milestones, issue types, and repository access remain unverified.

## Resume Checkpoint

Next local action: plan F-01 / confirm-mvp-decision-gates for author decision review.
For remote backlog creation, resume Phase 1 only after GitHub MCP authentication and
target repository are available, using keyword groups in issue-analysis.md. Carry the
existing eleven candidates forward rather than creating a fresh backlog. Under Partial
autonomy, present sanitized bodies and obtain explicit
approval before creating issues or assigning milestones. Do not interpret this
planning request as consent to deploy resources.
<!-- markdown-table-prettify-ignore-end -->