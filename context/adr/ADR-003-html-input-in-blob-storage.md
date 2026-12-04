---
title: "ADR: Stream submitted HTML into Azure Blob Storage"
description: Micro MADR for where accepted HTML input is persisted and how it is ingested between API acceptance and worker rendering.
ms.date: 2026-12-04
ms.topic: concept
---

## Status

* Accepted on 2026-10-15 by the author.

## Context and decision drivers

* The API and worker are separate processes, so the HTML must be readable by the worker across API restarts and processing retries.
* A 1 MB request materialized as a string or byte array creates a large allocation that remains live while the request is processed. At high request rates, this risks out-of-memory failures.

## Considered options

* Store the HTML as one blob per task in a blob container `inputs`.
* Embed the HTML in the task record (Table Storage). Property and entity size limits are too small for 1 MB.
* Embed the HTML in the queue message. The 64 KB message limit is too small.
* Pass the HTML from the API to the worker over HTTP. This couples the two and loses durability on API restart.
* Use a database. It adds a service with no benefit for write-once, read-once documents.
* For ingestion: stream the raw request body to a block blob, buffer the body as a string with a smaller limit, or buffer to a temporary file and then upload.

## Decision outcome

* Store each accepted HTML document as one blob named by task ID in the private `inputs` container.
* Accept the HTML as a raw `text/html` request body and stream it directly to a block blob without buffering it in memory.
* Enforce the 1 MB limit while reading, and commit the blob only on success, so rejected or aborted uploads leave nothing behind.
* Bound concurrent submissions and return `429` or `503` when the limit is exceeded.

## Consequences

* The 1 MB limit comes from API validation, not from queue or table limits.
* API memory per request does not depend on body size.
* A committed blob becomes orphaned if the API fails before the task record is stored, so orphan cleanup is required.
* Streaming does not remove bandwidth or Storage throughput limits; set capacity from load tests.
