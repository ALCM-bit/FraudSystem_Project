using FraudSystem.Application.UseCases.AccountUseCases.CreateAccount;
using FraudSystem.Domain.Entities;
using FraudSystem.Domain.Exceptions;
using FraudSystem.Domain.Interfaces.Repository;
using FraudSystem.Domain.ValueObjects;
using NSubstitute;

namespace FraudSystemProject.Application.Tests.UseCases.AccountUseCases;

public class CreateAccountTests
{
    [Fact]
    [Trait("Category", "UseCase")]
    public async Task ExecuteAsync_GivenValidParameters_ThenShouldCreateAccountAsync()
    {
        // Arrange
        var request = new CreateAccountRequest
        {
            AccountNumber = "1234-5",
            AgencyNumber = "1234",
            Cpf = "12345678901",
            TransactionPixLimit = 3000.99m
        };

        var accountRepository = Substitute.For<IAccountRepository>();
        accountRepository
            .GetByAgencyAndAccount(request.AgencyNumber, request.AccountNumber)
            .Returns(Task.FromResult<Account?>(null));
        accountRepository
            .Create(Arg.Any<Account>())
            .Returns(Task.CompletedTask);
        
        var createAccountUseCase = new CreateAccountUseCase(accountRepository);
        
        // Act
        await createAccountUseCase.ExecuteAsync(request);

        // Assert
        await accountRepository
            .Received(1)
            .GetByAgencyAndAccount(request.AgencyNumber, request.AccountNumber);
        await accountRepository
            .Received(1)
            .Create(Arg.Is<Account>(account =>
                account.Cpf.Value == request.Cpf &&
                account.AgencyNumber.Number == request.AgencyNumber &&
                account.AccountNumber.Number == request.AccountNumber &&
                account.TransactionPixLimit.Value == request.TransactionPixLimit));
    }
    
    [Fact]
    [Trait("Category", "UseCase")]
    public async Task ExecuteAsync_GivenExistingAccount_ThenShouldThrowErrorAsync()
    {
        // Arrange
        var request = new CreateAccountRequest
        {
            AccountNumber = "1234-5",
            AgencyNumber = "1234",
            Cpf = "12345678901",
            TransactionPixLimit = 3000.99m
        };

        var existingAccount = new Account(
            new Cpf(request.Cpf),
            new AgencyNumber(request.AgencyNumber),
            new AccountNumber(request.AccountNumber),
            new PixLimit(request.TransactionPixLimit));

        var accountRepository = Substitute.For<IAccountRepository>();
        accountRepository
            .GetByAgencyAndAccount(request.AgencyNumber, request.AccountNumber)
            .Returns(Task.FromResult<Account?>(existingAccount));
        
        var createAccountUseCase = new CreateAccountUseCase(accountRepository);
        
        // Act & Assert
        var exception = await Assert.ThrowsAsync<AccountAlreadyExistsException>(() =>
            createAccountUseCase.ExecuteAsync(request));

        Assert.Equal("Account already exists", exception.Message);
        
        await accountRepository
            .Received(1)
            .GetByAgencyAndAccount(request.AgencyNumber, request.AccountNumber);
        await accountRepository
            .DidNotReceive()
            .Create(Arg.Any<Account>());
    }
}
