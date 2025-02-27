using Core.Domain.AccountContacts;
using Core.Domain.SharedKernel.Exceptions.ArgumentException;
using Core.Domain.SharedKernel.ValueObjects;
using JetBrains.Annotations;
using Xunit;

namespace UnitTests.Core.Domain.AccountContactsAggregate;

[TestSubject(typeof(AccountContacts))]
public class AccountContactsShould
{
    [Fact]
    public void CreateNewInstanceWithCorrectValues()
    {
        // Arrange
        var accountId = Guid.NewGuid();
        var emailAddress = EmailAddress.Create("test@test.com");
        var phone = Phone.Create("+79008006030");

        // Act
        var actual = AccountContacts.Create(accountId, emailAddress, phone);

        // Assert
        Assert.Equal(accountId, actual.AccountId);
        Assert.Equal(emailAddress, actual.EmailAddress);
        Assert.Equal(phone, actual.Phone);
    }

    [Fact]
    public void ThrowValueIsRequiredExceptionIfAccountIdIsEmpty()
    {
        // Arrange
        var invalidAccountId = Guid.Empty;
        var emailAddress = EmailAddress.Create("test@test.com");
        var phone = Phone.Create("+79008006030");

        // Act
        void Act()
        {
            AccountContacts.Create(invalidAccountId, emailAddress, phone);
        }

        // Assert
        Assert.Throws<ValueIsRequiredException>(Act);
    }

    [Fact]
    public void ThrowValueIsRequiredExceptionIfEmailAddressIsNull()
    {
        // Arrange
        var accountId = Guid.NewGuid();
        EmailAddress invalidEmail = null!;
        var phone = Phone.Create("+79008006030");

        // Act
        void Act()
        {
            AccountContacts.Create(accountId, invalidEmail, phone);
        }

        // Assert
        Assert.Throws<ValueIsRequiredException>(Act);
    }

    [Fact]
    public void ThrowValueIsRequiredExceptionIfPhoneIsNull()
    {
        // Arrange
        var accountId = Guid.NewGuid();
        var emailAddress = EmailAddress.Create("test@test.com");
        Phone invalidPhone = null!;

        // Act
        void Act()
        {
            AccountContacts.Create(accountId, emailAddress, invalidPhone);
        }

        // Assert
        Assert.Throws<ValueIsRequiredException>(Act);
    }
}