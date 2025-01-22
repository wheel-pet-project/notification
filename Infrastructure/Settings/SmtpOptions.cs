namespace Infrastructure.Settings;

public class SmtpOptions
{
    public required string DefaultFromAddress { get; init; }
    
    public required string Host { get; init; }
    
    public required int Port { get; init; }
    
    public required string Username { get; init; }
    
    public required string Password { get; init; }
}