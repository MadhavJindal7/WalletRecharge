using Microsoft.AspNetCore.Mvc;
using WalletRS.Dtos;
using WalletRS.Services;

[ApiController]
[Route("api/[controller]")]
public class WalletController : ControllerBase
{
    private readonly IWalletService _wallet;
    public WalletController(IWalletService wallet) { _wallet = wallet; }

    [HttpGet("{userId}")]
    public async Task<IActionResult> GetWallet(Guid userId)  // <-- changed to Guid
    {
        var bal = await _wallet.GetWalletBalanceAsync(userId);
        return Ok(new { userId, balance = bal });
    }

    [HttpPost("add")]
    public async Task<IActionResult> AddMoney([FromBody] WalletOperationDto model)
    {
        if (model.Amount <= 0) return BadRequest(new { message = "Amount must be > 0" });
        var (success, message) = await _wallet.ApplyTransactionAsync(model.UserId, model.Amount, "CRED", model.Reference);
        if (!success) return BadRequest(new { message });
        return Ok(new { message = "Credited", details = message });
    }

    [HttpPost("deduct")]
    public async Task<IActionResult> DeductMoney([FromBody] WalletOperationDto model)
    {
        if (model.Amount <= 0) return BadRequest(new { message = "Amount must be > 0" });
        var (success, message) = await _wallet.ApplyTransactionAsync(model.UserId, model.Amount, "DEBT", model.Reference);
        if (!success) return BadRequest(new { message });
        return Ok(new { message = "Debited", details = message });
    }
}
