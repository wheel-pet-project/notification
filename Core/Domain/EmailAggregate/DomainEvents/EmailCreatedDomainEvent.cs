using Core.Domain.SharedKernel;
using Core.Domain.SharedKernel.ValueObjects;

namespace Core.Domain.EmailAggregate.DomainEvents;

public record EmailCreatedDomainEvent(
    Guid EventId,
    EmailAddress ToAddress,
    EmailPart Subject,
    EmailPart Body,
    EmailPart? Html)
    : DomainEvent(EventId);