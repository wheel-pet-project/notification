using Core.Domain.AccountContacts;

namespace Core.Ports.Postgres;

public interface IAccountContactsRepository
{
    Task<AccountContacts?> GetByAccountId(Guid accountId);

    Task Add(AccountContacts contacts);
}