using Infrastructure.Adapters.Postgres.Inbox;
using Infrastructure.Adapters.Postgres.Inbox.InputConsumerEvents;
using JsonNet.ContractResolvers;
using MediatR;
using Moq;
using Newtonsoft.Json;
using Quartz;
using Xunit;

namespace IntegrationTests.Inbox;

public class InboxBackgroundJobShould : IntegrationTestBase
{
    private Infrastructure.Adapters.Postgres.Inbox.Inbox _inbox = null!;

    private readonly IInputConsumerEvent _event = new ConfirmationTokenCreatedConsumerEvent(
        Guid.NewGuid(), 
        "test@test.com", 
        "some url");
    
    private readonly JsonSerializerSettings _jsonSerializerSettings = new()
    {
        TypeNameHandling = TypeNameHandling.All,
        ContractResolver = new PrivateSetterContractResolver()
    };
    
    [Fact]
    public async Task CanMarkProcessedEvents()
    {
        // Arrange
        _inbox = new Infrastructure.Adapters.Postgres.Inbox.Inbox(Context);
        await _inbox.Save(_event);
        var mediatorMock = new Mock<IMediator>();
        var job = new InboxBackgroundJob(Context, mediatorMock.Object);

        // Act
        await job.Execute(new Mock<IJobExecutionContext>().Object);

        // Assert
        var existEvents = Context.Inbox.Take(1).ToList();
        var actualEvent =
            JsonConvert.DeserializeObject<IInputConsumerEvent>(existEvents.First().Content, _jsonSerializerSettings);
        Assert.NotNull(actualEvent);
        Assert.Equivalent(_event, actualEvent);
    }

    [Fact]
    public async Task CanReadAndMediatorSendCommandOneTimes()
    {
        // Arrange
        _inbox = new Infrastructure.Adapters.Postgres.Inbox.Inbox(Context);
        await _inbox.Save(_event);
        var mediatorMock = new Mock<IMediator>();
        var job = new InboxBackgroundJob(Context, mediatorMock.Object);

        // Act
        await job.Execute(new Mock<IJobExecutionContext>().Object);

        // Assert
        mediatorMock.Verify(m => m.Send(It.IsAny<IRequest<bool>>(), It.IsAny<CancellationToken>()), Times.Exactly(1));
    }
}