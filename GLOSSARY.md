# HTML-to-PDF

The service accepts HTML-to-PDF tasks and tracks them through processing to a stored PDF or an explicit failure.

## Language

**Task**:
A durably accepted request to produce and store a PDF from one HTML document. Its lifecycle includes processing attempts, retries, and a final success or failure outcome.
_Avoid_: Render, conversion attempt

**Rendering**:
The conversion of an HTML document into PDF content. Completing rendering does not mean the task has succeeded; the PDF must also be stored and the task outcome recorded.
_Avoid_: Task processing
