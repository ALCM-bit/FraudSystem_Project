namespace FraudSystem.Application.UseCases.TransactionUseCase.ExecuteTransaction;

public class TransactionRequest
{
    public required string AgencyNumber { get; init; }
    public required string AccountNumber { get; init; }
    public required decimal TransactionAmount { get; init; }
}