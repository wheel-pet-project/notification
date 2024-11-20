using Core.Exceptions;

namespace Core.Domain;

public class FailedEmail
{
    private FailedEmail() { }
    
    private FailedEmail(Email failureEmail, DateTime creationTime) : this()
    {
        Id = Guid.NewGuid();
        FailureEmail = failureEmail;
        CreationTime = creationTime;
    }
    
    public Guid Id { get; private set; }
    
    public Email FailureEmail { get; private set; }
    
    public Guid FailureEmailId { get; }
    
    public DateTime CreationTime { get; private set; }

    public static FailedEmail Create(Email failureEmail, DateTime failureDateTime)
    {
        if (failureDateTime > DateTime.UtcNow)
            throw new InvalidCreationTimeException("Failure DateTime cannot be in the future");
        
        return new FailedEmail(failureEmail, failureDateTime);
    }
}