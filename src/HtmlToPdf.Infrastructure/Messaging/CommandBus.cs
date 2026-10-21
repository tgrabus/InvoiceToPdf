using HtmlToPdf.Application.Common.Messaging;
using HtmlToPdf.Application.Common.Results;
using Microsoft.Extensions.DependencyInjection;

namespace HtmlToPdf.Infrastructure.Messaging;

public sealed class CommandBus(IServiceProvider serviceProvider) : ICommandBus
{
    public Task<Result<TResponse>> SendAsync<TCommand, TResponse>(
        TCommand command,
        CancellationToken cancellationToken)
        where TCommand : ICommand<TResponse>
    {
        var handler = serviceProvider.GetRequiredService<ICommandHandler<TCommand, TResponse>>();
        return handler.HandleAsync(command, cancellationToken);
    }
}
