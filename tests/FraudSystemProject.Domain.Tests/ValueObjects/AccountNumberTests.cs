using Bogus;
using FluentAssertions;
using FraudSystem.Domain.Exceptions;
using FraudSystem.Domain.ValueObjects;
using Xunit.Abstractions;

namespace FraudSystemProject.Domain.Testes.ValueObjects;

public class AccountNumberTests
{
    private readonly Faker _faker = new Faker("pt_BR");
    private readonly ITestOutputHelper _testOutputHelper;

    public AccountNumberTests(ITestOutputHelper testOutputHelper)
    {
        _testOutputHelper = testOutputHelper;
    }
    
    [Fact]
    public void FluentAssertionsGivenAnValidAccountNumber_WhenCreatingANewAccountNumber_ThenItCreatesANewAccountNumber()
    {
        // Arrange
        var faker = new Faker();

        var length = faker.Random.Int(1, 10);
        var number = faker.Random.ReplaceNumbers(new string('#', length));
        var expectedNumber = $"{number}-{string.Concat(faker.Random.Digits(1))}";

        // Act
        var accountNumber = new AccountNumber(expectedNumber);

        // Assert
        //Assert.NotNull(accountNumber);
        //Assert.Equal(expectedNumber, accountNumber.Number);
        accountNumber.Should().NotBeNull();
        accountNumber.Number.Should().NotBeNullOrWhiteSpace();
        accountNumber.Number.Should().Be(expectedNumber);
    }
    
    [Theory]
    [InlineData("01158797332-8")]
    [InlineData("01158797332")]
    [InlineData("-8")]
    [Trait("Approach", "Unit Testing")]
    public void GivenAnInvalidAccountNumber_WhenCreatingANewAccountNumber_ThenThrows(string accountNumber)
    {
        //Arrange
        _testOutputHelper.WriteLine($"Account number: {accountNumber}");
        //Act
        var exception =  Assert.Throws<DomainException>(() => new AccountNumber(accountNumber));
        
        //Assert
        Assert.Equal("Invalid account number", exception.Message);
    }
}