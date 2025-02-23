using Infrastructure.Adapters.Postgres.Inbox.InputConsumerEvents;
using JsonNet.ContractResolvers;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Quartz;

namespace Infrastructure.Adapters.Postgres.Inbox;

[DisallowConcurrentExecution]
public class InboxBackgroundJob(
    DataContext context,
    IMediator mediator,
    ILogger<InboxBackgroundJob> logger) 
    : IJob
{
    private readonly JsonSerializerSettings _jsonSerializerSettings = new()
    {
        ContractResolver = new PrivateSetterAndCtorContractResolver(),
        TypeNameHandling = TypeNameHandling.All
    };
    
    public async Task Execute(IJobExecutionContext jobContext)
    {
        var inboxEventDictionary = await context.Inbox
            .Where(x => x.ProcessedOnUtc == null)
            .OrderBy(x => x.OccurredOnUtc)
            .Take(50)
            .ToDictionaryAsync(x => x.EventId);
        
        
        if (inboxEventDictionary.Count > 0)
        {
            var consumerEvents = inboxEventDictionary.Values.Select(e =>
                JsonConvert.DeserializeObject<IInputConsumerEvent>(e.Content, _jsonSerializerSettings)).ToList();
            
            await using var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                foreach (var @event in consumerEvents)
                {
                    var isSuccess = await mediator.Send(@event!.ToCommand(), jobContext.CancellationToken);
                    if (isSuccess) inboxEventDictionary[@event.EventId].MarkProcessed();
                }
                
                context.Inbox.UpdateRange(inboxEventDictionary.Values);

                await context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (Exception e)
            {
                
                logger.LogError("Failed of processing inbox events and save updates, exception: {e}", e);
                await transaction.RollbackAsync();
            }
        }
    }
}