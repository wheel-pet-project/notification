using Core.Domain;
using Core.Ports.Postgres;
using FluentResults;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Adapters.Postgres;

public class FailedEmailRepository(DataContext context) : IFailedEmailRepository
{
    public async Task<Result> Add(FailedEmail email)
    {
        await context.FailedEmails.AddAsync(email);
        var affectedRows = await context.SaveChangesAsync();
        
        return affectedRows > 0
            ? Result.Ok()
            : Result.Fail("Fail to add failed email in db");
    }

    public async Task<Result<ICollection<FailedEmail>>> GetFailedEmails(int limit)
    {
        return await context.FailedEmails.Take(limit).ToListAsync();
    }

    public async Task<Result> DeleteFailedEmail(Guid id)
    {
        await context.FailedEmails.Where(x => x.Id == id).ExecuteDeleteAsync();
        var affectedRows = await context.SaveChangesAsync();
        
        return affectedRows > 0
            ? Result.Ok()
            : Result.Fail("Fail to delete failed email in db");
    }

    public async Task<Result> DeleteRangeFailedEmails(ICollection<Guid> ids)
    {
        await context.FailedEmails.Where(x => ids.Contains(x.Id)).ExecuteDeleteAsync();
        var affectedRows = await context.SaveChangesAsync();
        
        return affectedRows > 0
            ? Result.Ok()
            : Result.Fail("Fail to delete failed emails in db");
    }
}