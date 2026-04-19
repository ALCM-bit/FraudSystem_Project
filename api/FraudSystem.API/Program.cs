using Amazon.DynamoDBv2;
using FraudSystem.Infrastructure.Extensions;
using FraudSystem.Infrastructure.Persistence.Bootstrapper;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();

builder.Services.AddInfrastructure(builder.Configuration);

//Configura o DynamoDb local
if (builder.Environment.IsDevelopment())
    builder.Services.AddHostedService<DynamoDbBootstrapper>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();