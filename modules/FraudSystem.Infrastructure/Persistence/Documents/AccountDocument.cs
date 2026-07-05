using Amazon.DynamoDBv2.DataModel;
using FraudSystem.Domain.Entities;
using FraudSystem.Domain.ValueObjects;

namespace FraudSystem.Infrastructure.Persistence.Documents;

[DynamoDBTable("Accounts")]
public class AccountDocument
{
    [DynamoDBHashKey("agencia")]
    public required string Agencia { get; set; } 

    [DynamoDBRangeKey("conta")]
    public required string AccountNumber { get; set; }

    public required string Cpf { get; set; }
    public decimal TransactionPixLimit { get; set; }
    
    public static AccountDocument FromDomain(Account account) => new()
    {
        Agencia = account.AgencyNumber.Number,
        AccountNumber = account.AccountNumber.Number,
        Cpf = account.Cpf.Value,
        TransactionPixLimit = account.TransactionPixLimit.Value
    };
    
    public Account ToDomain() => new(
        new Cpf(Cpf),
        new AgencyNumber(Agencia), 
        new AccountNumber(AccountNumber),
        new PixLimit(TransactionPixLimit)
    );
}