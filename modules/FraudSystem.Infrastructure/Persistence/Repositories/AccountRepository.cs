using System.Globalization;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.Model;
using FraudSystem.Domain.Entities;
using FraudSystem.Domain.Exceptions;
using FraudSystem.Domain.Interfaces.Repository;
using FraudSystem.Infrastructure.Persistence.Context;
using FraudSystem.Infrastructure.Persistence.Documents;

namespace FraudSystem.Infrastructure.Persistence.Repositories;

public class AccountRepository(IDynamoDBContext _dbContext, DynamoDbContext _context) : IAccountRepository
{
    public async Task Create(Account account)
    {
        var request = new PutItemRequest
        {
            TableName = _context.TableName,
            Item = new Dictionary<string, AttributeValue>
            {

                ["agencia"] = new AttributeValue { S = account.AgencyNumber.Number },
                ["conta"] = new AttributeValue { S = account.AccountNumber.Number },
                ["Cpf"] = new AttributeValue { S = account.Cpf.Value },
                ["TransactionPixLimit"] = new AttributeValue
                {
                    N = account.TransactionPixLimit.Value.ToString(CultureInfo.InvariantCulture)
                },
            },
            ConditionExpression = "attribute_not_exists(agencia) AND attribute_not_exists(conta)"
        };

        try
        { 
            await _context.Client.PutItemAsync(request);
        }
        catch (ConditionalCheckFailedException)
        {
            throw new AccountAlreadyExistsException("Account already exists");
        }
    }

    public async Task<Account?> GetByAgencyAndAccount(string agency, string accountNumber)
    {
        var document = await _dbContext.LoadAsync<AccountDocument>(
            agency.ToString(),
            accountNumber.ToString()
        );

        return document?.ToDomain();
    }

    public async Task<Account> UpdatePixLimit(Account account)
    {
        var document = await _dbContext.LoadAsync<AccountDocument>(
            account.AgencyNumber.Number,
            account.AccountNumber.Number
        );

        document.TransactionPixLimit = account.TransactionPixLimit.Value;
        await _dbContext.SaveAsync(document);

        return document.ToDomain();
    }

    public async Task<decimal> DebitPixLimit(string agency, string accountNumber, decimal amount)
    {
        var request = new UpdateItemRequest
        {
            TableName = _context.TableName,
            Key = new Dictionary<string, AttributeValue>
            {
                ["agencia"] = new AttributeValue  { S = agency },
                ["conta"] = new AttributeValue { S = accountNumber },
            },
            UpdateExpression = "SET TransactionPixLimit = TransactionPixLimit - :amount",
            ConditionExpression = "attribute_exists(agencia) AND attribute_exists(conta) AND TransactionPixLimit >= :amount",
            ExpressionAttributeValues = new Dictionary<string, AttributeValue>
            {
                [":amount"] = new AttributeValue { N = amount.ToString(CultureInfo.InvariantCulture) }
            },
            ReturnValues = ReturnValue.ALL_NEW
        };

        try
        {
            var response = await _context.Client.UpdateItemAsync(request);
            return decimal.Parse(response.Attributes["TransactionPixLimit"].N, CultureInfo.InvariantCulture);
        }
        catch (ConditionalCheckFailedException)
        {
            throw new DomainException("The amount requested exceeds the amount of pix limit available.");
        }
    }

    public async Task Delete(string agency, string accountNumber)
    {
        var document = await _dbContext.LoadAsync<AccountDocument>(
            agency,
            accountNumber);
        
        await _dbContext.DeleteAsync(document);
    }
}