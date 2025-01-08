using Core.Domain.SharedKernel;
using JsonNet.ContractResolvers;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Quartz;

namespace Infrastructure.Adapters.Postgres.Inbox;

public class InboxBackgroundJob(
    DataContext context,
    IMediator mediator) 
    : IJob
{
    private readonly JsonSerializerSettings _jsonSerializerSettings = new()
    {
        ContractResolver = new PrivateSetterContractResolver(),
        TypeNameHandling = TypeNameHandling.All
    };
    
    public async Task Execute(IJobExecutionContext jobContext)
    {
        var inboxEventSequence = await context.Inbox.Where(x => x.ProcessedOnUtc == null).Take(50).ToListAsync();

        if (inboxEventSequence.Count > 0)
        {
            var events = inboxEventSequence.Select(e =>
                JsonConvert.DeserializeObject<DomainEvent>(e.Content, _jsonSerializerSettings)).ToList();
            
            await using var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                foreach (var domainEvent in events) 
                    await mediator.Publish(domainEvent, jobContext.CancellationToken);

                foreach (var @event in inboxEventSequence) 
                    @event.MarkProcessed();
                context.Inbox.UpdateRange(inboxEventSequence);
                
                await context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
            }
        }
    }
}