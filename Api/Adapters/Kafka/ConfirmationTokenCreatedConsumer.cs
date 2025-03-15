using From.IdentityKafkaEvents;
using Infrastructure.Adapters.Postgres.Inbox;
using Infrastructure.Adapters.Postgres.Inbox.InputConsumerEvents;
using MassTransit;

namespace Api.Adapters.Kafka;

public class AccountCreatedConsumer(
    IServiceScopeFactory serviceScopeFactory, 
    IInbox inbox) : IConsumer<AccountCreated>
{
    public async Task Consume(ConsumeContext<AccountCreated> context)
    {
        using var scope = serviceScopeFactory.CreateScope();
        
        var @event = context.Message;
        var inputConsumerEvent = new AccountCreatedConsumerEvent(
            @event.EventId,
            @event.AccountId,
            @event.Email,
            @event.Phone,
            @event.ConfirmationUrl);

        var isSaved = await inbox.Save(inputConsumerEvent);
        if (isSaved is false) throw new ConsumerCanceledException("Could not save event in inbox");

        await context.ConsumeCompleted;
    }
}