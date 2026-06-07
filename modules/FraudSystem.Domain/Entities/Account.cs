using FraudSystem.Domain.Exceptions;
using FraudSystem.Domain.ValueObjects;

namespace FraudSystem.Domain.Entities;

public class Account : Entity
{
    public Cpf Cpf { get; }
    public Agency Agency { get; }
    public AccountNumber AccountNumber { get; }
    public decimal TransactionPixLimit { get; private set; }
    
    public Account(Cpf cpf, Agency agency, AccountNumber accountNumber, decimal transactionPixLimit)
    {
        Cpf = cpf;
        Agency = agency;
        AccountNumber = accountNumber;
        TransactionPixLimit = transactionPixLimit;
    }

    public void UpdatePixLimit(decimal newLimit)
    {
        if (newLimit < 0)
        {
            throw new DomainException("The amount of pix limit cannot be negative.");
        }
        
        TransactionPixLimit = newLimit;
    }

}