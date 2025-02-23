using System.Text.RegularExpressions;
using Core.Domain.SharedKernel.Exceptions.ArgumentException;
using CSharpFunctionalExtensions;

namespace Core.Domain.SharedKernel.ValueObjects;

public class Phone : ValueObject
{
    private Phone(){}

    private Phone(string number)
    {
        Number = number;
    }
    
    public string Number { get; } = null!;

    public static Phone Create(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new ValueIsRequiredException($"{nameof(input)} phone number cannot be null or whitespace.");
        
        var number = input.Trim();

        if (Regex.IsMatch(number, @"(^8|7|\+7)((\d{10})|(\s\(\d{3}\)\s\d{3}\s\d{2}\s\d{2}))") == false)
            throw new ValueIsInvalidException($"{number} is not a valid phone number");
        
        return new Phone(number);
    } 
    
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Number;
    }
}