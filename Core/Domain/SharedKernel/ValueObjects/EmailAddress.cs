using System.Text.RegularExpressions;
using Core.Domain.SharedKernel.Exceptions.ArgumentException;
using CSharpFunctionalExtensions;

namespace Core.Domain.SharedKernel.ValueObjects;

public class EmailAddress : ValueObject
{
    private EmailAddress(){}

    private EmailAddress(string address) : this()
    {
        Value = address;
    }
    
    
    public string Value { get; init; } = null!;

    public static EmailAddress Create(string input)
    {
        if (string.IsNullOrEmpty(input)) throw new ValueIsRequiredException("Email address cannot be null or empty");
        
        var address = input.Trim();
        
        if (address.Length > 60) throw new ValueOutOfRangeException("Email address cannot be longer than 60 characters");
        
        if (Regex.IsMatch(address, @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$") == false)
            throw new ValueIsInvalidException("Email address is not valid");
        
        return new EmailAddress(address);
    }
    
    protected override IEnumerable<IComparable> GetEqualityComponents()
    {
        yield return Value;
    }
}