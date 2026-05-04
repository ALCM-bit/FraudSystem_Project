using FraudSystem.Domain.Exceptions;

namespace FraudSystem.Domain.ValueObjects;

public sealed class Cpf : ValueObject
{
    public string Value { get; }

    public Cpf(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException("CPF cannot be empty.");
        }

        Value = NormalizeCpf(value);
        
        if (!IsValid(Value))
        {
            throw new DomainException("Invalid CPF.");
        }
        
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
    
    private static bool IsValid(string value) =>
        value.Length == 11 && value.All(char.IsDigit);
    
    private string NormalizeCpf(string value) =>  value.Replace(".", "").Replace("-", "").Trim();
}