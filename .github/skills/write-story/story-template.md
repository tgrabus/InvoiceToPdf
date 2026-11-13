---
title: Sxx - {Outcome in the Author's words}
identifier: Sxx
description: "{One line: vertical slice for ...}"
status: Draft
type: feature
priority: P1
depends_on:
  - Syy
---

## Story

As the {actor},
I want {capability},
so that {observable benefit}.

## Domain Examples

| {Input} | {Precondition} | Expected outcome |
| --- | --- | --- |
| `{concrete value}` | {state} | {observable result} |

## Acceptance Criteria

### AC-01: {Behaviour}

```gherkin
Given {concrete precondition}
When {single action}
Then {observable outcome}
```

## Out of Scope

* {Behaviour} belongs to [Szz](../Szz/Szz-slug.md).
* No tests for {edge case not named by the PRD}.

## Technical Notes

* {Constraint or invariant the agent could easily break.}
* {Contract details} are planning decisions. The observable outcomes above are fixed.

## Interfaces

<!-- Only when the story creates a new module boundary. Otherwise delete this section. -->

* `{Signature or contract shape}`: {one-line purpose}.

## Test Seams

| Seam | Covers | Does not cover |
| --- | --- | --- |
| {Test project and host, for example API integration with real persistence} | AC-01 | {What this seam leaves to another seam} |

Budget: one test per AC per listed seam. Domain example rows may run as data rows of the same test. No other tests.

## Reference

* Follow the pattern of [Sxx](../Sxx/Sxx-slug.md): `{src path}` and `{tests path}`.

## Dependencies

* [Syy](../Syy/Syy-slug.md) provides {what this story relies on}.

## Requirement Traceability

| Requirement | Covered by |
| --- | --- |
| FR-xxx | AC-01 |

## Open Questions

* {Unresolved decision. Delete the section when empty.}
