using FraudSystem.Domain.Exceptions;

namespace FraudSystem.Domain.ValueObjects;

public class Agency
{
    public int Number { get; }
    
    public Agency(int number)
    {
        if (!IsValid(number))
        {
            throw new DomainException("Invalid Agency Number.");
        }
        
        Number = number;
    }

    private bool IsValid(int number) => number >= 0;

}