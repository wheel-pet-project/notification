namespace Core.Exceptions;

public class InvalidEmailAddressException(string description, Exception? innerException = null) 
    : DomainException(description, innerException);