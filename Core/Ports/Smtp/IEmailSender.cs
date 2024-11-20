using FluentResults;

namespace Core.Ports.Smtp;

public interface IEmailSender
{
    Task<Result> SendEmail(Domain.Email email);
}