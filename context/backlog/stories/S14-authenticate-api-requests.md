---
title: S14 - Authenticate API requests
identifier: S14
description: Cross-cutting slice that protects every author-facing endpoint with the single API token.
status: Done
type: feature
priority: P1
depends_on: []
---

## Story

As the Author,
I want to use one API token to reach any task endpoint
so that access remains limited to me and every future endpoint is protected by default.

## Acceptance Criteria

| ID | Rule | Example / Trigger | Expected Result |
| --- | --- | --- | --- |
| AC-01 | A request without a valid token is rejected | Call a task endpoint with a missing token, then an invalid token | Both requests are rejected, no data is read or changed and no protected result reference is revealed |
| AC-02 | A request with a valid token reaches the endpoint | Call a task endpoint with the valid token over HTTPS | The endpoint's normal outcome is returned |
| AC-03 | New endpoints are protected by default | Add an endpoint without declaring any access rule | The endpoint rejects tokenless requests, and an automated check fails if any endpoint is anonymous |
