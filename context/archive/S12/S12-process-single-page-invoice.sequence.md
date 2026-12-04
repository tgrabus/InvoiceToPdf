---
title: S12 happy-path sequence
description: Proposed worker flow from queued task reference to a durably stored PDF and recorded success.
---

# S12 happy-path sequence

This diagram describes only the proposed worker flow for
[S12](S12-process-single-page-invoice.md). It starts with an accepted task:
its status is Pending, its HTML is durably stored, and its task ID is queued.

```mermaid
sequenceDiagram
    autonumber
    participant Queue as Queue Storage (pdf-tasks)
    participant Worker
    participant Process as ProcessTaskUseCase
    participant Tasks as Table Storage (tasks)
    participant Inputs as Blob Storage (inputs)
    participant Renderer as Playwright / Chromium
    participant PDFs as Blob Storage (pdfs)

    Note over Worker,PDFs: S12: process the accepted task
    Worker->>Queue: Receive message
    Queue-->>Worker: Task ID and acknowledgement details
    Worker->>Process: HandleAsync(taskId)
    Process->>Tasks: Find task by ID
    Tasks-->>Process: Pending task
    Process->>Tasks: Update status to Processing
    Tasks-->>Process: Processing durably recorded

    Process->>Inputs: Open accepted HTML by task ID
    Inputs-->>Process: HTML stream
    Process->>Renderer: Render HTML as PDF
    Note over Renderer: Reuse browser. Create and dispose a context per task

    Renderer-->>Process: PDF bytes
    Process->>PDFs: Upload PDF as {taskId:N}.pdf
    PDFs-->>Process: PDF durably stored
    Process->>Tasks: Persist Succeeded and internal PdfBlobName
    Tasks-->>Process: Success and PDF association durably recorded
    Process-->>Worker: Success
    Worker->>Queue: Delete acknowledged message
    Queue-->>Worker: Message deleted

    Note over Inputs: Accepted HTML remains stored after success
```

## Scope and decisions

- The agreed invoice fixture is the verification target.
- No application-level 30-second deadline is introduced. Playwright's own
  timeout behavior applies; this does not establish a whole-render deadline.
- Input HTML is retained after success. No input deletion or cleanup is added.
- PDF storage must complete before Succeeded and its internal PDF association
  are persisted. Queue acknowledgement follows successful handling.
- Duplicate/concurrent-delivery protection is deferred. 
- Failure recording, application-managed retries, crash recovery, PDF download,
  and retention policies are not shown.
