using FraudSystem.Application.UseCases.AccountUseCases.CreateAccount;
using FraudSystem.Application.UseCases.AccountUseCases.GetAccount;
using Microsoft.Extensions.DependencyInjection;

namespace FraudSystem.Application.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<GetAccountUseCase>();
        services.AddScoped<CreateAccountUseCase>();
        return services;
    }
}