using MediatR;

namespace Core.Application.UseCases.CreateRecoverPasswordEmail;

public record CreateRecoverPasswordEmailCommand(string ToAddress, string RecoveryUrl) : IRequest<bool>;