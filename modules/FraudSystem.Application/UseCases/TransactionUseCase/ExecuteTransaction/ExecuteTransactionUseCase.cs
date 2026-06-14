using FraudSystem.Application.Interfaces.UseCase;
using FraudSystem.Application.UseCases.AccountUseCases.GetAccount;
using FraudSystem.Domain.Exceptions;
using FraudSystem.Domain.Interfaces.Repository;

namespace FraudSystem.Application.UseCases.TransactionUseCase.ExecuteTransaction;

public class ExecuteTransactionUseCase(IAccountRepository accountRepository) : IUseCase<TransactionRequest>
{
    public async Task ExecuteAsync(TransactionRequest request)
    {
        var account = await accountRepository.GetByAgencyAndAccount(request.AgencyNumber, request.AccountNumber);

        if (account is null)
        {
            throw new NotFoundException("Account not found");
        }
        
        account.DebitPixLimit(request.TransactionAmount);

        await accountRepository.UpdatePixLimit(account);
    }
}