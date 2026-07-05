using FraudSystem.Application.Interfaces.UseCase;
using FraudSystem.Domain.Exceptions;
using FraudSystem.Domain.Interfaces.Repository;
using FraudSystem.Domain.ValueObjects;

namespace FraudSystem.Application.UseCases.AccountUseCases.UpdateLimit;

public class UpdateLimitUseCase(IAccountRepository accountRepository) : IUseCase<UpdateLimitRequest>
{
    public async Task ExecuteAsync(UpdateLimitRequest request)
    {
        var account = await accountRepository.GetByAgencyAndAccount(request.Agency, request.AccountNumber);

        if (account == null)
        {
            throw new NotFoundException("Account not found");
        }
        
        account.UpdatePixLimit(new PixLimit(request.NewLimit));
        
        await accountRepository.UpdatePixLimit(account);
    }
}