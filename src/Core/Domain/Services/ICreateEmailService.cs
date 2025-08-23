using Core.Domain.EmailAggregate;
using Core.Domain.SharedKernel.ValueObjects;

namespace Core.Domain.Services;

public interface ICreateEmailService
{
    Email CreateConfirmationEmail(string confirmationUrl, EmailAddress toAddress);

    Email CreateRecoverPasswordEmail(string recoverUrl, EmailAddress toAddress);
}