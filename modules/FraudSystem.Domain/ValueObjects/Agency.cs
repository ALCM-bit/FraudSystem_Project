using FraudSystem.Domain.Exceptions;

namespace FraudSystem.Domain.ValueObjects;

public class Agency
{
    public string Number { get; }
    
    public Agency(string number)
    {
        if (!IsValid(number))
        {
            throw new DomainException("Invalid Agency Number.");
        }
        
        Number = number;
    }

    private bool IsValid(string number) => number.Length > 0;

}