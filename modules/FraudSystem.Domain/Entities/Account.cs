using FraudSystem.Domain.Exceptions;
using FraudSystem.Domain.ValueObjects;

namespace FraudSystem.Domain.Entities;

public class Account :  IEquatable<Account>
{
    public Cpf Cpf { get; }
    public AgencyNumber AgencyNumber { get; }
    public AccountNumber AccountNumber { get; }
    public decimal TransactionPixLimit { get; private set; }
    
    public Account(Cpf cpf, AgencyNumber agency, AccountNumber accountNumber, decimal transactionPixLimit)
    {
        Cpf = cpf;
        AgencyNumber = agency;
        AccountNumber = accountNumber;
        TransactionPixLimit = transactionPixLimit;
    }
    
    public bool Equals(Account? other) => 
        other is not null && 
        ((ReferenceEquals(this, other)) ||
         (AgencyNumber.Equals(other.AgencyNumber) && AccountNumber.Equals(other.AccountNumber)));

    public void UpdatePixLimit(decimal newLimit)
    {
        if (newLimit < 0)
        {
            throw new DomainException("The amount of pix limit cannot be negative.");
        }
        
        TransactionPixLimit = newLimit;
    }

    public void DebitPixLimit(decimal transactionAmount)
    {
        if (transactionAmount <= 0)
        {
            throw new DomainException("The amount of pix limit cannot be negative or 0.");
        }

        if (TransactionPixLimit < transactionAmount)
        {
            throw new DomainException("The amount requested exceeds the amount of pix limit avaliable.");
        }
        
        TransactionPixLimit = TransactionPixLimit - transactionAmount;
    }
}