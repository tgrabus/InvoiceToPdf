using System.Diagnostics;
using HtmlToPdf.Tasks.Shared.Results;
using Microsoft.Extensions.Logging;

namespace HtmlToPdf.Tasks.Shared.UseCases;

public sealed class LoggingUseCaseDecorator<TRequest, TValue>(
    IUseCase<TRequest, TValue> inner,
    ILogger<LoggingUseCaseDecorator<TRequest, TValue>> logger) : IUseCase<TRequest, TValue>
{
    public async Task<Result<TValue>> HandleAsync(TRequest request, CancellationToken cancellationToken)
    {
        var requestType = typeof(TRequest).Name;
        var startedAt = Stopwatch.GetTimestamp();
        logger.LogInformation("Handling {RequestType}", requestType);

        try
        {
            var result = await inner.HandleAsync(request, cancellationToken);
            var elapsedMilliseconds = Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds;

            if (result.IsFailure)
            {
                logger.LogWarning(
                    "Handled {RequestType} with failure {ErrorCode} in {ElapsedMilliseconds} ms",
                    requestType, result.Error.Code, elapsedMilliseconds);
            }
            else
            {
                logger.LogInformation(
                    "Handled {RequestType} successfully in {ElapsedMilliseconds} ms",
                    requestType, elapsedMilliseconds);
            }

            return result;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unhandled exception in use case {RequestType}", typeof(TRequest).Name);
            throw;
        }
    }
}
