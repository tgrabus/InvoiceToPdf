using HtmlToPdf.ServiceDefaults;
using HtmlToPdf.Tasks.Features.ProcessTask;
using HtmlToPdf.Tasks.Features.SubmitTask;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace HtmlToPdf.Tasks.Infrastructure.DocumentStorage;

internal static class DependencyInjection
{
    public static IHostApplicationBuilder AddDocumentStorage(this IHostApplicationBuilder builder)
    {
        builder.AddKeyedAzureBlobContainerClient(StorageConnectionNames.HtmlContainer);
        builder.AddKeyedAzureBlobContainerClient(StorageConnectionNames.PdfContainer);

        builder.Services.AddSingleton<AzureBlobHtmlStore>();
        builder.Services.AddSingleton<ISubmitHtmlStore>(services => services.GetRequiredService<AzureBlobHtmlStore>());
        builder.Services.AddSingleton<IProcessHtmlStore>(services => services.GetRequiredService<AzureBlobHtmlStore>());
        builder.Services.AddSingleton<IPdfStore, AzureBlobPdfStore>();

        return builder;
    }
}
