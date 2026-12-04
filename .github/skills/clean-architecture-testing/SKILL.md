---
name: clean-architecture-testing
description: Use when writing, modifying, or reviewing tests — project and folder layout, boundary and test-double selection (in-memory fakes, mocks, containers, app host), Category traits, Given-When-Then naming, and architecture rules.
---

# Clean Architecture Testing

## Overview

Defines **where** to test and **with which doubles** in a Clean Architecture solution. 

**Core principle:** every test enters through **one boundary** and asserts at the next boundary.

## The Iron Rule for Domain Tests

**Default = Application-level acceptance test.** Do NOT write Domain tests by default.

Extract a Domain test ONLY when a business rule:
- Has complex invariants or a large edge-case matrix, AND
- Is extracted into a reusable Policy / Domain Service / Specification.

**NEVER test directly:**
- Constructors (unless they enforce complex invariants)
- Simple value objects (covered by usage in Application acceptance tests)
- Getters / setters / DTOs / ViewModels / passive data structures

A test asserting `new PolicyNumber("abc").value == "abc"` is noise. It tests the compiler, not behavior.

## Test Project Organization

**Rule: exactly two test projects per bounded context**, regardless of language.

| Test project | Targets | Contains |
|---|---|---|
| `<Context>.UnitTests` | Domain + Application | Domain unit tests (rare, extracted rules) + Application acceptance tests (mocks on output gateways, in-memory fakes) |
| `<Context>.IntegrationTests` | Infrastructure + API + Architecture | Infrastructure integration tests (real containers), API end-to-end tests (in-process app host), architecture tests |

### Per-language mapping

| Ecosystem | `UnitTests` project | `IntegrationTests` project |
|---|---|---|
| .NET | `tests/<Context>.UnitTests/` csproj | `tests/<Context>.IntegrationTests/` csproj |
| TypeScript / Node | `tests/units/` folder | `tests/integrations/` folder |

### Multi-context solutions

One pair per bounded context.

### Cross-context end-to-end project

One solution-level project, `<Solution>.E2E.IntegrationTests`, may exist outside the per-context pairs. It holds only journeys that span more than one context and boots the whole system through the orchestrated host. Anything a single context can prove alone belongs in that context's `IntegrationTests`.

### Test folder naming

Test class folders and namespaces are named after the **feature or behavior** under test — never
after the GitHub issue, story ID, or sprint.

| Wrong | Right |
|---|---|
| `EligibilityCheck/STORY-42/` | `EligibilityCheck/` |
| `tests/OrderSubmission/issue-105/` | `tests/OrderSubmission/` |
| `PlaceOrder/Sprint3/` | `PlaceOrder/` |

One folder per feature or bounded behavior. The folder name answers "what does this test?"
not "which ticket created it?"

Place feature tests under `Features/<Feature>/`, adapter and host tests under `Infrastructure/<Concern>/`, architecture rules under `Architecture/`, and reusable fakes/fixtures under `Shared/`.

### Test naming and structure

- Tag every test class with `[Trait("Category", "<Category>")]` matching the boundary table.
- Name every test `Given<Context>_When<Action>_Then<Outcome>`.
- Structure every test body as Arrange-Act-Assert, marked with `// Arrange`, `// Act` and `// Assert` comments.

### Forbidden combinations

| Wrong | Why |
|---|---|
| Single test project mixing unit + integration | Slow tests pollute the fast loop; developers start skipping the suite |
| Splitting by production layer (`*.Domain.Test`, `*.Application.Test`, …) | Explodes project count, fights the boundary policy |
| End-to-end app host test in `UnitTests` | API tests need full composition — belong in `IntegrationTests` |
| Real container (DB / broker) in `UnitTests` | Breaks the <1 s suite promise |
| Architecture scanner test in `UnitTests` | Architecture tests are a CI gate, not a development loop |
| Third test project in a context outside `UnitTests` / `IntegrationTests` | Creates a blind spot outside the two-speed suite; only solution-level `<Solution>.E2E.IntegrationTests` exists outside per-context pairs |
| Single-context test in the E2E project | Boots the whole system to prove what one context's `IntegrationTests` proves faster |

## Testing Strategy by Boundary

