---
title: S12 - Process a single-page invoice task
identifier: S12
description: Vertical slice from accepted invoice work to a durably recorded generated PDF result.
status: Ready for Planning
type: feature
priority: P1
depends_on:
  - S01
  - S11
---

## Story

As the Author,
I want to see an accepted single-page invoice task reach successful generation with a real stored PDF
so that it does not remain pending indefinitely.

## Acceptance Criteria

| ID | Rule | Example / Trigger | Expected Result |
| --- | --- | --- | --- |
| AC-01 | Accepted work enters processing | Start background processing of an accepted pending single-page task | The task enters processing and that state is observable through status lookup |
| AC-02 | Processing produces the agreed invoice | Render the accepted fixed synthetic invoice and inspect its stored result | A real readable one-page PDF exists and matches the agreed fixture, not a stubbed document; visual inspection through download belongs to [S13](../S13/S13-retrieve-invoice-pdf.md) |
| AC-03 | Success requires an existing task-specific PDF | Complete generation and query the task's status | Succeeded is reported only after its real PDF is stored; the reported result identifies that PDF |
