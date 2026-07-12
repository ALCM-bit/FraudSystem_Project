using FraudSystem.Application.Exceptions;
using FraudSystem.Application.Interfaces.UseCase;
using FraudSystem.Domain.Interfaces.Repository;

namespace FraudSystem.Application.UseCases.AccountUseCases.GetAccount;

public class GetAccountUseCase(IAccountRepository accountRepository) : IUseCase<GetAccountRequest, GetAccountResponse>
{
    public async Task<GetAccountResponse> ExecuteAsync(GetAccountRequest request)
    {
        var account = await accountRepository.GetByAgencyAndAccount(request.AgencyNumber, request.AccountNumber);

        if (account is null)
        {
            throw new NotFoundException("Account not found");
        }
        return new GetAccountResponse()
        {
            Cpf = account.Cpf.Value,
            AgencyNumber = account.AgencyNumber.Number,
            AccountNumber = account.AccountNumber.Number,
            TransactionPixLimit = account.TransactionPixLimit.Value,
        };
    }
}
