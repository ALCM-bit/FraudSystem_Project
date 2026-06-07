using Amazon.DynamoDBv2.DataModel;
using FraudSystem.Domain.Entities;
using FraudSystem.Domain.Interfaces.Repository;
using FraudSystem.Infrastructure.Persistence.Documents;

namespace FraudSystem.Infrastructure.Persistence.Repositories;

public class AccountRepository(IDynamoDBContext _dbContext) : IAccountRepository
{
    public async Task Create(Account account)
    {
        var document = AccountDocument.FromDomain(account);
        await _dbContext.SaveAsync(document);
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
            account.Agency.Number,
            account.AccountNumber.Number
        );

        document.TransactionPixLimit = account.TransactionPixLimit;
        await _dbContext.SaveAsync(document);

        return document.ToDomain();
    }

    public async Task Delete(string agency, string accountNumber)
    {
        var document = await _dbContext.LoadAsync<AccountDocument>(
            agency,
            accountNumber);
        
        await _dbContext.DeleteAsync(document);
    }
}