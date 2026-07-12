using FraudSystem.API.DTOs;
using FraudSystem.Application.Interfaces.UseCase;
using FraudSystem.Application.UseCases.AccountUseCases.CreateAccount;
using FraudSystem.Application.UseCases.AccountUseCases.DeleteAccount;
using FraudSystem.Application.UseCases.AccountUseCases.GetAccount;
using FraudSystem.Application.UseCases.AccountUseCases.UpdateLimit;
using FraudSystem.Domain.ValueObjects;
using Microsoft.AspNetCore.Mvc;

namespace FraudSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountController(
    IUseCase<GetAccountRequest, GetAccountResponse> getAccountUseCase, 
    IUseCase<CreateAccountRequest> createAccountUseCase, 
    IUseCase<UpdateLimitRequest> updateLimitUseCase, 
    IUseCase<DeleteAccountRequest>  deleteAccountUseCase): ControllerBase
{
    [HttpGet("{agencyNumber}/{accountNumber}")]
    public async Task<IActionResult> GetAccount([FromRoute] string agencyNumber, [FromRoute] string accountNumber)
    {
        var request = new GetAccountRequest()
        {
            AgencyNumber = agencyNumber,
            AccountNumber = accountNumber
        };
        
        var response = await getAccountUseCase.ExecuteAsync(request);
        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> PutAccount([FromBody] CreateAccountRequest request)
    {
        await createAccountUseCase.ExecuteAsync(request);
        return Created();
    }

    [HttpPatch("{agencyNumber}/{accountNumber}/limit")]
    public async Task<IActionResult> PatchAccount([FromRoute] string agencyNumber, [FromRoute] string accountNumber, [FromBody] UpdateLimitBody body)
    {
        var request = new UpdateLimitRequest()
        {
            Agency = agencyNumber,
            AccountNumber = accountNumber,
            NewLimit =  body.NewLimit
        };
        
        await updateLimitUseCase.ExecuteAsync(request);
        return NoContent();
    }

    [HttpDelete("{agencyNumber}/{accountNumber}")]
    public async Task<IActionResult> DeleteAccount([FromRoute] string agencyNumber, [FromRoute] string accountNumber)
    {
        var request = new DeleteAccountRequest()
        {
            Agency = agencyNumber,
            AccountNumber = accountNumber
        };
        
        await deleteAccountUseCase.ExecuteAsync(request);
        return NoContent();
    }
}