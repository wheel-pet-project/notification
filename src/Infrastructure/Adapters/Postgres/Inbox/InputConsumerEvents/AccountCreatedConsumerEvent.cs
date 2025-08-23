using Core.Application.UseCases.AddAccountContactsAndSendConfirmationEmail;
using MediatR;

namespace Infrastructure.Adapters.Postgres.Inbox.InputConsumerEvents;

public class AccountCreatedConsumerEvent(
    Guid eventId,
    Guid accountId,
    string email,
    string phone,
    string confirmationUrl)
    : IConvertibleToCommand
{
    public Guid EventId { get; } = eventId;
    public Guid AccountId { get; } = accountId;
    public string Email { get; } = email;
    public string Phone { get; } = phone;
    public string ConfirmationUrl { get; } = confirmationUrl;

    public IRequest<bool> ToCommand()
    {
        return new AddAccountContactsAndSendConfirmationEmailCommand(AccountId, Email,
            Phone, ConfirmationUrl);
    }
}