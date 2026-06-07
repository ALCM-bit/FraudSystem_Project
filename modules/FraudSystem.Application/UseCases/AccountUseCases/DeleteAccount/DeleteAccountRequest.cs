namespace FraudSystem.Application.UseCases.AccountUseCases.DeleteAccount;

public class DeleteAccountRequest
{
    public  string Agency { get; set; } = string.Empty;
    public  string AccountNumber { get; set; } = string.Empty;
}