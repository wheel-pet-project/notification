using MediatR;

namespace Core.Domain.SharedKernel;

public record DomainEvent : INotification
{
    public DomainEvent(Guid eventId)
    {
        EventId = eventId;
    }
    
    public Guid EventId { get; init; }
}