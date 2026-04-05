using Amazon.DynamoDBv2;
using FraudSystem.Infrastructure.Configuration;
using Microsoft.Extensions.Options;

namespace FraudSystem.Infrastructure.Persistence.Context;

public class DynamoDbContext
{
    public IAmazonDynamoDB Client { get; set; }
    public string TableName { get; }
    
    public DynamoDbContext(IAmazonDynamoDB client, IOptions<DynamoDbSettings> settings)
    {
        Client = client;
        TableName = settings.Value.TableName;
    }
}