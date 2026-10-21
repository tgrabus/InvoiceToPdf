using HtmlToPdf.Infrastructure;
using Serilog;
using Serilog.Events;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateBootstrapLogger();

Log.Information("Starting {Application}", "HtmlToPdf.Worker");

var builder = Host.CreateApplicationBuilder(args);
builder.AddServiceDefaults();
builder.AddSerilogDefaults("HtmlToPdf.Worker");

builder.AddInfrastructure(builder.Configuration);

var host = builder.Build();
await host.RunAsync();
