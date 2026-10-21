---
title: "ADR: Store submitted HTML in Azure Blob Storage"
description: Micro MADR for where accepted HTML input is persisted between API acceptance and worker rendering.
ms.date: 2026-10-15
ms.topic: concept
---

## Status

* Accepted on 2026-10-15 by the author.

## Context and decision drivers

*  S01 AC-01 requires the HTML and the pending task to be durably stored before a task ID is returned. AC-02 allows HTML up to 1 MB.
* The API and worker are separate processes, so the HTML must be readable by the worker across API restarts and processing retries.

## Considered options

* Blob container `inputs`, one blob per task.
* Embed the HTML in the task record (Table Storage). Property and entity size limits are too small for 1 MB.
* Embed the HTML in the queue message. The 64 KB message limit is too small.
* Pass the HTML from the API to the worker over HTTP. This couples the two and loses durability on API restart.
* Use a database. It adds a service with no benefit for write-once, read-once documents.

## Decision outcome

* Store each accepted HTML document as one blob named by task ID in the private `inputs` container.

## Consequences

* The 1 MB limit comes from API validation, not from queue or table limits.
* Orphaned blobs are possible if the API fails mid-acceptance, so orphan cleanup is required.
