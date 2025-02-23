using Core.Domain.Services;
using Core.Domain.SharedKernel.Exceptions.DataConsistencyViolationException;
using Core.Domain.SharedKernel.ValueObjects;
using Core.Ports.Postgres;
using Core.Ports.Smtp;
using MediatR;

namespace Core.Application.UseCases.SendPasswordRecoveryEmail;

public class SendPasswordRecoveryEmailHandler(
    IAccountContactsRepository accountContactsRepository,
    ICreateEmailService createEmailService,
    ISmtpSender smtpSender) : IRequestHandler<SendPasswordRecoveryEmailCommand, bool>
{
    public async Task<bool> Handle(SendPasswordRecoveryEmailCommand command, CancellationToken cancellationToken)
    {
        var accountContacts = await accountContactsRepository.GetByAccountId(command.AccountId);
        if (accountContacts == null)
            throw new DataConsistencyViolationException($"Contacts not found for account id {command.AccountId}"); 
        
        var email = createEmailService.CreateRecoverPasswordEmail(command.RecoveryUrl, accountContacts.EmailAddress);
        
        return await smtpSender.SendEmail(email);
    }
}