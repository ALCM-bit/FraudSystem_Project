namespace FraudSystem.Application.UseCases.AccountUseCases.CreateAccount;

public class CreateAccountRequest
{
    public required string Cpf { get; init; }
    public required string AgencyNumber { get; init; }
    public required string AccountNumber { get; init; }
    public required decimal TransactionPixLimit { get; init; }
}