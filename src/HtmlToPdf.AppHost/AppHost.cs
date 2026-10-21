var builder = DistributedApplication.CreateBuilder(args);

var storage = builder.AddAzureStorage("storage")
    .RunAsEmulator(emulator => emulator.WithDataVolume());

storage.AddBlobContainer("pdfs");
var inputs = storage.AddBlobContainer("inputs");

var queue = storage.AddQueue("pending-tasks");
var tasks = storage.AddTables("tasks");

var api = builder.AddProject<Projects.HtmlToPdf_Api>("api")
    .WithReference(inputs)
    .WithReference(queue)
    .WithReference(tasks)
    .WaitFor(storage)
    .WithExternalHttpEndpoints();

var worker = builder.AddProject<Projects.HtmlToPdf_Worker>("worker")
    .WithReference(inputs)
    .WithReference(queue)
    .WithReference(tasks)
    .WaitFor(storage);

builder.Build().Run();
