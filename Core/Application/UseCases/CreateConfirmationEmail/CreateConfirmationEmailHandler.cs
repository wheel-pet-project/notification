using Core.Domain.Services;
using Core.Domain.SharedKernel.ValueObjects;
using Core.Ports.Smtp;
using MediatR;

namespace Core.Application.UseCases.CreateConfirmationEmail;

public class CreateConfirmationEmailHandler(
    ICreateEmailService createEmailService,
    ISmtpSender smtpSender) : IRequestHandler<CreateConfirmationEmailCommand, bool>
{
    public Task<bool> Handle(CreateConfirmationEmailCommand command, CancellationToken cancellationToken)
    {
        var email = createEmailService.CreateConfirmationEmail(command.ConfirmationUrl,
            EmailAddress.Create(command.ToAddress));
        
        return smtpSender.SendEmail(email);
    }
}