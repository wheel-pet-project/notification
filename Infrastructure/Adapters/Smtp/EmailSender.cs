using Core.Ports.Smtp;
using FluentEmail.Core;
using FluentResults;
using Infrastructure.Settings;

namespace Infrastructure.Adapters.Smtp;

public class EmailSender(IFluentEmail fluentEmail,
    EmailRetryPolicy retryPolicy) : IEmailSender
{
    public async Task<Result> SendEmail(Core.Domain.Email email)
    {
        var response = await retryPolicy.ExecuteAsync(() => fluentEmail.SetFrom(email.FromAddress)
            .To(email.ToAddress)
            .CC(email.ToAddress)
            .BCC(email.ToAddress)
            .ReplyTo(email.ToAddress)
            .Subject(email.Subject)
            .Body(email.Body)
            .SendAsync());
        
        return response.Successful
            ? Result.Ok()
            : Result.Fail($"Failed to send email to {email.ToAddress}, error message: " +
                          $"{string.Join(' ',response.ErrorMessages)}");
    }
}