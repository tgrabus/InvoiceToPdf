using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using HtmlToPdf.Api.Tests.Common;

namespace HtmlToPdf.Api.Tests.Features;

[Collection(ApiCollection.Name)]
public sealed class GetTaskStatusTests(ApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateHttpsClient();

    [Fact]
    public async Task GivenSubmittedTask_WhenStatusRequestedViaLocation_ThenReturnPendingStatusOnly()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var html = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "TestData", "invoice.html"));
        using var submit = new HttpRequestMessage(HttpMethod.Post, "/api/tasks")
        {
            Content = new ByteArrayContent(html)
        };
        submit.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        using var accepted = await _client.SendAsync(submit, cancellationToken);
        Assert.Equal(HttpStatusCode.Accepted, accepted.StatusCode);
        var location = accepted.Headers.Location;
        Assert.NotNull(location);
        var taskId = Guid.Parse(location.ToString().Split('/')[^1]);

        // Act
        using var response = await _client.GetAsync(location, cancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
        var properties = body.RootElement.EnumerateObject().ToDictionary(p => p.Name, p => p.Value);
        Assert.Equal(["status", "taskId"], properties.Keys.Order().ToArray());
        Assert.Equal(taskId, properties["taskId"].GetGuid());
        Assert.Equal("Pending", properties["status"].GetString());
    }

}
