namespace FraudSystem.Application.UseCases.AccountUseCases.CreateAccount;

public class CreateAccountRequest
{
    public  string Cpf { get; set; } = string.Empty;
    public  string AgencyNumber { get; set; } = string.Empty;
    public  string AccountNumber { get; set; } = string.Empty;
    public decimal TransactionPixLimit { get; set; }
}