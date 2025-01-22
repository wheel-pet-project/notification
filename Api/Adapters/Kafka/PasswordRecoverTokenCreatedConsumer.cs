using Infrastructure.Adapters.Postgres.Inbox;
using Infrastructure.Adapters.Postgres.Inbox.InputConsumerEvents;
using MassTransit;
using NotificationKafkaEvents;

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

        await inbox.Save(inputConsumerEvent);
    }
}