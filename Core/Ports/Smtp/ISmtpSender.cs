using Core.Domain.EmailAggregate;

namespace Core.Ports.Smtp;

public interface ISmtpSender
{
    Task<bool> SendEmail(Email email);
}