using WalletRS.Dtos;

namespace WalletRS.Services
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterDtos dto);
        Task<string> LoginAsync(LoginDtos dto);
    }
}
