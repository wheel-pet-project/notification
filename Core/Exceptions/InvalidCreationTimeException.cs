namespace Core.Exceptions;

public class InvalidCreationTimeException(string description, Exception? innerException = null) 
    : DomainException(description, innerException);