using HtmlToPdf.Application.Common.Messaging;
using HtmlToPdf.Application.Common.Results;
using Microsoft.Extensions.DependencyInjection;

namespace HtmlToPdf.Infrastructure.Messaging;

public sealed class QueryBus(IServiceProvider serviceProvider) : IQueryBus
{
    public Task<Result<TResponse>> QueryAsync<TQuery, TResponse>(
        TQuery query,
        CancellationToken cancellationToken)
        where TQuery : IQuery<TResponse>
    {
        var handler = serviceProvider.GetRequiredService<IQueryHandler<TQuery, TResponse>>();
        return handler.HandleAsync(query, cancellationToken);
    }
}
