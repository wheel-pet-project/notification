using Core.Application.UseCases.AddAccountContactsAndSendConfirmationEmail;
using Core.Application.UseCases.SendPasswordRecoveryEmail;
using Core.Domain.AccountContacts;
using Core.Domain.EmailAggregate;
using Core.Domain.Services;
using Core.Domain.SharedKernel.ValueObjects;
using Core.Ports.Postgres;
using Core.Ports.Smtp;
using JetBrains.Annotations;
using Moq;
using Xunit;

namespace UnitTests.Core.Application.UseCases;

[TestSubject(typeof(AddAccountContactsAndSendConfirmationEmailHandler))]
public class AddAccountContactsAndSendConfirmationEmailHandlerShould
{
    private readonly AccountContacts _accountContacts = AccountContacts.Create(Guid.NewGuid(),
        EmailAddress.Create("test@mail.com"), Phone.Create("+79908007060"));
    
    [Fact]
    public async Task CreateAccountContactsAndSendEmail()
    {
        // Arrange
        var command =
            new AddAccountContactsAndSendConfirmationEmailCommand(Guid.NewGuid(), "test@mail.com", "+79908007060",
                "someurl/");
        var handlerBuilder = new HandlerBuilder();
        handlerBuilder.ConfigureAccountContactsRepository(getByAccountIdShouldReturn: _accountContacts);
        handlerBuilder.ConfigureSmtpSender(sendEmailShouldReturn: true);
        var handler = handlerBuilder.Build();

        // Act
        await handler.Handle(command, TestContext.Current.CancellationToken);

        // Assert
        handlerBuilder.VerifyAccountContactsRepositoryCalls(addMethodCalledTimes: 1);
    }
    
    private class HandlerBuilder
    {
        private readonly Mock<IAccountContactsRepository> _accountContactsRepository = new();
        private readonly Mock<ICreateEmailService> _createEmailServiceMock = new();
        private readonly Mock<ISmtpSender> _smtpSenderMock = new();
        
        public AddAccountContactsAndSendConfirmationEmailHandler Build()
        {
            _createEmailServiceMock
                .Setup(x => x.CreateRecoverPasswordEmail(It.IsAny<string>(), It.IsAny<EmailAddress>()))
                .Returns(It.IsAny<Email>());
            
            return new AddAccountContactsAndSendConfirmationEmailHandler(_accountContactsRepository.Object, 
                _createEmailServiceMock.Object, _smtpSenderMock.Object);
        }
        
        public void ConfigureSmtpSender(bool sendEmailShouldReturn) => _smtpSenderMock
            .Setup(x => x.SendEmail(It.IsAny<Email>())).ReturnsAsync(sendEmailShouldReturn);

        public void ConfigureAccountContactsRepository(AccountContacts? getByAccountIdShouldReturn) =>
            _accountContactsRepository.Setup(x => x.GetByAccountId(It.IsAny<Guid>()))
                .ReturnsAsync(getByAccountIdShouldReturn);
        public void VerifyAccountContactsRepositoryCalls(int addMethodCalledTimes) =>
            _accountContactsRepository.Verify(x => x.Add(It.IsAny<AccountContacts>()),
                Times.Exactly(addMethodCalledTimes));
    }
}