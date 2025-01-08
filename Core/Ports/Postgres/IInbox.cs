using Core.Domain.SharedKernel;

namespace Core.Ports.Postgres;

public interface IInbox
{
    public Task<bool> Save(IAggregate aggregate);
}