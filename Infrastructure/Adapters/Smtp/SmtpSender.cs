using Core.Ports.Smtp;
using FluentEmail.Core;
using Infrastructure.Settings;
using Microsoft.Extensions.Options;
using Email = Core.Domain.EmailAggregate.Email;

namespace Infrastructure.Adapters.Smtp;

public class SmtpSender(
    IFluentEmail fluentEmail,
    SmtpRetryPolicy retryPolicy, 
    IOptions<SmtpOptions> smtpOptions) : ISmtpSender
{
    private readonly SmtpOptions _smtpSettings = smtpOptions.Value;
    
    public async Task<bool> SendEmail(Email email)
    {
        var response = await retryPolicy.ExecuteAsync(() => 
            fluentEmail
                .To(email.ToAddress.Value)
                .Subject(email.Subject.Value)
                .Body(email.Body.Value)
                .SendAsync());

        return response.Successful;
    }
}