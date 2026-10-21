using HtmlToPdf.Application.Common.Results;

namespace HtmlToPdf.Application.Common.Messaging;

public interface IQuery<TResponse>;

public interface IQueryHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
    Task<Result<TResponse>> HandleAsync(TQuery query, CancellationToken cancellationToken);
}

public interface IQueryBus
{
    Task<Result<TResponse>> QueryAsync<TQuery, TResponse>(
        TQuery query,
        CancellationToken cancellationToken)
        where TQuery : IQuery<TResponse>;
}
