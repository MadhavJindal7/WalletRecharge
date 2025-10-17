namespace WalletRS.Dtos;
public class TransactionDto
{
    public Guid Id { get; set; }
    public string Type { get; set; }
    public decimal Amount { get; set; }
    public decimal BalanceAfter { get; set; }
    public string Reference { get; set; }
    public DateTime CreatedAt { get; set; }
}
