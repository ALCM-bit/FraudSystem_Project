namespace FraudSystem.Application.UseCases.TransactionUseCase.ExecuteTransaction;

public class TransactionResponse
{
    public string AgencyNumber { get; set; }
    public string AccountNumber { get; set; }
    public decimal TransactionPixLimit { get; set; }
}