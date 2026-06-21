using FraudSystem.Application.Interfaces.UseCase;
using FraudSystem.Application.UseCases.TransactionUseCase.ExecuteTransaction;
using Microsoft.AspNetCore.Mvc;

namespace FraudSystem.API.Controllers;

[ApiController]
[Route("api/transaction")]
public class TransactionController(
    IUseCase<TransactionRequest, TransactionResponse> executingTransactionUseCase) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] TransactionRequest request)
    {
        var result = await executingTransactionUseCase.ExecuteAsync(request);
        return Ok(result);
    }
}