using Infrastructure.Adapters.Postgres.Inbox;
using Infrastructure.Adapters.Postgres.Inbox.InputConsumerEvents;
using JetBrains.Annotations;
using JsonNet.ContractResolvers;
using MediatR;
using Microsoft.Extensions.Logging;
using Moq;
using Newtonsoft.Json;
using Quartz;
using Xunit;

namespace IntegrationTests.Inbox;

[TestSubject(typeof(InboxBackgroundJob))]
public class InboxBackgroundJobShould : IntegrationTestBase
{
    private readonly IConvertibleToCommand _event = new PasswordRecoverTokenCreatedConsumerEvent(
        Guid.NewGuid(),
        Guid.NewGuid(),
        "someurl/");

    private readonly JsonSerializerSettings _jsonSerializerSettings = new()
    {
        TypeNameHandling = TypeNameHandling.All,
        ContractResolver = new PrivateSetterContractResolver()
    };

    [Fact]
    public async Task MarkProcessedEvents()
    {
        // Arrange
        var inbox = new Infrastructure.Adapters.Postgres.Inbox.Inbox(DataSource);
        await inbox.Save(_event);
        var mediatorMock = new Mock<IMediator>();
        mediatorMock.Setup(x => x.Send(It.IsAny<IRequest<bool>>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var loggerMock = new Mock<ILogger<InboxBackgroundJob>>();
        var job = new InboxBackgroundJob(DataSource, mediatorMock.Object, loggerMock.Object);

        // Act
        await job.Execute(new Mock<IJobExecutionContext>().Object);

        // Assert
        var existEvents = Context.Inbox.Take(1).ToList();
        var actualEvent =
            JsonConvert.DeserializeObject<IConvertibleToCommand>(existEvents.First().Content, _jsonSerializerSettings);
        Assert.NotNull(actualEvent);
        Assert.Equivalent(_event, actualEvent);
    }

    [Fact]
    public async Task ReadAndMediatorSendCommandOneTimes()
    {
        // Arrange
        var inbox = new Infrastructure.Adapters.Postgres.Inbox.Inbox(DataSource);
        await inbox.Save(_event);
        var mediatorMock = new Mock<IMediator>();
        mediatorMock.Setup(x => x.Send(It.IsAny<IRequest<bool>>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var loggerMock = new Mock<ILogger<InboxBackgroundJob>>();
        var job = new InboxBackgroundJob(DataSource, mediatorMock.Object, loggerMock.Object);

        // Act
        await job.Execute(new Mock<IJobExecutionContext>().Object);

        // Assert
        mediatorMock.Verify(m => m.Send(It.IsAny<IRequest<bool>>(), It.IsAny<CancellationToken>()), Times.Exactly(1));
    }
}