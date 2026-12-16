# HTML-to-PDF

The service accepts HTML-to-PDF tasks and tracks them through processing to a stored PDF or an explicit failure.

## Language

**Author**:
The single person who submits tasks, runs invoice test series, and publishes their results.
_Avoid_: User, client

**Task**:
A durably accepted request to produce and store a PDF from one HTML document. Its lifecycle includes processing attempts, retries, and a final success or failure outcome.
_Avoid_: Render, conversion attempt

**Rendering**:
The conversion of an HTML document into PDF content. Completing rendering does not mean the task has succeeded; the PDF must also be stored and the task outcome recorded.
_Avoid_: Task processing

**Task PDF**:
The PDF stored as the outcome of a succeeded Task. A Task has at most one Task PDF, and it is never regenerated.
_Avoid_: Result, output, file, stored PDF

**Download**:
The Author retrieving the Task PDF of one Task by its task ID. A Download does not change the Task.
_Avoid_: Export, fetch
