using Core.Application.UseCases.AddAccountContactsAndSendConfirmationEmail;
using MediatR;

namespace Infrastructure.Adapters.Postgres.Inbox.InputConsumerEvents;

public class AccountCreatedConsumerEvent(
    Guid eventId,
    Guid accountId,
    string email,
    string phone,
    string confirmationUrl)
    : IInputConsumerEvent
{
    public Guid EventId { get; init; } = eventId;
    public Guid AccountId { get; init; } = accountId;
    public string Email { get; init; } = email;
    public string Phone { get; init; } = phone;
    public string ConfirmationUrl { get; init; } = confirmationUrl;

    public IRequest<bool> ToCommand()
    {
        return new AddAccountContactsAndSendConfirmationEmailCommand(AccountId, Email,
            Phone, ConfirmationUrl);
    }
}