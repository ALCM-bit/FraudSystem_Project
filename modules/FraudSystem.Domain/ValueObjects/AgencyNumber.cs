using FraudSystem.Domain.Exceptions;

namespace FraudSystem.Domain.ValueObjects;

public sealed class AgencyNumber : ValueObject
{
    public string Number { get; }
    
    public AgencyNumber(string number)
    {
        if (!IsValid(number))
        {
            throw new DomainException("Invalid Agency Number.");
        }
        
        Number = number;
    }

    private bool IsValid(string number) => number.Length > 0;

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Number;
    }
}