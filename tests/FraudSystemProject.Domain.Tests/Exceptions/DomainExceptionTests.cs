using Bogus;
using FluentAssertions;
using FraudSystem.Domain.Exceptions;
using Xunit.Abstractions;

namespace FraudSystemProject.Domain.Testes.Exceptions;

public class DomainExceptionTests
{
    private readonly ITestOutputHelper _outputHelper;
    private readonly Faker _faker = new Faker("pt_BR");

    public DomainExceptionTests(ITestOutputHelper outputHelper)
    {
        _outputHelper = outputHelper;
    }
    
    [Fact]
    public void Constructor_GivenMessage_ThenShouldSetMessageToException()
    {
        //Arrange
        var message = _faker.Lorem.Text();
        _outputHelper.WriteLine(message);
        // Act
        var exception = new DomainException(message);
        //Assert
        exception.Message.Should().Be(message);
    }
}