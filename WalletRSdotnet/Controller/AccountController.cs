using Microsoft.AspNetCore.Mvc;
using WalletRS.Dtos;
using WalletRS.Services;

[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
    private readonly IAuthService _auth;

    public AccountController(IAuthService auth) { _auth = auth; }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDtos login)
    {
        try
        {
            var token = await _auth.LoginAsync(login);
            return Ok(new { token });
        }
        catch (Exception ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    [HttpPost("signup")]
    public async Task<IActionResult> SignUp([FromBody] RegisterDtos model)
    {
        try
        {
            await _auth.RegisterAsync(model);
            return Ok(new { message = "Registered" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
