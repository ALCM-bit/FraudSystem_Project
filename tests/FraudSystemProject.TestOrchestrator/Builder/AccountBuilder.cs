using Bogus;
using Bogus.Extensions.Brazil;
using FraudSystem.Domain.Entities;
using FraudSystem.Domain.ValueObjects;

namespace FraudSystemProject.TestOrchestrator.Builder;

public class AccountBuilder
{
    private static readonly Faker Faker = new Faker("pt_BR");
    
    
    private string Cpf { get; set; } = Faker.Person.Cpf();
    private string AccountNumber { get; set; } = GenerateAccountNumber();
    private string AgencyNumber { get; set; } = Faker.Random.ReplaceNumbers("####");
    private decimal PixLimit { get; set; } = Faker.Random.Decimal(0, 10000);
    
    public Account Build()
    {
        return new Account(
            new Cpf(Cpf),
            new AgencyNumber(AgencyNumber),
            new AccountNumber(AccountNumber),
            new PixLimit(PixLimit)
        );
    }

    public AccountBuilder WithCpf(string cpf)
    {
        Cpf = cpf;
        return this;
    }
    
    public AccountBuilder WithAgencyNumber(string agencyNumber)
    {
        AgencyNumber = agencyNumber;
        return this;
    }

    public AccountBuilder WithAccountNumber(string accountNumber)
    {
        AccountNumber = accountNumber;
        return this;
    }

    public AccountBuilder WithPixLimit(decimal pixLimit)
    {
        PixLimit = pixLimit;
        return this;
    }

    private static string GenerateAccountNumber()
    {
        var length = Faker.Random.Int(1, 10);
        var number = Faker.Random.ReplaceNumbers(new string('#', length));
        return $"{number}-{string.Concat(Faker.Random.Digits(1))}";
    }
    
}