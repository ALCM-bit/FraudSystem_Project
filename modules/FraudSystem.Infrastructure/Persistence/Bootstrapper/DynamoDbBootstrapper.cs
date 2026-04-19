using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace FraudSystem.Infrastructure.Persistence.Bootstrapper;

public class DynamoDbBootstrapper : IHostedService
{
    private readonly IAmazonDynamoDB _client;
    private readonly string _tableName;
    
    public DynamoDbBootstrapper(IAmazonDynamoDB client, IConfiguration configuration)
    {
        _client = client;
        _tableName = configuration["DynamoDB:TableName"] ?? "sua-tabela";
    }
    
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var tables = await _client.ListTablesAsync();

        if (tables.TableNames.Contains(_tableName))
        {
            return;
        }

        await _client.CreateTableAsync(new CreateTableRequest
        {
            TableName = _tableName,
            KeySchema = 
            [
                new KeySchemaElement("agencia", KeyType.HASH),
                new KeySchemaElement("conta", KeyType.RANGE)
            ],
            AttributeDefinitions = 
            [
                new AttributeDefinition("agencia", ScalarAttributeType.S),
                new AttributeDefinition("conta", ScalarAttributeType.S)
            ],
            BillingMode = BillingMode.PAY_PER_REQUEST,
        }, cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}