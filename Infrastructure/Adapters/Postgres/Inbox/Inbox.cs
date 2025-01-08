using Core.Domain.SharedKernel;
using Core.Ports.Postgres;
using JsonNet.ContractResolvers;
using Newtonsoft.Json;

namespace Infrastructure.Adapters.Postgres.Inbox;

public class Inbox(DataContext context) : IInbox
{
    private readonly JsonSerializerSettings _jsonSettings = new() { TypeNameHandling = TypeNameHandling.All };
    
    public async Task<bool> Save(IAggregate aggregate)
    {
        var inboxEvents = aggregate.DomainEvents.Select(e => new InboxEvent
        {
            EventId = e.EventId,
            Type = e.GetType().Name,
            Content = JsonConvert.SerializeObject(e, _jsonSettings),
            OccurredOnUtc = DateTime.UtcNow
        }).ToList();

        await using var transaction = await context.Database.BeginTransactionAsync();
        try
        {
            await context.Inbox.AddRangeAsync(inboxEvents);
            
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            return false;
        }
    }
}