# Boundary Enforcement Principle

## Definition

Clean Architecture dependency rules separate use cases from adapters.
Test business behavior through its public use case boundary.
Assert at the next visible boundary: the return value or an effect captured through an application interface.
A direct test of an internal class does not prove the use case works.
Domain, delivery, and adapter tests enter through their own public boundaries.

---

## Use Case Test Flow

```mermaid
flowchart LR
    Test["Use case test"] -->|calls| UseCase["Use case"]
    UseCase -->|returns| Result
    UseCase -->|calls| Interface["Application interface"]
    Interface --> Double["Test double"]
```

The test asserts the result or an effect captured by the test double. Domain logic is internal to this flow.

---

## What Is a Use Case Boundary?

The use case boundary is the public entry point for a business operation, such as `Handle(command)` or `Execute(request)`.
It is a logical boundary, not a required project or folder.
Name this boundary in the test plan so acceptance tests cannot bypass it.

---

## TBU — Tested But Unwired

A TBU defect occurs when:

1. A unit passes in isolation ✅
2. The same unit is **not wired** through the real composition root ❌
3. The integration test never exercises the wiring

Result: production code that is tested but never reached by real traffic.

### TBU Detection Checklist (run after GREEN)

- [ ] Does a hosted test reach the intended use case through its public entry point and the real composition root?
- [ ] Does an integration test exercise the real adapter through its application interface?
- [ ] If a hosted test replaces an adapter, does another hosted or end-to-end test verify its production binding?

### TBU Prevention

| Test scope          | What it proves                                                   |
| ------------------- | ---------------------------------------------------------------- |
| Use case            | Business behavior through the use case boundary                  |
| Adapter integration | A real adapter fulfills its application interface                |
| Hosted integration  | Delivery and DI wiring reach the use case                        |
| End-to-end          | Required components work together through a public entry point   |
| Architecture        | Dependency rules; static analysis does not prove DI registration |

---

## Correct vs Incorrect Test Entry Points

### Correct — use case test

```csharp
var result = await useCase.Handle(new CheckEligibilityCommand(driverId));
Assert.True(result.IsEligible);
```

### Correct — domain test entry point

```csharp
var decision = EligibilityPolicy.Evaluate(profile);
Assert.Equal(EligibilityDecision.Eligible, decision);
```

A domain test proves the policy's behavior; it does not count as use case coverage.

### Incorrect — claiming use case coverage from a domain test

```csharp
var driver = new Driver(id, licenceNumber, accidents: 0);
Assert.True(driver.IsEligible());
```

This bypasses the use case.

### Incorrect — using an infrastructure adapter in a use case unit test

```csharp
var repository = new EligibilityRepository(dbContext);
var result = await repository.FindByDriverId(driverId);
Assert.NotNull(result);
```

Test the real adapter separately at the integration scope.

---

## Application Interface (Output Port)

Here, an application interface is an outbound contract owned by the application and implemented by an adapter.

Use a test double to capture effects in a use case test. Test the real adapter against the interface in an integration test.

---

## Summary

| Test scope | Entry point | Assertion point |
|---|---|---|
| Use case acceptance | Public use case method | Return value or effect captured through an application interface |
| Domain unit | Public policy or function | Return value |
| Adapter integration | Application interface | Return value or observable effect of the real adapter |
| Hosted integration | HTTP endpoint, message consumer, or other delivery entry | Response or resulting state |
| End-to-end | Public system entry point | User-visible outcome |
| Architecture | Compiled code | Dependency rules |
