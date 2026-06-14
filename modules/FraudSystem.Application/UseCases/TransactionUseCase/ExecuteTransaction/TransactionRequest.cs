namespace FraudSystem.Application.UseCases.TransactionUseCase.ExecuteTransaction;

public class TransactionRequest
{
    public string AgencyNumber { get; set; }
    public string AccountNumber { get; set; }
    public decimal TransactionAmount { get; set; }
}