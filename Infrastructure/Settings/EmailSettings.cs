namespace Infrastructure.Settings;

public class EmailSettings
{
    public string DefaultFromAddress { get; }
    
    public string Host { get; }
    
    public int Port { get; }
    
    public string Username { get; }
    
    public string Password { get; }
}