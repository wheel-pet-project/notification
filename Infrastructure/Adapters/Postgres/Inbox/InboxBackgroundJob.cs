using Infrastructure.Adapters.Postgres.Inbox.InputConsumerEvents;
using JsonNet.ContractResolvers;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Npgsql;
using Quartz;

namespace Infrastructure.Adapters.Postgres.Inbox;

public class InboxBackgroundJob(
    DataContext context,
    IMediator mediator) 
    : IJob
{
    private readonly JsonSerializerSettings _jsonSerializerSettings = new()
    {
        ContractResolver = new PrivateSetterAndCtorContractResolver(),
        TypeNameHandling = TypeNameHandling.All
    };
    
    public async Task Execute(IJobExecutionContext jobContext)
    {
        var inboxEventSequence = await context.Inbox
            .Where(x => x.ProcessedOnUtc == null)
            .OrderBy(x => x.OccurredOnUtc)
            .Take(50)
            .ToListAsync();

        if (inboxEventSequence.Count > 0)
        {
            var events = inboxEventSequence.Select(e =>
                JsonConvert.DeserializeObject<IInputConsumerEvent>(e.Content, _jsonSerializerSettings)).ToList();
            
            await using var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                foreach (var inputEvent in events)
                {
                    var isSuccess = await mediator.Send(inputEvent!.ToCommand(), jobContext.CancellationToken);
                    if (isSuccess)
                        inboxEventSequence.FirstOrDefault(x => x.EventId == inputEvent.EventId)!.MarkProcessed();
                }
                
                context.Inbox.UpdateRange(inboxEventSequence);

                await context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (NpgsqlException)
            {
                await transaction.RollbackAsync();
            }
        }
    }
}