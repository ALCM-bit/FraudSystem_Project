namespace FraudSystem.Application.UseCases.AccountUseCases.GetAccount;

public class GetAccountResponse
{
    public string Cpf { get; set; } = string.Empty;
    public string AgencyNumber { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public decimal TransactionPixLimit { get; set; }
}