| Boundary | Test type | Category | Entry point | Doubles | Target speed | When to write |
|---|---|---|---|---|---|---|
| **SharedKernel** | None | — | — | — | — | Never (interfaces + base classes, no logic) |
| **Domain** | Pure unit (rare) | `Unit` | Policy / Domain Service / Specification | None (real objects) | <10 ms | Only for extracted complex rules |
| **Application** | Acceptance (sociable) | `Unit`, `Acceptance` | Command / Query handler or UseCase | Mocks on output gateways, hand-written in-memory fakes for stateful reuse | <100 ms | **Default** — one per Gherkin scenario |
| **Infrastructure** | Integration | `Integration` | Gateway adapter (repository, read service, message handler) | Real I/O via containers (DB, broker); external APIs via HTTP / contract mock server | 1-5 s | One per adapter contract |
| **API** | End-to-end | `Integration` | HTTP endpoint via in-process app host | Real internal stack; HTTP / contract mock server for downstream externals | 1-5 s | Walking skeleton + one happy path per endpoint |
| **Architecture** | Static analysis | `Architecture` | Assembly / module scan | None | <1 s | One rule per constraint, CI gate |
| **Cross-context E2E** | Journey | `E2E` | Orchestrated host (E2E project) | Whole system, real dependencies | 10 s+ | Only journeys spanning more than one context |

## Doubles Policy (by role, not by library)

| Role | Use for | Never for |
|---|---|---|
| **Real domain object** | Always, at every layer that touches Domain | — |
| **Mock / stub on output gateway** | Output gateways at Application level (repository, dispatcher, external service interfaces) | Domain objects, Application handlers |
| **Hand-written in-memory fake** | Reusable across many Application tests, stateful scenarios | One-off single-test cases |
| **Real container** (DB, broker) | Infrastructure adapter tests exclusively | Application or Domain tests |
| **HTTP / contract mock server** (for external APIs / brokers) | Infrastructure adapter tests against externals; API E2E with downstream externals (via DI overrides) | Internal domain logic, Application handlers |
| **In-process app host** (boots one context's API) | Single-context API end-to-end tests exclusively | Application, Domain, Infrastructure, cross-context journeys |
| **Orchestrated host** (boots all contexts + dependencies) | Cross-context E2E journeys exclusively | Single-context behavior |
| **Architecture scanner** | Architecture tests | Any behavioral test |

Pick one mocking library per solution and stick to it. Same for the app host factory. Mixing libraries across tests is a smell.

## Decision Tree — Which Test Boundary?

```mermaid
flowchart TD
    change{"What is the change?"}
    usecase["Use case orchestration<br/>(load/save/publish)"]
    gateway["Gateway adapter<br/>(DB, HTTP, broker)"]
    http["HTTP endpoint wiring"]
    rule["Complex reusable rule<br/>(many edge cases)"]
    boundary["Layer boundary rule"]
    journey["Multi-context journey"]
    app_test["Application acceptance test<br/>(mocks on output gateways)"]
    infra_test["Infrastructure integration test<br/>(real container / HTTP or contract mock)"]
    api_test["API end-to-end test<br/>(in-process app host)"]
    domain_test["Domain unit test<br/>(pure)"]
    arch_test["Architecture test<br/>(static scan)"]
    e2e_test["Cross-context E2E test<br/>(orchestrated host)"]

    change --> usecase --> app_test
    change --> gateway --> infra_test
    change --> http --> api_test
    change --> rule --> domain_test
    change --> boundary --> arch_test
    change --> journey --> e2e_test
```

Extended tree with tie-breakers: [doubles-decision-tree.md](references/doubles-decision-tree.md).

## Anti-Patterns

| Anti-pattern | Fix |
|---|---|
| Testing `new ValueObject(x).value == x` | Delete. Covered by usage in Application test. |
| Mocking a domain object | Use the real aggregate. Mock only output gateways. |
| Real container in an Application-level test | Move to Infrastructure layer or use an in-memory fake. |
| Shared mutable state in a container across tests | Share the container via collection fixture for speed, but isolate state per test (unique keys/containers/schemas or reset between tests). |
| In-process app host used to test a handler | Switch to an Application-level test with mocks. |
| No architecture test guarding layer references | Add the rule. Layer discipline must be enforced by CI, not reviews. |
| Architecture test that only forbids internal `Infrastructure` namespaces | Also forbid external I/O SDKs and web frameworks in `Domain` and use cases (or allow-list `System.*` + `Domain`), because a single-project host shares all NuGet packages across namespaces. |
| In-memory fake DB provider used as Infrastructure test | Infrastructure tests MUST use the real provider via real container. In-memory providers silently accept invalid SQL. |
| One acceptance test covers 5 rules | Split: one Gherkin scenario = one test. |
| Duplicating acceptance coverage with a Domain test on the same rule | Delete the Domain test unless the rule was extracted. |

## Red Flags — STOP

These thoughts signal you're about to violate the policy:

- "I'll add a quick test on this constructor for safety."
- "Let me mock this aggregate to simplify the test."
- "I need an in-memory DB provider here because real containers are slow."
- "This handler test needs a real DB to verify my query."
- "Architecture tests slow down the build — I'll skip them."
- "A Domain test per value object will bump coverage."

**All of these mean: stop and re-read the table.** Coverage is not the goal. Behavior at the correct boundary is.

## References

- [doubles-decision-tree.md](references/doubles-decision-tree.md) — extended decision tree with tie-breakers
