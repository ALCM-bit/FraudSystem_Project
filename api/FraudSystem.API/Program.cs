using FraudSystem.API.Middlewares;
using FraudSystem.Application.Extensions;
using FraudSystem.Infrastructure.Extensions;
using FraudSystem.Infrastructure.Persistence.Bootstrapper;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

//Configura o DynamoDb local
if (builder.Environment.IsDevelopment())
    builder.Services.AddHostedService<DynamoDbBootstrapper>();

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

if (app.Environment.IsProduction())
{
    app.UseHttpsRedirection();
}

app.UseExceptionHandler();
app.MapControllers();

app.Run();