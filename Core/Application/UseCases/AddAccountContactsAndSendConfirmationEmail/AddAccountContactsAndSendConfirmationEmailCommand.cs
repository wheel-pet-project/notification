using MediatR;

namespace Core.Application.UseCases.AddAccountContactsAndSendConfirmationEmail;

public record AddAccountContactsAndSendConfirmationEmailCommand(
    Guid AccountId,
    string Email,
    string Phone,
    string ConfirmationUrl) 
    : IRequest<bool>;