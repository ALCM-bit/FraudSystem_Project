using System.Text.RegularExpressions;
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

    private bool IsValid(string number)
    {
        return !string.IsNullOrWhiteSpace(number) && Regex.IsMatch(number, @"^\d{4}$");
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Number;
    }
}