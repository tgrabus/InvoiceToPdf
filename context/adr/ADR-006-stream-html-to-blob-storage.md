---
title: "ADR: Stream submitted HTML to Blob Storage without buffering"
description: Micro MADR for the ingestion path that keeps API memory independent of request body size.
ms.date: 2026-10-15
ms.topic: concept
---

## Status

* Accepted on 2026-10-15 by the author.
* Refines [ADR-005](ADR-005-html-input-in-blob-storage.md).

## Context and decision drivers

* A 1 MB request materialized as a string or byte array therefore creates a large allocation that remains live while the request is processed.
* At high request rates with 1 MB or larger bodies, this risks out-of-memory failures.

## Considered options

* Stream the raw request body to a block blob and enforce the 1 MB limit while reading.
* Keep buffering the body as a string with a smaller limit.
* Buffer to a temporary file, then upload.

## Decision outcome

* Accept the HTML as a raw `text/html` request body and stream it directly to a block blob without buffering it in memory.
* Enforce the 1 MB limit while reading, and commit the blob only on success, so rejected or aborted uploads leave nothing behind.
* Bound concurrent submissions and return `429` or `503` when the limit is exceeded.

## Consequences

* API memory per request no longer depends on body size.
* The JSON request body is replaced by a raw HTML body.
* Streaming does not remove bandwidth or Storage throughput limits; set capacity from load tests.
