---
name: craft-discipline
description: Use when a change looks finished and is about to be committed, or a phase has just turned green — the self-check the software-engineer runs before claiming the work is done. Not a review contract. The reviewer verifies artifacts independently.
---

# Craft Discipline

## Overview

12 self-discipline checkpoints for the `software-engineer`.
Run before every commit.

**What this skill is NOT:** a review contract. The reviewer does not read
this skill. It audits artifacts independently through its own gates.

## Checkpoints

Execute in order. Each checkpoint must pass before proceeding.

### C1 — Unit tests pass

```powershell
.\tools\checks\unit-tests.ps1
```

Zero red tests. Zero ignored tests. Exit code 8 means a test project has no matching tests.

### C2 — Build passes

```powershell
.\tools\checks\build.ps1
```

All projects compile without warnings.

### C3 — Static analysis passes

Verify that the linter/analyzer reports no new findings.

### C4 — No skipped tests or placeholder assertions

No `Skip =`, `#if false`, commented-out tests, `Assert.Fail()`, `Assert.True(false)`
or `throw new NotImplementedException()` in tests or production code.
Skipped tests and placeholder assertions are both theater —
they pass the build but assert nothing.

### C5 — No mocks in Domain/Application

In this solution, `Features/<Feature>` use cases are the Application layer.

Check UnitTest files:
- No `A.Fake<>()`, `Mock<>()`, `Substitute.For<>()`
  on a Domain or Application type.
- Mocks allowed ONLY on output gateways (repositories, external services).

### C6 — Business language verified

Test names, variables and assertions use terms from `context/prd.md`.
Test names follow Given-When-Then. No `test1`, `data`, `ProcessData`.

### C7 — Conventional commit format

Use `git commit -s` with `type(feature): subject`, e.g.
`test(loyalty-discount): cover expired membership`. For a known issue, end the
body with `Refs: #N` for intermediate work or `Closes #N` (no colon) only when the whole
issue is genuinely finished and all required gates pass. Omit the issue line
when unknown.

### C8 — Object Calisthenics on Domain

Verify the 9 rules (see [references/object-calisthenics.md](references/object-calisthenics.md)).
Applicable to Domain code only.

### C9 — Parametrize Variations

Multiple input variants for the same behavior MUST be a single parameterized test
(`[Theory]/[InlineData]` in .NET, `@ParameterizedTest` in Java, `pytest.mark.parametrize` in Python),
not duplicated test methods. One test method per behavior, one row per case.

### C10 — Integration tests pass

```bash
dotnet test --filter "Category=Integration"
```

### C11 — Architecture tests pass

```bash
dotnet test --filter "Category=Architecture"
```

### C12 — No test weakening

Review the diff for removed or weakened assertions. Change an assertion only when the required behavior changed; add coverage for the new behavior and explain the change in the story or commit.

## When to Execute

| Moment | Checkpoints |
| --- | --- |
| A test turns green | C2 |
| Before commit | C1–C12 |
| Documentation-only change | C7 |

Run `.\tools\verify.ps1` from PowerShell to run both checks. The Copilot Stop hook calls the
same script with `-CopilotHook`. It blocks once on failure and asks the agent to rerun
verification after fixing the issue instead of looping.

## On Failure

- Fix a failing checkpoint before committing.
- Never skip, ignore or weaken a test to pass a checkpoint.
- After 3 failed attempts on the same checkpoint, revert to the last green state and ask the user.

## References

- [Test Theater Patterns](references/test-theater-patterns.md)
- [Object Calisthenics](references/object-calisthenics.md)
