using Core.Application.UseCases.SendConfirmationEmail;
using MediatR;

namespace Infrastructure.Adapters.Postgres.Inbox.InputConsumerEvents;

public class ConfirmationTokenCreatedConsumerEvent(
    Guid eventId, 
    string email, 
    string confirmationUrl) 
    : IInputConsumerEvent
{
    public Guid EventId { get; init; } = eventId;

    public string Email { get; init; } = email;
    
    public string ConfirmationUrl { get; init; } = confirmationUrl;
    
    public IRequest<bool> ToCommand() => new SendConfirmationEmailCommand(Email, ConfirmationUrl);
}