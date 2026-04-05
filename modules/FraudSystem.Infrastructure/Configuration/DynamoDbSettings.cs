namespace FraudSystem.Infrastructure.Configuration;

public class DynamoDbSettings
{
    public string ServiceUrl { get; init; } = string.Empty;
    public string TableName { get; init; } = string.Empty;
}