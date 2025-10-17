using WalletRS.Dtos;

namespace WalletRS.Services
{
    public interface IWalletService
    {
        Task<decimal> GetWalletBalanceAsync(Guid userId);
        Task<(bool success, string message)> ApplyTransactionAsync(Guid userId, decimal amount, string type, string? reference);

        Task<PagedResult<TransactionDto>> GetTransactionsAsync(Guid walletId, DateTime? startDate, DateTime? endDate, int pageNumber = 1, int pageSize = 20);
    }
}
