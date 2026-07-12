using FraudSystem.Domain.Exceptions;

namespace FraudSystem.Domain.ValueObjects;

public class PixLimit : ValueObject
{
    public decimal Value { get; }
    
    public PixLimit(decimal value)
    {
        if (!IsValid(value))
        {
            throw new DomainException("The amount is invalid.");
        }
        
        Value = value;
    }
    
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    private bool IsValid(decimal value)
    {
        return value >= 0;
    }

    public PixLimit Update(decimal newAmount)
    {
        if (newAmount < 0)
        {
            throw new DomainException("The transaction amount cannot be negative.");
        }
        
        return new PixLimit(newAmount);
    }
    
    public PixLimit Debit(decimal transactionAmount)
    {
        if (transactionAmount <= 0)
        {
            throw new DomainException("The transaction amount cannot be negative or zero.");
        }

        if (transactionAmount > Value)
        {
            throw new DomainException("The amount requested exceeds the available pix limit.");
        }
        
        return new PixLimit(Value - transactionAmount);
    }
}