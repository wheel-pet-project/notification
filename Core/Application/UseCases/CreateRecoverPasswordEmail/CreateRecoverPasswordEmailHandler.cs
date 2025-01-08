using Core.Domain.Services;
using Core.Domain.SharedKernel.ValueObjects;
using Core.Ports.Smtp;
using MediatR;

namespace Core.Application.UseCases.CreateRecoverPasswordEmail;

public class CreateRecoverPasswordEmailHandler(
    ICreateEmailService createEmailService,
    ISmtpSender smtpSender) : IRequestHandler<CreateRecoverPasswordEmailCommand, bool>
{
    public Task<bool> Handle(CreateRecoverPasswordEmailCommand command, CancellationToken cancellationToken)
    {
        var email = createEmailService.CreateRecoverPasswordEmail(command.RecoveryUrl,
            EmailAddress.Create(command.ToAddress));
        
        return smtpSender.SendEmail(email);
    }
}