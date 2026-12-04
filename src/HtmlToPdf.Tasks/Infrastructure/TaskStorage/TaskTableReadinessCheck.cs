using Azure.Data.Tables;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace HtmlToPdf.Tasks.Infrastructure.TaskStorage;

internal sealed class TaskTableReadinessCheck(TableClient table) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken)
    {
        // Reading one page also checks existence/access when the configured table is empty.
        await foreach (var _ in table.QueryAsync<TableEntity>(
            maxPerPage: 1, select: ["PartitionKey"], cancellationToken: cancellationToken).AsPages())
        {
            break;
        }

        return HealthCheckResult.Healthy();
    }
}
