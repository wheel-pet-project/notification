namespace Core.Exceptions;

public class DomainException(string description, Exception? innerException = null) : Exception;