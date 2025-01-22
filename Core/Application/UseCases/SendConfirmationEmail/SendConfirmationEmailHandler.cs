using Core.Domain.Services;
using Core.Domain.SharedKernel.ValueObjects;
using Core.Ports.Smtp;
using MediatR;

namespace Core.Application.UseCases.SendConfirmationEmail;

public class SendConfirmationEmailHandler(
    ICreateEmailService createEmailService,
    ISmtpSender smtpSender) : IRequestHandler<SendConfirmationEmailCommand, bool>
{
    public Task<bool> Handle(SendConfirmationEmailCommand command, CancellationToken cancellationToken)
    {
        var email = createEmailService.CreateConfirmationEmail(command.ConfirmationUrl,
            EmailAddress.Create(command.ToAddress));
        
        return smtpSender.SendEmail(email);
    }
}