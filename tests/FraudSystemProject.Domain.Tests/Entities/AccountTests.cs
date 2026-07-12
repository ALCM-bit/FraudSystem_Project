using FluentAssertions;
using FraudSystem.Domain.Entities;
using FraudSystem.Domain.Exceptions;
using FraudSystem.Domain.ValueObjects;
using FraudSystemProject.TestOrchestrator.Builder;

namespace FraudSystemProject.Domain.Testes.Entities;

public class AccountTests
{
    private string cpf = "12095628470";
    private string agencyNumber = "0769";
    private string accountNumber = "1234567-4";
    private decimal pixLimit = 3233.90m;
    
    [Fact]
    public void Construtor_GivenAllParametersAreValid_ShouldSetPropertiesCorrectly()
    {
        var account = new AccountBuilder()
            .WithCpf(cpf)
            .WithAgencyNumber(agencyNumber)
            .WithAccountNumber(accountNumber)
            .WithPixLimit(pixLimit)
            .Build();
        
        account.Should().NotBeNull();
        account.Cpf.Should().Be(new Cpf(cpf));
        account.AgencyNumber.Should().Be(new AgencyNumber(agencyNumber));
        account.AccountNumber.Should().Be(new AccountNumber(accountNumber));
        account.TransactionPixLimit.Should().Be(new PixLimit(pixLimit));
    }
    
    [Fact]
    public void Equals_GivenTwoAccountsWithTheSameAgencyAndAccountNumber_ShouldReturnTrue()
    {
        var firstAccount = new AccountBuilder()
            .WithAgencyNumber(agencyNumber)
            .WithAccountNumber(accountNumber)
            .Build();
        
        var secondAccount = new AccountBuilder()
            .WithAgencyNumber(agencyNumber)
            .WithAccountNumber(accountNumber)
            .Build();
        
       var areAccountsEqual = firstAccount.Equals(secondAccount);
       
       firstAccount.AgencyNumber.Should().Be(secondAccount.AgencyNumber);
       firstAccount.AccountNumber.Should().Be(secondAccount.AccountNumber);
       areAccountsEqual.Should().BeTrue();
    }
    
    [Fact]
    public void Equals_GivenTwoAccountsWithDifferentAgencyAndAccountNumber_ShouldReturnFalse()
    {
        var firstAccount = new AccountBuilder()
            .WithAgencyNumber(agencyNumber)
            .WithAccountNumber(accountNumber)
            .Build();
        
        var secondAccount = new AccountBuilder()
            .Build();
        
        var areAccountsEqual = firstAccount.Equals(secondAccount);
       
        firstAccount.AgencyNumber.Should().NotBe(secondAccount.AgencyNumber);
        firstAccount.AccountNumber.Should().NotBe(secondAccount.AccountNumber);
        areAccountsEqual.Should().BeFalse();
    }
    
    [Fact]
    public void DebitPixLimit_GivenSufficientLimit_ShouldReduceLimit()
    {
        var debitAmount = 233.90m;
        var account = new AccountBuilder()
            .WithPixLimit(pixLimit)
            .Build();
        
        account.DebitPixLimit(debitAmount);
        
        account.Should().NotBeNull();

        account.TransactionPixLimit.Should().NotBeNull();
        account.TransactionPixLimit.Value.Should().BePositive();
        account.TransactionPixLimit.Value.Should().Be(pixLimit - debitAmount);
        account.TransactionPixLimit.Value.Should().BeLessThan(pixLimit);
    }
    
    [Fact]
    public void DebitPixLimit_GivenInsufficientLimit_ShouldThrowDomainException()
    {
        var debitAmount = 99999.90m;
        
        var account = new AccountBuilder()
            .WithPixLimit(pixLimit)
            .Build();
        
        var action = () => account.DebitPixLimit(debitAmount);
        
        action.Should().Throw<DomainException>().WithMessage("The amount requested exceeds the available pix limit.");
    }
    
    [Fact]
    public void DebitPixLimit_GivenZeroOrNegativeAmount_ShouldThrowDomainException()
    {
        var account = new AccountBuilder()
            .WithPixLimit(pixLimit)
            .Build();
        
        var actionWithZero = () => account.DebitPixLimit(0);
        var actionWithNegative = () => account.DebitPixLimit(-1);
        
        actionWithZero.Should().Throw<DomainException>().WithMessage("The transaction amount cannot be negative or zero.");
        actionWithNegative.Should().Throw<DomainException>().WithMessage("The transaction amount cannot be negative or zero.");
    }
    
    [Fact]
    public void UpdatePixLimit_GivenPositiveNewLimit_ShouldChangeLimit()
    {
        
        var account = new AccountBuilder()
            .WithPixLimit(pixLimit)
            .Build();

        var newLimit = 1000.88m;
        
        account.UpdatePixLimit(newLimit);
        
        account.TransactionPixLimit.Value.Should().BePositive();
        account.TransactionPixLimit.Value.Should().Be(newLimit);
    }
    
    [Fact]
    public void UpdatePixLimit_GivenNegativeNewLimit_ShouldThrowDomainException()
    {
        
        var account = new AccountBuilder()
            .WithPixLimit(pixLimit)
            .Build();

        var newLimit = -1112.22m;
        
        var action = () => account.UpdatePixLimit(newLimit);
        
        action.Should().Throw<DomainException>().WithMessage("The transaction amount cannot be negative.");
    }
}