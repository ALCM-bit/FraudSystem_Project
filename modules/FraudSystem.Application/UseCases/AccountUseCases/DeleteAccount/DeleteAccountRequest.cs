namespace FraudSystem.Application.UseCases.AccountUseCases.DeleteAccount;

public class DeleteAccountRequest
{
    public required string Agency { get; init; }
    public  required string AccountNumber { get; init; }
}