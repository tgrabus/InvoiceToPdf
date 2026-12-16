using HtmlToPdf.ServiceDefaults;

var builder = DistributedApplication.CreateBuilder(args);

var storage = builder.AddAzureStorage("storage")
    .RunAsEmulator(emulator => emulator.WithDataVolume());

var pdfs = storage.AddBlobContainer(StorageConnectionNames.PdfContainer);
var inputs = storage.AddBlobContainer(StorageConnectionNames.HtmlContainer);

var queue = storage.AddQueue(StorageConnectionNames.TaskQueue);
var taskTable = storage.AddTables(StorageConnectionNames.TaskTable);

var renderer = builder.AddDotnetProject("renderer", "../../HtmlToPdf.Renderer/HtmlToPdf.Renderer.csproj")
    .WithHttpHealthCheck("/ready");

var tasks = builder.AddDotnetProject("tasks-service", "../../HtmlToPdf.Tasks/HtmlToPdf.Tasks.csproj")
    .WithReference(pdfs)
    .WithReference(inputs)
    .WithReference(queue)
    .WithReference(taskTable)
    .WithEnvironment("TaskStorage__TableName", builder.Configuration["TaskStorage:TableName"] ?? "tasks")
    .WithReference(renderer.GetEndpoint("http"))
    .WaitFor(storage)
    .WaitFor(inputs)
    .WaitFor(pdfs)
    .WaitFor(queue)
    .WaitFor(renderer)
    .WithHttpHealthCheck("/ready")
    .WithExternalHttpEndpoints();

builder.Build().Run();
