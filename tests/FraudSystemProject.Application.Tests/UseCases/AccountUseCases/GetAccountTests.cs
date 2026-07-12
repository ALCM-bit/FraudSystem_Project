using FluentAssertions;
using FraudSystem.Application.UseCases.AccountUseCases.GetAccount;
using FraudSystem.Domain.Entities;
using FraudSystem.Domain.Interfaces.Repository;
using FraudSystem.Domain.ValueObjects;
using NSubstitute;

namespace FraudSystemProject.Application.Tests.UseCases.AccountUseCases;

public class GetAccountTests
{
    [Fact]
    public async Task GivenAValidAccountAndAgencyNumber_WhenGettingAccount_ThenReturnAccount()
    {
        //Arrange
        var request = new GetAccountRequest
        {
            AgencyNumber = "0001",
            AccountNumber = "12345-2"
        };

        var cpf = "682.435.660-31";
        var pixLimit = 30000.98m;

        var account = new Account(new Cpf(cpf), new AgencyNumber(request.AgencyNumber), new AccountNumber(request.AccountNumber), new PixLimit(pixLimit));
        var accountMoqRepository = Substitute.For<IAccountRepository>();
        
        accountMoqRepository
            .GetByAgencyAndAccount(request.AgencyNumber, request.AccountNumber)
            .Returns(Task.FromResult<Account?>(account));
        
        var getAccountUseCase = new GetAccountUseCase(accountMoqRepository);
        
        //Act
        var response = await getAccountUseCase.ExecuteAsync(request);
        
        //Asert
        accountMoqRepository.Received(1)
            .GetByAgencyAndAccount(request.AgencyNumber, request.AccountNumber);
        
        response.Should().NotBeNull();
        response.AccountNumber.Should().Be(request.AccountNumber);
        response.AgencyNumber.Should().Be(request.AgencyNumber);
        response.Cpf.Should().Be("68243566031");
        response.TransactionPixLimit.Should().Be(pixLimit);
    }
}