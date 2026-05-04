using FraudSystem.Domain.ValueObjects;

namespace FraudSystem.Domain.Entities;

public class Account : Entity
{
    public Cpf Cpf { get; }
    public Agency Agency { get; }
    public AccountNumber AccountNumber { get; }
    public decimal TransactionPixLimit { get; }
    
    public Account(Cpf cpf, Agency agency, AccountNumber accountNumber, decimal transactionPixLimit)
    {
        Cpf = cpf;
        Agency = agency;
        AccountNumber = accountNumber;
        TransactionPixLimit = transactionPixLimit;
    }

}