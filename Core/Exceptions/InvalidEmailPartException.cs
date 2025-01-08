namespace Core.Exceptions;

public class InvalidEmailPartException(string description, Exception? innerException = null) 
    : DomainException(description, innerException);