using FraudSystem.Application.Exceptions;
using FraudSystem.Application.Interfaces.UseCase;
using FraudSystem.Domain.Interfaces.Repository;

namespace FraudSystem.Application.UseCases.AccountUseCases.DeleteAccount;

public class DeleteAccountUseCase(IAccountRepository accountRepository) : IUseCase<DeleteAccountRequest>
{
    public async Task ExecuteAsync(DeleteAccountRequest request)
    {
        var account =  await accountRepository.GetByAgencyAndAccount(request.Agency, request.AccountNumber);

        if (account == null)
        {
            throw new NotFoundException("Account not found");
        }
        
        await accountRepository.Delete(request.Agency, request.AccountNumber);
    }
}
