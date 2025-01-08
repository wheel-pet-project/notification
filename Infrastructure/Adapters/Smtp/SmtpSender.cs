using Core.Ports.Smtp;
using FluentEmail.Core;
using Infrastructure.Settings;
using Email = Core.Domain.EmailAggregate.Email;

namespace Infrastructure.Adapters.Smtp;

public class SmtpSender(
    IFluentEmail fluentEmail,
    SmtpRetryPolicy retryPolicy, 
    SmtpSettings smtpSettings) : ISmtpSender
{
    public async Task<bool> SendEmail(Email email)
    {
        var response = await retryPolicy.ExecuteAsync(() => 
            fluentEmail.SetFrom(smtpSettings.DefaultFromAddress)
                .To(email.ToAddress.Value)
                .CC(email.ToAddress.Value)
                .BCC(email.ToAddress.Value)
                .Subject(email.Subject.Value)
                .Body(email.Body.Value)
                .SendAsync());

        return response.Successful;
    }
}