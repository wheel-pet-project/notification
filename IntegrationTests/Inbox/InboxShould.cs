using Core.Domain.EmailAggregate;
using Core.Domain.SharedKernel;
using Core.Domain.SharedKernel.ValueObjects;
using JsonNet.ContractResolvers;
using Newtonsoft.Json;
using Xunit;

namespace IntegrationTests.Inbox;

public class InboxShould : IntegrationTestBase
{
    private Infrastructure.Adapters.Postgres.Inbox.Inbox _inbox = null!;

    private readonly Email _email = Email.Create(EmailAddress.Create("test@test.com"),
        EmailPart.Create("Subject"),
        EmailPart.Create("Body"),
        EmailPart.Create("Html"));
    
    private readonly JsonSerializerSettings _jsonSerializerSettings = new()
    {
        TypeNameHandling = TypeNameHandling.All,
        ContractResolver = new PrivateSetterContractResolver()
    };
    
    [Fact]
    public async Task CanSaveEvents()
    {
        // Arrange
        _email.AddCreatedDomainEvent(Guid.NewGuid());
        _inbox = new Infrastructure.Adapters.Postgres.Inbox.Inbox(Context);

        // Act
        await _inbox.Save(_email);

        // Assert
        var existsEvents = Context.Inbox.Take(1).ToList();
        var @event  = JsonConvert.DeserializeObject<DomainEvent>(existsEvents.First().Content, _jsonSerializerSettings);
        Assert.NotNull(@event);
        Assert.Equivalent(_email.DomainEvents[0], @event);
    }
}