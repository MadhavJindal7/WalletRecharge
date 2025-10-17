using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WalletRS.Data;
using WalletRS.Dtos;
using WalletRS.Models;

namespace WalletRS.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;
        private readonly IPasswordHasher<User> _hasher;

        public AuthService(AppDbContext db, IConfiguration config, IPasswordHasher<User> hasher)
        {
            _db = db;
            _config = config;
            _hasher = hasher;
        }

        public async Task RegisterAsync(RegisterDtos dto)
        {
            if (await _db.Users.AnyAsync(u => u.UserName == dto.UserName))
                throw new Exception("Username already exists");

            var user = new User
            {
                UserName = dto.UserName,
                Email = dto.Email,
                CreatedAt = DateTime.UtcNow
            };
            user.PasswordHash = _hasher.HashPassword(user, dto.Password);
            _db.Users.Add(user);

            var wallet = new Wallet
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Balance = 0,
                UpdatedAt = DateTime.UtcNow
            };
            _db.Wallets.Add(wallet);

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Log detailed inner exception
                Console.WriteLine(" EF ERROR: " + ex.Message);
                Console.WriteLine(" INNER EXCEPTION: " + ex.InnerException?.Message);
                throw; // rethrow so you can see it in Swagger or console
            }
        }
        public async Task<string> LoginAsync(LoginDtos dto)
        {
            var user = await _db.Users.SingleOrDefaultAsync(u => u.UserName == dto.UserName);
            if (user == null) throw new Exception("Invalid credentials");

            var res = _hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
            if (res == PasswordVerificationResult.Failed) throw new Exception("Invalid credentials");

            var key = Encoding.ASCII.GetBytes(_config["Jwt:Key"]);
            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[] {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.UserName)
            }),
                Expires = DateTime.UtcNow.AddDays(7),
                Issuer = _config["Jwt:Issuer"],
                Audience = _config["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
