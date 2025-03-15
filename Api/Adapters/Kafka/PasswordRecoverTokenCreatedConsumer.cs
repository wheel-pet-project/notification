using From.IdentityKafkaEvents;
using Infrastructure.Adapters.Postgres.Inbox;
using Infrastructure.Adapters.Postgres.Inbox.InputConsumerEvents;
using MassTransit;

namespace Api.Adapters.Kafka;

public class PasswordRecoverTokenCreatedConsumer(
    IServiceScopeFactory serviceScopeFactory, 
    IInbox inbox) : IConsumer<PasswordRecoverTokenCreated>
{
    public async Task Consume(ConsumeContext<PasswordRecoverTokenCreated> context)
    {
        using var scope = serviceScopeFactory.CreateScope();
        
        var @event = context.Message;
        var inputConsumerEvent = new PasswordRecoverTokenCreatedConsumerEvent(
            @event.EventId,
            @event.AccountId,
            @event.RecoveryUrl);

        var isSaved = await inbox.Save(inputConsumerEvent);
        if (isSaved is false) throw new ConsumerCanceledException("Could not save event in inbox");

        await context.ConsumeCompleted;
    }
}