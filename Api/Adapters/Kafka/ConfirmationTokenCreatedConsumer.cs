using Infrastructure.Adapters.Postgres.Inbox;
using Infrastructure.Adapters.Postgres.Inbox.InputConsumerEvents;
using MassTransit;
using To.NotificationKafkaEvents;

namespace Api.Adapters.Kafka;

public class ConfirmationTokenCreatedConsumer(IInbox inbox) : IConsumer<ConfirmationTokenCreated>
{
    public async Task Consume(ConsumeContext<ConfirmationTokenCreated> context)
    {
        var @event = context.Message;
        var inputConsumerEvent = new ConfirmationTokenCreatedConsumerEvent(
            @event.EventId,
            @event.EmailAddress,
            @event.ConfirmationUrl);
        
        var isSuccess = await inbox.Save(inputConsumerEvent);
        if (isSuccess is false)
            throw new ConsumerCanceledException("Could not save event in inbox");

        await context.ConsumeCompleted;
    }
}