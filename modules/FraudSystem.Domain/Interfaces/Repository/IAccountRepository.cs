using FraudSystem.Domain.Entities;

namespace FraudSystem.Domain.Interfaces.Repository;

public interface IAccountRepository
{
    public Task Create(Account account);
    public Task<Account?> GetByAgencyAndAccount(string agency, string accountNumber);
    public Task<Account> UpdatePixLimit(Account account);
    public Task<decimal> DebitPixLimit(string agency, string accountNumber, decimal amount);
    public Task Delete(string agency, string accountNumber);
}