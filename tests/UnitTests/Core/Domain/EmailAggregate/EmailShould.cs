using Core.Domain.EmailAggregate;
using Core.Domain.SharedKernel.Exceptions.ArgumentException;
using Core.Domain.SharedKernel.ValueObjects;
using JetBrains.Annotations;
using Xunit;

namespace UnitTests.Core.Domain.EmailAggregate;

[TestSubject(typeof(Email))]
public class EmailShould
{
    [Fact]
    public void CreateCorrectEmail()
    {
        // Arrange
        var toAddress = EmailAddress.Create("test@test.com");
        var subject = EmailPart.Create("Subject");
        var body = EmailPart.Create("Body");
        var html = EmailPart.Create("Html");

        // Act
        var email = Email.Create(toAddress, subject, body, html);

        // Assert
        Assert.Equal(toAddress, email.ToAddress);
        Assert.Equal(subject, email.Subject);
        Assert.Equal(body, email.Body);
        Assert.Equal(html, email.Html);
    }

    [Theory]
    [InlineData(null, "subject", "body")]
    [InlineData("test@test.com", null, "body")]
    [InlineData("test@test.com", "subject", null)]
    public void ThrowValueIsRequiredExceptionIfAnyRequiredPartIsNull(
        string? toAddress = null,
        string? subject = null,
        string? body = null)
    {
        // Arrange
        var to = toAddress == null ? null : EmailAddress.Create(toAddress);
        var subj = subject == null ? null : EmailPart.Create(subject);
        var bd = body == null ? null : EmailPart.Create(body);

        // Act
        void Act()
        {
            Email.Create(to, subj, bd);
        }

        // Assert
        Assert.Throws<ValueIsRequiredException>(Act);
    }
}