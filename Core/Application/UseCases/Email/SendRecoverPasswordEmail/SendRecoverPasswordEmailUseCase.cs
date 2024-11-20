using Core.Ports.Smtp;
using FluentResults;
using NotificationKafkaMessages;

namespace Core.Application.UseCases.Email.SendRecoverPasswordEmail;

public class SendRecoverPasswordEmailUseCase(IEmailSender emailSender) : IUseCase<SendRecoverPasswordEmailCommand, Result>
{
    public async Task<Result> Execute(SendRecoverPasswordEmailCommand command)
    {
        var email = Domain.Email.Create(command.ToAddress, "w", 
            "Сброс пароля",
            $"Чтобы сбросить пароль от своей учетной записи, пройдите по этой ссылке: {command.RecoveryUrl}",
            "", "");

        var sendingResult = await emailSender.SendEmail(email);
        
        return sendingResult.IsSuccess
            ? Result.Ok()
            : Result.Fail(sendingResult.Errors);
    }
}