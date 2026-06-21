using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using FraudSystem.Domain.Interfaces.Repository;
using FraudSystem.Infrastructure.Configuration;
using Microsoft.Extensions.Configuration;
using FraudSystem.Infrastructure.Persistence.Bootstrapper;
using FraudSystem.Infrastructure.Persistence.Context;
using FraudSystem.Infrastructure.Persistence.Repositories;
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
                config.ServiceURL = settings.ServiceUrl;
            
            return new AmazonDynamoDBClient(config);
        });

        services.AddSingleton<IDynamoDBContext>(sp =>
        {
            var client = sp.GetRequiredService<IAmazonDynamoDB>();
            var config = client.Config as AmazonDynamoDBConfig;
            Console.WriteLine($"DynamoDB ServiceURL: {config?.ServiceURL}");
            return new DynamoDBContext(client);
        });
        
        services.AddSingleton<DynamoDbContext>();
        services.AddScoped<IAccountRepository, AccountRepository>();
        return services;
    }
}