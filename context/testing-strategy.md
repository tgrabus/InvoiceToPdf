# Testing Strategy

Test each behavior at the narrowest boundary that can prove it. Enter through the boundary's supported entry point and assert its result or observable effect. Testing a helper does not prove that the use case, endpoint, or worker calls it.

## Choose the boundary

Default to use-case acceptance for business behavior. Use theory data for inputs with the same expected outcome. Add tests at other boundaries only for distinct evidence.

| Test type | Category | Entry point | Evidence |
| --- | --- | --- | --- |
| Use-case acceptance | `Unit`, `Acceptance` | Use case with real business objects and substituted output ports | Result or observable effect, such as a saved task or queued message |
| Domain unit | `Unit` | Domain behavior, not passive data or trivial accessors | Complex invariant or edge case; use-case acceptance proves the rule is used |
| Adapter integration | `Integration` | Real adapter through its application port | Protocol or provider contract, such as blob storage or HTTP request and response mapping |
| Hosted integration | `Integration` | HTTP or worker entry point through the real host | Wiring and delivery: routing, auth, response mapping, or acknowledgement |
| End-to-end | `E2E` | Public API through Aspire AppHost | Critical user outcome requiring Tasks, Renderer, and storage together |
| Architecture | `Architecture` | Compiled code, including external SDK references | Module isolation, slice conventions, and dependency direction; not runtime wiring |

## Choose the dependency

```mermaid
flowchart TD
    subject{"What boundary does the test cross?"}
    domain_obj["Domain object or policy"]
    handler["Application handler or use case"]
    gateway["Gateway adapter"]
    endpoint["HTTP endpoint or worker entry point"]

    subject -->|Pure business rule| domain_obj
    subject -->|Orchestration| handler
    subject -->|I/O contract| gateway
    subject -->|Delivery or wiring| endpoint

    domain_obj --> d_out["Use real domain objects. No doubles."]
    handler -->|Fixed response or failure| h_stub["Stub the output port."]
    handler -->|Stateful behavior| h_fake["Use an in-memory fake."]
    handler -->|Interaction is the required outcome| h_mock["Verify the call through the output port."]
    gateway -->|Azure Storage| g_storage["Run the real adapter with Azurite via Testcontainers."]
    gateway -->|HTTP| g_http["Run the real adapter against a controlled HTTP server."]
    endpoint --> e_out["Run the real host composition. Replace only dependencies outside the behavior under test."]
```

## Verify production wiring

- When changing an endpoint, worker entry point, or registration, check that a hosted test reaches the intended use case through the production composition root.
- When changing an adapter contract, exercise the real adapter. If a hosted test replaces that adapter, it cannot prove the production binding. Cover that binding with a hosted or end-to-end test that leaves it in place.

## Test Project Organization

**Rule: at most two test projects per bounded context**

| Test project | Targets | Contains |
|---|---|---|
| `<Context>.UnitTests` | Domain + Application | Domain unit tests (rare, extracted rules) + Application acceptance tests (mocks on output gateways, in-memory fakes) |
| `<Context>.IntegrationTests` | Infrastructure + API + Architecture | Infrastructure integration tests (real containers), API end-to-end tests (in-process app host), architecture tests |

Share expensive fixtures where useful, but isolate mutable state per test with unique identifiers or resources, or reset it between tests. Tests must not depend on execution order.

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

### Test naming and structure

- Tag every test class with `[Trait("Category", "<Category>")]` matching the test type table.
- Name every test `Given<Context>_When<Action>_Then<Outcome>`.
- Structure every test body as Arrange-Act-Assert, marked with `// Arrange`, `// Act` and `// Assert` comments.
