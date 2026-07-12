using FraudSystem.Application.Exceptions;
using FraudSystem.Application.Interfaces.UseCase;
using FraudSystem.Domain.Entities;
using FraudSystem.Domain.Exceptions;
using FraudSystem.Domain.Interfaces.Repository;
using FraudSystem.Domain.ValueObjects;

namespace FraudSystem.Application.UseCases.AccountUseCases.CreateAccount;

public class CreateAccountUseCase(IAccountRepository accountRepository) : IUseCase<CreateAccountRequest>
{
    public async Task ExecuteAsync(CreateAccountRequest request)
    {
        
        var accountInDataBase = await accountRepository.GetByAgencyAndAccount(request.AgencyNumber, request.AccountNumber);
        
        if (accountInDataBase is not null)
        {
            throw new AccountAlreadyExistsException("Account already exists");
        }
        
        var account = new Account(
            new Cpf(request.Cpf), 
            new AgencyNumber(request.AgencyNumber), 
            new AccountNumber(request.AccountNumber), 
            new PixLimit(request.TransactionPixLimit)
            );

        await accountRepository.Create(account);
    }
}
