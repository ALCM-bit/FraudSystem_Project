namespace FraudSystem.Application.UseCases.AccountUseCases.GetAccount;

public class GetAccountRequest
{
    public required string Agency { get; init; }
    public required string AccountNumber { get; init; }
}