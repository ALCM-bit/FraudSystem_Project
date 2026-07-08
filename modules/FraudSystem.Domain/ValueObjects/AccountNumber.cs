using System.Text.RegularExpressions;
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

    private bool IsValid(string number)
    {
        return !string.IsNullOrWhiteSpace(number) && Regex.IsMatch(number, @"^\d{1,10}-\d$");
    }
    
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Number;
    }
}