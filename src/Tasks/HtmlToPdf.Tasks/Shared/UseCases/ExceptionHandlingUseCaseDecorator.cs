using HtmlToPdf.Tasks.Shared.Results;

namespace HtmlToPdf.Tasks.Shared.UseCases;

public sealed class ExceptionHandlingUseCaseDecorator<TRequest, TValue>(
    IUseCase<TRequest, TValue> inner) : IUseCase<TRequest, TValue>
{
    public async Task<Result<TValue>> HandleAsync(TRequest request, CancellationToken cancellationToken)
    {
        try
        {
            return await inner.HandleAsync(request, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (UseCaseException exception)
        {
            return exception.Error;
        }
        catch (Exception)
        {
            return Error.Failure("unexpected_error", "An unexpected error occurred.");
        }
    }
}
