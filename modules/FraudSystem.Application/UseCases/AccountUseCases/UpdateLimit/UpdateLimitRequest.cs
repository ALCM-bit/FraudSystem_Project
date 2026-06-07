using FraudSystem.Domain.ValueObjects;

namespace FraudSystem.Application.UseCases.AccountUseCases.UpdateLimit;

public class UpdateLimitRequest
{
    public string Agency { get; set; }
    public string AccountNumber { get; set; }
    public decimal NewLimit { get; set; }
}