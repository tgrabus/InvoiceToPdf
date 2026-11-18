using HtmlToPdf.Tasks.Shared.Results;
using HtmlToPdf.Tasks.Features.GetTaskStatus;
using HtmlToPdf.Tasks.UnitTests.Shared.Fakes;
using HtmlToPdf.Tasks.Domain;

namespace HtmlToPdf.Tasks.UnitTests.Features.GetTaskStatus;

[Trait("Category", "Unit")]
[Trait("Category", "Acceptance")]
public sealed class GetTaskStatusUseCaseTests
{
    public static TheoryData<HtmlToPdfTaskStatus, string> RecordedStatuses =>
        new()
        {
            { HtmlToPdfTaskStatus.Processing, "Processing" },
            { HtmlToPdfTaskStatus.Succeeded, "Succeeded" },
            { HtmlToPdfTaskStatus.Failed, "Failed" }
        };

    [Theory]
    [MemberData(nameof(RecordedStatuses))]
    public async Task GivenRecordedTask_WhenStatusRequested_ThenReturnsTaskReferenceAndRecordedStatus(
        HtmlToPdfTaskStatus recordedStatus,
        string expectedStatus)
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var taskId = new TaskId();
        var acceptedAt = new DateTimeOffset(2026, 10, 25, 12, 0, 0, TimeSpan.Zero);
        var taskStore = new InMemoryTaskStore();
        await taskStore.CreateTaskAsync(
            new HtmlToPdfTask(taskId, acceptedAt, recordedStatus),
            cancellationToken);
        var useCase = new GetTaskStatusUseCase(taskStore);

        // Act
        var result = await useCase.HandleAsync(new GetTaskStatusQuery(taskId), cancellationToken);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(taskId.Value, result.Value.TaskId);
        Assert.Equal(expectedStatus, result.Value.Status);
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000001")]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public async Task GivenUnknownTaskId_WhenStatusRequested_ThenReturnsTaskNotFound(string unknownTaskId)
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var taskStore = new InMemoryTaskStore();
        var recordedTaskId = new TaskId(Guid.Parse("00000000-0000-0000-0000-000000000002"));
        var acceptedAt = new DateTimeOffset(2026, 10, 25, 12, 0, 0, TimeSpan.Zero);
        await taskStore.CreateTaskAsync(
            HtmlToPdfTask.CreatePending(recordedTaskId, acceptedAt),
            cancellationToken);
        var useCase = new GetTaskStatusUseCase(taskStore);
        var query = new GetTaskStatusQuery(new TaskId(Guid.Parse(unknownTaskId)));

        // Act
        var result = await useCase.HandleAsync(query, cancellationToken);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ErrorKind.NotFound, result.Error.Kind);
        Assert.Equal("task_not_found", result.Error.Code);
    }
}
