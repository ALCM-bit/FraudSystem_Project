namespace FraudSystem.Application.UseCases.TransactionUseCase.ExecuteTransaction;

public class TransactionResponse
{
    public string AgencyNumber { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public decimal TransactionPixLimit { get; set; }
}