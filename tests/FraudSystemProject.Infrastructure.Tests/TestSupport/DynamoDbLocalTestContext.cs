using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.Model;
using Amazon.Runtime;
using FraudSystem.Domain.Entities;
using FraudSystem.Infrastructure.Configuration;
using FraudSystem.Infrastructure.Persistence.Context;
using FraudSystem.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.Options;

namespace FraudSystemProject.Infrastructure.Tests.TestSupport;

public sealed class DynamoDbLocalTestContext : IAsyncDisposable
{
    private const string ServiceUrl = "http://localhost:8000";
    private const string TableName = "Accounts";

    private readonly IAmazonDynamoDB _client;

    private DynamoDbLocalTestContext(IAmazonDynamoDB client, AccountRepository accountRepository)
    {
        _client = client;
        AccountRepository = accountRepository;
    }

    public AccountRepository AccountRepository { get; }

    public static async Task<DynamoDbLocalTestContext> Create()
    {
        var client = new AmazonDynamoDBClient(
            new BasicAWSCredentials("local", "local"),
            new AmazonDynamoDBConfig
            {
                ServiceURL = ServiceUrl,
                AuthenticationRegion = "us-east-1"
            });

        await EnsureAccountsTableExists(client);

        var dbContext = new DynamoDBContext(client);

        var settings = Options.Create(new DynamoDbSettings
        {
            ServiceUrl = ServiceUrl,
            TableName = TableName
        });

        var dynamoDbContext = new DynamoDbContext(client, settings);
        var accountRepository = new AccountRepository(dbContext, dynamoDbContext);

        return new DynamoDbLocalTestContext(client, accountRepository);
    }

    public Task DeleteAccount(Account account)
    {
        return AccountRepository.Delete(
            account.AgencyNumber.Number,
            account.AccountNumber.Number);
    }

    public ValueTask DisposeAsync()
    {
        _client.Dispose();
        return ValueTask.CompletedTask;
    }

    private static async Task EnsureAccountsTableExists(IAmazonDynamoDB client)
    {
        var tables = await client.ListTablesAsync();

        if (tables.TableNames.Contains(TableName))
        {
            return;
        }

        await client.CreateTableAsync(new CreateTableRequest
        {
            TableName = TableName,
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
            BillingMode = BillingMode.PAY_PER_REQUEST
        });

        do
        {
            await Task.Delay(100);
            var description = await client.DescribeTableAsync(TableName);

            if (description.Table.TableStatus == TableStatus.ACTIVE)
            {
                return;
            }
        } while (true);
    }
}
