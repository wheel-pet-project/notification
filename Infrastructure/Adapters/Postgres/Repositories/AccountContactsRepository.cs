using Core.Domain.AccountContacts;
using Core.Ports.Postgres;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Adapters.Postgres.Repositories;

public class AccountContactsRepository(DataContext context) : IAccountContactsRepository
{
    public async Task<AccountContacts?> GetByAccountId(Guid accountId)
    {
        return await context.AccountContacts.FirstOrDefaultAsync(x => x.AccountId == accountId);
    }

    public async Task Add(AccountContacts contacts)
    {
        await context.AccountContacts.AddAsync(contacts);
        await context.SaveChangesAsync();
    }
}