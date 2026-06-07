namespace FraudSystem.Application.UseCases.AccountUseCases.GetAccount;

public class GetAccountRequest
{
    public string Agency { get; set; }
    public string AccountNumber { get; set; }
}