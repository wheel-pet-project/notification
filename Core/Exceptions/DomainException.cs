namespace Core.Exceptions;

public class DomainException(string description, Exception? innerException = null) 
    : Exception(description, innerException)
{
    public string Description { get; } = description;
}