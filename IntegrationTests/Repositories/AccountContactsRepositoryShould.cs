using Core.Domain.AccountContacts;
using Core.Domain.SharedKernel.ValueObjects;
using Infrastructure.Adapters.Postgres;
using Infrastructure.Adapters.Postgres.Repositories;
using JetBrains.Annotations;
using Xunit;

namespace IntegrationTests.Repositories;

[TestSubject(typeof(AccountContactsRepository))]
public class AccountContactsRepositoryShould : IntegrationTestBase
{
    private readonly AccountContacts _accountContacts = AccountContacts.Create(Guid.NewGuid(),
        EmailAddress.Create("test@test.com"), Phone.Create("+79402453622"));

    [Fact]
    public async Task AddAccountContact()
    {
        // Arrange
        var repositoryBuilder = new RepositoryBuilder();
        repositoryBuilder.ConfigureContext(Context);
        var repository = repositoryBuilder.Build();

        // Act
        await repository.Add(_accountContacts);

        // Assert
        var accountContactsFromDb = await repository.GetByAccountId(_accountContacts.AccountId);
        Assert.NotNull(accountContactsFromDb);
        Assert.Equivalent(_accountContacts, accountContactsFromDb);
    }

    [Fact]
    public async Task CanGetByAccountId()
    {
        // Arrange
        var repositoryBuilder = new RepositoryBuilder();
        repositoryBuilder.ConfigureContext(Context);
        var repository = repositoryBuilder.Build();

        await repository.Add(_accountContacts);

        // Act
        var actual = await repository.GetByAccountId(_accountContacts.AccountId);

        // Assert
        Assert.NotNull(actual);
        Assert.Equivalent(_accountContacts, actual);
    }

    private class RepositoryBuilder
    {
        private DataContext _context = null!;

        public AccountContactsRepository Build()
        {
            return new AccountContactsRepository(_context);
        }

        public void ConfigureContext(DataContext context)
        {
            _context = context;
        }
    }
}