---
name: write-story
description: Turn a roadmap story into a short, reviewable story spec in context/changes/Sxx/. Use when the user asks to write, draft, specify or detail a story, or names a roadmap placeholder such as "write S04".
---

# Write Story

Produce one story file that an implementing agent can follow without guessing. The story is the spec. Do not create separate spec, plan or todo files.

## Inputs

1. The story row in `context/roadmap.md`: ID, outcome, dependencies, PRD requirements.
2. The linked requirements in `context/prd.md`.
3. `GLOSSARY.md`, ADRs in `context/adr/` that touch the area, and the stories named in dependencies.
4. [story-template.md](story-template.md).

Look up facts yourself. Ask the user only for decisions.

## Process

1. **Classify the story.**
   - Follows an existing pattern: body limit 60 lines. Omit `Interfaces`.
   - Creates a new module boundary: body limit 100 lines. Include `Interfaces`.
   - Needs an architectural choice: stop. Tell the user to write an ADR first.
2. **Interview in rounds.** Ask only the open decisions. Number each question and give your recommended answer, so "yes" accepts it. Ask each round's questions together. Stop after 3 rounds; carry anything left to `Open Questions`. Cover:
   - concrete example values for the domain examples table
   - which failure cases matter (default: only those the PRD names)
   - constraints the implementation could break
   - test seams and which ACs each covers
   - the reference story or code to copy
3. **Write** `context/changes/Sxx/Sxx-<slug>.md` from the template.
4. **Update** the roadmap row: link the file and set status `Draft`. Only the user sets `Ready for Planning`.
5. **Report** in chat only: the file link, a `Decisions I made` list of 5 to 10 bullets, and the open questions. Do not summarize the story.

## Writing rules

- Use tables, Gherkin and bullets. No paragraphs.
- One fact per bullet.
- Every AC traces to a PRD requirement. Add no speculative ACs.
- Use concrete values in examples and Gherkin, not placeholders such as "valid input".
- Every line is testable, a scope boundary, or a constraint. Delete anything else.
- Do not describe classes, folders, flow or rationale. Leave routes, response shapes and status codes to planning unless the story defines a contract.
- Link to PRD, ADRs and other stories. Do not repeat their content.
- Put each excluded behaviour in `Out of Scope` with the story that owns it.
- Use glossary terms exactly.
- When unsure, add an open question. Do not guess.
- Stay under the body line limit. If you cannot, the story is too big: propose a split.

## Done when

- Every PRD requirement in the roadmap row appears in `Requirement Traceability`.
- Every AC has at least one seam in `Test Seams`.
- The body is within the line limit.
