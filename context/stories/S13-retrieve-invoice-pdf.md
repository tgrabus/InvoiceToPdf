---
title: S13 - Retrieve a generated invoice PDF
identifier: S13
description: Vertical slice for protected task-specific PDF download and visual inspection.
status: Ready for Planning
type: feature
priority: P1
depends_on:
  - S14
  - S12
  - S11
---

## Story

As the Author,
I want to download and visually inspect the PDF for a completed invoice task
so that I can inspect it without waiting for unrelated tasks or run completion.

## Acceptance Criteria

| ID | Rule | Example / Trigger | Expected Result |
| --- | --- | --- | --- |
| AC-01 | Download returns the requested task's document | Download the identified result of a succeeded task with valid author access | Exactly one PDF is returned and it belongs to the requested task |
| AC-03 | The downloaded invoice is visually correct | Open the downloaded sample and compare it with the agreed fixture | The PDF opens and visually matches the fixture |
