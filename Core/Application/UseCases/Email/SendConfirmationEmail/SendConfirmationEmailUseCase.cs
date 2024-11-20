using Core.Ports.Smtp;
using FluentResults;
using NotificationKafkaMessages;

namespace Core.Application.UseCases.Email.SendConfirmationEmail;

public class SendConfirmationEmailUseCase(IEmailSender emailSender) : IUseCase<SendConfirmationEmailCommand, Result>
{
    public async Task<Result> Execute(SendConfirmationEmailCommand command)
    {
        var email = Domain.Email.Create(command.ToAddress, "w", 
            "Подтвердите свою электронную почту",
            $"Подтвердите свою электронную почту, пройдите по этой ссылке для подтверждения: {command.ConfirmationUrl}",
            "", "");

        var sendingResult = await emailSender.SendEmail(email);
        
        return sendingResult.IsSuccess
            ? Result.Ok()
            : Result.Fail(sendingResult.Errors);
    }
}