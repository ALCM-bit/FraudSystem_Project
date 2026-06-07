using FraudSystem.Application.UseCases.AccountUseCases.CreateAccount;
using FraudSystem.Application.UseCases.AccountUseCases.GetAccount;
using Microsoft.AspNetCore.Mvc;

namespace FraudSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountController(GetAccountUseCase getAccountUseCase, CreateAccountUseCase createAccountUseCase, UpdateLimitUseCase updateLimitUseCase): ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAccount([FromQuery] GetAccountRequest request)
    {
        var response = await getAccountUseCase.ExecuteAsync(request);
        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> PutAccount([FromBody] CreateAccountRequest request)
    {
        await createAccountUseCase.ExecuteAsync(request);
        return Ok();
    }

    [HttpPatch]
    public async Task<IActionResult> PatchAccount([FromBody] UpdateLimitRequest request)
    {
        await updateLimitUseCase.ExecuteAsync(request);
        return Ok();
    }
}