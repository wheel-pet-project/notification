using Core.Domain.SharedKernel.Exceptions.ArgumentException;
using CSharpFunctionalExtensions;

namespace Core.Domain.SharedKernel.ValueObjects;

public class EmailPart : ValueObject
{
    private EmailPart(){}
    
    private EmailPart(string part) : this()
    {
        Value = part;
    }
    
    
    public string Value { get; init; } = null!;

    public static EmailPart Create(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) throw new ValueIsRequiredException("Email address cannot be null or empty");
        
        var part = input.Trim();
        
        if (part.Length > 300) throw new ValueOutOfRangeException("Email part cannot be longer than 300 characters");

        return new EmailPart(part);
    }
    
    protected override IEnumerable<IComparable> GetEqualityComponents()
    {
        yield return Value;
    }
}