using Core.Application.UseCases.CreateRecoverPasswordEmail;
using Core.Domain.EmailAggregate;
using Core.Domain.Services;
using Core.Domain.SharedKernel.ValueObjects;
using Core.Ports.Smtp;
using Moq;
using Xunit;

namespace UnitTests.Core.Application.UseCases;

public class SendRecoverPasswordEmailHandlerShould
{
    private readonly CreateRecoverPasswordEmailCommand _command = new("test@test.com", "some-recovery-url");
    
    [Fact]
    public async Task CanSendEmail()
    {
        // Arrange
        var handlerBuilder = new HandlerBuilder();
        handlerBuilder.ConfigureSmtpSender(sendEmailShouldReturn: true);
        var handler = handlerBuilder.Build();
        
        // Act
        var result= await handler.Handle(_command, default);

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
        var result= await handler.Handle(_command, default);

        // Assert
        Assert.False(result);
    }
    
    private class HandlerBuilder
    {
        private readonly Mock<ICreateEmailService> _createEmailServiceMock = new();
        private readonly Mock<ISmtpSender> _smtpSenderMock = new();
        
        public CreateRecoverPasswordEmailHandler Build()
        {
            _createEmailServiceMock
                .Setup(x => x.CreateRecoverPasswordEmail(It.IsAny<string>(), It.IsAny<EmailAddress>()))
                .Returns(It.IsAny<Email>());
            return new CreateRecoverPasswordEmailHandler(_createEmailServiceMock.Object, _smtpSenderMock.Object);
        }

        public void ConfigureSmtpSender(bool sendEmailShouldReturn) => _smtpSenderMock
            .Setup(x => x.SendEmail(It.IsAny<Email>())).ReturnsAsync(sendEmailShouldReturn);
    } 
}