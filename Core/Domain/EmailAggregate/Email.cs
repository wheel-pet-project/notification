using Core.Domain.EmailAggregate.DomainEvents;
using Core.Domain.SharedKernel;
using Core.Domain.SharedKernel.Exceptions.ArgumentException;
using Core.Domain.SharedKernel.ValueObjects;

namespace Core.Domain.EmailAggregate;

public sealed class Email : Aggregate
{
    private Email(){}

    private Email(EmailAddress toAddress, EmailPart subject, EmailPart body, EmailPart? html) : this()
    {
        Id = Guid.NewGuid();
        ToAddress = toAddress;
        Subject = subject;
        Body = body;
        Html = html;
    }

    
    public Guid Id { get; private set; }
    
    public EmailAddress ToAddress { get; private set; } = null!;

    public EmailPart Subject { get; private set; } = null!;

    public EmailPart Body { get; private set; } = null!;

    public EmailPart? Html { get; private set; }

    public void AddCreatedDomainEvent(Guid eventId) =>
        AddDomainEvent(new EmailCreatedDomainEvent(eventId, ToAddress, Subject, Body, Html));
    
    public static Email Create(EmailAddress toAddress, EmailPart subject, EmailPart body, EmailPart? html = null)
    {
        if (toAddress == null) throw new ValueIsRequiredException("To address for email is required");
        if (subject == null) throw new ValueIsRequiredException("Subject for email is required");
        if (body == null) throw new ValueIsRequiredException("Body for email is required");

        return new Email(toAddress, subject, body, html);
    }
}