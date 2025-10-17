namespace WalletRS.Models;
public class Transaction
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public Guid WalletId { get; set; }
    public string Type { get; set; } // "CRED" or "DEBT"
    public decimal Amount { get; set; }
    public decimal BalanceAfter { get; set; }
    public string Reference { get; set; }
    public DateTime CreatedAt { get; set; }
    public Wallet? Wallet { get; set; }
    public User? User { get; set; }
}
