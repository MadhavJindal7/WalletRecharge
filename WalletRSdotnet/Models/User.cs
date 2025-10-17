using System.Text.Json.Serialization;

namespace WalletRS.Models;
public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();  
    public string UserName { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public DateTime CreatedAt { get; set; }
    [JsonIgnore]
    public Wallet? Wallet { get; set; }
}
