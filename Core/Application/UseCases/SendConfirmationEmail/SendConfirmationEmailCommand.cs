using MediatR;

namespace Core.Application.UseCases.SendConfirmationEmail;

public record SendConfirmationEmailCommand(string ToAddress, string ConfirmationUrl) : IRequest<bool>;