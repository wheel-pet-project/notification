using Core.Application.UseCases.SendPasswordRecoveryEmail;
using Core.Domain.AccountContacts;
using Core.Domain.EmailAggregate;
using Core.Domain.Services;
using Core.Domain.SharedKernel.Exceptions.DataConsistencyViolationException;
using Core.Domain.SharedKernel.ValueObjects;
using Core.Ports.Postgres;
using Core.Ports.Smtp;
using JetBrains.Annotations;
using Moq;
using Xunit;

namespace UnitTests.Core.Application.UseCases;

[TestSubject(typeof(SendPasswordRecoveryEmailHandler))]
public class SendRecoverPasswordEmailHandlerShould
{
    private readonly AccountContacts _accountContacts = AccountContacts.Create(Guid.NewGuid(),
        EmailAddress.Create("test@mail.com"), Phone.Create("+79908007060"));
    private readonly SendPasswordRecoveryEmailCommand _command = new(Guid.NewGuid(), "some-recovery-url");
    
    [Fact]
    public async Task SendEmail()
    {
        // Arrange
        var handlerBuilder = new HandlerBuilder();
        handlerBuilder.ConfigureSmtpSender(sendEmailShouldReturn: true);
        handlerBuilder.ConfigureAccountContactsRepository(getByAccountIdShouldReturn: _accountContacts);
        var handler = handlerBuilder.Build();
        
        // Act
        var result = await handler.Handle(_command, TestContext.Current.CancellationToken);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task ThrowDataConsistencyViolationExceptionIfAccountContactsNotFound()
    {
        // Arrange
        var handlerBuilder = new HandlerBuilder();
        handlerBuilder.ConfigureSmtpSender(sendEmailShouldReturn: true);
        handlerBuilder.ConfigureAccountContactsRepository(getByAccountIdShouldReturn: null);
        var handler = handlerBuilder.Build();
        
        // Act
        async Task Act() => await handler.Handle(_command, TestContext.Current.CancellationToken);

        // Assert
        await Assert.ThrowsAsync<DataConsistencyViolationException>(Act);
    }

    [Fact]
    public async Task ReturnFalseResultIfSmtpReturnFalse()
    {
        // Arrange
        var handlerBuilder = new HandlerBuilder();
        handlerBuilder.ConfigureSmtpSender(sendEmailShouldReturn: false);
        handlerBuilder.ConfigureAccountContactsRepository(getByAccountIdShouldReturn: _accountContacts);
        var handler = handlerBuilder.Build();
        
        // Act
        var result= await handler.Handle(_command, TestContext.Current.CancellationToken);

        // Assert
        Assert.False(result);
    }
    
    private class HandlerBuilder
    {
        private readonly Mock<IAccountContactsRepository> _accountContactsRepository = new();
        private readonly Mock<ICreateEmailService> _createEmailServiceMock = new();
        private readonly Mock<ISmtpSender> _smtpSenderMock = new();
        
        public SendPasswordRecoveryEmailHandler Build()
        {
            _createEmailServiceMock
                .Setup(x => x.CreateRecoverPasswordEmail(It.IsAny<string>(), It.IsAny<EmailAddress>()))
                .Returns(It.IsAny<Email>());
            
            return new SendPasswordRecoveryEmailHandler(_accountContactsRepository.Object, 
                _createEmailServiceMock.Object, _smtpSenderMock.Object);
        }

        public void ConfigureSmtpSender(bool sendEmailShouldReturn) => _smtpSenderMock
            .Setup(x => x.SendEmail(It.IsAny<Email>())).ReturnsAsync(sendEmailShouldReturn);

        public void ConfigureAccountContactsRepository(AccountContacts? getByAccountIdShouldReturn) =>
            _accountContactsRepository.Setup(x => x.GetByAccountId(It.IsAny<Guid>()))
                .ReturnsAsync(getByAccountIdShouldReturn);
    } 
}