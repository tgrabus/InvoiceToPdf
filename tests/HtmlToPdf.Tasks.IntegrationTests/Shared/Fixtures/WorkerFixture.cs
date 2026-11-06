namespace HtmlToPdf.Tasks.IntegrationTests.Shared.Fixtures;

// Own host and own Azurite resources, so the running worker never consumes messages from API tests.
public sealed class WorkerFixture : ApiFixture
{
    protected override bool RunWorker => true;
}
