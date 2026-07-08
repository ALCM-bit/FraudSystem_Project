using FraudSystem.Domain.ValueObjects;

namespace FraudSystem.Application.UseCases.AccountUseCases.UpdateLimit;

public class UpdateLimitRequest
{
    public required string Agency { get; init; }
    public required string AccountNumber { get; init; }
    public required decimal NewLimit { get; init; }
}