using Core.Domain;
using Core.Ports.Postgres;
using FluentResults;

namespace Infrastructure.Adapters.Postgres;

public class SentEmailRepository(DataContext context) : ISentEmailRepository
{
    public async Task<Result> Add(SentEmail email)
    {
        await context.SentEmails.AddAsync(email);
        var affectedRows = await context.SaveChangesAsync();
        
        return affectedRows > 0
            ? Result.Ok()
            : Result.Fail("Failed to add sent email to db");
    }

    public async Task<Result> AddRange(ICollection<SentEmail> emails)
    {
        await context.SentEmails.AddRangeAsync(emails);
        var affectedRows = await context.SaveChangesAsync();
        
        return affectedRows > 0
            ? Result.Ok()
            : Result.Fail("Failed to add sent emails to db");
    }
}