using FraudSystem.Domain.Exceptions;
using FraudSystem.Domain.ValueObjects;

namespace FraudSystem.Domain.Entities;

public class Account :  IEquatable<Account>
{
    public Cpf Cpf { get; }
    public AgencyNumber AgencyNumber { get; }
    public AccountNumber AccountNumber { get; }
    public PixLimit TransactionPixLimit { get; private set; }
    
    public Account(Cpf cpf, AgencyNumber agency, AccountNumber accountNumber, PixLimit transactionPixLimit)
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

    public void UpdatePixLimit(PixLimit pixLimit)
    {
        TransactionPixLimit =  pixLimit;
    }

    public void DebitPixLimit(decimal transactionAmount)
    {
        TransactionPixLimit = TransactionPixLimit.Debit(transactionAmount);
    }
}