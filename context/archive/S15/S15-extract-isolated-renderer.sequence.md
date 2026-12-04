---
title: S15 happy-path sequence
description: Proposed worker flow through an isolated rendering API to a durably stored PDF and recorded success.
---

# S15 happy-path sequence

This diagram describes the proposed processing flow for
[S15](S15-extract-isolated-renderer.md) under
[ADR-004](../../adr/ADR-004-colocate-renderer-api-and-chromium.md). It adapts the
[S12 sequence](../S12/S12-process-single-page-invoice.sequence.md) to the new
rendering boundary. It starts with an accepted task: its status is Pending,
its HTML is durably stored, and its task ID is queued.

```mermaid
sequenceDiagram
    autonumber
    participant Queue as Queue Storage (pdf-tasks)
    box Storage worker container
        participant Worker
        participant Process as ProcessTaskUseCase
    end
    participant Tasks as Table Storage (tasks)
    participant Inputs as Blob Storage (inputs)
    box Isolated renderer container
        participant Renderer as Rendering API / Playwright
        participant Chromium as Chromium (loopback CDP)
    end
    participant PDFs as Blob Storage (pdfs)

    Note over Renderer,Chromium: Container owns Chromium startup, readiness and shutdown
    Note over Renderer,Chromium: No storage credentials, dependency secrets, sensitive shared volumes or dependency-access identity
    Note over Renderer,Chromium: Network restrictions enforced outside the rendering process

    Note over Worker,PDFs: S15: process the accepted task through the rendering API
    Worker->>Queue: Receive message
    Queue-->>Worker: Task ID and acknowledgement details
    Worker->>Process: HandleAsync(command, cancellationToken)
    Process->>Tasks: Find task by ID
    Tasks-->>Process: Pending task
    Process->>Tasks: Update status to Processing
    Tasks-->>Process: Processing durably recorded

    Process->>Inputs: Open accepted HTML by task ID
    Inputs-->>Process: HTML stream
    Process->>Renderer: HTTP request with accepted HTML and rendering options
    Note over Process,Renderer: Route, schema, addressing, access controls and timeout policy remain planning decisions
    Renderer->>Chromium: ConnectOverCDPAsync(http://127.0.0.1:9222)
    Chromium-->>Renderer: Local browser connection
    Renderer->>Chromium: Create fresh context and page with document protections
    Note over Renderer,Chromium: JavaScript, service workers and downloads disabled<br/>Offline mode enabled<br/>Routed requests aborted
    Renderer->>Chromium: SetContentAsync(HTML), wait for load and document.fonts.ready
    Renderer->>Chromium: PdfAsync(rendering options)
    Chromium-->>Renderer: PDF bytes
    Renderer->>Chromium: Dispose document context
    Chromium-->>Renderer: Context disposed
    Renderer-->>Process: HTTP success with binary PDF

    Process->>PDFs: Upload PDF as {taskId:N}.pdf
    PDFs-->>Process: PDF durably stored
    Process->>Tasks: Persist Succeeded and internal PdfBlobName
    Tasks-->>Process: Success and PDF association durably recorded
    Process-->>Worker: Success
    Worker->>Queue: Delete acknowledged message
    Queue-->>Worker: Message deleted

    Note over Inputs: Accepted HTML remains stored after success
```