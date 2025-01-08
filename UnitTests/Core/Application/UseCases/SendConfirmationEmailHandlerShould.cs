using Core.Application.UseCases.CreateConfirmationEmail;
using Core.Domain.EmailAggregate;
using Core.Domain.Services;
using Core.Domain.SharedKernel.ValueObjects;
using Core.Ports.Smtp;
using Moq;
using Xunit;

namespace UnitTests.Core.Application.UseCases;

public class SendConfirmationEmailHandlerShould
{
    private readonly CreateConfirmationEmailCommand _command = new("test@test.com", "some-confirmation-url");
    
    [Fact]
    public async Task CanSendEmail()
    {
        // Arrange
        var handlerBuilder = new HandlerBuilder();
        handlerBuilder.ConfigureSmtpSender(sendEmailShouldReturn: true);
        var handler = handlerBuilder.Build();
        
        // Act
        var result = await handler.Handle(_command, default);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task CanReturnFalseResultIfSmtpReturnFalse()
    {
        // Arrange
        var handlerBuilder = new HandlerBuilder();
        handlerBuilder.ConfigureSmtpSender(sendEmailShouldReturn: false);
        var handler = handlerBuilder.Build();
        
        // Act
        var result = await handler.Handle(_command, default);

        // Assert
        Assert.False(result);
    }

    private class HandlerBuilder
    {
        private readonly Mock<ICreateEmailService> _createEmailServiceMock = new();
        private readonly Mock<ISmtpSender> _smtpSenderMock = new();
        
        public CreateConfirmationEmailHandler Build()
        {
            _createEmailServiceMock.Setup(x => x.CreateConfirmationEmail(It.IsAny<string>(), It.IsAny<EmailAddress>()))
                .Returns(It.IsAny<Email>());
            return new CreateConfirmationEmailHandler(_createEmailServiceMock.Object, _smtpSenderMock.Object);
        }

        public void ConfigureSmtpSender(bool sendEmailShouldReturn) => _smtpSenderMock
            .Setup(x => x.SendEmail(It.IsAny<Email>())).ReturnsAsync(sendEmailShouldReturn);
    } 
}