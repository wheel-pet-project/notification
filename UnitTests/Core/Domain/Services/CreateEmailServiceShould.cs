using Core.Domain.Services;
using Core.Domain.SharedKernel.Exceptions.ArgumentException;
using Core.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace UnitTests.Core.Domain.Services;

public class CreateEmailServiceShould
{
    [Fact]
    public void CanCreateConfirmationEmail()
    {
        // Arrange
        var service = new CreateEmailService();
        var url = "some-url";
        var email = EmailAddress.Create("test@test.com");

        // Act
        var confirmationEmail = service.CreateConfirmationEmail(url, email);

        // Assert
        Assert.Equal(email, confirmationEmail.ToAddress);
        Assert.NotEqual(string.Empty, confirmationEmail.Subject.Value);
        Assert.Contains(url, confirmationEmail.Body.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void CanThrowValueIsRequiredExceptionIfConfirmationUrlIsNullOrEmpty(string confirmationUrl)
    {
        // Arrange
        var service = new CreateEmailService();
        var email = EmailAddress.Create("test@test.com");

        // Act
        void Act() => service.CreateConfirmationEmail(confirmationUrl, email);

        // Assert
        Assert.Throws<ValueIsRequiredException>(Act);
    }

    [Fact]
    public void CanCreateRecoverPasswordEmail()
    {
        // Arrange
        var service = new CreateEmailService();
        var url = "some-url";
        var email = EmailAddress.Create("test@test.com");

        // Act
        var recoverEmail = service.CreateRecoverPasswordEmail(url, email);

        // Assert
        Assert.Equal(email, recoverEmail.ToAddress);
        Assert.NotEqual(string.Empty, recoverEmail.Subject.Value);
        Assert.Contains(url, recoverEmail.Body.Value);
    }
    
    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void CanThrowValueIsRequiredExceptionIfRecoverUrlIsNullOrEmpty(string recoverUrl)
    {
        // Arrange
        var service = new CreateEmailService();
        var email = EmailAddress.Create("test@test.com");

        // Act
        void Act() => service.CreateRecoverPasswordEmail(recoverUrl, email);

        // Assert
        Assert.Throws<ValueIsRequiredException>(Act);
    }
}