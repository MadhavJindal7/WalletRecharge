namespace WalletRS.Models;
public class Wallet
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public decimal Balance { get; set; }
    public DateTime UpdatedAt { get; set; }
    public User? User { get; set; }
    public ICollection<Transaction> Transactions { get; set; }
}
