using MediatR;

namespace Core.Application.UseCases.CreateConfirmationEmail;

public record CreateConfirmationEmailCommand(string ToAddress, string ConfirmationUrl) : IRequest<bool>;