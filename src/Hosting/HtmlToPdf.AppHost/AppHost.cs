using HtmlToPdf.ServiceDefaults;

var builder = DistributedApplication.CreateBuilder(args);

var storage = builder.AddAzureStorage("storage")
    .RunAsEmulator(emulator => emulator.WithDataVolume());

var pdfs = storage.AddBlobContainer(StorageConnectionNames.PdfContainer);
var inputs = storage.AddBlobContainer(StorageConnectionNames.HtmlContainer);

var queue = storage.AddQueue(StorageConnectionNames.TaskQueue);
var taskTable = storage.AddTables(StorageConnectionNames.TaskTable);

var renderer = builder.AddProject<Projects.HtmlToPdf_Renderer>("renderer")
    .WithHttpHealthCheck("/ready");

var tasks = builder.AddProject<Projects.HtmlToPdf_Tasks>("tasks-service")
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
