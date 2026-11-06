using HtmlToPdf.Renderer.Endpoints;
using HtmlToPdf.Renderer.Infrastructure.PlaywrightIntegration;
using HtmlToPdf.ServiceDefaults;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddSerilogDefaults("HtmlToPdf.Renderer");
builder.Services.AddPlaywright();
builder.Services.AddGlobalErrorHandling();
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);

var app = builder.Build();

app.UseExceptionHandler();
app.UseSerilogRequestLogging();
app.UseRequestTimeouts();
app.UseOutputCache();
app.MapDefaultEndpoints();

RenderPdfEndpoint.Map(app.MapGroup("/internal"));

await app.RunAsync();
