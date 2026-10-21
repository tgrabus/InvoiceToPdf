---
title: S11 - Retrieve invoice task status
identifier: S11
description: Vertical slice for author-only lookup of recorded invoice task progress.
status: Ready for Planning
type: feature
priority: P1
depends_on:
  - S14
  - S01
---

## Story

As the Author,
I want to look up an accepted task by ID
so that I can distinguish unfinished work from successful generation without inspecting stored records directly.

## Acceptance Criteria

| ID | Rule | Example / Trigger | Expected Result |
| --- | --- | --- | --- |
| AC-01 | Lookup reports the requested task's recorded state | Query representative pending, processing and succeeded tasks by their respective IDs | Each lookup reports the current recorded state of that task, not another task |
| AC-02 | Unfinished status does not advertise a ready PDF | Query a pending task, then a processing task | Both report unfinished work and expose no ready PDF result |
| AC-03 | Successful status identifies the matching result | Query a representative succeeded task with its recorded PDF result | The response reports succeeded and identifies the PDF result belonging to that task |
