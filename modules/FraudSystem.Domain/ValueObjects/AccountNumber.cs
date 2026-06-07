using FraudSystem.Domain.Exceptions;

namespace FraudSystem.Domain.ValueObjects;

public class AccountNumber
{
    public string Number { get; }
    
    public AccountNumber(string number)
    {
        if (!IsValid(number))
        {
            throw new DomainException("Invalid account number");
        }
        
        Number = number;
    }
    
    private bool IsValid(string number) => number.Length > 0;
}