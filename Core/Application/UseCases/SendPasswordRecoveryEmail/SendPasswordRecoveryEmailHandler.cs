using Core.Domain.Services;
using Core.Domain.SharedKernel.ValueObjects;
using Core.Ports.Smtp;
using MediatR;

namespace Core.Application.UseCases.SendPasswordRecoveryEmail;

public class SendPasswordRecoveryEmailHandler(
    ICreateEmailService createEmailService,
    ISmtpSender smtpSender) : IRequestHandler<SendPasswordRecoveryEmailCommand, bool>
{
    public Task<bool> Handle(SendPasswordRecoveryEmailCommand command, CancellationToken cancellationToken)
    {
        var email = createEmailService.CreateRecoverPasswordEmail(command.RecoveryUrl,
            EmailAddress.Create(command.ToAddress));
        
        return smtpSender.SendEmail(email);
    }
}