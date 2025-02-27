using Core.Application.UseCases.SendPasswordRecoveryEmail;
using MediatR;

namespace Infrastructure.Adapters.Postgres.Inbox.InputConsumerEvents;

public class PasswordRecoverTokenCreatedConsumerEvent(
    Guid eventId,
    Guid accountId,
    string recoveryUrl)
    : IInputConsumerEvent
{
    public Guid EventId { get; init; } = eventId;
    public Guid AccountId { get; init; } = accountId;
    public string RecoveryUrl { get; init; } = recoveryUrl;

    public IRequest<bool> ToCommand()
    {
        return new SendPasswordRecoveryEmailCommand(AccountId, RecoveryUrl);
    }
}