# Keep rendering outside Tasks as an HTML-only technical module

## Status

Accepted on 2026-11-04. Implementation alignment is pending.

This decision refines [ADR-007](ADR-007-colocate-renderer-api-and-chromium.md): the MVP rendering request accepts HTML only, without caller-supplied rendering options. Its separate deployment and browser isolation decisions remain unchanged.

## Decision

Keep rendering outside the Tasks module as a technical module, hosted by the separate rendering service. Rendering converts HTML into PDF bytes and owns browser lifecycle, execution limits, and document execution restrictions. Tasks owns durable acceptance, processing attempts, retries, task state, and storage of results. Successful rendering alone does not mean a task has succeeded.

For the MVP, HTML is the only rendering input. Callers cannot configure document format or other rendering settings. The renderer owns a fixed rendering policy; this decision does not add configurable document profiles or select new setting values.

Treat rendering as a technical capability rather than a separate business bounded context. Its current responsibilities do not require a distinct business domain model. Keep the contract independent of task identity, queue messages, and task state so a future synchronous caller can reuse it. A public synchronous conversion API remains outside the current scope.

## Rationale and consequences

Embedding rendering in Tasks would couple document conversion to its current asynchronous consumer. Keeping it separate preserves a narrow, task-independent contract and follows the browser isolation boundary already established by ADR-007. Future reuse supports the code boundary; it is not, by itself, a reason for a separate deployment or bounded context.

The existing request model and extraction plan expose rendering options and require alignment with this HTML-only decision. Additional callers do not justify adding configurability until a concrete requirement needs it. The HTTP transfer and operational costs of separate deployment remain the trade-off recorded in ADR-007.
