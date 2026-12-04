using HtmlToPdf.Tasks.Shared.Results;

namespace HtmlToPdf.Tasks.Shared.UseCases;

public interface IUseCase<in TRequest, TValue>
{
    Task<Result<TValue>> HandleAsync(TRequest request, CancellationToken cancellationToken);
}

public interface IUseCase<in TRequest> : IUseCase<TRequest, Unit>
{
}
