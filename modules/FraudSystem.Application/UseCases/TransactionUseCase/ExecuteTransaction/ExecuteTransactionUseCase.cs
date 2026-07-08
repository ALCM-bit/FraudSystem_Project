using FraudSystem.Application.Exceptions;
using FraudSystem.Application.Interfaces.UseCase;
using FraudSystem.Domain.Interfaces.Repository;

namespace FraudSystem.Application.UseCases.TransactionUseCase.ExecuteTransaction;

public class ExecuteTransactionUseCase(IAccountRepository accountRepository) : IUseCase<TransactionRequest, TransactionResponse>
{
    public async Task<TransactionResponse> ExecuteAsync(TransactionRequest request)
    {
        var account = await accountRepository.GetByAgencyAndAccount(request.AgencyNumber, request.AccountNumber);

        if (account is null)
        {
            throw new NotFoundException("Account not found");
        }
        
        account.DebitPixLimit(request.TransactionAmount);

        var newLimit = await accountRepository.DebitPixLimit(
            account.AgencyNumber.Number,
            account.AccountNumber.Number,
            request.TransactionAmount);
        
        return new TransactionResponse {
            AgencyNumber = account.AgencyNumber.Number,
            AccountNumber = account.AccountNumber.Number,
            TransactionPixLimit = newLimit,
        };
    }
}
