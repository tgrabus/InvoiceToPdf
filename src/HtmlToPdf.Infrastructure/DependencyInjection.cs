using HtmlToPdf.Application.Common.Messaging;
using HtmlToPdf.Application.Features;
using HtmlToPdf.Infrastructure.Messaging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace HtmlToPdf.Infrastructure;

public static class DependencyInjection
{
    public const string AzureBlobHtmlStoreContainerName = "inputs";
    public const string AzureQueueTaskQueueName = "pdf-tasks";
    public const string AzureTableTaskTableName = "tasks";

    public static IHostApplicationBuilder AddInfrastructure(
        this IHostApplicationBuilder builder,
        IConfiguration configuration)
    {
        builder.AddAzureQueue(
            AzureQueueTaskQueueName,
            settings => settings.QueueName = AzureQueueTaskQueueName);

        builder.AddAzureTableServiceClient(AzureTableTaskTableName);

        builder.AddKeyedAzureBlobContainerClient(
            AzureBlobHtmlStoreContainerName,
            settings => settings.BlobContainerName = AzureBlobHtmlStoreContainerName);

        builder.Services.AddSingleton<ITaskStore, AzureTableTaskStore>();
        builder.Services.AddSingleton<IHtmlStore, AzureBlobHtmlStore>();
        builder.Services.AddSingleton<ITaskQueue, AzureQueueTaskStorage>();
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddScoped<ICommandBus, CommandBus>();
        builder.Services.AddScoped<IQueryBus, QueryBus>();
        builder.Services.AddScoped<ICommandHandler<SubmitTask, SubmitTaskResponse>, SubmitTaskUseCase>();
        builder.Services.AddScoped<IQueryHandler<GetTaskStatus, GetTaskStatusResponse>, GetTaskStatusUseCase>();
        return builder;
    }
}
