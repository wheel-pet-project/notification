namespace Core.Exceptions;

public class InvalidValueException(string description, Exception? innerException = null) 
    : DomainException(description, innerException);