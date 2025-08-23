using Core.Application.UseCases.SendPasswordRecoveryEmail;
using MediatR;

namespace Infrastructure.Adapters.Postgres.Inbox.InputConsumerEvents;

public class PasswordRecoverTokenCreatedConsumerEvent(
    Guid eventId,
    Guid accountId,
    string recoveryUrl)
    : IConvertibleToCommand
{
    public Guid EventId { get; } = eventId;
    public Guid AccountId { get; } = accountId;
    public string RecoveryUrl { get; } = recoveryUrl;

    public IRequest<bool> ToCommand()
    {
        return new SendPasswordRecoveryEmailCommand(AccountId, RecoveryUrl);
    }
}