using Core.Domain.SharedKernel.Exceptions.ArgumentException;
using Core.Domain.SharedKernel.ValueObjects;
using JetBrains.Annotations;
using Xunit;

namespace UnitTests.Core.Domain.SharedKernel.ValueObjects;

[TestSubject(typeof(Phone))]
public class PhoneShould
{
    [Fact]
    public void CreateNewInstanceWithCorrectValues()
    {
        // Arrange
        var input = "+79804031134";

        // Act
        var phone = Phone.Create(input);

        // Assert
        Assert.NotNull(phone);
        Assert.Equal(input, phone.Number);
    }

    [Theory]
    [InlineData(" ")]
    [InlineData("")]
    [InlineData(null)]
    public void ThrowValueIsRequiredExceptionIfPhoneIsNullOrEmpty(string? invalidInput)
    {
        // Arrange

        // Act
        void Act()
        {
            Phone.Create(invalidInput!);
        }

        // Assert
        Assert.Throws<ValueIsRequiredException>(Act);
    }

    [Fact]
    public void TrimPhone()
    {
        // Arrange
        var input = "  +79804031134  ";

        // Act
        var phone = Phone.Create(input);

        // Assert
        Assert.NotNull(phone);
        Assert.Equal("+79804031134", phone.Number);
    }

    [Theory]
    [InlineData("+7-900-800-70-60")]
    [InlineData("59008007060")]
    [InlineData("8900800706")]
    [InlineData("9008007060")]
    public void ThrowValueIsInvalidExceptionIfPhoneNotMathedWithRegex(string? invalidInput)
    {
        // Arrange

        // Act
        void Act()
        {
            Phone.Create(invalidInput!);
        }

        // Assert
        Assert.Throws<ValueIsInvalidException>(Act);
    }

    [Fact]
    public void EqualOperatorReturnTrueForEqualPhoneNumbers()
    {
        // Arrange
        var input = "+79804031134";
        var phone1 = Phone.Create(input);
        var phone2 = Phone.Create(input);

        // Act
        var actual = phone1 == phone2;

        // Assert
        Assert.True(actual);
    }

    [Fact]
    public void NotEqualOperatorReturnTrueForNotEqualPhoneNumbers()
    {
        // Arrange
        var input1 = "+79804031134";
        var input2 = "+79808934285";
        var phone1 = Phone.Create(input1);
        var phone2 = Phone.Create(input2);

        // Act
        var actual = phone1 != phone2;

        // Assert
        Assert.True(actual);
    }
}