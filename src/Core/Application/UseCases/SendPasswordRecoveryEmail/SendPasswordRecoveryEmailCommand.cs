using MediatR;

namespace Core.Application.UseCases.SendPasswordRecoveryEmail;

public record SendPasswordRecoveryEmailCommand(Guid AccountId, string RecoveryUrl) : IRequest<bool>;