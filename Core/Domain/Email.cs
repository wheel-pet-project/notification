using System.Text.RegularExpressions;
using Core.Exceptions;

namespace Core.Domain;

public class Email
{
    private Email() { }

    private Email(string toAddress, string fromAddress, string subject, string body, 
        string html, string raw)
    {
        ToAddress = toAddress;
        FromAddress = fromAddress;
        Subject = subject;
        Body = body;
        Html = html;
        Raw = raw;
    }
    
    public string ToAddress { get; private set; }
    
    public string FromAddress { get; private set; }
    
    public string Subject { get; private set; }
    
    public string Body { get; private set; }
   
    public string Html { get; private set; }
    
    // todo: убрать Raw если не будет нужна
    public string Raw { get; private set; }

    
    public static Email Create(string toAddress, string fromAddress, string subject, string body, 
        string html, string raw)
    {
        if (Regex.IsMatch(toAddress, @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$")) 
            throw new InvalidEmailAddressException("Invalid email address");
        if (Regex.IsMatch(fromAddress, @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$")) 
            throw new InvalidEmailAddressException("Invalid email address");
        if (string.IsNullOrWhiteSpace(subject))
            throw new InvalidValueException("Invalid subject");
        if (string.IsNullOrWhiteSpace(body))
            throw new InvalidValueException("Invalid body");
        if (string.IsNullOrWhiteSpace(html))
            throw new InvalidValueException("Invalid html");
        if (string.IsNullOrWhiteSpace(raw))
            throw new InvalidValueException("Invalid raw");
        
        return new Email(toAddress, fromAddress, subject, body, html, raw);
    }
}