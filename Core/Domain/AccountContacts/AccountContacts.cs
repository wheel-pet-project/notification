using Core.Domain.SharedKernel.Exceptions.ArgumentException;
using Core.Domain.SharedKernel.ValueObjects;

namespace Core.Domain.AccountContacts;

public class AccountContacts
{
    private AccountContacts()
    {
    }

    private AccountContacts(Guid accountId, EmailAddress emailAddress, Phone phone)
    {
        AccountId = accountId;
        EmailAddress = emailAddress;
        Phone = phone;
    }


    public Guid AccountId { get; private set; }
    public EmailAddress EmailAddress { get; private set; }
    public Phone Phone { get; private set; }

    public static AccountContacts Create(Guid accountId, EmailAddress emailAddress, Phone phone)
    {
        if (accountId == Guid.Empty) throw new ValueIsRequiredException($"{nameof(accountId)} cannot be empty");
        if (emailAddress == null) throw new ValueIsRequiredException($"{nameof(emailAddress)} cannot be null");
        if (phone == null) throw new ValueIsRequiredException($"{nameof(phone)} cannot be null");

        return new AccountContacts(accountId, emailAddress, phone);
    }
}