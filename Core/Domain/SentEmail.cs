using Core.Exceptions;

namespace Core.Domain;

public class SentEmail
{
    private SentEmail() { }

    private SentEmail(DateTime creationTime, string toAddress, Type typeOfMessage)
    {
        Id = Guid.NewGuid();
        CreationTime = creationTime;
        ToAddress = toAddress;
        TypeOfMessage = typeOfMessage;
    }
    
    public Guid Id { get; private set; }
    
    public DateTime CreationTime { get; private set; }
    
    public string ToAddress { get; private set; }
    
    public Type TypeOfMessage { get; private set; }

    public static SentEmail Create(DateTime creationTime, string toAddress, Type typeOfMessage)
    {
        if (creationTime > DateTime.UtcNow)
            throw new InvalidCreationTimeException("Creation time cannot be in the future");
        if (string.IsNullOrEmpty(toAddress))
            throw new InvalidValueException("Address cannot be empty");
        if (typeOfMessage == null)
            throw new InvalidValueException("Message type cannot be null");
        
        return new SentEmail(creationTime, toAddress, typeOfMessage);
    }
}