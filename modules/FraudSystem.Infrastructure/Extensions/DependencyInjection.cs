using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using FraudSystem.Infrastructure.Configuration;
using Microsoft.Extensions.Configuration;
using FraudSystem.Infrastructure.Persistence.Bootstrapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FraudSystem.Infrastructure.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<DynamoDbSettings>(configuration.GetSection("DynamoDB"));

        services.AddSingleton<IAmazonDynamoDB>(sp =>
        {
            var settings =  sp.GetRequiredService<IOptions<DynamoDbSettings>>().Value;
            
            var config = new AmazonDynamoDBConfig();

            if (!string.IsNullOrWhiteSpace(settings.ServiceUrl))
            {
                config.ServiceURL = settings.ServiceUrl;
            }
            
            return new AmazonDynamoDBClient("local", "local", config);
        });

        services.AddSingleton<DynamoDBContext>();
        //services.AddScoped<IAccountRepository, AccountRepositury>();
        services.AddHostedService<DynamoDbBootstrapper>();
        
        return services;
    }
}