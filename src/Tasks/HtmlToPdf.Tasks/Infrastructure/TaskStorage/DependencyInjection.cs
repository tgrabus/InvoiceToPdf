using Azure.Data.Tables;
using HtmlToPdf.ServiceDefaults;
using HtmlToPdf.Tasks.Features.GetTaskStatus;
using HtmlToPdf.Tasks.Features.ProcessTask;
using HtmlToPdf.Tasks.Features.SubmitTask;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace HtmlToPdf.Tasks.Infrastructure.TaskStorage;

internal static class DependencyInjection
{
    public static IHostApplicationBuilder AddTaskStorage(this IHostApplicationBuilder builder)
    {
        builder.AddAzureTableServiceClient(StorageConnectionNames.TaskTable);
        builder.Services.AddOptions<TaskStorageOptions>()
            .BindConfiguration(TaskStorageOptions.SectionName)
            .Validate(options => !string.IsNullOrWhiteSpace(options.TableName), "Task storage table name must not be empty.")
            .ValidateOnStart();
        builder.Services.AddSingleton(services => services.GetRequiredService<TableServiceClient>()
            .GetTableClient(services.GetRequiredService<IOptions<TaskStorageOptions>>().Value.TableName));
        builder.Services.AddHealthChecks()
            .AddCheck<TaskTableReadinessCheck>("task-table", timeout: TimeSpan.FromSeconds(3));
        builder.Services.AddSingleton<AzureTableTaskStore>();
        builder.Services.AddSingleton<ITaskStatusStore>(services => services.GetRequiredService<AzureTableTaskStore>());
        builder.Services.AddSingleton<ISubmitTaskStore>(services => services.GetRequiredService<AzureTableTaskStore>());
        builder.Services.AddSingleton<IProcessTaskStore>(services => services.GetRequiredService<AzureTableTaskStore>());

        return builder;
    }
}
