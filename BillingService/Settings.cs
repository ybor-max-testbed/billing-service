namespace BillingService;

public class Settings
{
    public string Host { get; init; } = "0.0.0.0";
    public int Port { get; init; } = 8080;
    public int ManagementPort { get; init; } = 8081;
}
