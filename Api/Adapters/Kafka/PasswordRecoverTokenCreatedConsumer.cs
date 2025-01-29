using Infrastructure.Adapters.Postgres.Inbox;
using Infrastructure.Adapters.Postgres.Inbox.InputConsumerEvents;
using MassTransit;
using To.NotificationKafkaEvents;

namespace Api.Adapters.Kafka;

public class PasswordRecoverTokenCreatedConsumer(IInbox inbox) : IConsumer<PasswordRecoverTokenCreated>
{
    public async Task Consume(ConsumeContext<PasswordRecoverTokenCreated> context)
    {
        var @event = context.Message;
        var inputConsumerEvent = new PasswordRecoverTokenCreatedConsumerEvent(
            @event.EventId, 
            @event.EmailAddress,
            @event.RecoveryUrl);

        var isSuccess = await inbox.Save(inputConsumerEvent);
        if (isSuccess is false)
            throw new ConsumerCanceledException("Could not save event in inbox");

        await context.ConsumeCompleted;
    }
}