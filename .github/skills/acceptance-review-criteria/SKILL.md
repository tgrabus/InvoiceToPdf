---
name: acceptance-review-criteria
description: Review gates and verdict rubric for a story or its implementation plan. Use when reviewing, approving or self-checking a story or plan before implementation starts.
---

# Acceptance Review Criteria

Formal gate definitions and verdict rubric for story and plan reviews.

## Steps

1. **Pick the scope.** Story → R1–R6. Plan → R7–R11, with its story as input.
2. **Apply every gate in scope.** Each gate ends as pass or with findings that cite a location. Mark a gate not applicable only with a stated reason.
3. **Report** the findings table and verdict below. Edit nothing.

Done when every gate in scope has a pass, a reasoned not-applicable, or a located finding.

## Story gates

### R1 — Traceability · BLOCKER

- Every PRD requirement in the roadmap row appears in `Requirement Traceability`.
- Every AC traces to at least one requirement.
- Fail: a requirement with no AC, or a speculative AC with no requirement.

### R2 — Edge cases · HIGH

- Every `Domain Examples` row is closed by an AC, or by a data row of one.
- Every failure the PRD names has an AC.
- Fail: an example or PRD-named failure left open.

### R3 — Business language · BLOCKER

- Gherkin uses glossary terms, read as the actor would.
- A contract the story itself defines (route, status code, response shape) is exempt.
- Fail: code identifiers, protocol, storage, framework or serialization terms in steps.

### R4 — Testable steps · HIGH

- Concrete values, one `When`, a `Then` the actor can observe.
- Two engineers implementing a step independently would produce the same behaviour.
- Fail: placeholder values such as "valid input", several actions in one `When`, a `Then` on internal state.

### R5 — Seams · BLOCKER

- Every AC has at least one seam in `Test Seams`, naming a test project from the testing strategy.
- The seam's doubles leave the component producing the asserted outcome real.
- Fail: an AC without a seam, an unknown test project, an outcome produced by a double.

### R6 — Scope · MEDIUM

- Every `Out of Scope` item names its owning story or roadmap entry.
- The body stays within the `write-story` line limit and describes behaviour, not classes, folders or flow.
- Fail: an orphan exclusion, an oversized body, implementation description.

## Plan gates

### R7 — Plan completeness · HIGH

- Every story AC maps to a plan task naming its test project and entry point (handler, endpoint or port).
- Fail: an AC with no task, a task with no entry point.

### R8 — Entry boundary · BLOCKER

- Each test enters at the lowest seam in the testing strategy that observes the asserted outcome.
- A use case new to this story gets a test entering at its handler, beyond any host-level test.
- An adapter test enters through the port it implements.
- Fail: a new use case covered only through a host, a test entering an internal class.

### R9 — Walking skeleton · HIGH

- The first phase drives each major flow end to end through real composition before lower-level tests widen coverage.
- A flow whose skeleton already exists in an earlier story reuses it.
- Fail: no skeleton, or a skeleton faking its own wiring.

### R10 — No double coverage · HIGH

- Each behaviour is asserted at one seam.
- A test for an extracted rule needs a stated reason: a branch no AC can reach, or an input grid too large for ACs (over ~10 cases, parameterised).
- Host-level tests cover the skeleton and contract mapping only.
- Fail: one AC asserted at two seams without reason; tests of constructors, value objects or DTOs.

### R11 — ADR conformance · BLOCKER

- The plan contradicts no accepted ADR.
- A new architectural choice (dependency, module boundary, hosting, persistence) cites an ADR.
- Fail: a contradiction, or an architectural choice made inside the plan.

## Verdict

| Findings | Verdict |
| --- | --- |
| Any BLOCKER | `rejected` |
| Any HIGH or MEDIUM, no BLOCKER | `changes_requested` |
| None | `approved` |

## Report

```markdown
| Gate | Severity | Location | Finding | Fix |
| --- | --- | --- | --- | --- |
| R4 | HIGH | Sxx-slug.md AC-02 | `Then` asserts internal state | Assert the status the Author sees |

Verdict: changes_requested
Not applicable: R9 (reason)
```
