namespace WalletRS.Dtos;
public class WalletOperationDto
{
    public Guid UserId { get; set; }
    public decimal Amount { get; set; }
    public string Reference { get; set; }
}
