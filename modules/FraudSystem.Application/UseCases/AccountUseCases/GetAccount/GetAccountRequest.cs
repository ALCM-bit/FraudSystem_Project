namespace FraudSystem.Application.UseCases.AccountUseCases.GetAccount;

public class GetAccountRequest
{
    public required string AgencyNumber { get; init; }
    public required string AccountNumber { get; init; }
}