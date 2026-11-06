using HtmlToPdf.Tasks.Features.GetTaskStatus;
using HtmlToPdf.Tasks.Features.ProcessTask;
using HtmlToPdf.Tasks.Features.SubmitTask;
using HtmlToPdf.Tasks.Infrastructure.Auth;
using HtmlToPdf.Tasks.Infrastructure.DocumentStorage;
using HtmlToPdf.Tasks.Infrastructure.Renderer;
using HtmlToPdf.Tasks.Infrastructure.TaskQueue;
using HtmlToPdf.Tasks.Infrastructure.TaskStorage;
using HtmlToPdf.Tasks.Shared.Results;
using HtmlToPdf.Tasks.Shared.UseCases;

namespace HtmlToPdf.Tasks;

public static class Module
{
    public static IHostApplicationBuilder AddInfrastructure(this IHostApplicationBuilder builder)
    {
        builder.AddAuth();
        builder.AddTaskStorage();
        builder.AddDocumentStorage();
        builder.AddTaskQueue();
        builder.Services.AddRendererClient();
        builder.Services.AddTaskFeatures();

        return builder;
    }

    public static IEndpointRouteBuilder MapTasksEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/tasks").WithTags("tasks");
        SubmitTaskEndpoint.Map(group);
        GetTaskStatusEndpoint.Map(group);
        return app;
    }

    private static IServiceCollection AddTaskFeatures(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<IUseCase<SubmitTaskCommand, SubmitTaskResponse>, SubmitTaskUseCase>();
        services.AddScoped<IUseCase<GetTaskStatusQuery, GetTaskStatusResponse>, GetTaskStatusUseCase>();
        services.AddSingleton<IUseCase<ProcessTaskCommand, Unit>, ProcessTaskUseCase>();
        services.Decorate(typeof(IUseCase<,>), typeof(LoggingUseCaseDecorator<,>));
        services.Decorate(typeof(IUseCase<,>), typeof(ExceptionHandlingUseCaseDecorator<,>));
        services.AddHostedService<ProcessTaskWorker>();

        return services;
    }
}
