using Core.Domain.EmailAggregate;
using Core.Domain.SharedKernel.Exceptions.ArgumentException;
using Core.Domain.SharedKernel.ValueObjects;

namespace Core.Domain.Services;

public class CreateEmailService : ICreateEmailService
{
    public Email CreateConfirmationEmail(string confirmationUrl, EmailAddress toAddress)
    {
        if (string.IsNullOrEmpty(confirmationUrl))
            throw new ValueIsRequiredException("Confirmation url is required");
        
        var subject = EmailPart.Create("Подтвердите электронную почту");
        var body = EmailPart.Create($"Для подтверждения электронной почты пройдите по этой ссылке — {confirmationUrl}");
        
        return Email.Create(toAddress, subject, body);
    }

    public Email CreateRecoverPasswordEmail(string recoverUrl, EmailAddress toAddress)
    {
        if (string.IsNullOrEmpty(recoverUrl))
            throw new ValueIsRequiredException("Recovery url is required");
        
        var subject = EmailPart.Create("Восстановление пароля");
        var body = EmailPart.Create($"Для восстановления пароля пройдите по этой ссылке — {recoverUrl}");
        
        return Email.Create(toAddress, subject, body);
    }
}