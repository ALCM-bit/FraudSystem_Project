using FraudSystem.Application.Interfaces.UseCase;
using FraudSystem.Application.UseCases.AccountUseCases.CreateAccount;
using FraudSystem.Application.UseCases.AccountUseCases.DeleteAccount;
using FraudSystem.Application.UseCases.AccountUseCases.GetAccount;
using FraudSystem.Application.UseCases.AccountUseCases.UpdateLimit;
using FraudSystem.Application.UseCases.TransactionUseCase.ExecuteTransaction;
using Microsoft.Extensions.DependencyInjection;

namespace FraudSystem.Application.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IUseCase<GetAccountRequest, GetAccountResponse>, GetAccountUseCase>();
        services.AddScoped<IUseCase<CreateAccountRequest>, CreateAccountUseCase>();
        services.AddScoped<IUseCase<UpdateLimitRequest>, UpdateLimitUseCase>();
        services.AddScoped<IUseCase<DeleteAccountRequest>, DeleteAccountUseCase>();

        services.AddScoped<IUseCase<TransactionRequest, TransactionResponse>, ExecuteTransactionUseCase>();
        return services;
    }
}