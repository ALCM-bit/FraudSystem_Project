using FraudSystem.Domain.Exceptions;

namespace FraudSystem.Domain.ValueObjects;

public class AccountNumber
{
    public double Number { get; }
    
    public AccountNumber(double number)
    {
        if (!IsValid(number))
        {
            throw new DomainException("Invalid account number");
        }
        
        Number = number;
    }
    
    private bool IsValid(double number) => number >= 0;
}