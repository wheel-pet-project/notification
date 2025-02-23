using Core.Domain.AccountContacts;
using Core.Domain.Services;
using Core.Domain.SharedKernel.ValueObjects;
using Core.Ports.Postgres;
using Core.Ports.Smtp;
using MediatR;

namespace Core.Application.UseCases.AddAccountContactsAndSendConfirmationEmail;

public class AddAccountContactsAndSendConfirmationEmailHandler(
    IAccountContactsRepository accountContactsRepository,
    ICreateEmailService createEmailService, 
    ISmtpSender smtpSender) 
    : IRequestHandler<AddAccountContactsAndSendConfirmationEmailCommand, bool>
{
    public async Task<bool> Handle(AddAccountContactsAndSendConfirmationEmailCommand command, CancellationToken _)
    {
        var emailAddress = EmailAddress.Create(command.Email);
        var phone = Phone.Create(command.Phone);
        var accountContacts = AccountContacts.Create(command.AccountId, emailAddress, phone);
        
        await accountContactsRepository.Add(accountContacts);
        
        var email = createEmailService.CreateConfirmationEmail(command.ConfirmationUrl, emailAddress);
        
        return await smtpSender.SendEmail(email);
    }
}