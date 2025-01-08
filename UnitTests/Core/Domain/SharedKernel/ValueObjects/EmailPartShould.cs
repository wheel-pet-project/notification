using Core.Domain.SharedKernel.Exceptions.ArgumentException;
using Core.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace UnitTests.Core.Domain.SharedKernel.ValueObjects;

public class EmailPartShould
{
    [Fact]
    public void CanCreateCorrectEmailPart()
    {
        // Arrange
        var input = "some part";

        // Act
        var part = EmailPart.Create(input);

        // Assert
        Assert.Equal(input, part.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void CanThrowValueIsRequiredExceptionWhenPartIsNullOrEmpty(string input)
    {
        // Arrange

        // Act
        void Act() => EmailPart.Create(input);
        
        // Assert
        Assert.Throws<ValueIsRequiredException>(Act);
    }

    [Fact]
    public void CanParseEmailPart()
    {
        // Arrange
        var expected = "some part";
        var input = "   some part    ";

        // Act
        var part = EmailPart.Create(input);

        // Assert
        Assert.Equal(expected, part.Value);
    }

    [Fact]
    public void CanThrowValueOutOfRangeExceptionIfPartGreaterThan300()
    {
        // Arrange
        var input = new string('*', 301);

        // Act
        void Act() => EmailPart.Create(input);
        
        // Assert
        Assert.Throws<ValueOutOfRangeException>(Act);
    }

    [Fact]
    public void CanCorrectlyDefineEqualOperator()
    {
        // Arrange
        var part1 = EmailPart.Create("some part");
        var part2 = EmailPart.Create("some part");

        // Act
        var result = part1 == part2;

        // Assert
        Assert.True(result);
    }
}