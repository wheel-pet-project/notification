using Core.Domain.SharedKernel.Exceptions.ArgumentException;
using Core.Domain.SharedKernel.ValueObjects;
using JetBrains.Annotations;
using Xunit;

namespace UnitTests.Core.Domain.SharedKernel.ValueObjects;

[TestSubject(typeof(EmailAddress))]
public class EmailAddressShould
{
    [Fact]
    public void CreateEmailAddress()
    {
        // Arrange
        var input = "test@test.com";

        // Act
        var email = EmailAddress.Create(input);

        // Assert
        Assert.Equal(input, email.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void ThrowValueIsRequiredExceptionIfEmailAddressIsNullOrEmpty(string input)
    {
        // Arrange

        // Act
        void Act()
        {
            EmailAddress.Create(input);
        }

        // Assert
        Assert.Throws<ValueIsRequiredException>(Act);
    }

    [Fact]
    public void ParseEmailAddress()
    {
        // Arrange
        var expected = "test@test.com";
        var input = "  test@test.com  ";

        // Act
        var email = EmailAddress.Create(input);

        // Assert
        Assert.Equal(expected, email.Value);
    }

    [Fact]
    public void ThrowValueOutOfRangeExceptionIfEmailGreaterThan60()
    {
        // Arrange
        var input = new string('e', 60);
        input += "@mail.com";

        // Act
        void Act()
        {
            EmailAddress.Create(input);
        }

        // Assert
        Assert.Throws<ValueOutOfRangeException>(Act);
    }

    [Theory]
    [InlineData("@mail.com")]
    [InlineData("test@com")]
    [InlineData("test.com")]
    [InlineData("test@")]
    public void ThrowValueIsInvalidExceptionIfEmailIsInvalid(string input)
    {
        // Arrange

        // Act
        void Act()
        {
            EmailAddress.Create(input);
        }

        // Assert
        Assert.Throws<ValueIsInvalidException>(Act);
    }

    [Fact]
    public void CorrectlyDefineEqualOperator()
    {
        // Arrange
        var email1 = EmailAddress.Create("test@test.com");
        var email2 = EmailAddress.Create("test@test.com");

        // Act
        var result = email1 == email2;

        // Assert
        Assert.True(result);
    }
}