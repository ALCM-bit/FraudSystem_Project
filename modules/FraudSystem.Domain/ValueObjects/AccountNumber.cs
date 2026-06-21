using FraudSystem.Domain.Exceptions;

namespace FraudSystem.Domain.ValueObjects;

public sealed class AccountNumber : ValueObject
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
    
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Number;
    }
}