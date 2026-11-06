using HtmlToPdf.ServiceDefaults;
using HtmlToPdf.Tasks.Features.ProcessTask;
using HtmlToPdf.Tasks.Features.SubmitTask;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace HtmlToPdf.Tasks.Infrastructure.TaskQueue;

internal static class DependencyInjection
{
    public static IHostApplicationBuilder AddTaskQueue(this IHostApplicationBuilder builder)
    {
        builder.AddAzureQueue(StorageConnectionNames.TaskQueue);
        builder.Services.AddOptions<TaskConsumerOptions>()
            .BindConfiguration(TaskConsumerOptions.SectionName);

        builder.Services.AddSingleton<ITaskQueue, AzureTaskQueue>();
        builder.Services.AddSingleton<ITaskConsumer, AzureTaskConsumer>();

        return builder;
    }
}
