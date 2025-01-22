using Infrastructure.Adapters.Postgres.Inbox;
using Infrastructure.Adapters.Postgres.Inbox.InputConsumerEvents;
using MassTransit;
using NotificationKafkaEvents;
using Npgsql;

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

        await inbox.Save(inputConsumerEvent);
    }
}