using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WalletRS.Data;
using WalletRS.Dtos;
using WalletRS.Models;

namespace WalletRS.Services
{
    public class WalletService : IWalletService
    {
        private readonly AppDbContext _db;
        public WalletService(AppDbContext db) { _db = db; }

        public async Task<decimal> GetWalletBalanceAsync(Guid userId)
        {
            var wallet = await _db.Wallets.AsNoTracking().SingleOrDefaultAsync(w => w.UserId == userId);
            return wallet?.Balance ?? 0m;
        }
        //public async Task<(bool success, string message)> ApplyTransactionAsync(Guid userId, decimal amount, string type, string? reference)
        //{
        //    var outSuccessParam = new SqlParameter("@OutSuccess", System.Data.SqlDbType.Bit)
        //    {
        //        Direction = System.Data.ParameterDirection.Output
        //    };

        //    var outMessageParam = new SqlParameter("@OutMessage", System.Data.SqlDbType.NVarChar, 200)
        //    {
        //        Direction = System.Data.ParameterDirection.Output
        //    };

        //    var referenceParam = new SqlParameter("@Reference", reference ?? (object)DBNull.Value);

        //    await _db.Database.ExecuteSqlRawAsync(
        //        "EXEC dbo.sp_ApplyWalletTransaction @UserId, @Amount, @Type, @Reference, @OutSuccess OUTPUT, @OutMessage OUTPUT",
        //        new SqlParameter("@UserId", userId),
        //        new SqlParameter("@Amount", amount),
        //        new SqlParameter("@Type", type),
        //        referenceParam,
        //        outSuccessParam,
        //        outMessageParam
        //    );

        //    bool success = (bool)outSuccessParam.Value;
        //    string message = (string)outMessageParam.Value;

        //    return (success, message);
        //}

        public async Task<(bool success, string message)> ApplyTransactionAsync(Guid userId, decimal amount, string type, string? reference)
        {
            var wallet = await _db.Wallets.FirstOrDefaultAsync(w => w.UserId == userId);
            if (wallet == null) return (false, "Wallet not found");

            if (type == "DEBT" && wallet.Balance < amount)
                return (false, "Insufficient balance");

            if (type == "CRED")
                wallet.Balance += amount;
            else
                wallet.Balance -= amount;

            var transaction = new Transaction
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                WalletId = wallet.Id,
                Type = type,
                Amount = amount,
                BalanceAfter = wallet.Balance,
                Reference = reference
            };

            _db.Transactions.Add(transaction);
            await _db.SaveChangesAsync();

            return (true, "Transaction successful");  
        }

        public async Task<PagedResult<TransactionDto>> GetTransactionsAsync(Guid walletId, DateTime? startDate, DateTime? endDate, int pageNumber = 1, int pageSize = 20)
        {
            var q = _db.Transactions.AsNoTracking().Where(t => t.WalletId == walletId);

            if (startDate.HasValue) q = q.Where(t => t.CreatedAt >= startDate.Value);
            if (endDate.HasValue) q = q.Where(t => t.CreatedAt <= endDate.Value);

            var total = await q.CountAsync();
            var items = await q.OrderByDescending(t => t.CreatedAt)
                               .Skip((pageNumber - 1) * pageSize)
                               .Take(pageSize)
                               .Select(t => new TransactionDto
                               {
                                   Id = t.Id,
                                   Type = t.Type,
                                   Amount = t.Amount,
                                   BalanceAfter = t.BalanceAfter,
                                   Reference = t.Reference,
                                   CreatedAt = t.CreatedAt
                               })
                               .ToListAsync();

            return new PagedResult<TransactionDto> { Total = total, PageNumber = pageNumber, PageSize = pageSize, Items = items };
        }

       
    }
}
