using Core.Application.UseCases.SendPasswordRecoveryEmail;
using MediatR;

namespace Infrastructure.Adapters.Postgres.Inbox.InputConsumerEvents;

public class PasswordRecoverTokenCreatedConsumerEvent(
    Guid eventId, 
    string email, 
    string recoveryUrl)
    : IInputConsumerEvent
{
    public Guid EventId { get; init; } = eventId;

    public string Email { get; init; } = email;
    
    public string RecoveryUrl { get; init; } = recoveryUrl;
    
    public IRequest<bool> ToCommand() => new SendPasswordRecoveryEmailCommand(Email, RecoveryUrl);
}