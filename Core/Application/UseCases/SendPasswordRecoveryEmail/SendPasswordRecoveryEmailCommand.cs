using MediatR;

namespace Core.Application.UseCases.SendPasswordRecoveryEmail;

public record SendPasswordRecoveryEmailCommand(string ToAddress, string RecoveryUrl) : IRequest<bool>;