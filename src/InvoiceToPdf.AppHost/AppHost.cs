var builder = DistributedApplication.CreateBuilder(args);

var storage = builder.AddAzureStorage("storage")
	.RunAsEmulator(emulator => emulator.WithDataVolume());

var blobs = storage.AddBlobs("pdfs");
var queues = storage.AddQueues("tasks");
var tables = storage.AddTables("registry");

builder.AddProject<Projects.InvoiceToPdf_Api>("api")
	.WithReference(blobs)
	.WithReference(tables)
	.WaitFor(storage);

builder.AddProject<Projects.InvoiceToPdf_Dispatcher>("dispatcher")
	.WithReference(queues)
	.WithReference(tables)
	.WaitFor(storage);

builder.AddProject<Projects.InvoiceToPdf_Worker>("worker")
	.WithReference(blobs)
	.WithReference(queues)
	.WithReference(tables)
	.WaitFor(storage);

builder.Build().Run();
