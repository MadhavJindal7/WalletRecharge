using Microsoft.AspNetCore.Mvc;
using WalletRS.Dtos;
using WalletRS.Services;

[ApiController]
[Route("api/[controller]")]
public class TransactionController : ControllerBase
{
    private readonly IWalletService _wallet;
    public TransactionController(IWalletService wallet) { _wallet = wallet; }

    [HttpGet("{walletId}")]
    public async Task<IActionResult> GetTransactions(Guid walletId, DateTime? startDate = null, DateTime? endDate = null, int pageNumber = 1, int pageSize = 20)
    {
        var res = await _wallet.GetTransactionsAsync(walletId, startDate, endDate, pageNumber, pageSize);
        return Ok(res);
    }
}
