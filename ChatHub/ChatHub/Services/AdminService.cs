using ChatHub.Models;
using ChatHub.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ChatHub.Services
{
    public class AdminService : IAdminService
    {
        private readonly IAdminRepository _repo;
        private readonly IConfiguration _config;
        private readonly PasswordHasher<string> _passwordHasher = new();

        public AdminService(IAdminRepository repo, IConfiguration config)
        {
            _repo = repo;
            _config = config;
        }

        public async Task<string?> AuthenticateAsync(string username, string password)
        {
            var admin = await _repo.GetByUsernameAsync(username);
            if (admin == null) return null;

            var result = _passwordHasher.VerifyHashedPassword(username, admin.PasswordHash, password);
            if (result == PasswordVerificationResult.Failed) return null;
            var jwtKey = _config["Jwt:Key"];
            if (string.IsNullOrEmpty(jwtKey))
            {
                // Use a default key for dev only - better to throw or log warning
                jwtKey = "SuperSecretDevKeyChangeThis!";
            }
            var key = Encoding.ASCII.GetBytes(jwtKey);
            var token = new JwtSecurityToken(
                claims: new[] { new Claim(ClaimTypes.Name, username) },
                expires: DateTime.UtcNow.AddHours(6),
                signingCredentials: new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<bool> RegisterAsync(string username, string password)
        {
            // Check if username already exists
            var existing = await _repo.GetByUsernameAsync(username);
            if (existing != null) return false;

            // Hash password
            var hashedPassword = _passwordHasher.HashPassword(username, password);

            // Create new admin entity
            var admin = new Admin
            {
                Username = username,
                PasswordHash = hashedPassword,
                CreatedAt = DateTime.UtcNow
            };

            // Save to DB
            await _repo.AddAsync(admin);

            return true;
        }

    }
}
