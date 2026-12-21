---
status: accepted
date: 2026-12-21
scope: [tasks]
---

# ADR-008: Deny-by-default endpoint access

## Context

- NFR-001 requires every endpoint to reject requests without a valid author token, and new endpoints to be protected by default.
- The only user is the author. There are no roles or user accounts.
- The API is reachable online (G-01), so network placement alone cannot protect it.
- A developer can add an endpoint and forget to declare its access rule.

## Decision

Require authentication for every endpoint through one global fallback policy.

- Endpoints do not declare access rules. The fallback policy applies to every endpoint without one.
- An endpoint becomes anonymous only through an explicit opt-out.
- Opt-outs are limited to two kinds of operational endpoints that expose no task data: health probes and the development-only API description. Feature endpoints never opt out.
- Requests carry a self-contained signed token. The API validates its signature, issuer, audience, and expiry, and returns no validation details on failure.
- Internal service-to-service calls are out of scope here.

## Alternatives Considered

### Explicit authorization on each endpoint

- Pros: Access is visible where the endpoint is declared.
- Cons: A forgotten declaration silently exposes the endpoint.
- Rejected: Fails the protected-by-default requirement.

### Network restriction only

- Pros: No token handling.
- Cons: The service must be reachable online, and the network does not identify the caller.
- Rejected: Does not meet NFR-001.

### External identity provider with user accounts

- Pros: Standard sign-in, revocation, and room for more users.
- Cons: Setup and operating overhead for a single author.
- Rejected: No need for multiple users.

## Consequences

- New endpoints are protected without any action.
- Each anonymous endpoint is an explicit, reviewable exception. Keep an automated check that fails when an endpoint outside the allowed opt-outs is anonymous.
- Token issuance and key rotation are manual, which suits a single author.

## References

- [PRD](../prd.md)
- [ADR-004](ADR-004-colocate-renderer-api-and-chromium.md)
